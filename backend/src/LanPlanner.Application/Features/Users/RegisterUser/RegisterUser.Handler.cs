using ErrorOr;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.Users.RegisterUser;

public class RegisterUserHandler(ICurrentUser currentUser, IUserRepository userRepository, IUnitOfWork unitOfWork) : ICommandHandler<RegisterUserCommand, RegisterUserCommandResult>
{
    public async Task<ErrorOr<RegisterUserCommandResult>> Handle(RegisterUserCommand command, CancellationToken ct = default)
    {
        var email = currentUser.Email;
        if (string.IsNullOrEmpty(email))
            return UserErrors.ActorNotAuthenticated;

        var userId = UserId.New();
        var userCreateResult = User.Create(userId, email, command.Name);
        if (userCreateResult.IsError)
            return userCreateResult.Errors;
        User user = userCreateResult.Value;


        var existingMail = await userRepository.GetByEmail(user.Email, ct);

        if (!existingMail.IsError && existingMail.Value is not null)
            return UserErrors.EmailAlreadyRegistered;

        if (existingMail.FirstError.Type != ErrorType.NotFound)
            return existingMail.Errors;


        var existingName = await userRepository.IsNameTaken(user.Name, ct);

        if (existingName.IsError)
            return existingName.Errors;

        if (existingName.Value)
            return UserErrors.NameAlreadyTaken;


        var createdDbResult = await userRepository.Create(user, ct);
        if (createdDbResult.IsError)
            return createdDbResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        return new RegisterUserCommandResult(UserDtoMapper.UserToUserDto(user));
    }
}