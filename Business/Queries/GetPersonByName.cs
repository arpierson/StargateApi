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

            var query = $@"SELECT p.Id AS PersonId, p.Name, ad.CurrentRank, ad.CurrentDutyTitle, ad.CareerStartDate, ad.CareerEndDate 
            FROM [Person] p 
                LEFT JOIN [AstronautDetail] ad ON b.PersonId = p.Id 
            WHERE p.Name = @PersonName";

            var parameters = new { PersonName = request.PersonName };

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
