using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.RenameGameMode;

/// <summary>
/// Handler to process the command for renaming a game mode within a game.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing games.</param>
/// <param name="unitOfWork">The unit of work for committing changes.</param>
public class RenameGameModeHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<RenameGameModeCommand>
{

    /// <summary>
    /// Handles the command to rename a game mode within a game.
    /// </summary>
    /// <param name="command">The command containing the details for renaming the game mode.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result of the operation, indicating success or failure.</returns>
    public async Task<ErrorOr<Success>> Handle(RenameGameModeCommand command, CancellationToken ct = default)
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

        var newName = GameModeName.Create(command.NewGameModeName);
        if (newName.IsError)
            return newName.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var renameResult = game.Value.RenameMode(gameModeId.Value, newName.Value);
        if (renameResult.IsError)
            return renameResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}