using MediatR;

namespace Tanulo2.Bll.Features.Auth.Queries
{
    public class TeacherLoginQueryRequest : IRequest<LoginQueryResponse>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
