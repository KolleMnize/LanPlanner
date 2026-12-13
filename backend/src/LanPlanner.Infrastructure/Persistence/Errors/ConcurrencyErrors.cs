using ErrorOr;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Infrastructure.Persistence.Errors;

internal static class ConcurrencyErrors
{
    public static Error? Translate(Type entityType)
    {
        return entityType switch
        {
            _ when entityType == typeof(Game) => GameErrors.ConcurrentlyModified,
            _ when entityType == typeof(GameMode) => GameErrors.ConcurrentlyModified,
            _ when entityType == typeof(GameOwner) => GameErrors.ConcurrentlyModified,
            _ when entityType == typeof(Rating) => GameErrors.ConcurrentlyModified,
            _ when entityType == typeof(LanParty) => LanPartyErrors.ConcurrentlyModified,
            _ when entityType == typeof(Participant) => LanPartyErrors.ConcurrentlyModified,
            _ when entityType == typeof(Proposal) => LanPartyErrors.ConcurrentlyModified,
            _ when entityType == typeof(Vote) => LanPartyErrors.ConcurrentlyModified,
            _ when entityType == typeof(Veto) => LanPartyErrors.ConcurrentlyModified,
            _ => null
        };
    }
}