using ErrorOr;
using LanPlanner.Application.Features.Users;
using LanPlanner.Application.Features.Users.GetCurrentUser;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.UsersTests;

[TestClass]
public class GetCurrentUserHandlerTests
{
    [TestMethod]
    public async Task Handle_Registered_ReturnsUserDto()
    {
        //arrange
        var userRepository = new InMemoryUserRepository();
        var currentUser = new FakeCurrentUser { Email = userRepository.DefaultEmail };
        var query = new GetCurrentUserQuery();
        var handler = new GetCurrentUserHandler(currentUser, userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        var defaultUser = userRepository.Users.Single(u => u.Email == userRepository.DefaultEmail);
        Assert.IsFalse(result.IsError);
        Assert.IsInstanceOfType<UserDto>(result.Value.User);
        Assert.AreEqual(defaultUser.Id.Value, result.Value.User.Id);
        Assert.AreEqual(userRepository.DefaultName, result.Value.User.Name);
        Assert.IsFalse(result.Value.User.IsAdmin);
    }

    [TestMethod]
    public async Task Handle_RegisteredAdmin_ReturnsIsAdminTrue()
    {
        //arrange
        var userRepository = new InMemoryUserRepository();
        var admin = UserTestData.CreateUser("admin@example.com", "Admin", isAdmin: true);
        await userRepository.Create(admin, CancellationToken.None);
        var currentUser = new FakeCurrentUser { Email = "admin@example.com" };
        var query = new GetCurrentUserQuery();
        var handler = new GetCurrentUserHandler(currentUser, userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(admin.Id.Value, result.Value.User.Id);
        Assert.IsTrue(result.Value.User.IsAdmin);
    }

    [TestMethod]
    public async Task Handle_NotRegistered_ReturnsActorNotRegistered()
    {
        //arrange
        var userRepository = new InMemoryUserRepository();
        var currentUser = new FakeCurrentUser { Email = "notfound@example.com" };
        var query = new GetCurrentUserQuery();
        var handler = new GetCurrentUserHandler(currentUser, userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetByEmailFails_ReturnsErrorFromRepository()
    {
        //arrange
        var repositoryError = Error.Unexpected("Test.Unexpected", "Repository failed.");
        var userRepository = new InMemoryUserRepository { GetByEmailError = repositoryError };
        var currentUser = new FakeCurrentUser { Email = userRepository.DefaultEmail };
        var query = new GetCurrentUserQuery();
        var handler = new GetCurrentUserHandler(currentUser, userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(repositoryError, result.FirstError);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public async Task Handle_EmailMissing_ReturnsActorNotAuthenticated(string? email)
    {
        //arrange
        var userRepository = new InMemoryUserRepository();
        var currentUser = new FakeCurrentUser { Email = email };
        var query = new GetCurrentUserQuery();
        var handler = new GetCurrentUserHandler(currentUser, userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }
}