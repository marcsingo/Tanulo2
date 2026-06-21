using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Commands.RegisterStudent
{
    public class RegisterStudentCommandValidator : AbstractValidator<RegisterStudentCommandRequest>
    {
        public RegisterStudentCommandValidator()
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

        }
    }
}
