using ErrorOr;
using LanPlanner.Domain.Games.Events;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.Games;

public class Game : Aggregate<GameId>
{
    private List<GameMode> gameModes = [];
    private List<Rating> ratings = [];
    private List<GameOwner> owners = [];
    public GameName Name { get; private set; } = null!;
    public IReadOnlyList<GameMode> GameModes => gameModes.ToList().AsReadOnly();
    public IReadOnlyList<Rating> Ratings => ratings.ToList().AsReadOnly();
    public IReadOnlyList<GameOwner> Owners => owners.ToList().AsReadOnly();

    private Game() { } // Required by EF Core or other ORMs

    public static ErrorOr<Game> Create(GameId id, GameName name, MaxPlayers maxPlayersDefaultGameMode)
    {
        var gameMode = GameMode.CreateDefault(maxPlayersDefaultGameMode);

        var newGame = new Game
        {
            Id = id,
            Name = name,
        };

        newGame.Raise(new GameCreated(newGame.Id, newGame.Name));
        newGame.AddModeInternal(gameMode);
        return newGame;
    }

    public ErrorOr<Success> Rename(GameName newName)
    {
        if (Name == newName)
            return GameErrors.GameNameUnchanged;

        RenameInternal(newName);
        return Result.Success;
    }

    public ErrorOr<GameModeId> AddMode(GameModeName name, MaxPlayers maxPlayers)
    {
        if (IsModeNameTaken(name))
            return GameErrors.GameModeNameAlreadyTaken;

        var gameModeId = GameModeId.NewForAddMode();

        var gameMode = GameMode.Create(gameModeId, name, maxPlayers);

        AddModeInternal(gameMode);
        return gameModeId;
    }

    public ErrorOr<Success> RenameMode(GameModeId gameModeId, GameModeName newName)
    {
        var gameMode = GetModeById(gameModeId);
        if (gameMode is null)
            return GameErrors.GameModeNotFound;

        if (gameMode.IsDefault)
            return GameErrors.DefaultModeCannotBeRenamed;

        if (IsModeNameTaken(newName, gameModeId))
            return GameErrors.GameModeNameAlreadyTaken;

        if (gameMode.Name == newName)
            return GameErrors.GameModeNameUnchanged;

        RenameModeInternal(gameMode, newName);
        return Result.Success;
    }

    public ErrorOr<Success> ChangeMaxPlayers(GameModeId gameModeId, MaxPlayers newMaxPlayers)
    {
        var gameMode = GetModeById(gameModeId);
        if (gameMode is null)
            return GameErrors.GameModeNotFound;

        if (gameMode.MaxPlayers == newMaxPlayers)
            return GameErrors.GameModeMaxPlayersUnchanged;

        ChangeMaxPlayersInternal(gameMode, newMaxPlayers);
        return Result.Success;
    }

    public ErrorOr<Success> Rate(UserId userId, Stars stars)
    {
        var rating = FindRating(userId);
        if (rating is not null)
            return GameErrors.ActorAlreadyRated;

        RateInternal(userId, stars);
        return Result.Success;
    }

    public ErrorOr<Success> ChangeRating(UserId userId, Stars newStars)
    {
        var rating = FindRating(userId);
        if (rating is null)
            return GameErrors.ActorRatingNotFound;

        if (rating.Stars == newStars)
            return GameErrors.RatingUnchanged;

        ChangeRatingInternal(rating, newStars);
        return Result.Success;
    }

    public ErrorOr<Success> RemoveRating(UserId userId)
    {
        var rating = FindRating(userId);
        if (rating is null)
            return GameErrors.ActorRatingNotFound;

        RemoveRatingInternal(rating);
        return Result.Success;
    }
    public ErrorOr<Success> ReportOwnership(UserId userId)
    {
        var owner = FindOwner(userId);
        if (owner is not null)
            return GameErrors.ActorOwnershipAlreadyReported;

        ReportOwnershipInternal(userId);
        return Result.Success;
    }

    public ErrorOr<Success> WithdrawOwnership(UserId userId)
    {
        var owner = FindOwner(userId);
        if (owner is null)
            return GameErrors.ActorOwnershipNotFound;

        WithdrawOwnershipInternal(owner);
        return Result.Success;
    }

    public ErrorOr<Success> RemoveMode(GameModeId modeId)
    {
        var gameMode = GetModeById(modeId);
        if (gameMode is null)
            return GameErrors.GameModeNotFound;

        if (gameMode.IsDefault)
            return GameErrors.DefaultModeCannotBeRemoved;

        RemoveModeInternal(gameMode);
        return Result.Success;
    }

    public ErrorOr<Deleted> Delete()
    {
        foreach (var gameMode in gameModes.ToList())
            RemoveModeInternal(gameMode);

        Raise(new GameDeleted(Id));
        return Result.Deleted;
    }


    private void ReportOwnershipInternal(UserId userId)
    {
        var owner = new GameOwner(userId);
        owners.Add(owner);
        Raise(new GameOwnershipReported(Id, userId));
    }

    private void WithdrawOwnershipInternal(GameOwner owner)
    {
        owners.Remove(owner);
        Raise(new GameOwnershipWithdrawn(Id, owner.UserId));
    }

    private GameOwner? FindOwner(UserId userId)
    {
        return owners.FirstOrDefault(o => o.UserId == userId);
    }

    private void AddModeInternal(GameMode gameMode)
    {
        gameModes.Add(gameMode);
        Raise(new GameModeAdded(Id, gameMode.Id, gameMode.Name.Value, gameMode.MaxPlayers.Value));
    }

    private void RenameInternal(GameName newName)
    {
        Name = newName;
        Raise(new GameRenamed(Id, Name.Value));
    }

    private GameMode? GetModeById(GameModeId id)
    {
        return gameModes.FirstOrDefault(m => m.Id == id);
    }
    private bool IsModeNameTaken(GameModeName name, GameModeId? excludeId = null)
    {
        return gameModes.Any(m => m.Name == name && (excludeId == null || m.Id != excludeId));
    }

    private void RenameModeInternal(GameMode gameMode, GameModeName newName)
    {
        gameMode.Rename(newName);
        Raise(new GameModeRenamed(Id, gameMode.Id, newName.Value));
    }

    private void ChangeMaxPlayersInternal(GameMode gameMode, MaxPlayers newMaxPlayers)
    {
        gameMode.ChangeMaxPlayers(newMaxPlayers);
        Raise(new GameModeMaxPlayersChanged(Id, gameMode.Id, newMaxPlayers.Value));
    }

    private Rating? FindRating(UserId userId)
    {
        return ratings.FirstOrDefault(r => r.UserId == userId);
    }

    private void RateInternal(UserId userId, Stars stars)
    {
        var newRating = new Rating(userId, stars);
        ratings.Add(newRating);
        Raise(new GameRated(Id, userId, stars.Value));
    }

    private void ChangeRatingInternal(Rating rating, Stars newStars)
    {
        ratings[ratings.IndexOf(rating)] = rating with { Stars = newStars };
        Raise(new GameRatingChanged(Id, rating.UserId, newStars.Value));
    }

    private void RemoveRatingInternal(Rating rating)
    {
        ratings.Remove(rating);
        Raise(new GameRatingRemoved(Id, rating.UserId));
    }

    private void RemoveModeInternal(GameMode gameMode)
    {
        gameModes.Remove(gameMode);
        Raise(new GameModeRemoved(Id, gameMode.Id));
    }
}
