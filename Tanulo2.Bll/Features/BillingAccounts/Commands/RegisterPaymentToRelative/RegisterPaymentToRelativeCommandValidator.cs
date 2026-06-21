using FluentValidation;

namespace Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToRelative
{
    public class RegisterPaymentToRelativeCommandValidator : AbstractValidator<RegisterPaymentToRelativeCommandRequest>
    {
        public RegisterPaymentToRelativeCommandValidator()
        {
            RuleFor(p => p.RelativeId)
                .GreaterThan(0).WithMessage("Érvényes hozzátartozó azonosító szükséges.");

            RuleFor(p => p.Amount)
                .GreaterThan(0).WithMessage("A befizetett összegnek pozitívnak kell lennie.");
        }
    }
}
