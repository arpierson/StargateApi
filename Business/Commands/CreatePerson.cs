using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;
using StargateAPI.CustomExceptions;

namespace StargateAPI.Business.Commands
{
    public class CreatePerson : IRequest<CreatePersonResult>
    {
        // variable was made virtual to allow Moq to set the value in unit tests.
        public virtual required string PersonName { get; set; } = string.Empty;
    }

    public class CreatePersonPreProcessor(StargateContext context) : IRequestPreProcessor<CreatePerson>
    {
        private readonly StargateContext _context = context;

        public Task Process(CreatePerson request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(request?.PersonName);

            var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name == request.PersonName);

            if (person is not null)
                throw new PersonAlreadyExistsException($"A person with the name {request.PersonName} already exists.");

            return Task.CompletedTask;
        }
    }

    public class CreatePersonHandler(StargateContext context) : IRequestHandler<CreatePerson, CreatePersonResult>
    {
        private readonly StargateContext _context = context;

        public async Task<CreatePersonResult> Handle(CreatePerson request, CancellationToken cancellationToken)
        {

            var newPerson = new Person()
            {
                Name = request.PersonName
            };

            await _context.People.AddAsync(newPerson, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return new CreatePersonResult()
            {
                Id = newPerson.Id
            };

        }
    }

    public class CreatePersonResult : BaseResponse
    {
        public int Id { get; set; }
    }
}
