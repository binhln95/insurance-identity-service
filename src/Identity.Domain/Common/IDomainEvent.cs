namespace Identity.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
