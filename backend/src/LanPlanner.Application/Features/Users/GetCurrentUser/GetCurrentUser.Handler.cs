
using ErrorOr;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.Users.GetCurrentUser;

public class GetCurrentUserHandler(IUserRepository userRepository) : IQueryHandler<GetCurrentUserQuery, GetCurrentUserQueryResult>
{
    public async Task<ErrorOr<GetCurrentUserQueryResult>> Handle(GetCurrentUserQuery query, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(query.UserEmail))
            return UserErrors.UserUnauthorized;

        var existing = await userRepository.GetByEmail(query.UserEmail, ct);

        if (existing.IsError)
            return existing.Errors;

        var user = existing.Value;
        return new GetCurrentUserQueryResult(UserDtoMapper.UserToUserDto(user));
    }
}
