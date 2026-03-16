using Dapper;
using MediatR;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;
using StargateAPI.CustomExceptions;

namespace StargateAPI.Business.Queries
{
    public class GetPersonByName : IRequest<GetPersonByNameResult>
    {
        public required string PersonName { get; set; } = string.Empty;
    }

    public class GetPersonByNameHandler(StargateContext context, ILogger<GetPersonByNameHandler> logger) : IRequestHandler<GetPersonByName, GetPersonByNameResult>
    {
        private readonly StargateContext _context = context;
        private readonly ILogger<GetPersonByNameHandler> _logger = logger;

        public async Task<GetPersonByNameResult> Handle(GetPersonByName request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(GetPersonByNameHandler)}.{nameof(Handle)}");

            var result = new GetPersonByNameResult();

            var query = $@"
                SELECT p.Id AS PersonId, p.Name, duty.Rank AS CurrentRank, duty.DutyTitle AS CurrentDutyTitle, detail.CareerStartDate, detail.CareerEndDate 
                FROM [Person] p 
                    LEFT JOIN [AstronautDetail] detail ON detail.PersonId = p.Id 
                    LEFT JOIN [AstronautDuty] duty ON detail.CurrentDutyId = duty.Id
                WHERE UPPER(p.Name) = UPPER(@Name)";

            var parameters = new { Name = request.PersonName };

            var person = await _context.Connection.QueryAsync<PersonAstronaut>(query, parameters);

            result.Person = person.FirstOrDefault();

            if (result.Person is null)
            {
                var ex = new PersonNotFoundException($"No row exists in Person table with name: {request.PersonName}.");
                _logger.LogError(ex, $"{nameof(PersonNotFoundException)} in {nameof(GetPersonByNameHandler)}.{nameof(Handle)}.");

                throw ex;
            }

            _logger.LogInformation($"Successfully handled new GetPersonByName request for {request.PersonName}.");
            _logger.LogDebug($"Method leave: {nameof(GetPersonByNameHandler)}.{nameof(Handle)}");

            return result;
        }
    }

    public class GetPersonByNameResult : BaseResponse
    {
        public PersonAstronaut? Person { get; set; }
    }
}
