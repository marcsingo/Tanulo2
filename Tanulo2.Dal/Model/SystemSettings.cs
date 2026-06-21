using System.Collections.Generic;

namespace Tanulo2.Dal.Model
{
    public class SystemSettings
    {
        public int Id { get; set; }

        public int DefaultLessonDuration { get; set; }
        public int DefaultLessonPrice { get; set; }
        public bool DefaultAbsentMustPay { get; set; }

        public string NotificationEmailSubject { get; set; } = string.Empty;
        public string NotificationEmailBody { get; set; } = string.Empty;

        public string PaymentNotificationSubject { get; set; } = string.Empty;
        public string PaymentNotificationBody { get; set; } = string.Empty;

        public ICollection<CalendarLink> CalendarLinks { get; set; } = new List<CalendarLink>();

        public TimeOnly? DailyReminderTime { get; set; }

        // Google OAuth 2.0
        public string? GoogleClientId { get; set; }
        public string? GoogleClientSecret { get; set; }
        public string? GoogleRefreshToken { get; set; }
        public string? GoogleRedirectUri { get; set; }

        // Tanár (adminisztrátor) bejelentkezési adatok
        public string? TeacherUsername { get; set; }
        public string? TeacherPasswordHash { get; set; }
    }

    public class CalendarLink
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int SystemSettingsId { get; set; }
    }
}
