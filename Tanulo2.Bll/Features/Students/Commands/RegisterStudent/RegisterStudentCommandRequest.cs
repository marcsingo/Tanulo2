using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Commands.RegisterStudent
{
    public class RegisterStudentCommandRequest : IRequest<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;

        public int? RelativeId {  get; set; }

        public string ZipCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;

        public int BillingAccountInitialBalance { get; set; } = 0;

        public int LessonDuration { get; set; }
        public int LessonPrice { get; set; }
        public string MeetingLink { get; set; } = string.Empty;
        public bool AbsentMustPay { get; set; }
    }
}
