using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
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

    [TestMethod]
    public void Translate_PkGameRatingsViolated_ReturnsActorAlreadyRated()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "PK_game_ratings";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ActorAlreadyRated, result);
    }

    [TestMethod]
    public void Translate_PkGameOwnersViolated_ReturnsActorOwnershipAlreadyReported()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "PK_game_owners";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ActorOwnershipAlreadyReported, result);
    }

    [TestMethod]
    public void Translate_PkLanPartyParticipants_ReturnsAlreadyParticipant()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "PK_lan_party_participants";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.AlreadyParticipant, result);
    }

    [TestMethod]
    public void Translate_PkLanPartyProposals_ReturnsGameModeAlreadyProposed()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "PK_lan_party_proposals";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.GameModeAlreadyProposed, result);
    }

    [TestMethod]
    public void Translate_PkLanPartyVotes_ReturnsAlreadyVoted()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "PK_lan_party_votes";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.AlreadyVoted, result);
    }

    [TestMethod]
    public void Translate_IxLanPartyVetosLanPartyIdUserId_ReturnsAlreadyVetoed()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "IX_lan_party_vetos_LanPartyId_UserId";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.AlreadyVetoed, result);
    }

    [TestMethod]
    public void Translate_PkLanPartyVetos_ReturnsAlreadyVetoed()
    {
        // Arrange
        string? sqlState = "23505"; // Unique violation
        string? constraintName = "PK_lan_party_vetos";

        // Act
        var result = UniqueConstraintErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.AlreadyVetoed, result);
    }
}
