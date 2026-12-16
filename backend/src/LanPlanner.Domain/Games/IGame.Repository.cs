using ErrorOr;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Domain.Games;

public interface IGameRepository : IBaseRepository<Game, GameId>
{
    /// <summary>
    /// Checks if a game name is already taken.
    /// </summary>
    /// <param name="name">The name of the game to check.</param>
    /// <param name="excludeGameId">The ID of the game to exclude from the check, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A boolean indicating if the name is taken.</returns>
    Task<ErrorOr<bool>> IsNameTaken(GameName name, GameId? excludeGameId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a game mode exists in any game.
    /// </summary>
    /// <param name="gameModeId">The ID of the game mode to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A boolean indicating if the game mode exists.</returns>
    Task<ErrorOr<bool>> GameModeExists(GameModeId gameModeId, CancellationToken cancellationToken);
}
