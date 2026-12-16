using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties.ChangeLanPartyVote;

/// <summary>
/// Handles the command to flip the actor's vote for a proposed game mode of a LAN party.
/// </summary>
/// <param name="actorProvider">Provides the current actor (user) performing the action.</param>
/// <param name="lanPartyRepository">Repository for accessing LAN party data.</param>
/// <param name="gameRepository">Repository for checking that the game mode exists.</param>
/// <param name="unitOfWork">Unit of work for committing changes to the database.</param>
public class ChangeLanPartyVoteHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository,
    IGameRepository gameRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<ChangeLanPartyVoteCommand>
{
    /// <summary>
    /// Handles the command.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(ChangeLanPartyVoteCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var lanPartyId = LanPartyId.Create(command.LanPartyId);
        if (lanPartyId.IsError)
            return lanPartyId.Errors;

        var gameModeId = GameModeId.Create(command.GameModeId);
        if (gameModeId.IsError)
            return gameModeId.Errors;

        var lanParty = await lanPartyRepository.GetById(lanPartyId.Value, ct);
        if (lanParty.IsError)
            return lanParty.Errors;

        var gameModeExists = await gameRepository.GameModeExists(gameModeId.Value, ct);
        if (gameModeExists.IsError)
            return gameModeExists.Errors;

        if (!gameModeExists.Value)
            return GameErrors.GameModeNotFound;

        var result = lanParty.Value.ChangeVote(actor.Value.UserId, gameModeId.Value);
        if (result.IsError)
            return result.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
