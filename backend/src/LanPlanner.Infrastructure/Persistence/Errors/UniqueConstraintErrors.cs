using ErrorOr;
using LanPlanner.Domain.Users;

namespace LanPlanner.Infrastructure.Persistence.Errors;

internal static class UniqueConstraintErrors
{
    public static Error? Translate(string? sqlState, string? constraintName)
    {
        return sqlState switch
        {
            "23505" when constraintName == "EmailIndex" => UserErrors.EmailAlreadyRegistered,
            "23505" when constraintName == "NameIndex" => UserErrors.NameAlreadyTaken,
            _ => null
        };
    }
}
