using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.RenameGame;

/// <summary>
/// Handles the renaming of a game.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing game data.</param>
/// <param name="unitOfWork">The unit of work for committing changes.</param>
public class RenameGameHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<RenameGameCommand>
{
    /// <summary>
    /// Handles the execution of the rename game command.
    /// </summary>
    /// <param name="command">The command containing the game ID and the new name.</param>
    /// <param name="ct">Cancellation token for the operation.</param>
    /// <returns>An ErrorOr containing the result of the rename operation.</returns>
    public async Task<ErrorOr<Success>> Handle(RenameGameCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var newName = GameName.Create(command.NewName);
        if (newName.IsError)
            return newName.Errors;

        var isNameTaken = await gameRepository.IsNameTaken(newName.Value, gameId.Value, ct);
        if (isNameTaken.IsError)
            return isNameTaken.Errors;
        if (isNameTaken.Value)
            return GameErrors.NameAlreadyTaken;

        var renameResult = game.Value.Rename(newName.Value);
        if (renameResult.IsError)
            return renameResult.Errors;

        var result = await unitOfWork.SaveChanges(ct);
        if (result.IsError)
            return result.Errors;

        return Result.Success;
    }
}