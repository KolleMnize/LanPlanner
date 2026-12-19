using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties;

/// <summary>
/// Handles notifications for changes to LAN parties.
/// </summary>
/// <param name="notifier">The live notifier used to send LAN party change notifications.</param>
internal sealed class NotifyLanPartyChangedHandler(ILiveNotifier notifier)
    : IDomainEventHandler<LanPartyCreated>,
      IDomainEventHandler<LanPartyDetailsChanged>,
      IDomainEventHandler<LanPartyEnded>,
      IDomainEventHandler<ModeratorAppointed>,
      IDomainEventHandler<ModeratorDismissed>,
      IDomainEventHandler<ParticipantJoined>,
      IDomainEventHandler<ParticipantLeft>,
      IDomainEventHandler<GameModeProposed>,
      IDomainEventHandler<ProposalRemoved>,
      IDomainEventHandler<GameModeDownvoted>,
      IDomainEventHandler<GameModeUpvoted>,
      IDomainEventHandler<GameModeVetoed>,
      IDomainEventHandler<VetoRemoved>,
      IDomainEventHandler<VoteChanged>,
      IDomainEventHandler<VoteRemoved>,
      IDomainEventHandler<VotingOpened>,
      IDomainEventHandler<VotingClosed>
{
    /// <summary>
    /// Handles the LAN party created event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The LAN party created event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(LanPartyCreated domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the LAN party details changed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The LAN party details changed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(LanPartyDetailsChanged domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the LAN party ended event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The LAN party ended event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(LanPartyEnded domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the moderator appointed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The moderator appointed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(ModeratorAppointed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the moderator dismissed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The moderator dismissed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(ModeratorDismissed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the participant joined event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The participant joined event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(ParticipantJoined domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the participant left event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The participant left event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(ParticipantLeft domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the game mode proposed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode proposed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeProposed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the proposal removed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The proposal removed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(ProposalRemoved domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the game mode downvoted event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode downvoted event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeDownvoted domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the game mode upvoted event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode upvoted event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeUpvoted domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the game mode vetoed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The game mode vetoed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(GameModeVetoed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the veto removed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The veto removed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(VetoRemoved domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the vote changed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The vote changed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(VoteChanged domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the vote removed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The vote removed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(VoteRemoved domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the voting opened event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The voting opened event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(VotingOpened domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    /// <summary>
    /// Handles the voting closed event and notifies the live notifier about the change.
    /// </summary>
    /// <param name="domainEvent">The voting closed event.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task Handle(VotingClosed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }
}