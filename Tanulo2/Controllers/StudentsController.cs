using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tanulo2.ApiService.Infrastructure;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Bll.Features.Students.Commands.ArchiveStudent;
using Tanulo2.Bll.Features.Students.Commands.UpdateStudent;
using Tanulo2.Bll.Features.Students.Commands.RegisterStudent;
using Tanulo2.Bll.Features.Students.Queries.GetAllStudent;
using Tanulo2.Bll.Features.Students.Queries.GetStudentById;
using Tanulo2.Bll.Features.Students.Commands.DeleteStudent;
using Tanulo2.Bll.Features.Students.Queries.SearchStudent;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IOwnershipChecker _ownership;

        public StudentsController(IMediator mediator, IOwnershipChecker ownership)
        {
            _mediator = mediator;
            _ownership = ownership;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<int>> RegisterStudent([FromBody] RegisterStudentCommandRequest command)
        {
            int newStudent = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetStudentById), new { id = newStudent }, newStudent);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentById(int id)
        {
            if (!await _ownership.CanAccessStudentAsync(User, id))
                return Forbid();

            var query = new GetStudentByIdQuery { Id = id };
            var studentDto = await _mediator.Send(query);
            if (studentDto == null) return NotFound();
            return Ok(studentDto);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _mediator.Send(new GetAllStudentQuery());
            return Ok(students);
        }

        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(SearchStudentQueryResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<SearchStudentQueryResponse>> SearchStudent([FromQuery] SearchStudentQueryRequest request)
        {
            var res = await _mediator.Send(request);
            return Ok(res);
        }

        [HttpPatch("{id}/archive")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ArchiveStudent(int id)
        {
            var res = await _mediator.Send(new ArchiveStudentCommandRequest { Id = id, Archive = true, Recursively = false });
            return Ok(res);
        }

        [HttpPatch("{id}/archive/recursively")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ArchiveStudentRecursively(int id)
        {
            var res = await _mediator.Send(new ArchiveStudentCommandRequest { Id = id, Archive = true, Recursively = true });
            return Ok(res);
        }

        [HttpPatch("{id}/unarchive")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnarchiveStudent(int id)
        {
            var res = await _mediator.Send(new ArchiveStudentCommandRequest { Id = id, Archive = false, Recursively = true });
            return Ok(res);
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateStudentData(int id, [FromBody] UpdateStudentDataCommandRequest command)
        {
            if (id != command.Id)
                return BadRequest("Az URL-ben szereplő ID és a kérésben szereplő ID nem egyezik.");
            var res = await _mediator.Send(command);
            return Ok(res);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var res = await _mediator.Send(new DeleteStudentCommandRequest { Id = id });
            return Ok(res);
        }
    }
}
