using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Domain.Tests.LanPartiesTests.Ranking;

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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 10, DownVotes: 5);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 0, DownVotes: 0);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 0, DownVotes: 5);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.8);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: null);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "a game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "A Mode");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "B Mode");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "a mode");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "B Mode");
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
    public void Sort_NotInLibraryWithHigherScore_StandsBeforeInLibrary()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 6, DownVotes: 3, averageStars: 4.5, gameName: null);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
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
    public void Sort_NotInLibraryWithSameScore_StandsBehindInLibrary()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null);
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
    public void Sort_NotInLibraryWithSameScore_StandsBehindUnratedInLibrary()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: null, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null);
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
    public void Sort_SeveralNotInLibraryWithSameScore_OrderedByGameModeId()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: null);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "A Game", VetoedByMe: true);
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "Ä Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, UpVotes: 5, DownVotes: 3, averageStars: 4.5, gameName: "B Game");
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
