namespace LanPlanner.Application.Features.Users;

public record UserDto(
    Guid Id,
    string Name,
    bool IsAdmin
);
