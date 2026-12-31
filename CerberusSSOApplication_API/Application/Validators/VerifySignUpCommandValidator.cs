using Application.CommandsAndQueries.Users;
using FluentValidation;

namespace Application.Validators;

public class VerifySignUpCommandValidator : AbstractValidator<VerifySignUpCommand>
{
    public VerifySignUpCommandValidator()
    {
        RuleFor(c => c.VerifySignUpRequestDto.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.");

        RuleFor(c => c.VerifySignUpRequestDto.TotpDigitCode)
            .NotEmpty().WithMessage("Verification code is required.")
            .Matches("^[0-9]{6}$").WithMessage("Verification code must be 6 digits.");
    }
}
