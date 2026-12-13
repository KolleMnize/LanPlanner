using ErrorOr;
using LanPlanner.Application.Features.LanParties.CreateLanParty;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class CreateLanPartyHandlerTests
{

    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated
        };
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotRegistered
        };
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyName_ReturnsNameRequired()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NameRequired, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NameTooLong_ReturnsNameTooLong()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = new string('a', 256);
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NameTooLong, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EndBeforeStart_ReturnsEndBeforeStart()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(-1);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.EndBeforeStart, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_CreateFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository()
        {
            CreateError = Error.Unexpected()
        };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork()
        {
            ErrorToReturn = Error.Unexpected()
        };
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_StoresLanParty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(1, lanPartyRepo.LanParties.Where(l => l.Id.Value == result.Value.LanPartyId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_ReturnsLanPartyId()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsNotNull(result.Value);
        Assert.IsInstanceOfType<Guid>(result.Value.LanPartyId);
        Assert.HasCount(1, lanPartyRepo.LanParties.Where(l => l.Id.Value == result.Value.LanPartyId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_ActorIsParticipantAndModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(1, lanPartyRepo.LanParties.Where(l => l.Id.Value == result.Value.LanPartyId));
        var lanParty = lanPartyRepo.LanParties.FirstOrDefault(l => l.Id.Value == result.Value.LanPartyId);
        Assert.IsNotNull(lanParty);
        Assert.HasCount(1, lanParty.Participants.Where(p => p == actorId));
        Assert.HasCount(1, lanParty.Moderators.Where(m => m == actorId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NameWithWhitespace_StoresTrimmedName()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "  Test Lan Party  ";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        var lanParty = lanPartyRepo.LanParties.FirstOrDefault(l => l.Id.Value == result.Value.LanPartyId);
        Assert.IsNotNull(lanParty);
        Assert.AreEqual("Test Lan Party", lanParty.Name.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_CallsSaveChangesOnce()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateLanPartyHandler(actorProvider, lanPartyRepo, unitOfWork);

        var name = "Test Lan Party";
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddDays(2);

        var command = new CreateLanPartyCommand(name, start, end);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

}
