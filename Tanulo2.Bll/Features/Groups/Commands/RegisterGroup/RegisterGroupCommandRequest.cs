using MediatR;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Groups.Commands.RegisterGroup
{
    public class RegisterGroupCommandRequest : IRequest<int>
    {
        public List<int> StudentIds { get; set; } = new();

        // LessonInfo adatok
        public string Name { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int Price { get; set; }
        public string MeetingLink { get; set; } = string.Empty;
        public bool AbsentMustPay { get; set; }
    }
}