using Application.CommandsAndQueries.Users;
using FluentValidation;

namespace Application.Validators;

public class InitiateSignUpCommandValidator : AbstractValidator<InitiateSignUpCommand>
{
    public InitiateSignUpCommandValidator()
    {
        RuleFor(x => x.initiateSignUpRequestDto.Email)
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters")
            .EmailAddress().WithMessage("A valid email address is required");

        RuleFor(x => x.initiateSignUpRequestDto.Password)
            .NotEmpty().WithMessage("Password is requires");
    }
}
