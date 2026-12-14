using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.GetLanParty;

/// <summary>
/// Query to get a specific LAN party by its ID.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party to retrieve.</param>
public record GetLanPartyQuery(Guid LanPartyId) : IQuery<GetLanPartyQueryResult>;
