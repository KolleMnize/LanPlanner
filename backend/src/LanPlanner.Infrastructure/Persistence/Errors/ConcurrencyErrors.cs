using ErrorOr;
using LanPlanner.Domain.Games;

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
            _ => null
        };
    }
}