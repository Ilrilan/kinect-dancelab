// T111f5b: безоконная проверка фичи «настройка сцены» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с подставными поверхностями — записывающие
// заглушки вида и окна; после метода фичи заглушки записали ожидаемые вызовы вида и окна с
// ожидаемыми аргументами и общее состояние окна изменилось как в сегодняшнем коде. Запись сцены
// зовётся у фичи быстрой проверки через ISceneCheckActions — в тестах записывающая заглушка.
// Быстрая проверка сцены и параметры сцены покрыты в SceneCheckFeatureTests.cs. Методы, работающие
// с устройствами и таймерами, без окна не проверяются: трекер луча (sceneSetupTracker), путь
// приёма показов (StepSceneSetupPoints, SceneSetupShowAccept.Feed), драйверы снимков и регрессии
// (DriveSceneSetupPass, DriveSceneSetupPlaceWait, DriveSceneSetupLowShot — им нужна игровая
// площадь окна), UpdateScene3d (сенсорная сессия), строка журнала (журнал null) и системный звук
// приёма. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича «настройка сцены», без окна: шаги полной настройки, места и зоны, границы
    /// зон приёма, «Точность низка», итог, автоуход, запись сцены через фичу проверки
    /// (S112, S113, S120, S126, S128, S130, T109t2, T109t3, T110s2, T110af3b).</summary>
    public class SceneSetupFeatureTests
    {
        private static readonly (double U, double V)[] SetupTargets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        private readonly RecordingView view = new RecordingView();
        private readonly RecordingHost host = new RecordingHost();
        private readonly CheckActionsStub sceneCheck = new CheckActionsStub();
        private readonly SceneSetupFeature feature;
        private readonly RecordingPreGameFlow preGameFlow = new RecordingPreGameFlow();

        public SceneSetupFeatureTests()
        {
            // журнал null: устройство не проверяется без окна; правило приёма показов — тот же
            // класс, что в окне (в тесте создаёт заглушка); запись сцены — заглушка фичи проверки
            feature = new SceneSetupFeature(
                host, view, null,
                new SceneSetupShowAccept(TuningSettings.DefaultHoldSec, 3.0),
                sceneCheck,
                preGameFlow);
        }

        private static ScreenAim Aim(double u = 0.5, double v = 0.5)
        {
            return new ScreenAim(u, v, new AimRay(new Vec3(0, 0, 0), new Vec3(0, 0, 1)));
        }

        /// <summary>Открытие полной настройки: сбросы, шаг диагонали, счётчик «0 из 5», экран настройки (S112, T109t2).</summary>
        [Fact]
        public void StartSceneSetup_ResetsStateAndOpensDiagonalStep()
        {
            feature.StartSceneSetup();

            Assert.True(host.SceneSetupActive);
            Assert.Equal(SceneSetupStage.Diagonal, host.SceneSetupStage);
            Assert.Equal(1, view.ResetSetupDiagonalCalls);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Diagonal }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { host.SceneSetupHintDiagonal }, view.SceneSetupHintCalls);
            Assert.Equal(new[] { (0, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { string.Empty }, view.SceneSetupPassLineCalls);
            Assert.Equal(new[] { 0.0 }, view.SceneSetupHoldCalls);
            Assert.Equal(new[] { string.Empty }, view.SceneSetupResultCalls);
            Assert.Equal(new[] { PreGameScreen.SceneSetup }, view.ShowCalls);
            Assert.Equal(new[] { "Кивните или нажмите «Дальше ›»" }, view.SceneSetupStatusCalls);
        }

        /// <summary>Новый заход настройки стирает прошлое: показы, круг, место, точку, решённый экран, паузы (S112, T109t2).</summary>
        [Fact]
        public void StartSceneSetup_ClearsLeftovers()
        {
            host.SceneSetupAims.Add(Aim());
            host.SceneSetupPassAims.Add(Aim());
            host.SceneSetupRound = 2;
            host.SceneSetupPlace = SceneSetupPlace.Left;
            host.SceneSetupPoint = 3;
            host.SceneSetupZoneAsked = true;
            host.SceneSetupSolved = host.Scene.AssumedScreen();
            host.SceneSetupLastMeanM = 0.1;
            host.SceneSetupPauseUntil = 5.0;
            host.SceneSetupAccuracyLowOpenedAt = 5.0;

            feature.StartSceneSetup();

            Assert.Empty(host.SceneSetupAims);
            Assert.Empty(host.SceneSetupPassAims);
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupPlace.Center, host.SceneSetupPlace);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.False(host.SceneSetupZoneAsked);
            Assert.Null(host.SceneSetupSolved);
            Assert.True(double.IsNaN(host.SceneSetupLastMeanM));
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.True(double.IsNaN(host.SceneSetupAccuracyLowOpenedAt));
        }

        /// <summary>«Дальше ›» не в шаге диагонали ничего не делает (S112).</summary>
        [Fact]
        public void GoSceneSetupNext_InactiveIsNoop()
        {
            feature.GoSceneSetupNext();

            Assert.False(host.SceneSetupActive);
            Assert.Empty(view.SceneSetupStepCalls);
            Assert.Null(host.SceneSetupDiagonal);
        }

        /// <summary>«Дальше ›» в чужом шаге (уже готовность) ничего не делает (S112).</summary>
        [Fact]
        public void GoSceneSetupNext_WrongStageIsNoop()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;

            feature.GoSceneSetupNext();

            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.Empty(view.SceneSetupStepCalls);
        }

        /// <summary>«Дальше ›» с выбранной ступенью: диагональ запомнена, шаг готовности (S112, T109t2).</summary>
        [Fact]
        public void GoSceneSetupNext_TakesSelectedDiagonalAndShowsReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;
            view.SelectedSetupDiagonalStepResult = 50.0;

            feature.GoSceneSetupNext();

            Assert.Equal(50.0, host.SceneSetupDiagonal);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Ready }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { host.SceneSetupHintReady }, view.SceneSetupHintCalls);
            Assert.Equal(new[] { (0, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { "Кивните или нажмите «Готов», когда встанете" }, view.SceneSetupStatusCalls);
        }

        /// <summary>Ступень по внесённой диагонали сцены: 43 и 55 распознаются, прочие — 65 (S112).</summary>
        [Fact]
        public void StepOfCurrentSceneDiagonal_MatchesSceneOr65()
        {
            host.Scene = SceneSettings.Empty.WithDiagonal(43);
            Assert.Equal(43.0, feature.StepOfCurrentSceneDiagonal());
            host.Scene = SceneSettings.Empty.WithDiagonal(55);
            Assert.Equal(55.0, feature.StepOfCurrentSceneDiagonal());
            host.Scene = SceneSettings.Empty.WithDiagonal(70);
            Assert.Equal(SceneSettings.DefaultDiagonalIn, feature.StepOfCurrentSceneDiagonal());
        }

        /// <summary>«Готов»: показы центра первого круга с первой точки, действующий экран — предположение (S112, S120, T110s2).</summary>
        [Fact]
        public void GoSceneSetupReady_StartsPointsAtCenterFirstRound()
        {
            host.Scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0));
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Ready;

            feature.GoSceneSetupReady();

            Assert.NotNull(host.SceneSetupActing); // экрана сцены нет — предположение (S120)
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
            Assert.Equal(0, host.SceneSetupPoint);
            Assert.False(host.SceneSetupZoneAsked);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Points }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Круг 1 из 2 · центр" }, view.SceneSetupPassLineCalls);
            Assert.Equal(new[] { (1, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { "Точка 1 из 5" }, view.SceneSetupStatusCalls);
        }

        /// <summary>Имя места круга: лево, право, центр (T110af3b).</summary>
        [Fact]
        public void SceneSetupPlaceName_MapsPlaces()
        {
            Assert.Equal("лево", feature.SceneSetupPlaceName(SceneSetupPlace.Left));
            Assert.Equal("право", feature.SceneSetupPlaceName(SceneSetupPlace.Right));
            Assert.Equal("центр", feature.SceneSetupPlaceName(SceneSetupPlace.Center));
        }

        /// <summary>Зона места на шаге места: лево и право — от сдвига, центр — с гистерезисом (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupZoneEnter_UsesShiftAndHysteresis()
        {
            host.SceneSetupPlace = SceneSetupPlace.Left;
            Assert.True(feature.SceneSetupZoneEnter(0.40));
            Assert.False(feature.SceneSetupZoneEnter(0.39));
            host.SceneSetupPlace = SceneSetupPlace.Right;
            Assert.True(feature.SceneSetupZoneEnter(-0.40));
            Assert.False(feature.SceneSetupZoneEnter(-0.39));
            host.SceneSetupPlace = SceneSetupPlace.Center;
            Assert.True(feature.SceneSetupZoneEnter(0.30)); // сдвиг минус гистерезис
            Assert.False(feature.SceneSetupZoneEnter(0.31));
        }

        /// <summary>Зона приёма показов шире зоны входа на гистерезис (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupZoneAccept_WiderThanEnter()
        {
            host.SceneSetupPlace = SceneSetupPlace.Left;
            Assert.True(feature.SceneSetupZoneAccept(0.301));
            Assert.False(feature.SceneSetupZoneAccept(0.299));
            host.SceneSetupPlace = SceneSetupPlace.Right;
            Assert.True(feature.SceneSetupZoneAccept(-0.301));
            Assert.False(feature.SceneSetupZoneAccept(-0.299));
            host.SceneSetupPlace = SceneSetupPlace.Center;
            Assert.True(feature.SceneSetupZoneAccept(0.40));
            Assert.False(feature.SceneSetupZoneAccept(0.41));
        }

        /// <summary>Сколько осталось до зоны: нет человека — вся дистанция места (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupPlaceRemainingM_NullMeansFullDistance()
        {
            host.SceneSetupPlace = SceneSetupPlace.Left;
            Assert.Equal(0.40, feature.SceneSetupPlaceRemainingM(null), 9);
            Assert.Equal(0.30, feature.SceneSetupPlaceRemainingM(0.10), 9);
            host.SceneSetupPlace = SceneSetupPlace.Center;
            Assert.Equal(0.30, feature.SceneSetupPlaceRemainingM(null), 9); // сдвиг минус гистерезис
            Assert.Equal(0.0, feature.SceneSetupPlaceRemainingM(0.10), 9); // 0,10 внутри зоны центра — осталось 0
            Assert.Equal(0.20, feature.SceneSetupPlaceRemainingM(0.50), 9); // 0,50 снаружи: 0,50 − 0,30
        }

        /// <summary>«Осталось N см» округляется вверх до пяти сантиметров (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupPlaceRemainingText_RoundsUpToFiveCm()
        {
            Assert.Equal("Осталось 15 см", feature.SceneSetupPlaceRemainingText(0.123));
            Assert.Equal("Осталось 30 см", feature.SceneSetupPlaceRemainingText(0.30));
        }

        /// <summary>Демо-сдвиг в зону места: 0,60 м в стороны, центр без сдвига (S128, T110af3c).</summary>
        [Fact]
        public void SceneSetupDemoShiftM_TwentyCmPastZone()
        {
            Assert.Equal(0.60, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Left), 9);
            Assert.Equal(-0.60, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Right), 9);
            Assert.Equal(0.0, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Center), 9);
        }

        /// <summary>Кивок на «Точность низка» разрешён после задержки от открытия шага (S130, T110af3b).</summary>
        [Fact]
        public void SceneSetupAccuracyLowNodAllowed_AfterDelay()
        {
            host.SceneSetupAccuracyLowOpenedAt = double.NaN;
            Assert.False(feature.SceneSetupAccuracyLowNodAllowed());
            host.SceneSetupAccuracyLowOpenedAt = 10.0;
            host.SceneSetupClock = 11.4;
            Assert.False(feature.SceneSetupAccuracyLowNodAllowed());
            host.SceneSetupClock = 11.5;
            Assert.True(feature.SceneSetupAccuracyLowNodAllowed());
        }

        /// <summary>«Повторить настройку» не в шаге «Точность низка» ничего не делает (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetup_OnlyFromAccuracyLow()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;

            feature.RestartSceneSetup();

            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);
            Assert.Empty(view.SceneSetupStepCalls);
        }

        /// <summary>«Повторить настройку»: показы сброшены, шаг готовности, диагональ и активность сохранены (S113, T110s2).</summary>
        [Fact]
        public void RestartSceneSetup_ResetsToReady()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupAims.Add(Aim());
            host.SceneSetupRound = 2;

            feature.RestartSceneSetup();

            Assert.Empty(host.SceneSetupAims);
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupStage.Ready, host.SceneSetupStage);
            Assert.True(host.SceneSetupActive);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Ready }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { host.SceneSetupHintReady }, view.SceneSetupHintCalls);
        }

        /// <summary>«Сохранить как есть» без решённого экрана не в «Точность низка» ничего не делает: запись сцены не зовётся (S113, T110s2).</summary>
        [Fact]
        public void KeepSceneSetupAsIs_NeedsSolvedAndAccuracyLow()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = null;

            feature.KeepSceneSetupAsIs();

            Assert.True(double.IsNaN(host.Scene.CheckErrorM));
            Assert.Empty(view.SceneSetupStepCalls);
            Assert.Equal(0, sceneCheck.SaveSceneCalls);
        }

        /// <summary>«Сохранить как есть»: последний экран и среднее пишутся в сцену, запись сцены идёт у фичи проверки, шаг итога (S113, S126, T110ac).</summary>
        [Fact]
        public void KeepSceneSetupAsIs_WritesSceneAndShowsDone()
        {
            var solved = new ScreenPlane(new Vec3(0.0, 1.1, -2.0), 180.0, 0.0, 1.8, 1.0);
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = solved;
            host.SceneSetupLastMeanM = 0.03;

            feature.KeepSceneSetupAsIs();

            Assert.Equal(solved, host.Scene.Screen);
            Assert.Equal(SceneSettings.DefaultDiagonalIn, host.Scene.DiagonalIn, 9); // диагональ не выбрана — 65
            Assert.Equal(0.03, host.Scene.CheckErrorM, 9);
            Assert.Equal(1, sceneCheck.SaveSceneCalls); // запись сцены — владелец SceneCheckFeature (S110, T109s)
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Done }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Среднее смещение 3.0 см" }, view.SceneSetupResultCalls);
            Assert.Equal(new[] { "Сцена сохранена как есть" }, view.SceneSetupHintCalls);
        }

        /// <summary>Шаг итога: итог стоит с результатом и строкой состояния (S126, T110ac).</summary>
        [Fact]
        public void ShowSceneSetupDone_StandResultWithDoneStep()
        {
            host.SceneSetupClock = 2.0;

            feature.ShowSceneSetupDone("итог настройки", "результат");

            Assert.Equal(SceneSetupStage.Done, host.SceneSetupStage);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Done }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "итог настройки" }, view.SceneSetupHintCalls);
            Assert.Equal(new[] { "результат" }, view.SceneSetupResultCalls);
            Assert.Equal(new[] { (0, SetupTargets.Length) }, view.SceneSetupCounterCalls);
            Assert.Equal(new[] { "Кивните или нажмите «Готов»" }, view.SceneSetupStatusCalls);
        }

        /// <summary>Тик настройки вне своих условий часы не ведёт: заморожены, не активна, не PreGame, чужой экран (S112).</summary>
        [Fact]
        public void StepSceneSetup_GuardsBlockTick()
        {
            host.SceneSetupClock = 0.0;
            host.GesturesFrozenResult = true;
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);

            host.GesturesFrozenResult = false;
            host.SceneSetupActive = false;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);

            host.SceneSetupActive = true;
            host.StageResult = Stage.Play;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);

            host.StageResult = Stage.PreGame;
            view.CurrentScreenResult = PreGameScreen.Menu;
            feature.StepSceneSetup(0.5);
            Assert.Equal(0.0, host.SceneSetupClock);
        }

        /// <summary>Пауза «Поправка внесена…» кончилась: тик подаёт Elapsed и оставляет шаг
        /// прежним; действие строки (StartSecondRound) ведёт на место центра второго круга
        /// (S113, T110af3b).</summary>
        [Fact]
        public void StepSceneSetup_PauseEndsIntoSecondRoundPlaceCenter()
        {
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupRound = 1;
            host.SceneSetupPauseUntil = 1.0;

            feature.StepSceneSetup(1.5);

            Assert.Single(preGameFlow.Events);
            Assert.Equal(CommandKind.Elapsed, preGameFlow.Events[0].Kind);
            Assert.Null(preGameFlow.Events[0].TargetId);
            Assert.Equal(1.0, host.SceneSetupPauseUntil); // шаг прежний: движение делает действие строки
            Assert.Equal(1, host.SceneSetupRound);
            Assert.Equal(SceneSetupStage.Points, host.SceneSetupStage);

            feature.StartSecondRound(); // действие строки Elapsed шага Points, как зовёт его таблица

            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(2, host.SceneSetupRound);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Place }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Круг 2 из 2 · центр" }, view.SceneSetupPassLineCalls);
            // 0,40 − 0,10 в double больше 0,30 — округление вверх до пяти см даёт 35 (поведение сохранено)
            Assert.Equal(new[] { ("Вернитесь в центр", "Осталось 35 см") }, view.SceneSetupPlaceHintCalls);
        }

        /// <summary>Итог простоял свой срок: тик подаёт Elapsed и не закрывает настройку;
        /// действие строки (FinishSceneSetup) закрывает её и открывает меню (S126, T110ac).</summary>
        [Fact]
        public void StepSceneSetup_DoneStandsSceneSetupDoneSecThenMenuSelf()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Done;
            host.SceneSetupClock = 10.0;
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            feature.ShowSceneSetupDone("итог", "результат"); // срок: 10 + SceneSetupDoneSec
            host.SceneSetupClock = 10.0 + 4.5;
            view.ShowCalls.Clear();

            feature.StepSceneSetup(0.1);

            Assert.Single(preGameFlow.Events);
            Assert.Equal(CommandKind.Elapsed, preGameFlow.Events[0].Kind);
            Assert.True(host.SceneSetupActive); // шаг прежний: закрывает действие строки

            feature.FinishSceneSetup(); // действие строки Elapsed шага Done, как зовёт его таблица

            Assert.False(host.SceneSetupActive);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
        }

        /// <summary>Конец настройки экран меню не открывает, если настройка уже закрыта (S112).</summary>
        [Fact]
        public void FinishSceneSetup_ClosesOnlyFromSceneSetupScreen()
        {
            host.SceneSetupActive = true;
            view.CurrentScreenResult = PreGameScreen.Menu;
            feature.FinishSceneSetup();
            Assert.False(host.SceneSetupActive);
            Assert.Empty(view.ShowCalls);

            host.SceneSetupActive = true;
            view.CurrentScreenResult = PreGameScreen.SceneSetup;
            feature.FinishSceneSetup();
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
        }

        /// <summary>Выход из настройки: флаги сброшены, вид не трогается (T109t3, S124).</summary>
        [Fact]
        public void AbandonSceneSetup_ResetsFlagsOnly()
        {
            host.SceneSetupActive = true;
            host.SceneSetupPauseUntil = 5.0;

            feature.AbandonSceneSetup();

            Assert.False(host.SceneSetupActive);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Empty(view.SceneSetupStepCalls);
            Assert.Empty(view.ShowCalls);
        }

        /// <summary>Шаг места: подсказка «Осталось 40 см» без живого сенсора, строка круга с местом (S128, T110af3a).</summary>
        [Fact]
        public void BeginSceneSetupPlace_ShowsPlaceHintAndPassLine()
        {
            host.SceneSetupActive = true;
            host.SceneSetupRound = 1;

            feature.BeginSceneSetupPlace(SceneSetupPlace.Left);

            Assert.Equal(SceneSetupPlace.Left, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(new[] { PreGameChrome.SceneSetupStep.Place }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Круг 1 из 2 · лево" }, view.SceneSetupPassLineCalls);
            Assert.Equal(new[] { (host.SceneSetupPlaceTitleLeft, "Осталось 40 см") }, view.SceneSetupPlaceHintCalls);
            Assert.Equal(new[] { string.Empty }, view.SceneSetupStatusCalls);
        }

        /// <summary>Записывающая заглушка вида: собирает вызовы показа настройки сцены и 3D-сцены.</summary>
        private sealed class RecordingView : ISceneSetupView
        {
            public int ResetSetupDiagonalCalls;
            public readonly List<PreGameChrome.SceneSetupStep> SceneSetupStepCalls = new List<PreGameChrome.SceneSetupStep>();
            public readonly List<string> SceneSetupHintCalls = new List<string>();
            public readonly List<(int Shown, int Total)> SceneSetupCounterCalls = new List<(int, int)>();
            public readonly List<string> SceneSetupPassLineCalls = new List<string>();
            public readonly List<double> SceneSetupHoldCalls = new List<double>();
            public readonly List<int> SceneSetupPointCalls = new List<int>();
            public readonly List<string> SceneSetupResultCalls = new List<string>();
            public readonly List<(string Title, string Remaining)> SceneSetupPlaceHintCalls = new List<(string, string)>();
            public readonly List<string> SceneSetupStatusCalls = new List<string>();
            public double? SelectedSetupDiagonalStepResult = null;
            public string SceneSetupResultTextResult = string.Empty;
            public readonly List<SceneSettings> SetSceneCalls = new List<SceneSettings>();
            public readonly List<PreGameScreen> ShowCalls = new List<PreGameScreen>();
            public PreGameScreen CurrentScreenResult = PreGameScreen.Login;

            public void ResetSetupDiagonal()
            {
                ResetSetupDiagonalCalls++;
            }

            public void SetSceneSetupStep(PreGameChrome.SceneSetupStep step)
            {
                SceneSetupStepCalls.Add(step);
            }

            public void SetSceneSetupHint(string text)
            {
                SceneSetupHintCalls.Add(text);
            }

            public void SetSceneSetupCounter(int shown, int total)
            {
                SceneSetupCounterCalls.Add((shown, total));
            }

            public void SetSceneSetupPassLine(string text)
            {
                SceneSetupPassLineCalls.Add(text);
            }

            public void SetSceneSetupHold(double progress)
            {
                SceneSetupHoldCalls.Add(progress);
            }

            public void SetSceneSetupPoint(int index)
            {
                SceneSetupPointCalls.Add(index);
            }

            public void SetSceneSetupResult(string text)
            {
                SceneSetupResultCalls.Add(text);
            }

            public void SetSceneSetupPlaceHint(string title, string remaining)
            {
                SceneSetupPlaceHintCalls.Add((title, remaining));
            }

            public void SetSceneSetupStatus(string text)
            {
                SceneSetupStatusCalls.Add(text);
            }

            public double? SelectedSetupDiagonalStep => SelectedSetupDiagonalStepResult;

            public string SceneSetupResultText => SceneSetupResultTextResult;

            public void SetScene(SceneSettings scene)
            {
                SetSceneCalls.Add(scene);
            }

            public void Show(PreGameScreen screen, string? remeasureProfileId = null)
            {
                ShowCalls.Add(screen);
            }

            public PreGameScreen CurrentScreen => CurrentScreenResult;

            public SceneCanvas Scene3dCanvas => null!; // UpdateScene3d без окна не проверяется
        }

        /// <summary>Записывающая заглушка окна: общее состояние и константы области — те же значения, что в MainWindow.</summary>
        private sealed class RecordingHost : ISceneSetupHost
        {
            public readonly List<string> SayDebugCalls = new List<string>();
            public int SolveSceneSetupCalls;
            public ReconstructedPose? NearestPoseForGesturesResult = null;
            public Stage StageResult = Stage.PreGame;
            public PlayerSession? SessionResult = null;
            public bool GesturesFrozenResult;
            public SceneSettings SceneState = SceneSettings.Empty;
            public ReconstructedPose? GestureDemoPoseResult = null;

            public (double U, double V)[] SceneSetupTargets { get; } = SetupTargets;
            public double SetupPlaceSettleSec => 1.0;
            public int SetupMaxRounds => 2;
            public double AccuracyLowNodDelaySec => 1.5;
            public double SceneSetupDoneSec => 4.0;
            public double SceneSetupPauseSec => 4.0;
            public string SceneSetupHintDiagonal => "Выберите диагональ телевизора";
            public string SceneSetupHintReady => "Встаньте на своё место, лицом к телевизору. Показы делаются три раза: отсюда, затем на шаг влево и на шаг вправо.";
            public string SceneSetupHintRetry => "Не получилось, покажите на точки ещё раз";
            public string SceneSetupPlaceTitleLeft => "Сместитесь на шаг влево";
            public string SceneSetupPlaceTitleRight => "Сместитесь на шаг вправо";
            public string SceneSetupPlaceTitleCenter => "Вернитесь в центр";
            public string SceneSetupZoneReturnLeft => "Вернитесь на шаг влево";

            public void SayDebug(string line)
            {
                SayDebugCalls.Add(line);
            }

            public void SolveSceneSetup()
            {
                SolveSceneSetupCalls++;
            }

            public ReconstructedPose? NearestPoseForGestures()
            {
                return NearestPoseForGesturesResult;
            }

            public Stage Stage => StageResult;

            public PlayerSession? Session => SessionResult;

            public bool GesturesFrozen => GesturesFrozenResult;

            public SceneSettings Scene { get => SceneState; set => SceneState = value; }

            public Grid Shell => null!; // драйверам снимков нужна игровая площадь — без окна не проверяются

            public ReconstructedPose? GestureDemoPose { get => GestureDemoPoseResult; set => GestureDemoPoseResult = value; }

            public bool SceneSetupActive { get; set; }

            public SceneSetupStage SceneSetupStage { get; set; } = SceneSetupStage.Diagonal;

            public double? SceneSetupDiagonal { get; set; }

            public List<ScreenAim> SceneSetupAims { get; } = new List<ScreenAim>();

            public List<ScreenAim> SceneSetupPassAims { get; } = new List<ScreenAim>();

            public int SceneSetupRound { get; set; } = 1;

            public SceneSetupPlace SceneSetupPlace { get; set; } = SceneSetupPlace.Center;

            public int SceneSetupPoint { get; set; }

            public ScreenPlane? SceneSetupActing { get; set; }

            public ScreenPlane? SceneSetupSolved { get; set; }

            public double SceneSetupLastMeanM { get; set; } = double.NaN;

            public double SceneSetupLastDeviationM => double.NaN; // решатель в тестах подставной, отклонения нет (T111f4d, часть b2)

            public double SceneSetupCenterX { get; set; } = double.NaN;

            public double SceneSetupCenterZ { get; set; } = double.NaN;

            public List<(double X, double Z)> SceneSetupCenterSamples { get; } = new List<(double, double)>();

            public bool SceneSetupZoneAsked { get; set; }

            public double SceneSetupAccuracyLowOpenedAt { get; set; } = double.NaN;

            public double SceneSetupPauseUntil { get; set; } = -1.0;

            public double SceneSetupClock { get; set; }
        }

        /// <summary>Записывающая заглушка фичи быстрой проверки: запись сцены настройкой считается;
        /// остальные члены поверхности (правило 9, T111f5b3) настройка не зовёт.</summary>
        private sealed class CheckActionsStub : ISceneCheckActions
        {
            public int SaveSceneCalls;

            public bool SceneCheckActive { get; set; }

            public double SceneCheckDoneUntil { get; set; }

            public void SaveScene()
            {
                SaveSceneCalls++;
            }

            public void OpenSceneCheckAfterLogin()
            {
            }

            public void CalibrateSceneFromRitual(DanceLab.Capture.SceneInfo? frameScene)
            {
            }
        }
    }
}
