using ErrorOr;
using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.CheckLanPartyLiveAccess;

/// <summary>
/// Query to check live access for a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party to check live access for.</param>
public sealed record CheckLanPartyLiveAccessQuery(Guid LanPartyId) : IQuery<Success>;
