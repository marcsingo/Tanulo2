using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Tanulo2.Bll.EmailService
{
    public record EmailAttachment(
        string FileName,
        byte[] Content,
        string ContentType = "application/octet-stream"
    );

    public interface IEmailService
    {
        Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default,
            IEnumerable<EmailAttachment>? attachments = null);
    }

    public class MockGmailEmailService : IEmailService
    {
        public Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default,
            IEnumerable<EmailAttachment>? attachments = null)
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("[MOCK EMAIL KÜLDÉS]");
            Console.WriteLine($"Címzett: {toEmail}");
            Console.WriteLine($"Tárgy: {subject}");
            Console.WriteLine($"Üzenet: {body}");
            foreach (var a in attachments ?? [])
                Console.WriteLine($"Csatolmány: {a.FileName} ({a.ContentType}, {a.Content.Length} byte)");
            Console.WriteLine("--------------------------------------------------");
            return Task.CompletedTask;
        }
    }
}