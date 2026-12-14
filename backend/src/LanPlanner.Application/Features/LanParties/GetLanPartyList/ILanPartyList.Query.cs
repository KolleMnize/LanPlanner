using ErrorOr;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyList;

/// <summary>
/// Defines the contract for a query that retrieves a list of LAN parties.
/// </summary>
public interface ILanPartyListQuery
{

    /// <summary>
    /// Retrieves a list of LAN parties for the specified actor.
    /// </summary>
    /// <param name="actorId">The ID of the actor requesting the list.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A list of LAN party items wrapped in an ErrorOr result.</returns>
    Task<ErrorOr<IReadOnlyList<LanPartyListItemDto>>> GetList(UserId actorId, CancellationToken ct);
}
