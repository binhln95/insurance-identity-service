using FluentValidation;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.TenantCode).TenantCodeRule();
        RuleFor(x => x.Email).NotEmpty().MaximumLength(Identity.Domain.Users.Email.MaxLength);
        RuleFor(x => x.Password).PasswordRule();
    }
}
