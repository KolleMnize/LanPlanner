using ErrorOr;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Interfaces;

public interface IDomainEventDispatcher
{
    Task Dispatch(IReadOnlyList<IDomainEvent> domainEvents, CancellationToken ct);
}