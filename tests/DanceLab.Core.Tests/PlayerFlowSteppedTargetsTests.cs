// T111f4 (поправка строк): общий факт — каждый не-мостовой вариант, ведущий на ступень
// PreGame экрана с объявленными строками шагов, называет шаг цели (specs/player/
// trial-pregame-states.md, «Настройки, ряд ракурса», абзац после таблицы: сверка исхода
// сравнивает экран и шаг, цель без шага после перехода дала бы в журнале «окно осталось»).
// Второй факт — четыре клетки поправки поимённо: «Настройки» меню, «Ракурс ›» карточки,
// Cancel и Back экрана «Ракурсы эталона».

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4): цели строк на экраны с шагами названы шагом.</summary>
    public class PlayerFlowSteppedTargetsTests
    {
        /// <summary>Клетка строки таблицы: экран, ключ, варианты.</summary>
        private static System.Collections.Generic.IReadOnlyList<FlowEdge> Edges(FlowState screen, FlowKey key)
        {
            Assert.True(
                PlayerFlow.Table.TryGetValue(screen, out var row),
                "На экране нет строки таблицы: " + screen.Name);
            Assert.True(
                row.TryGetValue(key, out var edges),
                "Нет клетки: " + key.Kind + " " + (key.TargetId ?? "-") + " на " + screen.Name);
            return edges;
        }

        /// <summary>Единственный безусловный вариант клетки.</summary>
        private static FlowEdge SingleUnconditional(FlowState screen, FlowKey key)
        {
            var edge = Assert.Single(Edges(screen, key));
            Assert.Null(edge.Guard);
            return edge;
        }

        /// <summary>(1) Общий факт: у каждого варианта без моста, цель которого на ступени
        /// PreGame экрана с объявленными строками шагов, шаг цели непустой и входит в шаги
        /// экрана (PreGameSteps.HasDeclaredStepRows, PreGameSteps.Has).</summary>
        [Fact]
        public void NonBridgeEdges_ToScreensWithDeclaredRows_NameTargetStep()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var cell in stateRow.Value)
                {
                    foreach (var edge in cell.Value)
                    {
                        if (edge.Bridge || edge.To.Stage != Stage.PreGame
                            || !PreGameSteps.HasDeclaredStepRows(edge.To.Screen))
                        {
                            continue;
                        }

                        Assert.True(
                            PreGameSteps.Has(edge.To.Screen, edge.To.Step),
                            "Цель без объявленного шага: состояние " + stateRow.Key.Name
                            + ", команда " + cell.Key.Kind + " " + (cell.Key.TargetId ?? "-")
                            + ", цель " + edge.To.Name + ", действие " + edge.Action);
                    }
                }
            }
        }

        /// <summary>(2) Четыре клетки поправки поимённо (specs/player/trial-pregame-states.md,
        /// «Настройки, ряд ракурса», три последние строки): «Настройки» меню — одним
        /// безусловным вариантом на Settings.Hold; «Ракурс ›» карточки — двумя вариантами
        /// в порядке (условие CameraSecondRowOpen на Camera.Second, без условия на
        /// Camera.Main), действие Record.Camera у обоих; Cancel и Back «Ракурсов эталона» —
        /// одним безусловным вариантом на Camera.Main с действиями ShowCamera и
        /// HeaderBack.</summary>
        [Fact]
        public void CorrectedCells_NamedVariantsInOrder()
        {
            // «Настройки» главного меню
            var settings = SingleUnconditional(
                FlowState.PreGame(PreGameScreen.Menu), new FlowKey(CommandKind.Press, Targets.SettingsOpen));
            Assert.Equal(PreGameSteps.State(PreGameScreen.Settings, "Hold"), settings.To);
            Assert.Equal(Targets.SettingsOpen, settings.Action);

            // «Ракурс ›» карточки записи
            var camera = Edges(
                FlowState.PreGame(PreGameScreen.Record), new FlowKey(CommandKind.Press, Targets.RecordCamera));
            Assert.Equal(2, camera.Count);
            Assert.Equal(PreGameGuards.CameraSecondRowOpen, camera[0].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Second"), camera[0].To);
            Assert.Equal(Targets.RecordCamera, camera[0].Action);
            Assert.Null(camera[1].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Main"), camera[1].To);
            Assert.Equal(Targets.RecordCamera, camera[1].Action);

            // Cancel и Back экрана «Ракурсы эталона»
            var cancel = SingleUnconditional(
                FlowState.PreGame(PreGameScreen.Views), new FlowKey(CommandKind.Cancel, null));
            Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Main"), cancel.To);
            Assert.Equal("ShowCamera", cancel.Action);

            var back = SingleUnconditional(
                FlowState.PreGame(PreGameScreen.Views), new FlowKey(CommandKind.Back, null));
            Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Main"), back.To);
            Assert.Equal("HeaderBack", back.Action);
        }
    }
}
