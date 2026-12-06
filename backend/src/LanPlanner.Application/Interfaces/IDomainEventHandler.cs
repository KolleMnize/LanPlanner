using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Interfaces;

public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken ct);
}