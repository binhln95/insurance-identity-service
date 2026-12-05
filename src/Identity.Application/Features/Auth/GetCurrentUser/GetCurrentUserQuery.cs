using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.GetCurrentUser;

public sealed record GetCurrentUserQuery : IQuery<CurrentUserDto>;

public sealed record CurrentUserDto(
    Guid Id,
    string Email,
    string? DisplayName,
    string UserType,
    string Status,
    bool EmailVerified,
    DateTime? LastLoginAt,
    Guid TenantId,
    string TenantCode,
    string TenantName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
