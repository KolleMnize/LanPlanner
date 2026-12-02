using ErrorOr;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.Fakes;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> users = new List<User>();
    public IReadOnlyList<User> Users => users;

    public async Task<ErrorOr<Success>> Create(User aggregate, CancellationToken cancellationToken)
    {
        users.Add(aggregate);
        return Result.Success;
    }

    public async Task<ErrorOr<User>> GetByEmail(string email, CancellationToken cancellationToken)
    {
        var user = users.FirstOrDefault(u => u.Email == email);
        if (user is null)
            return UserErrors.NotFound;

        return user;
    }

    public async Task<ErrorOr<User>> GetById(UserId id, CancellationToken cancellationToken)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return UserErrors.NotFound;
        }
        return user;
    }

    public async Task<ErrorOr<bool>> IsNameTaken(string name, CancellationToken cancellationToken)
    {
        var isTaken = users.Any(u => u.Name == name);
        return isTaken;
    }
}