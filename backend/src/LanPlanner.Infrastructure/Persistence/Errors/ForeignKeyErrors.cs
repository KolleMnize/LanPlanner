using ErrorOr;
using LanPlanner.Domain.Games;
using Npgsql;

namespace LanPlanner.Infrastructure.Persistence.Errors;

internal static class ForeignKeyErrors
{
    public static Error? Translate(string? sqlState, string? constraintName)
    {
        return sqlState switch
        {
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_game_ratings_games_GameId" => GameErrors.NotFound,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_game_owners_games_GameId" => GameErrors.NotFound,
            _ => null
        };
    }

}