// T111f5d2a4, T111f4k1: Bridge у FlowEdge остаётся только у старых строк Legacy…
// (помощник Row, PlayerFlow.Screens.cs); клетки пути входа вдвоём строки экрана Login
// ведут строками с условиями, теми же, что на шаге Duo (клетка BridgeCell и список
// мостов пути в снимке сняты). Camera.Pick: ведёт на карточку записи и не мост.
// Перечень старых мостов несёт файл-снимок PlayerFlowTableSnapshot (T111f4b4, часть 1);
// общие факты сверяют с ним таблицу и структурные правила.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, таблица Press до игры (T111f5d2a4, T111f4k1): флаг Bridge только
    /// у строк Legacy….</summary>
    public class PlayerFlowPreGameBridgeTests
    {
        /// <summary>Старые мосты из файла-снимка: развёрнутый список (экран, команда, действие).</summary>
        private static readonly IReadOnlyList<(PreGameScreen Screen, CommandKind Kind, string Action)> LegacyBridges =
            PlayerFlowTableSnapshot.LegacyRows();

        /// <summary>(а) Строка экрана Login, «Играть вдвоём» (T111f4k1): четыре варианта
        /// с условиями в порядке таблицы (TutorialDue, SceneCheckNoScreen, SceneCheckWanted,
        /// без условия — меню), действие DuoPlay, пометки Bridge нет.</summary>
        [Fact]
        public void LoginRow_DuoPlay_FourGuardedVariants()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)][
                new FlowKey(CommandKind.Press, Targets.DuoPlay)];

            Assert.Equal(4, edges.Count);
            Assert.Equal(PreGameGuards.TutorialDue, edges[0].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Tutorial, "Point"), edges[0].To);
            Assert.Equal(PreGameGuards.SceneCheckNoScreen, edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen"), edges[1].To);
            Assert.Equal(PreGameGuards.SceneCheckWanted, edges[2].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "Point1"), edges[2].To);
            Assert.Null(edges[3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), edges[3].To);
            Assert.All(edges, e =>
            {
                Assert.False(e.Bridge);
                Assert.Equal(Targets.DuoPlay, e.Action);
            });
        }

        /// <summary>(б) Та же строка, «Войти одному» (T111f4k1): четыре варианта в порядке
        /// таблицы с условиями места (DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen,
        /// DuoSoloSceneCheckWanted, без условия — меню), действие DuoSoloPrefix.</summary>
        [Fact]
        public void LoginRow_DuoSoloPrefix_FourGuardedVariants()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)][
                new FlowKey(CommandKind.Press, Targets.DuoSoloPrefix)];

            Assert.Equal(4, edges.Count);
            Assert.Equal(PreGameGuards.DuoSoloTutorialDue, edges[0].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Tutorial, "Point"), edges[0].To);
            Assert.Equal(PreGameGuards.DuoSoloSceneCheckNoScreen, edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen"), edges[1].To);
            Assert.Equal(PreGameGuards.DuoSoloSceneCheckWanted, edges[2].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.SceneCheck, "Point1"), edges[2].To);
            Assert.Null(edges[3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), edges[3].To);
            Assert.All(edges, e =>
            {
                Assert.False(e.Bridge);
                Assert.Equal(Targets.DuoSoloPrefix, e.Action);
            });
        }

        /// <summary>(в) Клетки строки экрана и клетки шага Duo на тех же целях равны
        /// вариант в вариант (T111f4k1: одна пара списков вариантов на обе строки).</summary>
        [Fact]
        public void LoginRow_MatchesDuoStepCells_VariantByVariant()
        {
            var screenRow = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)];
            var duoRow = PlayerFlow.Table[PreGameSteps.State(PreGameScreen.Login, "Duo")];

            Assert.Equal(
                duoRow[new FlowKey(CommandKind.Press, Targets.DuoPlay)],
                screenRow[new FlowKey(CommandKind.Press, Targets.DuoPlay)]);
            Assert.Equal(
                duoRow[new FlowKey(CommandKind.Press, Targets.DuoSoloPrefix)],
                screenRow[new FlowKey(CommandKind.Press, Targets.DuoSoloPrefix)]);
        }

        /// <summary>(3) Camera.Pick: — явный экран Record (PickCardViewAndClose безусловно
        /// зовёт Show(Record), T111f5d2a4): не мост.</summary>
        [Fact]
        public void CameraPick_LeadsToRecord_NotBridge()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Camera)][
                new FlowKey(CommandKind.Press, Targets.CameraPickPrefix)];
            var edge = Assert.Single(edges);

            Assert.False(edge.Bridge);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Record), edge.To);
            Assert.Equal(Targets.CameraPickPrefix, edge.Action);
        }

        /// <summary>(4) Старые мосты: на состояниях с пустым шагом все строки с именем
        /// действия Legacy… несут Bridge, других таких строк нет; число сверяется с
        /// файлом-снимком старых мостов (T111f4b4); на шагах лежат копии строк экрана
        /// (T111f4a) и строки шагов семейств.</summary>
        [Fact]
        public void LegacyRows_CarryBridge()
        {
            var legacyRows = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // шаги — копии строк экрана (T111f4a)
                }

                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (!edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                        {
                            continue;
                        }

                        legacyRows++;
                        Assert.True(edge.Bridge, "нет Bridge: " + stateRow.Key.Name + ", " + edge.Action);
                    }
                }
            }

            Assert.Equal(LegacyBridges.Count, legacyRows);
        }

        /// <summary>(5) У прочих строк экранов до игры Bridge нет (Confirm/Cancel/Back
        /// без Legacy и Press-клетки, ведущие на другой экран); строки Legacy… проверяет
        /// факт 4; на шагах копии строк экрана и строки шагов семейств (T111f4a, T111f4c),
        /// их проверяет факт 2.</summary>
        [Fact]
        public void OtherPreGameRows_NoBridge()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.PreGame || !string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // шаги — копии строк экрана (T111f4a)
                }

                foreach (var cell in stateRow.Value)
                {
                    foreach (var edge in cell.Value)
                    {
                        if (edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                        {
                            continue;
                        }

                        if (cell.Key.Kind == CommandKind.Press && edge.To == stateRow.Key)
                        {
                            continue; // клетки с тем же экраном проверяет факт 2
                        }

                        Assert.False(edge.Bridge, "лишний Bridge: " + stateRow.Key.Name + ", " + edge.Action);
                    }
                }
            }
        }

        /// <summary>(г) Помеченные Bridge строки на состояниях с пустым шагом — только
        /// Confirm и Cancel экрана Login (T111f4k1: помеченных клеток пути больше нет;
        /// старые строки Legacy… несут флаг через помощник Row). На шагах лежат копии
        /// строк экрана (T111f4a) и строки шагов семейств (T111f4c).</summary>
        [Fact]
        public void MarkedRows_OnlyLoginLegacyHeadYesAndNo()
        {
            var marked = new List<string>();
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // шаги — копии строк экрана (T111f4a)
                }

                foreach (var cell in stateRow.Value)
                {
                    foreach (var edge in cell.Value)
                    {
                        if (edge.Bridge)
                        {
                            marked.Add(stateRow.Key.Screen + ":" + cell.Key.Kind + ":" + edge.Action);
                        }
                    }
                }
            }

            Assert.Equal(2, marked.Count);
            Assert.Contains("Login:Confirm:LegacyHeadYes", marked);
            Assert.Contains("Login:Cancel:LegacyHeadNo", marked);
        }
    }
}
