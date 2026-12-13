using ErrorOr;

namespace LanPlanner.Domain.LanParties;

public sealed record LanPartyName
{
    public const int MaxLength = 100;

    public string Value { get; private init; }

    private LanPartyName(string value) => Value = value;

    public static ErrorOr<LanPartyName> Create(string value)
    {
        var cleanedValue = value?.Trim();

        if (string.IsNullOrWhiteSpace(cleanedValue))
            return LanPartyErrors.NameRequired;

        if (cleanedValue.Length > MaxLength)
            return LanPartyErrors.NameTooLong;

        return new LanPartyName(cleanedValue);

    }
}