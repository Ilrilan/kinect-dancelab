// T111f8sl29: тесты сущности итога быстрой проверки сцены (SceneCheckFinish): условие
// пройдена, итог с записью в сцену и сроком автоухода, обёртки Passed/Failed. Запись сцены
// проверяется через заглушку ISceneCheckActions, окно и сенсор не нужны.

using DanceLab.Capture;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка поверхности фичи: счёт записей сцены (T111f8sl29).</summary>
    internal sealed class RecordingSceneCheckActions : ISceneCheckActions
    {
        public int SaveSceneCalls;

        public void SaveScene() => SaveSceneCalls++;
        public bool SceneCheckActive { get => false; set { } }
        public double SceneCheckDoneUntil { get => -1.0; set { } }
        public void OpenSceneCheckAfterLogin()
        {
        }

        public void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
        }
    }

    /// <summary>Тесты SceneCheckFinish (T111f8sl29): итог проверки на заглушках окна, вида
    /// и поверхности фичи; состояние — отдельная сущность SceneCheckState.</summary>
    public class SceneCheckFinishTests
    {
        /// <summary>Заглушки и сущность итога в одном сборе (T111f8sl29).</summary>
        private static (SceneCheckFinish Finish, SceneCheckState State, StubSceneCheckView View, StubSceneCheckHost Host, RecordingSceneCheckActions Actions) MakeFinish()
        {
            var host = new StubSceneCheckHost();
            var view = new StubSceneCheckView();
            var state = new SceneCheckState();
            var actions = new RecordingSceneCheckActions();
            var finish = new SceneCheckFinish(host, actions, view, state, null);
            return (finish, state, view, host, actions);
        }

        /// <summary>Факт: итог «сцена верна» пишет проверку в сцену (0,03 метра), ставит срок
        /// итога и зовёт запись файла; проверка выключена, признак «выше допуска» сброшен
        /// (S114, T110s3).</summary>
        [Fact]
        public void FinishSceneCheck_Passed_WritesCheck_SchedulesIdleExit()
        {
            var (finish, state, view, host, actions) = MakeFinish();
            state.sceneCheckActive = true;
            state.sceneCheckErrors[0] = 0.02;
            state.sceneCheckErrors[1] = 0.04;
            state.sceneCheckErrors[2] = 0.03;
            finish.FinishSceneCheck(true);
            Assert.False(state.sceneCheckActive);
            Assert.False(state.sceneCheckFailed);
            Assert.Equal(1, host.SceneWrites);
            Assert.Equal(0.03, host.SceneValue.CheckErrorM, 9);
            Assert.Equal(3.0, state.sceneCheckDoneUntil, 9); // часы 0 + SceneCheckDoneSec 3.0
            Assert.Equal(1, actions.SaveSceneCalls);
            Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("сцена верна"));
        }

        /// <summary>Факт: итог «точность ниже допуска» ставит признак «выше допуска» и
        /// предложение настройки; запись проверки в сцену не делается (S114, T110s3).</summary>
        [Fact]
        public void FinishSceneCheck_Failed_MarksOverTolerance_NoSceneWrite()
        {
            var (finish, state, view, host, actions) = MakeFinish();
            state.sceneCheckActive = true;
            state.sceneCheckErrors[0] = 0.30;
            state.sceneCheckErrors[1] = 0.30;
            state.sceneCheckErrors[2] = 0.30;
            finish.FinishSceneCheck(false);
            Assert.False(state.sceneCheckActive);
            Assert.True(state.sceneCheckFailed);
            Assert.Equal(0, host.SceneWrites);
            Assert.Equal(-1.0, state.sceneCheckDoneUntil, 9);
            Assert.Equal(0, actions.SaveSceneCalls);
            Assert.Contains("SetSceneCheckOverTolerance True", view.Calls);
            Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("точность ниже допуска"));
        }

        /// <summary>Факт: средняя ошибка в допуске — условие строки Point3 даёт «пройдена»
        /// (T111f4, часть e).</summary>
        [Fact]
        public void SceneCheckPassed_True_WithinTolerance()
        {
            var (finish, state, view, host, actions) = MakeFinish();
            state.sceneCheckErrors[0] = 0.02;
            state.sceneCheckErrors[1] = 0.04;
            state.sceneCheckErrors[2] = 0.03;
            Assert.True(finish.SceneCheckPassed());
        }

        /// <summary>Факт: средняя ошибка выше допуска — условие даёт «не пройдена» (T111f4, часть e).</summary>
        [Fact]
        public void SceneCheckPassed_False_AboveTolerance()
        {
            var (finish, state, view, host, actions) = MakeFinish();
            state.sceneCheckErrors[0] = 0.30;
            state.sceneCheckErrors[1] = 0.30;
            state.sceneCheckErrors[2] = 0.30;
            Assert.False(finish.SceneCheckPassed());
        }

        /// <summary>Факт: итог «сцена верна» от строки таблицы — счётчик плюс один и запись
        /// проверки (действие SceneCheck.Passed, T111f4, часть e).</summary>
        [Fact]
        public void FinishPassed_IncrementsIndex_AndFinishes()
        {
            var (finish, state, view, host, actions) = MakeFinish();
            state.sceneCheckActive = true;
            state.sceneCheckIndex = 2;
            state.sceneCheckErrors[0] = 0.01;
            state.sceneCheckErrors[1] = 0.01;
            state.sceneCheckErrors[2] = 0.01;
            finish.FinishPassed();
            Assert.Equal(3, state.sceneCheckIndex);
            Assert.False(state.sceneCheckFailed);
            Assert.Equal(1, host.SceneWrites);
            Assert.Equal(3.0, state.sceneCheckDoneUntil, 9);
        }

        /// <summary>Факт: итог «точность ниже допуска» от строки таблицы — счётчик плюс один
        /// и признак «выше допуска» (действие SceneCheck.Failed, T111f4, часть e).</summary>
        [Fact]
        public void FinishFailed_IncrementsIndex_AndMarksFailure()
        {
            var (finish, state, view, host, actions) = MakeFinish();
            state.sceneCheckActive = true;
            state.sceneCheckIndex = 1;
            state.sceneCheckErrors[0] = 0.40;
            state.sceneCheckErrors[1] = 0.40;
            state.sceneCheckErrors[2] = 0.40;
            finish.FinishFailed();
            Assert.Equal(2, state.sceneCheckIndex);
            Assert.True(state.sceneCheckFailed);
            Assert.Equal(0, host.SceneWrites);
            Assert.Equal(-1.0, state.sceneCheckDoneUntil, 9);
        }
    }
}
