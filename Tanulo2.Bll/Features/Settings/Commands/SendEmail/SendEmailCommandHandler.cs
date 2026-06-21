using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Bll.EmailService;

namespace Tanulo2.Bll.Features.Settings.Commands.SendEmail
{
    public class SendEmailCommandHandler : IRequestHandler<SendEmailCommandRequest>
    {
        private readonly IEmailService _emailService;

        public SendEmailCommandHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task Handle(SendEmailCommandRequest request, CancellationToken cancellationToken)
        {
            await _emailService.SendEmailAsync(request.ToEmail, request.Subject, request.Body, cancellationToken);
        }
    }
}
