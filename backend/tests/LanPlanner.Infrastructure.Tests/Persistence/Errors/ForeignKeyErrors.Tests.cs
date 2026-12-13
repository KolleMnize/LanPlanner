
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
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

    [TestMethod]
    [DataRow("FK_lan_party_participants_lan_parties_LanPartyId")]
    [DataRow("FK_lan_party_proposals_lan_parties_LanPartyId")]
    public void Translate_FkToLanParties_ReturnsNotFound(string? constraintName)
    {
        // Arrange
        string? sqlState = "23503"; // Foreign key violation

        // Act
        var result = ForeignKeyErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.NotFound, result);
    }

    [TestMethod]
    [DataRow("FK_lan_party_vetos_lan_party_proposals_LanPartyId_GameModeId")]
    [DataRow("FK_lan_party_votes_lan_party_proposals_LanPartyId_GameModeId")]
    public void Translate_FkToProposals_ReturnsGameModeNotProposed(string? constraintName)
    {
        // Arrange
        string? sqlState = "23503"; // Foreign key violation

        // Act
        var result = ForeignKeyErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.GameModeNotProposed, result);
    }

    [TestMethod]
    [DataRow("FK_lan_party_vetos_lan_party_participants_LanPartyId_UserId")]
    [DataRow("FK_lan_party_votes_lan_party_participants_LanPartyId_UserId")]
    public void Translate_FkToParticipants_ReturnsNotAParticipant(string? constraintName)
    {
        // Arrange
        string? sqlState = "23503"; // Foreign key violation

        // Act
        var result = ForeignKeyErrors.Translate(sqlState, constraintName);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result);
    }
}