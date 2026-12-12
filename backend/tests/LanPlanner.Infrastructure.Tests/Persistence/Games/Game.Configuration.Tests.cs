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
    public void Model_Ratings_MappedToGameRatingsWithCompositeKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var ratingType = context.Model.FindEntityType(typeof(Rating))!;
        var key = ratingType.FindPrimaryKey();

        // Assert
        Assert.IsNotNull(key);
        Assert.HasCount(2, key!.Properties);
        Assert.IsTrue(key.Properties.Any(p => p.Name == "GameId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "UserId"));
        Assert.AreEqual("game_ratings", ratingType.GetTableName());
    }

    [TestMethod]
    public void Model_Ratings_ForeignKeyToUsersIsRestrict()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var ratingType = context.Model.FindEntityType(typeof(Rating))!;
        var userFk = ratingType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "UserId"));

        // Assert
        Assert.IsNotNull(userFk);
        Assert.AreEqual(DeleteBehavior.Restrict, userFk.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Ratings_ForeignKeyToGamesIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var ratingType = context.Model.FindEntityType(typeof(Rating))!;
        var gameFk = ratingType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "GameId"));

        // Assert
        Assert.IsNotNull(gameFk);
        Assert.AreEqual(DeleteBehavior.Cascade, gameFk.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Owners_MappedToGameOwnersWithCompositeKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var ownerType = context.Model.FindEntityType(typeof(GameOwner))!;
        var key = ownerType.FindPrimaryKey();

        // Assert
        Assert.IsNotNull(key);
        Assert.HasCount(2, key!.Properties);
        Assert.IsTrue(key.Properties.Any(p => p.Name == "GameId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "UserId"));
        Assert.AreEqual("game_owners", ownerType.GetTableName());
    }

    [TestMethod]
    public void Model_Owners_ForeignKeyToUsersIsRestrict()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var ownerType = context.Model.FindEntityType(typeof(GameOwner))!;
        var userFk = ownerType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "UserId"));

        // Assert
        Assert.IsNotNull(userFk);
        Assert.AreEqual(DeleteBehavior.Restrict, userFk.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Owners_ForeignKeyToGamesIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var ownerType = context.Model.FindEntityType(typeof(GameOwner))!;
        var gameFk = ownerType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "GameId"));

        // Assert
        Assert.IsNotNull(gameFk);
        Assert.AreEqual(DeleteBehavior.Cascade, gameFk.DeleteBehavior);
    }
}