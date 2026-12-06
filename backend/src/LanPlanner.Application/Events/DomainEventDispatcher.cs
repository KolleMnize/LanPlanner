using ErrorOr;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.SharedKernel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Application.Events;

public class DomainEventDispatcher(IServiceProvider serviceProvider, ILogger<DomainEventDispatcher> logger) : IDomainEventDispatcher
{
    public Task Dispatch(IReadOnlyList<IDomainEvent> domainEvents, CancellationToken ct)
    {
        foreach (var domainEvent in domainEvents)
        {
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());


            var handler = serviceProvider.GetService(handlerType);
            if (handler is null)
                continue;

            var handleMethod = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.Handle))
            ?? throw new InvalidOperationException($"Handler method not found for {handlerType}.");

            try
            {
                handleMethod.Invoke(handler, [domainEvent, ct]);
            }
            catch
            {
                continue;
            }
        }

        return Task.CompletedTask;
    }
}