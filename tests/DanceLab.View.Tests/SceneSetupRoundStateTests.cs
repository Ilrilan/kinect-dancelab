// T111f8sl18: тесты состояния хода полной настройки SceneSetupRoundState — сброс хода,
// предикаты паузы круга и задержки кива «Точность низка» на подставном окне.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupRoundStateTests
    {
        private readonly SceneSetupRoundStateHost host = new();
        private readonly SceneSetupRoundState state;

        public SceneSetupRoundStateTests()
        {
            state = new SceneSetupRoundState(host);
        }

        /// <summary>Новое состояние нейтрально: итога и «Принято» нет, выдержки зоны нет, смещение не определено.</summary>
        [Fact]
        public void Defaults_AreNeutral()
        {
            Assert.Equal(-1.0, state.SceneSetupDoneUntil);
            Assert.Equal(-1.0, state.SceneSetupAcceptedUntil);
            Assert.True(double.IsNaN(state.SceneSetupPlayerOffsetM));
            Assert.Null(state.SceneSetupZoneSince);
        }

        /// <summary>Сброс хода возвращает первый круг с центром и опустошает показы и выдержку зоны.</summary>
        [Fact]
        public void ResetProgress_RestartsRoundAndClearsShowState()
        {
            host.SceneSetupAims.Add(new ScreenAim(0.5, 0.5, new AimRay(new Vec3(0, 0, 0), new Vec3(0, 0, 1))));
            host.SceneSetupPassAims.Add(new ScreenAim(0.5, 0.5, new AimRay(new Vec3(0, 0, 0), new Vec3(0, 0, 1))));
            host.SceneSetupCenterSamples.Add((1.0, 2.0));
            host.SceneSetupRound = 3;
            host.SceneSetupPlace = SceneSetupPlace.Right;
            host.SceneSetupCenterX = 1.0;
            host.SceneSetupCenterZ = 2.0;
            host.SceneSetupZoneAsked = true;
            state.SceneSetupZoneSince = 5.0;

            state.ResetProgress();

            Assert.Empty(host.SceneSetupAims);
            Assert.Empty(host.SceneSetupPassAims);
            Assert.Empty(host.SceneSetupCenterSamples);
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupPlace.Center, host.SceneSetupPlace);
            Assert.True(double.IsNaN(host.SceneSetupCenterX));
            Assert.True(double.IsNaN(host.SceneSetupCenterZ));
            Assert.False(host.SceneSetupZoneAsked);
            Assert.Null(state.SceneSetupZoneSince);
        }

        /// <summary>Пауза без срока не кончается (условие строки Elapsed шага Points, T111f4d b1).</summary>
        [Fact]
        public void PauseOver_RequiresPositiveDeadline()
        {
            host.SceneSetupClock = 10.0;
            host.SceneSetupPauseUntil = -1.0;
            Assert.False(state.SceneSetupPauseOver());
            host.SceneSetupPauseUntil = 0.0;
            Assert.False(state.SceneSetupPauseOver());
        }

        /// <summary>Пауза кончается ровно в срок на часах настройки.</summary>
        [Fact]
        public void PauseOver_TrueOnlyWhenClockReachesDeadline()
        {
            host.SceneSetupPauseUntil = 5.0;
            host.SceneSetupClock = 4.9;
            Assert.False(state.SceneSetupPauseOver());
            host.SceneSetupClock = 5.0;
            Assert.True(state.SceneSetupPauseOver());
        }

        /// <summary>Задержка кива «Точность низка» не прошла, пока шаг не открыт (S130, T110af3b).</summary>
        [Fact]
        public void NodAllowed_RequiresOpenedAccuracyLowStep()
        {
            host.SceneSetupAccuracyLowOpenedAt = double.NaN;
            host.SceneSetupClock = 10.0;
            Assert.False(state.SceneSetupAccuracyLowNodAllowed());
        }

        /// <summary>Задержка кива считается от открытия шага и равна AccuracyLowNodDelaySec окна.</summary>
        [Fact]
        public void NodAllowed_AfterAccuracyLowNodDelaySec()
        {
            host.SceneSetupAccuracyLowOpenedAt = 2.0; // задержка окна-заглушки: 1,5 с
            host.SceneSetupClock = 3.4;
            Assert.False(state.SceneSetupAccuracyLowNodAllowed());
            host.SceneSetupClock = 3.5;
            Assert.True(state.SceneSetupAccuracyLowNodAllowed());
        }
    }

    /// <summary>Подставное окно для состояния хода: общее состояние и константы области.</summary>
    internal sealed class SceneSetupRoundStateHost : ISceneSetupHost
    {
        public readonly List<string> DebugLines = new();
        public int SolveCalls;
        public Stage StageResult = Stage.PreGame;
        public SceneSettings SceneState = SceneSettings.Empty;
        public ReconstructedPose? PoseResult;
        public void SayDebug(string line) => DebugLines.Add(line);
        public void SolveSceneSetup() => SolveCalls++;
        public ReconstructedPose? NearestPoseForGestures() => PoseResult;
        public Stage Stage => StageResult;
        public PlayerSession? Session => null;
        public bool GesturesFrozen => false;
        public SceneSettings Scene { get => SceneState; set => SceneState = value; }
        public double ShellWidth => 0.0; // элемента нет: заглушка отдаёт тривиальные значения (T112s-c6f)
        public double ShellHeight => 0.0;
        public void UpdateShellLayout() { }
        public ReconstructedPose? GestureDemoPose { get => PoseResult; set => PoseResult = value; }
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
}
