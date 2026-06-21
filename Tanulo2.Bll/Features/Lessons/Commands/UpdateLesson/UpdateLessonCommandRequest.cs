using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.UpdateLesson
{
    public class UpdateLessonCommandRequest : IRequest<int>
    {
        public int LessonId { get; set; }
        public DateTime? StartDate { get; set; }
        public int? Duration { get; set; }
        public int? Price { get; set; }
        public LessonState? State { get; set; }
        public string? MeetingLink { get; set; }
        public bool? AbsentMustPay { get; set; }
    }
}
