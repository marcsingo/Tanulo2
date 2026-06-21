using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Calendar.Queries.ExportCalendar
{
    public class ExportCalendarQueryHandler : IRequestHandler<ExportCalendarQueryRequest, string>
    {
        private readonly TanuloDBContext _context;

        public ExportCalendarQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(ExportCalendarQueryRequest request, CancellationToken cancellationToken)
        {
            var lessons = await _context.Lessons
                .AsNoTracking()
                .Include(l => l.Attendances)
                    .ThenInclude(a => a.Student)
                .Include(l => l.Group)
                .OrderBy(l => l.StartDate)
                .ToListAsync(cancellationToken);

            var calendar = new Ical.Net.Calendar();

            calendar.Method = "PUBLISH";
            calendar.AddProperty("X-WR-CALNAME", "Tanulók naptára");
            calendar.AddProperty("X-WR-TIMEZONE", "Europe/Budapest");

            var budapestTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest");

            foreach (var lesson in lessons)
            {
                var start = lesson.StartDate;
                var end = start.AddMinutes(lesson.LessonInfo.Duration);
                var title = GetTitle(lesson);
                var description = GetDescription(lesson);

                var startUtc = TimeZoneInfo.ConvertTimeToUtc(start, budapestTz);
                var endUtc = TimeZoneInfo.ConvertTimeToUtc(end, budapestTz);

                var calEvent = new CalendarEvent
                {
                    Uid = $"lesson-{lesson.Id}@tanulo-app",
                    Summary = title,
                    DtStart = new CalDateTime(startUtc),
                    DtEnd = new CalDateTime(endUtc),
                    Description = description,
                };

                if (!string.IsNullOrWhiteSpace(lesson.LessonInfo.MeetingLink))
                {
                    calEvent.Location = lesson.LessonInfo.MeetingLink;
                    if (System.Uri.TryCreate(lesson.LessonInfo.MeetingLink, System.UriKind.Absolute, out var meetingUri))
                        calEvent.Url = meetingUri;
                }

                calendar.Events.Add(calEvent);
            }

            var serializer = new CalendarSerializer();
            return serializer.SerializeToString(calendar);
        }

        private static string GetTitle(Lesson lesson)
        {
            if (lesson.GroupId.HasValue)
                return lesson.Group?.Name ?? "Csoportos óra";

            if (lesson.Attendances.Count == 1)
            {
                var s = lesson.Attendances.First().Student;
                return $"{s.PersonInfo.LastName} {s.PersonInfo.FirstName}";
            }

            return lesson.Attendances.Count > 1 ? "Ad-hoc csoport" : "Üres óra";
        }

        private static string GetDescription(Lesson lesson)
        {
            var sb = new StringBuilder();

            var names = lesson.Attendances
                .Select(a => $"{a.Student.PersonInfo.LastName} {a.Student.PersonInfo.FirstName}")
                .ToList();

            if (names.Any())
                sb.AppendLine("Tanulók: " + string.Join(", ", names));

            return sb.ToString().TrimEnd();
        }
    }
}
