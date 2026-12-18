using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.Ranking;
using LanPlanner.Domain.Tests.Ranking;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

[TestClass]
public sealed class LanPartyRankingDomainServiceTests
{
    [TestMethod]
    public void Sort_NoEntries_ReturnsEmpty()
    {
        // act
        var result = LanPartyRanking.Sort(Array.Empty<RankingEntry>());

        // assert
        Assert.HasCount(0, result);
    }

    [TestMethod]
    public void Sort_DifferentScores_HigherScoreFirst()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 10, DownVotes: 5);
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst

        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_NegativeScore_StandsBehindZeroScore()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 0, DownVotes: 0);
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 0, DownVotes: 5);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SameScore_HigherAverageStarsFirst()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.8);
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SameScore_RatedBeforeUnrated()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5);
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: null);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SameScoreAndStars_OrdersByGameName()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SameScoreAndStars_GameNameIgnoresCase()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "a game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SameGame_OrdersByGameModeName()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "A Mode");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "B Mode");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SameGame_GameModeNameIgnoresCase()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "a mode");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "B Mode");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_UnavailableWithHigherScore_StandsBeforeAvailable()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 6, DownVotes: 3, averageStars: 4.5, gameName: null);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_UnavailableWithSameScore_StandsBehindAvailable()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_UnavailableWithSameScore_StandsBehindUnratedAvailable()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: null, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null);
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_SeveralUnavailableWithSameScore_OrderedByGameModeId()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null,
            gameModeId: GameModeId.Create(Guid.Parse("00000000-0000-0000-0000-000000000001")).Value
        );
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null,
            gameModeId: GameModeId.Create(Guid.Parse("00000000-0000-0000-0000-000000000002")).Value
        );
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_UnsortedInput_DoesNotDependOnInputOrder()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_VetoedEntry_KeepsScorePosition()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", VetoedByMe: true);
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }

    [TestMethod]
    public void Sort_GameNameWithUmlaut_SortsWithBaseLetter()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "Ä Game");
        var entryExpectedSecond = RankingEntryTestData.Create(UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
        var entries = new[]
        {
            entryExpectedSecond,
            entryExpectedFirst
        };

        // act
        var result = LanPartyRanking.Sort(entries);

        // assert
        Assert.AreEqual(entryExpectedFirst, result[0]);
        Assert.AreEqual(entryExpectedSecond, result[1]);
    }
}
