using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.Games.DeleteGame;

/// <summary>
/// Handles the deletion of a game.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing games.</param>
/// <param name="unitOfWork">The unit of work for saving changes.</param>
public class DeleteGameHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteGameCommand, Deleted>
{
    /// <summary>
    /// Handles the deletion of a game.
    /// </summary>
    /// <param name="command">The command containing the ID of the game to delete.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating whether the deletion was successful or an error occurred.</returns>
    public async Task<ErrorOr<Deleted>> Handle(DeleteGameCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors.First();

        if (!actor.Value.IsAdmin)
            return UserErrors.ActorNotAdmin;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var deleteResult = game.Value.Delete();
        if (deleteResult.IsError)
            return deleteResult.Errors;

        var removeResult = await gameRepository.Remove(game.Value, ct);
        if (removeResult.IsError)
            return removeResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Deleted;
    }
}
