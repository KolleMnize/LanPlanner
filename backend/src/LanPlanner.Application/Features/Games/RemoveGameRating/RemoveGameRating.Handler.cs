using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.RemoveGameRating;

public class RemoveGameRatingHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<RemoveGameRatingCommand>
{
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