using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class Attendance : BaseEntity
    {
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; } = null!;

        public int StudentId { get; set; }
        public Student Student {  get; set; } = null!;

        public LessonState State { get; set; } = LessonState.Scheduled;
        public bool IsPaid { get; set; } = false;

        public int? CustomPrice { get; set; }
    }
}
