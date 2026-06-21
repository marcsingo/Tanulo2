using FluentValidation;

namespace Tanulo2.Bll.Features.Auth.Queries
{
    public class TeacherLoginQueryValidator : AbstractValidator<TeacherLoginQueryRequest>
    {
        public TeacherLoginQueryValidator()
        {
            RuleFor(p => p.Username)
                .NotEmpty().WithMessage("A felhasználónév megadása kötelező.");

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("A jelszó megadása kötelező.");
        }
    }

    public class StudentLoginQueryValidator : AbstractValidator<StudentLoginQueryRequest>
    {
        public StudentLoginQueryValidator()
        {
            RuleFor(p => p.EmailAddress)
                .NotEmpty().WithMessage("Az email cím megadása kötelező.")
                .EmailAddress().WithMessage("Érvénytelen email cím formátum.");

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("A jelszó megadása kötelező.");
        }
    }

    public class RelativeLoginQueryValidator : AbstractValidator<RelativeLoginQueryRequest>
    {
        public RelativeLoginQueryValidator()
        {
            RuleFor(p => p.EmailAddress)
                .NotEmpty().WithMessage("Az email cím megadása kötelező.")
                .EmailAddress().WithMessage("Érvénytelen email cím formátum.");

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("A jelszó megadása kötelező.");
        }
    }
}
