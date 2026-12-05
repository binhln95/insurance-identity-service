using HotChocolate.Authorization;
using Identity.Api.GraphQL.Types;
using Identity.Application.Features.Auth.GetCurrentUser;
using MediatR;

namespace Identity.Api.GraphQL;

public sealed partial class Query
{
    /// <summary>The signed-in user, with current roles and permissions.</summary>
    [Authorize]
    public async Task<CurrentUser> Me([Service] ISender sender, CancellationToken cancellationToken) =>
        CurrentUser.From(await sender.Send(new GetCurrentUserQuery(), cancellationToken));
}
