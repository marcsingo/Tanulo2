using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Relatives.Commands.UpdateRelative
{
    public class UpdateRelativeCommandRequest : IRequest<int>
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Comment { get; set; }
        public bool? AskForLessonStartNotification { get; set; }
        
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }


    }
}
