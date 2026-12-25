// T111f4b3: ScreenHasCancel — читатель клетки «нет» экрана (specs/player/trial-pregame-states.md,
// «Механизм», пункт 7): клетка (Cancel, null) ищется в строке экрана и в строках его шагов.
// Сегодня все клетки ответов лежат в строках экранов (копия в каждом шаге): проверка
// фиксирует, что поведение не изменилось.

using System;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Читатель клетки «нет» экрана (T111f4b3): ScreenHasCancel.</summary>
    public class PlayerFlowScreenHasCancelTests
    {
        /// <summary>Старое правило: строка экрана содержит (Cancel, null).</summary>
        private static bool ScreenRowHasCancel(PreGameScreen screen)
        {
            return PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen), out var row)
                && row.ContainsKey(new FlowKey(CommandKind.Cancel, null));
        }

        /// <summary>(1) Для каждого экрана до игры ScreenHasCancel равен старому правилу
        /// «строка экрана содержит (Cancel, null)» (T111f4b3).</summary>
        [Fact]
        public void ScreenHasCancel_MatchesScreenRowRule_ForEveryScreen()
        {
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                Assert.Equal(ScreenRowHasCancel(screen), PlayerFlow.ScreenHasCancel(screen));
            }
        }

        /// <summary>(2) Явные истины: экраны с клеткой «нет», сверено со старым правилом
        /// (T111f4b3); у Menu строки «нет» нет, он покрыт пунктом (1).</summary>
        [Fact]
        public void ScreenHasCancel_True_ForScreensWithCancelCell()
        {
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Login));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.SceneSetup));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.SceneCheck));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.SceneParams));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Settings));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Camera));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Styles));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Records));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Record));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Views));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Scene3d));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Profiles));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Profile));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.ProfileEdit));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.ProfileColours));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.ProfileDelete));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.History));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.NextUp));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Measures));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.PreviewOffer));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.PreviewDone));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Tutorial));
            Assert.True(PlayerFlow.ScreenHasCancel(PreGameScreen.Stub));
        }
    }
}
