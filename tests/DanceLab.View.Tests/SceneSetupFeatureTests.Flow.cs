// T112s-b12-a: проверка мест 16-21 смены шага настройки сцены через поток: настоящая
// таблица PlayerFlow.Table, настоящий реестр действий (RegisterSceneFlowActions) и
// условий (RegisterSceneFlowGuards), FlowMachine подбирает строку, узел зовёт фичу на
// записывающих заглушках, окно не создаётся. После команды стадия host и шаг вида равны
// To строки таблицы; имя шага тест читает из таблицы, литералов шага нет. Здесь же
// помощники имён шагов (их берут и прямые тесты) и страж имён: PreGameSteps.SceneSetupSteps,
// SceneSetupStep и SceneSetupStage совпадают попарно и по порядку.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Имена шагов настройки сцены из таблицы потока (T112s-b12-a): каждый
    /// следующий читается по цепочке рёбер таблицы, от входа в меню до «Точность низка».</summary>
    internal static class SceneSetupFlowSteps
    {
        internal static FlowState Setup(string step) => FlowState.PreGame(PreGameScreen.SceneSetup, step);

        /// <summary>To клетки через единую продуктовую функцию цели перехода (T112s-b12-a,
        /// по ревью): копии пути поиска «строка, клетка, вариант» в тестах нет.</summary>
        internal static string To(FlowState from, FlowKey key) => FlowEdgeTarget.StepOf(from, key);

        /// <summary>To варианта клетки с условием guard: та же продуктовая функция ядра,
        /// что зовут обёртки окна (T112s-b12-b, по ревью).</summary>
        internal static string GuardedTo(FlowState from, FlowKey key, string guard) =>
            FlowEdgeTarget.StepOf(from, key, guard);

        /// <summary>Вход в настройку: To клетки Press SceneSetup.Requested в меню (Diagonal).</summary>
        internal static string EntryTo() => To(FlowState.PreGame(PreGameScreen.Menu), new FlowKey(CommandKind.Press, Targets.SceneSetupRequested));

        /// <summary>«Дальше ›» диагонали: To клетки Confirm строки Diagonal (Ready).</summary>
        internal static string NextTo() => To(Setup(EntryTo()), new FlowKey(CommandKind.Confirm, null));

        /// <summary>«Готов» готовности: To клетки Confirm строки Ready (Points).</summary>
        internal static string PointsTo() => To(Setup(NextTo()), new FlowKey(CommandKind.Confirm, null));

        /// <summary>Шаг Retry: To строки SceneSolved с условием SceneSolvedRetry.</summary>
        internal static string RetryTo() => GuardedTo(Setup(PointsTo()), new FlowKey(CommandKind.SceneSolved, null), PreGameGuards.SceneSolvedRetry);

        /// <summary>Шаг Place: To строки SceneSolved с условием SceneSolvedPlace.</summary>
        internal static string PlaceTo() => GuardedTo(Setup(PointsTo()), new FlowKey(CommandKind.SceneSolved, null), PreGameGuards.SceneSolvedPlace);

        /// <summary>Второй круг: To строки Elapsed шага Points с условием SceneSetupPauseOver (Place).</summary>
        internal static string SecondRoundTo() => GuardedTo(Setup(PointsTo()), new FlowKey(CommandKind.Elapsed, null), PreGameGuards.SceneSetupPauseOver);

        /// <summary>Итог после сохранения: To строки SceneSolved с условием SceneSolvedSaved (Done).</summary>
        internal static string SolvedDoneTo() => GuardedTo(Setup(PointsTo()), new FlowKey(CommandKind.SceneSolved, null), PreGameGuards.SceneSolvedSaved);

        /// <summary>Шаг AccuracyLow: To строки SceneSolved с условием SceneSolvedAccuracyLow.</summary>
        internal static string AccuracyLowTo() => GuardedTo(Setup(PointsTo()), new FlowKey(CommandKind.SceneSolved, null), PreGameGuards.SceneSolvedAccuracyLow);

        /// <summary>«Повторить показ» на Retry: To клетки Press SceneSetup.Retry (Points).</summary>
        internal static string RetryToTarget() => To(Setup(RetryTo()), new FlowKey(CommandKind.Press, Targets.SceneSetupRetry));

        /// <summary>«Повторить настройку» на AccuracyLow: To клетки Press SceneSetup.Restart (Ready).</summary>
        internal static string RestartTo() => To(Setup(AccuracyLowTo()), new FlowKey(CommandKind.Press, Targets.SceneSetupRestart));

        internal static SceneSetupStep StepEnum(string step) => (SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step);
        internal static SceneSetupStage StageEnum(string step) => (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);
    }

    /// <summary>Узел потока для тестов шагов настройки (T112s-b12-a): методы шагов зовут
    /// фичу на заглушках окна и вида и записывают пришедший целевой шаг (T112s-b12-b: и
    /// события часов и решателя), остальные члены ведут к заглушке NodeStub.</summary>
    internal sealed class SceneSetupFlowNode : ISceneFlowNode
    {
        private readonly SceneSetupFeature feature;
        private readonly NodeStub inner = new NodeStub();

        /// <summary>Имена шагов, пришедшие в методы от регистра действий, по порядку.</summary>
        internal readonly List<string> TargetSteps = new List<string>();

        internal SceneSetupFlowNode(SceneSetupFeature feature)
        {
            this.feature = feature;
        }

        void ISceneFlowNode.StartSceneSetup(string step) { TargetSteps.Add(step); feature.StartSceneSetup(step); }
        void ISceneFlowNode.GoSceneSetupNext(string step) { TargetSteps.Add(step); feature.GoSceneSetupNext(step); }
        void ISceneFlowNode.GoSceneSetupReady(string step) { TargetSteps.Add(step); feature.GoSceneSetupReady(step); }
        void ISceneFlowNode.RestartSceneSetupShow(string step) { TargetSteps.Add(step); feature.RestartSceneSetupShow(step); }
        void ISceneFlowNode.RestartSceneSetup(string step) { TargetSteps.Add(step); feature.RestartSceneSetup(step); }
        void ISceneFlowNode.BeginSceneSetupPoints(string step) { TargetSteps.Add(step); feature.BeginSceneSetupPoints(step); }
        void ISceneFlowNode.ShowScreen(PreGameScreen screen) => inner.ShowScreen(screen);
        void ISceneFlowNode.SkipSceneCheck() => inner.SkipSceneCheck();
        void ISceneFlowNode.TakeSceneCheckPoint() => inner.TakeSceneCheckPoint();
        void ISceneFlowNode.FinishPassed() => inner.FinishPassed();
        void ISceneFlowNode.FinishFailed() => inner.FinishFailed();
        void ISceneFlowNode.OpenSceneParams() => inner.OpenSceneParams();
        void ISceneFlowNode.ApplySceneParamsSave() => inner.ApplySceneParamsSave();
        void ISceneFlowNode.ShowSceneParamsHeight() => inner.ShowSceneParamsHeight();
        void ISceneFlowNode.StepSensorHeightDown() => inner.StepSensorHeightDown();
        void ISceneFlowNode.StepSensorHeightUp() => inner.StepSensorHeightUp();
        void ISceneFlowNode.SelectHeightBySensor() => inner.SelectHeightBySensor();
        void ISceneFlowNode.ShowDiagonalBand() => inner.ShowDiagonalBand();
        void ISceneFlowNode.SelectSceneParamsDiagonal(string step) => inner.SelectSceneParamsDiagonal(step);
        void ISceneFlowNode.OpenScene3d() => inner.OpenScene3d();
        void ISceneFlowNode.KeepSceneSetupAsIs(string step) { TargetSteps.Add(step); feature.KeepSceneSetupAsIs(step); }
        void ISceneFlowNode.FinishSceneSetupAtDone() => inner.FinishSceneSetupAtDone();
        void ISceneFlowNode.SelectSceneSetupDiagonal(string step) => inner.SelectSceneSetupDiagonal(step);
        bool ISceneFlowNode.SceneSetupAccuracyLowNodAllowed() => inner.SceneSetupAccuracyLowNodAllowed();
        bool ISceneFlowNode.SceneSetupPauseOver() => feature.SceneSetupPauseOver(); // как у окна: условие строки читает данные фичи (T112s-b12-b)
        void ISceneFlowNode.StartSecondRound(string step) { TargetSteps.Add(step); feature.StartSecondRound(step); }
        void ISceneFlowNode.BeginSceneSetupRetry(string step) { TargetSteps.Add(step); feature.BeginSceneSetupRetry(step); }
        void ISceneFlowNode.BeginNextSceneSetupPlace(string step) { TargetSteps.Add(step); feature.BeginNextSceneSetupPlace(step); }
        void ISceneFlowNode.ShowSceneSetupSolved(string step) { TargetSteps.Add(step); feature.ShowSceneSetupSolved(step); }
        void ISceneFlowNode.StartRoundPause() => inner.StartRoundPause();
        void ISceneFlowNode.BeginSceneSetupAccuracyLow(string step) { TargetSteps.Add(step); feature.BeginSceneSetupAccuracyLow(step); }
    }

    public partial class SceneSetupFeatureTests
    {
        /// <summary>Страж имён (T112s-b12-a): PreGameSteps.SceneSetupSteps, SceneSetupStep
        /// и SceneSetupStage совпадают попарно и по порядку; при расхождении тест падает.</summary>
        [Fact]
        public void SceneSetupStepNames_MatchTableStepsInOrder()
        {
            Assert.Equal(Enum.GetNames(typeof(SceneSetupStep)), Enum.GetNames(typeof(SceneSetupStage)));
            Assert.Equal(PreGameSteps.Of(PreGameScreen.SceneSetup), Enum.GetNames(typeof(SceneSetupStep)));
        }

        /// <summary>Проводок команды через машину, условия и реестр, как делает FlowCoordinator:
        /// Find с условием, Jump(edge.To), Execute(FlowStep); возвращает To применённой строки.</summary>
        private static string Send(FlowMachine machine, FlowActions actions, FlowGuards guards,
            SceneSetupFlowNode node, FlowCommand command)
        {
            var from = machine.State;
            var edge = machine.Find(command, candidate => guards.Pass(
                new FlowStep(from, command, candidate.To, candidate.Action, candidate.Guard)))
                ?? throw new InvalidOperationException("строки таблицы нет для команды " + command.Kind);
            machine.Jump(edge.To);
            actions.Execute(new FlowStep(from, command, edge.To, edge.Action, edge.Guard));
            return edge.To.Step;
        }

        private static (FlowMachine Machine, FlowActions Actions, FlowGuards Guards, SceneSetupFlowNode Node) Wire(
            SceneSetupFeatureTests self, FlowState start)
        {
            var node = new SceneSetupFlowNode(self.feature);
            var actions = new FlowActions();
            var guards = new FlowGuards();
            MainWindow.RegisterSceneFlowActions(actions, node);
            MainWindow.RegisterSceneFlowGuards(guards, node);
            var machine = new FlowMachine(PlayerFlow.Table, start);
            return (machine, actions, guards, node);
        }

        /// <summary>Вход (место 16): Press SceneSetup.Requested в меню ведёт на Diagonal,
        /// стадия и шаг вида равны To строки (S112, T109t2).</summary>
        [Fact]
        public void Flow_EntryPressOpensSetupOnDiagonal()
        {
            var (machine, actions, guards, node) = Wire(this, FlowState.PreGame(PreGameScreen.Menu));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.Press, Targets.SceneSetupRequested, FlowSource.Pointer));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { PreGameScreen.SceneSetup }, view.ShowCalls);
        }

        /// <summary>«Дальше ›» (место 17): Confirm на Diagonal ведёт на Ready (S112).</summary>
        [Fact]
        public void Flow_ConfirmOnDiagonalGoesReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.EntryTo()));

            var to = Send(machine, actions, guards, node, new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>«Готов» (место 18): Confirm на Ready ведёт на Points (S112, T110s2).</summary>
        [Fact]
        public void Flow_ConfirmOnReadyStartsPoints()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.NextTo()));

            var to = Send(machine, actions, guards, node, new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>Начало показов (место 19): Elapsed на Place ведёт на Points (T111f4d, часть b1).</summary>
        [Fact]
        public void Flow_ElapsedOnPlaceStartsPoints()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Place;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.PlaceTo()));

            var to = Send(machine, actions, guards, node, new FlowCommand(CommandKind.Elapsed, null, FlowSource.Program));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>«Повторить показ» (место 20): Press SceneSetup.Retry на Retry ведёт на Points (S113, T110s2).</summary>
        [Fact]
        public void Flow_RetryPressRestartsShow()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Retry;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.RetryTo()));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.Press, Targets.SceneSetupRetry, FlowSource.Pointer));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>«Повторить настройку» (место 21): Press SceneSetup.Restart на AccuracyLow ведёт на Ready (S113, T110s2).</summary>
        [Fact]
        public void Flow_AccuracyLowPressRestartsSetup()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.AccuracyLowTo()));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.Press, Targets.SceneSetupRestart, FlowSource.Pointer));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        // Тесты мест 22, 25, 26, 27, 28, 29, 31 (события часов и решателя) — в
        // SceneSetupFeatureTests.FlowB.cs (T112s-b12-b), файл держат до 200 строк кода.

        /// <summary>Единая функция цели для вызовов без ребра (T112s-b12-a, по ревью): на
        /// всех строках, которыми пользуются обёртки окна (Regression, StartupProfileShots),
        /// результат равен To строки PlayerFlow.Table; клетка с guard первым вариантом берёт
        /// первый без guard и сверяется с таблицей; без без-guard вариантов даёт ошибку.
        /// T112s-b12-b (по ревью): две клетки строки Points, которые читают обёртки окна
        /// прямых вызовов, сверяются через перегрузку с guard.</summary>
        [Fact]
        public void FlowEdgeTarget_MatchesTableToForWrapperRows()
        {
            var entry = FlowEdgeTarget.StepOf(FlowState.PreGame(PreGameScreen.Menu), new FlowKey(CommandKind.Press, Targets.SceneSetupRequested));
            Assert.Equal(PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Menu)][new FlowKey(CommandKind.Press, Targets.SceneSetupRequested)][0].To.Step, entry);

            var next = FlowEdgeTarget.StepOf(SceneSetupFlowSteps.Setup(entry), new FlowKey(CommandKind.Confirm, null));
            Assert.Equal(PlayerFlow.Table[SceneSetupFlowSteps.Setup(entry)][new FlowKey(CommandKind.Confirm, null)][0].To.Step, next);

            var points = FlowEdgeTarget.StepOf(SceneSetupFlowSteps.Setup(next), new FlowKey(CommandKind.Confirm, null));
            Assert.Equal(PlayerFlow.Table[SceneSetupFlowSteps.Setup(next)][new FlowKey(CommandKind.Confirm, null)][0].To.Step, points);

            // двухвариантная клетка входа «Параметров сцены» (T111f4c): первый вариант с guard
            // SceneParamsNoScene не берётся молча, берётся первый без guard и сверяется с таблицей
            var paramsEntry = FlowEdgeTarget.StepOf(FlowState.PreGame(PreGameScreen.Menu), new FlowKey(CommandKind.Press, Targets.SceneParamsOpen));
            Assert.Equal(PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Menu)][new FlowKey(CommandKind.Press, Targets.SceneParamsOpen)][1].To.Step, paramsEntry);

            // две клетки строки Points, которые читают обёртки окна прямых вызовов
            // (T112s-b12-b, по ревью): перегрузка с guard равна To таблицы
            var solvedCell = new FlowKey(CommandKind.SceneSolved, null);
            var placeSolved = FlowEdgeTarget.StepOf(SceneSetupFlowSteps.Setup(points), solvedCell, PreGameGuards.SceneSolvedPlace);
            Assert.Equal(PlayerFlow.Table[SceneSetupFlowSteps.Setup(points)][solvedCell].First(edge => edge.Guard == PreGameGuards.SceneSolvedPlace).To.Step, placeSolved);

            var savedSolved = FlowEdgeTarget.StepOf(SceneSetupFlowSteps.Setup(points), solvedCell, PreGameGuards.SceneSolvedSaved);
            Assert.Equal(PlayerFlow.Table[SceneSetupFlowSteps.Setup(points)][solvedCell].First(edge => edge.Guard == PreGameGuards.SceneSolvedSaved).To.Step, savedSolved);

            Assert.Throws<InvalidOperationException>(() =>
                FlowEdgeTarget.StepOf(SceneSetupFlowSteps.Setup(points), new FlowKey(CommandKind.SceneSolved, null)));
        }
    }
}
