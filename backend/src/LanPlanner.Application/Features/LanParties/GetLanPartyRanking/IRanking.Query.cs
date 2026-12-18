using ErrorOr;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

/// <summary>
/// Represents a query for retrieving the ranking entries of a LAN party.
/// </summary>
public interface IRankingQuery
{
    /// <summary>
    /// Gets the ranking entries for a LAN party.
    /// </summary>
    /// <param name="lanPartyId">The unique identifier of the LAN party.</param>
    /// <param name="actorId">The unique identifier of the user making the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of ranking entries for the LAN party.</returns>
    Task<ErrorOr<IReadOnlyList<RankingEntry>>> GetEntries(LanPartyId lanPartyId, UserId actorId, CancellationToken cancellationToken);
}