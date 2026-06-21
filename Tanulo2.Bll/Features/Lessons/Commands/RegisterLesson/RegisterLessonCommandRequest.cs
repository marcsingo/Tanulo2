using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Lessons.Commands.RegisterLesson
{
    public class RegisterLessonCommandRequest : IRequest<int>
    {
        public List<int>? StudentIds { get; set; }
        public int? GroupId { get; set; }

        public DateTime StartDate { get; set; }
        public int? Duration { get; set; }
        public int? Price { get; set; }
        public string? MeetingLink { get; set; }
        public bool? AbsentMustPay { get; set; }

    }
}
