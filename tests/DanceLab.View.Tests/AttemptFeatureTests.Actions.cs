// Группа «Actions» файла AttemptFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку AttemptFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    public partial class AttemptFeatureTests
    {
        // --- Команды хода танца IAttemptActions (T111f3-lite): фича реализует интерфейс явно,
        // чужие фичи и окно зовут команды вместо записей флагов — факт на каждую команду. ---

        /// <summary>Факт 13: чтение CarrierHalted и Hold — носитель ставится командой, читается тем же
        /// интерфейсом; признак паузы вне ступени Play равен данным носителя (C1c-2).</summary>
        [Fact]
        public void AttemptActions_CarrierHaltedRead_AndHold()
        {
            Run((feature, _, host) =>
            {
                IAttemptActions actions = feature;
                Assert.False(actions.CarrierHalted);
                actions.Hold();
                Assert.True(actions.CarrierHalted);
                Assert.True(host.CarrierStateValue.Halted); // данные носителя
                Assert.True(feature.Paused); // вне ступени Play признак паузы читает данные носителя
            });
        }

        /// <summary>Факт 14: ResetForNewRecord (T111f3-lite) — пауза снята, меню паузы закрыто, таймер
        /// остановлен, трекеры позы остановки сброшены; отметка отката и отсчёт «Приготовиться» —
        /// признаки шага автомата (C1c-1), метод их не пишет.</summary>
        [Fact]
        public void AttemptActions_ResetForNewRecord()
        {
            Run((feature, view, host) =>
            {
                IAttemptActions actions = feature;
                feature.SetPauseMenu(true); // меню открыто: загрузка записи его закрывает (S103)
                host.CarrierStateValue.Halted = true;
                host.CountdownTimerValue.Start(); // загрузка во время отсчёта: его конец не должен запустить трек (S102)
                view.Calls.Clear();
                actions.ResetForNewRecord();
                Assert.False(feature.Paused);
                Assert.False(host.CountdownTimerValue.IsEnabled);
                Assert.Equal(new[] { "SetPauseMenu False", "SetStopPoseHold False 0" }, view.Calls);
            });
        }

        /// <summary>Факт 15: LeaveToPreGame (T111f3-lite) — ожидание начальной позы и режим показа
        /// закрыты автоматом до действия (C1c-1: оба признака выводятся из шага), меню паузы и экраны
        /// ракурсов закрыты, вид показа снят.</summary>
        [Fact]
        public void AttemptActions_LeaveToPreGame()
        {
            Run((feature, view, _) =>
            {
                IAttemptActions actions = feature;
                flow.Step = PlaySteps.WaitStartPose; // «Старт» через ожидание начальной позы (S104): шаг ставит автомат
                Assert.True(feature.StartGate);
                flow.Step = PlaySteps.Preview; // показ шёл
                view.Calls.Clear();
                flow.Step = string.Empty; // «К трекам»: автомат уже ушёл со ступени Play до действия, оба признака ложны
                actions.LeaveToPreGame();
                Assert.False(feature.StartGate);
                Assert.False(feature.PreviewMode);
                Assert.Contains("SetPreview False", view.Calls); // вид показа снят
                Assert.Contains("SetPauseMenu False", view.Calls);
                Assert.Contains("ClosePauseCameraScreens", view.Calls);
            });
        }

        /// <summary>Факт 16: BeginPreview и PreviewEnded (T111f3-lite) — финал, меню, отсчёт
        /// «Приготовиться» и трекеры сброшены, подпись отсчёта скрыта, носитель с нуля; режим показа
        /// включён и выключен: вход в показ пишет шаг Preview до тела, снятие — автомат до действия (C1c-1).</summary>
        [Fact]
        public void AttemptActions_BeginPreview_AndPreviewEnded()
        {
            Run((feature, view, host) =>
            {
                IAttemptActions actions = feature;
                feature.SetPauseMenu(true); // меню паузы открыто: показ его закрывает
                feature.CountdownRemaining = 4;
                view.Calls.Clear();
                actions.BeginPreview();
                Assert.True(feature.PreviewMode);
                Assert.False(feature.ResumeCountdown);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.False(feature.Paused); // носителя нет: рестарт снял паузу, часы резерва с нуля
                Assert.Contains("SetCountdownOverlay False", view.Calls); // скрытие подписи отсчёта
                Assert.Contains("ShowCountdown null", view.Calls);
                Assert.Contains("ShowPrepare null", view.Calls);
                Assert.Contains("SetPreview True", view.Calls);
                Assert.Contains("SetStopPoseHold False 0", view.Calls); // ResetStopPoseTrackers
                view.Calls.Clear();
                flow.Step = string.Empty; // автомат уже ведёт на экран после показа: признак показа снят до действия (C1c-1)
                actions.PreviewEnded();
                Assert.False(feature.PreviewMode);
                Assert.Equal(new[] { "SetPreview False" }, view.Calls);
            });
        }

        /// <summary>Факт 17: ResumeOrHold (T111f3-lite) — носитель открылся после смены ракурса:
        /// resume true снимает паузу, false ставит.</summary>
        [Fact]
        public void AttemptActions_ResumeOrHold()
        {
            Run((feature, _, host) =>
            {
                IAttemptActions actions = feature;
                host.CarrierStateValue.Halted = true;
                actions.ResumeOrHold(resume: true);
                Assert.False(feature.Paused);
                actions.ResumeOrHold(resume: false);
                Assert.True(feature.Paused);
            });
        }

        /// <summary>Факт 18: HoldAtZero (T111f3-lite) вне ступени Play — истина на экране показа, ложь вне
        /// их; носитель держится на нуле. На ступени Play обработчик открытия носителя зовёт операцию
        /// «применить шаг к носителю» (C1c-2): на шаге ожидания носитель стоит, на шаге игры идёт,
        /// в показе следует данным носителя.</summary>
        [Fact]
        public void AttemptActions_HoldAtZero_AndApplyStepToCarrier()
        {
            Run((feature, _, host) =>
            {
                IAttemptActions actions = feature;
                Assert.False(actions.HoldAtZero(previewScreenOpen: false));
                Assert.False(feature.Paused);
                Assert.True(actions.HoldAtZero(previewScreenOpen: true)); // экран предложения/«Показ закончен»
                Assert.True(feature.Paused);

                flow.Step = PlaySteps.WaitStartPose; // ожидание начальной позы (S104): шаг ставит автомат
                Assert.True(actions.ApplyStepToCarrier()); // ожидание держит носитель на нуле
                Assert.True(feature.Paused);
                Assert.True(host.CarrierStateValue.Halted); // данные носителя
                Assert.True(actions.ApplyStepToCarrier()); // идемпотентность: повтор на том же шаге даёт тот же ответ

                host.CarrierStateValue.Halted = true; // данные нарочно противоположны шагу: на шаге игры читается шаг
                flow.Step = PlaySteps.Playing;
                Assert.False(actions.ApplyStepToCarrier()); // игра: носитель пущен с текущего места
                Assert.False(host.CarrierStateValue.Halted);

                host.CarrierStateValue.Halted = true; // показ: носитель стоит по данным носителя, шаг их не задаёт
                flow.Step = PlaySteps.Preview;
                Assert.True(actions.ApplyStepToCarrier());
            });
        }
    }
}
