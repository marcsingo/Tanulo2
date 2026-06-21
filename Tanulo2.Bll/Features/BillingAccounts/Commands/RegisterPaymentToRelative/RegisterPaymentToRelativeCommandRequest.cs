using MediatR;

namespace Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToRelative
{
    public class RegisterPaymentToRelativeCommandRequest : IRequest<int>
    {
        public int RelativeId { get; set; }
        public int Amount { get; set; }
    }
}