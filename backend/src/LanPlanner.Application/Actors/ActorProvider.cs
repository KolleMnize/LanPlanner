using ErrorOr;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Actors;

internal sealed class ActorProvider(ICurrentUser currentUser, IUserRepository userRepository) : IActorProvider
{
    public async Task<ErrorOr<Actor>> GetActor(CancellationToken ct = default)
    {
        var email = currentUser.Email;
        if (string.IsNullOrEmpty(email))
            return UserErrors.ActorNotAuthenticated;

        var result = await userRepository.GetByEmail(email, ct);
        if (result.IsError)
        {
            if (result.FirstError.Type == ErrorType.NotFound)
                return UserErrors.ActorNotRegistered;

            return result.Errors;
        }

        var user = result.Value;
        return new Actor(user.Id, user.IsAdmin);
    }
}
