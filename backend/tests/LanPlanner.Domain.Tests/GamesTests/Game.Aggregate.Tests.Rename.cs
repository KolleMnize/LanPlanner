using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Games.Events;

namespace LanPlanner.Domain.Tests.GamesTests;

public partial class GameAggregateTests
{
    [TestMethod]
    public void Rename_Valid_UpdatesGameNameAndRaiseEvent()
    {
        var game = GameAggregateTestData.CreateMockedGame();
        var newName = GameName.Create("New Game Name").Value;

        var result = game.Rename(newName);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newName, game.Name);
        Assert.IsTrue(game.DomainEvents[0] is GameRenamed gre && gre.GameId == game.Id && gre.Name == newName.Value);
    }

    [TestMethod]
    public void Rename_SameNameButUppercase_UpdatesGameNameAndRaiseEvent()
    {
        var game = GameAggregateTestData.CreateMockedGame();
        var originalName = game.Name.Value;
        var newName = GameName.Create(originalName.ToUpper()).Value;

        var result = game.Rename(newName);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newName, game.Name);
        Assert.IsTrue(game.DomainEvents[0] is GameRenamed gre && gre.GameId == game.Id && gre.Name == newName.Value);
    }

    [TestMethod]
    public void Rename_SameName_ReturnsNameUnchanged()
    {
        var game = GameAggregateTestData.CreateMockedGame();
        var originalName = game.Name.Value;

        var result = game.Rename(GameName.Create(originalName).Value);

        Assert.IsTrue(result.IsError);

        GameAssert.FailedWith(result, game, GameErrors.GameNameUnchanged);
    }

    [TestMethod]
    public void Rename_SameNameWithSpaces_ReturnsNameUnchanged()
    {
        var game = GameAggregateTestData.CreateMockedGame();
        var originalName = game.Name.Value;
        var newName = GameName.Create(" " + originalName + " ").Value;

        var result = game.Rename(newName);

        Assert.IsTrue(result.IsError);

        GameAssert.FailedWith(result, game, GameErrors.GameNameUnchanged);
    }
}
