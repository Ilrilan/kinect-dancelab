// T111f5d2a4: мосты пути помечены в таблице (specs/player/trial-architecture.md,
// пункт T111f5d2a4). Bridge у FlowEdge: у клеток-мостов пути (BridgeCell) флаг стоит,
// у остальных клеток с тем же экраном его нет; Camera.Pick: ведёт на карточку записи
// и не мост; старые строки Legacy… несут тот же флаг через помощник Row. Перечень
// мостов пути и старых мостов несёт файл-снимок PlayerFlowTableSnapshot (T111f4b4,
// часть 1); общие факты сверяют с ним таблицу в обе стороны и структурные правила.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, таблица Press до игры (T111f5d2a4): флаг Bridge у мостов пути.</summary>
    public class PlayerFlowPreGameBridgeTests
    {
        /// <summary>Мосты пути из файла-снимка: клетки BridgeCell на строках экранов.</summary>
        private static readonly (PreGameScreen Screen, string Target)[] PathBridges =
            Array.ConvertAll(PlayerFlowTableSnapshot.PathBridges, b => (b.Screen, b.Target));

        /// <summary>Старые мосты из файла-снимка: развёрнутый список (экран, команда, действие).</summary>
        private static readonly IReadOnlyList<(PreGameScreen Screen, CommandKind Kind, string Action)> LegacyBridges =
            PlayerFlowTableSnapshot.LegacyRows();

        private static bool IsListedBridge(PreGameScreen screen, string target)
        {
            foreach (var (listedScreen, listedTarget) in PathBridges)
            {
                if (listedScreen == screen && listedTarget == target)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>(1) Каждая клетка-мост пути из снимка: Bridge стоит, вариант один и
        /// безусловный, цель — тот же экран.</summary>
        [Fact]
        public void PathBridges_MarkedOneUnconditionalVariantToSameScreen()
        {
            foreach (var (screen, target) in PathBridges)
            {
                var edges = PlayerFlow.Table[FlowState.PreGame(screen)][new FlowKey(CommandKind.Press, target)];
                var edge = Assert.Single(edges);

                Assert.True(edge.Bridge, "нет Bridge: " + screen + ", " + target);
                Assert.Null(edge.Guard);
                Assert.Equal(FlowState.PreGame(screen), edge.To);
            }
        }

        /// <summary>(2) Остальные клетки Press с тем же экраном без Bridge: сверка
        /// координатора их проверяет.</summary>
        [Fact]
        public void OtherSameScreenCells_NotMarked()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.PreGame)
                {
                    continue;
                }

                foreach (var cell in stateRow.Value)
                {
                    if (cell.Key.Kind != CommandKind.Press)
                    {
                        continue;
                    }

                    foreach (var edge in cell.Value)
                    {
                        if (edge.To != stateRow.Key)
                        {
                            continue;
                        }

                        var expected = IsListedBridge(stateRow.Key.Screen, cell.Key.TargetId!);
                        Assert.Equal(expected, edge.Bridge);
                    }
                }
            }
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

        /// <summary>(6) Помеченных строк на состояниях с пустым шагом ровно столько,
        /// сколько мостов пути и старых мостов в файле-снимке (T111f4b4): семья,
        /// добавившая или убравшая помеченную строку, правит свою строку снимка; на шагах
        /// копии строк экрана и строки шагов семейств (T111f4a, T111f4c), помеченных строк
        /// шагов нет.</summary>
        [Fact]
        public void WholeTable_MarkedRows_AreBridgesPlusLegacy()
        {
            var marked = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // шаги — копии строк экрана (T111f4a)
                }

                foreach (var list in stateRow.Value.Values)
                {
                    foreach (var edge in list)
                    {
                        if (edge.Bridge)
                        {
                            marked++;
                        }
                    }
                }
            }

            Assert.Equal(PathBridges.Length + LegacyBridges.Count, marked);
        }
    }
}
