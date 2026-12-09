using LanPlanner.Domain.Games;

namespace LanPlanner.Infrastructure.Tests.TestData;

public static class GameTestData
{
    public static Game CreateGame(string name = "Catan", int maxPlayers = 4)
    {
        var gameName = GameName.Create(name).Value;
        var players = MaxPlayers.Create(maxPlayers).Value;
        return Game.Create(GameId.New(), gameName, players).Value;
    }
}
