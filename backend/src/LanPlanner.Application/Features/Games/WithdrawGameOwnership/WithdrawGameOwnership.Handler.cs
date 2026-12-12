using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.WithdrawGameOwnership;

/// <summary>
/// Handles the withdrawal of game ownership for the current actor.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing game data.</param>
/// <param name="unitOfWork">The unit of work for committing changes.</param>
public class WithdrawGameOwnershipHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<WithdrawGameOwnershipCommand>
{
    /// <summary>
    /// Handles the withdrawal of game ownership for the current actor.
    /// </summary>
    /// <param name="command">The command containing the game ID for which ownership should be withdrawn.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(WithdrawGameOwnershipCommand command, CancellationToken ct = default)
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

        var withdrawOwnershipResult = game.Value.WithdrawOwnership(actor.Value.UserId);
        if (withdrawOwnershipResult.IsError)
            return withdrawOwnershipResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}