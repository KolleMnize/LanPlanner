using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.ChangeGameModeMaxPlayers;

/// <summary>
/// Handler for changing the maximum number of players for a specific game mode within a game.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing game data.</param>
/// <param name="unitOfWork">The unit of work for committing changes.</param>
public class ChangeGameModeMaxPlayersHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<ChangeGameModeMaxPlayersCommand>
{
    /// <summary>
    /// Changes the maximum number of players for a specific game mode within a game.
    /// </summary>
    /// <param name="command">The command containing the game ID, game mode ID, and the new maximum number of players.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(ChangeGameModeMaxPlayersCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var gameModeId = GameModeId.Create(command.GameModeId);
        if (gameModeId.IsError)
            return gameModeId.Errors;

        var newMaxPlayers = MaxPlayers.Create(command.MaxPlayers);
        if (newMaxPlayers.IsError)
            return newMaxPlayers.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var changeResult = game.Value.ChangeMaxPlayers(gameModeId.Value, newMaxPlayers.Value);
        if (changeResult.IsError)
            return changeResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
