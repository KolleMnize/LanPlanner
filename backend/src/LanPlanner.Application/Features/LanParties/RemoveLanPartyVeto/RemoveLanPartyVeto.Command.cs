using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.RemoveLanPartyVeto;

/// <summary>
/// Command to remove the actor's veto in a LAN party. A user has at most one veto per LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
public record RemoveLanPartyVetoCommand(Guid LanPartyId) : ICommand;
