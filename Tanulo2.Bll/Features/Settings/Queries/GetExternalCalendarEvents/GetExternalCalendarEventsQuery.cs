using MediatR;
using System;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Settings.Queries.GetExternalCalendarEvents
{
    public class GetExternalCalendarEventsQueryRequest : IRequest<List<ExternalCalendarEventDto>>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class ExternalCalendarEventDto
    {
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string SourceUrl { get; set; } = string.Empty;
    }
}
