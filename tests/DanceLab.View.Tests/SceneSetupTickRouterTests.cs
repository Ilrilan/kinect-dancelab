// T111f8sl36: тесты тик-диспетчера SceneSetupTickRouter — часы настройки, гашение «Принято»,
// автоуход итога, ветки места и показов, пауза круга с подачей Elapsed (S112, S113, T110s2,
// T110af3b, T111f4d часть b1) на подставном окне, виде и раковине событий, без окна.
// T112s-b12-b: шаг места получает подмену писателя этапа с тем же разбором имени, что у фичи.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupTickRouterTests
    {
        private readonly RoundStepsHost host = new();
        private readonly TickRouterView view = new();
        private readonly RecordingPreGameFlow flow = new();
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPlaceStep placeStep;
        private readonly SceneSetupPointsStep pointsStep;
        private readonly SceneSetupTickRouter router;

        public SceneSetupTickRouterTests()
        {
            roundState = new SceneSetupRoundState(host);
            placeStep = new SceneSetupPlaceStep(host, view, null, new SceneSetupShowAccept(0.5, 3.0), flow, roundState, EnterTestStep);
            pointsStep = new SceneSetupPointsStep(host, view, null, new SceneSetupShowAccept(0.5, 3.0), new GestureTracker(), roundState);
            router = new SceneSetupTickRouter(host, view, null, flow, roundState, placeStep, pointsStep);
        }

        /// <summary>Подмена писателя этапа с тем же разбором имени, что у EnterStep фичи:
        /// стадию и шаг вида ставит по имени из ребра таблицы (T112s-b12-b).</summary>
        private void EnterTestStep(string step)
        {
            host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);
            view.SetSceneSetupStep((SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step));
        }

        /// <summary>Тик стоит при неактивной настройке, чужом экране и вне PreGame (S112).</summary>
        [Fact]
        public void Tick_StoppedByGuards()
        {
            host.SceneSetupActive = true;
            view.CurrentScreen = PreGameScreen.Menu;

            router.StepSceneSetup(0.5);

            Assert.Equal(0.0, host.SceneSetupClock);

            view.CurrentScreen = PreGameScreen.SceneSetup;
            host.SceneSetupActive = false;

            router.StepSceneSetup(0.5);

            Assert.Equal(0.0, host.SceneSetupClock);

            host.SceneSetupActive = true;
            host.StageResult = Stage.Play;

            router.StepSceneSetup(0.5);

            Assert.Equal(0.0, host.SceneSetupClock);
            Assert.Empty(flow.Events);
        }

        /// <summary>Тик ведёт часы настройки, на шагах диагонали и готовности делать нечего (S112).</summary>
        [Fact]
        public void Tick_AdvancesSetupClock()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;

            router.StepSceneSetup(0.5);

            Assert.Equal(0.5, host.SceneSetupClock);
            Assert.Empty(flow.Events);
        }

        /// <summary>«Принято» гаснет, когда часы настройки прошли срок показа (S112).</summary>
        [Fact]
        public void Tick_FadesAcceptedResultAfterDeadline()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;
            host.SceneSetupClock = 2.0;
            roundState.SceneSetupAcceptedUntil = 1.0;
            view.SceneSetupResultText = "Принято";

            router.StepSceneSetup(0.0);

            Assert.Equal(new[] { string.Empty }, view.Results);
            Assert.Equal(-1.0, roundState.SceneSetupAcceptedUntil);
        }

        /// <summary>Итог простоял срок: шаг ведёт действие строки, раковина получает Elapsed (S126, T111f4d часть b1).</summary>
        [Fact]
        public void Tick_DoneExpires_EmitsElapsed()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Done;
            host.SceneSetupClock = 4.0;
            roundState.SceneSetupDoneUntil = 4.0;

            router.StepSceneSetup(0.0);

            Assert.Single(flow.Events);
            Assert.Equal(CommandKind.Elapsed, flow.Events[0].Kind);
            Assert.Null(flow.Events[0].TargetId);
            Assert.Empty(view.Holds); // шаг показов не зывается
        }

        /// <summary>Шаг места: тик зовёт шаг места, не шаг показов (S128, T110af3b).</summary>
        [Fact]
        public void Tick_PlaceStage_RunsPlaceStep()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Place;

            router.StepSceneSetup(0.1);

            Assert.NotEmpty(view.PlaceHints); // подсказка места обновляется каждый тик
            Assert.Empty(view.Holds);
        }

        /// <summary>Пауза круга: пока идёт, тик ничего не подаёт; конец паузы подаёт Elapsed (S113, T111f4d часть b1).</summary>
        [Fact]
        public void Tick_PointsPause_EmitsElapsedOnlyWhenOver()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupPauseUntil = 2.0;
            host.SceneSetupClock = 1.0;

            router.StepSceneSetup(0.5);

            Assert.Empty(flow.Events);
            Assert.Empty(view.Holds); // шаг показов не зывается, пока пауза идёт

            host.SceneSetupClock = 2.0;

            router.StepSceneSetup(0.5);

            Assert.Single(flow.Events);
            Assert.Equal(CommandKind.Elapsed, flow.Events[0].Kind);
            Assert.Empty(view.Holds);
        }

        /// <summary>Шаг показов без паузы: тик зовёт шаг показов (кольцо удержания обновляется) (S112, T110s2).</summary>
        [Fact]
        public void Tick_PointsStage_RunsPointsStep()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupClock = 3.0;

            router.StepSceneSetup(0.1);

            Assert.NotEmpty(view.Holds); // кольцо заполнения обновлено шагом показов
            Assert.Empty(view.PlaceHints); // шаг места не зывается
        }
    }

    /// <summary>Подставной вид тик-диспетчера: строка результата подставляется, вызовы записываются.</summary>
    internal sealed class TickRouterView : ISceneSetupView
    {
        public readonly List<string> Results = new();
        public readonly List<double> Holds = new();
        public readonly List<(string Title, string Remaining)> PlaceHints = new();
        public string SceneSetupResultText { get; set; } = string.Empty;
        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.SceneSetup;
        public double? SelectedSetupDiagonalStep => null;
        public int ResetSetupDiagonalCalls;
        public SceneCanvas Scene3dCanvas => null!;
        public void ResetSetupDiagonal() => ResetSetupDiagonalCalls++;
        public void SetSceneSetupStep(SceneSetupStep step) { }
        public void SetSceneSetupHint(string text) { }
        public void SetSceneSetupCounter(int shown, int total) { }
        public void SetSceneSetupPassLine(string text) { }
        public void SetSceneSetupHold(double progress) => Holds.Add(progress);
        public void SetSceneSetupPoint(int index) { }
        public void SetSceneSetupResult(string text) => Results.Add(text);
        public void SetSceneSetupPlaceHint(string title, string remaining) => PlaceHints.Add((title, remaining));
        public void SetSceneSetupStatus(string text) { }
        public void SetScene(SceneSettings scene) { }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
    }
}
