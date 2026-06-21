using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Queries.GetStudentById
{
    public class GetStudentByIdQueryResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public int? RelativeId { get; set; }
        public List<int> AttendanceIds { get; set; } = new();
        public int BillingAccountId { get; set; }
        public int LessonDuration { get; set; }
        public int LessonPrice { get; set; }
        public string LessonMeetingLink { get; set; } = string.Empty;
        public bool LessonAbsentMustPay { get; set; }
        public bool IsArchived { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }

        public static Expression<Func<Student, GetStudentByIdQueryResponse>> Projection => s => new GetStudentByIdQueryResponse
        {

            Id = s.Id,
            FirstName = s.PersonInfo.FirstName,
            LastName = s.PersonInfo.LastName,
            EmailAddress = s.PersonInfo.EmailAddress,
            PhoneNumber = s.PersonInfo.PhoneNumber,
            Comment = s.PersonInfo.Comment,
            RelativeId = s.RelativeId,
            AttendanceIds = s.Attendances.Select(x => x.Id).ToList(),
            BillingAccountId = s.BillingAccountId,
            LessonDuration = s.LessonInfo.Duration,
            LessonPrice = s.LessonInfo.Price,
            LessonMeetingLink = s.LessonInfo.MeetingLink,
            LessonAbsentMustPay = s.LessonInfo.AbsentMustPay,
            IsArchived = s.IsArchived,
            CreatedAt = s.CreatedAt,
            LastUpdatedAt = s.LastUpdatedAt,
        };
    }
}
