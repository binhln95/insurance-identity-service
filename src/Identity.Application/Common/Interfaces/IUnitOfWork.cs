namespace Identity.Application.Common.Interfaces;

/// <summary>
/// Commits every change made to loaded aggregates in one transaction,
/// together with the domain events they raised (transactional outbox).
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
