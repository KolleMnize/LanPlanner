using ErrorOr;
using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence.Base;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Persistence.Games;

internal class GameRepository(ILogger<GameRepository> logger, LanPlannerDbContext dbContext) : BaseRepository<Game, GameId>(logger, dbContext), IGameRepository
{
    public async Task<ErrorOr<bool>> IsNameTaken(GameName name, CancellationToken cancellationToken)
    {
        try
        {
            return await DbContext.Set<Game>().AnyAsync(g => EF.Property<string>(g, "NameNormalized") == name.Normalized, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to check if a Game name is taken.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to check if a Game name is taken.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to check if a Game name is taken.");
        }
    }
}
