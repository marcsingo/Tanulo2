using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public  class Relative : BaseEntity
    {
        public PersonInfo PersonInfo { get; set; } = null!;
        public bool? AskForLessonStartNotification { get; set; } = false;
        public ICollection<Student> Students { get; set; } = new List<Student>();

        public int BillingAccountId { get; set; }
        public BillingAccount BillingAccount { get; set; } = null!;

    }
}
