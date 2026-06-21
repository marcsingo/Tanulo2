using MediatR;
using System;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetStudentLessonsWithFilters
{
    public class GetStudentLessonsWithFiltersQueryRequest : IRequest<List<FilteredStudentLessonDto>>
    {
        public int StudentId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public LessonState? State { get; set; }
        public bool? IsPaid { get; set; }
    }

    public class FilteredStudentLessonDto
    {
        public int LessonId { get; set; }
        public DateTime StartDate { get; set; }
        public int Duration { get; set; }
        public int Price { get; set; }
        public LessonState State { get; set; }
        public bool IsPaid { get; set; }
        public bool IsGroup { get; set; }
    }
}