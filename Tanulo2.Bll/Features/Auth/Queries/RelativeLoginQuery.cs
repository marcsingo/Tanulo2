using MediatR;
using Microsoft.EntityFrameworkCore;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Auth.Queries
{
    public class RelativeLoginQueryRequest : IRequest<LoginQueryResponse>
    {
        public string EmailAddress { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RelativeLoginQueryHandler : IRequestHandler<RelativeLoginQueryRequest, LoginQueryResponse>
    {
        private readonly TanuloDBContext _context;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public RelativeLoginQueryHandler(TanuloDBContext context, IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginQueryResponse> Handle(RelativeLoginQueryRequest request, CancellationToken cancellationToken)
        {
            var relative = await _context.Relatives
                .FirstOrDefaultAsync(r => r.PersonInfo.EmailAddress == request.EmailAddress, cancellationToken);

            if (relative == null || !BCrypt.Net.BCrypt.Verify(request.Password, relative.PersonInfo.PasswordHash))
                throw new UnauthorizedAccessException("Hibás email cím vagy jelszó!");

            return new LoginQueryResponse
            {
                Token = _jwtTokenGenerator.GenerateToken(relative.Id, relative.PersonInfo.EmailAddress, "Relative"),
                Role = "Relative",
                UserId = relative.Id
            };
        }
    }
}
