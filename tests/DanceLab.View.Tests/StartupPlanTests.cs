// Поверхность StartupPlan (T111f8st1, вынесен из MainWindow.Startup.cs): план старта
// окна по аргументам. Чистая логика, без окна и без чтения файлов.
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class StartupPlanTests
    {
        private const string Root = "repo";

        [Fact]
        public void NoArgs_RealScene_NoDirectStart_NoHistory()
        {
            var plan = StartupPlan.From(new Options(), Root);
            Assert.Null(plan.PreGameState);
            Assert.False(plan.PlayDirectly);
            Assert.False(plan.DemoHistoryWanted);
            Assert.Equal(Path.Combine(Root, "data", "scene", "scene.json"), plan.ScenePath);
        }

        [Fact]
        public void Tour_PlaysDirectly()
        {
            var plan = StartupPlan.From(new Options { Tour = "full" }, Root);
            Assert.True(plan.PlayDirectly);
        }

        [Fact]
        public void GameRegressions_StayAtPreGame_OtherRegressionsPlayDirectly()
        {
            Assert.False(StartupPlan.From(new Options { Regress = "pregame" }, Root).PlayDirectly);
            Assert.False(StartupPlan.From(new Options { Regress = "catalog" }, Root).PlayDirectly);
            Assert.False(StartupPlan.From(new Options { Regress = "duo" }, Root).PlayDirectly);
            Assert.False(StartupPlan.From(new Options { Regress = "capture" }, Root).PlayDirectly);
            Assert.True(StartupPlan.From(new Options { Regress = "media" }, Root).PlayDirectly);
            Assert.True(StartupPlan.From(new Options { Regress = "ui" }, Root).PlayDirectly);
        }

        [Fact]
        public void InGameShotState_PlaysDirectly()
        {
            var plan = StartupPlan.From(new Options { GameState = "play" }, Root);
            Assert.Null(plan.PreGameState);
            Assert.True(plan.PlayDirectly);
        }

        [Fact]
        public void PreGameShotState_ReadByPlan_DemoScene()
        {
            var plan = StartupPlan.From(new Options { GameState = "login" }, Root);
            Assert.Equal("login", plan.PreGameState);
            Assert.False(plan.PlayDirectly);
            Assert.Equal(Path.Combine(Root, "data", "preview", "scene-demo.json"), plan.ScenePath);
        }

        [Fact]
        public void DemoHistoryWanted_ForListedStatesOnly()
        {
            Assert.True(StartupPlan.From(new Options { GameState = "history" }, Root).DemoHistoryWanted);
            Assert.True(StartupPlan.From(new Options { GameState = "game-duo" }, Root).DemoHistoryWanted);
            Assert.True(StartupPlan.From(new Options { GameState = "next-up" }, Root).DemoHistoryWanted);
            Assert.True(StartupPlan.From(new Options { GameState = "preview-offer" }, Root).DemoHistoryWanted);
            Assert.False(StartupPlan.From(new Options { GameState = "login" }, Root).DemoHistoryWanted);
            Assert.False(StartupPlan.From(new Options(), Root).DemoHistoryWanted);
        }
    }
}
