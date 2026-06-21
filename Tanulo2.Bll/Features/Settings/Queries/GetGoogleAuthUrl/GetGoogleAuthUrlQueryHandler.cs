using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using MediatR;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Queries.GetGoogleAuthUrl
{
    public class GetGoogleAuthUrlQueryHandler : IRequestHandler<GetGoogleAuthUrlQueryRequest, string>
    {
        private static readonly string[] Scopes =
        {
            "openid",
            "email",
            "https://www.googleapis.com/auth/gmail.modify",
            "https://www.googleapis.com/auth/contacts"
        };

        private readonly TanuloDBContext _context;

        public GetGoogleAuthUrlQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(GetGoogleAuthUrlQueryRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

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

            var authUrl = (GoogleAuthorizationCodeRequestUrl)flow.CreateAuthorizationCodeRequest(settings.GoogleRedirectUri);
            authUrl.AccessType = "offline";
            authUrl.Prompt = "consent";

            return authUrl.Build().AbsoluteUri;
        }
    }
}
