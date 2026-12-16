using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties.RemoveLanPartyVeto;

/// <summary>
/// Handles the command to remove the actor's veto in a LAN party.
/// Does not check that the game mode still exists, so vetos on deleted games stay removable.
/// </summary>
/// <param name="actorProvider">Provides the current actor (user) performing the action.</param>
/// <param name="lanPartyRepository">Repository for accessing LAN party data.</param>
/// <param name="unitOfWork">Unit of work for committing changes to the database.</param>
public class RemoveLanPartyVetoHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<RemoveLanPartyVetoCommand>
{
    /// <summary>
    /// Handles the command.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(RemoveLanPartyVetoCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var lanPartyId = LanPartyId.Create(command.LanPartyId);
        if (lanPartyId.IsError)
            return lanPartyId.Errors;

        var lanParty = await lanPartyRepository.GetById(lanPartyId.Value, ct);
        if (lanParty.IsError)
            return lanParty.Errors;

        var result = lanParty.Value.RemoveVeto(actor.Value.UserId);
        if (result.IsError)
            return result.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;
    }
}
