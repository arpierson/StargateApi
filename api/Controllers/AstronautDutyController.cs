using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using StargateAPI.CustomExceptions;
using System.Net;

namespace StargateAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AstronautDutyController(IMediator mediator, ILogger<AstronautDutyController> logger) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
        private readonly ILogger<AstronautDutyController> _logger = logger;

        [HttpGet("{name}")]
        public async Task<IActionResult> GetAstronautDutiesByName(string name)
        {
            _logger.LogDebug($"Method enter: {nameof(AstronautDutyController)}.{nameof(GetAstronautDutiesByName)}");

            try
            {
                var result = await _mediator.Send(new GetAstronautDutiesByName()
                {
                    PersonName = name
                });

                _logger.LogInformation($"Successfully retrieved Astronaut Duties for {result.Person?.Name}");
                _logger.LogDebug($"Method leave: {nameof(AstronautDutyController)}.{nameof(GetAstronautDutiesByName)}");

                return this.GetResponse(result);
            }
            catch (Exception ex) when (ex is PersonNotFoundException || ex is DuplicateDutyException)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(AstronautDutyController)}.{nameof(GetAstronautDutiesByName)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.OK
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(AstronautDutyController)}.{nameof(GetAstronautDutiesByName)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateAstronautDuty([FromBody] CreateAstronautDuty request)
        {
            _logger.LogDebug($"Method enter: {nameof(AstronautDutyController)}.{nameof(CreateAstronautDuty)}");

            try
            {
                var result = await _mediator.Send(request);

                _logger.LogInformation($"Successfully created Astronaut Duty for {request.PersonName}");
                _logger.LogDebug($"Method leave: {nameof(AstronautDutyController)}.{nameof(CreateAstronautDuty)}");

                return this.GetResponse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.GetType()} in {nameof(AstronautDutyController)}.{nameof(CreateAstronautDuty)}");

                return this.GetResponse(new BaseResponse()
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }
    }
}