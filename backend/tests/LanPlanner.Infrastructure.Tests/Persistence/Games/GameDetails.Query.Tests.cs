using System.Text.RegularExpressions;
using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence;
using LanPlanner.Infrastructure.Persistence.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LanPlanner.Infrastructure.Tests.Persistence.Games;

[TestClass]
public class GameDetailsQueryTests
{
    private static GameDetailsQuery CreateQuery(LanPlannerDbContext context) =>
        new(context, NullLogger<GameDetailsQuery>.Instance);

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
        var sql = query.BuildQuery(GameId.New()).ToQueryString();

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
        var sql = query.BuildQuery(GameId.New()).ToQueryString();

        // Assert
        StringAssert.Contains(sql, "WHERE g.\"Id\" = @gameId");
    }

    [TestMethod]
    public void BuildQuery_ValidId_JoinsUsersForRatingsAndOwners()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(GameId.New()).ToQueryString();

        // Assert
        Assert.HasCount(2, Regex.Matches(sql, "INNER JOIN users"), sql);
        StringAssert.Matches(sql, new Regex(@"FROM game_ratings AS (\w+)\s+INNER JOIN users AS (\w+) ON \1\.""UserId"" = \2\.""Id"""));
        StringAssert.Matches(sql, new Regex(@"FROM game_owners AS (\w+)\s+INNER JOIN users AS (\w+) ON \1\.""UserId"" = \2\.""Id"""));
    }

    [TestMethod]
    public void BuildQuery_ValidId_SelectsIsDefault()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(GameId.New()).ToQueryString();

        // Assert
        StringAssert.Contains(sql, "\"IsDefault\"");
    }

    [TestMethod]
    public void BuildQuery_ValidId_OrdersModesRatingsAndOwnersByName()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);

        // Act
        var sql = query.BuildQuery(GameId.New()).ToQueryString();

        // Assert
        var orderBy = sql[sql.IndexOf("ORDER BY", StringComparison.Ordinal)..];
        Assert.HasCount(3, Regex.Matches(orderBy, @"\w+\.""Name"""), sql);
    }
}
