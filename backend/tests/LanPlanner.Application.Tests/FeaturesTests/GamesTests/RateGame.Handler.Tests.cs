using ErrorOr;
using LanPlanner.Application.Features.Games.RateGame;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class RateGameHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.HasCount(0, game.Ratings);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.HasCount(0, game.Ratings);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(Guid.Empty, 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.HasCount(0, game.Ratings);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(Guid.NewGuid(), 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, game.Ratings);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.GetByIdError = Error.Unexpected();

        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(Guid.NewGuid(), 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
        Assert.HasCount(1, game.Ratings);
    }

    [TestMethod]
    public async Task Handle_StarsOutOfRange_ReturnsStarsOutOfRange()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, Stars.MaxValue + 1);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.StarsOutOfRange, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, game.Ratings);
    }

    [TestMethod]
    public async Task Handle_AlreadyRated_ReturnsActorAlreadyRated()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();
        game.Rate(actorId, Stars.Create(3).Value);

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, 5);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.ActorAlreadyRated, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(1, game.Ratings);
        Assert.HasCount(1, game.Ratings.Where(r => r.UserId == actorId && r.Stars.Value == 3));
    }

    [TestMethod]
    public async Task Handle_OtherUserRated_AddsActorRating()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();
        var originalRatings = game.Ratings;
        var otherUserId = UserId.Create(Guid.NewGuid()).Value;
        game.Rate(otherUserId, Stars.Create(5).Value);

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, 4);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
        Assert.HasCount(2, game.Ratings);
        Assert.HasCount(1, game.Ratings.Where(r => r.UserId == actorId && r.Stars.Value == 4));
        Assert.HasCount(1, game.Ratings.Where(r => r.UserId == otherUserId && r.Stars.Value == 5));
    }

    [TestMethod]
    public async Task Handle_Valid_AddsRatingForActorAndSavesOnce()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();
        var originalRatings = game.Ratings;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RateGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RateGameCommand(game.Id.Value, 4);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
        Assert.HasCount(1, game.Ratings);
        Assert.HasCount(1, game.Ratings.Where(r => r.UserId == actorId && r.Stars.Value == 4));
    }
}

