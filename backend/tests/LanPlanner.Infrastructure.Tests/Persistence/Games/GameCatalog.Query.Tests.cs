
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence;
using LanPlanner.Infrastructure.Persistence.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LanPlanner.Infrastructure.Tests.Persistence.Games;

[TestClass]
public class GameCatalogQueryTests
{
    private static GameCatalogQuery CreateQuery(LanPlannerDbContext context) =>
     new(context, NullLogger<GameCatalogQuery>.Instance);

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
}