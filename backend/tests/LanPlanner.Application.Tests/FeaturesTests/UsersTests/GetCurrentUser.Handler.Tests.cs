using LanPlanner.Application.Features.Users;
using LanPlanner.Application.Features.Users.GetCurrentUser;
using LanPlanner.Application.Tests.Fakes;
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
        var query = new GetCurrentUserQuery(userRepository.DefaultEmail);
        var handler = new GetCurrentUserHandler(userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.IsInstanceOfType<UserDto>(result.Value.User);
        Assert.AreEqual(userRepository.DefaultEmail, result.Value.User.Email);
        Assert.AreEqual(userRepository.DefaultName, result.Value.User.Name);
    }

    [TestMethod]
    public async Task Handle_NotRegistered_ReturnsNotFound()
    {
        //arrange
        var userRepository = new InMemoryUserRepository();
        var query = new GetCurrentUserQuery("notfound@example.com");
        var handler = new GetCurrentUserHandler(userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_EmailEmpty_ReturnsUnauthorized()
    {
        //arrange
        var userRepository = new InMemoryUserRepository();
        var query = new GetCurrentUserQuery("");
        var handler = new GetCurrentUserHandler(userRepository);

        //act
        var result = await handler.Handle(query, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.UserUnauthorized, result.FirstError);
    }
}