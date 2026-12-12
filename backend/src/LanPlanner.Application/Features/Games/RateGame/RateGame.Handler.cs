using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.RateGame;

/// <summary>
/// Handles the rating of a game by the current actor.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing games.</param>
/// <param name="unitOfWork">The unit of work for saving changes.</param>
public class RateGameHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<RateGameCommand>
{
    /// <summary>
    /// Handles the rating of a game by the current actor. Returns an error if the actor has already rated the game, if the stars are out of range, or if saving changes fails.
    /// </summary>
    /// <param name="command">The command containing the game ID and the rating stars.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or containing errors if the operation failed.</returns>
    public async Task<ErrorOr<Success>> Handle(RateGameCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var stars = Stars.Create(command.Stars);
        if (stars.IsError)
            return stars.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var rateResult = game.Value.Rate(actor.Value.UserId, stars.Value);
        if (rateResult.IsError)
            return rateResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}