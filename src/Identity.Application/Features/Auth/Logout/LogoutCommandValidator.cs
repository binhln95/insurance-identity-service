using FluentValidation;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.Logout;

public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator() => RuleFor(x => x.RefreshToken).TokenRule();
}
