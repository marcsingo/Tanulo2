using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Bll.Features.Relatives.Commands.DeleteRelative;
using Tanulo2.Bll.Features.Relatives.Commands.RegisterRelative;
using Tanulo2.Bll.Features.Relatives.Commands.UpdateRelative;
using Tanulo2.Bll.Features.Relatives.Queries.GetAllRelative;
using Tanulo2.Bll.Features.Relatives.Queries.GetAllRelativeById;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class RelativesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IOwnershipChecker _ownership;

        public RelativesController(IMediator mediator, IOwnershipChecker ownership)
        {
            _mediator = mediator;
            _ownership = ownership;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<int>> RegisterRelative([FromBody] RegisterRelativeCommandRequest request)
        {
            int relative = await _mediator.Send(request);
            return CreatedAtAction(nameof(GetRelativeById), new { id = relative }, relative);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetRelativeById(int id)
        {
            if (!await _ownership.CanAccessRelativeAsync(User, id))
                return Forbid();

            var relative = await _mediator.Send(new GetRelativeByIdQueryRequest { Id = id });
            return Ok(relative);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllRelatives([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            return Ok(await _mediator.Send(new GetAllRelativeQueryRequest()));
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateRelative(int id, [FromBody] UpdateRelativeCommandRequest command)
        {
            if (id != command.Id)
                return BadRequest("Az URL-ben szereplő ID és a kérésben szereplő ID nem egyezik.");
            var res = await _mediator.Send(command);
            return Ok(res);
        }

        [HttpPatch("{id}/archive")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> ArchiveRelative(int id)
        {
            return StatusCode(501, "Archiválás implementációra vár a BLL-ben.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteRelative(int id)
        {
            var res = await _mediator.Send(new DeleteRelativeCommandRequest { Id = id });
            return Ok(res);
        }
    }
}
