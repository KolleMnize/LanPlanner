using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties.ChangeLanPartyDetails;

/// <summary>
/// Handles the change of LAN party details.
/// </summary>
/// <param name="actorProvider">Provides the current actor (user) performing the action.</param>
/// <param name="lanPartyRepository">Repository for accessing LAN party data.</param>
/// <param name="unitOfWork">Unit of work for committing changes to the database.</param>
public class ChangeLanPartyDetailsHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<ChangeLanPartyDetailsCommand>
{
    /// <summary>
    /// Handles the command to change LAN party details.
    /// </summary>
    /// <param name="command">The command containing the new LAN party details.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Result indicating success or failure of the operation.</returns>
    public async Task<ErrorOr<Success>> Handle(ChangeLanPartyDetailsCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var lanPartyId = LanPartyId.Create(command.LanPartyId);
        if (lanPartyId.IsError)
            return lanPartyId.Errors;

        var lanPartyName = LanPartyName.Create(command.Name);
        if (lanPartyName.IsError)
            return lanPartyName.Errors;

        var lanParty = await lanPartyRepository.GetById(lanPartyId.Value, ct);
        if (lanParty.IsError)
            return lanParty.Errors;

        var changeDetailsResult =
            lanParty.Value.ChangeDetails(
                actor.Value.UserId,
                lanPartyName.Value,
                command.Start,
                command.End);
        if (changeDetailsResult.IsError)
            return changeDetailsResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return Result.Success;

    }
}