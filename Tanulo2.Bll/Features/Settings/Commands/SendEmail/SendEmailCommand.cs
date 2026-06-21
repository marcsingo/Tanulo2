using MediatR;

namespace Tanulo2.Bll.Features.Settings.Commands.SendEmail
{
    public class SendEmailCommandRequest : IRequest
    {
        public string ToEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}
