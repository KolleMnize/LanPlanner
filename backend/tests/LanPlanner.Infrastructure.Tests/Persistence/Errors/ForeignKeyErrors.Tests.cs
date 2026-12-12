
using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence.Errors;

namespace LanPlanner.Infrastructure.Tests.Persistence.Errors;

[TestClass]
public class ForeignKeyErrorsTests
{
    [TestMethod]
    public void Translate_FkGameRatingsGamesViolated_ReturnsGameNotFound()
    {
        // Arrange
        string? sqlState = "23503"; // Foreign key violation
        string? constraintName = "FK_game_ratings_games_GameId";

        // Act
        var result = ForeignKeyErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.NotFound, result);
    }

    [TestMethod]
    public void Translate_FkGameOwnersGamesViolated_ReturnsGameNotFound()
    {
        // Arrange
        string? sqlState = "23503"; // Foreign key violation
        string? constraintName = "FK_game_owners_games_GameId";

        // Act
        var result = ForeignKeyErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.NotFound, result);
    }

    [TestMethod]
    public void Translate_UnknownForeignKey_ReturnsNull()
    {
        // Arrange
        string? sqlState = "23503"; // Foreign key violation
        string? constraintName = "fk_unknown";

        // Act
        var result = ForeignKeyErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNull(result);
    }
}