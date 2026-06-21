using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class Student : BaseEntity
    {
        public PersonInfo PersonInfo { get; set; } = null!;
        public LessonInfo LessonInfo { get; set; } = null!;
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public int? RelativeId { get; set; }
        public Relative? Relative { get; set; } = null;
        public int BillingAccountId { get; set; }
        public BillingAccount BillingAccount { get; set; } = null!;
    }
}
