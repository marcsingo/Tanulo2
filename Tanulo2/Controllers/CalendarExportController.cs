using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Threading.Tasks;
using Tanulo2.Bll.Features.Calendar.Queries.ExportCalendar;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/calendar")]
    [AllowAnonymous]
    public class CalendarExportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CalendarExportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("export.ics")]
        public async Task<IActionResult> ExportCalendar()
        {
            var icalContent = await _mediator.Send(new ExportCalendarQueryRequest());
            var bytes = Encoding.UTF8.GetBytes(icalContent);
            return File(bytes, "text/calendar; charset=utf-8", "tanulo-naptar.ics");
        }
    }
}
