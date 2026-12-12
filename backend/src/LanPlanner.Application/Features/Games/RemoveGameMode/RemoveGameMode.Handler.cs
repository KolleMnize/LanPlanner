using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.Games.RemoveGameMode;

/// <summary>
/// Handles the removal of a game mode from a game.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing games.</param>
/// <param name="unitOfWork">The unit of work for persisting changes.</param>
public class RemoveGameModeHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<RemoveGameModeCommand>
{
    /// <summary>
    /// Handles the removal of a game mode from a game.
    /// </summary>
    /// <param name="command">The command containing the game ID and game mode ID to remove.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(RemoveGameModeCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;
        if (!actor.Value.IsAdmin)
            return UserErrors.ActorNotAdmin;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var gameModeId = GameModeId.Create(command.GameModeId);
        if (gameModeId.IsError)
            return gameModeId.Errors;

        var removeResult = game.Value.RemoveMode(gameModeId.Value);
        if (removeResult.IsError)
            return removeResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
