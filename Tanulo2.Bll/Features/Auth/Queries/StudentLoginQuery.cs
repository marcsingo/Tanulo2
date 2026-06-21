using MediatR;
using Microsoft.EntityFrameworkCore;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Auth.Queries
{
    public class StudentLoginQueryRequest : IRequest<LoginQueryResponse>
    {
        public string EmailAddress { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class StudentLoginQueryHandler : IRequestHandler<StudentLoginQueryRequest, LoginQueryResponse>
    {
        private readonly TanuloDBContext _context;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public StudentLoginQueryHandler(TanuloDBContext context, IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginQueryResponse> Handle(StudentLoginQueryRequest request, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.PersonInfo.EmailAddress == request.EmailAddress, cancellationToken);

            if (student == null || !BCrypt.Net.BCrypt.Verify(request.Password, student.PersonInfo.PasswordHash))
                throw new UnauthorizedAccessException("Hibás email cím vagy jelszó!");

            return new LoginQueryResponse
            {
                Token = _jwtTokenGenerator.GenerateToken(student.Id, student.PersonInfo.EmailAddress, "Student"),
                Role = "Student",
                UserId = student.Id
            };
        }
    }
}
