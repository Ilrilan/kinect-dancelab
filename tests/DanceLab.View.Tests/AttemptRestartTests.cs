// T111f8x2: AttemptRestart без окна (T111f8x2, specs/player/trial-architecture.md): сущность
// строится со StubAttemptView, новым PlayState, записывающим владельцем RecordingRestartOwner
// (IRestartOwner) и настоящим DispatcherTimer; носители null! — во всех фактах MediaOk = false
// и охраны тел гарантируют, что носители не тронуты (исключение — факт диагностики: строка
// «диаг R#» читает media.SpeedRatio, там настоящий MediaElement с Manual). Все факты — в STA.

using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Отсчёт и рестарт попытки (T111f8x2) без окна: полный отсчёт, его тик, рестарт
    /// с нуля, старт попытки и выход из ожидания позы.</summary>
    public class AttemptRestartTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: таймер и носитель).</summary>
        private static void Run(Action<AttemptRestart, StubAttemptView, RecordingRestartOwner, PlayState, DispatcherTimer> body,
            bool withMedia = false) => StaRunner.Run(() =>
        {
            var view = new StubAttemptView();
            var state = new PlayState();
            var owner = new RecordingRestartOwner();
            var timer = new DispatcherTimer();
            var media = withMedia ? new MediaElement { LoadedBehavior = MediaState.Manual } : null; // диагностика читает SpeedRatio
            body(new AttemptRestart(view, state, media!, null!, null!, timer, null, owner), view, owner, state, timer);
        });

        /// <summary>Факт 1: полный отсчёт попытки — остаток 3/4/5 по CountdownIndex 0/1/2, табло
        /// и оверлей ставятся, таймер пошёл, шаг Countdown через владельца один раз.</summary>
        [Fact]
        public void RestartAttemptCountdown_RemainderByIndex_StepsOnce()
        {
            foreach (var (index, expected) in new[] { (0, 3), (1, 4), (2, 5) })
            {
                Run((restart, view, owner, state, timer) =>
                {
                    owner.CountdownIndex = index;
                    restart.RestartAttemptCountdown();
                    Assert.Equal(expected, state.CountdownRemaining);
                    Assert.Equal(new[] { "SetCountdown " + expected, "SetCountdownOverlay True", "ShowCountdown " + expected }, view.Calls);
                    Assert.True(timer.IsEnabled); Assert.Equal(new[] { PlaySteps.Countdown }, owner.Steps); // таймер пошёл, шаг один раз
                });
            }
        }

        /// <summary>Факт 2: тик отсчёта с 3 до 2 — новое число на табло, шага нет, таймер идёт.</summary>
        [Fact]
        public void CountdownTick_FromThreeToTwo_KeepsTimer() => Run((restart, view, owner, state, timer) =>
        {
            timer.Start();
            state.CountdownRemaining = 3;
            restart.CountdownTick();
            Assert.Equal(new[] { "SetCountdown 2", "ShowCountdown 2" }, view.Calls);
            Assert.Empty(owner.Steps); Assert.True(timer.IsEnabled); // шага нет, таймер идёт
        });

        /// <summary>Факт 3: тик до нуля без отметки «Приготовиться» — рестарт с нуля: оверлей скрыт,
        /// ShowCountdown null, пауза снята, шаг Playing один раз, оценка и накопители сброшены,
        /// MusicEnded снят, UpdatePlayButton один раз, часы резерва перезапущены (носителя нет).</summary>
        [Fact]
        public void CountdownTick_ToZero_RestartsFromZero() => Run((restart, view, owner, state, timer) =>
        {
            state.CountdownRemaining = 1;
            owner.SoloBody.LastScore = new TrialScore(0.5, 0.4, 1, 0.9, 0);
            owner.SoloBody.CoverageSum = 2; owner.SoloBody.CoverageCount = 3;
            restart.CountdownTick();
            Assert.Contains("SetCountdownOverlay False", view.Calls); Assert.Contains("ShowCountdown null", view.Calls);
            Assert.False(state.Paused); Assert.Equal(new[] { PlaySteps.Playing }, owner.Steps); // пауза снята, пуск один раз
            Assert.Null(owner.SoloBody.LastScore); // оценка сброшена
            Assert.True(double.IsNaN(owner.SoloBody.LastScoredT));
            Assert.Equal(0, owner.SoloBody.CoverageSum); Assert.Equal(0, owner.SoloBody.CoverageCount);
            Assert.False(owner.MusicEnded);
            Assert.Equal(1, owner.Calls.Count(c => c == "UpdatePlayButton")); // один раз
            Assert.Equal((false, 0.0), owner.AppendAttemptsArgs); Assert.Equal(1, owner.Clock.Restarts); // история до сброса; часы резерва раз
        });

        /// <summary>Факт 4: тик до нуля с отметкой «Приготовиться» — отметка снята, ShowPrepare null,
        /// TogglePlay владельца один раз, шага и рестарта нет.</summary>
        [Fact]
        public void CountdownTick_ToZeroWithPrepare_TogglesPlayOnly() => Run((restart, view, owner, state, timer) =>
        {
            state.CountdownRemaining = 1; state.ResumeCountdown = true;
            restart.CountdownTick();
            Assert.False(state.ResumeCountdown); // отметка снята
            Assert.Contains("ShowPrepare null", view.Calls);
            Assert.Equal(1, owner.Calls.Count(c => c == "TogglePlay")); // продолжение с места отката — один раз
            Assert.Empty(owner.Steps); Assert.Null(owner.AppendAttemptsArgs); // шага и рестарта нет
        });

        /// <summary>Факт 5: «Сначала» в показе — ни одного вызова вида и владельца.</summary>
        [Fact]
        public void RestartFromZero_InPreview_IsQuiet() => Run((restart, view, owner, state, timer) =>
        {
            state.PreviewMode = true;
            restart.RestartFromZero();
            Assert.Empty(view.Calls); Assert.Empty(owner.Calls); Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B4): нуль отсчёта поверх показа — остаток уменьшен на один, таймер
        /// остановлен, оверлей скрыт; рестарта и шага нет (показ не меняется, T109o2).</summary>
        [Fact]
        public void PreviewCountdownEnd_StopsClock_HidesOverlay_NoRestart() => Run((restart, view, owner, state, timer) =>
        {
            timer.Start();
            state.CountdownRemaining = 2;
            restart.PreviewCountdownEnd();
            Assert.Equal(1, state.CountdownRemaining); // остаток уменьшен на один
            Assert.False(timer.IsEnabled); // часы остановлены
            Assert.Contains("SetCountdownOverlay False", view.Calls); Assert.Contains("ShowCountdown null", view.Calls); // оверлей скрыт
            Assert.Empty(owner.Steps); Assert.Empty(owner.Calls); Assert.Null(owner.AppendAttemptsArgs); // рестарта нет, шага нет
            Assert.Equal(0, owner.Clock.Restarts); // рестарта нет
        });

        /// <summary>Факт 6: ядро рестарта при идущем таймере отсчёта — шаг Countdown, пауза,
        /// отсчёт перезапущен с полного значения, StepTo не звался.</summary>
        [Fact]
        public void RestartFromZeroCore_DuringCountdown_RestartsFullCountdown() => Run((restart, view, owner, state, timer) =>
        {
            timer.Start();
            state.CountdownRemaining = 1;
            var step = restart.RestartFromZeroCore();
            Assert.Equal(PlaySteps.Countdown, step);
            Assert.True(state.Paused); Assert.Equal(3, state.CountdownRemaining); // пауза; отсчёт с полного значения
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // таймер перезапущен, шага нет
        });

        /// <summary>Факт 7: ядро рестарта с гейтом при стоящем таймере — WaitStartPose, ожидание
        /// открыто, пауза, остаток нулевой, отсчёт спрятан.</summary>
        [Fact]
        public void RestartFromZeroCore_ViaStartGate_WaitsStartPose() => Run((restart, view, owner, state, timer) =>
        {
            owner.StartGateWantedValue = true;
            var step = restart.RestartFromZeroCore(viaStartGate: true);
            Assert.Equal(PlaySteps.WaitStartPose, step);
            Assert.True(state.StartGate); Assert.True(state.Paused); Assert.Equal(0, state.CountdownRemaining);
            Assert.Contains("ShowCountdown null", view.Calls); Assert.Contains("SetCountdownOverlay False", view.Calls);
        });

        /// <summary>Факт 8: старт попытки без ожидания позы — ядра прятанья/меню/экранов и шаг по
        /// полям, затем полный отсчёт и шаг Countdown.</summary>
        [Fact]
        public void StartAttempt_WithoutGate_RunsCountdown() => Run((restart, view, owner, state, timer) =>
        {
            restart.StartAttempt();
            Assert.Equal(new[] { "HideFinalOverlayCore", "SetPauseMenuCore False", "ClosePauseCameraScreensCore", "StepByFlags" },
                owner.Calls.Take(4)); // ядра чужих групп до отсчёта
            Assert.Equal(new[] { PlaySteps.Countdown }, owner.Steps);
            Assert.Contains("SetCountdown 3", view.Calls); Assert.True(timer.IsEnabled); // отсчёт запущен
        });

        /// <summary>Факт 9: старт попытки с ожиданием позы — только шаг WaitStartPose, отсчёт
        /// не запускается.</summary>
        [Fact]
        public void StartAttempt_WithGate_WaitsStartPoseOnly() => Run((restart, view, owner, state, timer) =>
        {
            owner.StartGateWantedValue = true;
            restart.StartAttempt();
            Assert.Equal(new[] { PlaySteps.WaitStartPose }, owner.Steps);
            Assert.DoesNotContain(view.Calls, c => c.StartsWith("SetCountdown ")); Assert.False(timer.IsEnabled); // отсчёта нет
        });

        /// <summary>Факт 10: выход из ожидания начальной позы — ожидание снято и спрятано,
        /// удержание сброшено, часы резерва перезапущены один раз, полный отсчёт пошёл; с B2
        /// шага нет: цель Countdown ставит автомат по строке (тела действие не пишет).</summary>
        [Fact]
        public void CountdownRestart_ExitsGate_StartsFullCountdown() => Run((restart, view, owner, state, timer) =>
        {
            state.StartGate = true;
            restart.CountdownRestart();
            Assert.False(state.StartGate); // ожидание снято
            Assert.Contains("ShowStartGate False", view.Calls); Assert.Contains("ResetStartGateHold", owner.Calls);
            Assert.Equal(1, owner.Clock.Restarts); // носителя нет: часы резерва снова с нуля
            Assert.Empty(owner.Steps); Assert.True(timer.IsEnabled); // шага нет (B2), отсчёт пошёл
        });

        /// <summary>Факт 11: диагностика «Сначала» — одна строка «диаг R#…» в списке владельца,
        /// счётчик прогонов вырос на 1 (строка читает media.SpeedRatio — настоящий носитель).</summary>
        [Fact]
        public void RestartFromZeroCore_Regress_WritesDiagLine() => Run((restart, view, owner, state, timer) =>
        {
            owner.Regress = "x";
            restart.RestartFromZeroCore();
            Assert.Single(owner.RestartDiagLines); // одна строка диагностики
            Assert.StartsWith("диаг R#", owner.RestartDiagLines[0]);
            Assert.Equal(1, owner.RestartDiagRun); // счётчик прогонов вырос на 1
        }, withMedia: true);

        /// <summary>Факт 12 (B2): действие Restart — пуск с нуля и продолжение: пауза снята,
        /// ожидания нет, шага нет, кнопка плеера обновлена один раз.</summary>
        [Fact]
        public void Restart_PlaysFromZero_NoStep() => Run((restart, view, owner, state, timer) =>
        {
            restart.Restart();
            Assert.False(state.Paused); Assert.False(state.StartGate); // носитель с нуля и играет
            Assert.Empty(owner.Steps); // шага нет: его пишет автомат по строке (B2)
            Assert.Equal(1, owner.Calls.Count(c => c == "UpdatePlayButton"));
        });

        /// <summary>Факт 13 (B2): действие RestartHeld — рестарт через ожидание начальной
        /// позы: ожидание открыто, носитель стоит, остаток нулевой, таймер стоит, шага нет.</summary>
        [Fact]
        public void RestartHeld_WaitsStartPose_NoStep() => Run((restart, view, owner, state, timer) =>
        {
            restart.RestartHeld();
            Assert.True(state.StartGate); Assert.True(state.Paused); // ожидание позы, носитель стоит
            Assert.Equal(0, state.CountdownRemaining);
            Assert.False(timer.IsEnabled); Assert.Empty(owner.Steps); // отсчёта нет, шага нет
        });

        /// <summary>Факт 14 (B2): действие RestartCountdown — полный отсчёт попытки заново:
        /// носитель стоит, остаток 3, таймер идёт, шага нет.</summary>
        [Fact]
        public void RestartCountdown_RestartsFullCountdown_NoStep() => Run((restart, view, owner, state, timer) =>
        {
            restart.RestartCountdown();
            Assert.True(state.Paused); // трек стоит на нуле до конца отсчёта (T109m5)
            Assert.Equal(3, state.CountdownRemaining);
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // таймер пошёл, шага нет
        });

        /// <summary>Факт 15 (B2): действие Start — начало попытки отсчётом: чужие группы
        /// старта, четвёртого StepByFlags нет, остаток 3, таймер идёт, шага нет.</summary>
        [Fact]
        public void Start_RunsCountdown_NoStep() => Run((restart, view, owner, state, timer) =>
        {
            restart.Start();
            Assert.Equal(new[] { "HideFinalOverlayCore", "SetPauseMenuCore False", "ClosePauseCameraScreensCore" },
                owner.Calls.Take(3)); // ядра чужих групп до отсчёта
            Assert.DoesNotContain("StepByFlags", owner.Calls); // промежуточного шага нет: его пишет автомат (B2)
            Assert.Equal(3, state.CountdownRemaining);
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // отсчёт запущен, шага нет
        });

        /// <summary>Факт 16 (B2): действие StartHeld — начало попытки через ожидание позы:
        /// ожидание открыто, отсчёта нет, шага нет.</summary>
        [Fact]
        public void StartHeld_WaitsStartPose_NoStep() => Run((restart, view, owner, state, timer) =>
        {
            restart.StartHeld();
            Assert.True(state.StartGate); // ожидание начальной позы (S104)
            Assert.DoesNotContain(view.Calls, c => c.StartsWith("SetCountdown ")); Assert.False(timer.IsEnabled); // отсчёта нет
            Assert.Empty(owner.Steps); // шага нет
        });

        /// <summary>Факт 17 (B2): действия тика шага Countdown — CountdownTickStep при остатке 3:
        /// остаток 2, табло и показ 2, таймер идёт, шага нет; CountdownEnd при остатке 1 — как
        /// факт 3 (оверлей скрыт, ShowCountdown null, пауза снята, оценка сброшена, MusicEnded
        /// снят, UpdatePlayButton один раз, часы резерва перезапущены), но шага нет.</summary>
        [Fact]
        public void CountdownEnd_AndTickStep_ByEffect() => Run((restart, view, owner, state, timer) =>
        {
            timer.Start();
            state.CountdownRemaining = 3;
            restart.CountdownTickStep();
            Assert.Equal(2, state.CountdownRemaining);
            Assert.Equal(new[] { "SetCountdown 2", "ShowCountdown 2" }, view.Calls);
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // таймер не тронут, шага нет

            view.Calls.Clear();
            state.CountdownRemaining = 1;
            owner.SoloBody.LastScore = new TrialScore(0.5, 0.4, 1, 0.9, 0);
            owner.SoloBody.CoverageSum = 2; owner.SoloBody.CoverageCount = 3;
            restart.CountdownEnd();
            Assert.Contains("SetCountdownOverlay False", view.Calls); Assert.Contains("ShowCountdown null", view.Calls);
            Assert.False(state.Paused); Assert.Empty(owner.Steps); // пауза снята, шага нет
            Assert.Null(owner.SoloBody.LastScore); // оценка сброшена
            Assert.True(double.IsNaN(owner.SoloBody.LastScoredT));
            Assert.Equal(0, owner.SoloBody.CoverageSum); Assert.Equal(0, owner.SoloBody.CoverageCount);
            Assert.False(owner.MusicEnded);
            Assert.Equal(1, owner.Calls.Count(c => c == "UpdatePlayButton")); // один раз
            Assert.Equal((false, 0.0), owner.AppendAttemptsArgs); Assert.Equal(1, owner.Clock.Restarts); // история до сброса; часы резерва раз
        });
    }
}
