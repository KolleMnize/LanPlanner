using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Domain.Tests.LanPartiesTests.RankingTests;

public static class RankingEntryTestData
{
    public static RankingEntry Create(
        int? lastGameModeIdDigit = null,
        string? gameName = "TestGame",
        string? gameModeName = "TestGameMode",
        double? averageStars = null,
        int ratingCount = 0,
        int ownerCount = 0,
        int participantCount = 0,
        int upVotes = 0,
        int downVotes = 0,
        int vetoCount = 0,
        VoteDirection? myVote = null,
        bool vetoedByMe = false)
    {
        GameModeId gameModeId;
        if (lastGameModeIdDigit != null && lastGameModeIdDigit > 0 && lastGameModeIdDigit <= 9)
            gameModeId = GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-00000000000{lastGameModeIdDigit}")).Value;
        else
            gameModeId = GameModeId.Create(Guid.NewGuid()).Value;


        return new RankingEntry(
           gameModeId,
           gameName,
           gameModeName,
           averageStars,
           ratingCount,
           ownerCount,
           participantCount,
           upVotes,
           downVotes,
           vetoCount,
           myVote,
           vetoedByMe);
    }
}
