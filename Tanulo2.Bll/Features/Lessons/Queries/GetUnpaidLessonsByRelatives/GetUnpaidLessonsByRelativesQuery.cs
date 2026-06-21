using MediatR;
using System;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetUnpaidLessonsByRelatives
{
    public class GetUnpaidLessonsByRelativesQueryRequest : IRequest<List<RelativeUnpaidLessonsDto>>
    {
        public int? Year { get; set; }
        public int? Month { get; set; }
    }

    public class RelativeUnpaidLessonsDto
    {
        public int RelativeId { get; set; }
        public string RelativeName { get; set; } = string.Empty;
        public List<StudentUnpaidSummaryDto> Students { get; set; } = new();
    }

    public class StudentUnpaidSummaryDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public List<RelativeUnpaidLessonDto> Lessons { get; set; } = new();
    }

    public class RelativeUnpaidLessonDto
    {
        public int LessonId { get; set; }
        public DateTime StartDate { get; set; }
        public int Price { get; set; }
        public LessonState State { get; set; }
    }
}
