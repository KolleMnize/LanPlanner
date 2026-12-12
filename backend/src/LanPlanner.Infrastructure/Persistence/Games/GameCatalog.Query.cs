using ErrorOr;
using LanPlanner.Application.Features.Games.GetGameCatalog;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.Games;

internal class GameCatalogQuery(LanPlannerDbContext dbContext, ILogger<GameCatalogQuery> logger) : IGameCatalogQuery
{
    public async Task<ErrorOr<IReadOnlyList<GameCatalogItemDto>>> GetCatalog(UserId actorId, CancellationToken ct)
    {
        try
        {
            var query = BuildQuery(actorId);
            return await query.ToListAsync(ct);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to get the game catalog for actor {ActorId}", actorId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get game catalog for actor {ActorId}", actorId);
            return Error.Unexpected("Failed to get game catalog");
        }
    }

    internal IQueryable<GameCatalogItemDto> BuildQuery(UserId actorId)
    {
        return dbContext.Set<Game>()
            .AsNoTracking()
            .OrderBy(g => EF.Property<string>(g, "NameNormalized"))
            .Select(g => new GameCatalogItemDto(
                g.Id.Value,
                g.Name.Value,
                g.Ratings.Average(r => (double?)EF.Property<int>(r, "Stars")),
                g.Ratings.Count,
                g.Owners.Count,
                g.GameModes.Count,
                g.Owners.Any(o => o.UserId == actorId)));
    }
}