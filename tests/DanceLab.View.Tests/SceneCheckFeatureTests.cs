// T111f5b-SceneCheck: безоконная проверка фичи «быстрая проверка сцены» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки ISceneCheckView и ISceneCheckHost; после вызова метода фичи заглушки записали ожидаемые
// вызовы вида и окна с ожидаемыми аргументами, состояние (поля области живут в фиче) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами (StepSceneCheck —
// трекер руки, часы и звук приёма; SaveScene с непустым путём — запись файла через SceneStore),
// без окна не проверяются. Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF),
// окно не создаётся.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubSceneCheckView : ISceneCheckView
    {
        public List<string> Calls { get; } = new List<string>();
        public PreGameScreen CurrentScreenValue = PreGameScreen.Menu;

        public double? SelectedDiagonalStepValue;
        public double? SelectedSensorHeightStepValue;
        public bool SelectedSensorHeightBySensorValue;

        public PreGameScreen CurrentScreen => CurrentScreenValue;
        public double? SelectedDiagonalStep => SelectedDiagonalStepValue;
        public double? SelectedSensorHeightStep => SelectedSensorHeightStepValue;
        public bool SelectedSensorHeightBySensor => SelectedSensorHeightBySensorValue;

        public void Show(PreGameScreen screen, string? remeasureProfileId = null) => Calls.Add("Show " + screen);
        public void SetSceneCheckNoScreen(bool noScreen = true) => Calls.Add("SetSceneCheckNoScreen " + noScreen);
        public void SetSceneCheckOverTolerance(bool overTolerance = true) => Calls.Add("SetSceneCheckOverTolerance " + overTolerance);
        public void SetSceneCheckHold(double progress) => Calls.Add("SetSceneCheckHold " + progress.ToString(CultureInfo.InvariantCulture));
        public Rect SceneCheckViewRect() => Rect.Empty;
        public void SetSceneCheck(int shown, int total, string result) => Calls.Add("SetSceneCheck " + shown + " " + total + " " + result);
        public void SetSceneCheckPoint(double u, double v) => Calls.Add("SetSceneCheckPoint " + u.ToString(CultureInfo.InvariantCulture) + " " + v.ToString(CultureInfo.InvariantCulture));
        public void SetMeasuredSensorHeight(double measuredM) => Calls.Add("SetMeasuredSensorHeight " + measuredM.ToString(CultureInfo.InvariantCulture));
        public void SetScene(SceneSettings scene) => Calls.Add("SetScene");
    }

    /// <summary>Записывающая заглушка окна: члены ISceneCheckHost с их аргументами; состояние
    /// (общие поля окна) хранят простые поля, площадка — числа без элемента окна (правило 9,
    /// T111f5b3).</summary>
    internal sealed class StubSceneCheckHost : ISceneCheckHost
    {
        public List<string> Calls { get; } = new List<string>();
        public SceneSettings SceneValue = SceneSettings.Empty;
        public int SceneWrites;

        public string ScenePathValue = string.Empty; // пусто — SaveScene не пишет файл (ранний выход)
        public double RitualFacingRadValue = double.NaN;
        public DanceLab.Core.Scene.Vec3? RitualRootPosValue;
        public double MeasuredFloorHeightMValue = double.NaN;
        public PlayerSession? SessionValue;
        public bool GesturesFrozenValue = false;
        public ReconstructedPose? GestureDemoPoseValue = null;
        public double ShellWidthValue = 100.0;
        public double ShellHeightValue = 100.0;

        public SceneSettings Scene { get => SceneValue; set { SceneWrites++; SceneValue = value; } }
        public string ScenePath => ScenePathValue;
        public double RitualFacingRad => RitualFacingRadValue;
        public DanceLab.Core.Scene.Vec3? RitualRootPos => RitualRootPosValue;
        public double MeasuredFloorHeightM => MeasuredFloorHeightMValue;
        public PlayerSession? Session => SessionValue;
        public bool GesturesFrozen => GesturesFrozenValue;
        public ReconstructedPose? GestureDemoPose => GestureDemoPoseValue;
        public ReconstructedPose? NearestPoseForGestures() => null;
        public ScreenPlane? GestureScreenPlane() => null;
        public void SayDebug(string line) => Calls.Add("SayDebug " + line);
        public double ShellWidth => ShellWidthValue;
        public double ShellHeight => ShellHeightValue;
    }

    /// <summary>Фича «быстрая проверка сцены» без окна (T111f5b): предложение без экрана, старт,
    /// пропуск, итог проверки, «Сохранить» на параметрах сцены и калибровка сцены из ритуала;
    /// состояние — в фиче.</summary>
    public class SceneCheckFeatureTests
    {
        /// <summary>Сессия на фейковом источнике: сенсор не нужен (как в PlayerSessionFaceTests).</summary>
        private static PlayerSession MakeSession()
        {
            return new PlayerSession("kinect", new FakeSource(), () => null, () => "test");
        }

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private static void Run(Action<SceneCheckFeature, StubSceneCheckView, StubSceneCheckHost> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubSceneCheckView();
                var host = new StubSceneCheckHost();
                var feature = new SceneCheckFeature(host, view, null, new SceneSetupShowAccept(1.0, 3.0));
                body(feature, view, host);
            });
        }

        /// <summary>Факт 1: без сенсорной сессии проверка и предложение не открываются (S114).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_NoSession_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                host.SessionValue = null;
                feature.OpenSceneCheckAfterLogin();
                Assert.Empty(view.Calls);
                Assert.Equal(0, host.SceneWrites);
                Assert.False(feature.sceneCheckActive);
            });
        }

        /// <summary>Факт 2: экрана сцены нет — предложение «Настроить сцену»/«Позже» вместо меню (S114, T110b).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_NoScreen_SuggestsSetup()
        {
            Run((feature, view, host) =>
            {
                host.SessionValue = MakeSession();
                host.SceneValue = SceneSettings.Empty; // Screen == null
                feature.OpenSceneCheckAfterLogin();
                Assert.Equal(new[] { "Show SceneCheck", "SetSceneCheckNoScreen True" }, view.Calls);
                Assert.False(feature.sceneCheckActive);
            });
        }

        /// <summary>Факт 3: экран записан — старт проверки: сброс состояния, показ экрана и первой
        /// точки (S114, T109s); вызовы идут и через UpdateSceneCheckUi.</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_WithScreen_StartsCheck()
        {
            Run((feature, view, host) =>
            {
                host.SessionValue = MakeSession();
                host.SceneValue = SceneCheckFeature.DemoSceneParams(); // экран записан
                feature.OpenSceneCheckAfterLogin();
                Assert.Equal(new[]
                {
                    "SetSceneCheckNoScreen False",
                    "SetSceneCheckOverTolerance False",
                    "SetSceneCheckHold 0",
                    "Show SceneCheck",
                    "SetSceneCheckPoint 0.25 0.75", // первая точка SceneCheckPoints
                    "SetSceneCheck 1 3 ",
                }, view.Calls);
                Assert.True(feature.sceneCheckActive);
                Assert.Equal(0, feature.sceneCheckIndex);
            });
        }

        /// <summary>Факт 4: «Позже» на проверке — сброс и главное меню (S114, T109s).</summary>
        [Fact]
        public void SkipSceneCheck_OnCheckScreen_ClearsAndShowsMenu()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.SceneCheck;
                feature.SkipSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Equal(new[] { "SetSceneCheckOverTolerance False", "Show Menu" }, view.Calls);
            });
        }

        /// <summary>Факт 5: «Позже» вне экрана проверки — сброс без показа меню.</summary>
        [Fact]
        public void SkipSceneCheck_OnOtherScreen_DoesNotShow()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.Menu;
                feature.SkipSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Equal(new[] { "SetSceneCheckOverTolerance False" }, view.Calls);
            });
        }

        /// <summary>Факт 6: средняя ошибка в допуске — итог «сцена верна» пишется в сцену,
        /// итог простоял с результатом и уходит в меню сам (S114, S126, T110ac).</summary>
        [Fact]
        public void FinishSceneCheck_MeanWithinTolerance_WritesCheckAndSchedulesMenu()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                feature.sceneCheckErrors[0] = 0.02;
                feature.sceneCheckErrors[1] = 0.04;
                feature.sceneCheckErrors[2] = 0.03;
                feature.FinishSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("сцена верна"));
                Assert.DoesNotContain(view.Calls, c => c.Contains("точность ниже допуска"));
                Assert.Equal(0.03, host.SceneValue.CheckErrorM, 9);
                Assert.Equal(3.0, feature.sceneCheckDoneUntil, 9); // часы 0 + SceneCheckDoneSec 3.0
                Assert.Equal(1, host.SceneWrites); // одна запись — итог проверки; SaveScene вышел рано: SetScene нет
                Assert.DoesNotContain(view.Calls, c => c == "SetScene");
            });
        }

        /// <summary>Факт 7: средняя ошибка выше допуска — «точность ниже допуска», предложение
        /// настройки, запись проверки в сцену не делается (S114, T110s3).</summary>
        [Fact]
        public void FinishSceneCheck_MeanAboveTolerance_OffersSetupWithoutSaving()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                feature.sceneCheckErrors[0] = 0.30;
                feature.sceneCheckErrors[1] = 0.30;
                feature.sceneCheckErrors[2] = 0.30;
                feature.FinishSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Contains(view.Calls, c => c == "SetSceneCheckOverTolerance True");
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("точность ниже допуска"));
                Assert.Equal(0, host.SceneWrites); // сцена не изменилась
                Assert.Equal(-1.0, feature.sceneCheckDoneUntil); // автоуход не назначен
            });
        }

        /// <summary>Факт 8: «Сохранить» без выбранного — сцена и вид не меняются (S117, S133).</summary>
        [Fact]
        public void ApplySceneParamsSave_NothingSelected_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.ApplySceneParamsSave();
                Assert.Empty(view.Calls);
                Assert.Equal(0, host.SceneWrites);
            });
        }

        /// <summary>Факт 9: выбранная ступень диагонали пишется в сцену (S117, T109t1).</summary>
        [Fact]
        public void ApplySceneParamsSave_DiagonalSelected_WritesDiagonal()
        {
            Run((feature, view, host) =>
            {
                view.SelectedDiagonalStepValue = 65.0;
                feature.ApplySceneParamsSave();
                Assert.Equal(65.0, host.SceneValue.DiagonalIn);
                Assert.Empty(view.Calls); // ветка высоты не шла: измерение не показывается
                Assert.Equal(1, host.SceneWrites);
            });
        }

        /// <summary>Факт 10: внесённая высота становится высотой пола сцены, наклон и крен от
        /// сенсора; измерение показывается «рядом» (S133).</summary>
        [Fact]
        public void ApplySceneParamsSave_ManualHeight_WritesHeightAndFloor()
        {
            Run((feature, view, host) =>
            {
                host.SceneValue = SceneSettings.Empty.WithFloor(new FloorInfo(1.2, 5.0, 3.0));
                view.SelectedSensorHeightStepValue = 1.4;
                feature.ApplySceneParamsSave();
                Assert.Equal(1.4, host.SceneValue.SensorHeightManualM);
                Assert.Equal(new FloorInfo(1.4, 5.0, 3.0), host.SceneValue.Floor); // высота внесённая, наклон и крен прежние
                Assert.Equal(2, host.SceneWrites); // WithSensorHeightManual и WithFloor — две записи, как в коде
                Assert.Contains(view.Calls, c => c.StartsWith("SetMeasuredSensorHeight ")); // измерение NaN для «рядом»
            });
        }

        /// <summary>Факт 11: «по сенсору» — полу возвращается измеренная высота, наклон и крен
        /// прежние; внесённой высоты больше нет (S133).</summary>
        [Fact]
        public void ApplySceneParamsSave_BySensor_RestoresMeasuredHeight()
        {
            Run((feature, view, host) =>
            {
                host.SceneValue = SceneSettings.Empty.WithFloor(new FloorInfo(1.2, 5.0, 3.0));
                host.MeasuredFloorHeightMValue = 1.3;
                view.SelectedSensorHeightBySensorValue = true; // ступень не выбрана
                feature.ApplySceneParamsSave();
                Assert.False(host.SceneValue.SensorHeightManualM.HasValue);
                Assert.Equal(new FloorInfo(1.3, 5.0, 3.0), host.SceneValue.Floor);
                Assert.Contains(view.Calls, c => c == "SetMeasuredSensorHeight 1.3");
            });
        }

        /// <summary>Факт 12: ритуал не дал ни направления с точкой, ни плоскости пола — сцена не меняется (S111).</summary>
        [Fact]
        public void CalibrateSceneFromRitual_NoRitualData_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.CalibrateSceneFromRitual(null);
                Assert.Empty(view.Calls);
                Assert.Equal(0, host.SceneWrites);
            });
        }

        /// <summary>Факт 13: ритуал дал направление и точку, сенсор — плоскость пола: сцена получает
        /// направление корпуса, точку игрока и пол; измеренная высота показывается «рядом» (S111, S133).</summary>
        [Fact]
        public void CalibrateSceneFromRitual_FacingAndPlane_WritesScene()
        {
            Run((feature, view, host) =>
            {
                host.RitualFacingRadValue = 0.2;
                host.RitualRootPosValue = new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0);
                var frameScene = new SceneInfo(new double[] { 0.0, 1.0, 0.0, -1.25 }); // пол 1,25 м под сенсором
                feature.CalibrateSceneFromRitual(frameScene);
                Assert.Equal(1, host.SceneWrites);
                Assert.Equal(0.2 * 180.0 / Math.PI, host.SceneValue.FacingDeg, 9);
                Assert.Equal(0.0, host.SceneValue.PlayerStart!.Value.X, 9);
                Assert.Equal(0.95, host.SceneValue.PlayerStart!.Value.Y, 9);
                Assert.Equal(new FloorInfo(1.25, 0.0, 0.0), host.SceneValue.Floor);
                Assert.Contains(view.Calls, c => c == "SetMeasuredSensorHeight 1.25");
            });
        }

        /// <summary>Факт 14: пустой путь файла сцены — сохранение не делает ничего (S110).</summary>
        [Fact]
        public void SaveScene_EmptyPath_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.SaveScene();
                Assert.Empty(view.Calls);
                Assert.DoesNotContain(view.Calls, c => c.StartsWith("SayDebug"));
                Assert.Equal(0, host.SceneWrites);
            });
        }

        /// <summary>Факт 15: известная сцена «Параметров сцены» — демо-экран 65 дюймов, пол 1,2 м,
        /// направление 0 и точка (0; 0,95; 0), проверка 0,05 м (trial-scene S119, T109t1).</summary>
        [Fact]
        public void DemoSceneParams_HasDemoFixture()
        {
            Run((_, _, _) =>
            {
                var scene = SceneCheckFeature.DemoSceneParams();
                Assert.NotNull(scene.Screen);
                Assert.Equal(65.0, scene.DiagonalIn);
                Assert.Equal(new FloorInfo(1.2, 0.0, 0.0), scene.Floor);
                Assert.Equal(0.0, scene.FacingDeg, 9);
                Assert.Equal(0.95, scene.PlayerStart!.Value.Y, 9);
                Assert.Equal(0.05, scene.CheckErrorM, 9);
            });
        }

        /// <summary>Фейковый источник позы: кадры не подаются, сенсор не нужен.</summary>
        private sealed class FakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";
            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);
            public bool IsAvailable => true;
#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067
            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }
        }
    }
}
