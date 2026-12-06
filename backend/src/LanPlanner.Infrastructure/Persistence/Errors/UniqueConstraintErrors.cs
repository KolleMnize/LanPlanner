using ErrorOr;
using LanPlanner.Domain.Users;
using Npgsql;

namespace LanPlanner.Infrastructure.Persistence.Errors;

internal static class UniqueConstraintErrors
{
    public static Error? Translate(string? sqlState, string? constraintName)
    {
        return sqlState switch
        {
            PostgresErrorCodes.UniqueViolation when constraintName == "EmailIndex" => UserErrors.EmailAlreadyRegistered,
            PostgresErrorCodes.UniqueViolation when constraintName == "NameIndex" => UserErrors.NameAlreadyTaken,
            _ => null
        };
    }
}
