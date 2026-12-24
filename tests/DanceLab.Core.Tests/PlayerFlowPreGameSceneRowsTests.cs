// T111f5d2a2: тесты ядра — строки Press семейства Scene: у каждой цели есть клетка
// на ожидаемом экране с именем действия, равным ключу цели; новых целей Press по
// именам 18 (SceneSetup.Requested повторён на трёх экранах); таблица сливается с
// строками экранов без ошибки повтора ключа; строители ступени диагонали строят
// цель из приставки с двоеточием и отвергают пустой аргумент и аргумент
// с двоеточием (ArgumentException).

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f5d2a2): строки Press семейства Scene.</summary>
    public class PlayerFlowPreGameSceneRowsTests
    {
        private static readonly FlowState Menu = FlowState.PreGame(PreGameScreen.Menu);
        private static readonly FlowState SceneCheck = FlowState.PreGame(PreGameScreen.SceneCheck);
        private static readonly FlowState SceneParams = FlowState.PreGame(PreGameScreen.SceneParams);
        private static readonly FlowState SceneSetup = FlowState.PreGame(PreGameScreen.SceneSetup);

        /// <summary>Ожидаемые клетки: экран кнопки, цель, экран после действия
        /// (мост — тот же экран).</summary>
        private static (FlowState Screen, string Target, FlowState To)[] ExpectedCells()
        {
            return new (FlowState, string, FlowState)[]
            {
                (Menu, Targets.SceneParamsOpen, SceneParams),
                (Menu, Targets.SceneSetupRequested, SceneSetup),
                (Menu, Targets.Scene3dOpen, FlowState.PreGame(PreGameScreen.Scene3d)),
                (SceneCheck, Targets.SceneCheckSkipped, SceneCheck),
                (SceneCheck, Targets.SceneSetupRequested, SceneSetup),
                (SceneParams, Targets.SceneParamsDiagonalStepPrefix, SceneParams),
                (SceneParams, Targets.SceneParamsHeight, SceneParams),
                (SceneParams, Targets.SceneParamsSave, SceneParams),
                (SceneParams, Targets.SceneSetupRequested, SceneSetup),
                (SceneParams, Targets.SceneParamsHeightDown, SceneParams),
                (SceneParams, Targets.SceneParamsHeightUp, SceneParams),
                (SceneParams, Targets.SceneParamsHeightBySensor, SceneParams),
                (SceneParams, Targets.SceneParamsDiagonalMode, SceneParams),
                (SceneSetup, Targets.SceneSetupDiagonalStepPrefix, SceneSetup),
                (SceneSetup, Targets.SceneSetupNext, SceneSetup),
                (SceneSetup, Targets.SceneSetupReady, SceneSetup),
                (SceneSetup, Targets.SceneSetupRetry, SceneSetup),
                (SceneSetup, Targets.SceneSetupRestart, SceneSetup),
                (SceneSetup, Targets.SceneSetupKeep, SceneSetup),
                (SceneSetup, Targets.SceneSetupFinish, SceneSetup),
            };
        }

        /// <summary>(1) Таблица строится: у каждой цели есть клетка на ожидаемом
        /// экране, экран после действия ожидаемый, условие нет.</summary>
        [Fact]
        public void SceneRows_HasCellOnExpectedScreen_ForEveryTarget()
        {
            var rows = PlayerFlow.PreGameSceneRows();

            foreach (var (screen, target, to) in ExpectedCells())
            {
                var key = new FlowKey(CommandKind.Press, target);
                Assert.True(rows[screen].ContainsKey(key), target);
                var edge = Assert.Single(rows[screen][key]);
                Assert.Equal(to, edge.To);
                Assert.Equal(target, edge.Action);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(2) Число целей семейства по именам: 18 (SceneSetup.Requested
        /// повторён на трёх экранах, остальные без повторов).</summary>
        [Fact]
        public void SceneRows_UniqueTargets_CountedByNames()
        {
            var rows = PlayerFlow.PreGameSceneRows();
            var names = new HashSet<string>();
            foreach (var row in rows.Values)
            {
                foreach (var key in row.Keys)
                {
                    names.Add(key.TargetId!);
                }
            }

            Assert.Equal(18, names.Count);
        }

        /// <summary>(3) Клетки по экранам: Menu 3, SceneCheck 2, SceneParams 8,
        /// SceneSetup 7; всего 20.</summary>
        [Fact]
        public void SceneRows_CellCounts_PerScreen()
        {
            var rows = PlayerFlow.PreGameSceneRows();

            Assert.Equal(3, rows[Menu].Count);
            Assert.Equal(2, rows[SceneCheck].Count);
            Assert.Equal(8, rows[SceneParams].Count);
            Assert.Equal(7, rows[SceneSetup].Count);
            Assert.Equal(20, ExpectedCells().Length);
        }

        /// <summary>(4) Полная таблица сливается без ошибки повтора ключа: у меню
        /// есть строка с целью «Параметры сцены», у настройки 7 целей Press рядом
        /// с Confirm, Cancel и Back; 10 стало 11 с слиянием пяти семейств: на всех
        /// экранах до игры появилась клетка Profile.Open (T111f5d2a2-profiles).</summary>
        [Fact]
        public void Table_MergesSceneRows_WithoutDuplicateKeys()
        {
            var menuParamsKey = new FlowKey(CommandKind.Press, Targets.SceneParamsOpen);
            Assert.True(PlayerFlow.Table[Menu].ContainsKey(menuParamsKey));

            var setupRow = PlayerFlow.Table[SceneSetup];
            Assert.Equal(11, setupRow.Count); // было 10: +1 ключ Profile.Open на всех экранах до игры (T111f5d2a2)
            Assert.True(setupRow.ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneSetupFinish)));
            Assert.True(setupRow.ContainsKey(new FlowKey(CommandKind.Confirm, null)));
            Assert.True(setupRow.ContainsKey(new FlowKey(CommandKind.Back, null)));
        }

        /// <summary>(5) Строители ступени диагонали строят цель из приставки,
        /// ключ строки кончается двоеточием.</summary>
        [Fact]
        public void DiagonalStep_BuildsTarget_FromPrefixWithColon()
        {
            Assert.EndsWith(":", Targets.SceneParamsDiagonalStepPrefix, StringComparison.Ordinal);
            Assert.EndsWith(":", Targets.SceneSetupDiagonalStepPrefix, StringComparison.Ordinal);
            Assert.Equal("SceneParams.DiagonalStep:65", Targets.SceneParamsDiagonalStep("65"));
            Assert.Equal("SceneSetup.DiagonalStep:43", Targets.SceneSetupDiagonalStep("43"));
        }

        /// <summary>(6) Строители ступени диагонали отвергают пустой аргумент
        /// и аргумент с двоеточием (ArgumentException).</summary>
        [Fact]
        public void DiagonalStep_RejectsEmptyAndColonArguments()
        {
            Assert.Throws<ArgumentException>(() => Targets.SceneParamsDiagonalStep(""));
            Assert.Throws<ArgumentException>(() => Targets.SceneParamsDiagonalStep("4:3"));
            Assert.Throws<ArgumentException>(() => Targets.SceneSetupDiagonalStep(null!));
            Assert.Throws<ArgumentException>(() => Targets.SceneSetupDiagonalStep("a:b"));
        }
    }
}
