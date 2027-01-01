// T111f5b: безоконная проверка фичи «настройка сцены» (specs/player/architecture.md,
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
    /// <summary>Фича «настройка сцены», без окна: шаги полной настройки, места и зоны, границы
    /// зон приёма, «Точность низка», итог, автоуход, запись сцены через фичу проверки
    /// (S112, S113, S120, S126, S128, S130, T109t2, T109t3, T110s2, T110af3b).</summary>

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
    public partial class SceneSetupFeatureTests
    {
        /// <summary>Открытие полной настройки: сбросы, шаг диагонали, счётчик «0 из 5», экран настройки (S112, T109t2).</summary>
        [Fact]
        public void StartSceneSetup_ResetsStateAndOpensDiagonalStep()
        {
            feature.StartSceneSetup(SceneSetupFlowSteps.EntryTo()); // T112s-b12-a: шаг из To строки входа таблицы

            Assert.True(host.SceneSetupActive);
            Assert.Equal(SceneSetupStage.Diagonal, host.SceneSetupStage);
            Assert.Equal(1, view.ResetSetupDiagonalCalls);
            Assert.Equal(new[] { SceneSetupStep.Diagonal }, view.SceneSetupStepCalls);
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

            feature.StartSceneSetup(SceneSetupFlowSteps.EntryTo()); // T112s-b12-a: шаг из To строки входа таблицы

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
    }
}
