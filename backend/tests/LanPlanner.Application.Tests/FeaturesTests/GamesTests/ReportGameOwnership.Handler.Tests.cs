using ErrorOr;
using LanPlanner.Application.Features.Games.ReportGameOwnership;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class ReportGameOwnershipHandlerTests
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
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(game.Id.Value);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.HasCount(0, game.Owners);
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
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(game.Id.Value);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.HasCount(0, game.Owners);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(Guid.Empty);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.HasCount(0, game.Owners);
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
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(Guid.NewGuid());

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.HasCount(0, game.Owners);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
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
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(Guid.NewGuid());

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.HasCount(0, game.Owners);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(game.Id.Value);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.HasCount(1, game.Owners);
        Assert.HasCount(1, game.Owners.Where(o => o.UserId == actorId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_AlreadyReported_ReturnsActorOwnershipAlreadyReported()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();
        var otherUserId = UserId.Create(Guid.NewGuid()).Value;
        game.ReportOwnership(otherUserId);
        game.ReportOwnership(actorId);


        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(game.Id.Value);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.ActorOwnershipAlreadyReported, result.Errors.First());
        Assert.HasCount(2, game.Owners);
        Assert.HasCount(1, game.Owners.Where(o => o.UserId == actorId));
        Assert.HasCount(1, game.Owners.Where(o => o.UserId == otherUserId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_Valid_AddsActorAsOwnerAndSavesOnce()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var game = GameTestData.CreateGame();
        var otherUserId = UserId.Create(Guid.NewGuid()).Value;
        game.ReportOwnership(otherUserId);

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ReportGameOwnershipHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ReportGameOwnershipCommand(game.Id.Value);

        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(2, game.Owners);
        Assert.HasCount(1, game.Owners.Where(o => o.UserId == actorId));
        Assert.HasCount(1, game.Owners.Where(o => o.UserId == otherUserId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

}
