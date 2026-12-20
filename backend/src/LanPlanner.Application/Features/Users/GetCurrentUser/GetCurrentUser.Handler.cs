
using ErrorOr;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.Users.GetCurrentUser;

public class GetCurrentUserHandler(ICurrentUser currentUser, IUserRepository userRepository) : IQueryHandler<GetCurrentUserQuery, GetCurrentUserQueryResult>
{
    public async Task<ErrorOr<GetCurrentUserQueryResult>> Handle(GetCurrentUserQuery query, CancellationToken ct = default)
    {
        var email = currentUser.Email;
        if (string.IsNullOrEmpty(email))
            return UserErrors.ActorNotAuthenticated;

        var existing = await userRepository.GetByEmail(email, ct);

        if (existing.IsError)
        {
            if (existing.FirstError.Type == ErrorType.NotFound)
                return UserErrors.ActorNotRegistered;

            return existing.Errors;
        }

        var user = existing.Value;
        return new GetCurrentUserQueryResult(UserDtoMapper.UserToUserDto(user));
    }
}
