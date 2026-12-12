using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Tests.TestData;

public class GameTestData
{
    public static Game CreateGame(string name = "Catan", int maxPlayers = 4)
    {
        var gameName = GameName.Create(name).Value;
        var players = MaxPlayers.Create(maxPlayers).Value;
        return Game.Create(GameId.New(), gameName, players).Value;
    }

    public static Game CreateGameWithMode(string gameName = "Catan", int maxPlayers = 4, string modeName = "Second Mode", int modeMaxPlayers = 5)
    {
        var gameNameResult = GameName.Create(gameName).Value;
        var playersDefaultGameMode = MaxPlayers.Create(maxPlayers).Value;
        var game = Game.Create(GameId.New(), gameNameResult, playersDefaultGameMode).Value;
        var modeNameResult = GameModeName.Create(modeName).Value;
        var modePlayers = MaxPlayers.Create(modeMaxPlayers).Value;
        game.AddMode(modeNameResult, modePlayers);
        return game;
    }
}