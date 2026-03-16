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

public class UpdatePersonPreProcessor(StargateContext context, ILogger<UpdatePersonPreProcessor> logger) : IRequestPreProcessor<UpdatePerson>
{
    private readonly StargateContext _context = context;
    private readonly ILogger<UpdatePersonPreProcessor> _logger = logger;

    public Task Process(UpdatePerson request, CancellationToken cancellationToken)
    {
        _logger.LogDebug($"Method enter: {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}");

        if (request is null)
        {
            var ex = new ArgumentNullException($"{nameof(request)} was null in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}.");
            _logger.LogError(ex, $"{typeof(ArgumentNullException)} in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}.");
            throw ex;
        }

        if (string.IsNullOrWhiteSpace(request.OldName))
        {
            var ex = new ArgumentException($"{nameof(request.OldName)} in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)} was null, empty, or whitespace.");
            _logger.LogError(ex, $"{typeof(ArgumentException)} in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}.");

            throw ex;
        }

        if (string.IsNullOrWhiteSpace(request.NewName))
        {
            var ex = new ArgumentException($"{nameof(request.NewName)} in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)} was null, empty, or whitespace.");
            _logger.LogError(ex, $"{typeof(ArgumentException)} in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}.");

            throw ex;
        }

        var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name == request.OldName);

        if (person is null)
        {
            var ex = new PersonNotFoundException($"No row exists in Person table with name: {request.OldName}.");
            _logger.LogError(ex, $"{typeof(PersonNotFoundException)} in {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}.");

            throw ex;
        }

        _logger.LogInformation($"Successfully preprocessed new UpdatePerson request for {request.OldName}");
        _logger.LogDebug($"Method leave: {nameof(UpdatePersonPreProcessor)}.{nameof(Process)}");

        return Task.CompletedTask;
    }
}

public class UpdatePersonHandler(StargateContext context, ILogger<UpdatePersonHandler> logger) : IRequestHandler<UpdatePerson, UpdatePersonResult>
{
    private readonly StargateContext _context = context;
    private readonly ILogger<UpdatePersonHandler> _logger = logger;

    public async Task<UpdatePersonResult> Handle(UpdatePerson request, CancellationToken cancellationToken)
    {
        _logger.LogDebug($"Method enter: {nameof(UpdatePersonHandler)}.{nameof(Handle)}");

        var personToUpdate = _context.People.FirstOrDefault(x => x.Name == request.OldName);

        personToUpdate.Name = request.NewName;

        try
        {
            _context.People.Update(personToUpdate);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"DBException in {nameof(UpdatePersonHandler)}.{nameof(Handle)}");
        }

        _logger.LogInformation($"Successfully handled new UpdatePerson request for {request.NewName}.");
        _logger.LogDebug($"Method leave: {nameof(UpdatePersonHandler)}.{nameof(Handle)}");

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
