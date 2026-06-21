using MediatR;

namespace Tanulo2.Bll.Features.Settings.Commands.HandleGoogleCallback
{
    public class HandleGoogleCallbackCommandRequest : IRequest<string?>
    {
        public string Code { get; set; } = string.Empty;
    }
}
