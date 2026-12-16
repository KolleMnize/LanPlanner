using ErrorOr;
using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence.Base;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Persistence.Games;

internal class GameRepository(ILogger<GameRepository> logger, LanPlannerDbContext dbContext) : BaseRepository<Game, GameId>(logger, dbContext), IGameRepository
{

    public override async Task<ErrorOr<Game>> GetById(GameId id, CancellationToken cancellationToken)
    {
        var result = await base.GetById(id, cancellationToken);
        if (result.IsError && result.FirstError.Type == ErrorType.NotFound)
            return GameErrors.NotFound;
        return result;
    }

    public async Task<ErrorOr<bool>> IsNameTaken(GameName name, GameId? excludeGameId, CancellationToken cancellationToken)
    {
        try
        {
            return await DbContext.Set<Game>().AnyAsync(g => EF.Property<string>(g, "NameNormalized") == name.Normalized && g.Id != excludeGameId, cancellationToken);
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

    public async Task<ErrorOr<bool>> GameModeExists(GameModeId gameModeId, CancellationToken cancellationToken)
    {
        try
        {
            return await DbContext.Set<Game>().AnyAsync(g => g.GameModes.Any(m => m.Id == gameModeId), cancellationToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to check if a GameMode exists.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to check if a GameMode exists.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to check if a GameMode exists.");
        }
    }
}
