using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Domain.Tests.LanPartiesTests.RankingTests;

[TestClass]
public sealed class RankingEntryReadModelTests
{
    [TestMethod]
    public void Score_MoreUpThanDownVotes_ReturnsDifference()
    {
        var entry = new RankingEntry(
            GameModeId: GameModeId.Create(Guid.NewGuid()).Value,
            GameName: "Test Game",
            GameModeName: "Test Mode",
            AverageStars: null,
            RatingCount: 0,
            OwnerCount: 0,
            ParticipantCount: 0,
            UpVotes: 5,
            DownVotes: 3,
            VetoCount: 0,
            MyVote: null,
            VetoedByMe: false
        );

        Assert.AreEqual(2, entry.Score);
    }

    [TestMethod]
    public void Score_NoVotes_ReturnsZero()
    {
        var entry = new RankingEntry(
            GameModeId: GameModeId.Create(Guid.NewGuid()).Value,
            GameName: "Test Game",
            GameModeName: "Test Mode",
            AverageStars: null,
            RatingCount: 0,
            OwnerCount: 0,
            ParticipantCount: 0,
            UpVotes: 0,
            DownVotes: 0,
            VetoCount: 0,
            MyVote: null,
            VetoedByMe: false
        );

        Assert.AreEqual(0, entry.Score);
    }

    [TestMethod]
    public void IsInLibrary_GameNameNull_ReturnsFalse()
    {
        var entry = new RankingEntry(
            GameModeId: GameModeId.Create(Guid.NewGuid()).Value,
            GameName: null,
            GameModeName: "Test Mode",
            AverageStars: null,
            RatingCount: 0,
            OwnerCount: 0,
            ParticipantCount: 0,
            UpVotes: 0,
            DownVotes: 0,
            VetoCount: 0,
            MyVote: null,
            VetoedByMe: false
        );

        Assert.IsFalse(entry.IsInLibrary);
    }
}
