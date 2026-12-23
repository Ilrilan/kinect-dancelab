// T111f3b4: безоконная проверка событий попытки (specs/player/trial-play-states.md,
// «Поверхность хода фичи попытки»): удержание начальной позы подаёт StartPoseHeld (фича сама
// отсчёт не запускает), действие CountdownRestart ведёт выход из ожидания и полный отсчёт,
// срабатывание позы остановки подаёт StopPoseFired с номером игрока (фича сама паузу не ставит).
// Двойник StubAttemptFlow записывает поданные события; сводка фичи — как в AttemptFeatureTests
// (заглушки IAttemptView/IAttemptHost, STA-поток), окно не создаётся.
// С задачи C1c-1 изменения автомата (specs/player/trial-architecture-change.md) признаки хода
// выводятся из шага автомата (AttemptFlags): тест ставит шаг двойнику потока до вызова тела.

using System;
using System.Threading;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>События попытки через IAttemptFlow: удержание позы, выход из ожидания, срабатывание позы остановки.</summary>
    public class AttemptEventTests
    {
        /// <summary>Пустой кадр (24 числа, восемь пометок валидности): сравнение двух одинаковых
        /// пустых кадров даёт нулевое отклонение — «встал» при заглушке покрытия (CoverageOk — true).</summary>
        private static CanonicalFrame EmptyFrame() => new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);

        /// <summary>Фича с заглушками и двойником потока, создаётся и вызывается в одном STA-потоке
        /// (владение WPF) — та же сводка, что в AttemptFeatureTests.Run.</summary>
        private static void Run(Action<AttemptFeature, StubAttemptView, StubAttemptHost, StubAttemptFlow> body)
        {
            var card = new StubAttemptCard();
            var media = new StubAttemptMedia();
            var history = new StubAttemptHistory();
            var login = new StubAttemptLogin();
            var views = new StubAttemptViews();
            var scene = new StubAttemptScene();
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var flow = new StubAttemptFlow();
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => card, () => media, () => history, () => login,
                    () => views, () => scene, flow);
                body(feature, view, host, flow);
            });
        }

        /// <summary>Факт (а): удержание достигнуто — подано StartPoseHeld с пустой целью;
        /// фича сама ожидание не сняла и отсчёт не запустила.</summary>
        [Fact]
        public void StartGateHeld_EmitsStartPoseHeld_FeatureDoesNotStartCountdown()
        {
            Run((feature, view, host, flow) =>
            {
                var frame = EmptyFrame();
                host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { frame });
                host.StartGateDemoFrameValue = frame; // без сенсора: синтетический кадр игрока (как track.Sample(0))
                host.TuningValue = new TuningSettings(TuningSettings.MinHoldSec);
                host.StartGateSessionDemoValue = true;
                feature.RestartFromZero(viaStartGate: true); // «Старт» через ожидание начальной позы (S104)
                flow.Step = PlaySteps.WaitStartPose; // шаг ожидания ставит автомат строкой StartHeld до действия (C1c-1)
                Assert.True(feature.StartGate);

                feature.UpdateStartGateTick(); // первый тик: «встал», удержание с нуля
                Assert.Empty(flow.Events);

                Thread.Sleep(1100); // часы удержания наблюдателя — реальное время (DateTime.UtcNow фичи)
                feature.UpdateStartGateTick(); // второй тик: удержание >= HoldSec
                Assert.Equal(new[] { (CommandKind.StartPoseHeld, (string?)null) }, flow.Events);
                Assert.True(feature.StartGate); // выход из ожидания ведёт действие CountdownRestart, не тик
                Assert.Equal(0, feature.CountdownRemaining); // полный отсчёт фича сама не запускала
            });
        }

        /// <summary>Факт (б): CountdownRestart — ожидание снято автоматом (строка ведёт в Countdown
        /// до действия, C1c-1), подсказка спрятана, полный отсчёт запущен (по записанным вызовам
        /// вида); действий-событий действие не подаёт.</summary>
        [Fact]
        public void CountdownRestart_ExitsGateHidesHint_StartsFullCountdown()
        {
            Run((feature, view, host, flow) =>
            {
                host.CountdownIndexValue = 1; // «Отсчёт» окна: 4 секунды (как факт 10 AttemptFeatureTests)
                host.StartGateSessionDemoValue = true;
                feature.RestartFromZero(viaStartGate: true);
                flow.Step = PlaySteps.WaitStartPose; // шаг ожидания ставит автомат до действия (C1c-1)
                Assert.True(feature.StartGate);

                flow.Step = PlaySteps.Countdown; // строка WaitStartPose | StartPoseHeld ведёт в Countdown до действия: ожидание снял автомат
                feature.CountdownRestart();
                Assert.False(feature.StartGate); // ожидание снято
                Assert.Contains("ShowStartGate False", view.Calls); // надпись и подсказка спрятаны
                Assert.Equal(4, feature.CountdownRemaining); // полный отсчёт попытки запущен
                Assert.Contains("SetCountdown 4", view.Calls);
                Assert.Contains("ShowCountdown 4", view.Calls);
                Assert.Empty(flow.Events); // действие таблицы событий не подаёт
            });
        }

        /// <summary>Факт (в): срабатывание позы остановки — подано StopPoseFired с номером
        /// игрока в цели; фича сама паузу не ставила (меню не открывалось, диагностики паузы нет).</summary>
        [Fact]
        public void StopPoseTick_Fired_EmitsStopPoseFired_FeatureDoesNotPause()
        {
            Run((feature, view, host, flow) =>
            {
                host.StopPoseParamsValue.HoldSec = 0.001; // порог читается трекером на каждом шаге
                host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { StopPoseDemo.Pose() });
                host.StopPoseDemoFrameValue = StopPoseDemo.Pose(); // без сенсора: синтетический кадр игрока
                feature.UpdateStopPoseTick(12.0); // первый тик: поза взята на удержание
                for (var i = 0; i < 5 && flow.Events.Count == 0; i++)
                {
                    Thread.Sleep(20); // реальное время удержания; тик не больше 0,1 с (StopPoseWatcher)
                    feature.UpdateStopPoseTick(12.0 + (0.25 * (i + 1)));
                }

                Assert.Equal(new[] { (CommandKind.StopPoseFired, (string?)"0") }, flow.Events);
                Assert.False(feature.Paused); // паузу ставят действия PauseByStopPose и PreviewEndByPose (B4), не тик
                Assert.DoesNotContain("SetPauseMenu True", view.Calls);
                Assert.Empty(host.Calls); // RestartDiag «поза-остановки» из PauseByStopPose не звался
            });
        }

        /// <summary>Факт (г, B3): действие PauseByStopPose — отметка отката истинна, носитель
        /// на паузе (вызовы вида: меню паузы и кнопка), фича сама событие не подаёт; шага нет:
        /// его пишет автомат по строке.</summary>
        [Fact]
        public void PauseByStopPose_SetsRollback_PausesCarrier_NoEvent()
        {
            Run((feature, view, host, flow) =>
            {
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет действие (S102)
                flow.Step = PlaySteps.PauseMenu + PlaySteps.StopSuffix; // строка позы остановки ведёт в PauseMenu.Stop до действия: отметку отката даёт шаг (C1c-1)
                feature.PauseByStopPose(0);

                Assert.True(feature.StopPoseRollback); // отметка отката (S102)
                Assert.True(feature.Paused); // носитель на паузе
                Assert.Contains("SetPauseMenu True", view.Calls); // пауза с меню паузы (S103)
                Assert.Contains("SetPaused True", view.Calls); // носитель на паузе: вызовы вида
                Assert.Empty(flow.Events); // событие фича сама не подаёт
                Assert.Empty(flow.Jumps); // шага нет: его пишет автомат
            });
        }
    }
}
