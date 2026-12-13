using ErrorOr;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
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
            PostgresErrorCodes.UniqueViolation when constraintName == "IX_games_NameNormalized" => GameErrors.NameAlreadyTaken,
            PostgresErrorCodes.UniqueViolation when constraintName == "PK_game_owners" => GameErrors.ActorOwnershipAlreadyReported,
            PostgresErrorCodes.UniqueViolation when constraintName == "PK_game_ratings" => GameErrors.ActorAlreadyRated,
            PostgresErrorCodes.UniqueViolation when constraintName == "PK_lan_party_participants" => LanPartyErrors.AlreadyParticipant,
            PostgresErrorCodes.UniqueViolation when constraintName == "PK_lan_party_proposals" => LanPartyErrors.GameModeAlreadyProposed,
            PostgresErrorCodes.UniqueViolation when constraintName == "PK_lan_party_votes" => LanPartyErrors.AlreadyVoted,
            PostgresErrorCodes.UniqueViolation when constraintName == "IX_lan_party_vetos_LanPartyId_UserId" => LanPartyErrors.AlreadyVetoed,
            PostgresErrorCodes.UniqueViolation when constraintName == "PK_lan_party_vetos" => LanPartyErrors.AlreadyVetoed,
            _ => null
        };
    }
}
