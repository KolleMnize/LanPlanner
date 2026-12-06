using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.TestData;

internal static class UserTestData
{
    public static User CreateUser(string email, string name, bool isAdmin = false)
    {
        var user = User.Create(UserId.New(), email, name).Value;
        if (isAdmin)
            typeof(User).GetProperty(nameof(User.IsAdmin))!.SetValue(user, true);
        return user;
    }
}
