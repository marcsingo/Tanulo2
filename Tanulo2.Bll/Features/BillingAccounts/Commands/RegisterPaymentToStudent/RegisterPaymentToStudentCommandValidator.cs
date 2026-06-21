using FluentValidation;

namespace Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToStudent
{
    public class RegisterPaymentToStudentCommandValidator : AbstractValidator<RegisterPaymentToStudentCommandRequest>
    {
        public RegisterPaymentToStudentCommandValidator()
        {
            RuleFor(p => p.StudentId)
                .GreaterThan(0).WithMessage("Érvényes tanuló azonosító szükséges.");

            RuleFor(p => p.Amount)
                .GreaterThan(0).WithMessage("A befizetett összegnek pozitívnak kell lennie.");
        }
    }
}
