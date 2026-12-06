using LanPlanner.Domain.SharedKernel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Reflection;

namespace LanPlanner.Application.Events;

public class DomainEventDispatcher(IServiceProvider serviceProvider, ILogger<DomainEventDispatcher> logger) : IDomainEventDispatcher
{
    private static readonly ConcurrentDictionary<Type, MethodInfo?> MethodCache = new();

    public async Task Dispatch(IReadOnlyList<IDomainEvent> domainEvents, CancellationToken ct)
    {
        foreach (var domainEvent in domainEvents)
        {
            var eventType = domainEvent.GetType();
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
            var handleMethod = GetOrCacheMethod(handlerType);
            if (handleMethod is null)
                continue;

            foreach (var singleHandler in serviceProvider.GetServices(handlerType))
            {
                try
                {
                    await (Task)handleMethod.Invoke(singleHandler, [domainEvent, ct])!;
                }
                catch (OperationCanceledException)
                {
                    logger.LogDebug("Operation was canceled while dispatching domain events.");
                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error dispatching domain event {EventType}", eventType.Name);
                    continue;
                }
            }
        }
    }

    private static MethodInfo? GetOrCacheMethod(Type handlerType)
    {
        return MethodCache.GetOrAdd(handlerType, type =>
            type.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.Handle),
                BindingFlags.Public | BindingFlags.Instance));
    }
}