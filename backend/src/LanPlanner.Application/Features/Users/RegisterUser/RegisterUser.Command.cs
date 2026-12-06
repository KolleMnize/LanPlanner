using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Users.RegisterUser;

public record RegisterUserCommand(string Name) : ICommand<RegisterUserCommandResult>;

public record RegisterUserRequest(string? Name);