using FluentValidation;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.Common;

/// <summary>Shape checks shared by auth requests. Business rules (password policy, uniqueness) stay in handlers/domain.</summary>
internal static class AuthValidationRules
{
    public static IRuleBuilderOptions<T, string> TenantCodeRule<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(TenantCode.MaxLength);

    public static IRuleBuilderOptions<T, string> EmailRule<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(Email.MaxLength).EmailAddress();

    public static IRuleBuilderOptions<T, string> PasswordRule<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(TenantSettings.PasswordMaxLength);

    public static IRuleBuilderOptions<T, string> TokenRule<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(200);
}
