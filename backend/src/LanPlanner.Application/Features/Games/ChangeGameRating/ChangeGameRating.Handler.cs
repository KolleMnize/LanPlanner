using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.ChangeGameRating;

/// <summary>
/// Handles the change of a game's rating by a user.
/// </summary>
/// <param name="actorProvider">The provider for the current actor (user).</param>
/// <param name="gameRepository">The repository for accessing game data.</param>
/// <param name="unitOfWork">The unit of work for committing changes.</param>
public class ChangeGameRatingHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<ChangeGameRatingCommand>
{
    /// <summary>
    /// Handles the change of a game's rating by a user.
    /// </summary>
    /// <param name="command">The command containing the game ID and the new rating.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(ChangeGameRatingCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var stars = Stars.Create(command.NewStars);
        if (stars.IsError)
            return stars.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var ratingChangeResult = game.Value.ChangeRating(actor.Value.UserId, stars.Value);
        if (ratingChangeResult.IsError)
            return ratingChangeResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
