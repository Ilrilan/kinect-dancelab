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

    /// <summary>Общие помощники тестов фичи «быстрая проверка сцены»: сессия, STA-запуск, фейковый источник (T111f8u18).</summary>
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Сессия на фейковом источнике: сенсор не нужен (как в PlayerSessionFaceTests).</summary>
        private static PlayerSession MakeSession()
        {
            return new PlayerSession("kinect", new FakeSource(), () => null, () => "test");
        }

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private static void Run(Action<SceneCheckFeature, StubSceneCheckView, StubSceneCheckHost> body)
        {
            Run((feature, view, host, flow) => body(feature, view, host));
        }

        /// <summary>То же с записывающей раковиной событий до игры (T111f4, часть e): фича
        /// подаёт SceneCheckPoint и Elapsed в раковину, команды в автомат не идут.</summary>
        private static void Run(Action<SceneCheckFeature, StubSceneCheckView, StubSceneCheckHost, RecordingPreGameFlow> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubSceneCheckView();
                var host = new StubSceneCheckHost();
                var flow = new RecordingPreGameFlow();
                var feature = new SceneCheckFeature(host, view, null, new SceneSetupShowAccept(1.0, 3.0), flow);
                body(feature, view, host, flow);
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
