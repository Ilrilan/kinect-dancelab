// T111f8x2: AttemptRestart без окна (T111f8x2, specs/player/trial-architecture.md): сущность
// строится со StubAttemptView, новым PlayState, записывающим владельцем RecordingRestartOwner
// (IRestartOwner) и настоящим DispatcherTimer; носители null! — во всех фактах MediaOk = false
// и охраны тел гарантируют, что носители не тронуты (исключение — факт диагностики: строка
// «диаг R#» читает media.SpeedRatio, там настоящий MediaElement с Manual). Все факты — в STA.
// С задачи C1c-1 изменения автомата (specs/player/trial-architecture-change.md) признаки показа и
// ожидания позы выводятся из шага автомата классом AttemptFlags: тест ставит шаг двойнику потока
// (StubAttemptFlow).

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
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: таймер и носитель). Шаг автомата
        /// ставит тест через двойник потока: признаки хода выводятся из шага (C1c-1); данные носителя
        /// «стоит или идёт» — через держатель CarrierState: их пишут операции носителя (C1c-2).</summary>
        private static void Run(Action<AttemptRestart, StubAttemptView, RecordingRestartOwner, PlayState, CarrierState, DispatcherTimer, StubAttemptFlow, AttemptFlags> body,
            bool withMedia = false) => StaRunner.Run(() =>
        {
            var view = new StubAttemptView();
            var state = new PlayState();
            var owner = new RecordingRestartOwner();
            var timer = new DispatcherTimer();
            var flow = new StubAttemptFlow(); // двойник потока: шаг ставит тест, как автомат до действия
            var carrier = new CarrierState(); // данные носителя «стоит или идёт»: пишут операции носителя (C1c-2)
            var flags = new AttemptFlags(flow, carrier);
            var media = withMedia ? new MediaElement { LoadedBehavior = MediaState.Manual } : null; // диагностика читает SpeedRatio
            body(new AttemptRestart(view, state, flags, carrier, media!, null!, null!, timer, null, owner), view, owner, state, carrier, timer, flow, flags);
        });

        /// <summary>Факт 1: полный отсчёт попытки — остаток 3/4/5 по CountdownIndex 0/1/2, табло
        /// и оверлей ставятся, таймер пошёл, шага нет: его пишет автомат по строке (S14, T109m5).</summary>
        [Fact]
        public void RestartCountdown_RemainderByIndex_NoStep()
        {
            foreach (var (index, expected) in new[] { (0, 3), (1, 4), (2, 5) })
            {
                Run((restart, view, owner, state, carrier, timer, flow, flags) =>
                {
                    owner.CountdownIndex = index;
                    restart.RestartCountdown();
                    Assert.Equal(expected, state.CountdownRemaining);
                    Assert.Contains("SetCountdown " + expected, view.Calls);
                    Assert.Contains("SetCountdownOverlay True", view.Calls);
                    Assert.Contains("ShowCountdown " + expected, view.Calls);
                    Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // таймер пошёл, шага нет
                });
            }
        }



        /// <summary>Факт 5: «Сначала» в показе — ни одного вызова вида и владельца.</summary>
        [Fact]
        public void RestartFromZero_InPreview_IsQuiet() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
            restart.RestartFromZero();
            Assert.Empty(view.Calls); Assert.Empty(owner.Calls); Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B7d-2): вход RestartFromZero шага не пишет — охрана показа и ядро
        /// без StepTo; исход по прежним условиям проверяют факты 6 и 7.</summary>
        [Fact]
        public void RestartFromZero_DoesNotWriteStep() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            restart.RestartFromZero();
            Assert.False(carrier.Halted); // носитель с нуля и играет
            Assert.Equal(1, owner.Calls.Count(c => c == "UpdatePlayButton"));
            Assert.Empty(owner.Steps); // шага нет: его пишет автомат по строке
        });

        /// <summary>Факт (B4): нуль отсчёта поверх показа — остаток уменьшен на один, таймер
        /// остановлен, оверлей скрыт; рестарта и шага нет (показ не меняется, T109o2).</summary>
        [Fact]
        public void PreviewCountdownEnd_StopsClock_HidesOverlay_NoRestart() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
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

        /// <summary>Факт 6: обёртка рестарта при идущем таймере отсчёта — исход «идёт отсчёт»:
        /// пауза, отсчёт перезапущен с полного значения, StepTo не звался.</summary>
        [Fact]
        public void RestartFromZeroCore_DuringCountdown_RestartsFullCountdown() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            timer.Start();
            state.CountdownRemaining = 1;
            restart.RestartFromZeroCore();
            Assert.True(carrier.Halted); Assert.Equal(3, state.CountdownRemaining); // пауза; отсчёт с полного значения
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // таймер перезапущен, шага нет
        });

        /// <summary>Факт 7: обёртка рестарта с гейтом при стоящем таймере — исход «ожидание позы»:
        /// ожидание открыто, пауза, остаток нулевой, отсчёт спрятан, шага нет.</summary>
        [Fact]
        public void RestartFromZeroCore_ViaStartGate_WaitsStartPose() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            owner.StartGateWantedValue = true;
            restart.RestartFromZeroCore(viaStartGate: true);
            flow.Step = PlaySteps.WaitStartPose; // исход «ожидание позы»: шаг WaitStartPose ставит автомат по строке рестарта до действия
            Assert.True(flags.StartGate); Assert.True(carrier.Halted); Assert.Equal(0, state.CountdownRemaining);
            Assert.Contains("ShowCountdown null", view.Calls); Assert.Contains("SetCountdownOverlay False", view.Calls);
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт 10: выход из ожидания начальной позы — ожидание снято автоматом (шаг
        /// Countdown ставит строка до действия, C1c-1), оно спрятано, удержание сброшено, часы
        /// резерва перезапущены один раз, полный отсчёт пошёл; шага нет (B2).</summary>
        [Fact]
        public void CountdownRestart_ExitsGate_StartsFullCountdown() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            flow.Step = PlaySteps.WaitStartPose; // ожидание начальной позы: шаг автомата
            Assert.True(flags.StartGate);
            flow.Step = PlaySteps.Countdown; // строка WaitStartPose | StartPoseHeld ведёт в Countdown до действия
            restart.CountdownRestart();
            Assert.Contains("ShowStartGate False", view.Calls); Assert.Contains("ResetStartGateHold", owner.Calls);
            Assert.Equal(1, owner.Clock.Restarts); // носителя нет: часы резерва снова с нуля
            Assert.Empty(owner.Steps); Assert.True(timer.IsEnabled); // шага нет (B2), отсчёт пошёл
        });

        /// <summary>Факт 11: диагностика «Сначала» — одна строка «диаг R#…» в списке владельца,
        /// счётчик прогонов вырос на 1 (строка читает media.SpeedRatio — настоящий носитель).</summary>
        [Fact]
        public void RestartFromZeroCore_Regress_WritesDiagLine() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            owner.Regress = "x";
            restart.RestartFromZeroCore();
            Assert.Single(owner.RestartDiagLines); // одна строка диагностики
            Assert.StartsWith("диаг R#", owner.RestartDiagLines[0]);
            Assert.Contains(" step=- ", owner.RestartDiagLines[0]); // вход без строки: прочерк на месте прежнего шага (C1c-2)
            Assert.Equal(1, owner.RestartDiagRun); // счётчик прогонов вырос на 1
        }, withMedia: true);

        /// <summary>Факт 11а (C1c-2): диагностика рестарта печатает прежний шаг строки — его передаёт
        /// окно параметром fromStep: у действия по строке имя шага «откуда», у входа без строки прочерк.</summary>
        [Fact]
        public void RestartDiag_PrintsFormerStepOfRow() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            owner.Regress = "x";
            restart.Restart("Play.Paused");
            restart.RestartFromZeroCore();
            Assert.Equal(2, owner.RestartDiagLines.Count);
            Assert.Contains(" step=Play.Paused ", owner.RestartDiagLines[0]);
            Assert.Contains(" step=- ", owner.RestartDiagLines[1]);
        }, withMedia: true);

        /// <summary>Факт 12 (B2): действие Restart — пуск с нуля и продолжение: пауза снята,
        /// ожидания нет, шага нет, кнопка плеера обновлена один раз.</summary>
        [Fact]
        public void Restart_PlaysFromZero_NoStep() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            restart.Restart();
            Assert.False(carrier.Halted); Assert.False(flags.StartGate); // носитель с нуля и играет
            Assert.Empty(owner.Steps); // шага нет: его пишет автомат по строке (B2)
            Assert.Equal(1, owner.Calls.Count(c => c == "UpdatePlayButton"));
        });

        /// <summary>Факт 13 (B2): действие RestartHeld — рестарт через ожидание начальной
        /// позы: ожидание открыто, носитель стоит, остаток нулевой, таймер стоит, шага нет.</summary>
        [Fact]
        public void RestartHeld_WaitsStartPose_NoStep() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            restart.RestartHeld();
            flow.Step = PlaySteps.WaitStartPose; // строка RestartHeld ведёт в ожидание позы до действия
            Assert.True(flags.StartGate); Assert.True(carrier.Halted); // ожидание позы, носитель стоит
            Assert.Equal(0, state.CountdownRemaining);
            Assert.False(timer.IsEnabled); Assert.Empty(owner.Steps); // отсчёта нет, шага нет
        });

        /// <summary>Факт 14 (B2): действие RestartCountdown — полный отсчёт попытки заново:
        /// носитель стоит, остаток 3, таймер идёт, шага нет.</summary>
        [Fact]
        public void RestartCountdown_RestartsFullCountdown_NoStep() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            restart.RestartCountdown();
            Assert.True(carrier.Halted); // трек стоит на нуле до конца отсчёта (T109m5)
            Assert.Equal(3, state.CountdownRemaining);
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // таймер пошёл, шага нет
        });

        /// <summary>Факт 15 (B2): действие Start — начало попытки отсчётом: чужие группы
        /// старта, четвёртого StepByFlags нет, остаток 3, таймер идёт, шага нет.</summary>
        [Fact]
        public void Start_RunsCountdown_NoStep() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            restart.Start();
            Assert.Equal(new[] { "HideFinalOverlayCore", "SetPauseMenuCore False", "ClosePauseCameraScreensCore" },
                owner.Calls.Take(3)); // ядра чужих групп до отсчёта
            Assert.DoesNotContain("StepByFlags", owner.Calls); // промежуточного шага нет: его пишет автомат (B2)
            Assert.Equal(3, state.CountdownRemaining);
            Assert.True(timer.IsEnabled); Assert.Empty(owner.Steps); // отсчёт запущен, шага нет
        }, withMedia: true); // старт останавливает носитель безусловно (C1c-2): носитель настоящий, без источника

        /// <summary>Факт 16 (B2): действие StartHeld — начало попытки через ожидание позы:
        /// ожидание открыто, отсчёта нет, шага нет.</summary>
        [Fact]
        public void StartHeld_WaitsStartPose_NoStep() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
        {
            restart.StartHeld();
            flow.Step = PlaySteps.WaitStartPose; // строка StartHeld ведёт в ожидание позы до действия
            Assert.True(flags.StartGate); // ожидание начальной позы (S104)
            Assert.DoesNotContain(view.Calls, c => c.StartsWith("SetCountdown ")); Assert.False(timer.IsEnabled); // отсчёта нет
            Assert.Empty(owner.Steps); // шага нет
        }, withMedia: true); // старт останавливает носитель безусловно (C1c-2): носитель настоящий, без источника

        /// <summary>Факт 17 (B2): действия тика шага Countdown — CountdownTickStep при остатке 3:
        /// остаток 2, табло и показ 2, таймер идёт, шага нет; CountdownEnd при остатке 1 —
        /// оверлей скрыт, ShowCountdown null, пауза снята, оценка сброшена, MusicEnded снят,
        /// UpdatePlayButton один раз, часы резерва перезапущены, шага нет.</summary>
        [Fact]
        public void CountdownEnd_AndTickStep_ByEffect() => Run((restart, view, owner, state, carrier, timer, flow, flags) =>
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
            Assert.False(carrier.Halted); Assert.Empty(owner.Steps); // пауза снята, шага нет
            Assert.Null(owner.SoloBody.LastScore); // оценка сброшена
            Assert.True(double.IsNaN(owner.SoloBody.LastScoredT));
            Assert.Equal(0, owner.SoloBody.CoverageSum); Assert.Equal(0, owner.SoloBody.CoverageCount);
            Assert.False(owner.MusicEnded);
            Assert.Equal(1, owner.Calls.Count(c => c == "UpdatePlayButton")); // один раз
            Assert.Equal((false, 0.0), owner.AppendAttemptsArgs); Assert.Equal(1, owner.Clock.Restarts); // история до сброса; часы резерва раз
        });
    }
}
