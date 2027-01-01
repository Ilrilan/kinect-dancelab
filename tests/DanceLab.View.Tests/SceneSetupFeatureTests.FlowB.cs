// T112s-b12-b: проверка мест 22, 25, 26, 27, 28, 29, 31 (события часов и решателя) через
// поток: настоящая таблица PlayerFlow.Table, настоящий реестр действий и условий, FlowMachine
// подбирает строку, узел SceneSetupFlowNode (SceneSetupFeatureTests.Flow.cs) зовёт фичу на
// записывающих заглушках, окно не создаётся. После события (Elapsed или SceneSolved) стадия
// host и шаг вида равны To строки таблицы; имя шага тест читает из таблицы, литералов нет.

using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneSetupFeatureTests
    {
        /// <summary>Второй круг (место 25, тело места 22): Elapsed на Points при конце паузы
        /// ведёт на Place центра, стадия и шаг вида равны To строки (T111f4d b1, T112s-b12-b).</summary>
        [Fact]
        public void Flow_ElapsedOnPointsStartsSecondRound()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupPauseUntil = 2.0;
            host.SceneSetupClock = 2.0;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.PointsTo()));

            var to = Send(machine, actions, guards, node, new FlowCommand(CommandKind.Elapsed, null, FlowSource.Program));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupPlace.Center, host.SceneSetupPlace);
            Assert.Equal(2, host.SceneSetupRound);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>«Сохранить как есть» (место 26): Cancel на AccuracyLow пишет сцену и ведёт
        /// на Done, стадия и шаг вида равны To строки (S113, T110s2, T112s-b12-b).</summary>
        [Fact]
        public void Flow_CancelOnAccuracyLowKeepsScene()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = new ScreenPlane(new Vec3(0.0, 1.1, -2.0), 180.0, 0.0, 1.8, 1.0);
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.AccuracyLowTo()));

            var to = Send(machine, actions, guards, node, new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(1, sceneCheck.SaveSceneCalls);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>Повтор показов (место 27): SceneSolved с исходом Retry ведёт на Retry
        /// (T111f4d b2, T112s-b12-b).</summary>
        [Fact]
        public void Flow_SolvedGoesRetry()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.PointsTo()));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.SceneSolved, SceneSetupFeature.SolvedRetry, FlowSource.Program));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>Следующее место (место 28, тело места 22): SceneSolved с исходом Place
        /// ведёт на Place левого места (T111f4d b2, T112s-b12-b).</summary>
        [Fact]
        public void Flow_SolvedGoesNextPlace()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupPlace = SceneSetupPlace.Center;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.PointsTo()));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.SceneSolved, SceneSetupFeature.SolvedPlace, FlowSource.Program));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupPlace.Left, host.SceneSetupPlace);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>Итог после сохранения (место 29): SceneSolved с исходом Saved ведёт на
        /// Done (T111f4d b2, T112s-b12-b).</summary>
        [Fact]
        public void Flow_SolvedSavedGoesDone()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupLastMeanM = 0.03;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.PointsTo()));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.SceneSolved, SceneSetupFeature.SolvedSaved, FlowSource.Program));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }

        /// <summary>«Точность низка» (место 31): SceneSolved с исходом AccuracyLow ведёт на
        /// AccuracyLow, задержка кива встаёт от открытия шага (T111f4d b2, T112s-b12-b).</summary>
        [Fact]
        public void Flow_SolvedAccuracyLowOpensStep()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupClock = 7.0;
            var (machine, actions, guards, node) = Wire(this, SceneSetupFlowSteps.Setup(SceneSetupFlowSteps.PointsTo()));

            var to = Send(machine, actions, guards, node,
                new FlowCommand(CommandKind.SceneSolved, SceneSetupFeature.SolvedAccuracyLow, FlowSource.Program));

            Assert.Equal(to, node.TargetSteps[0]);
            Assert.Equal(7.0, host.SceneSetupAccuracyLowOpenedAt);
            Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);
        }
    }
}
