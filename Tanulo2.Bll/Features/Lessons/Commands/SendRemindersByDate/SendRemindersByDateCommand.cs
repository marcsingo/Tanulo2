using MediatR;
using System;

namespace Tanulo2.Bll.Features.Lessons.Commands.SendRemindersByDate
{
    public class SendRemindersByDateCommandRequest : IRequest<int>
    {
        public DateTime Date { get; set; }
    }
}
