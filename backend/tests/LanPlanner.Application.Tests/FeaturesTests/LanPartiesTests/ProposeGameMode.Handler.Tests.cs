using ErrorOr;
using LanPlanner.Application.Features.LanParties.ProposeGameMode;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class ProposeGameModeHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_InvalidLanPartyId_ReturnsValidationError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(Guid.Empty, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_InvalidGameModeId_ReturnsValidationError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(Guid.NewGuid(), gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty) { GetByIdError = Error.Unexpected() };
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeDoesNotExist_ReturnsGameModeNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var unknownGameModeId = GameTestData.CreateGame().GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(GameTestData.CreateGame());
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, unknownGameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeNotFound, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeExistsFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game) { GameModeExistsError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotParticipant_ReturnsNotAParticipant()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_VotingNotOpen_ReturnsVotingNotOpen()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.VotingNotOpen, result.FirstError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeAlreadyProposed_ReturnsGameModeAlreadyProposed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.GameModeAlreadyProposed, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork { ErrorToReturn = Error.Unexpected() };
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_AddsProposal()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ProposeGameModeHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ProposeGameModeCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
