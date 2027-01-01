// T111f8sl18: тесты шага места полной настройки SceneSetupPlaceStep — открытие шага, выдержка
// зоны без человека и подсказка места на подставном окне и виде. T112s-b12-b: целевой шаг
// BeginSceneSetupPlace принимает параметром из To строки таблицы (SceneSetupFlowSteps),
// писатель этапа подменён заглушкой с тем же разбором имени, что у фичи.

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
    public class SceneSetupPlaceStepTests
    {
        private readonly PlaceStepHost host = new();
        private readonly PlaceStepView view = new();
        private readonly RecordingPreGameFlow flow = new();
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPlaceStep step;

        public SceneSetupPlaceStepTests()
        {
            roundState = new SceneSetupRoundState(host);
            step = new SceneSetupPlaceStep(host, view, null, new SceneSetupShowAccept(0.5, 3.0), flow, roundState, EnterTestStep);
        }

        /// <summary>Подмена писателя этапа с тем же разбором имени, что у EnterStep фичи:
        /// стадию и шаг вида ставит по имени из ребра таблицы (T112s-b12-b).</summary>
        private void EnterTestStep(string step)
        {
            host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);
            view.SetSceneSetupStep((SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step));
        }

        /// <summary>Начало шага места: место и стадия на экране, показы с первой точки, приём показа сброшен (S128, T110af3b).</summary>
        [Fact]
        public void BeginSceneSetupPlace_OpensPlaceStepAndResetsAccept()
        {
            var accept = new SceneSetupShowAccept(0.5, 3.0);
            var ownStep = new SceneSetupPlaceStep(host, view, null, accept, flow, roundState, EnterTestStep);
            accept.Feed(1.0, true, new Vec3(0, 0, 1)); // удержание пошло
            Assert.True(accept.Holding);

            ownStep.BeginSceneSetupPlace(SceneSetupPlace.Left, SceneSetupFlowSteps.PlaceTo());

            Assert.False(accept.Holding); // приём показа сброшен: показы этого места с начала
            Assert.Equal(SceneSetupPlace.Left, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.Null(roundState.SceneSetupZoneSince);
            Assert.False(host.SceneSetupZoneAsked);
            Assert.Equal(new[] { SceneSetupStep.Place }, view.Steps);
            Assert.Equal(new[] { SceneSetupTexts.PassLine(1, 2, SceneSetupPlace.Left) }, view.PassLines);
            Assert.Equal(new[] { 0.0 }, view.Holds);
            Assert.Equal(new[] { string.Empty }, view.Results);
            Assert.Single(host.DebugLines); // строка отладки про шаг места
        }

        /// <summary>Тик шага места без человека: выдержка сбрасывается, событие не подаётся, подсказка обновляется.</summary>
        [Fact]
        public void StepSceneSetupPlace_WithoutHuman_DwellResetsAndNoEvent()
        {
            step.BeginSceneSetupPlace(SceneSetupPlace.Center, SceneSetupFlowSteps.PlaceTo());
            host.SceneSetupClock = 5.0;
            roundState.SceneSetupZoneSince = 4.0; // как будто выдержка шла

            step.StepSceneSetupPlace();

            Assert.Null(roundState.SceneSetupZoneSince); // человека нет: выдержка с начала
            Assert.True(double.IsNaN(roundState.SceneSetupPlayerOffsetM));
            Assert.Empty(flow.Events);
            Assert.Equal(2, view.PlaceHints.Count); // подсказка после Begin и после тика
        }

        /// <summary>Тик ведёт подсказку по текущему месту места и кадру без человека (S128, T110af3b).</summary>
        [Fact]
        public void StepSceneSetupPlace_UpdatesHintWithCurrentPlace()
        {
            step.BeginSceneSetupPlace(SceneSetupPlace.Left, SceneSetupFlowSteps.PlaceTo());
            view.PlaceHints.Clear();

            step.StepSceneSetupPlace();

            var expected = SceneSetupPlaceHint.Lines(SceneSetupPlace.Left, null);
            Assert.Equal(expected, view.PlaceHints[0]);
        }

        /// <summary>Подсказка шага места передаётся виду с тем же местом и смещением.</summary>
        [Fact]
        public void UpdateSceneSetupPlaceHint_ForwardsPlaceAndOffsetToView()
        {
            host.SceneSetupPlace = SceneSetupPlace.Right;

            step.UpdateSceneSetupPlaceHint(0.2);

            Assert.Equal(SceneSetupPlaceHint.Lines(SceneSetupPlace.Right, 0.2), view.PlaceHints[0]);
        }
    }

    /// <summary>Подставное окно для шага места.</summary>
    internal sealed class PlaceStepHost : ISceneSetupHost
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

    /// <summary>Подставной вид для шага места: собирает вызовы показа полной настройки.</summary>
    internal sealed class PlaceStepView : ISceneSetupView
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
