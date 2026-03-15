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

    public class GetPersonByNameHandler(StargateContext context) : IRequestHandler<GetPersonByName, GetPersonByNameResult>
    {
        private readonly StargateContext _context = context;

        public async Task<GetPersonByNameResult> Handle(GetPersonByName request, CancellationToken cancellationToken)
        {
            var result = new GetPersonByNameResult();

            var query = $@"
                SELECT p.Id AS PersonId, p.Name, duty.Rank AS CurrentRank, duty.DutyTitle AS CurrentDutyTitle, detail.CareerStartDate, detail.CareerEndDate 
                FROM [Person] p 
                    LEFT JOIN [AstronautDetail] detail ON detail.PersonId = p.Id 
                    LEFT JOIN [AstronautDuty] duty ON detail.CurrentDutyId = duty.Id
                WHERE p.Name = @Name";

            var parameters = new { Name = request.PersonName };

            var person = await _context.Connection.QueryAsync<PersonAstronaut>(query, parameters);

            result.Person = person.FirstOrDefault() ??
                throw new PersonNotFoundException($"No row exists in Person table with name: {request.PersonName}."); ;

            return result;
        }
    }

    public class GetPersonByNameResult : BaseResponse
    {
        public PersonAstronaut? Person { get; set; }
    }
}
