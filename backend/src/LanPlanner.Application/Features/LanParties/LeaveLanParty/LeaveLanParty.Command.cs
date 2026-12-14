using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.LeaveLanParty;

/// <summary>
/// Command to leave a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
public record LeaveLanPartyCommand(Guid LanPartyId) : ICommand;
