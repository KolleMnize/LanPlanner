using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.LanParties;

public sealed record Veto
{
    public UserId UserId { get; }
    internal Veto(UserId userId)
    {
        UserId = userId;
    }
}