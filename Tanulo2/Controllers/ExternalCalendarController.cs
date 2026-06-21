using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tanulo2.Bll.Features.Settings.Queries.GetExternalCalendarEvents;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ExternalCalendarController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExternalCalendarController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<ExternalCalendarEventDto>>> GetEvents(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var result = await _mediator.Send(new GetExternalCalendarEventsQueryRequest
            {
                StartDate = startDate,
                EndDate = endDate
            });

            return Ok(result);
        }
    }
}
