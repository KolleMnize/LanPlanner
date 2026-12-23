using ErrorOr;
using LanPlanner.Application.Features.Games;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.Games;

/// <summary>
/// Reads the details of a game in one SQL query, joining <c>users</c> for the names of raters and owners.
/// </summary>
/// <param name="dbContext">The database context used to query games.</param>
/// <param name="logger">The logger used for logging query operations.</param>
internal class GameDetailsQuery(LanPlannerDbContext dbContext, ILogger<GameDetailsQuery> logger) : IGameDetailsQuery
{
    public async Task<ErrorOr<GameDto>> GetById(GameId gameId, CancellationToken ct)
    {
        try
        {
            var game = await BuildQuery(gameId).FirstOrDefaultAsync(ct);
            if (game is null)
                return GameErrors.NotFound;

            return game;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to get the details of game {GameId}", gameId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get the details of game {GameId}", gameId);
            return Error.Unexpected("Failed to get game details");
        }
    }

    /// <summary>
    /// Builds the query for the details of the specified game.
    /// Game modes, ratings and owners are ordered by name.
    /// </summary>
    /// <param name="gameId">The ID of the game.</param>
    /// <returns>An IQueryable with at most one game.</returns>
    internal IQueryable<GameDto> BuildQuery(GameId gameId)
    {
        var users = dbContext.Set<User>();

        return dbContext.Set<Game>()
            .AsNoTracking()
            .Where(g => g.Id == gameId)
            .Select(g => new GameDto(
                g.Id.Value,
                g.Name.Value,
                g.GameModes
                    .OrderBy(m => m.Name)
                    .Select(m => new GameModeDto(m.Id.Value, m.Name.Value, m.MaxPlayers.Value, m.IsDefault))
                    .ToList(),
                g.Ratings
                    .Join(users, r => r.UserId, u => u.Id, (r, u) => new { Rating = r, User = u })
                    .OrderBy(x => x.User.Name)
                    .Select(x => new RatingDto(x.Rating.UserId.Value, x.User.Name, x.Rating.Stars.Value))
                    .ToList(),
                g.Owners
                    .Join(users, o => o.UserId, u => u.Id, (o, u) => new { Owner = o, User = u })
                    .OrderBy(x => x.User.Name)
                    .Select(x => new OwnerDto(x.Owner.UserId.Value, x.User.Name))
                    .ToList()));
    }
}
