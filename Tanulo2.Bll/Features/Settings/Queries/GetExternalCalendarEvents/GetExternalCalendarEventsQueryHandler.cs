using IcalCalendar = Ical.Net.Calendar;
using Ical.Net.DataTypes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Queries.GetExternalCalendarEvents
{
    public class GetExternalCalendarEventsQueryHandler
        : IRequestHandler<GetExternalCalendarEventsQueryRequest, List<ExternalCalendarEventDto>>
    {
        private readonly TanuloDBContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<GetExternalCalendarEventsQueryHandler> _logger;

        public GetExternalCalendarEventsQueryHandler(
            TanuloDBContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<GetExternalCalendarEventsQueryHandler> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<List<ExternalCalendarEventDto>> Handle(
            GetExternalCalendarEventsQueryRequest request,
            CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings
                .AsNoTracking()
                .Include(s => s.CalendarLinks)
                .FirstOrDefaultAsync(cancellationToken);

            if (settings == null || settings.CalendarLinks.Count == 0)
                return new List<ExternalCalendarEventDto>();

            var results = new List<ExternalCalendarEventDto>();
            var client = _httpClientFactory.CreateClient("ical");

            foreach (var link in settings.CalendarLinks)
            {
                try
                {
                    var uri = new Uri(link.Url);
                    var icsContent = await client.GetStringAsync(uri, cancellationToken);
                    var calendar = IcalCalendar.Load(icsContent);

                    foreach (var calEvent in calendar.Events)
                    {
                        var isRecurring = calEvent.RecurrenceRules is { Count: > 0 };

                        // Egész napos eseményeket kihagyjuk (nincs időpont, csak dátum)
                        if (calEvent.DtStart?.HasTime != true) continue;

                        if (isRecurring)
                        {
                            var originalStart = calEvent.DtStart.AsUtc;
                            var originalEnd = calEvent.DtEnd?.HasTime == true
                                ? calEvent.DtEnd.AsUtc
                                : originalStart.AddHours(1);
                            var duration = originalEnd - originalStart;

                            var startCal = new CalDateTime(request.StartDate);
                            var occurrences = calEvent.GetOccurrences(startCal)
                                .TakeWhile(occ => occ.Period.StartTime.HasTime &&
                                                  occ.Period.StartTime.AsUtc < request.EndDate);

                            foreach (var occ in occurrences)
                            {
                                if (!occ.Period.StartTime.HasTime) continue;
                                var occStart = occ.Period.StartTime.AsUtc;
                                results.Add(new ExternalCalendarEventDto
                                {
                                    Title = calEvent.Summary ?? string.Empty,
                                    StartDate = occStart,
                                    EndDate = occStart.Add(duration),
                                    Description = calEvent.Description,
                                    Location = calEvent.Location,
                                    SourceUrl = link.Url
                                });
                            }
                        }
                        else
                        {
                            var eventStart = calEvent.DtStart.AsUtc;
                            var eventEnd = calEvent.DtEnd?.HasTime == true
                                ? calEvent.DtEnd.AsUtc
                                : eventStart.AddHours(1);

                            if (eventStart < request.EndDate && eventEnd > request.StartDate)
                            {
                                results.Add(new ExternalCalendarEventDto
                                {
                                    Title = calEvent.Summary ?? string.Empty,
                                    StartDate = eventStart,
                                    EndDate = eventEnd,
                                    Description = calEvent.Description,
                                    Location = calEvent.Location,
                                    SourceUrl = link.Url
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch or parse iCal from {Url}", link.Url);
                }
            }

            results.Sort((a, b) => a.StartDate.CompareTo(b.StartDate));
            return results;
        }
    }
}
