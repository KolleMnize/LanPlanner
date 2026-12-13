using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.LanParties.CreateLanParty;

/// <summary>
/// Handler for creating a new LAN party.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="lanPartyRepository">The repository for LAN parties.</param>
/// <param name="unitOfWork">The unit of work for committing changes.</param>
public class CreateLanPartyHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateLanPartyCommand, CreateLanPartyCommandResult>
{
    public async Task<ErrorOr<CreateLanPartyCommandResult>> Handle(CreateLanPartyCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var lanPartyName = LanPartyName.Create(command.Name);
        if (lanPartyName.IsError)
            return lanPartyName.Errors;

        var lanParty = LanParty.Create(
            LanPartyId.New(),
            actor.Value.UserId,
            lanPartyName.Value,
            command.Start,
            command.End);
        if (lanParty.IsError)
            return lanParty.Errors;

        var createResult = await lanPartyRepository.Create(lanParty.Value, ct);
        if (createResult.IsError)
            return createResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return new CreateLanPartyCommandResult(lanParty.Value.Id.Value);
    }
}