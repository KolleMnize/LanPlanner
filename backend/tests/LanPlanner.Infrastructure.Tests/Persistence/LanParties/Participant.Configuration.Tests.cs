using LanPlanner.Domain.LanParties;
using LanPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Tests.Persistence.LanParties;

[TestClass]
public class ParticipantConfigurationTests
{
    private LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }

    [TestMethod]
    public void Model_Participant_MappedToLanPartyParticipants()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var participantType = context.Model.FindEntityType(typeof(Participant))!;

        // Assert
        Assert.AreEqual("lan_party_participants", participantType.GetTableName());
    }

    [TestMethod]
    public void Model_Participants_MappedWithCompositeKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var participantType = context.Model.FindEntityType(typeof(Participant))!;
        var key = participantType.FindPrimaryKey();

        // Assert
        Assert.IsNotNull(key);
        Assert.HasCount(2, key!.Properties);
        Assert.IsTrue(key.Properties.Any(p => p.Name == "LanPartyId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "UserId"));
    }

    [TestMethod]
    public void Model_Participants_ForeignKeyToUsersIsRestrict()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var participantType = context.Model.FindEntityType(typeof(Participant))!;
        var foreignKey = participantType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "UserId"));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Participants_IsNotOwned()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var participantType = context.Model.FindEntityType(typeof(Participant))!;

        // Assert
        Assert.IsFalse(participantType.IsOwned());
    }
}
