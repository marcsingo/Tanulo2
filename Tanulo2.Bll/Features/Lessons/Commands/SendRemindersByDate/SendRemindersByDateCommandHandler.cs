using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Bll.EmailService;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.SendRemindersByDate
{
    public class SendRemindersByDateCommandHandler : IRequestHandler<SendRemindersByDateCommandRequest, int>
    {
        private readonly TanuloDBContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<SendRemindersByDateCommandHandler> _logger;

        public SendRemindersByDateCommandHandler(TanuloDBContext context, IEmailService emailService, ILogger<SendRemindersByDateCommandHandler> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<int> Handle(SendRemindersByDateCommandRequest request, CancellationToken cancellationToken)
        {
            var day = request.Date.Date;

            var settings = await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            var subjectTemplate = settings?.NotificationEmailSubject ?? string.Empty;
            var bodyTemplate = settings?.NotificationEmailBody ?? string.Empty;

            if (string.IsNullOrWhiteSpace(subjectTemplate) || string.IsNullOrWhiteSpace(bodyTemplate))
                _logger.LogWarning("[SendRemindersByDate] Az értesítési email sablon nincs beállítva.");

            var lessons = await _context.Lessons
                .Where(l => l.StartDate >= day && l.StartDate < day.AddDays(1))
                .Include(l => l.Attendances)
                    .ThenInclude(a => a.Student)
                        .ThenInclude(s => s.PersonInfo)
                .Include(l => l.Attendances)
                    .ThenInclude(a => a.Student)
                        .ThenInclude(s => s.Relative)
                            .ThenInclude(r => r.PersonInfo)
                .ToListAsync(cancellationToken);

            _logger.LogInformation("[SendRemindersByDate] {Date}: {Count} óra található.", day.ToString("yyyy-MM-dd"), lessons.Count);

            int sentCount = 0;

            foreach (var lesson in lessons)
            {
                var scheduledAttendances = lesson.Attendances
                    .Where(a => a.State == LessonState.Scheduled)
                    .ToList();

                string lessonTime = lesson.StartDate.ToString("yyyy. MM. dd. HH:mm");
                bool emailSentForLesson = false;

                foreach (var attendance in scheduledAttendances)
                {
                    var studentInfo = attendance.Student.PersonInfo;
                    var relative = attendance.Student.Relative;

                    var studentEmail = studentInfo.EmailAddress?.Trim() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(studentEmail))
                    {
                        var subject = FillTemplate(subjectTemplate, studentInfo.FirstName, studentInfo.LastName, lessonTime, lesson.LessonInfo.MeetingLink);
                        var body = FillTemplate(bodyTemplate, studentInfo.FirstName, studentInfo.LastName, lessonTime, lesson.LessonInfo.MeetingLink);
                        try
                        {
                            await _emailService.SendEmailAsync(studentEmail, subject, body, cancellationToken);
                            sentCount++;
                            emailSentForLesson = true;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "[SendRemindersByDate] Email küldés sikertelen: {Email}", studentEmail);
                        }
                    }

                    var relativeEmail = relative?.PersonInfo.EmailAddress?.Trim() ?? string.Empty;
                    if (relative != null && relative.AskForLessonStartNotification == true && !string.IsNullOrWhiteSpace(relativeEmail))
                    {
                        var relativeSubject = FillTemplate(subjectTemplate, relative.PersonInfo.FirstName, relative.PersonInfo.LastName, lessonTime, lesson.LessonInfo.MeetingLink);
                        var relativeBody = FillTemplate(bodyTemplate, relative.PersonInfo.FirstName, relative.PersonInfo.LastName, lessonTime, lesson.LessonInfo.MeetingLink);
                        try
                        {
                            await _emailService.SendEmailAsync(relativeEmail, relativeSubject, relativeBody, cancellationToken);
                            sentCount++;
                            emailSentForLesson = true;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "[SendRemindersByDate] Hozzátartozó email küldés sikertelen: {Email}", relativeEmail);
                        }
                    }
                }

                if (emailSentForLesson)
                    lesson.SentNotificationCount++;
            }

            if (sentCount > 0)
                await _context.SaveChangesAsync(cancellationToken);

            return sentCount;
        }

        private static string FillTemplate(string template, string firstName, string lastName, string lessonTime, string meetingLink)
        {
            return template
                .Replace("{keresztnév}", firstName)
                .Replace("{vezetéknév}", lastName)
                .Replace("{időpont}", lessonTime)
                .Replace("{link}", meetingLink);
        }
    }
}
