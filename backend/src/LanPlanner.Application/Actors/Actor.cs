using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Actors;

public sealed record Actor(UserId UserId, bool IsAdmin);
