using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties.RemoveLanPartyProposal;

/// <summary>
/// Handles the command to remove a game mode proposal from a LAN party.
/// Does not check that the game mode still exists, so proposals of deleted games stay removable.
/// </summary>
/// <param name="actorProvider">Provides the current actor (user) performing the action.</param>
/// <param name="lanPartyRepository">Repository for accessing LAN party data.</param>
/// <param name="unitOfWork">Unit of work for committing changes to the database.</param>
public class RemoveLanPartyProposalHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<RemoveLanPartyProposalCommand>
{
    /// <summary>
    /// Handles the command.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(RemoveLanPartyProposalCommand command, CancellationToken ct = default)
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

        var result = lanParty.Value.RemoveProposal(actor.Value.UserId, gameModeId.Value);
        if (result.IsError)
            return result.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
