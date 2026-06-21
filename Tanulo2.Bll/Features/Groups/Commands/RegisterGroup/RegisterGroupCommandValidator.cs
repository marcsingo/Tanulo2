using FluentValidation;

namespace Tanulo2.Bll.Features.Groups.Commands.RegisterGroup
{
    public class RegisterGroupCommandValidator : AbstractValidator<RegisterGroupCommandRequest>
    {
        public RegisterGroupCommandValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("A csoport neve kötelező.")
                .MaximumLength(100).WithMessage("A csoport neve nem lehet hosszabb 100 karakternél.");

            RuleFor(p => p.StudentIds)
                .NotNull().WithMessage("A tanulók listája kötelező.")
                .Must(ids => ids.Count > 0).WithMessage("Legalább egy tanulót meg kell adni.");

            RuleFor(p => p.Duration)
                .GreaterThan(0).WithMessage("Az óra időtartama pozitív szám legyen.");

            RuleFor(p => p.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Az ár nem lehet negatív.");
        }
    }
}
