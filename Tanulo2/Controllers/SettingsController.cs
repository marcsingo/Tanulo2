using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Tanulo2.Bll.EmailService;
using Tanulo2.Bll.Features.Settings.Commands.SendEmail;
using Tanulo2.Bll.Features.Settings.Commands.SendEmailWithAttachments;
using Tanulo2.Bll.Features.Settings.Commands.UpdateSettings;
using Tanulo2.Bll.Features.Settings.Queries.GetSettings;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class SettingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(SettingsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SettingsDto>> GetSettings()
        {
            var result = await _mediator.Send(new GetSettingsQueryRequest());
            return Ok(result);
        }

        [HttpPut]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> UpdateSettings([FromBody] UpdateSettingsCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("send-email")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendEmail([FromBody] SendEmailCommandRequest request)
        {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpPost("send-email-with-attachments")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendEmailWithAttachments(
            [FromForm] string toEmail,
            [FromForm] string subject,
            [FromForm] string body,
            IFormFileCollection? files)
        {
            var attachments = new List<EmailAttachment>();

            if (files != null)
            {
                foreach (var file in files)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    attachments.Add(new EmailAttachment(file.FileName, ms.ToArray(), file.ContentType));
                }
            }

            await _mediator.Send(new SendEmailWithAttachmentsCommandRequest
            {
                ToEmail = toEmail,
                Subject = subject,
                Body = body,
                Attachments = attachments
            });

            return Ok();
        }
    }
}
