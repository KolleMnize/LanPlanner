using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Domain.Tests.LanPartiesTests.Ranking;

public static class RankingEntryTestData
{
    public static RankingEntry Create(
        int? lastGameModeIdDigit = null,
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
        GameModeId gameModeId;
        if (lastGameModeIdDigit != null)
            gameModeId = GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-00000000000{lastGameModeIdDigit}")).Value;
        else
            gameModeId = GameModeId.Create(Guid.NewGuid()).Value;


        return new RankingEntry(
           gameModeId,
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
