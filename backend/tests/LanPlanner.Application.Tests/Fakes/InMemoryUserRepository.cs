using ErrorOr;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.Fakes;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> users = new List<User>();
    public IReadOnlyList<User> Users => users;

    public Error? CreateError { get; set; }
    public Error? GetByEmailError { get; set; }
    public Error? GetByIdError { get; set; }
    public Error? IsNameTakenError { get; set; }

    public async Task<ErrorOr<Success>> Create(User aggregate, CancellationToken cancellationToken)
    {
        if (CreateError is not null)
            return CreateError.Value;

        users.Add(aggregate);
        return Result.Success;
    }

    public async Task<ErrorOr<User>> GetByEmail(string email, CancellationToken cancellationToken)
    {
        if (GetByEmailError is not null)
            return GetByEmailError.Value;

        var user = users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
        if (user is null)
            return UserErrors.NotFound;

        return user;
    }

    public async Task<ErrorOr<User>> GetById(UserId id, CancellationToken cancellationToken)
    {
        if (GetByIdError is not null)
            return GetByIdError.Value;

        var user = users.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return UserErrors.NotFound;
        }
        return user;
    }

    public async Task<ErrorOr<bool>> IsNameTaken(string name, CancellationToken cancellationToken)
    {
        if (IsNameTakenError is not null)
            return IsNameTakenError.Value;

        var isTaken = users.Any(u => string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase));
        return isTaken;
    }
}