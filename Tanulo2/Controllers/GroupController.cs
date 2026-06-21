using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Tanulo2.Bll.Features.Groups.Commands.ArchiveGroup;
using Tanulo2.Bll.Features.Groups.Commands.DeleteGroup;
using Tanulo2.Bll.Features.Groups.Commands.RegisterGroup;
using Tanulo2.Bll.Features.Groups.Commands.UpdateGroup;
using Tanulo2.Bll.Features.Groups.Queries.GetGroups;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class GroupsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GroupsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> RegisterGroup([FromBody] RegisterGroupCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPatch("{id}/archive")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> ArchiveGroup([FromRoute] int id, [FromQuery] bool isRecursive = false)
        {
            var request = new ArchiveGroupCommandRequest
            {
                GroupId = id,
                IsRecursive = isRecursive
            };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> DeleteGroup([FromRoute] int id, [FromQuery] bool isRecursive = false)
        {
            var request = new DeleteGroupCommandRequest
            {
                GroupId = id,
                IsRecursive = isRecursive
            };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> UpdateGroup([FromRoute] int id, [FromBody] UpdateGroupCommandRequest request)
        {
            request.GroupId = id;
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(GetGroupsQueryResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetGroupsQueryResponse>> GetGroups(
            [FromQuery] string? searchTerm,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var request = new GetGroupsQueryRequest
            {
                SearchTerm = searchTerm
            };
            var result = await _mediator.Send(request);
            return Ok(result);
        }
    }
}