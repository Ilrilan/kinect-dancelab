// T111f5b (+ T111f3-lite): безоконная проверка фичи «ход танца» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IAttemptView и IAttemptHost; после вызова метода фичи заглушки записали ожидаемые
// вызовы вида и окна; шесть признаков хода с задачи C1c-1 изменения автомата (specs/player/
// trial-architecture-change.md) выводятся из шага (AttemptFlags), тест ставит шаг двойнику потока.
// Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF),
// окно не создаётся; команды IAttemptActions — факты 13-18.
//
// Методы, работающие с медиа, устройствами и таймерами, без окна не проверяются: StepVideoFrame,
// UpdateVideoFrame, UpdateLive (ход живого игрока и Duo-ветка), UpdateLiveDuo (через host),
// StepUserBody, ResetBodyCalibration (сброс калибровки сенсора), LegHudLine (текст статуса
// калибровки; сбор калибровки — тип BodyCalibration, его факты в BodyCalibrationTests),
// UpdateGameChrome и
// RefreshPauseCameraScreens (открытие экранов ракурсов на паузе), ResumeFromPause и TogglePlay
// и PlayOrResume (носитель: media.Play/Pause/Position), FinishPlayback (конец носителя),
// StartAttempt (пуск носителя и отсчёт по таймеру окна), FinalToTracks (переход из итога),
// HideFinalOverlay (вызывается в проверенных путях как побочный эффект), RestartFromZero
// (носитель: Stop/Play/Close и переоткрытие; его конец без носителя покрыт фактами 6 и 7:
// действия PrepareEnd и CountdownEnd), UpdateStopPoseTick (тик позы остановки на кадрах
// трекера; срабатывание подаёт событие в автомат, факты в AttemptEventTests), UpdateStartGateTick полный путь
// (сравнение кадров сенсора по тикам — с T111f8h в StartGateWatcherTests; фича здесь покрывает
// StartGateWanted, сброс удержания и команды хода через ожидание). Показ отладочного слоя (T111f5e) проверяется записями
// заглушки вида: SetHud, SetCountdown, SetCountdownOverlay, SetPlayButton, SetFinalCard,
// SetFinalCardVisible.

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
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{

    /// <summary>Фича «ход танца» без окна (T111f5b): меню паузы, отсчёт, ожидание позы, поза
    /// остановки; состояние — в заглушке окна.</summary>
    public class AttemptFeatureTests
    {
        /// <summary>Пустой канонический кадр для подставных проверок ожидания позы (24 числа —
        /// по три на восемь костей, восемь пометок валидности).</summary>
        private static CanonicalFrame EmptyFrame() => new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);

        // Поверхности чужих фич этой попытки (правило 9, T111f5b3-2): без WPF — создаются вне STA.
        private StubAttemptCard card = null!;
        private StubAttemptMedia media = null!;
        private StubAttemptHistory history = null!;
        private StubAttemptLogin login = null!;
        private StubAttemptViews views = null!;
        private StubAttemptScene scene = null!;

        /// <summary>Двойник поверхности событий попытки (T111f3b4): фича получает его
        /// в конструкторе, поданные события здесь никто не читает.</summary>
        private StubAttemptFlow flow = null!;

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private void Run(Action<AttemptFeature, StubAttemptView, StubAttemptHost> body)
        {
            card = new StubAttemptCard();
            media = new StubAttemptMedia();
            history = new StubAttemptHistory();
            login = new StubAttemptLogin();
            views = new StubAttemptViews();
            scene = new StubAttemptScene();
            flow = new StubAttemptFlow();
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => card, () => media, () => history, () => login,
                    () => views, () => scene, flow);
                body(feature, view, host);
            });
        }

        /// <summary>Факт 1: меню паузы (S103) — вид получил свой текст паузы (S148, T110y1b) и команду
        /// открытия; закрытие текст не меняет. Признак «меню открыто» выводится из шага автомата,
        /// который ставит автомат строкой до действия (C1c-1).</summary>
        [Fact]
        public void SetPauseMenu_Open_SetsStateHintAndView()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.PauseMenu; // меню паузы на ступени Play: шаг ставит автомат строкой Pause до действия
                feature.SetPauseMenu(true);
                Assert.True(feature.PauseMenuOpen); // признак выводится из шага автомата (AttemptFlags)
                Assert.Equal(new[] { "SetPauseMenuHint подсказка паузы", "SetPauseMenu True" }, view.Calls);

                view.Calls.Clear();
                flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия: меню закрыто
                feature.SetPauseMenu(false);
                Assert.False(feature.PauseMenuOpen);
                Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls);
            });
        }

        /// <summary>Факт 2: закрытие экранов ракурсов паузы (S148, T109le) — прямой вызов вида.</summary>
        [Fact]
        public void ClosePauseCameraScreens_ForwardsToView()
        {
            Run((feature, view, _) =>
            {
                feature.ClosePauseCameraScreens();
                Assert.Equal(new[] { "ClosePauseCameraScreens" }, view.Calls);
            });
        }

        /// <summary>Факт 3: ожидание начальной позы включается при суррогате сессии (S104, T109zg)
        /// и не включается без сессии и суррогатов.</summary>
        [Fact]
        public void StartGateWanted_SessionSurrogate()
        {
            Run((feature, _, host) =>
            {
                Assert.False(feature.StartGateWanted());
                host.StartGateSessionDemo = true;
                Assert.True(feature.StartGateWanted());
                host.StartGateSessionDemo = false;
                host.StartGateDemoFrame = EmptyFrame();
                Assert.True(feature.StartGateWanted());
            });
        }

        /// <summary>Факт 4: интервалы позы остановки без записи пусты (контракт «Замер по
        /// каталогу»); часы внутри заданного интервала распознаются как эталонные (S101).
        /// Владелец интервалов — StopPoseWatcher во фиче (T111f8c): тест читает и подставляет
        /// через приведение фичи к IAttemptActions.</summary>
        [Fact]
        public void StopPoseIntervals_EmptyWithoutTrack_InReferenceByWindow()
        {
            Run((feature, _, _) =>
            {
                feature.RecomputeStopPoseIntervals();
                var actions = (IAttemptActions)feature;
                Assert.Empty(actions.StopPoseIntervals);
                Assert.False(feature.InReferenceStopPose(1.0));

                actions.SetStopPoseIntervals(new List<(double FromSec, double ToSec)> { (0.5, 2.0) });
                Assert.True(feature.InReferenceStopPose(0.5));
                Assert.True(feature.InReferenceStopPose(2.0));
                Assert.False(feature.InReferenceStopPose(2.1));
                Assert.False(feature.InReferenceStopPose(0.4));
            });
        }

        // Факт 5 (игрока нет в кадре в ожидании начальной позы (S105) — место сброшено,
        // подсказка «Войдите в кадр целиком») с T111f8h проверяется на наблюдателе
        // StartGateWatcher в StartGateWatcherTests: StartGatePlayerReady ушла из фичи.

        /// <summary>Факт 6: конец отсчёта «Приготовиться» действием PrepareEnd (S102): отсчёт и
        /// плашка уходят, продолжение с места (носителя нет: пуск всё равно снимает паузу носителя,
        /// звук не идёт, счётчики и кнопка обновлены); отметку «Приготовиться» снимает шаг: строка
        /// ведёт автомат в Playing до действия (C1c-1).</summary>
        [Fact]
        public void PrepareEnd_AfterPrepareCountdown_ClearsState()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.Prepare; // шёл отсчёт «Приготовиться»: шаг даёт признак
                Assert.True(feature.ResumeCountdown);
                flow.Step = PlaySteps.Playing; // строка PrepareEnd ведёт в Playing до действия: отметку снимает шаг
                host.CarrierStateValue.Halted = true;
                feature.CountdownRemaining = 1;
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет действие (S102)
                feature.PrepareEnd();
                Assert.False(feature.ResumeCountdown);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.False(feature.Paused); // носителя нет: пуск всё равно снимает паузу носителя (ResumeCarrier)
                Assert.Contains("ShowCountdown null", view.Calls);
                Assert.Contains("ShowPrepare null", view.Calls);
            });
        }

        /// <summary>Факт 7: конец отсчёта попытки действием CountdownEnd (S14): рестарт с нуля
        /// без носителя — финал спрятан, счёт сброшен, пауза снята, кнопка «Плей»; отметки отката
        /// нет: строка ведёт автомат в Playing до действия (C1c-1).</summary>
        [Fact]
        public void CountdownEnd_AttemptRestart_ResetsAndPlays()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.Final; // финал показан: шаг итога окно ставит после ShowFinalOverlay (B7c)
                feature.ShowFinalOverlay(); // рестарт его прячет (T20)
                host.CarrierStateValue.Halted = false;
                feature.CountdownRemaining = 1;
                view.Calls.Clear();
                flow.Step = PlaySteps.Playing; // строка CountdownEnd ведёт в Playing до действия: признак итога снят
                feature.CountdownEnd();
                Assert.False(feature.FinalShown);
                Assert.False(feature.Paused);
                Assert.True(double.IsNaN(host.SoloBodyValue.LastScoredT));
                Assert.Equal(0, host.SoloBodyValue.CoverageCount);
                Assert.Contains("SetFinalCardVisible False", view.Calls); // HideFinalOverlay: карточка скрыта
                Assert.Contains("ShowFinal null null null", view.Calls);
                Assert.Contains("AppendAttemptsForAll False", history.Calls); // прерванная попытка в историю (trial-history, поверхность истории T111f5b3-2)
                Assert.Contains("SetPlaying True", view.Calls);
                Assert.Contains("SetPaused False", view.Calls);
                Assert.Contains("SetPlayButton False", view.Calls); // трек идёт: кнопка «⏸ Пауза»
                Assert.Contains("SetStopPoseHold False 0", view.Calls); // ResetStopPoseTrackers на рестарте
            });
        }

        /// <summary>Факт 8: сброс трекеров позы остановки (S107, T110p) — удержание начинается
        /// заново, индикатор скрыт.</summary>
        [Fact]
        public void ResetStopPoseTrackers_ResetsAndHidesIndicator()
        {
            Run((feature, view, host) =>
            {
                feature.ResetStopPoseTrackers();
                Assert.Equal(StopPoseState.None, host.StopPoseTrackersValue[0].State);
                Assert.Equal(StopPoseState.None, host.StopPoseTrackersValue[1].State);
                Assert.Contains("SetStopPoseHold False 0", view.Calls);
            });
        }

        /// <summary>Факт 9: строка состояния HUD без сессии (S30) — вид получил «без сенсора»
        /// и время; в отладке HUD и есть строка состояния (T111f5e: показ через IAttemptView).</summary>
        [Fact]
        public void UpdateHud_NoSession_RecordsHudText()
        {
            Run((feature, view, _) =>
            {
                feature.UpdateHud(75.0);
                Assert.Equal(new[] { "SetHud без сенсора | Время: 01:15" }, view.Calls);
            });
        }

        /// <summary>Факт 10: полный отсчёт заново действием RestartCountdown (S14, T109m5) —
        /// длительность берётся из «Отсчёта» окна (индекс 1 — 4 с), вид получил число секунд, оверлей отладки виден вне игры.</summary>
        [Fact]
        public void RestartCountdown_RecordsCountdownAndOverlay()
        {
            Run((feature, view, host) =>
            {
                host.CountdownIndexValue = 1;
                feature.RestartCountdown();
                Assert.Equal(4, feature.CountdownRemaining);
                Assert.Contains("SetCountdown 4", view.Calls);
                Assert.Contains("SetCountdownOverlay True", view.Calls); // отладка: оверлей виден
                Assert.Contains("ShowCountdown 4", view.Calls); // игровой слой
            });
        }

        /// <summary>Факт 11: кнопка «Плей/Пауза» синхронна состоянию (S102) — на паузе вид получил
        /// подпись «▶ Плей» (SetPlayButton True) и признаки остановленного трека.</summary>
        [Fact]
        public void UpdatePlayButton_RecordsButtonAndChrome()
        {
            Run((feature, view, host) =>
            {
                host.CarrierStateValue.Halted = true;
                feature.UpdatePlayButton();
                Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            });
        }

        /// <summary>Факт 12: итог без оценки в отладке (S28) — отладочная карточка получила титул
        /// «Трек закончен», «без оценки» (размер 40) и видима; игровой слой получил ShowFinal.</summary>
        [Fact]
        public void ShowFinalOverlay_NoScore_DebugRecordsCard()
        {
            Run((feature, view, host) =>
            {
                feature.ShowFinalOverlay();
                Assert.False(feature.FinalShown); // признак итога выводится из шага: вид показал тело, шаг ставит окно после ShowFinalOverlay (B7c, C1c-1)
                flow.Step = PlaySteps.Final; // окно ставит шаг итога проверкой IGameChecks.StagePlay
                Assert.True(feature.FinalShown);
                Assert.Contains("SetFinalLayout False", view.Calls); // вариант вдвоём не показывать (T107d)
                Assert.Contains("SetFinalCard Трек закончен без оценки Сенсор не видел танцора, итог не накоплен. | «Старт» или Space: попытка заново. 40", view.Calls);
                Assert.Contains("SetFinalCardVisible True", view.Calls); // отладка: карточка видна
                Assert.Contains("ShowFinal Трек закончен без оценки Сенсор не видел танцора, итог не накоплен. | «Старт» или Space: попытка заново.", view.Calls);
            });
        }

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

        /// <summary>Факт 19: поверхность карточки записи (T111f5b3-2) — «К трекам» с финала зовёт
        /// Card.BackToLibrary на прежнем месте: после прятанья финальной карточки.</summary>
        [Fact]
        public void FinalToTracks_CallsCardBackToLibrary()
        {
            Run((feature, view, host) =>
            {
                feature.ShowFinalOverlay();
                view.Calls.Clear();
                feature.FinalToTracks();
                Assert.Contains("SetFinalCardVisible False", view.Calls); // HideFinalOverlay на прежнем месте (T20)
                Assert.Equal(new[] { "BackToLibrary" }, card.Calls); // «К трекам» — поверхность карточки (S66, T70)
            });
        }

        /// <summary>Факт 20: поверхность носителей (T111f5b3-2) — конец показа зовёт
        /// Media.EndPreview на прежнем месте (ветка показа конца носителя, S106).</summary>
        [Fact]
        public void FinishPlayback_InPreview_CallsMediaEndPreview()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
                host.ClockSecondsValue = 12.5;
                feature.FinishPlayback();
                Assert.Equal(new[] { "EndPreview True 12.5" }, media.Calls); // конец показа (S106, T109o2)
            });
        }

        /// <summary>Факт 21: поверхность носителей, позиция (T111f5b3-2) — диагностика позы
        /// остановки (действие PauseByStopPose, B3) берёт позицию носителя Media.Pos на прежнем месте.</summary>
        [Fact]
        public void PauseByStopPose_CallsMediaPosForDiag()
        {
            Run((feature, view, host) =>
            {
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет действие (S102)
                feature.PauseByStopPose(0);
                Assert.Contains("Pos", media.Calls); // RestartDiag("поза-остановки", "clock=" + Pos())
            });
        }

        /// <summary>Факт 22: поверхность ракурсов (T111f5b3-2) — экраны ракурсов паузы берут
        /// положения и номера камер у ракурсов на прежнем месте (S148).</summary>
        [Fact]
        public void PauseCameraOpen_CallsViewsSurfaces()
        {
            Run((feature, view, host) =>
            {
                host.UiModeValue = UiMode.Game;
                host.CarrierStateValue.Halted = true;
                feature.PauseCameraOpen(); // действие строки (B5); совместимый вход OpenPauseCameraScreens снят в B7c
                Assert.Contains("CardViewCameras", views.Calls);
                Assert.Equal(2, views.Calls.Count(c => c.StartsWith("CameraNumber"))); // текущий и второй ракурс
                Assert.Contains("OpenPauseCamera", view.Calls);
            });
        }

        /// <summary>Факт 22а (B5): условие CameraScreensOnPlay только читает: в игре на ступени
        /// Play с открытым носителем — да; с закрытым носителем и вне игры — нет (S103, T109le3).</summary>
        [Fact]
        public void CameraScreensOnPlay_GamePlayMediaOk_True_Otherwise_False()
        {
            Run((feature, view, host) =>
            {
                host.UiModeValue = UiMode.Game;
                host.CarrierStateValue.MediaOk = true;
                Assert.True(feature.CameraScreensOnPlay()); // игра, ступень Play, носитель открыт

                host.CarrierStateValue.MediaOk = false;
                Assert.False(feature.CameraScreensOnPlay()); // носитель закрыт

                host.UiModeValue = UiMode.Debug;
                host.CarrierStateValue.MediaOk = true;
                Assert.False(feature.CameraScreensOnPlay()); // вне игры
            });
        }

        /// <summary>Факт 23: поверхность сцены (T111f5b3-2) — строка HUD пола берётся у сцены
        /// на прежнем месте: до ветки «без сенсора» (S15, S30).</summary>
        [Fact]
        public void UpdateHud_CallsSceneFloorHudLine()
        {
            Run((feature, view, host) =>
            {
                feature.UpdateHud(75.0);
                Assert.Equal(new[] { "FloorHudLine" }, scene.Calls); // S15: строка пола у сцены
                Assert.Contains("без сенсора", view.Calls[0]);
            });
        }
    }
}
