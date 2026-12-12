using ErrorOr;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class GetGameHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var gameRepo = new InMemoryGameRepository();
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        var gameRepo = new InMemoryGameRepository();
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(Guid.Empty);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository
        {
            GetByIdError = Error.Unexpected()
        };
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GameExists_ReturnsGameWithIdAndName()
    {
        // arrange
        var gameToAdd = GameTestData.CreateGame();
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository(gameToAdd);
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(gameToAdd.Id.Value);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(gameToAdd.Id.Value, result.Value.Game.Id);
        Assert.AreEqual(gameToAdd.Name.Value, result.Value.Game.Name);
    }

    [TestMethod]
    public async Task Handle_GameExists_ReturnsAllModesWithIdNameAndMaxPlayers()
    {
        // arrange
        var gameToAdd = GameTestData.CreateGame();
        gameToAdd.AddMode(GameModeName.Create("GM1").Value, MaxPlayers.Create(1).Value);
        gameToAdd.AddMode(GameModeName.Create("GM2").Value, MaxPlayers.Create(2).Value);
        gameToAdd.AddMode(GameModeName.Create("GM3").Value, MaxPlayers.Create(3).Value);
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository(gameToAdd);
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(gameToAdd.Id.Value);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(gameToAdd.GameModes.Count, result.Value.Game.GameModes);
        for (int i = 0; i < gameToAdd.GameModes.Count; i++)
        {
            Assert.AreEqual(gameToAdd.GameModes[i].Id.Value, result.Value.Game.GameModes[i].Id);
            Assert.AreEqual(gameToAdd.GameModes[i].Name.Value, result.Value.Game.GameModes[i].Name);
            Assert.AreEqual(gameToAdd.GameModes[i].MaxPlayers.Value, result.Value.Game.GameModes[i].MaxPlayers);
        }
    }

    [TestMethod]
    public async Task Handle_GameWithRatingsAndOwners_ReturnsRatingsAndOwners()
    {
        // arrange
        var gameToAdd = GameTestData.CreateGame();

        var firstUserId = UserId.Create(Guid.NewGuid());
        var firststars = Stars.Create(5);
        gameToAdd.Rate(firstUserId.Value, firststars.Value);

        var secondUserId = UserId.Create(Guid.NewGuid());
        var secondStars = Stars.Create(4);
        gameToAdd.Rate(secondUserId.Value, secondStars.Value);

        gameToAdd.ReportOwnership(firstUserId.Value);
        gameToAdd.ReportOwnership(secondUserId.Value);

        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository(gameToAdd);
        var handler = new GetGameHandler(actorProvider, gameRepo);
        var query = new GetGameQuery(gameToAdd.Id.Value);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(2, result.Value.Game.Ratings);
        Assert.HasCount(1, result.Value.Game.Ratings.Where(r => r.UserId == firstUserId.Value.Value && r.Stars == firststars.Value.Value));
        Assert.HasCount(1, result.Value.Game.Ratings.Where(r => r.UserId == secondUserId.Value.Value && r.Stars == secondStars.Value.Value));
        Assert.HasCount(2, result.Value.Game.Owners);
        Assert.HasCount(1, result.Value.Game.Owners.Where(o => o == firstUserId.Value.Value));
        Assert.HasCount(1, result.Value.Game.Owners.Where(o => o == secondUserId.Value.Value));
        Assert.HasCount(gameToAdd.Owners.Count, result.Value.Game.Owners);
    }
}