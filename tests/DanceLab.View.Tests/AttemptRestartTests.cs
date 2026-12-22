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
        private static void Run(Action<AttemptRestart, StubAttemptView, RecordingRestartOwner, PlayState, DispatcherTimer, StubAttemptFlow> body,
            bool withMedia = false) => StaRunner.Run(() =>
        {
            var view = new StubAttemptView();
            var flow = new StubAttemptFlow();
            var state = new PlayState(flow);
            var owner = new RecordingRestartOwner();
            var timer = new DispatcherTimer();
            var media = withMedia ? new MediaElement { LoadedBehavior = MediaState.Manual } : null; // диагностика читает SpeedRatio
            body(new AttemptRestart(view, state, media!, null!, null!, timer, null, owner), view, owner, state, timer, flow);
        });

        /// <summary>Факт 1: полный отсчёт попытки — остаток 3/4/5 по CountdownIndex 0/1/2, табло
        /// и оверлей ставятся, таймер пошёл, шаг Countdown через владельца один раз.</summary>
        [Fact]
        public void RestartAttemptCountdown_RemainderByIndex_StepsOnce()
        {
            foreach (var (index, expected) in new[] { (0, 3), (1, 4), (2, 5) })
            {
                Run((restart, view, owner, state, timer, flow) =>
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
        public void CountdownTick_FromThreeToTwo_KeepsTimer() => Run((restart, view, owner, state, timer, flow) =>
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
        public void CountdownTick_ToZero_RestartsFromZero() => Run((restart, view, owner, state, timer, flow) =>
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

        /// <summary>Факт 4: тик до нуля с отметкой «Приготовиться» (шаг Prepare, T111f3c2b) — ShowPrepare null,
        /// продолжение отдельным входом владельца один раз, шага и рестарта нет.</summary>
        [Fact]
        public void CountdownTick_ToZeroWithPrepare_TogglesPlayOnly() => Run((restart, view, owner, state, timer, flow) =>
        {
            state.CountdownRemaining = 1;
            flow.Step = PlaySteps.Prepare; // отсчёт «Приготовиться» отмечен шагом (T111f3c2b)
            restart.CountdownTick();
            Assert.Contains("ResumeAfterPrepareCountdown", owner.Calls); // продолжение — отдельный вход без охраны отсчёта (T111f3c2b)
            Assert.Contains("ShowPrepare null", view.Calls);
            Assert.Equal(1, owner.Calls.Count(c => c == "ResumeAfterPrepareCountdown")); // продолжение с места отката — один раз
            Assert.Empty(owner.Steps); Assert.Null(owner.AppendAttemptsArgs); // шага и рестарта нет
        });

        /// <summary>Факт 5: «Сначала» в показе — ни одного вызова вида и владельца.</summary>
        [Fact]
        public void RestartFromZero_InPreview_IsQuiet() => Run((restart, view, owner, state, timer, flow) =>
        {
            state.PreviewOn = true;
            restart.RestartFromZero();
            Assert.Empty(view.Calls); Assert.Empty(owner.Calls); Assert.Empty(owner.Steps);
        });

        /// <summary>Факт 6: ядро рестарта при идущем таймере отсчёта — шаг Countdown, пауза,
        /// отсчёт перезапущен с полного значения, StepTo не звался.</summary>
        [Fact]
        public void RestartFromZeroCore_DuringCountdown_RestartsFullCountdown() => Run((restart, view, owner, state, timer, flow) =>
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
        public void RestartFromZeroCore_ViaStartGate_WaitsStartPose() => Run((restart, view, owner, state, timer, flow) =>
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
        public void StartAttempt_WithoutGate_RunsCountdown() => Run((restart, view, owner, state, timer, flow) =>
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
        public void StartAttempt_WithGate_WaitsStartPoseOnly() => Run((restart, view, owner, state, timer, flow) =>
        {
            owner.StartGateWantedValue = true;
            restart.StartAttempt();
            Assert.Equal(new[] { PlaySteps.WaitStartPose }, owner.Steps);
            Assert.DoesNotContain(view.Calls, c => c.StartsWith("SetCountdown ")); Assert.False(timer.IsEnabled); // отсчёта нет
        });

        /// <summary>Факт 10: выход из ожидания начальной позы — ожидание снято и спрятано,
        /// удержание сброшено, часы резерва перезапущены один раз, полный отсчёт и шаг Countdown.</summary>
        [Fact]
        public void CountdownRestart_ExitsGate_StartsFullCountdown() => Run((restart, view, owner, state, timer, flow) =>
        {
            state.Gate = true;
            restart.CountdownRestart();
            Assert.False(state.StartGate); // ожидание снято
            Assert.Contains("ShowStartGate False", view.Calls); Assert.Contains("ResetStartGateHold", owner.Calls);
            Assert.Equal(1, owner.Clock.Restarts); // носителя нет: часы резерва снова с нуля
            Assert.Equal(new[] { PlaySteps.Countdown }, owner.Steps); Assert.True(timer.IsEnabled); // отсчёт пошёл
        });

        /// <summary>Факт 11: диагностика «Сначала» — одна строка «диаг R#…» в списке владельца,
        /// счётчик прогонов вырос на 1 (строка читает media.SpeedRatio — настоящий носитель).</summary>
        [Fact]
        public void RestartFromZeroCore_Regress_WritesDiagLine() => Run((restart, view, owner, state, timer, flow) =>
        {
            owner.Regress = "x";
            restart.RestartFromZeroCore();
            Assert.Single(owner.RestartDiagLines); // одна строка диагностики
            Assert.StartsWith("диаг R#", owner.RestartDiagLines[0]);
            Assert.Equal(1, owner.RestartDiagRun); // счётчик прогонов вырос на 1
        }, withMedia: true);
    }
}
