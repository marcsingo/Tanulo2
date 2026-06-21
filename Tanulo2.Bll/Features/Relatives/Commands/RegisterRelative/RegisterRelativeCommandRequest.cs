using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Relatives.Commands.RegisterRelative
{
    public class RegisterRelativeCommandRequest : IRequest<int>
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Comment { get; set; }

        public bool AskForLessonStartNotification { get; set; }

        public string ZipCode { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;

    }
}
