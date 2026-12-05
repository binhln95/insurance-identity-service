using System.Text.RegularExpressions;
using Identity.Domain.Common;
using Identity.Domain.Permissions;
using Identity.Domain.Tenants;

namespace Identity.Domain.ApiClients;

/// <summary>
/// A machine-to-machine client (OAuth client credentials): another platform service or a partner integration.
/// <see cref="TenantId"/> is null for platform-internal services.
/// </summary>
public sealed partial class ApiClient : AggregateRoot<ApiClientId>
{
    public const int ClientIdMaxLength = 100;
    public const int NameMaxLength = 200;

    private readonly List<string> _scopes = [];

    private ApiClient(ApiClientId id, TenantId? tenantId, string clientId, string name, string secretHash, DateTime? secretExpiresAt)
        : base(id)
    {
        TenantId = tenantId;
        ClientId = clientId;
        Name = name;
        SecretHash = secretHash;
        SecretExpiresAt = secretExpiresAt;
        Status = ApiClientStatus.Active;
    }

    private ApiClient()
    {
    }

    public TenantId? TenantId { get; private set; }

    /// <summary>Public identifier sent by the client. Unique across the platform.</summary>
    public string ClientId { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public string SecretHash { get; private set; } = null!;

    public DateTime? SecretExpiresAt { get; private set; }

    public ApiClientStatus Status { get; private set; }

    public DateTime? LastUsedAt { get; private set; }

    /// <summary>Permission codes the client is allowed to request.</summary>
    public IReadOnlyCollection<string> Scopes => _scopes.AsReadOnly();

    public static ApiClient Register(
        TenantId? tenantId,
        string clientId,
        string name,
        string secretHash,
        IEnumerable<PermissionCode> scopes,
        DateTime? secretExpiresAt,
        DateTime utcNow)
    {
        Guard.Utc(utcNow, nameof(utcNow));

        var normalizedClientId = Guard.NotEmpty(clientId, "api_client.client_id_invalid", "Client id", ClientIdMaxLength);
        if (!ClientIdPattern().IsMatch(normalizedClientId))
        {
            throw new DomainException("api_client.client_id_invalid", "Client id may contain only letters, digits, '.', '_' and '-'.");
        }

        var client = new ApiClient(
            ApiClientId.New(),
            tenantId,
            normalizedClientId,
            Guard.NotEmpty(name, "api_client.name_invalid", "Client name", NameMaxLength),
            Guard.NotEmpty(secretHash, "api_client.secret_invalid", "Secret hash", 500),
            secretExpiresAt);

        client.SetScopes(scopes);
        client.RaiseDomainEvent(new ApiClientRegisteredDomainEvent(client.Id, tenantId, client.ClientId, utcNow));
        return client;
    }

    public bool CanAuthenticate(DateTime utcNow) =>
        Status == ApiClientStatus.Active && (SecretExpiresAt is null || SecretExpiresAt > utcNow);

    public void SetScopes(IEnumerable<PermissionCode> scopes)
    {
        _scopes.Clear();
        _scopes.AddRange(scopes.Select(s => s.Value).Distinct().Order());
    }

    public void RotateSecret(string secretHash, DateTime? secretExpiresAt, DateTime utcNow)
    {
        SecretHash = Guard.NotEmpty(secretHash, "api_client.secret_invalid", "Secret hash", 500);
        SecretExpiresAt = secretExpiresAt;
        RaiseDomainEvent(new ApiClientSecretRotatedDomainEvent(Id, utcNow));
    }

    public void RecordUsage(DateTime utcNow) => LastUsedAt = utcNow;

    public void Disable(DateTime utcNow)
    {
        if (Status == ApiClientStatus.Disabled)
        {
            return;
        }

        Status = ApiClientStatus.Disabled;
        RaiseDomainEvent(new ApiClientDisabledDomainEvent(Id, utcNow));
    }

    public void Enable() => Status = ApiClientStatus.Active;

    [GeneratedRegex("^[A-Za-z0-9._-]+$")]
    private static partial Regex ClientIdPattern();
}
