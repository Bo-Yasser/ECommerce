using ECommerce.UseCases.Common.Options;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Auth.Commands.ConfirmEmail;

public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    
    public ConfirmEmailCommandValidator(IOptions<EmailVerificationSettings> options)
    {
        var codeLength = options.Value.CodeLength;
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.VerificationCode)
            .NotEmpty().WithMessage("Verification code is required.")
            .Length(codeLength).WithMessage($"Verification code must be exactly {codeLength} characters long.")
            .Matches("^[0-9]+$").WithMessage("Verification code must contain only numbers.");
    }
}