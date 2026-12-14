namespace LanPlanner.Application.Features.LanParties.GetLanParty;

/// <summary>
/// Result of the query to get a specific LAN party.
/// </summary>
/// <param name="LanParty">The LAN party retrieved by the query.</param>
public record GetLanPartyQueryResult(LanPartyDto LanParty);
