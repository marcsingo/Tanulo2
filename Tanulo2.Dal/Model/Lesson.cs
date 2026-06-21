using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public enum LessonState
    {
        Scheduled,
        Completed,
        Cancelled,
        Absent
    }
    public class Lesson : BaseEntity
    {
        public required DateTime StartDate { get; set; }
        public LessonInfo LessonInfo { get; set; } = null!;
        public int SentNotificationCount { get; set; } = 0;
        
        public int? GroupId { get; set; }
        public Group? Group { get; set; }

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        public int? LessonSeriesId { get; set; }
        public LessonSeries? LessonSeries { get; set; }
    }
}
