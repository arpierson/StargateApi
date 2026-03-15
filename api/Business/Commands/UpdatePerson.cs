using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;
using StargateAPI.CustomExceptions;

namespace StargateAPI.Business.Commands;

public class UpdatePerson : IRequest<UpdatePersonResult>
{
    // Variables were made virtual to allow Moq to set their value in unit tests.
    public virtual required string OldName { get; set; } = string.Empty;
    public virtual required string NewName { get; set; } = string.Empty;
}

public class UpdatePersonPreProcessor(StargateContext context) : IRequestPreProcessor<UpdatePerson>
{
    private readonly StargateContext _context = context;

    public Task Process(UpdatePerson request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(request?.OldName);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(request?.NewName);

        var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name == request.OldName);

        if (person is null)
        {
            var ex = new PersonNotFoundException($"No row exists in Person table with name: {request.OldName}.");
            // TODO: log the exception message once logging is implemented.

            throw ex;
        }

        return Task.CompletedTask;
    }
}

public class UpdatePersonHandler(StargateContext context) : IRequestHandler<UpdatePerson, UpdatePersonResult>
{
    private readonly StargateContext _context = context;

    public async Task<UpdatePersonResult> Handle(UpdatePerson request, CancellationToken cancellationToken)
    {
        var personToUpdate = _context.People.FirstOrDefault(x => x.Name == request.OldName);

        personToUpdate.Name = request.NewName;

        _context.People.Update(personToUpdate);

        await _context.SaveChangesAsync(cancellationToken);

        return new UpdatePersonResult()
        {
            Id = personToUpdate.Id
        };
    }
}

public class UpdatePersonResult : BaseResponse
{
    public int Id { get; set; }
}
