using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.RemoveGameRating;

/// <summary>
/// Handler for removing a game rating by the current actor.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing games.</param>
/// <param name="unitOfWork">The unit of work for saving changes.</param>
public class RemoveGameRatingHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<RemoveGameRatingCommand>
{
    /// <summary>
    /// Handles the removal of a game rating by the current actor.
    /// </summary>
    /// <param name="command">The command containing the game ID.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or failure.</returns>
    public async Task<ErrorOr<Success>> Handle(RemoveGameRatingCommand command, CancellationToken ct = default)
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

        var ratingRemoveResult = game.Value.RemoveRating(actor.Value.UserId);
        if (ratingRemoveResult.IsError)
            return ratingRemoveResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}