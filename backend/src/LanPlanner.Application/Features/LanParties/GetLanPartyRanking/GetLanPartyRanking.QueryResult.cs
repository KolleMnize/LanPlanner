namespace LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

/// <summary>
/// Represents the result of a query for the ranking of a LAN party.
/// </summary>
/// <param name="Entries">The list of ranking entries for the LAN party.</param>
public record GetLanPartyRankingQueryResult(IReadOnlyList<RankingEntryDto> Entries);
