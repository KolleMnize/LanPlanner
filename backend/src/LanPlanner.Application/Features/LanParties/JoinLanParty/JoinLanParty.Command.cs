using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.JoinLanParty;

/// <summary>
/// Command to join a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
public record JoinLanPartyCommand(Guid LanPartyId) : ICommand;
