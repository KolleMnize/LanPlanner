using ErrorOr;
using LanPlanner.Application.Features.LanParties.ChangeLanPartyVote;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class ChangeLanPartyVoteHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var creator = UserId.New();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(creator, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(creator, gameModeId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(Guid.Empty, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_InvalidGameModeId_ReturnsValidationError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(Guid.NewGuid(), gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty) { GetByIdError = Error.Unexpected() };
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeDoesNotExist_ReturnsGameModeNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        // The game of this mode is in no repository: it was deleted after the vote.
        var deletedGame = GameTestData.CreateGame();
        var gameModeId = deletedGame.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(GameTestData.CreateGame());
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeNotFound, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game) { GameModeExistsError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotParticipant_ReturnsNotAParticipant()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var creator = UserId.New();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(creator, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(creator, gameModeId));
        Assert.IsNull(lanParty.GetVote(actorId, gameModeId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithVoteAndClosedVoting(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.VotingNotOpen, result.FirstError);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(actorId, gameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeNotProposed_ReturnsGameModeNotProposed()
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
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.GameModeNotProposed, result.FirstError);
        Assert.IsNull(lanParty.GetVote(actorId, gameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NotVoted_ReturnsNotVoted()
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
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotVoted, result.FirstError);
        Assert.IsNull(lanParty.GetVote(actorId, gameModeId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork { ErrorToReturn = Error.Unexpected() };
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_FlipsVote()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVote(actorId, gameModeId, VoteDirection.Up);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyVoteHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new ChangeLanPartyVoteCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(VoteDirection.Down, lanParty.GetVote(actorId, gameModeId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
