using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tanulo2.Bll.Features.Auth.Queries;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("teacher-login")]
        [ProducesResponseType(typeof(LoginQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<LoginQueryResponse>> TeacherLogin([FromBody] TeacherLoginQueryRequest request)
        {
            try
            {
                return Ok(await _mediator.Send(request));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [HttpPost("student-login")]
        [ProducesResponseType(typeof(LoginQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<LoginQueryResponse>> StudentLogin([FromBody] StudentLoginQueryRequest request)
        {
            try
            {
                return Ok(await _mediator.Send(request));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [HttpPost("relative-login")]
        [ProducesResponseType(typeof(LoginQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<LoginQueryResponse>> RelativeLogin([FromBody] RelativeLoginQueryRequest request)
        {
            try
            {
                return Ok(await _mediator.Send(request));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }
    }
}
