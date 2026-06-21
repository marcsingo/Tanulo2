using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.EmailService
{
    public class GmailEmailService : IEmailService
    {
        private readonly TanuloDBContext _context;
        private readonly ILogger<GmailEmailService> _logger;

        public GmailEmailService(TanuloDBContext context, ILogger<GmailEmailService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default,
            IEnumerable<EmailAttachment>? attachments = null)
        {
            toEmail = new string(toEmail.Where(c => !char.IsControl(c)).ToArray()).Trim();

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                _logger.LogWarning("[EMAIL] Üres email cím, kihagyva.");
                return;
            }

            var settings = await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (settings == null
                || string.IsNullOrEmpty(settings.GoogleClientId)
                || string.IsNullOrEmpty(settings.GoogleClientSecret)
                || string.IsNullOrEmpty(settings.GoogleRefreshToken))
            {
                _logger.LogWarning("[EMAIL - Google nincs konfigurálva] Címzett: {To} | Tárgy: {Subject}", toEmail, subject);
                return;
            }

            var credential = new UserCredential(
                new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets
                    {
                        ClientId = settings.GoogleClientId,
                        ClientSecret = settings.GoogleClientSecret
                    },
                    Scopes = ["https://www.googleapis.com/auth/gmail.send"]
                }),
                "user",
                new TokenResponse { RefreshToken = settings.GoogleRefreshToken }
            );

            var gmailService = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "TanuloApp"
            });

            var attachmentList = attachments?.ToList() ?? [];
            var raw = attachmentList.Count > 0
                ? BuildMimeMessageWithAttachments(toEmail, subject, body, attachmentList)
                : BuildMimeMessage(toEmail, subject, body);

            var message = new Message { Raw = Base64UrlEncode(raw) };

            await gmailService.Users.Messages.Send(message, "me")
                .ExecuteAsync(cancellationToken);

            _logger.LogInformation("Email elküldve: {To} | Tárgy: {Subject} | Csatolmányok: {Count}",
                toEmail, subject, attachmentList.Count);
        }

        private static string BuildMimeMessage(string to, string subject, string body)
        {
            var subjectEncoded = EncodeSubject(subject);

            return $"To: {to.Trim()}\r\n" +
                   $"Subject: {subjectEncoded}\r\n" +
                   "MIME-Version: 1.0\r\n" +
                   "Content-Type: text/plain; charset=utf-8\r\n" +
                   "\r\n" +
                   body;
        }

        private static string BuildMimeMessageWithAttachments(
            string to, string subject, string body, List<EmailAttachment> attachments)
        {
            var boundary = $"boundary_{Guid.NewGuid():N}";
            var subjectEncoded = EncodeSubject(subject);
            var sb = new StringBuilder();

            sb.AppendLine($"To: {to.Trim()}");
            sb.AppendLine($"Subject: {subjectEncoded}");
            sb.AppendLine("MIME-Version: 1.0");
            sb.AppendLine($"Content-Type: multipart/mixed; boundary=\"{boundary}\"");
            sb.AppendLine();

            // Szöveg rész
            sb.AppendLine($"--{boundary}");
            sb.AppendLine("Content-Type: text/plain; charset=utf-8");
            sb.AppendLine("Content-Transfer-Encoding: base64");
            sb.AppendLine();
            sb.AppendLine(Convert.ToBase64String(Encoding.UTF8.GetBytes(body)));

            // Csatolmányok
            foreach (var attachment in attachments)
            {
                var safeFileName = attachment.FileName.Replace("\"", "_");
                sb.AppendLine($"--{boundary}");
                sb.AppendLine($"Content-Type: {attachment.ContentType}; name=\"{safeFileName}\"");
                sb.AppendLine("Content-Transfer-Encoding: base64");
                sb.AppendLine($"Content-Disposition: attachment; filename=\"{safeFileName}\"");
                sb.AppendLine();
                sb.AppendLine(Convert.ToBase64String(attachment.Content));
            }

            sb.AppendLine($"--{boundary}--");
            return sb.ToString();
        }

        private static string EncodeSubject(string subject)
        {
            var bytes = Encoding.UTF8.GetBytes(subject);
            if (bytes.All(b => b < 128))
                return subject; 

            var parts = new System.Text.StringBuilder();
            const int chunkSize = 45;
            for (int i = 0; i < bytes.Length; i += chunkSize)
            {
                var chunk = bytes.Skip(i).Take(chunkSize).ToArray();
                if (i > 0) parts.Append("\r\n ");
                parts.Append("=?UTF-8?B?");
                parts.Append(Convert.ToBase64String(chunk));
                parts.Append("?=");
            }
            return parts.ToString();
        }

        private static string Base64UrlEncode(string input)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            return Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }
    }
}
