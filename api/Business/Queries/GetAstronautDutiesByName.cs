using System.Net;
using Dapper;
using MediatR;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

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
                _logger.LogDebug($"No person found with name of {request.PersonName} in  {nameof(GetAstronautDutiesByNameHandler)}.{nameof(Handle)}");

                return new GetAstronautDutiesByNameResult
                {
                    // Nothing failed. The person just doesn't exist in the DB to have duties assigned, so no need to go futher.
                    Person = new PersonAstronaut(),
                    Message = $"No person found with name of {request.PersonName}",
                    ResponseCode = (int)HttpStatusCode.OK
                };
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
