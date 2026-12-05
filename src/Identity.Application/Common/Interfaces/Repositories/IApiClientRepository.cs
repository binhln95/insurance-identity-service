using Identity.Domain.ApiClients;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IApiClientRepository : IRepository<ApiClient, ApiClientId>
{
    Task<ApiClient?> GetByClientIdAsync(string clientId, CancellationToken cancellationToken = default);
}
