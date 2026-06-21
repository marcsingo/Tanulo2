using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Queries.GetSettings
{
    public class GetSettingsQueryHandler : IRequestHandler<GetSettingsQueryRequest, SettingsDto>
    {
        private readonly TanuloDBContext _context;

        public GetSettingsQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<SettingsDto> Handle(GetSettingsQueryRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings
                .AsNoTracking()
                .Include(s => s.CalendarLinks)
                .FirstOrDefaultAsync(cancellationToken);

            if (settings == null)
                return new SettingsDto();

            return new SettingsDto
            {
                DefaultLessonDuration = settings.DefaultLessonDuration,
                DefaultLessonPrice = settings.DefaultLessonPrice,
                DefaultAbsentMustPay = settings.DefaultAbsentMustPay,
                NotificationEmailSubject = settings.NotificationEmailSubject,
                NotificationEmailBody = settings.NotificationEmailBody,
                PaymentNotificationSubject = settings.PaymentNotificationSubject,
                PaymentNotificationBody = settings.PaymentNotificationBody,
                CalendarLinks = settings.CalendarLinks.Select(c => c.Url).ToList(),
                DailyReminderTime = settings.DailyReminderTime,
                GoogleClientId = settings.GoogleClientId,
                GoogleRedirectUri = settings.GoogleRedirectUri,
                GoogleConnected = !string.IsNullOrEmpty(settings.GoogleRefreshToken),
                TeacherUsername = settings.TeacherUsername,
                TeacherPasswordSet = !string.IsNullOrEmpty(settings.TeacherPasswordHash)
            };
        }
    }
}
