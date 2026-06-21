using MediatR;
using Microsoft.EntityFrameworkCore;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Auth.Queries
{
    public class TeacherLoginQueryHandler : IRequestHandler<TeacherLoginQueryRequest, LoginQueryResponse>
    {
        private readonly TanuloDBContext _context;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public TeacherLoginQueryHandler(TanuloDBContext context, IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginQueryResponse> Handle(TeacherLoginQueryRequest request, CancellationToken cancellationToken)
        {
            var settings = await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (settings?.TeacherUsername == null || settings.TeacherPasswordHash == null)
                throw new UnauthorizedAccessException("A tanár bejelentkezés nincs konfigurálva. Először állítsd be a beállításokban.");

            if (settings.TeacherUsername != request.Username ||
                !BCrypt.Net.BCrypt.Verify(request.Password, settings.TeacherPasswordHash))
                throw new UnauthorizedAccessException("Hibás felhasználónév vagy jelszó!");

            var token = _jwtTokenGenerator.GenerateToken(0, request.Username, "Admin");

            return new LoginQueryResponse
            {
                Token = token,
                Role = "Admin",
                UserId = 0
            };
        }
    }
}
