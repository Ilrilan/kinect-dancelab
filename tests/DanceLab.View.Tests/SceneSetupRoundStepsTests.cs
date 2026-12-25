// T111f8sl18: тесты раундов и исходов решателя SceneSetupRoundSteps — второй круг после паузы
// (T111f4d b1), пауза круга, повтор показов, следующее место, итоги и «Точность низка»
// (T111f4d b2, S113, S126, S130) на подставном окне и виде.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupRoundStepsTests
    {
        private readonly RoundStepsHost host = new();
        private readonly RoundStepsView view = new();
        private readonly RecordingPreGameFlow flow = new();
        private readonly RoundStepsCheck sceneCheck = new();
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPlaceStep placeStep;
        private readonly SceneSetupRoundSteps step;

        public SceneSetupRoundStepsTests()
        {
            roundState = new SceneSetupRoundState(host);
            placeStep = new SceneSetupPlaceStep(host, view, null, new SceneSetupShowAccept(0.5, 3.0), flow, roundState);
            step = new SceneSetupRoundSteps(host, view, roundState, placeStep, sceneCheck);
        }

        /// <summary>Пока пауза не кончилась, второй круг не начинается (T111f4d, часть b1).</summary>
        [Fact]
        public void StartSecondRound_GatedByPauseOver()
        {
            host.SceneSetupPauseUntil = -1.0;
            host.SceneSetupClock = 9.0;

            step.StartSecondRound();

            Assert.Equal(1, host.SceneSetupRound);
            Assert.Empty(view.Steps);
        }

        /// <summary>Пауза кончилась: круг второй, место центра, шаг места на экране (T111f4d b1; S113, T110af3b).</summary>
        [Fact]
        public void StartSecondRound_AfterPause_GoesToCenterPlace()
        {
            host.SceneSetupPauseUntil = 2.0;
            host.SceneSetupClock = 2.0;

            step.StartSecondRound();

            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(2, host.SceneSetupRound);
            Assert.Equal(SceneSetupPlace.Center, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Place }, view.Steps);
            Assert.Equal(new[] { SceneSetupTexts.PassLine(2, 2, SceneSetupPlace.Center) }, view.PassLines);
        }

        /// <summary>Пауза круга: строка результата со средним смещением и срок на часах настройки (S113, T110af3b).</summary>
        [Fact]
        public void StartRoundPause_SetsResultAndDeadline()
        {
            host.SceneSetupLastMeanM = 0.35;
            host.SceneSetupClock = 1.0;

            step.StartRoundPause();

            Assert.Equal(5.0, host.SceneSetupPauseUntil); // часы 1 + SceneSetupPauseSec 4
            Assert.StartsWith("Поправка внесена. Среднее смещение 35.0 см", view.Results[0]);
        }

        /// <summary>Повтор после неудачи решателя: стадия Retry, подсказка и отклонение в строке состояния (S113, T110s2).</summary>
        [Fact]
        public void BeginSceneSetupRetry_ShowsRetryStageWithDeviationLine()
        {
            step.BeginSceneSetupRetry();

            Assert.Equal(SceneSetupStage.Retry, host.SceneSetupStage);
            Assert.Equal(new[] { host.SceneSetupHintRetry }, view.Hints);
            Assert.Equal(new[] { (0, 5) }, view.Counters);
            Assert.Equal(new[] { "Кивните: показать точки ещё раз\nОтклонение 0.0 см" }, view.Statuses);
        }

        /// <summary>Порядок внутри круга: после центра лево, после лева право (S113, T110af3b).</summary>
        [Fact]
        public void BeginNextSceneSetupPlace_CyclesCenterLeftRight()
        {
            host.SceneSetupPlace = SceneSetupPlace.Center;
            step.BeginNextSceneSetupPlace();
            Assert.Equal(SceneSetupPlace.Left, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);

            host.SceneSetupPlace = SceneSetupPlace.Left;
            step.BeginNextSceneSetupPlace();
            Assert.Equal(SceneSetupPlace.Right, host.SceneSetupPlace);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Place, PreGameChrome.SceneSetupStep.Place }, view.Steps);
        }

        /// <summary>Итог после сохранения: «Сцена настроена» со средним смещением, срок итога на часах (S126, T110ac).</summary>
        [Fact]
        public void ShowSceneSetupSolved_ShowsDoneWithMean()
        {
            host.SceneSetupLastMeanM = 0.5;
            host.SceneSetupClock = 3.0;

            step.ShowSceneSetupSolved();

            Assert.Equal(SceneSetupStage.Done, host.SceneSetupStage);
            Assert.Equal(new[] { "Сцена настроена" }, view.Hints);
            Assert.Equal(new[] { "Среднее смещение 50.0 см" }, view.Results);
            Assert.Equal(7.0, roundState.SceneSetupDoneUntil); // часы 3 + SceneSetupDoneSec 4
        }

        /// <summary>«Точность низка»: задержка кива встаёт от открытия шага, поле содержания пустое (S130, T110af3b).</summary>
        [Fact]
        public void BeginSceneSetupAccuracyLow_OpensStepWithDelayAnchor()
        {
            host.SceneSetupLastMeanM = 0.5;
            host.SceneSetupClock = 7.0;

            step.BeginSceneSetupAccuracyLow();

            Assert.Equal(7.0, host.SceneSetupAccuracyLowOpenedAt);
            Assert.Equal(SceneSetupStage.AccuracyLow, host.SceneSetupStage);
            Assert.Equal(new[] { string.Empty }, view.Hints);
            Assert.Equal(new[] { "Точность низка (50.0 см)" }, view.Results);
            Assert.Equal(new[] { "Кивните: повторить настройку\nПокачайте головой: сохранить как есть" }, view.Statuses);
        }

        /// <summary>«Сохранить как есть» вне шага «Точность низка» не пишёт сцену (S113, T110s2).</summary>
        [Fact]
        public void KeepSceneSetupAsIs_GuardedByAccuracyLowStage()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            step.KeepSceneSetupAsIs();

            Assert.Equal(0, sceneCheck.SaveSceneCalls);

            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = null;
            step.KeepSceneSetupAsIs();

            Assert.Equal(0, sceneCheck.SaveSceneCalls); // решатель не сошёлся: сохранять нечего
        }
    }

    /// <summary>Заглушка записи сцены фичи быстрой проверки.</summary>
    internal sealed class RoundStepsCheck : ISceneCheckActions
    {
        public int SaveSceneCalls;
        public bool SceneCheckActive { get; set; }
        public double SceneCheckDoneUntil { get; set; }
        public void SaveScene() => SaveSceneCalls++;
        public void OpenSceneCheckAfterLogin() { }
        public void CalibrateSceneFromRitual(SceneInfo? frameScene) { }
    }

    /// <summary>Подставное окно для раундов и исходов решателя.</summary>
    internal sealed class RoundStepsHost : ISceneSetupHost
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
        public Grid Shell => null!;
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

    /// <summary>Подставной вид для раундов и исходов решателя: собирает вызовы показа настройки.</summary>
    internal sealed class RoundStepsView : ISceneSetupView
    {
        public readonly List<PreGameChrome.SceneSetupStep> Steps = new();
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
        public void SetSceneSetupStep(PreGameChrome.SceneSetupStep step) => Steps.Add(step);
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
