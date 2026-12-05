using FluentValidation;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.ResetPassword;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Token).TokenRule();
        RuleFor(x => x.NewPassword).PasswordRule();
    }
}
