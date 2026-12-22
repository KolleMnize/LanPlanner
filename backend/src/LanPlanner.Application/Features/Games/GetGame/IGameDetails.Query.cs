using ErrorOr;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Features.Games.GetGame;

/// <summary>
/// Defines the contract for reading the details of a game, including the names of raters and owners.
/// </summary>
public interface IGameDetailsQuery
{
    /// <summary>
    /// Retrieves the details of the specified game.
    /// </summary>
    /// <param name="gameId">The ID of the game.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>The game details, or <see cref="GameErrors.NotFound"/> if the game does not exist.</returns>
    Task<ErrorOr<GameDto>> GetById(GameId gameId, CancellationToken cancellationToken);
}
