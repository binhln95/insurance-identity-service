namespace Identity.Application.Common.Interfaces;

/// <summary>Who is calling and from where. Implemented by the API from the current HTTP request.</summary>
public interface IRequestContext
{
    /// <summary>The authenticated user, or null for anonymous calls.</summary>
    Guid? UserId { get; }

    string? IpAddress { get; }

    string? UserAgent { get; }
}
