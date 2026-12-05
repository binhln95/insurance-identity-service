using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(
    IRequestContext requestContext,
    IUserRepository users,
    ITenantRepository tenants,
    SessionService sessions)
    : IQueryHandler<GetCurrentUserQuery, CurrentUserDto>
{
    public async Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = requestContext.UserId ?? throw AuthException.NotAuthenticated();
        var user = await users.GetByIdAsync(new UserId(userId), cancellationToken) ?? throw AuthException.NotAuthenticated();
        var tenant = await tenants.GetByIdAsync(user.TenantId, cancellationToken) ?? throw AuthException.NotAuthenticated();
        var access = await sessions.GetAccessAsync(user, cancellationToken);

        return new CurrentUserDto(
            user.Id.Value,
            user.Email.Value,
            user.DisplayName,
            user.UserType.ToString().ToLowerInvariant(),
            user.Status.ToString().ToLowerInvariant(),
            user.EmailVerifiedAt is not null,
            user.LastLoginAt,
            tenant.Id.Value,
            tenant.Code.Value,
            tenant.Name,
            access.Roles,
            access.Permissions);
    }
}
