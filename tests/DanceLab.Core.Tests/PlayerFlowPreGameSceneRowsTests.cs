// T111f5d2a2: тесты ядра — строки Press семейства Scene: у каждой цели есть клетка
// на ожидаемом экране или шаге; целей Press по именам 18 (SceneSetup.Requested повторён
// на трёх экранах и шаге NoScene, SceneParams.Save на двух шагах); T111f4d, часть a:
// клетки кнопок шагов настройки ушли из строки экрана на свои шаги, клетки
// SceneSetup.Requested целятся в шаг Diagonal; T111f4c: клетки полосы «Параметров сцены»
// ушли из строки экрана SceneParams на свои шаги (NoScene, Diagonal, Height), клетка
// входа Menu двухвариантная — проверяется в PlayerFlowPreGameSceneParamsStepRowsTests;
// таблица сливается со строками экранов без ошибки повтора ключа; строители ступени
// диагонали строят цель из приставки с двоеточием и отвергают пустой аргумент и аргумент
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

        /// <summary>Шаг настройки сцены по имени.</summary>
        private static FlowState SetupStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, step);
        }

        /// <summary>Шаг «Параметров сцены» по имени (T111f4c).</summary>
        private static FlowState ParamsStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneParams, step);
        }

        /// <summary>Ожидаемые одновариантные клетки Press: экран или шаг кнопки, цель,
        /// состояние после действия, имя действия (T111f4d: у «Готов» и «Повторить показ»
        /// действие — SceneSetup.Points, у SceneSetup.Requested цель-состояние — шаг
        /// Diagonal; T111f4c: клетки полосы «Параметров сцены» на своих шагах).</summary>
        private static (FlowState Screen, string Target, FlowState To, string Action)[] ExpectedCells()
        {
            return new (FlowState, string, FlowState, string)[]
            {
                // (Menu, SceneParamsOpen) не в перечне: клетка двухвариантная (T111f4c),
                // проверяется в PlayerFlowPreGameSceneParamsStepRowsTests.
                (Menu, Targets.SceneSetupRequested, SetupStep("Diagonal"), Targets.SceneSetupRequested),
                (Menu, Targets.Scene3dOpen, FlowState.PreGame(PreGameScreen.Scene3d), Targets.Scene3dOpen),
                (SceneCheck, Targets.SceneCheckSkipped, Menu, Targets.SceneCheckSkipped), // T111f4 (часть e): обычная клетка Press, мост снят
                (ParamsStep("NoScene"), Targets.SceneSetupRequested, SetupStep("Diagonal"), Targets.SceneSetupRequested),
                (ParamsStep("Diagonal"), Targets.SceneParamsHeight, ParamsStep("Height"), Targets.SceneParamsHeight),
                (ParamsStep("Diagonal"), Targets.SceneParamsDiagonalStepPrefix, ParamsStep("Diagonal"), Targets.SceneParamsDiagonalStepPrefix),
                (ParamsStep("Diagonal"), Targets.SceneParamsSave, ParamsStep("Diagonal"), Targets.SceneParamsSave),
                (ParamsStep("Height"), Targets.SceneParamsDiagonalMode, ParamsStep("Diagonal"), Targets.SceneParamsDiagonalMode),
                (ParamsStep("Height"), Targets.SceneParamsHeightDown, ParamsStep("Height"), Targets.SceneParamsHeightDown),
                (ParamsStep("Height"), Targets.SceneParamsHeightUp, ParamsStep("Height"), Targets.SceneParamsHeightUp),
                (ParamsStep("Height"), Targets.SceneParamsHeightBySensor, ParamsStep("Height"), Targets.SceneParamsHeightBySensor),
                (ParamsStep("Height"), Targets.SceneParamsSave, ParamsStep("Height"), Targets.SceneParamsSave),
                (SetupStep("Diagonal"), Targets.SceneSetupDiagonalStepPrefix, SetupStep("Diagonal"), Targets.SceneSetupDiagonalStepPrefix),
                (SetupStep("Diagonal"), Targets.SceneSetupNext, SetupStep("Ready"), Targets.SceneSetupNext),
                (SetupStep("Ready"), Targets.SceneSetupReady, SetupStep("Points"), Targets.SceneSetupPoints),
                (SetupStep("Retry"), Targets.SceneSetupRetry, SetupStep("Points"), Targets.SceneSetupPoints),
                (SetupStep("AccuracyLow"), Targets.SceneSetupRestart, SetupStep("Ready"), Targets.SceneSetupRestart),
                (SetupStep("AccuracyLow"), Targets.SceneSetupKeep, SetupStep("Done"), Targets.SceneSetupKeep),
                (SetupStep("Done"), Targets.SceneSetupFinish, Menu, Targets.SceneSetupFinish),
            };
        }

        /// <summary>(1) Таблица строится: у каждой цели есть клетка на ожидаемом
        /// экране или шаге, состояние после действия ожидаемое, действие ожидаемое,
        /// условие нет.</summary>
        [Fact]
        public void SceneRows_HasCellOnExpectedScreen_ForEveryTarget()
        {
            var rows = PlayerFlow.PreGameSceneRows();

            foreach (var (screen, target, to, action) in ExpectedCells())
            {
                var key = new FlowKey(CommandKind.Press, target);
                Assert.True(rows[screen].ContainsKey(key), target);
                var edge = Assert.Single(rows[screen][key]);
                Assert.Equal(to, edge.To);
                Assert.Equal(action, edge.Action);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(2) Число целей Press семейства по именам: 18 (SceneSetup.Requested
        /// повторён на Menu, шагах NoScreen и Failed быстрой проверки и шаге NoScene
        /// параметров, SceneParams.Save на двух шагах); T111f4d и T111f4 (часть e) не
        /// меняют перечень: ключи кнопок шагов называются теми же целями; клетки Confirm
        /// и Cancel шагов и клетки событий цели в ключе не несут и в перечень не входят.</summary>
        [Fact]
        public void SceneRows_UniqueTargets_CountedByNames()
        {
            var rows = PlayerFlow.PreGameSceneRows();
            var names = new HashSet<string>();
            foreach (var row in rows.Values)
            {
                foreach (var key in row.Keys)
                {
                    if (key.Kind == CommandKind.Press)
                    {
                        names.Add(key.TargetId!);
                    }
                }
            }

            Assert.Equal(18, names.Count);
        }

        /// <summary>(3) Клетки по экранам и шагам: Menu 3 (вход «Параметров сцены»
        /// двухвариантный, T111f4c), SceneCheck 1 (T111f4, часть e: «Позже» — обычная
        /// клетка Press в меню, SceneSetup.Requested ушла на шаги NoScreen и Failed),
        /// строк экрана SceneParams и SceneSetup у семейства нет (T111f4d, T111f4c:
        /// кнопки объявлены на своих шагах); строки шагов быстрой проверки: NoScreen 3,
        /// Point1 1, Point2 1, Point3 1 (клетка двухвариантная, T111f4, часть e),
        /// Failed 3, Done 1; строки шагов «Параметров сцены»: NoScene 2, Diagonal 3,
        /// Height 5; строки шагов SceneSetup: Diagonal 3, Place 1, Points 2 (Elapsed и
        /// клетка SceneSolved, T111f4d, часть b2), Ready 2, Retry 2, AccuracyLow 4,
        /// Done 3; одновариантных Press-клеток в перечне 19.</summary>
        [Fact]
        public void SceneRows_CellCounts_PerScreen()
        {
            var rows = PlayerFlow.PreGameSceneRows();

            Assert.Equal(3, rows[Menu].Count);
            Assert.Single(rows[SceneCheck]); // «Позже» (T111f4, часть e)
            Assert.False(rows.ContainsKey(SceneParams));
            Assert.Equal(3, rows[CheckStep("NoScreen")].Count);
            Assert.Single(rows[CheckStep("Point1")]);
            Assert.Single(rows[CheckStep("Point2")]);
            Assert.Single(rows[CheckStep("Point3")]); // клетка события точки двухвариантная
            Assert.Equal(3, rows[CheckStep("Failed")].Count);
            Assert.Single(rows[CheckStep("Done")]);
            Assert.Equal(2, rows[ParamsStep("NoScene")].Count);
            Assert.Equal(3, rows[ParamsStep("Diagonal")].Count);
            Assert.Equal(5, rows[ParamsStep("Height")].Count);
            Assert.False(rows.ContainsKey(SceneSetup));
            Assert.Equal(3, rows[SetupStep("Diagonal")].Count);
            Assert.Single(rows[SetupStep("Place")]); // строка часов Elapsed (T111f4d, часть b1)
            Assert.Equal(2, rows[SetupStep("Points")].Count); // Elapsed и SceneSolved (T111f4d, часть b2)
            Assert.Equal(2, rows[SetupStep("Ready")].Count);
            Assert.Equal(2, rows[SetupStep("Retry")].Count);
            Assert.Equal(4, rows[SetupStep("AccuracyLow")].Count);
            Assert.Equal(3, rows[SetupStep("Done")].Count);
            Assert.Equal(19, ExpectedCells().Length);
        }

        /// <summary>Шаг быстрой проверки по имени (T111f4, часть e).</summary>
        private static FlowState CheckStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneCheck, step);
        }

        /// <summary>(4) Полная таблица сливается без ошибки повтора ключа: у меню
        /// есть строка с целью «Параметры сцены», строка экрана настройки — только
        /// Back (T111f4d: Confirm и Cancel сняты, кнопки шагов на своих шагах).</summary>
        [Fact]
        public void Table_MergesSceneRows_WithoutDuplicateKeys()
        {
            var menuParamsKey = new FlowKey(CommandKind.Press, Targets.SceneParamsOpen);
            Assert.True(PlayerFlow.Table[Menu].ContainsKey(menuParamsKey));

            var setupRow = PlayerFlow.Table[SceneSetup];
            Assert.Equal(2, setupRow.Count); // было 11: без Confirm, Cancel и семи Press-клеток шагов (T111f4d, часть a); Back и общий Profile.Open остались
            Assert.True(setupRow.ContainsKey(new FlowKey(CommandKind.Back, null)));
            Assert.True(PlayerFlow.Table[SetupStep("Diagonal")].ContainsKey(new FlowKey(CommandKind.Press, Targets.SceneSetupDiagonalStepPrefix)));
            Assert.True(PlayerFlow.Table[SetupStep("Diagonal")].ContainsKey(new FlowKey(CommandKind.Confirm, null)));
            Assert.True(PlayerFlow.Table[SetupStep("AccuracyLow")].ContainsKey(new FlowKey(CommandKind.Cancel, null)));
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
