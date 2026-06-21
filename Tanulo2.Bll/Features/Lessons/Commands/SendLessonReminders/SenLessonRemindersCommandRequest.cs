using MediatR;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Notifications.Commands.SendLessonReminders
{
    public class SendLessonRemindersCommandRequest : IRequest<int>
    {
        public List<int> LessonIds { get; set; } = new();
    }
}
