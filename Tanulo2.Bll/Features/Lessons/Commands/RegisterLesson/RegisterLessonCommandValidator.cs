using FluentValidation;

namespace Tanulo2.Bll.Features.Lessons.Commands.RegisterLesson
{
    public class RegisterLessonCommandValidator : AbstractValidator<RegisterLessonCommandRequest>
    {
        public RegisterLessonCommandValidator()
        {
            RuleFor(p => p.StartDate)
                .NotEmpty().WithMessage("A kezdési időpont megadása kötelező.");

            RuleFor(p => p)
                .Must(p => p.StudentIds != null && p.StudentIds.Count > 0 || p.GroupId.HasValue)
                .WithMessage("Legalább egy diákot (StudentIds) vagy egy csoportot (GroupId) meg kell adni.")
                .Must(p => !(p.StudentIds != null && p.StudentIds.Count > 0 && p.GroupId.HasValue))
                .WithMessage("Nem adható meg egyszerre diáklista és csoport.");

            When(p => p.Duration.HasValue, () =>
                RuleFor(p => p.Duration!.Value)
                    .GreaterThan(0).WithMessage("Az óra időtartama pozitív szám legyen."));

            When(p => p.Price.HasValue, () =>
                RuleFor(p => p.Price!.Value)
                    .GreaterThanOrEqualTo(0).WithMessage("Az ár nem lehet negatív."));
        }
    }
}
