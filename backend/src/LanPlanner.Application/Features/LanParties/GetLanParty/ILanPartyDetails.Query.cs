using ErrorOr;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Features.LanParties.GetLanParty;

/// <summary>
/// Defines the contract for reading the details of a LAN party, including the names of its participants.
/// </summary>
public interface ILanPartyDetailsQuery
{
    /// <summary>
    /// Retrieves the details of the specified LAN party.
    /// </summary>
    /// <param name="lanPartyId">The ID of the LAN party.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>The LAN party details, or <see cref="LanPartyErrors.NotFound"/> if the LAN party does not exist.</returns>
    Task<ErrorOr<LanPartyDto>> GetById(LanPartyId lanPartyId, CancellationToken cancellationToken);
}
