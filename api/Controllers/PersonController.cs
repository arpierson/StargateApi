using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using StargateAPI.Constants;
using System.Net;

namespace StargateAPI.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class PersonController(IMediator mediator, ILogger<PersonController> logger) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
        private readonly ILogger<PersonController> _logger = logger;

        [HttpGet("")]
        public async Task<IActionResult> GetPeople()
        {
            _logger.LogDebug($"Method enter: {nameof(PersonController)}.{nameof(GetPeople)}");

            try
            {
                var result = await _mediator.Send(new GetPeople());

                _logger.LogInformation("Successfully retrieved people.");
                _logger.LogDebug($"Method leave: {nameof(PersonController)}.{nameof(GetPeople)}");

                return this.GetResponse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(PersonController)}.{nameof(GetPeople)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ErrorMessages.READ_FAILED,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPersonByName(string name)
        {
            _logger.LogDebug($"Method enter: {nameof(PersonController)}.{nameof(GetPersonByName)}");

            try
            {
                var result = await _mediator.Send(new GetPersonByName()
                {
                    PersonName = name
                });

                _logger.LogInformation($"Successfully retrieved person {result.Person?.Name}");
                _logger.LogDebug($"Method leave: {nameof(AstronautDutyController)}.{nameof(GetAstronautDutiesByName)}");

                return this.GetResponse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(PersonController)}.{nameof(GetPersonByName)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ErrorMessages.READ_FAILED,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpPost("")]
        public async Task<IActionResult> CreatePerson([FromBody] string name)
        {
            _logger.LogDebug($"Method enter: {nameof(PersonController)}.{nameof(CreatePerson)}");

            try
            {
                var result = await _mediator.Send(new CreatePerson()
                {
                    PersonName = name
                });

                _logger.LogInformation($"Successfully created person {result.Id}.");
                _logger.LogDebug($"Method leave: {nameof(PersonController)}.{nameof(CreatePerson)}");

                return this.GetResponse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(PersonController)}.{nameof(CreatePerson)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ErrorMessages.WRITE_FAILED,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpPatch("")]
        public async Task<IActionResult> UpdatePerson([FromBody] string oldName, string newName)
        {
            _logger.LogDebug($"Method enter: {nameof(PersonController)}.{nameof(UpdatePerson)}");

            try
            {
                var result = await _mediator.Send(new UpdatePerson()
                {
                    OldName = oldName,
                    NewName = newName
                });

                _logger.LogInformation($"Successfully updated person {result.Id}.");
                _logger.LogDebug($"Method leave: {nameof(PersonController)}.{nameof(UpdatePerson)}");

                return this.GetResponse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(PersonController)}.{nameof(UpdatePerson)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ErrorMessages.WRITE_FAILED,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }
    }
}