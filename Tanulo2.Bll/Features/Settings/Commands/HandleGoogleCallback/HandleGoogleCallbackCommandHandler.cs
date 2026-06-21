using Google.Apis.Auth.OAuth2.Flows;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Commands.HandleGoogleCallback
{
    public class HandleGoogleCallbackCommandHandler : IRequestHandler<HandleGoogleCallbackCommandRequest, string?>
    {
        private static readonly string[] Scopes =
        {
            "openid",
            "email",
            "https://www.googleapis.com/auth/gmail.modify",
            "https://www.googleapis.com/auth/contacts"
        };

        private readonly TanuloDBContext _context;

        public HandleGoogleCallbackCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<string?> Handle(HandleGoogleCallbackCommandRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings.FirstOrDefaultAsync(cancellationToken);

            if (settings == null
                || string.IsNullOrEmpty(settings.GoogleClientId)
                || string.IsNullOrEmpty(settings.GoogleClientSecret)
                || string.IsNullOrEmpty(settings.GoogleRedirectUri))
            {
                throw new InvalidOperationException("Google OAuth hitelesítő adatok nincsenek beállítva.");
            }

            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new Google.Apis.Auth.OAuth2.ClientSecrets
                {
                    ClientId = settings.GoogleClientId,
                    ClientSecret = settings.GoogleClientSecret
                },
                Scopes = Scopes
            });

            var token = await flow.ExchangeCodeForTokenAsync(
                userId: "user",
                code: request.Code,
                redirectUri: settings.GoogleRedirectUri,
                taskCancellationToken: cancellationToken);

            settings.GoogleRefreshToken = token.RefreshToken;
            await _context.SaveChangesAsync(cancellationToken);

            if (string.IsNullOrEmpty(token.IdToken))
                return null;

            var payload = await Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(token.IdToken)
                .ConfigureAwait(false);

            return payload?.Email;
        }
    }
}
