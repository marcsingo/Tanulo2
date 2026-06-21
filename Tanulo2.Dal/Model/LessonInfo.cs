using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class LessonInfo
    {
        public int Duration { get; set; }
        public int Price { get; set; }
        public string MeetingLink { get; set; } = "";
        public bool AbsentMustPay { get; set; } = false;
    }
}
