using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Domain.Tests.LanPartiesTests.RankingTests;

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
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 10, downVotes: 5);
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3);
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
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 0, downVotes: 0);
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 0, downVotes: 5);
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
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.8);
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5);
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
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5);
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: null);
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
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "a game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "A Mode");
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "B Mode");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "a mode");
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game", gameModeName: "B Mode");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 6, downVotes: 3, averageStars: 4.5, gameName: null);
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "B Game");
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, gameName: null);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: null, gameName: "A Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: null);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: null);
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: null);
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
        // Arrange
        var e1 = RankingEntryTestData.Create(gameName: "Catan", gameModeName: "Basis", upVotes: 3, downVotes: 0, averageStars: 2.0, vetoCount: 2, vetoedByMe: true, lastGameModeIdDigit: 9);
        var e2 = RankingEntryTestData.Create(gameName: "Azul", gameModeName: "Basis", upVotes: 2, downVotes: 1, averageStars: 5.0, ratingcount: 1, lastGameModeIdDigit: 8);
        var e3 = RankingEntryTestData.Create(gameName: "Ärger", gameModeName: "Basis", upVotes: 1, averageStars: 3.0, ratingcount: 10, lastGameModeIdDigit: 7);
        var e4 = RankingEntryTestData.Create(gameName: "bingo", gameModeName: "Classic", upVotes: 1, averageStars: 3.0, lastGameModeIdDigit: 6);
        var e5 = RankingEntryTestData.Create(gameName: "Bingo", gameModeName: "duell", upVotes: 1, averageStars: 3.0, lastGameModeIdDigit: 5);
        var e6 = RankingEntryTestData.Create(gameName: "Azul", gameModeName: "Team", upVotes: 1, averageStars: null, lastGameModeIdDigit: 4);
        var e7 = RankingEntryTestData.Create(gameName: null, gameModeName: null, upVotes: 1, averageStars: null, lastGameModeIdDigit: 1);
        var e8 = RankingEntryTestData.Create(gameName: null, gameModeName: null, upVotes: 1, averageStars: null, lastGameModeIdDigit: 2);
        var e9 = RankingEntryTestData.Create(gameName: "Zug", gameModeName: "Basis", upVotes: 0, averageStars: 1.0, lastGameModeIdDigit: 3);
        var e10 = RankingEntryTestData.Create(gameName: "Azul", gameModeName: "Duo", upVotes: 0, downVotes: 2, averageStars: 5.0, lastGameModeIdDigit: 5);

        var expected = new[] { e1, e2, e3, e4, e5, e6, e7, e8, e9, e10 };
        var reversed = expected.Reverse().ToArray();
        var shuffled = new[] { e5, e10, e1, e7, e3, e9, e2, e8, e4, e6 };

        // Act
        var fromReversed = LanPartyRanking.Sort(reversed);
        var fromShuffled = LanPartyRanking.Sort(shuffled);

        // Assert
        CollectionAssert.AreEqual(expected, fromReversed.ToArray());
        CollectionAssert.AreEqual(expected, fromShuffled.ToArray());
    }

    [TestMethod]
    public void Sort_VetoedEntry_KeepsScorePosition()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game", vetoedByMe: true);
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "B Game");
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
    public void Sort_MoreRatings_DoesNotChangeOrder()
    {
        // arrange
        var entryExpectedFirst = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "A Game", ratingcount: 10);
        var entryExpectedSecond = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "B Game", ratingcount: 20);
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
        var entryExpectedFirst = RankingEntryTestData.Create(1, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "Ä Game");
        var entryExpectedSecond = RankingEntryTestData.Create(2, upVotes: 5, downVotes: 3, averageStars: 4.5, gameName: "B Game");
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
