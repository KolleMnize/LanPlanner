using System;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

public static class RankingEntryDtoMapper
{
    public static RankingEntryDto RankingEntryToRankingEntryDto(RankingEntry entry)
    {
        int? myVote;
        if (entry.MyVote is null)
            myVote = null;
        else
            myVote = entry.MyVote.Value;

        return new RankingEntryDto(
             entry.GameModeId.Value,
            entry.GameName,
            entry.GameModeName,
            entry.AverageStars,
            entry.RatingCount,
            entry.OwnerCount,
            entry.ParticipantCount,
            entry.UpVotes,
            entry.DownVotes,
            entry.Score,
            entry.IsInLibrary,
            entry.VetoCount,
            myVote,
            entry.VetoedByMe
        );
    }
}
