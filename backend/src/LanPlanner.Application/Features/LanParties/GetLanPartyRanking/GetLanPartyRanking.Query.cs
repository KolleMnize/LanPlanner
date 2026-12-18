using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

/// <summary>
/// Represents a query for the ranking of a LAN party.
/// </summary>
/// <param name="LanPartyId">The unique identifier of the LAN party.</param>
public record GetLanPartyRankingQuery(Guid LanPartyId) : IQuery<GetLanPartyRankingQueryResult>;
