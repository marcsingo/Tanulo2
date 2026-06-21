using MediatR;
using System;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Settings.Commands.UpdateSettings
{
    public class UpdateSettingsCommandRequest : IRequest<int>
    {
        public int DefaultLessonDuration { get; set; }
        public int DefaultLessonPrice { get; set; }
        public bool DefaultAbsentMustPay { get; set; }
        public string NotificationEmailSubject { get; set; } = string.Empty;
        public string NotificationEmailBody { get; set; } = string.Empty;
        public string PaymentNotificationSubject { get; set; } = string.Empty;
        public string PaymentNotificationBody { get; set; } = string.Empty;
        public List<string> CalendarLinks { get; set; } = new();
        public TimeOnly? DailyReminderTime { get; set; }

        // Tanár bejelentkezési adatok — null = nem változik
        public string? TeacherUsername { get; set; }
        public string? TeacherPassword { get; set; }
    }
}
