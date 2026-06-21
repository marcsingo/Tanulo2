namespace Tanulo2.Bll.Features.Auth.Queries
{
    public class LoginQueryResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
