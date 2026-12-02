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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        UserDto resultUser = result.Value.User;

        // Assert
        Assert.IsNotNull(resultUser);
        Assert.AreEqual("test@example.com", resultUser.Email);
        Assert.AreEqual("TestUser", resultUser.Name);
    }

    [TestMethod]
    public async Task Handle_EmailEmpty_ReturnsEmailRequired()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("", "TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(UserErrors.EmailRequired.Code, result.FirstError.Code);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NameEmpty_ReturnsNameRequired()
    {
        // Arrange
        var userRepository = new InMemoryUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");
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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        var commandDifferentCase = new RegisterUserCommand("TEST@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        var commandSameName = new RegisterUserCommand("another@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        var commandSameNameDifferentCase = new RegisterUserCommand("another@example.com", "TESTUSER");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");
        await handler.Handle(command, CancellationToken.None); // Register the user first

        var commandEmailAndNameTaken = new RegisterUserCommand("test@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");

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
        var handler = new RegisterUserHandler(userRepository, unitOfWork);
        var command = new RegisterUserCommand("test@example.com", "TestUser");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(userRepository.CreateError, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
}