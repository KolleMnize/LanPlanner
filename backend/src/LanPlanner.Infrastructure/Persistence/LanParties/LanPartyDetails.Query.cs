using ErrorOr;
using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Features.LanParties.GetLanParty;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.LanParties;

/// <summary>
/// Reads the details of a LAN party in one SQL query, joining <c>users</c> for the names of the participants.
/// Access rules (R1) are checked by the handler, not here.
/// </summary>
/// <param name="dbContext">The database context used to query LAN parties.</param>
/// <param name="logger">The logger used for logging query operations.</param>
internal class LanPartyDetailsQuery(LanPlannerDbContext dbContext, ILogger<LanPartyDetailsQuery> logger) : ILanPartyDetailsQuery
{
    public async Task<ErrorOr<LanPartyDto>> GetById(LanPartyId lanPartyId, CancellationToken ct)
    {
        try
        {
            var lanParty = await BuildQuery(lanPartyId).FirstOrDefaultAsync(ct);
            if (lanParty is null)
                return LanPartyErrors.NotFound;

            return lanParty;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to get the details of LAN party {LanPartyId}", lanPartyId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get the details of LAN party {LanPartyId}", lanPartyId);
            return Error.Unexpected("Failed to get LAN party details");
        }
    }

    /// <summary>
    /// Builds the query for the details of the specified LAN party. Participants are ordered by name.
    /// </summary>
    /// <param name="lanPartyId">The ID of the LAN party.</param>
    /// <returns>An IQueryable with at most one LAN party.</returns>
    internal IQueryable<LanPartyDto> BuildQuery(LanPartyId lanPartyId)
    {
        var users = dbContext.Set<User>();

        return dbContext.Set<LanParty>()
            .AsNoTracking()
            .Where(lp => lp.Id == lanPartyId)
            .Select(lp => new LanPartyDto(
                lp.Id.Value,
                lp.Name.Value,
                lp.Start,
                lp.End,
                lp.VotingIsOpen,
                lp.IsEnded,
                EF.Property<List<Participant>>(lp, "participants")
                    .Join(users, p => p.UserId, u => u.Id, (p, u) => new { Participant = p, User = u })
                    .OrderBy(x => x.User.Name)
                    .Select(x => new ParticipantDto(x.Participant.UserId.Value, x.User.Name, x.Participant.IsModerator))
                    .ToList(),
                EF.Property<List<Proposal>>(lp, "proposals")
                    .Select(p => p.GameModeId.Value)
                    .ToList()));
    }
}
