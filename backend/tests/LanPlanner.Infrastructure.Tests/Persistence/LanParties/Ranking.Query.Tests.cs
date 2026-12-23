using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence;
using LanPlanner.Infrastructure.Persistence.LanParties;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LanPlanner.Infrastructure.Tests.Persistence.LanParties;

[TestClass]
public sealed class RankingQueryTests
{
    // EF Core writes each SQL line break as Environment.NewLine and indents subqueries by 4 spaces
    private static readonly string NewLine = Environment.NewLine + "    ";

    private static RankingQuery CreateQuery(LanPlannerDbContext context) =>
        new(context, NullLogger<RankingQuery>.Instance);

    private static LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }

    private static string BuildSql(LanPartyId? lanPartyId = null, UserId? actorId = null)
    {
        using var context = CreateContext();
        var query = CreateQuery(context);
        return query
            .BuildQuery(lanPartyId ?? LanPartyId.New(), actorId ?? UserId.New())
            .ToQueryString();
    }

    [TestMethod]
    public void BuildQuery_GameModeExists_ReturnsNamesAndStars()
    {
        // Arrange
        // (no data needed: the test checks the generated SQL)

        // Act
        var sql = BuildSql();

        // Assert
        Assert.Contains("INNER JOIN game_modes AS g0 ON g.\"Id\" = g0.\"GameId\"", sql);
        Assert.Contains("g.\"Name\", g0.\"Id\" AS \"Id0\", g0.\"Name\" AS \"Name0\"", sql);
        Assert.Contains("SELECT avg(g1.\"Stars\"::double precision)", sql);
    }

    [TestMethod]
    public void BuildQuery_GameDeleted_ReturnsEntryWithoutNamesAndStars()
    {
        // Arrange
        // (no data needed: the test checks the generated SQL)

        // Act
        var sql = BuildSql();

        // Assert
        Assert.Contains("LEFT JOIN (", sql);
        Assert.Contains(") AS s ON l0.\"GameModeId\" = s.\"Id0\"", sql);
    }

    [TestMethod]
    public void BuildQuery_GameUnrated_ReturnsNullAverageStarsAndZeroRatingCount()
    {
        // Arrange
        // (no data needed: the test checks the generated SQL)

        // Act
        var sql = BuildSql();

        // Assert
        // avg over no rows is NULL in SQL; COALESCE would turn "unrated" into 0 stars
        Assert.DoesNotContain("COALESCE", sql);
        Assert.Contains("SELECT avg(g1.\"Stars\"::double precision)", sql);
        Assert.Contains($"SELECT count(*)::int{NewLine}FROM game_ratings", sql);
    }

    [TestMethod]
    public void BuildQuery_Owners_CountsOnlyParticipantsOfLanParty()
    {
        // Arrange
        var lanPartyId = LanPartyId.New();

        // Act
        var sql = BuildSql(lanPartyId: lanPartyId);

        // Assert
        Assert.Contains($"@lanPartyId='{lanPartyId.Value}'", sql);
        Assert.MatchesRegex(
            """
            SELECT count\(\*\)::int\s+FROM game_owners AS (?<owner>\w+)\s+WHERE [^()]*"GameId" AND EXISTS \(\s+SELECT 1\s+FROM lan_party_participants AS (?<participant>\w+)\s+WHERE \k<participant>\."LanPartyId" = @lanPartyId AND \k<participant>\."UserId" = \k<owner>\."UserId"\)
            """,
            sql);
    }

    [TestMethod]
    public void BuildQuery_Participants_ReturnsParticipantCount()
    {
        // Arrange
        // (no data needed: the test checks the generated SQL)

        // Act
        var sql = BuildSql();

        // Assert
        Assert.MatchesRegex(
            """
            SELECT count\(\*\)::int\s+FROM lan_party_participants AS (?<participant>\w+)\s+WHERE \k<participant>\."LanPartyId" = @lanPartyId\)
            """,
            sql);
    }

    [TestMethod]
    public void BuildQuery_VotesAndVetos_ReturnsCounts()
    {
        // Arrange
        var up = VoteDirection.Up.Value;
        var down = VoteDirection.Down.Value;

        // Act
        var sql = BuildSql();

        // Assert
        Assert.Contains($"\"Direction\" = {up})", sql);
        Assert.Contains($"\"Direction\" = {down})", sql);
        Assert.Contains($"SELECT count(*)::int{NewLine}FROM lan_party_vetos", sql);
    }

    [TestMethod]
    public void BuildQuery_ActorVotedAndVetoed_ReturnsMyVoteAndVetoedByMe()
    {
        // Arrange
        var actorId = UserId.New();

        // Act
        var sql = BuildSql(actorId: actorId);

        // Assert
        // EF names the second use of the parameter @actorId0: the first is the vote, the second the veto
        Assert.Contains($"@actorId='{actorId.Value}'", sql);
        Assert.Contains($"= @actorId{NewLine}LIMIT 1", sql);
        Assert.Contains("= @actorId0)", sql);
    }

    [TestMethod]
    public void BuildQuery_ActorNotVoted_ReturnsNullMyVote()
    {
        // Arrange
        // (no data needed: the test checks the generated SQL)

        // Act
        var sql = BuildSql();

        // Assert
        // the subquery yields NULL without a matching vote; COALESCE would turn it into a vote
        Assert.DoesNotContain("COALESCE", sql);
        Assert.Contains($".\"Direction\"{NewLine}FROM lan_party_votes", sql);
    }

    [TestMethod]
    public void BuildQuery_OtherLanParty_ReturnsOnlyEntriesOfRequestedLanParty()
    {
        // Arrange
        var lanPartyId = LanPartyId.New();

        // Act
        var sql = BuildSql(lanPartyId: lanPartyId);

        // Assert
        Assert.Contains($"@lanPartyId='{lanPartyId.Value}'", sql);
        Assert.Contains("WHERE l.\"Id\" = @lanPartyId", sql);
    }
}
