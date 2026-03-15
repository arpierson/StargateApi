using System.Runtime.CompilerServices;
using Dapper;
using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Constants;
using StargateAPI.Controllers;
using StargateAPI.CustomExceptions;

[assembly: InternalsVisibleTo("StargateAPI.Tests")]

namespace StargateAPI.Business.Commands
{
    public class CreateAstronautDuty : IRequest<CreateAstronautDutyResult>
    {
        public required int Id { get; set; }

        // Variables below were made virtual to allow Moq to set their values in unit tests.
        public virtual int PersonId { get; set; }

        public virtual required string PersonName { get; set; }

        public virtual required string Rank { get; set; }

        public virtual required string DutyTitle { get; set; }

        public virtual DateTime DutyStartDate { get; set; }
    }

    public class CreateAstronautDutyPreProcessor(StargateContext context) : IRequestPreProcessor<CreateAstronautDuty>
    {
        private readonly StargateContext _context = context;

        public Task Process(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(request?.PersonName);

            var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name == request.PersonName);

            if (person is null)
            {
                var ex = new PersonNotFoundException($"No row exists in Person table with name: {request.PersonName}.");
                // TODO: log the exception message once logging is implemented.

                throw ex;
            }

            request.PersonId = person.Id;

            var personHasDuplicateDuty = _context.AstronautDuties.FirstOrDefault(z =>
                z.PersonId == person.Id &&
                z.Rank == request.Rank &&
                z.DutyTitle == request.DutyTitle &&
                z.DutyStartDate == request.DutyStartDate);

            if (personHasDuplicateDuty is not null)
            {
                var ex = new DuplicateDutyException($@"A duty already exists for person Id {person.Id} with the the parameters Rank: {request.Rank}, 
                    Title: {request.DutyTitle}, and StartDate: {request.DutyStartDate}.");

                // TODO: log the exception message once logging is implemented.
                throw ex;
            }

            return Task.CompletedTask;
        }
    }

    public class CreateAstronautDutyHandler(StargateContext context) : IRequestHandler<CreateAstronautDuty, CreateAstronautDutyResult>
    {
        private readonly StargateContext _context = context;

        public async Task<CreateAstronautDutyResult> Handle(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            // This method was both over 50 long and doing two things. 
            // Aside from being more lines than I like, as a best practice, I try to keep my methods to doing only one thing if possible.
            // So I refactored the two jobs this method was doing into to separate internal methods.

            var newAstronautDutyId = await InsertNewAstronautDutyAsync(request, cancellationToken);

            await UpsertAstronautDetailAsync(request, newAstronautDutyId, cancellationToken);

            return new CreateAstronautDutyResult()
            {
                Id = newAstronautDutyId
            };
        }

        internal async Task<int> InsertNewAstronautDutyAsync(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            var query = $"SELECT * FROM [AstronautDuty] WHERE PersonId = @PersonId Order By DutyStartDate Desc";
            var parameters = new { PersonId = request.PersonId };

            var astronautDuty = await _context.Connection.QueryFirstOrDefaultAsync<AstronautDuty>(query, parameters);

            if (astronautDuty is not null)
            {
                astronautDuty.DutyEndDate = request.DutyStartDate.AddDays(-1).Date;
                _context.AstronautDuties.Update(astronautDuty);
            }

            var newAstronautDuty = new AstronautDuty()
            {
                PersonId = request.PersonId,
                Rank = request.Rank,
                DutyTitle = request.DutyTitle,
                DutyStartDate = request.DutyStartDate.Date,
                DutyEndDate = null
            };

            await _context.AstronautDuties.AddAsync(newAstronautDuty, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return newAstronautDuty.Id;
        }

        internal async Task UpsertAstronautDetailAsync(CreateAstronautDuty request, int newAstronautDutyId, CancellationToken cancellationToken)
        {
            var query = $"SELECT * FROM [AstronautDetail] WHERE PersonId = @PersonId";
            var parameters = new { PersonId = request.PersonId };

            var astronautDetail = await _context.Connection.QueryFirstOrDefaultAsync<AstronautDetail>(query, parameters);

            if (astronautDetail == null)
            {
                astronautDetail = new AstronautDetail();
                astronautDetail.PersonId = request.PersonId;
                astronautDetail.CurrentDutyId = newAstronautDutyId;
                astronautDetail.CareerStartDate = request.DutyStartDate.Date;
            }
            else
            {
                astronautDetail.CurrentDutyId = newAstronautDutyId;
            }

            if (request.DutyTitle == DutyTitles.RETIRED)
                astronautDetail.CareerEndDate = request.DutyStartDate.AddDays(-1).Date;

            // Refactored to call DbContext.Update regardless as according to https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext.update,
            // the .Update method still tracks an entity's state as Added if it's PK value is the property type's CLR default value.
            _context.AstronautDetails.Update(astronautDetail);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public class CreateAstronautDutyResult : BaseResponse
    {
        public int? Id { get; set; }
    }
}
