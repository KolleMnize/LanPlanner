using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.ActorsTests;

[TestClass]
public class ActorProviderTests
{
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public async Task GetActor_EmailMissing_ReturnsActorNotAuthenticated(string? email)
    {
        var currentUser = new FakeCurrentUser { Email = email };
        var repository = new InMemoryUserRepository { GetByEmailError = Error.Unexpected("Must not query") };
        var provider = new ActorProvider(currentUser, repository);

        var result = await provider.GetActor();

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task GetActor_UserNotRegistered_ReturnsActorNotRegistered()
    {
        var currentUser = new FakeCurrentUser { Email = "missing@example.com" };
        var provider = new ActorProvider(currentUser, new InMemoryUserRepository());

        var result = await provider.GetActor();

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task GetActor_RepositoryFails_ReturnsRepositoryError()
    {
        var currentUser = new FakeCurrentUser { Email = "test@example.com" };
        var error = Error.Unexpected("GetByEmail failed");
        var repository = new InMemoryUserRepository { GetByEmailError = error };
        var provider = new ActorProvider(currentUser, repository);

        var result = await provider.GetActor();

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(error, result.FirstError);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task GetActor_Registered_ReturnsUserIdAndAdminStatus(bool isAdmin)
    {
        var user = UserTestData.CreateUser("test@example.com", "Test User", isAdmin);
        var currentUser = new FakeCurrentUser { Email = user.Email };
        var repository = new InMemoryUserRepository();
        await repository.Create(user, CancellationToken.None);
        var provider = new ActorProvider(currentUser, repository);

        var result = await provider.GetActor();

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(user.Id, result.Value.UserId);
        Assert.AreEqual(isAdmin, result.Value.IsAdmin);
    }

    [TestMethod]
    public async Task GetActor_EmailDifferentCase_ReturnsActor()
    {
        var repository = new InMemoryUserRepository();
        var currentUser = new FakeCurrentUser { Email = repository.DefaultEmail.ToUpperInvariant() };
        var provider = new ActorProvider(currentUser, repository);

        var result = await provider.GetActor();

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(repository.Users[0].Id, result.Value.UserId);
    }
}
