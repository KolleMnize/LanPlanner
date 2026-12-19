using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games.Events;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games;

/// <summary>
/// Handles catalog change notifications for games.
/// </summary>
/// <param name="notifier">The live notifier used to notify about catalog changes.</param>
internal sealed class NotifyCatalogChangedHandler(ILiveNotifier notifier)
    : IDomainEventHandler<GameCreated>,
      IDomainEventHandler<GameDeleted>,
      IDomainEventHandler<GameModeAdded>,
      IDomainEventHandler<GameModeMaxPlayersChanged>,
      IDomainEventHandler<GameModeRemoved>,
      IDomainEventHandler<GameModeRenamed>,
      IDomainEventHandler<GameOwnershipReported>,
      IDomainEventHandler<GameOwnershipWithdrawn>,
      IDomainEventHandler<GameRated>,
      IDomainEventHandler<GameRatingChanged>,
      IDomainEventHandler<GameRatingRemoved>,
      IDomainEventHandler<GameRenamed>
{
    /// <summary>
    /// Handles the game created event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game created event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameCreated domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.Id, ct);
    }

    /// <summary>
    /// Handles the game deleted event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game deleted event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameDeleted domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game mode added event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode added event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeAdded domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game mode max players changed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode max players changed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeMaxPlayersChanged domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game mode removed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode removed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeRemoved domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game mode renamed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode renamed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeRenamed domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game ownership reported event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game ownership reported event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameOwnershipReported domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game ownership withdrawn event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game ownership withdrawn event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns> 
    public Task Handle(GameOwnershipWithdrawn domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game rated event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game rated event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameRated domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game rating changed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game rating changed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameRatingChanged domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game rating removed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game rating removed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameRatingRemoved domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }

    /// <summary>
    /// Handles the game renamed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game renamed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameRenamed domainEvent, CancellationToken ct)
    {
        return notifier.CatalogChanged(domainEvent.GameId, ct);
    }
}
