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

    public class CreateAstronautDutyPreProcessor(StargateContext context, ILogger<CreateAstronautDutyPreProcessor> logger) : IRequestPreProcessor<CreateAstronautDuty>
    {
        private readonly StargateContext _context = context;
        private readonly ILogger<CreateAstronautDutyPreProcessor> _logger = logger;

        public Task Process(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)}");

            if (request is null)
            {
                var ex = new ArgumentNullException($"{nameof(request)} was in {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)}.");
                _logger.LogError(ex, $"{typeof(ArgumentNullException)} in {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)}.");

                throw ex;
            }

            if (string.IsNullOrWhiteSpace(request.PersonName))
            {
                var ex = new ArgumentException($"{nameof(request.PersonName)} in {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)} was null, empty, or whitespace.");
                _logger.LogError(ex, $"{typeof(ArgumentException)} in {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)} was null, empty, or whitespace.");

                throw ex;
            }

            var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name.ToUpper() == request.PersonName.ToUpper());

            if (person is null)
            {
                var ex = new PersonNotFoundException($"No row exists in Person table with name: {request.PersonName}.");
                _logger.LogError(ex, $"{typeof(PersonNotFoundException)} in {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)}.");

                throw ex;
            }

            request.PersonId = person.Id;

            var personHasDuplicateDuty = _context.AstronautDuties.FirstOrDefault(z =>
                z.PersonId == person.Id &&
                z.Rank.ToUpper() == request.Rank.ToUpper() &&
                z.DutyTitle.ToUpper() == request.DutyTitle.ToUpper() &&
                z.DutyStartDate == request.DutyStartDate);

            if (personHasDuplicateDuty is not null)
            {
                var ex = new DuplicateDutyException($@"A duty already exists for person Id {person.Id} with the the parameters Rank: {request.Rank}, 
                    Title: {request.DutyTitle}, and StartDate: {request.DutyStartDate}.");

                _logger.LogError(ex, $"{typeof(DuplicateDutyException)} in {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)}.");

                throw ex;
            }

            _logger.LogInformation($"Successfully preprocessed new AstronautDuty request for {request.PersonName}");
            _logger.LogDebug($"Method leave: {nameof(CreateAstronautDutyPreProcessor)}.{nameof(Process)}");

            return Task.CompletedTask;
        }
    }

    public class CreateAstronautDutyHandler(StargateContext context, ILogger<CreateAstronautDutyHandler> logger) : IRequestHandler<CreateAstronautDuty, CreateAstronautDutyResult>
    {
        private readonly StargateContext _context = context;
        private readonly ILogger<CreateAstronautDutyHandler> _logger = logger;

        public async Task<CreateAstronautDutyResult> Handle(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(CreateAstronautDutyHandler)}.{nameof(Handle)}");

            // This method was both over 50 long and doing two things. 
            // Aside from being more lines than I like, as a best practice, I try to keep my methods to doing only one thing if possible.
            // So I refactored the two jobs this method was doing into to separate internal methods.

            var newAstronautDutyId = await InsertNewAstronautDutyAsync(request, cancellationToken);

            await UpsertAstronautDetailAsync(request, newAstronautDutyId, cancellationToken);

            _logger.LogInformation($"Successfully handled new AstronautDuty request for {request.PersonName}. New AstronautDuty Id: {newAstronautDutyId}.");
            _logger.LogDebug($"Method leave: {nameof(CreateAstronautDutyHandler)}.{nameof(Handle)}");

            return new CreateAstronautDutyResult()
            {
                Id = newAstronautDutyId
            };
        }

        internal async Task<int> InsertNewAstronautDutyAsync(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(CreateAstronautDutyHandler)}.{nameof(InsertNewAstronautDutyAsync)}");

            var query = $"SELECT * FROM [AstronautDuty] WHERE PersonId = @PersonId Order By DutyStartDate Desc";
            var parameters = new { PersonId = request.PersonId };

            var astronautDuty = await _context.Connection.QueryFirstOrDefaultAsync<AstronautDuty>(query, parameters);

            if (astronautDuty is not null)
            {
                _logger.LogDebug($"{request.PersonName} had an existing Astronaut Duty. Setting Duty End Date on id {astronautDuty.Id}.");

                astronautDuty.DutyEndDate = request.DutyStartDate.AddDays(-1).Date;

                try
                {
                    _context.AstronautDuties.Update(astronautDuty);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"DBException on {nameof(_context.AstronautDuties.Update)} in {nameof(CreateAstronautDutyHandler)}.{nameof(InsertNewAstronautDutyAsync)}");
                }
            }

            var newAstronautDuty = new AstronautDuty()
            {
                PersonId = request.PersonId,
                Rank = request.Rank,
                DutyTitle = request.DutyTitle,
                DutyStartDate = request.DutyStartDate.Date,
                DutyEndDate = null
            };

            try
            {
                await _context.AstronautDuties.AddAsync(newAstronautDuty, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"DBException in {nameof(CreateAstronautDutyHandler)}.{nameof(InsertNewAstronautDutyAsync)}");
            }

            _logger.LogInformation($"Successfully inserted new AstronautDuty request for {request.PersonName}. New AstronautDuty Id: {newAstronautDuty.Id}.");
            _logger.LogDebug($"Method leave: {nameof(CreateAstronautDutyHandler)}.{nameof(InsertNewAstronautDutyAsync)}");

            return newAstronautDuty.Id;
        }

        internal async Task UpsertAstronautDetailAsync(CreateAstronautDuty request, int newAstronautDutyId, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(CreateAstronautDutyHandler)}.{nameof(UpsertAstronautDetailAsync)}");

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

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation($"Successfully upserted AstronautDetails Id {astronautDetail.Id} for {request.PersonName}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"DBException on {nameof(_context.SaveChangesAsync)} in {nameof(CreateAstronautDutyHandler)}.{nameof(UpsertAstronautDetailAsync)}");
            }
        }
    }

    public class CreateAstronautDutyResult : BaseResponse
    {
        public int? Id { get; set; }
    }
}
