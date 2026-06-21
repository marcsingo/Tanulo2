using MediatR;
using System;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetLessonById
{
    public class GetLessonByIdQueryRequest : IRequest<GetLessonByIdQueryResponse>
    {
        public int Id { get; set; }
    }

    public class GetLessonByIdQueryResponse
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public int Duration { get; set; }
        public int Price { get; set; }
        public string MeetingLink { get; set; } = string.Empty;
        public bool AbsentMustPay { get; set; }

        public int? GroupId { get; set; }
        public int? LessonSeriesId { get; set; }

        public List<LessonAttendanceDto> Attendances { get; set; } = new();
    }

    public class LessonAttendanceDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public LessonState State { get; set; }
        public bool IsPaid { get; set; }
        public int? CustomPrice { get; set; }
    }
}