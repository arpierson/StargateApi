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

    public class GetPeopleHandler(StargateContext context) : IRequestHandler<GetPeople, GetPeopleResult>
    {
        public readonly StargateContext _context = context;

        public async Task<GetPeopleResult> Handle(GetPeople request, CancellationToken cancellationToken)
        {
            var result = new GetPeopleResult();

            var query = $@"
                SELECT p.Id AS PersonId, p.Name, duty.Rank AS CurrentRank, duty.DutyTitle AS CurrentDutyTitle, detail.CareerStartDate, detail.CareerEndDate 
                FROM [Person] p 
                    LEFT JOIN [AstronautDetail] detail ON detail.PersonId = p.Id 
                    LEFT JOIN [AstronautDuty] duty ON detail.CurrentDutyId = duty.Id";

            var people = await _context.Connection.QueryAsync<PersonAstronaut>(query);

            result.People = people.ToList();

            return result;
        }
    }

    public class GetPeopleResult : BaseResponse
    {
        public List<PersonAstronaut> People { get; set; } = new List<PersonAstronaut> { };
    }
}
