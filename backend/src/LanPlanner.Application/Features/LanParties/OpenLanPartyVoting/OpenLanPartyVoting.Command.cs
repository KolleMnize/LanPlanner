using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.OpenLanPartyVoting;

/// <summary>
/// Command to open the voting of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
public record OpenLanPartyVotingCommand(Guid LanPartyId) : ICommand;
