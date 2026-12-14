using ErrorOr;
using LanPlanner.Application.Features.LanParties.GetLanPartyList;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.LanParties;

/// <summary>
/// Query for retrieving a list of LAN parties for a specific user.
/// </summary>
/// <param name="dbContext">The database context used to query LAN parties.</param>
/// <param name="logger">The logger used for logging query operations.</param>
internal class LanPartyListQuery(LanPlannerDbContext dbContext, ILogger<LanPartyListQuery> logger) : ILanPartyListQuery
{
    /// <summary>
    /// Retrieves a list of LAN parties for the specified user.
    /// </summary>
    /// <param name="actorId">The ID of the user for whom to retrieve LAN parties.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A list of LAN party items for the specified user.</returns>
    public async Task<ErrorOr<IReadOnlyList<LanPartyListItemDto>>> GetList(UserId actorId, CancellationToken ct)
    {
        try
        {
            var query = BuildQuery(actorId);
            return await query.ToListAsync(ct);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to get the LAN party list for actor {ActorId}", actorId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get LAN party list for actor {ActorId}", actorId);
            return Error.Unexpected("Failed to get LAN party list");
        }
    }

    /// <summary>
    /// Builds the query for retrieving LAN parties for the specified user.
    /// </summary>
    /// <param name="actorId">The ID of the user for whom to build the query.</param>
    /// <returns>An IQueryable representing the LAN parties for the specified user.</returns>
    internal IQueryable<LanPartyListItemDto> BuildQuery(UserId actorId)
    {
        return dbContext.Set<LanParty>()
            .AsNoTracking()
            .OrderByDescending(lp => lp.Start)
            .ThenBy(lp => lp.Name)
            .Select(lp => new
            {
                LanParty = lp,
                IsParticipant = EF.Property<List<Participant>>(lp, "participants")
                .Any(p => p.UserId == actorId)
            })
            .Select(lp => new LanPartyListItemDto(
                lp.LanParty.Id.Value,
                lp.LanParty.Name.Value,
                lp.IsParticipant,
                lp.LanParty.IsEnded,
                lp.IsParticipant ? lp.LanParty.Start : null,
                lp.IsParticipant ? lp.LanParty.End : null,
                lp.IsParticipant ? lp.LanParty.VotingIsOpen : null));
    }
}
