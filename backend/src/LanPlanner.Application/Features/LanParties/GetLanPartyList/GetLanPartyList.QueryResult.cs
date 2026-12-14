namespace LanPlanner.Application.Features.LanParties.GetLanPartyList;

/// <summary>
/// Represents the result of a query for a list of LAN parties.
/// </summary>
/// <param name="LanParties">The list of LAN parties returned by the query.</param>
public record GetLanPartyListQueryResult(IReadOnlyList<LanPartyListItemDto> LanParties);