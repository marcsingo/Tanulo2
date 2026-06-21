using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Commands.UpdateStudent
{
    public class UpdateStudentDataCommandRequest : IRequest<int>
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; } 
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        public string? Comment { get; set; }

        public int? RelativeId { get; set; }
        public bool? DetachRelative { get; set; }

        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }

        public int? LessonDuration { get; set; }
        public int? LessonPrice { get; set; }
        public string? LessonMeetingLink { get; set; }
        public bool? LessonAbsentMustPay { get; set; }
    }
}
