using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Ranking;

namespace LanPlanner.Domain.Tests.Ranking;

public static class RankingEntryTestData
{
    public static RankingEntry Create(
        GameModeId? gameModeId = null,
        string? gameName = "TestGame",
        string? gameModeName = "TestGameMode",
        double? averageStars = 0,
        int Ratingcount = 0,
        int UpVotes = 0,
        int DownVotes = 0,
        int VetoCount = 0,
        VoteDirection? MyVote = null,
        bool VetoedByMe = false)
    {

        return new RankingEntry(
           gameModeId ?? GameModeId.Create(Guid.NewGuid()).Value,
           gameName,
           gameModeName,
           averageStars,
           Ratingcount,
           UpVotes,
           DownVotes,
           VetoCount,
           MyVote,
           VetoedByMe);
    }
}
