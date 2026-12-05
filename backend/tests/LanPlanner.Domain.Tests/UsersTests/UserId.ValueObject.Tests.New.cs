using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.Tests.UsersTests;

public partial class UserIdValueObjectTests
{
    [TestMethod]
    public void New_ReturnsUserId()
    {
        var result = UserId.New();

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType<UserId>(result);
    }
}
