using MediatR;

namespace Tanulo2.Bll.Features.Settings.Commands.SaveGoogleCredentials
{
    public class SaveGoogleCredentialsCommandRequest : IRequest<int>
    {
        public string GoogleClientId { get; set; } = string.Empty;
        // Null esetén a meglévő secret megmarad
        public string? GoogleClientSecret { get; set; }
        public string GoogleRedirectUri { get; set; } = string.Empty;
    }
}
