using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence;
using LanPlanner.Infrastructure.Persistence.LanParties;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LanPlanner.Infrastructure.Tests.Persistence.LanParties;

[TestClass]
public class LanPartyListQueryTests
{
    private static LanPartyListQuery CreateQuery(LanPlannerDbContext context) =>
     new(context, NullLogger<LanPartyListQuery>.Instance);

    private static LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }

    [TestMethod]
    public void BuildQuery_ValidActor_TranslatesToSql()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);
        var actorId = UserId.Create(Guid.NewGuid()).Value;

        // Act
        var sql = query.BuildQuery(actorId).ToQueryString();

        // Assert
        Assert.IsFalse(string.IsNullOrWhiteSpace(sql));
    }

    [TestMethod]
    public void BuildQuery_ValidActor_OrdersByStartDescendingThenName()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);
        var actorId = UserId.Create(Guid.NewGuid()).Value;

        // Act
        var sql = query.BuildQuery(actorId).ToQueryString();

        // Assert
        var orderByIndex = sql.IndexOf("ORDER BY", StringComparison.Ordinal);
        Assert.IsGreaterThanOrEqualTo(0, orderByIndex, sql);
        var orderBy = sql[orderByIndex..];
        var startIndex = orderBy.IndexOf("\"Start\" DESC", StringComparison.Ordinal);
        var nameIndex = orderBy.IndexOf("\"Name\"", StringComparison.Ordinal);
        Assert.IsGreaterThanOrEqualTo(0, startIndex, sql);
        Assert.IsGreaterThan(startIndex, nameIndex, sql);
    }

    [TestMethod]
    public void BuildQuery_ValidActor_ChecksParticipationOfActor()
    {
        // Arrange
        using var context = CreateContext();
        var query = CreateQuery(context);
        var actorId = UserId.Create(Guid.NewGuid()).Value;

        // Act
        var sql = query.BuildQuery(actorId).ToQueryString();

        // Assert
        StringAssert.Contains(sql, "EXISTS");
        StringAssert.Contains(sql, "lan_party_participants");
        StringAssert.Contains(sql, "\"UserId\"");
    }
}