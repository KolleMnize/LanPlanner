using ErrorOr;
using LanPlanner.Application.Features.Users;
using LanPlanner.Application.Features.Users.RegisterUser;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.UsersTests;

[TestClass]
public class RegisterUserHandlerTests
{
    [TestMethod]
    public async Task Handle_Valid_AddsUserAndSavesOnce()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsTrue(userRepository.Users.Any(u => u.Email == "test@example.com"));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_Valid_ReturnsUserDto()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        UserDto resultUser = result.Value.User;

        // Assert
        var storedUser = userRepository.Users.Single(u => u.Email == "test@example.com");
        Assert.IsNotNull(resultUser);
        Assert.AreEqual(storedUser.Id.Value, resultUser.Id);
        Assert.AreEqual("TestUser", resultUser.Name);
        Assert.IsFalse(resultUser.IsAdmin);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public async Task Handle_EmailMissing_ReturnsActorNotAuthenticated(string? email)
    {
        // Arrange
        var userRepository = new InMemoryUserRepository { GetByEmailError = Error.Unexpected("Must not query") };
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = email };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NameEmpty_ReturnsNameRequired()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.NameRequired.Code, result.FirstError.Code);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmailAlreadyRegistered_ReturnsEmailAlreadyRegistered()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.EmailAlreadyRegistered.Code, result.FirstError.Code);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmailAlreadyRegisteredDifferentCase_ReturnsEmailAlreadyRegistered()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        currentUser.Email = "TEST@example.com";
        var commandDifferentCase = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(commandDifferentCase, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.EmailAlreadyRegistered.Code, result.FirstError.Code);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NameAlreadyTaken_ReturnsNameAlreadyTaken()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        currentUser.Email = "another@example.com";
        var commandSameName = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(commandSameName, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.NameAlreadyTaken.Code, result.FirstError.Code);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NameAlreadyTakenDifferentCase_ReturnsNameAlreadyTaken()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        currentUser.Email = "another@example.com";
        var commandSameNameDifferentCase = new RegisterUserCommand("TESTUSER");

        // Act
        var result = await handler.Handle(commandSameNameDifferentCase, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.NameAlreadyTaken.Code, result.FirstError.Code);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmailAndNameTaken_ReturnsEmailAlreadyRegistered()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        var commandEmailAndNameTaken = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(commandEmailAndNameTaken, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.EmailAlreadyRegistered.Code, result.FirstError.Code);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveFails_ReturnsErrorFromUnitOfWork()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork { ErrorToReturn = Error.Unexpected("Save failed") };
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(unitOfWork.ErrorToReturn, result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByEmailFails_ReturnsErrorFromRepository()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository { GetByEmailError = Error.Unexpected("GetByEmail failed") };
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(userRepository.GetByEmailError, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_IsNameTakenFails_ReturnsErrorFromRepository()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository { IsNameTakenError = Error.Unexpected("IsNameTaken failed") };
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(userRepository.IsNameTakenError, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_CreateFails_ReturnsErrorFromRepository()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository { CreateError = Error.Unexpected("Create failed") };
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var handler = new RegisterUserHandler(currentUser, userRepository, unitOfWork);
        var command = new RegisterUserCommand("TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(userRepository.CreateError, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
}