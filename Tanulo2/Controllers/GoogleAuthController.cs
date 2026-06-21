using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using Tanulo2.Bll.Features.Settings.Commands.DisconnectGoogle;
using Tanulo2.Bll.Features.Settings.Commands.HandleGoogleCallback;
using Tanulo2.Bll.Features.Settings.Commands.SaveGoogleCredentials;
using Tanulo2.Bll.Features.Settings.Queries.GetGoogleAuthUrl;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/google-auth")]
    [Authorize(Roles = "Admin")]
    public class GoogleAuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly string _frontendBaseUrl;

        public GoogleAuthController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _frontendBaseUrl = configuration["Frontend:BaseUrl"] ?? "http://localhost:5173";
        }

        [HttpPost("credentials")]
        public async Task<ActionResult<int>> SaveCredentials([FromBody] SaveGoogleCredentialsCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("url")]
        public async Task<IActionResult> GetAuthUrl()
        {
            var url = await _mediator.Send(new GetGoogleAuthUrlQueryRequest());
            return Ok(new { url });
        }

        [HttpGet("connect")]
        public async Task<IActionResult> Connect()
        {
            var url = await _mediator.Send(new GetGoogleAuthUrlQueryRequest());
            return Redirect(url);
        }

        [HttpGet("callback")]
        [AllowAnonymous]
        public async Task<IActionResult> Callback([FromQuery] string? code, [FromQuery] string? error)
        {
            if (!string.IsNullOrEmpty(error))
                return Redirect($"{_frontendBaseUrl}/settings?googleError={Uri.EscapeDataString(error)}");

            if (string.IsNullOrEmpty(code))
                return Redirect($"{_frontendBaseUrl}/settings?googleError=missing_code");

            var email = await _mediator.Send(new HandleGoogleCallbackCommandRequest { Code = code });
            var encodedEmail = Uri.EscapeDataString(email ?? string.Empty);
            return Redirect($"{_frontendBaseUrl}/settings?googleConnected=true&email={encodedEmail}");
        }

        [HttpDelete("disconnect")]
        public async Task<IActionResult> Disconnect()
        {
            await _mediator.Send(new DisconnectGoogleCommandRequest());
            return Ok();
        }
    }
}
