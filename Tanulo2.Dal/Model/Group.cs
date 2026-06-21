using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class Group : BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public LessonInfo LessonInfo { get; set; } = null!;
        public ICollection<Lesson> GroupLessons { get; set; } = new List<Lesson>();
    }
}
