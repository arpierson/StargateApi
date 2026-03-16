using Dapper;
using MediatR;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;
using StargateAPI.CustomExceptions;

namespace StargateAPI.Business.Queries
{
    public class GetAstronautDutiesByName : IRequest<GetAstronautDutiesByNameResult>
    {
        public string PersonName { get; set; } = string.Empty;
    }

    public class GetAstronautDutiesByNameHandler(StargateContext context, ILogger<GetAstronautDutiesByNameHandler> logger) : IRequestHandler<GetAstronautDutiesByName, GetAstronautDutiesByNameResult>
    {
        private readonly StargateContext _context = context;
        private readonly ILogger<GetAstronautDutiesByNameHandler> _logger = logger;

        public async Task<GetAstronautDutiesByNameResult> Handle(GetAstronautDutiesByName request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(GetAstronautDutiesByNameHandler)}.{nameof(Handle)}");

            var result = new GetAstronautDutiesByNameResult();

            var query = $@"
                SELECT p.Id AS PersonId, p.Name, duty.Rank AS CurrentRank, duty.DutyTitle AS CurrentDutyTitle, detail.CareerStartDate, detail.CareerEndDate 
                FROM [Person] p 
                    LEFT JOIN [AstronautDetail] detail ON detail.PersonId = p.Id 
                    LEFT JOIN [AstronautDuty] duty ON detail.CurrentDutyId = duty.Id
                WHERE p.Name = @Name";

            var queryOneParameters = new { Name = request.PersonName };

            var person = await _context.Connection.QueryFirstOrDefaultAsync<PersonAstronaut>(query, queryOneParameters);

            if (person is null)
            {
                var ex = new PersonNotFoundException($"No row exists in Person table with name: {request.PersonName}.");
                _logger.LogError($"{nameof(PersonNotFoundException)} in {nameof(GetAstronautDutiesByNameHandler)}.{nameof(Handle)}");

                throw ex;
            }

            result.Person = person;

            query = $@"
                SELECT * 
                FROM [AstronautDuty] 
                WHERE PersonId = @PersonId 
                ORDER BY DutyStartDate DESC";

            var queryTwoParameters = new { PersonId = person.PersonId };

            var duties = await _context.Connection.QueryAsync<AstronautDuty>(query, queryTwoParameters);

            result.AstronautDuties = duties.ToList();

            _logger.LogInformation($"Successfully handled new GetAstronautDuties request for {request.PersonName}. Number of duties found: {result.AstronautDuties.Count}");
            _logger.LogDebug($"Method leave: {nameof(GetAstronautDutiesByNameHandler)}.{nameof(Handle)}");

            return result;
        }
    }

    public class GetAstronautDutiesByNameResult : BaseResponse
    {
        public PersonAstronaut Person { get; set; }
        public List<AstronautDuty> AstronautDuties { get; set; } = new List<AstronautDuty>();
    }
}
