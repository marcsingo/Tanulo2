using MediatR;
using System;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetLessonsByStudentId
{
    public class GetLessonsByStudentIdQueryRequest : IRequest<List<StudentLessonDto>>
    {
        public int StudentId { get; set; }
    }

    public class StudentLessonDto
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