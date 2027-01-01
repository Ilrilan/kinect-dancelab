// T111f8sl18: тесты раундов и исходов решателя SceneSetupRoundSteps — второй круг после паузы
// (T111f4d b1), пауза круга, повтор показов, следующее место, итоги и «Точность низка»
// (T111f4d b2, S113, S126, S130) на подставном окне и виде. T112s-b12-b: целевой шаг
// методы принимают параметром из To строки таблицы (SceneSetupFlowSteps), писатель этапа
// подменён заглушкой с тем же разбором имени, что у фичи.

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
            placeStep = new SceneSetupPlaceStep(host, view, null, new SceneSetupShowAccept(0.5, 3.0), flow, roundState, EnterTestStep);
            step = new SceneSetupRoundSteps(host, view, roundState, placeStep, sceneCheck, EnterTestStep);
        }

        /// <summary>Подмена писателя этапа с тем же разбором имени, что у EnterStep фичи:
        /// стадию и шаг вида ставит по имени из ребра таблицы (T112s-b12-b).</summary>
        private void EnterTestStep(string step)
        {
            host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);
            view.SetSceneSetupStep((SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step));
        }

        /// <summary>Пока пауза не кончилась, второй круг не начинается (T111f4d, часть b1).</summary>
        [Fact]
        public void StartSecondRound_GatedByPauseOver()
        {
            host.SceneSetupPauseUntil = -1.0;
            host.SceneSetupClock = 9.0;

            step.StartSecondRound(SceneSetupFlowSteps.SecondRoundTo());

            Assert.Equal(1, host.SceneSetupRound);
            Assert.Empty(view.Steps);
        }

        /// <summary>Пауза кончилась: круг второй, место центра, шаг места на экране (T111f4d b1; S113, T110af3b).</summary>
        [Fact]
        public void StartSecondRound_AfterPause_GoesToCenterPlace()
        {
            host.SceneSetupPauseUntil = 2.0;
            host.SceneSetupClock = 2.0;

            step.StartSecondRound(SceneSetupFlowSteps.SecondRoundTo());

            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(2, host.SceneSetupRound);
            Assert.Equal(SceneSetupPlace.Center, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupStep.Place }, view.Steps);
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
            step.BeginSceneSetupRetry(SceneSetupFlowSteps.RetryTo());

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
            step.BeginNextSceneSetupPlace(SceneSetupFlowSteps.PlaceTo());
            Assert.Equal(SceneSetupPlace.Left, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);

            host.SceneSetupPlace = SceneSetupPlace.Left;
            step.BeginNextSceneSetupPlace(SceneSetupFlowSteps.PlaceTo());
            Assert.Equal(SceneSetupPlace.Right, host.SceneSetupPlace);
            Assert.Equal(new[] { SceneSetupStep.Place, SceneSetupStep.Place }, view.Steps);
        }

        /// <summary>Итог после сохранения: «Сцена настроена» со средним смещением, срок итога на часах (S126, T110ac).</summary>
        [Fact]
        public void ShowSceneSetupSolved_ShowsDoneWithMean()
        {
            host.SceneSetupLastMeanM = 0.5;
            host.SceneSetupClock = 3.0;

            step.ShowSceneSetupSolved(SceneSetupFlowSteps.SolvedDoneTo());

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

            step.BeginSceneSetupAccuracyLow(SceneSetupFlowSteps.AccuracyLowTo());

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
            step.KeepSceneSetupAsIs(SceneSetupFlowSteps.SolvedDoneTo());

            Assert.Equal(0, sceneCheck.SaveSceneCalls);

            host.SceneSetupStage = SceneSetupStage.AccuracyLow;
            host.SceneSetupSolved = null;
            step.KeepSceneSetupAsIs(SceneSetupFlowSteps.SolvedDoneTo());

            Assert.Equal(0, sceneCheck.SaveSceneCalls); // решатель не сошёлся: сохранять нечего
        }
    }
}
