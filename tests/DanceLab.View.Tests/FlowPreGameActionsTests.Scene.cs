// T111f4b4: факты семейства Scene частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
        [Fact]
        public void RegisterScene_RegistersFamilyActions()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.SceneCheckSkipped,
                Targets.SceneCheckPointTaken, Targets.SceneCheckPassed, Targets.SceneCheckFailed, // T111f4, часть e: события точки и итоги
                Targets.SceneParamsOpen, Targets.SceneParamsSave,
                Targets.SceneParamsHeight, Targets.SceneParamsDiagonalStepPrefix, Targets.SceneSetupRequested,
                Targets.Scene3dOpen, Targets.SceneSetupNext, Targets.SceneSetupPoints, // T111f4d: действие строк шагов Ready и Retry
                Targets.SceneSetupRestart, Targets.SceneSetupKeep, Targets.SceneSetupFinish,
                Targets.SceneSetupDiagonalStepPrefix, Targets.SceneSetupRetry,
                Targets.SceneSetupPlace, Targets.SceneSetupDone, Targets.SceneSetupRoundPause,
                Targets.SceneSetupAccuracyLow); // T111f4d, часть b2: условия исходов
            Assert.False(actions.IsRegistered(Targets.SceneSetupReady), "снято (T111f4d): строка Ready зовёт SceneSetup.Points");
            // T111f4d, часть b2: SceneSetupRetry стал целью условия исхода (в перечне выше).
        }

        /// <summary>T111f4 (часть e): действия события точки и итогов зовут узла.</summary>
        [Fact]
        public void SceneCheckStepActions_CallNode()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.SceneCheckPointTaken);
            Execute(actions, Targets.SceneCheckPassed);
            Execute(actions, Targets.SceneCheckFailed);
            AssertCalls(node, "TakeSceneCheckPoint", "FinishPassed", "FinishFailed");
        }

        [Fact]
        public void SceneBuilders_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.SceneParamsDiagonalStep("2.5"));
            Execute(actions, Targets.SceneSetupDiagonalStep("3.5"));
            Execute(actions, Targets.SceneCheckSkipped); // константа семейства
            AssertCalls(node, "SelectSceneParamsDiagonal:2.5", "SelectSceneSetupDiagonal:3.5", "SkipSceneCheck");
        }
    }
}
