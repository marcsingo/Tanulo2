using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Bll.Features.Lessons.Commands.BulkUpdateLessonsState;
using Tanulo2.Bll.Features.Lessons.Commands.DeleteLesson;
using Tanulo2.Bll.Features.Lessons.Commands.DeleteLessonSeries;
using Tanulo2.Bll.Features.Lessons.Commands.RegisterLesson;
using Tanulo2.Bll.Features.Lessons.Commands.RegisterLessonSeries;
using Tanulo2.Bll.Features.Lessons.Commands.UpdateAttendanceState;
using Tanulo2.Bll.Features.Lessons.Commands.UpdateLesson;
using Tanulo2.Bll.Features.Lessons.Commands.UpdateLessonSeries;
using Tanulo2.Bll.Features.Lessons.Queries.GetLessonById;
using Tanulo2.Bll.Features.Lessons.Queries.GetLessonsByStudentId;
using Tanulo2.Bll.Features.Lessons.Queries.GetLessonsInInterval;
using Tanulo2.Bll.Features.Lessons.Queries.GetStudentLessonsWithFilters;
using Tanulo2.Bll.Features.Lessons.Queries.GetUnpaidLessonsByStudents;
using Tanulo2.Bll.Features.Lessons.Queries.GetUnpaidLessonsByRelatives;
using Tanulo2.Bll.Features.Lessons.Commands.SendRemindersByDate;
using Tanulo2.Bll.Features.Notifications.Commands.SendLessonReminders;
using Tanulo2.Dal.Model;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class LessonsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IOwnershipChecker _ownership;

        public LessonsController(IMediator mediator, IOwnershipChecker ownership)
        {
            _mediator = mediator;
            _ownership = ownership;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> RegisterLesson([FromBody] RegisterLessonCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("series")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> RegisterLessonSeries([FromBody] RegisterLessonSeriesCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> UpdateLesson([FromRoute] int id, [FromBody] UpdateLessonCommandRequest request)
        {
            request.LessonId = id;
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPut("{id}/series")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> UpdateLessonSeries(
            [FromRoute] int id,
            [FromQuery] UpdateScope scope,
            [FromBody] UpdateLessonSeriesCommandRequest request)
        {
            request.LessonId = id;
            request.Scope = scope;
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> DeleteLesson([FromRoute] int id)
        {
            var result = await _mediator.Send(new DeleteLessonCommandRequest { LessonId = id });
            return Ok(result);
        }

        [HttpDelete("{id}/series")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> DeleteLessonSeries([FromRoute] int id, [FromQuery] DeleteLessonScope scope)
        {
            var result = await _mediator.Send(new DeleteLessonSeriesCommandRequest { LessonId = id, Scope = scope });
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(GetLessonByIdQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GetLessonByIdQueryResponse>> GetLessonById([FromRoute] int id)
        {
            var result = await _mediator.Send(new GetLessonByIdQueryRequest { Id = id });
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(List<LessonLookupDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<LessonLookupDto>>> GetLessonsInInterval(
            [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var result = await _mediator.Send(new GetLessonsInIntervalQueryRequest
            {
                StartDate = startDate,
                EndDate = endDate
            });
            return Ok(result);
        }

        [HttpGet("student/{studentId}")]
        [ProducesResponseType(typeof(List<StudentLessonDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<StudentLessonDto>>> GetLessonsByStudentId([FromRoute] int studentId)
        {
            if (!await _ownership.CanAccessStudentAsync(User, studentId))
                return Forbid();

            var result = await _mediator.Send(new GetLessonsByStudentIdQueryRequest { StudentId = studentId });
            return Ok(result);
        }

        [HttpGet("student/{studentId}/filter")]
        [ProducesResponseType(typeof(List<FilteredStudentLessonDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<FilteredStudentLessonDto>>> GetStudentLessonsWithFilters(
            [FromRoute] int studentId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] LessonState? state,
            [FromQuery] bool? isPaid)
        {
            if (!await _ownership.CanAccessStudentAsync(User, studentId))
                return Forbid();

            var result = await _mediator.Send(new GetStudentLessonsWithFiltersQueryRequest
            {
                StudentId = studentId,
                StartDate = startDate,
                EndDate = endDate,
                State = state,
                IsPaid = isPaid
            });
            return Ok(result);
        }

        [HttpPut("{lessonId}/student/{studentId}/state")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> UpdateAttendanceState(
            [FromRoute] int lessonId,
            [FromRoute] int studentId,
            [FromBody] LessonState state)
        {
            var result = await _mediator.Send(new UpdateAttendanceStateCommandRequest
            {
                LessonId = lessonId,
                StudentId = studentId,
                State = state
            });
            return Ok(result);
        }

        [HttpPut("bulk-state")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> BulkUpdateLessonsState([FromBody] BulkUpdateLessonsStateCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("send-reminders")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> SendReminders([FromBody] SendLessonRemindersCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("send-reminders/by-date")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> SendRemindersByDate([FromQuery] DateTime date)
        {
            var result = await _mediator.Send(new SendRemindersByDateCommandRequest { Date = date });
            return Ok(result);
        }

        [HttpGet("unpaid/students")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(List<StudentUnpaidLessonsDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<StudentUnpaidLessonsDto>>> GetUnpaidLessonsByStudents(
            [FromQuery] int? year, [FromQuery] int? month)
        {
            var result = await _mediator.Send(new GetUnpaidLessonsByStudentsQueryRequest { Year = year, Month = month });
            return Ok(result);
        }

        [HttpGet("unpaid/relatives")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(List<RelativeUnpaidLessonsDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RelativeUnpaidLessonsDto>>> GetUnpaidLessonsByRelatives(
            [FromQuery] int? year, [FromQuery] int? month)
        {
            var result = await _mediator.Send(new GetUnpaidLessonsByRelativesQueryRequest { Year = year, Month = month });
            return Ok(result);
        }
    }
}
