using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Settings.Commands.DisconnectGoogle
{
    public class DisconnectGoogleCommandHandler : IRequestHandler<DisconnectGoogleCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public DisconnectGoogleCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DisconnectGoogleCommandRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings.FirstOrDefaultAsync(cancellationToken);
            if (settings == null) return 0;

            // Csak a refresh tokent töröljük, a Client ID és Secret megmarad
            settings.GoogleRefreshToken = null;
            await _context.SaveChangesAsync(cancellationToken);
            return settings.Id;
        }
    }
}
