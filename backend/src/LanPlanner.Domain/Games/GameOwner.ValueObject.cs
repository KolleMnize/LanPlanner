using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.Games;

public sealed record GameOwner
{
    public UserId UserId { get; }

    internal GameOwner(UserId userId)
    {
        UserId = userId;
    }
}
