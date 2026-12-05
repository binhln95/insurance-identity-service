namespace Identity.Application.Features.Auth.Common;

/// <summary>The role names and permission codes a user currently holds.</summary>
public sealed record UserAccess(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions);
