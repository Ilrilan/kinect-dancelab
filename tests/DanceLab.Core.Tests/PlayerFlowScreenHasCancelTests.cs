// T111f4b3: ScreenHasCancel — читатель клетки «нет» экрана (specs/player/trial-pregame-states.md,
// «Механизм», пункт 7): клетка (Cancel, null) ищется в строке экрана и в строках его шагов.
// Переходное предположение «новое правило равно старому для всех экранов» отменено:
// задачи семейств переносят клетку на шаги.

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

        /// <summary>Есть ли клетка (Cancel, null) в строке хотя бы одного шага экрана.</summary>
        private static bool StepRowsHaveCancel(PreGameScreen screen)
        {
            foreach (var step in PreGameSteps.Of(screen))
            {
                if (PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen, step), out var stepRow)
                    && stepRow.ContainsKey(new FlowKey(CommandKind.Cancel, null)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>(1) Переходное предположение «новое правило равно старому для всех
        /// экранов» отменено: семейства переносят клетку «нет» на шаги (T111f4b3).
        /// Заменено тремя проверками: (а) явные истины остаются как есть —
        /// ScreenHasCancel_True_ForScreensWithCancelCell; (б) явная ложь — у экрана
        /// клетки нет ни в строке экрана, ни в строках шагов; (в) для экранов, у которых
        /// ни одна строка шага не несёт клетку Cancel, новое правило равно старому
        /// (наличие клетки в строке экрана).</summary>
        [Fact]
        public void ScreenHasCancel_ExplicitFalse_AndScreenRowEquivalence_ForEveryScreen()
        {
            // (б) перечень по таблице: клетку «нет» не несёт ни строка экрана, ни строки
            // шагов только у Menu; остальные 23 экрана перечисления — явные истины факта (2)
            var noCancelScreens = new[] { PreGameScreen.Menu };
            foreach (var screen in noCancelScreens)
            {
                Assert.False(PlayerFlow.ScreenHasCancel(screen), screen.ToString());
            }

            // перечень полон: 24 экрана перечисления = 23 истины факта (2) + явная ложь (б)
            Assert.Equal(Enum.GetValues(typeof(PreGameScreen)).Length, 23 + noCancelScreens.Length);

            // (в) у экрана нет клетки Cancel на шагах: новое правило равно старому
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                if (StepRowsHaveCancel(screen))
                {
                    continue;
                }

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
