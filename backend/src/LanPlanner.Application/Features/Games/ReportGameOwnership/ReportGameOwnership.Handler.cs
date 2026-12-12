using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.ReportGameOwnership;

/// <summary>
/// Handles the reporting of game ownership by an actor.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="gameRepository">The repository for accessing games.</param>
/// <param name="unitOfWork">The unit of work for saving changes.</param>
public class ReportGameOwnershipHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<ReportGameOwnershipCommand>
{
    /// <summary>
    /// Handles the reporting of game ownership by an actor.
    /// </summary>
    /// <param name="command">The command containing the game ID to report ownership for.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(ReportGameOwnershipCommand command, CancellationToken ct = default)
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

        var reportOwnershipResult = game.Value.ReportOwnership(actor.Value.UserId);
        if (reportOwnershipResult.IsError)
            return reportOwnershipResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
