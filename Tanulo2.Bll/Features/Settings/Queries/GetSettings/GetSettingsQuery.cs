using MediatR;
using System;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Settings.Queries.GetSettings
{
    public class GetSettingsQueryRequest : IRequest<SettingsDto>
    {
    }

    public class SettingsDto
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

        // Google OAuth — a secret és a refresh token soha nem kerül vissza a kliensnek
        public string? GoogleClientId { get; set; }
        public string? GoogleRedirectUri { get; set; }
        public bool GoogleConnected { get; set; }

        // Tanár bejelentkezési adatok — a jelszó hash soha nem kerül vissza a kliensnek
        public string? TeacherUsername { get; set; }
        public bool TeacherPasswordSet { get; set; }
    }
}
