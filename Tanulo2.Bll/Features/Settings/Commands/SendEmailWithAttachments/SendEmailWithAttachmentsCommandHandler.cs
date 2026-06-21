using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Bll.EmailService;

namespace Tanulo2.Bll.Features.Settings.Commands.SendEmailWithAttachments
{
    public class SendEmailWithAttachmentsCommandHandler : IRequestHandler<SendEmailWithAttachmentsCommandRequest>
    {
        private readonly IEmailService _emailService;

        public SendEmailWithAttachmentsCommandHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task Handle(SendEmailWithAttachmentsCommandRequest request, CancellationToken cancellationToken)
        {
            await _emailService.SendEmailAsync(
                request.ToEmail,
                request.Subject,
                request.Body,
                cancellationToken,
                request.Attachments);
        }
    }
}
