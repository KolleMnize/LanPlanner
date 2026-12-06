namespace LanPlanner.Domain.SharedKernel;

public interface IDomainEventDispatcher
{
    public Task Dispatch(IReadOnlyList<IDomainEvent> domainEvents, CancellationToken ct);
}