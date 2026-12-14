using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.EndLanParty;

/// <summary>
/// Command to end a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
public record EndLanPartyCommand(Guid LanPartyId) : ICommand;
