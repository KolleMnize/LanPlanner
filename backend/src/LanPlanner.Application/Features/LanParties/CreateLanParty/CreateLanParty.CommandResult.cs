namespace LanPlanner.Application.Features.LanParties.CreateLanParty;

/// <summary>
/// Result of creating a new LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the newly created LAN party.</param>
public record CreateLanPartyCommandResult(Guid LanPartyId);