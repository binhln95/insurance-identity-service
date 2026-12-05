using FluentValidation;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.TenantCode).TenantCodeRule();
        RuleFor(x => x.Email).EmailRule();
        RuleFor(x => x.Password).PasswordRule();
        RuleFor(x => x.DisplayName).MaximumLength(User.DisplayNameMaxLength);
    }
}
