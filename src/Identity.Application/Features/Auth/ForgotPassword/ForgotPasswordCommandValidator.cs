using FluentValidation;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.ForgotPassword;

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.TenantCode).TenantCodeRule();
        RuleFor(x => x.Email).EmailRule();
    }
}
