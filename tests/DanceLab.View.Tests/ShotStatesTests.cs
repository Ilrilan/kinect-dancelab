// Поверхность ShotStates (T111f8sg6, вынесен из Options.cs): единые перечни состояний
// снимков и валидация --game-state. Чистая логика, без окна.
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class ShotStatesTests
    {
        [Fact]
        public void PreGame_ContainsKnownStates()
        {
            Assert.Contains("login", ShotStates.PreGameShotStates);
            Assert.Contains("main-menu", ShotStates.PreGameShotStates);
            Assert.Contains("settings", ShotStates.PreGameShotStates);
            Assert.Contains("preview-offer", ShotStates.PreGameShotStates);
        }

        [Fact]
        public void InGame_ContainsKnownStates()
        {
            Assert.Contains("play", ShotStates.InGameShotStates);
            Assert.Contains("pause", ShotStates.InGameShotStates);
            Assert.Contains("final", ShotStates.InGameShotStates);
        }

        [Fact]
        public void Apply_UnknownSetsError_KnownSetsGameState()
        {
            var bad = new Options();
            ShotStates.Apply(bad, "no-such-state");
            Assert.Contains("неизвестное состояние снимка", bad.ParseError!);
            Assert.Null(bad.GameState);
            var good = new Options();
            ShotStates.Apply(good, "login");
            Assert.Null(good.ParseError);
            Assert.Equal("login", good.GameState);
        }
    }
}
