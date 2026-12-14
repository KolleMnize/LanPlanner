using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyList;

/// <summary>
/// Represents a query for retrieving a list of LAN parties.
/// </summary>
public record GetLanPartyListQuery : IQuery<GetLanPartyListQueryResult>;
