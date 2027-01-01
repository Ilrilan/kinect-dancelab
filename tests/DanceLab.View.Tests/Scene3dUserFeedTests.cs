// T111f8sl36: тесты живого кадра 3D-сцены Scene3dUserFeed — люди из кадра сессии идут на
// холст, метка топологии от сессии или Kinect по умолчанию, экраны вне Scene3d не трогаются
// (S118, T109t2) на подставном окне; холст и сессия создаются в STA-потоке StaRunner.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class Scene3dUserFeedTests
    {
        /// <summary>Экран вне Scene3d холст не трогается: метка топологии остаётся прежней (S118).</summary>
        [Fact]
        public void Update_WrongScreen_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var host = new UserFeedHost();
                var view = new UserFeedView();
                var feed = new Scene3dUserFeed(host, view);
                view.CurrentScreen = PreGameScreen.SceneSetup;
                view.Scene3dCanvas = new SceneCanvas(false, "вид спереди (x, y)");
                view.Scene3dCanvas.TrackerId = "preset";

                feed.UpdateScene3d();

                Assert.Equal("preset", view.Scene3dCanvas.TrackerId);
            });
        }

        /// <summary>Вне PreGame холст не трогается (S118).</summary>
        [Fact]
        public void Update_WrongStage_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var host = new UserFeedHost();
                var view = new UserFeedView();
                var feed = new Scene3dUserFeed(host, view);
                host.StageResult = Stage.Play;
                view.CurrentScreen = PreGameScreen.Scene3d;
                view.Scene3dCanvas = new SceneCanvas(false, "вид спереди (x, y)");
                view.Scene3dCanvas.TrackerId = "preset";

                feed.UpdateScene3d();

                Assert.Equal("preset", view.Scene3dCanvas.TrackerId);
            });
        }

        /// <summary>Без сессии метка топологии Kinect (S118, как у видов сцены).</summary>
        [Fact]
        public void Update_NoSession_UsesKinectTopology()
        {
            StaRunner.Run(() =>
            {
                var host = new UserFeedHost();
                var view = new UserFeedView();
                var feed = new Scene3dUserFeed(host, view);
                view.CurrentScreen = PreGameScreen.Scene3d;
                view.Scene3dCanvas = new SceneCanvas(false, "вид спереди (x, y)");

                feed.UpdateScene3d();

                Assert.Equal(Topology.Kinect, view.Scene3dCanvas.TrackerId);
            });
        }

        /// <summary>Сессия есть, кадра ещё не было: метка топологии от сессии (S118).</summary>
        [Fact]
        public void Update_SessionWithoutFrames_UsesSessionTopology()
        {
            StaRunner.Run(() =>
            {
                var host = new UserFeedHost();
                var view = new UserFeedView();
                var feed = new Scene3dUserFeed(host, view);
                using var session = new PlayerSession("kinect", new FakeSource(), () => null, () => "test");
                host.SessionResult = session;
                view.CurrentScreen = PreGameScreen.Scene3d;
                view.Scene3dCanvas = new SceneCanvas(false, "вид спереди (x, y)");

                feed.UpdateScene3d();

                Assert.Equal(session.TrackerId, view.Scene3dCanvas.TrackerId);
            });
        }

        /// <summary>Заглушка источника позы: кадры не подаёт.</summary>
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

    /// <summary>Подставное окно живого кадра: сессия и ступень подставляются.</summary>
    internal sealed class UserFeedHost : ISceneSetupHost
    {
        public Stage StageResult = Stage.PreGame;
        public PlayerSession? SessionResult;
        public SceneSettings SceneState = SceneSettings.Empty;
        public void SayDebug(string line) { }
        public void SolveSceneSetup() { }
        public ReconstructedPose? NearestPoseForGestures() => null;
        public Stage Stage => StageResult;
        public PlayerSession? Session => SessionResult;
        public bool GesturesFrozen => false;
        public SceneSettings Scene { get => SceneState; set => SceneState = value; }
        public double ShellWidth => 0.0; // элемента нет: заглушка отдаёт тривиальные значения (T112s-c6f)
        public double ShellHeight => 0.0;
        public void UpdateShellLayout() { }
        public ReconstructedPose? GestureDemoPose { get => null; set { } }
        public bool SceneSetupActive { get; set; }
        public SceneSetupStage SceneSetupStage { get; set; }
        public double? SceneSetupDiagonal { get; set; }
        public List<ScreenAim> SceneSetupAims { get; } = new();
        public List<ScreenAim> SceneSetupPassAims { get; } = new();
        public int SceneSetupRound { get; set; } = 1;
        public SceneSetupPlace SceneSetupPlace { get; set; } = SceneSetupPlace.Center;
        public int SceneSetupPoint { get; set; }
        public ScreenPlane? SceneSetupActing { get; set; }
        public ScreenPlane? SceneSetupSolved { get; set; }
        public double SceneSetupLastMeanM { get; set; } = double.NaN;
        public double SceneSetupLastDeviationM => double.NaN;
        public double SceneSetupCenterX { get; set; } = double.NaN;
        public double SceneSetupCenterZ { get; set; } = double.NaN;
        public List<(double X, double Z)> SceneSetupCenterSamples { get; } = new();
        public bool SceneSetupZoneAsked { get; set; }
        public double SceneSetupAccuracyLowOpenedAt { get; set; } = double.NaN;
        public double SceneSetupPauseUntil { get; set; } = -1.0;
        public double SceneSetupClock { get; set; }
        public (double U, double V)[] SceneSetupTargets { get; } = { (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15) };
        public double SetupPlaceSettleSec => 1.0;
        public int SetupMaxRounds => 2;
        public double AccuracyLowNodDelaySec => 1.5;
        public double SceneSetupDoneSec => 4.0;
        public double SceneSetupPauseSec => 4.0;
        public string SceneSetupHintDiagonal => "d";
        public string SceneSetupHintReady => "r";
        public string SceneSetupHintRetry => "x";
    }

    /// <summary>Подставной вид живого кадра: холст 3D-сцены подставляется.</summary>
    internal sealed class UserFeedView : ISceneSetupView
    {
        public SceneCanvas Scene3dCanvas { get; set; } = null!;
        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.SceneSetup;
        public double? SelectedSetupDiagonalStep => null;
        public string SceneSetupResultText => string.Empty;
        public int ResetSetupDiagonalCalls;
        public void ResetSetupDiagonal() => ResetSetupDiagonalCalls++;
        public void SetSceneSetupStep(SceneSetupStep step) { }
        public void SetSceneSetupHint(string text) { }
        public void SetSceneSetupCounter(int shown, int total) { }
        public void SetSceneSetupPassLine(string text) { }
        public void SetSceneSetupHold(double progress) { }
        public void SetSceneSetupPoint(int index) { }
        public void SetSceneSetupResult(string text) { }
        public void SetSceneSetupPlaceHint(string title, string remaining) { }
        public void SetSceneSetupStatus(string text) { }
        public void SetScene(SceneSettings scene) { }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
    }
}
