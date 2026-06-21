using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Commands.UpdateSettings
{
    public class UpdateSettingsCommandHandler : IRequestHandler<UpdateSettingsCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public UpdateSettingsCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateSettingsCommandRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings
                .Include(s => s.CalendarLinks)
                .FirstOrDefaultAsync(cancellationToken);

            if (settings == null)
            {
                settings = new SystemSettings();
                _context.SystemSettings.Add(settings);
            }

            settings.DefaultLessonDuration = request.DefaultLessonDuration;
            settings.DefaultLessonPrice = request.DefaultLessonPrice;
            settings.DefaultAbsentMustPay = request.DefaultAbsentMustPay;
            settings.NotificationEmailSubject = request.NotificationEmailSubject;
            settings.NotificationEmailBody = request.NotificationEmailBody;
            settings.PaymentNotificationSubject = request.PaymentNotificationSubject;
            settings.PaymentNotificationBody = request.PaymentNotificationBody;
            settings.DailyReminderTime = request.DailyReminderTime;

            _context.CalendarLinks.RemoveRange(settings.CalendarLinks);
            settings.CalendarLinks = request.CalendarLinks
                .Select(url => new CalendarLink { Url = url })
                .ToList();

            if (request.TeacherUsername != null)
                settings.TeacherUsername = request.TeacherUsername;

            if (!string.IsNullOrEmpty(request.TeacherPassword))
                settings.TeacherPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.TeacherPassword);

            await _context.SaveChangesAsync(cancellationToken);
            return settings.Id;
        }
    }
}
