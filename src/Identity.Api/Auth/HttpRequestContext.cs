using Identity.Application.Common.Interfaces;
using Identity.Infrastructure.Security;

namespace Identity.Api.Auth;

/// <summary>Reads the caller's identity and client details from the current HTTP request.</summary>
internal sealed class HttpRequestContext(IHttpContextAccessor accessor) : IRequestContext
{
    private HttpContext? Http => accessor.HttpContext;

    public Guid? UserId =>
        Guid.TryParse(Http?.User.FindFirst(IdentityClaims.Subject)?.Value, out var id) ? id : null;

    // Behind a reverse proxy, enable ForwardedHeaders so this is the client's address, not the proxy's.
    public string? IpAddress => Http?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent => Http?.Request.Headers.UserAgent.ToString() is { Length: > 0 } ua ? ua : null;
}
