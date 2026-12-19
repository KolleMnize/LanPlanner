using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties;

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
    public Task Handle(LanPartyCreated domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(LanPartyDetailsChanged domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(LanPartyEnded domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(ModeratorAppointed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(ModeratorDismissed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(ParticipantJoined domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(ParticipantLeft domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(GameModeProposed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(ProposalRemoved domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(GameModeDownvoted domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(GameModeUpvoted domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(GameModeVetoed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(VetoRemoved domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(VoteChanged domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(VoteRemoved domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(VotingOpened domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }

    public Task Handle(VotingClosed domainEvent, CancellationToken ct)
    {
        return notifier.LanPartyChanged(domainEvent.LanPartyId, ct);
    }
}