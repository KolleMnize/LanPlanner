using ErrorOr;
using LanPlanner.Application.Features.LanParties.ChangeLanPartyDetails;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class ChangeLanPartyDetailsHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated
        };

        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = string.Concat("new ", lanParty.Name.Value);
        var newStart = lanParty.Start.AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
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

        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = string.Concat("new ", lanParty.Name.Value);
        var newStart = lanParty.Start.AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsLanPartyIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(Guid.Empty, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var lanPartyRepo = new InMemoryLanPartyRepository([]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(Guid.NewGuid(), newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository([])
        {
            GetByIdError = Error.Unexpected()
        };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(Guid.NewGuid(), newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyName_ReturnsNameRequired()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NameRequired, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotModerator_ReturnsNotAModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAModerator, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyEnded_ReturnsEnded()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        lanParty.CloseVoting(actorId);
        lanParty.EndParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.Ended, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EndBeforeStart_ReturnsEndBeforeStart()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var originalName = lanParty.Name;
        var originalStart = lanParty.Start;
        var originalEnd = lanParty.End;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(-2); // End before start

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.EndBeforeStart, result.FirstError);
        Assert.AreEqual(originalName, lanParty.Name);
        Assert.AreEqual(originalStart, lanParty.Start);
        Assert.AreEqual(originalEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork
        {
            ErrorToReturn = Error.Unexpected()
        };

        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(newName, lanParty.Name.Value);
        Assert.AreEqual(newStart, lanParty.Start);
        Assert.AreEqual(newEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_ChangesDetails()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newName, lanParty.Name.Value);
        Assert.AreEqual(newStart, lanParty.Start);
        Assert.AreEqual(newEnd, lanParty.End);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_CallsSaveChangesOnce()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);

        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeLanPartyDetailsHandler(actorProvider, lanPartyRepo, unitOfWork);

        var newName = "new name";
        var newStart = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
        var newEnd = newStart.AddDays(2);

        var command = new ChangeLanPartyDetailsCommand(lanParty.Id.Value, newName, newStart, newEnd);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
