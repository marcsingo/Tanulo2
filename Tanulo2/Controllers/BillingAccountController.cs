using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Tanulo2.Bll.Features.Auth.Services;
using Tanulo2.Bll.Features.BillingAccount.Queries.GetBillingAccountById;
using Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToRelative;
using Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToStudent;
using Tanulo2.Bll.Features.BillingAccounts.Queries.GetAllBillingAccounts;

namespace Tanulo2.ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class BillingAccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IOwnershipChecker _ownership;

        public BillingAccountController(IMediator mediator, IOwnershipChecker ownership)
        {
            _mediator = mediator;
            _ownership = ownership;
        }

        [HttpPost("student")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> RegisterPaymentToStudent([FromBody] RegisterPaymentToStudentCommandRequest request)
        {
            int newPayment = await _mediator.Send(request);
            return Ok(newPayment);
        }

        [HttpPost("relative")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> RegisterPaymentToRelative([FromBody] RegisterPaymentToRelativeCommandRequest request)
        {
            int newPayment = await _mediator.Send(request);
            return Ok(newPayment);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(List<BillingAccountDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<BillingAccountDto>>> GetAllBillingAccounts()
        {
            var result = await _mediator.Send(new GetAllBillingAccountsQueryRequest());
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GetBillingAccountByIdQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GetBillingAccountByIdQueryResponse>> GetPaymentById(int id)
        {
            if (!await _ownership.CanAccessBillingAccountAsync(User, id))
                return Forbid();

            var res = await _mediator.Send(new GetBillingAccountByIdQueryRequest { Id = id });
            return Ok(res);
        }
    }
}
