// T111f5d2a4: мосты пути помечены в таблице (specs/player/trial-architecture.md,
// пункт T111f5d2a4). Bridge у FlowEdge: у 9 клеток-мостов пути (BridgeCell) флаг стоит,
// у остальных клеток с тем же экраном его нет; Camera.Pick: ведёт на карточку записи
// и не мост; 9 старых строк Legacy… несут тот же флаг через помощник Row (T111f4c:
// две строки LegacyCameraRowBack экрана Camera сняты, Back и Cancel объявлены на шагах;
// T111f4d, часть a: мост SceneSetupFinish и строки LegacyHeadYes/LegacyHeadNo настройки
// сняты; T111f4f: клетка Tutorial.Skip строки экрана обучения и строка
// LegacyTutorialShake сняты; T111f4h: сняты четыре моста записей, «Старт», «Посмотреть»,
// «Сразу танцевать» и «Танцевать» ведут строками с условиями, сверку ведёт
// PlayerFlowPreGameRecordStartRowsTests).

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, таблица Press до игры (T111f5d2a4): флаг Bridge у мостов пути.</summary>
    public class PlayerFlowPreGameBridgeTests
    {
        /// <summary>9 мостов пути (BridgeCell) по семействам: экран и цель клетки
        /// (T111f4d: мост SceneSetupFinish снят — шаг Done настройки ведёт строками шагов;
        /// T111f4f: снят мост Tutorial.Skip — клетка ушла со строки экрана на строки шагов;
        /// T111f4h: мосты записей сняты, строки старта попытки проверяет
        /// PlayerFlowPreGameRecordStartRowsTests).</summary>
        private static readonly (PreGameScreen Screen, string Target)[] PathBridges =
        {
            (PreGameScreen.Login, Targets.LoginThisIsMe),
            (PreGameScreen.Login, Targets.DuoPlay),
            (PreGameScreen.Login, Targets.DuoSoloPrefix),
            (PreGameScreen.Login, Targets.ProfileClose),
            (PreGameScreen.Profiles, Targets.ProfileClose),
            (PreGameScreen.ProfileEdit, Targets.ProfileSave),
            (PreGameScreen.ProfileEdit, Targets.ProfileEditCancel), // T111f5d2z1: «Отмена» редактора
            (PreGameScreen.Profile, Targets.ProfileSelectPrefix),
            (PreGameScreen.SceneCheck, Targets.SceneCheckSkipped),
        };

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

        /// <summary>(1) Каждая из 9 клеток-мостов пути: Bridge стоит, вариант один и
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

        /// <summary>(4) Старые мосты: на состояниях с пустым шагом все 9 строк с именем
        /// действия Legacy… несут Bridge, других таких строк нет; на шагах лежат копии
        /// строк экрана (T111f4a), кроме шагов Camera (T111f4c: объявлены семейством без
        /// Legacy); строки настройки сцены сняты (T111f4d, часть a), строка
        /// LegacyTutorialShake снята (T111f4f).</summary>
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

            Assert.Equal(9, legacyRows);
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

        /// <summary>(6) Помеченных строк ровно 18 на состояниях с пустым шагом: 9 мостов
        /// пути и 9 старых мостов Legacy… (T111f4c: у экрана Camera сняты две строки
        /// LegacyCameraRowBack; T111f4d, часть a: сняты мост SceneSetupFinish и две строки
        /// настройки; T111f4f: сняты клетка Tutorial.Skip строки экрана обучения и строка
        /// LegacyTutorialShake; T111f4h: сняты четыре моста записей); на шагах копии строк
        /// экрана и строки шагов семейств (T111f4a, T111f4c), помеченных строк шагов нет.</summary>
        [Fact]
        public void WholeTable_MarkedRows_Are18()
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

            Assert.Equal(PathBridges.Length + 9, marked);
        }
    }
}
