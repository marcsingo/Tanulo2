using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Commands.SaveGoogleCredentials
{
    public class SaveGoogleCredentialsCommandHandler : IRequestHandler<SaveGoogleCredentialsCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public SaveGoogleCredentialsCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(SaveGoogleCredentialsCommandRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings.FirstOrDefaultAsync(cancellationToken);

            if (settings == null)
            {
                settings = new SystemSettings();
                _context.SystemSettings.Add(settings);
            }

            settings.GoogleClientId = request.GoogleClientId;
            settings.GoogleRedirectUri = request.GoogleRedirectUri;

            // Ha új secret érkezik, frissítjük; ha null, a meglévő megmarad
            if (request.GoogleClientSecret != null)
            {
                settings.GoogleClientSecret = request.GoogleClientSecret;
                // Új hitelesítő adatok esetén a korábbi refresh token érvénytelen
                settings.GoogleRefreshToken = null;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return settings.Id;
        }
    }
}
