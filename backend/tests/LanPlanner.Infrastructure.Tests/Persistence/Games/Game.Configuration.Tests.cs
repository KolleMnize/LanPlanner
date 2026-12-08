using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace LanPlanner.Infrastructure.Tests.Persistence.Games;

[TestClass]
public class GameConfigurationTests
{
    private LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }


    [TestMethod]
    public void Model_Game_IsMappedToGamesTable()
    {
        // Arrange
        using var context = CreateContext();
        // Act
        var gameType = context.Model.FindEntityType(typeof(Game))!;

        // Assert
        Assert.AreEqual("games", gameType.GetTableName());
    }

    [TestMethod]
    public void Model_GameId_IsNotGeneratedByDatabase()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var gameType = context.Model.FindEntityType(typeof(Game))!;
        var gameIdProperty = gameType.FindProperty(nameof(Game.Id));

        // Assert
        Assert.AreEqual(ValueGenerated.Never, gameIdProperty!.ValueGenerated);
    }

    [TestMethod]
    public void Model_Game_HasShadowPropertyNameNormalized()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var gameType = context.Model.FindEntityType(typeof(Game))!;
        var nameNormalizedProperty = gameType.FindProperty("NameNormalized");

        // Assert
        Assert.IsNotNull(nameNormalizedProperty);
        Assert.IsTrue(nameNormalizedProperty!.IsShadowProperty());
    }

    [TestMethod]
    public void Model_Game_HasUniqueIndexOnNameNormalized()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var gameType = context.Model.FindEntityType(typeof(Game))!;
        var index = gameType.GetIndexes().FirstOrDefault(i => i.Properties.Any(p => p.Name == "NameNormalized"));

        // Assert
        Assert.IsNotNull(index);
        Assert.IsTrue(index.IsUnique);
        Assert.AreEqual("IX_games_NameNormalized", index.GetDatabaseName());
    }

    [TestMethod]
    public void Model_GameMode_IsOwnedAndMappedToGameModesTable()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var modeType = context.Model.FindEntityType(typeof(GameMode))!;

        // Assert
        Assert.IsTrue(modeType.IsOwned());
        Assert.AreEqual("game_modes", modeType.GetTableName());
    }

    [TestMethod]
    public void Model_Game_HasXminConcurrencyToken()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var gameType = context.Model.FindEntityType(typeof(Game))!;
        var xminProperty = gameType.FindProperty("xmin");

        // Assert
        Assert.IsNotNull(xminProperty);
        Assert.IsTrue(xminProperty!.IsConcurrencyToken);
    }

    [TestMethod]
    public void Model_GameModeId_IsNotGeneratedByDatabase()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var modeType = context.Model.FindEntityType(typeof(GameMode))!;
        var modeIdProperty = modeType.FindProperty(nameof(GameMode.Id));

        // Assert
        Assert.AreEqual(ValueGenerated.Never, modeIdProperty!.ValueGenerated);
    }

    [TestMethod]
    public void Model_Game_RatingsAndOwnersAreNotMapped()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var gameType = context.Model.FindEntityType(typeof(Game))!;
        var ratingsProperty = gameType.FindProperty("Ratings");
        var ownersProperty = gameType.FindProperty("Owners");

        // Assert
        Assert.IsNull(ratingsProperty);
        Assert.IsNull(ownersProperty);
    }
}