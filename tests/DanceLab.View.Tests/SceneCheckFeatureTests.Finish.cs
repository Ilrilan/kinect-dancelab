// T111f4 (часть e): итог быстрой проверки принимает решение от строки таблицы
// (FinishPassed/FinishFailed), приём точки и автоуход итога идут событиями через
// IPreGameFlow (RecordingPreGameFlow), читатель шага — Step(). Приём показа в тике
// (трекер руки, звук, макет) без окна не проверяется, как записано в шапке
// SceneCheckFeatureTests.Open.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Факт: FinishPassed (итог «сцена верна» от строки Point3) пишет проверку
        /// в сцену, ставит срок итога и даёт шаг Done; счётчик точек плюс один.</summary>
        [Fact]
        public void FinishPassed_WritesCheck_SchedulesMenu_StepDone()
        {
            Run((feature, view, host, flow) =>
            {
                feature.sceneCheckActive = true;
                feature.sceneCheckErrors[0] = 0.02;
                feature.sceneCheckErrors[1] = 0.04;
                feature.sceneCheckErrors[2] = 0.03;
                feature.FinishPassed();
                Assert.False(feature.sceneCheckActive);
                Assert.False(feature.sceneCheckFailed);
                Assert.Equal(1, feature.sceneCheckIndex); // счётчик плюс один
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("сцена верна"));
                Assert.Equal(0.03, host.SceneValue.CheckErrorM, 9);
                Assert.Equal(3.0, feature.sceneCheckDoneUntil, 9); // часы 0 + SceneCheckDoneSec 3.0
                Assert.Equal("Done", feature.Step());
                Assert.Empty(flow.Events); // итог подаёт строка таблицы, фича событие не дублирует
            });
        }

        /// <summary>Факт: FinishFailed (итог «точность ниже допуска») ставит признак
        /// «выше допуска» и даёт шаг Failed; запись проверки в сцену не делается.</summary>
        [Fact]
        public void FinishFailed_MarksOverTolerance_StepFailed()
        {
            Run((feature, view, host, flow) =>
            {
                host.SceneValue = SceneCheckFeature.DemoSceneParams(); // проверка шла по записанному экрану
                feature.sceneCheckActive = true;
                feature.sceneCheckErrors[0] = 0.30;
                feature.sceneCheckErrors[1] = 0.30;
                feature.sceneCheckErrors[2] = 0.30;
                feature.FinishFailed();
                Assert.False(feature.sceneCheckActive);
                Assert.True(feature.sceneCheckFailed);
                Assert.Equal(1, feature.sceneCheckIndex); // счётчик плюс один
                Assert.Contains(view.Calls, c => c == "SetSceneCheckOverTolerance True");
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("точность ниже допуска"));
                Assert.Equal(0, host.SceneWrites); // сцена не изменилась
                Assert.Equal(-1.0, feature.sceneCheckDoneUntil); // автоуход не назначен
                Assert.Equal("Failed", feature.Step());
                Assert.Empty(flow.Events);
            });
        }

        /// <summary>Факт: по истечении срока итога тик подаёт Elapsed в раковину и не
        /// показывает меню сам; срок сбрасывается.</summary>
        [Fact]
        public void DoneTimeout_TickEmitsElapsed_DoesNotShowMenu()
        {
            Run((feature, view, host, flow) =>
            {
                feature.sceneCheckDoneUntil = 0.5;
                feature.StepSceneCheck(0.5);
                Assert.Equal(new[] { (CommandKind.Elapsed, (string?)null) }, flow.Events.ToArray());
                Assert.DoesNotContain(view.Calls, c => c == "Show Menu");
                Assert.Equal(-1.0, feature.sceneCheckDoneUntil); // срок сброшен
            });
        }

        /// <summary>Факт: PointTaken меняет счётчик и обновляет экран; тик счётчик не
        /// меняет (приём точки до события без окна не доводится, шапка Open.cs).</summary>
        [Fact]
        public void PointTaken_IncrementsCounter_UpdatesUi()
        {
            Run((feature, view, host, flow) =>
            {
                feature.sceneCheckActive = true;
                feature.PointTaken();
                Assert.Equal(1, feature.sceneCheckIndex);
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheckPoint 0.75 0.25")); // вторая точка
                Assert.Contains(view.Calls, c => c == "SetSceneCheck 2 3 ");
                Assert.Empty(flow.Events);
            });
        }

        /// <summary>Факт: SceneCheckPassed читает среднюю ошибку против допуска.</summary>
        [Fact]
        public void SceneCheckPassed_ReadsMeanAgainstTolerance()
        {
            Run((feature, view, host, flow) =>
            {
                feature.sceneCheckErrors[0] = 0.02;
                feature.sceneCheckErrors[1] = 0.04;
                feature.sceneCheckErrors[2] = 0.03;
                Assert.True(feature.SceneCheckPassed());
                feature.sceneCheckErrors[0] = 0.30;
                Assert.False(feature.SceneCheckPassed());
            });
        }

        /// <summary>Факт: Step даёт NoScreen без экрана сцены, Failed при признаке
        /// «выше допуска», Point1-3 по номеру точки, Done по сроку итога.</summary>
        [Fact]
        public void Step_ReturnsReaderStates()
        {
            Run((feature, view, host, flow) =>
            {
                host.SceneValue = SceneSettings.Empty; // Screen == null
                Assert.Equal("NoScreen", feature.Step());
                host.SceneValue = SceneCheckFeature.DemoSceneParams(); // экран записан
                feature.sceneCheckFailed = true;
                Assert.Equal("Failed", feature.Step());
                feature.sceneCheckFailed = false;
                Assert.Equal("Point1", feature.Step());
                feature.sceneCheckIndex = 1;
                Assert.Equal("Point2", feature.Step());
                feature.sceneCheckIndex = 2;
                Assert.Equal("Point3", feature.Step());
                feature.sceneCheckDoneUntil = 1.0;
                Assert.Equal("Done", feature.Step());
                Assert.Empty(flow.Events);
            });
        }
    }
}
