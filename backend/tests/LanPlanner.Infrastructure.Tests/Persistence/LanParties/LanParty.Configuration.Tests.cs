using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Tests.Persistence.LanParties;

[TestClass]
public class LanPartyConfigurationTests
{
    private LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }

    [TestMethod]
    public void Model_LanParty_MappedToLanPartiesWithXmin()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var lanPartyType = context.Model.FindEntityType(typeof(LanParty))!;

        // Assert
        Assert.AreEqual("lan_parties", lanPartyType.GetTableName());
        Assert.IsTrue(lanPartyType.GetProperties().First(p => p.Name == "xmin").IsConcurrencyToken);
        Assert.IsTrue(lanPartyType.GetProperties().Any(p => p.Name == "xmin"));
    }

    [TestMethod]
    public void Model_Participants_ForeignKeyToLanPartiesIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var participantType = context.Model.FindEntityType(typeof(Participant))!;
        var foreignKey = participantType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "LanPartyId"));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Proposals_MappedWithCompositeKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var proposalType = context.Model.FindEntityType(typeof(Proposal))!;
        var key = proposalType.FindPrimaryKey();

        // Assert
        Assert.IsNotNull(key);
        Assert.HasCount(2, key!.Properties);
        Assert.IsTrue(key.Properties.Any(p => p.Name == "LanPartyId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "GameModeId"));
    }

    [TestMethod]
    public void Model_Proposals_NoForeignKeyToGameModes()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var proposalType = context.Model.FindEntityType(typeof(Proposal))!;
        var foreignKey = proposalType.GetForeignKeys().FirstOrDefault(fk => fk.Properties.Any(p => p.Name == "GameModeId"));

        // Assert
        Assert.IsNull(foreignKey);
    }

    [TestMethod]
    public void Model_Votes_MappedWithCompositeKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var voteType = context.Model.FindEntityType(typeof(Vote))!;
        var key = voteType.FindPrimaryKey();

        // Assert
        Assert.IsNotNull(key);
        Assert.HasCount(3, key!.Properties);
        Assert.IsTrue(key.Properties.Any(p => p.Name == "LanPartyId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "GameModeId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "UserId"));
    }

    [TestMethod]
    public void Model_Votes_ForeignKeyToProposalsIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var voteType = context.Model.FindEntityType(typeof(Vote))!;
        var foreignKey = voteType.GetForeignKeys()
            .FirstOrDefault(fk =>
                fk.Properties.Any(p => p.Name == "LanPartyId")
                && fk.Properties.Any(p => p.Name == "GameModeId"));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Votes_ForeignKeyToParticipantsIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var voteType = context.Model.FindEntityType(typeof(Vote))!;
        var foreignKeys = voteType.GetForeignKeys();
        var foreignKey = voteType.GetForeignKeys()
            .FirstOrDefault(fk => fk.PrincipalEntityType.ClrType == typeof(Participant));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Votes_ForeignKeyToUsersIsRestrict()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var voteType = context.Model.FindEntityType(typeof(Vote))!;
        var foreignKey = voteType.GetForeignKeys()
            .FirstOrDefault(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Votes_DirectionConvertedToInteger()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var voteType = context.Model.FindEntityType(typeof(Vote))!;
        var converter = voteType.FindProperty(nameof(Vote.Direction))!.GetValueConverter();

        // Assert
        Assert.IsNotNull(converter);
        Assert.AreEqual(typeof(int), converter.ProviderClrType);
        Assert.AreEqual(0, converter.ConvertToProvider(VoteDirection.Up));
        Assert.AreEqual(1, converter.ConvertToProvider(VoteDirection.Down));
        Assert.AreEqual(VoteDirection.Down, converter.ConvertFromProvider(1));
    }

    [TestMethod]
    public void Model_Vetos_MappedWithCompositeKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var vetoType = context.Model.FindEntityType(typeof(Veto))!;
        var key = vetoType.FindPrimaryKey();

        // Assert
        Assert.IsNotNull(key);
        Assert.HasCount(3, key!.Properties);
        Assert.IsTrue(key.Properties.Any(p => p.Name == "LanPartyId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "UserId"));
        Assert.IsTrue(key.Properties.Any(p => p.Name == "GameModeId"));
    }

    [TestMethod]
    public void Model_Vetos_UniqueIndexOnLanPartyIdAndUserId()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var vetoType = context.Model.FindEntityType(typeof(Veto))!;
        var index = vetoType.GetIndexes().FirstOrDefault(i => i.Properties.Any(p => p.Name == "LanPartyId") && i.Properties.Any(p => p.Name == "UserId"));

        // Assert
        Assert.IsNotNull(index);
        Assert.AreEqual("IX_lan_party_vetos_LanPartyId_UserId", index.GetDatabaseName());
        Assert.IsTrue(index.IsUnique);
        Assert.HasCount(2, index!.Properties);
        Assert.IsTrue(index.Properties.Any(p => p.Name == "LanPartyId"));
        Assert.IsTrue(index.Properties.Any(p => p.Name == "UserId"));
    }

    [TestMethod]
    public void Model_Vetos_ForeignKeyToProposalsIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var vetoType = context.Model.FindEntityType(typeof(Veto))!;
        var foreignKey = vetoType.GetForeignKeys()
        .FirstOrDefault(fk =>
            fk.Properties.Any(p => p.Name == "LanPartyId")
            && fk.Properties.Any(p => p.Name == "GameModeId"));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Vetos_ForeignKeyToParticipantsIsCascade()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var vetoType = context.Model.FindEntityType(typeof(Veto))!;
        var foreignKey = vetoType.GetForeignKeys()
            .FirstOrDefault(fk => fk.PrincipalEntityType.ClrType == typeof(Participant));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Vetos_ForeignKeyToUsersIsRestrict()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var vetoType = context.Model.FindEntityType(typeof(Veto))!;
        var foreignKey = vetoType.GetForeignKeys()
            .FirstOrDefault(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        // Assert
        Assert.IsNotNull(foreignKey);
        Assert.AreEqual(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [TestMethod]
    public void Model_Participants_NavigationIsAutoIncluded()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var lanPartyType = context.Model.FindEntityType(typeof(LanParty))!;
        var navigation = lanPartyType.FindNavigation("participants");

        // Assert
        Assert.IsNotNull(navigation);
        Assert.IsTrue(navigation.IsEagerLoaded);
    }
}