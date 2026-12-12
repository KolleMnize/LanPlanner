using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Tests.Persistence;

[TestClass]
public partial class LanPlannerDbContextTests
{
    private LanPlannerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LanPlannerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        return new LanPlannerDbContext(options);
    }

    [TestMethod]
    public void ApplyGameChanges_GameModeChanged_MarksGameAsModified()
    {
        // arrange
        using var context = CreateContext();

        var gameModeName = GameModeName.Create("NewMode").Value;
        var game = TestData.GameTestData.CreateGame();
        game.AddMode(gameModeName, MaxPlayers.Create(4).Value);
        context.Attach(game);
        var gameModeIdToRename = game.GameModes.First(m => m.Name == gameModeName).Id;
        game.RenameMode(gameModeIdToRename, GameModeName.Create("RenamedMode").Value);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ApplyGameChanges_GameModeRemoved_MarksGameAsModified()
    {
        // arrange
        using var context = CreateContext();

        var gameModeName = GameModeName.Create("NewMode").Value;
        var game = TestData.GameTestData.CreateGame();
        game.AddMode(gameModeName, MaxPlayers.Create(4).Value);
        context.Attach(game);
        var gameModeIdToRemove = game.GameModes.First(m => m.Name == gameModeName).Id;
        game.RemoveMode(gameModeIdToRemove);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ApplyGameChanges_GameAddedAndGameModeChanged_StateRemainsAdded()
    {
        // arrange
        using var context = CreateContext();

        var gameModeName = GameModeName.Create("NewMode").Value;
        var game = TestData.GameTestData.CreateGame();
        game.AddMode(gameModeName, MaxPlayers.Create(4).Value);
        context.Add(game);
        var gameModeIdToRename = game.GameModes.First(m => m.Name == gameModeName).Id;
        game.RenameMode(gameModeIdToRename, GameModeName.Create("RenamedMode").Value);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Added, entry.State);
    }

    [TestMethod]
    public void ApplyGameChanges_GameAdded_SetsNameNormalized()
    {
        // arrange
        using var context = CreateContext();

        var game = TestData.GameTestData.CreateGame();
        context.Add(game);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(game.Name.Normalized, entry.Property("NameNormalized").CurrentValue);
    }

    [TestMethod]
    public void ApplyGameChanges_GameModified_SetsNameNormalized()
    {
        // arrange
        using var context = CreateContext();

        var game = TestData.GameTestData.CreateGame();
        context.Attach(game);
        game.Rename(GameName.Create("RenamedGame").Value);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(game.Name.Normalized, entry.Property("NameNormalized").CurrentValue);
    }

    [TestMethod]
    public void ApplyGameChanges_GameDeleted_StateRemainsDeleted()
    {
        // arrange
        using var context = CreateContext();

        var game = TestData.GameTestData.CreateGame();
        context.Attach(game);
        game.Delete();
        context.Remove(game);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Deleted, entry.State);
    }

    [TestMethod]
    public void ApplyGameChanges_RatingAdded_GameStaysUnchanged()
    {
        // arrange
        using var context = CreateContext();

        var game = TestData.GameTestData.CreateGame();
        context.Attach(game);
        var userId = UserId.Create(Guid.NewGuid()).Value;
        var stars = Stars.Create(5).Value;
        game.Rate(userId, stars);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
    }

    [TestMethod]
    public void ApplyGameChanges_OwnerAdded_GameStaysUnchanged()
    {
        // arrange
        using var context = CreateContext();

        var game = TestData.GameTestData.CreateGame();
        context.Attach(game);
        var userId = UserId.Create(Guid.NewGuid()).Value;
        game.ReportOwnership(userId);

        // act
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
    }

    [TestMethod]
    public void ChangeRating_ReplacedRecord_TrackedWithoutConflict()
    {
        // arrange
        using var context = CreateContext();

        var game = TestData.GameTestData.CreateGame();
        var userId = UserId.Create(Guid.NewGuid()).Value;
        var stars = Stars.Create(5).Value;
        game.Rate(userId, stars);
        context.Attach(game);

        // act
        var newStars = Stars.Create(4).Value;
        game.ChangeRating(userId, newStars);
        context.ApplyGameChanges();

        // assert
        var entry = context.Entry(game);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
        var ratingEntry = context.Entry(game.Ratings.Single(r => r.UserId == userId));
        Assert.AreEqual(EntityState.Added, ratingEntry.State);
    }
}