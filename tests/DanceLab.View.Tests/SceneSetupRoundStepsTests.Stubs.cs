// Заглушки тестов раундов и исходов решателя (T111f8sl18): подставное окно, вид и запись
// сцены. Вынесены из SceneSetupRoundStepsTests.cs (T112s-b12-b), чтобы файлы держались
// в пределах 200 строк кода. Пользователи без изменений: RoundStepsHost и RoundStepsView
// зовут SceneSetupRoundStepsTests, SceneSetupStartStepsTests, SceneSetupTickRouterTests
// и SceneSetupFinishExitTests; RoundStepsCheck зовёт только SceneSetupRoundStepsTests.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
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

    /// <summary>Подставной вид для раундов и исходов решателя: собирает вызовы показа настройки.</summary>
    internal sealed class RoundStepsView : ISceneSetupView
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
