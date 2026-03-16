using Dapper;
using MediatR;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries
{
    public class GetPeople : IRequest<GetPeopleResult>
    {
    }

    public class GetPeopleHandler(StargateContext context, ILogger<GetPeopleHandler> logger) : IRequestHandler<GetPeople, GetPeopleResult>
    {
        public readonly StargateContext _context = context;
        private readonly ILogger<GetPeopleHandler> _logger = logger;

        public async Task<GetPeopleResult> Handle(GetPeople request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(GetPeopleHandler)}.{nameof(Handle)}");

            var result = new GetPeopleResult();

            var query = $@"
                SELECT p.Id AS PersonId, p.Name, duty.Rank AS CurrentRank, duty.DutyTitle AS CurrentDutyTitle, detail.CareerStartDate, detail.CareerEndDate 
                FROM [Person] p 
                    LEFT JOIN [AstronautDetail] detail ON detail.PersonId = p.Id 
                    LEFT JOIN [AstronautDuty] duty ON detail.CurrentDutyId = duty.Id";

            var people = await _context.Connection.QueryAsync<PersonAstronaut>(query);

            result.People = people.ToList();

            _logger.LogInformation($"Successfully handled new GetPeople request. Number of people found: {result.People.Count}");
            _logger.LogDebug($"Method leave: {nameof(GetPeopleHandler)}.{nameof(Handle)}");

            return result;
        }
    }

    public class GetPeopleResult : BaseResponse
    {
        public List<PersonAstronaut> People { get; set; } = new List<PersonAstronaut> { };
    }
}
