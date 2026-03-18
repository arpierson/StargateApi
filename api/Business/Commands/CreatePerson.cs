using System.Net;
using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Constants;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Commands
{
    public class CreatePerson : IRequest<CreatePersonResult>
    {
        // variable was made virtual to allow Moq to set the value in unit tests.
        public virtual required string PersonName { get; set; } = string.Empty;
    }

    public class CreatePersonPreProcessor(StargateContext context, ILogger<CreatePersonPreProcessor> logger) : IRequestPreProcessor<CreatePerson>
    {
        private readonly StargateContext _context = context;
        private readonly ILogger<CreatePersonPreProcessor> _logger = logger;

        public Task Process(CreatePerson request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(CreatePersonPreProcessor)}.{nameof(Process)}");

            if (request is null)
            {
                var ex = new ArgumentNullException($"{nameof(request)} was null in {nameof(CreatePersonPreProcessor)}.{nameof(Process)}.");
                _logger.LogError(ex, $"{typeof(ArgumentNullException)} in {nameof(CreatePersonPreProcessor)}.{nameof(Process)}.");

                throw ex;
            }

            if (string.IsNullOrWhiteSpace(request.PersonName))
            {
                var ex = new ArgumentException($"{nameof(request.PersonName)} in {nameof(CreatePersonPreProcessor)}.{nameof(Process)} was null, empty, or whitespace.");
                _logger.LogError(ex, $"{typeof(ArgumentException)} in {nameof(CreatePersonPreProcessor)}.{nameof(Process)}.");

                throw ex;
            }

            _logger.LogInformation($"Successfully preprocessed new CreatePerson request for {request.PersonName}");
            _logger.LogDebug($"Method leave: {nameof(CreatePersonPreProcessor)}.{nameof(Process)}");

            return Task.CompletedTask;
        }
    }

    public class CreatePersonHandler(StargateContext context, ILogger<CreatePersonHandler> logger) : IRequestHandler<CreatePerson, CreatePersonResult>
    {
        private readonly StargateContext _context = context;
        private readonly ILogger<CreatePersonHandler> _logger = logger;

        public async Task<CreatePersonResult> Handle(CreatePerson request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Method enter: {nameof(CreatePersonHandler)}.{nameof(Handle)}"); var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name == request.PersonName);

            var newPerson = new Person()
            {
                Name = request.PersonName
            };

            try
            {
                await _context.People.AddAsync(newPerson, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation($"Successfully handled new CreatePerson request for {request.PersonName}. New person Id: {newPerson.Id}");
                _logger.LogDebug($"Method leave: {nameof(CreatePersonHandler)}.{nameof(Handle)}");

                return new CreatePersonResult()
                {
                    Id = newPerson.Id
                };
            }
            catch (DbUpdateException ex)
            {
                var message = string.Empty;

                var result = new CreatePersonResult()
                {
                    Success = false
                };

                // SqliteErrorCode 19 = UNIQUE constraint violation.
                if (ex.InnerException is Microsoft.Data.Sqlite.SqliteException sqliteException && sqliteException.SqliteErrorCode == 19)
                {
                    message = $"A person with the name {request.PersonName} already exists.";
                    result.ResponseCode = (int)HttpStatusCode.BadRequest;
                }
                else
                {
                    message = ErrorMessages.WRITE_FAILED;
                    result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{typeof(Exception)} in {nameof(CreatePersonHandler)}.{nameof(Handle)}");

                return new CreatePersonResult()
                {
                    Success = false,
                    Message = ErrorMessages.WRITE_FAILED,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                };
            }
        }
    }

    public class CreatePersonResult : BaseResponse
    {
        public int Id { get; set; }
    }
}
