using MediatR;
using System.Collections.Generic;
using Tanulo2.Bll.EmailService;

namespace Tanulo2.Bll.Features.Settings.Commands.SendEmailWithAttachments
{
    public class SendEmailWithAttachmentsCommandRequest : IRequest
    {
        public string ToEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public List<EmailAttachment> Attachments { get; set; } = new();
    }
}
