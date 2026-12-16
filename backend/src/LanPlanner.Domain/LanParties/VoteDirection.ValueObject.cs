using ErrorOr;

namespace LanPlanner.Domain.LanParties;

public sealed record VoteDirection
{
    public static readonly VoteDirection Up = new(0);
    public static readonly VoteDirection Down = new(1);

    public int Value { get; private init; }

    private VoteDirection(int value) => Value = value;

    public static ErrorOr<VoteDirection> Create(int? value)
    {
        return value switch
        {
            0 => Up,
            1 => Down,
            _ => LanPartyErrors.InvalidVoteDirection
        };
    }

    public VoteDirection Opposite() => this == Up ? Down : Up;
}
