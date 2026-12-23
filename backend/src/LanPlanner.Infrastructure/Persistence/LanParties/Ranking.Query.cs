using ErrorOr;
using LanPlanner.Application.Features.LanParties.GetLanPartyRanking;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.LanParties;

internal class RankingQuery(LanPlannerDbContext dbContext, ILogger<RankingQuery> logger) : IRankingQuery
{
    public async Task<ErrorOr<IReadOnlyList<RankingEntry>>> GetEntries(LanPartyId lanPartyId, UserId actorId, CancellationToken ct)
    {
        try
        {
            var query = BuildQuery(lanPartyId, actorId);
            return await query.ToListAsync(ct);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("The operation was canceled while attempting to get the LAN party ranking for actor {ActorId}", actorId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get LAN party ranking for actor {ActorId}", actorId);
            return Error.Unexpected("Failed to get LAN party ranking");
        }
    }

    internal IQueryable<RankingEntry> BuildQuery(LanPartyId lanPartyId, UserId actorId)
    {
        var proposals = dbContext.Set<LanParty>()
            .AsNoTracking()
            .Where(lp => lp.Id == lanPartyId)
            .SelectMany(lp => EF.Property<List<Proposal>>(lp, "proposals"));

        // LanPartyId is a shadow property of Participant, see ParticipantConfiguration
        var participants = dbContext.Set<Participant>()
            .AsNoTracking()
            .Where(p => EF.Property<LanPartyId>(p, "LanPartyId") == lanPartyId);

        var modes = dbContext.Set<Game>()
            .AsNoTracking()
            .SelectMany(g => g.GameModes, (g, m) => new
            {
                ModeId = m.Id,
                ModeName = m.Name,
                GameName = g.Name,
                AverageStars = g.Ratings.Average(r => (double?)EF.Property<int>(r, "Stars")),
                RatingCount = g.Ratings.Count,
                OwnerCount = g.Owners.Count(o => participants.Any(p => p.UserId == o.UserId))
            });

        return proposals
            .LeftJoin(modes, p => p.GameModeId, m => m.ModeId, (p, m) => new { Proposal = p, Mode = m })
            .Select(x => new RankingEntry(
                x.Proposal.GameModeId,
                x.Mode == null ? null : x.Mode.GameName.Value,
                x.Mode == null ? null : x.Mode.ModeName.Value,
                x.Mode == null ? null : x.Mode.AverageStars,
                x.Mode == null ? 0 : x.Mode.RatingCount,
                x.Mode == null ? 0 : x.Mode.OwnerCount,
                participants.Count(),
                EF.Property<List<Vote>>(x.Proposal, "_votes").Count(v => v.Direction == VoteDirection.Up),
                EF.Property<List<Vote>>(x.Proposal, "_votes").Count(v => v.Direction == VoteDirection.Down),
                EF.Property<List<Veto>>(x.Proposal, "_vetos").Count(),
                EF.Property<List<Vote>>(x.Proposal, "_votes")
                    .Where(v => v.UserId == actorId)
                    .Select(v => v.Direction)
                    .FirstOrDefault(),
                EF.Property<List<Veto>>(x.Proposal, "_vetos").Any(v => v.UserId == actorId)));

    }
}
