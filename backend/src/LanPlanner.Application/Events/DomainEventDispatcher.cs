using ErrorOr;
using LanPlanner.Application.Interfaces;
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
        var dispatchTasks = domainEvents.Select(e => DispatchSingleEvent(e, ct)).ToList();

        try
        {
            await Task.WhenAll(dispatchTasks);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while dispatching domain events.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "One or more domain events failed to dispatch");
            throw;
        }
    }

    private async Task DispatchSingleEvent(IDomainEvent domainEvent, CancellationToken ct)
    {
        var eventType = domainEvent.GetType();
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        var handler = serviceProvider.GetService(handlerType);

        if (handler is null)
            return;

        var handleMethod = GetOrCacheMethod(handlerType);
        if (handleMethod is null)
            return;

        try
        {
            var result = handleMethod.Invoke(handler, [domainEvent, ct]);
            if (result is Task task)
                await task;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while dispatching domain events.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error dispatching domain event {EventType}", eventType.Name);
            return;
        }
    }

    private static MethodInfo? GetOrCacheMethod(Type handlerType)
    {
        return MethodCache.GetOrAdd(handlerType, type =>
            type.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.Handle),
                BindingFlags.Public | BindingFlags.Instance));
    }
}