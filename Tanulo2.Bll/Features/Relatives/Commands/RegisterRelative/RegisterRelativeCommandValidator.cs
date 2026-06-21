using FluentValidation;

namespace Tanulo2.Bll.Features.Relatives.Commands.RegisterRelative
{
    public class RegisterRelativeCommandValidator : AbstractValidator<RegisterRelativeCommandRequest>
    {
        public RegisterRelativeCommandValidator()
        {
            RuleFor(p => p.FirstName)
                .NotEmpty().WithMessage("A keresztnév megadása kötelező.")
                .MaximumLength(50).WithMessage("A keresztnév nem lehet hosszabb 50 karakternél.");

            RuleFor(p => p.LastName)
                .NotEmpty().WithMessage("A vezetéknév megadása kötelező.")
                .MaximumLength(50).WithMessage("A vezetéknév nem lehet hosszabb 50 karakternél.");

            RuleFor(p => p.EmailAddress)
                .NotEmpty().WithMessage("Az email cím megadása kötelező.")
                .EmailAddress().WithMessage("Érvénytelen email cím formátum.");

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("A jelszó megadása kötelező.");

            RuleFor(p => p.ZipCode)
                .NotEmpty().WithMessage("Az irányítószám megadása kötelező.");

            RuleFor(p => p.City)
                .NotEmpty().WithMessage("A város megadása kötelező.");

            RuleFor(p => p.Street)
                .NotEmpty().WithMessage("Az utca megadása kötelező.");
        }
    }
}
