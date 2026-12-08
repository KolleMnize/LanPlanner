using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence.Errors;

namespace LanPlanner.Infrastructure.Tests.Persistence.Errors;

[TestClass]
public class UniqueConstraintErrorsTests
{
    [TestMethod]
    public void Translate_UniqueViolationOnEmailIndex_ReturnsEmailAlreadyRegistered()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "EmailIndex";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(UserErrors.EmailAlreadyRegistered, result);
    }

    [TestMethod]
    public void Translate_UniqueViolationOnNameIndex_ReturnsNameAlreadyTaken()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "NameIndex";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(UserErrors.NameAlreadyTaken, result);
    }

    [TestMethod]
    public void Translate_UniqueViolationOnUnknownIndex_ReturnsNull()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "UnknownIndex";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Translate_ConstraintNameNull_ReturnsNull()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = null;

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Translate_OtherSqlState_ReturnsNull()
    {
        // Arrange
        string? sqlState = "12345"; // Some other SQL state
        string? constraintName = "EmailIndex";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Translate_UniqueViolationOnGameNameIndex_ReturnsGameNameAlreadyTaken()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "IX_games_NameNormalized";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result);
    }
}
