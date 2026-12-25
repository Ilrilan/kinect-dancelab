// Разборка T111f8u21: общие помощники исходного AttemptFeatureTests.cs.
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
    public partial class AttemptFeatureTests
    {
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
    }
}
