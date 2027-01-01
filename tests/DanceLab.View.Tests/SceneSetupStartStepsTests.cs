// T111f8sl36: тесты запуска и перезапуска шагов SceneSetupStartSteps — вход в настройку,
// «3D сцена», «Дальше ›» диагонали, «Готов» готовности, начало показов, повтор показов
// и «Повторить настройку» (S112, S113, S116, T109t2, T110s2, T110af3b) на подставном
// окне и виде, без окна. T112s-b12-a: целевой шаг методы принимают параметром, тест
// передаёт имя из To строки таблицы (SceneSetupFlowSteps), писатель этапа подменён
// заглушкой с тем же разбором имени, что у фичи.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupStartStepsTests
    {
        private readonly RoundStepsHost host = new();
        private readonly StartStepsView view = new();
        private readonly SceneSetupShowAccept accept = new(0.5, 3.0);
        private readonly GestureTracker tracker = new();
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPointsStep pointsStep;
        private readonly SceneSetupStartSteps step;

        public SceneSetupStartStepsTests()
        {
            roundState = new SceneSetupRoundState(host);
            pointsStep = new SceneSetupPointsStep(host, view, null, accept, tracker, roundState);
            step = new SceneSetupStartSteps(host, view, accept, tracker, roundState, pointsStep, EnterTestStep);
        }

        /// <summary>Подмена писателя этапа с тем же разбором имени, что у EnterStep фичи:
        /// стадию и шаг вида ставит по имени из ребра таблицы (T112s-b12-a).</summary>
        private void EnterTestStep(string step)
        {
            host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);
            view.SetSceneSetupStep((SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step));
        }

        /// <summary>Вход в настройку: шаг диагонали, ход и приём показа сброшены, экран настройки показан (S112, T109t2).</summary>
        [Fact]
        public void StartSceneSetup_OpensOnDiagonalWithCleanProgress()
        {
            host.SceneSetupStage = SceneSetupStage.Done; // остался прошлый заход
            host.SceneSetupRound = 2;
            host.SceneSetupPlace = SceneSetupPlace.Left;
            host.SceneSetupCenterX = 1.0;
            host.SceneSetupZoneAsked = true;
            host.SceneSetupPoint = 3;
            host.SceneSetupPauseUntil = 5.0;
            roundState.SceneSetupDoneUntil = 9.0;
            roundState.SceneSetupAcceptedUntil = 2.0;

            step.StartSceneSetup(SceneSetupFlowSteps.EntryTo());

            Assert.True(host.SceneSetupActive);
            Assert.Equal(SceneSetupStage.Diagonal, host.SceneSetupStage);
            Assert.Null(host.SceneSetupDiagonal);
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupPlace.Center, host.SceneSetupPlace);
            Assert.Equal(double.NaN, host.SceneSetupCenterX);
            Assert.False(host.SceneSetupZoneAsked);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(-1.0, roundState.SceneSetupDoneUntil);
            Assert.Equal(-1.0, roundState.SceneSetupAcceptedUntil);
            Assert.Equal(double.NaN, host.SceneSetupAccuracyLowOpenedAt);
            Assert.Equal(0.0, host.SceneSetupClock);
            Assert.Equal(new[] { SceneSetupStep.Diagonal }, view.Steps);
            Assert.Equal(new[] { host.SceneSetupHintDiagonal }, view.Hints);
            Assert.Equal(new[] { (0, 5) }, view.Counters);
            Assert.Equal(new[] { PreGameScreen.SceneSetup }, view.Shows);
            Assert.Equal(new[] { "Кивните или нажмите «Дальше ›»" }, view.Statuses);
        }

        /// <summary>«3D сцена» главного меню: экран строится по свежей сцене (S116, T109t2).</summary>
        [Fact]
        public void OpenScene3d_ShowsScene3dWithCurrentScene()
        {
            step.OpenScene3d();

            Assert.Same(host.Scene, view.Scenes[0]);
            Assert.Equal(new[] { PreGameScreen.Scene3d }, view.Shows);
        }

        /// <summary>«Дальше ›» вне активного шага диагонали ничего не меняет (S112).</summary>
        [Fact]
        public void GoSceneSetupNext_GuardedToActiveDiagonalStage()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;

            step.GoSceneSetupNext(SceneSetupFlowSteps.NextTo());

            Assert.Empty(view.Steps);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);

            host.SceneSetupActive = false;
            host.SceneSetupStage = SceneSetupStage.Diagonal;

            step.GoSceneSetupNext(SceneSetupFlowSteps.NextTo());

            Assert.Empty(view.Steps);
            Assert.Equal(SceneSetupStage.Diagonal, host.SceneSetupStage);
        }

        /// <summary>«Дальше ›» шага диагонали: ступень по внесённой диагонали сцены, шаг готовности (S112, T109t2).</summary>
        [Fact]
        public void GoSceneSetupNext_PicksStepOfSceneDiagonalAndGoesReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;

            step.GoSceneSetupNext(SceneSetupFlowSteps.NextTo());

            Assert.Equal((double?)SceneSetupDiagonal.StepOf(host.Scene.DiagonalIn), host.SceneSetupDiagonal);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupStep.Ready }, view.Steps);
            Assert.Equal(new[] { host.SceneSetupHintReady }, view.Hints);
            Assert.Equal(new[] { (0, 5) }, view.Counters);
        }

        /// <summary>«Готов» шага готовности: ход сброшен, действующий экран по сцене, показы начались (S112, T110s2; S120).</summary>
        [Fact]
        public void GoSceneSetupReady_ResetsProgressAndStartsPoints()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;
            host.SceneSetupRound = 2;

            step.GoSceneSetupReady(SceneSetupFlowSteps.PointsTo());

            Assert.Equal(1, host.SceneSetupRound); // показы пусты, круг с центра
            Assert.Null(host.SceneSetupActing); // у пустой заглушки сцены нет ни экрана, ни предположения
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(new[] { SceneSetupStep.Points }, view.Steps);
        }

        /// <summary>«Повторить показ» вне шага Retry ничего не делает (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetupShow_GuardedToRetryStage()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;

            step.RestartSceneSetupShow(SceneSetupFlowSteps.RetryToTarget());

            Assert.Empty(host.DebugLines);
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
        }

        /// <summary>«Повторить показ» на шаге Retry: то же место снова с первой точки (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetupShow_RestartsPointsOfSamePlace()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Retry;
            host.SceneSetupPoint = 4;
            host.SceneSetupPauseUntil = 9.0;

            step.RestartSceneSetupShow(SceneSetupFlowSteps.RetryToTarget());

            Assert.Contains("заново", host.DebugLines[0]);
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(new[] { SceneSetupStep.Points }, view.Steps);
        }

        /// <summary>«Повторить настройку» при низкой точности: ход сброшен, шаг готовности, диагональ сохранена (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetup_FromAccuracyLow_RestartsToReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupDiagonal = 65.0;
            host.SceneSetupAccuracyLowOpenedAt = 3.0;
            host.SceneSetupLastMeanM = 0.4;
            host.SceneSetupPauseUntil = 5.0;

            step.RestartSceneSetup(SceneSetupFlowSteps.RestartTo());

            Assert.True(double.IsNaN(host.SceneSetupAccuracyLowOpenedAt));
            Assert.True(double.IsNaN(host.SceneSetupLastMeanM));
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Null(host.SceneSetupActing);
            Assert.Null(host.SceneSetupSolved);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.Equal(65.0, host.SceneSetupDiagonal); // диагональ остаётся выбранной
            Assert.Equal(new[] { SceneSetupStep.Ready }, view.Steps);
            Assert.Equal(new[] { "Кивните или нажмите «Готов», когда встанете" }, view.Statuses);
        }
    }

    /// <summary>Подставной вид запуска и перезапуска: записывает показы экрана и вызовы настройки.</summary>
    internal sealed class StartStepsView : ISceneSetupView
    {
        public readonly List<SceneSetupStep> Steps = new();
        public readonly List<string> Hints = new();
        public readonly List<(int Shown, int Total)> Counters = new();
        public readonly List<string> Statuses = new();
        public readonly List<PreGameScreen> Shows = new();
        public readonly List<SceneSettings> Scenes = new();
        public int ResetSetupDiagonalCalls;
        public double? SelectedSetupDiagonalStep => null; // выбор ступени пуст — ступень по сцене
        public string SceneSetupResultText => string.Empty;
        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.SceneSetup;
        public SceneCanvas Scene3dCanvas => null!;
        public void ResetSetupDiagonal() => ResetSetupDiagonalCalls++;
        public void SetSceneSetupStep(SceneSetupStep step) => Steps.Add(step);
        public void SetSceneSetupHint(string text) => Hints.Add(text);
        public void SetSceneSetupCounter(int shown, int total) => Counters.Add((shown, total));
        public void SetSceneSetupPassLine(string text) { }
        public void SetSceneSetupHold(double progress) { }
        public void SetSceneSetupPoint(int index) { }
        public void SetSceneSetupResult(string text) { }
        public void SetSceneSetupPlaceHint(string title, string remaining) { }
        public void SetSceneSetupStatus(string text) => Statuses.Add(text);
        public void SetScene(SceneSettings scene) => Scenes.Add(scene);
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) => Shows.Add(screen);
    }
}
