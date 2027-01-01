// T111f8sl18: тесты шага показов точек SceneSetupPointsStep — подсветка и счётчик, приём
// без зоны в центре первого круга и возврат в зону на остальных местах (S112, T110s2;
// зона S128, T110af3b) на подставном окне и виде.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupPointsStepTests
    {
        private readonly PointsStepHost host = new();
        private readonly PointsStepView view = new();

        private SceneSetupPointsStep Step()
        {
            var roundState = new SceneSetupRoundState(host);
            return new SceneSetupPointsStep(host, view, null, new SceneSetupShowAccept(0.5, 3.0),
                new GestureTracker(), roundState);
        }

        /// <summary>Подсветка точки, счётчик «Точка N из 5» и строка круга ведутся по точке окна (S112, T110s2).</summary>
        [Fact]
        public void UpdateSceneSetupUi_ShowsPointCounterAndPassLine()
        {
            host.SceneSetupPoint = 2;

            Step().UpdateSceneSetupUi();

            Assert.Equal(new[] { 2 }, view.Points);
            Assert.Equal(new[] { (3, 5) }, view.Counters);
            Assert.Equal(new[] { "Точка 3 из 5" }, view.Statuses);
            Assert.Equal(new[] { SceneSetupTexts.PassLine(1, 2, SceneSetupPlace.Center) }, view.PassLines);
        }

        /// <summary>Тик в центре первого круга: зоны нет, приём не кормится без руки, показ не принят (S112).</summary>
        [Fact]
        public void StepSceneSetupPoints_FirstRoundCenter_NoPose_NoAccept()
        {
            host.SceneSetupClock = 1.0;

            Step().StepSceneSetupPoints();

            Assert.Empty(view.Results); // приёма нет: луч не остановлен
            Assert.Equal(new[] { 0.0 }, view.Holds); // кольцо нулевое
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.Empty(host.SceneSetupAims);
            Assert.Equal(0, host.SolveCalls);
            Assert.False(host.SceneSetupZoneAsked); // центр первого круга — без зоны
        }

        /// <summary>Тик на месте второго круга без человека: приём не кормится, строка состояния зовёт вернуться (S128).</summary>
        [Fact]
        public void StepSceneSetupPoints_SecondRoundOutsideZone_AsksToReturn()
        {
            host.SceneSetupRound = 2;
            host.SceneSetupPlace = SceneSetupPlace.Left;

            Step().StepSceneSetupPoints();

            Assert.True(host.SceneSetupZoneAsked);
            Assert.Equal(new[] { 0.0 }, view.Holds); // кольцо удержания нулевое
            Assert.Equal(new[] { SceneSetupTexts.ZoneReturnText(SceneSetupPlace.Left) }, view.Statuses);
            Assert.Empty(view.Results);
            Assert.Empty(host.SceneSetupAims);
        }

        /// <summary>Пока человек вне зоны, каждый тик зовёт вернуться и сбрасывает приём показа (S128, T110af3b).</summary>
        [Fact]
        public void StepSceneSetupPoints_StaysOutsideZone_KeepsAskingAndResetsAcceptEachTick()
        {
            host.SceneSetupRound = 2;
            host.SceneSetupPlace = SceneSetupPlace.Left;
            var step = Step();

            step.StepSceneSetupPoints();
            step.StepSceneSetupPoints();

            Assert.Equal(2, view.Statuses.Count);
            Assert.All(view.Statuses,
                s => Assert.Equal(SceneSetupTexts.ZoneReturnText(SceneSetupPlace.Left), s));
            Assert.Equal(0, host.SceneSetupPoint);
        }
    }

    /// <summary>Подставное окно для шага показов точек.</summary>
    internal sealed class PointsStepHost : ISceneSetupHost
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

    /// <summary>Подставной вид для шага показов точек: собирает вызовы показа полной настройки.</summary>
    internal sealed class PointsStepView : ISceneSetupView
    {
        public readonly List<SceneSetupStep> Steps = new();
        public readonly List<string> Hints = new();
        public readonly List<(int Shown, int Total)> Counters = new();
        public readonly List<string> PassLines = new();
        public readonly List<double> Holds = new();
        public readonly List<int> Points = new();
        public readonly List<string> Results = new();
        public readonly List<(string Title, string Remaining)> PlaceHints = new();
        public readonly List<string> Statuses = new();
        public int ResetSetupDiagonalCalls;
        public double? SelectedSetupDiagonalStep => null;
        public string SceneSetupResultText => string.Empty;
        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.SceneSetup;
        public SceneCanvas Scene3dCanvas => null!;
        public void ResetSetupDiagonal() => ResetSetupDiagonalCalls++;
        public void SetSceneSetupStep(SceneSetupStep step) => Steps.Add(step);
        public void SetSceneSetupHint(string text) => Hints.Add(text);
        public void SetSceneSetupCounter(int shown, int total) => Counters.Add((shown, total));
        public void SetSceneSetupPassLine(string text) => PassLines.Add(text);
        public void SetSceneSetupHold(double progress) => Holds.Add(progress);
        public void SetSceneSetupPoint(int index) => Points.Add(index);
        public void SetSceneSetupResult(string text) => Results.Add(text);
        public void SetSceneSetupPlaceHint(string title, string remaining) => PlaceHints.Add((title, remaining));
        public void SetSceneSetupStatus(string text) => Statuses.Add(text);
        public void SetScene(SceneSettings scene) { }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
    }
}
