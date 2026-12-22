using System.Text.RegularExpressions;
using LanPlanner.Domain.LanParties;
using LanPlanner.Infrastructure.Persistence;
using LanPlanner.Infrastructure.Persistence.LanParties;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LanPlanner.Infrastructure.Tests.Persistence.LanParties;

[TestClass]
public class LanPartyDetailsQueryTests
{
    private static LanPartyDetailsQuery CreateQuery(LanPlannerDbContext context) =>
        new(context, NullLogger<LanPartyDetailsQuery>.Instance);

    private static LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }

    [TestMethod]
    public void BuildQuery_ValidId_TranslatesToSql()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(LanPartyId.New()).ToQueryString();

        // Assert
        Assert.IsFalse(string.IsNullOrWhiteSpace(sql));
    }

    [TestMethod]
    public void BuildQuery_ValidId_FiltersById()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(LanPartyId.New()).ToQueryString();

        // Assert
        StringAssert.Contains(sql, "WHERE l.\"Id\" = @lanPartyId");
    }

    [TestMethod]
    public void BuildQuery_ValidId_JoinsUsersForParticipants()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(LanPartyId.New()).ToQueryString();

        // Assert
        StringAssert.Matches(sql, new Regex(@"FROM lan_party_participants AS (\w+)\s+INNER JOIN users AS (\w+) ON \1\.""UserId"" = \2\.""Id"""));
        StringAssert.Contains(sql, "\"IsModerator\"");
    }

    [TestMethod]
    public void BuildQuery_ValidId_OrdersParticipantsByName()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(LanPartyId.New()).ToQueryString();

        // Assert
        var orderBy = sql[sql.IndexOf("ORDER BY", StringComparison.Ordinal)..];
        StringAssert.Matches(orderBy, new Regex(@"\w+\.""Name"""));
    }

    [TestMethod]
    public void BuildQuery_ValidId_ReadsProposals()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(LanPartyId.New()).ToQueryString();

        // Assert
        StringAssert.Contains(sql, "LEFT JOIN lan_party_proposals");
        StringAssert.Contains(sql, "\"GameModeId\"");
    }
}
