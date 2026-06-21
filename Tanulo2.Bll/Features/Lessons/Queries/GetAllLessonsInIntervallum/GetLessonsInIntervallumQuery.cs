using MediatR;
using System;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetLessonsInInterval
{
    public class GetLessonsInIntervalQueryRequest : IRequest<List<LessonLookupDto>>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class LessonLookupDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsGroup { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AttendanceCount { get; set; }

        public int Duration { get; set; }
        public int Price { get; set; }
        public string MeetingLink { get; set; } = string.Empty;
        public bool AbsentMustPay { get; set; }

        public int? GroupId { get; set; }
        public string? GroupName { get; set; }
        public int? LessonSeriesId { get; set; }
        public int SentNotificationCount { get; set; }

        public List<LessonAttendanceDetailDto> Attendances { get; set; } = new();
    }

    public class LessonAttendanceDetailDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public LessonState State { get; set; }
        public bool IsPaid { get; set; }
        public int? CustomPrice { get; set; }
    }
}
