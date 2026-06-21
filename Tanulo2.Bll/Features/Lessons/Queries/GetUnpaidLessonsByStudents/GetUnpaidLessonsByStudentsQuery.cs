using MediatR;
using System;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetUnpaidLessonsByStudents
{
    public class GetUnpaidLessonsByStudentsQueryRequest : IRequest<List<StudentUnpaidLessonsDto>>
    {
        public int? Year { get; set; }
        public int? Month { get; set; }
    }

    public class StudentUnpaidLessonsDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public List<UnpaidLessonDto> Lessons { get; set; } = new();
    }

    public class UnpaidLessonDto
    {
        public int LessonId { get; set; }
        public DateTime StartDate { get; set; }
        public int Price { get; set; }
        public LessonState State { get; set; }
    }
}
