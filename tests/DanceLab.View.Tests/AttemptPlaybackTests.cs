// T111f8w: AttemptPlayback без окна (spec T111f8w): сущность строится со StubAttemptView, новым
// PlayState, записывающим владельцем RecordingOwner (IPlaybackOwner) и настоящим DispatcherTimer;
// носители — настоящие MediaElement без источника (с B1 факты ведут ветки паузы и пуска:
// Play/Pause без источника безопасны), журнал передан как null! (заглушка) — охраны тел
// гарантируют, что журнал не пишется. Все факты — без загрузки носителей.
// С задачи C1c-1 изменения автомата (specs/player/trial-architecture-change.md) шесть признаков хода
// (показ, итог, ожидание позы, отсчёт «Приготовиться», отметка отката, меню паузы) выводятся из шага
// автомата классом AttemptFlags: тест ставит шаг двойнику потока до вызова тела, как автомат.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Управление воспроизведением без окна (T111f8w): плей/пауза, меню паузы, конец носителя.</summary>
    public class AttemptPlaybackTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: таймер). Шаг автомата
        /// ставит тест через двойник потока: признаки хода выводятся из шага (C1c-1); данные носителя
        /// «стоит или идёт» — через держатель CarrierState: их пишут операции носителя (C1c-2).</summary>
        private void Run(Action<AttemptPlayback, StubAttemptView, RecordingOwner, PlayState, CarrierState, StubAttemptFlow, AttemptFlags> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new RecordingOwner();
                var flow = new StubAttemptFlow(); // двойник потока: шаг ставит тест, как автомат до действия
                var carrier = new CarrierState(); // данные носителя «стоит или идёт»: пишут операции носителя (C1c-2)
                var flags = new AttemptFlags(flow, carrier);
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual }; // носителем управляет тело (S102)
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                body(new AttemptPlayback(view, state, flags, carrier, media, media2, speedMedia, new DispatcherTimer(), null, owner), view, owner, state, carrier, flow, flags); // носители без источника: Play/Pause безопасны, файлы не грузятся
            });
        }

        /// <summary>Факт 1: кнопка плей/пауза синхронна паузе — при паузе и без неё.</summary>
        [Fact]
        public void UpdatePlayButton_ReflectsPaused() => Run((playback, view, _, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            carrier.Halted = false;
            view.Calls.Clear();
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton False", "SetPlaying True", "SetPaused False" }, view.Calls);
        });

        /// <summary>Факт 2: ядро меню паузы — подсказка с текстом владельца и меню; закрытие без
        /// подсказки. Признак «меню открыто» выводится из шага автомата (C1c-1): открытие — шаг
        /// PauseMenu (строка Pause ставит его до действия), закрытие — шаг Playing (строка Resume).</summary>
        [Fact]
        public void SetPauseMenuCore_HintAndView_FlagFromStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.PauseMenu; // шаг ставит автомат до действия
            playback.SetPauseMenuCore(true);
            Assert.True(flags.PauseMenuOpen);
            Assert.Equal(new[] { "SetPauseMenuHint " + owner.MenuHintText, "SetPauseMenu True" }, view.Calls);
            view.Calls.Clear();
            flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия: меню закрыто
            playback.SetPauseMenuCore(false);
            Assert.False(flags.PauseMenuOpen);
            Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls); // закрытие подсказку не ставит
        });

        /// <summary>Факт 3 (B7d): вход меню паузы шага не пишет — ни через StepTo, ни по полям;
        /// признак меню выводится из шага автомата (C1c-1): тест ставит шаг, как автомат до действия.</summary>
        [Fact]
        public void SetPauseMenu_DoesNotWriteStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            playback.SetPauseMenu(true);
            flow.Step = PlaySteps.PauseMenu; // шаг ставит автомат строкой Pause до действия
            Assert.True(flags.PauseMenuOpen);
            playback.SetPauseMenu(false);
            flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия
            Assert.False(flags.PauseMenuOpen);
            Assert.Empty(owner.Steps);
            Assert.Empty(owner.Calls);
        });

        /// <summary>Факт 4: охраны TogglePlay (носитель, ожидание позы, показ, отсчёт «Приготовиться») —
        /// ни одного вызова вида и владельца; шаги этих состояний отметки отката не несут (C1c-1).</summary>
        [Fact]
        public void TogglePlay_Guards_Quiet() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            playback.TogglePlay(); // носитель не открыт (MediaOk = false)
            owner.MediaOk = true;
            flow.Step = PlaySteps.WaitStartPose; // ожидание начальной позы: шаг автомата
            playback.TogglePlay(); // ожидание начальной позы
            flow.Step = PlaySteps.Preview; // показ
            playback.TogglePlay(); // показ
            carrier.Halted = true; flow.Step = PlaySteps.Prepare; // отсчёт «Приготовиться» (S102): шаг Prepare даёт признак
            playback.TogglePlay(); // отсчёт «Приготовиться» не перебивается
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(flags.StopPoseRollback); // записи флагов нет: ни один из шагов отметки отката не несёт
        });

        /// <summary>Факт 5: маршрутизация PlayOrResume — ожидание позы без вызовов, пауза с откатом
        /// уходит в продолжение (отсчёт «Приготовиться»), пауза с итогом — в TogglePlay (тихо).
        /// Признаки хода — шаги автомата до действия (C1c-1).</summary>
        [Fact]
        public void PlayOrResume_RoutesByState() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true; flow.Step = PlaySteps.WaitStartPose;
            playback.PlayOrResume(); // ожидание начальной позы: возврат без вызовов
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            flow.Step = PlaySteps.PauseMenu + PlaySteps.StopSuffix; // пауза позой остановки: шаг несёт отметку отката
            playback.PlayOrResume(); // продолжение с откатом: отсчёт «Приготовиться» (носитель не тронут)
            flow.Step = PlaySteps.Prepare; // строка ResumeWithRollback ведёт в Prepare до действия: шаг даёт признак «Приготовиться»
            Assert.True(flags.ResumeCountdown);
            Assert.Equal(3, state.CountdownRemaining);
            Assert.Empty(owner.Steps); // шаг не пишет (B7d)
            view.Calls.Clear(); owner.Calls.Clear();
            carrier.Halted = true; flow.Step = PlaySteps.Final; // пауза с итогом
            playback.PlayOrResume(); // пауза с итогом: TogglePlay молчит по охране носителя
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
        });

        /// <summary>Факт 6: ResumeFromPause без отметки отката зовёт TogglePlay — выход по охране носителя, ничего не пишет;
        /// шаг PauseMenu без суффикса .Stop отметки отката не несёт (C1c-1).</summary>
        [Fact]
        public void ResumeFromPause_WithoutRollback_IsQuiet() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.PauseMenu; // пауза без позы остановки: шаг без суффикса .Stop
            playback.ResumeFromPause();
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(flags.ResumeCountdown);
            Assert.False(flags.StopPoseRollback);
        });

        /// <summary>Факт 7: FinishPlayback в показе — только конец показа через владельца, без итога и без шага.</summary>
        [Fact]
        public void FinishPlayback_InPreview_EndsPreviewOnly() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
            owner.Seconds = 12.5;
            playback.FinishPlayback();
            Assert.Equal((true, 12.5), owner.EndPreviewArgs); // часы владельца
            Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
            Assert.Empty(owner.Steps); // StepTo не зовётся
            Assert.Empty(view.Calls);
        });

        /// <summary>Факт 8: FinishPlayback на паузе — длительность и история через владельца, шага нет (B7d),
        /// экраны закрываются через владельца; носитель уже стоит: остановка безусловна, повторная безопасна (C1c-2).</summary>
        [Fact]
        public void FinishPlayback_OnPause_WritesFinalViaOwner() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            owner.MediaOk = true;
            owner.Seconds = 7.25;
            playback.FinishPlayback();
            Assert.Equal(7.25, state.FinalDurationSec);
            Assert.Equal((true, 7.25), owner.AppendAttemptsArgs); // те же часы владельца
            Assert.Empty(owner.Steps); // шаг не пишет (B7d): его пишет автомат по строке AttemptFinish
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
        });

        /// <summary>Факт (B4): действие AttemptFinish — те же вызовы владельца, что у факта 8,
        /// но шага нет: его пишет автомат по строке (Final).</summary>
        [Fact]
        public void AttemptFinish_SameCallsAsFinishPlayback_WritesNoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            owner.MediaOk = true;
            owner.Seconds = 7.25;
            playback.AttemptFinish();
            Assert.Equal(7.25, state.FinalDurationSec);
            Assert.Equal((true, 7.25), owner.AppendAttemptsArgs); // те же часы владельца
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            Assert.Empty(owner.Steps); // шага нет: его пишет автомат (B4)
        });

        /// <summary>Факт (B4): конец носителя в показе — владельцу пришёл EndPreview с done = true,
        /// итог не пишется, шага нет: его пишет автомат (PreviewEndByCarrier).</summary>
        [Fact]
        public void PreviewEndByCarrier_CallsOwnerEndPreviewDone_WritesNoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
            owner.Seconds = 12.5;
            playback.PreviewEndByCarrier();
            Assert.Equal((true, 12.5), owner.EndPreviewArgs); // конец показа с итогом «просмотрен» (S106)
            Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
            Assert.Empty(owner.Steps); // шага нет: его пишет автомат (B4)
            Assert.Empty(view.Calls);
        });

        /// <summary>Факт (B1): действие Pause — пауза с меню паузы: отметка отката снята,
        /// носитель на паузе, меню открыто, кнопка синхронна; шага нет: его пишет автомат.</summary>
        [Fact]
        public void Pause_OpensMenu_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.PauseMenu; // строка Pause ведёт в PauseMenu до действия
            playback.Pause();
            Assert.True(carrier.Halted);
            Assert.False(flags.StopPoseRollback);
            Assert.True(flags.PauseMenuOpen);
            Assert.Contains("SetPauseMenu True", view.Calls);
            Assert.Contains("SetPlayButton True", view.Calls);
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B1): действие Resume — продолжение с места: отметка отката снята,
        /// меню закрыто, носитель пущен (вызовы вида и владельца); шага нет.</summary>
        [Fact]
        public void Resume_PlaysFromPlace_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия: отметку отката и меню снимает шаг
            playback.Resume();
            Assert.False(carrier.Halted);
            Assert.False(flags.StopPoseRollback); // ResumePrep
            Assert.False(flags.PauseMenuOpen);
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("SetPlayButton False", view.Calls);
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B1): действие ResumeTail — часы хвоста пущены со скоростью владельца,
        /// отметка снята, меню закрыто; шага нет.</summary>
        [Fact]
        public void ResumeTail_RestoresTailClock_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.Playing; // строка ResumeTail ведёт в Playing до действия: отметку отката и меню снимает шаг
            playback.ResumeTail();
            Assert.False(carrier.Halted);
            Assert.False(flags.StopPoseRollback);
            Assert.False(flags.PauseMenuOpen);
            Assert.Equal(owner.SpeedFactor, owner.TailClock.LastRate); // часы хвоста идут (S4, T98c)
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B1): действие ResumeWithRollback — прежний путь «Продолжить» с откатом:
        /// отметка снимается, отсчёт «Приготовиться» 3 с без пуска; шага нет.</summary>
        [Fact]
        public void ResumeWithRollback_CountdownPrepare_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.Prepare; // строка ResumeWithRollback ведёт в Prepare до действия: отметку отката снимает шаг, шаг даёт «Приготовиться»
            playback.ResumeWithRollback();
            Assert.False(flags.StopPoseRollback); // отметка снята шагом (S102)
            Assert.True(flags.ResumeCountdown);
            Assert.Equal(3, state.CountdownRemaining);
            Assert.True(carrier.Halted); // пуска нет: отсчёт «Приготовиться» (S102)
            Assert.Contains("ShowPrepare Приготовиться", view.Calls);
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B1): действия PrepareEnd, PrepareEndTail и PrepareEndHalted — конец
        /// отсчёта «Приготовиться» без шага: остаток обнулён, отметку «Приготовиться» снимает шаг,
        /// куда строка ведёт автомат до действия (C1c-1); Tail пускает часы хвоста, Halted не
        /// пускает трек (остаётся на паузе).</summary>
        [Fact]
        public void PrepareEnd_andTail_andHalted_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.Prepare; state.CountdownRemaining = 1; // шёл отсчёт «Приготовиться»
            flow.Step = PlaySteps.Playing; // строка PrepareEnd ведёт в Playing до действия
            playback.PrepareEnd();
            Assert.Equal(0, state.CountdownRemaining);
            Assert.False(flags.ResumeCountdown); // отметка «Приготовиться» снята
            Assert.False(carrier.Halted); // обычный пуск
            Assert.Contains("ShowPrepare null", view.Calls);
            Assert.Empty(owner.Steps);

            carrier.Halted = true; flow.Step = PlaySteps.Prepare; state.CountdownRemaining = 1;
            flow.Step = PlaySteps.Playing; // строка PrepareEndTail ведёт в Playing до действия
            playback.PrepareEndTail();
            Assert.Equal(0, state.CountdownRemaining);
            Assert.False(carrier.Halted);
            Assert.Equal(owner.SpeedFactor, owner.TailClock.LastRate); // часы хвоста
            Assert.Empty(owner.Steps);

            carrier.Halted = true; flow.Step = PlaySteps.Prepare; state.CountdownRemaining = 1;
            flow.Step = PlaySteps.Paused; // строка PrepareEndHalted (носитель закрыт) ведёт в Paused до действия
            playback.PrepareEndHalted();
            Assert.Equal(0, state.CountdownRemaining);
            Assert.True(carrier.Halted); // носитель не открыт: пуск не нужен
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B1): путь RestartFromEnd — подготовка продолжения и пуск с нуля через
        /// шов владельца RestartFromZeroByEffect (зовёт restart.Restart задачи B2; сам путь фичи
        /// ведёт факт координатора Final | Press PlayPause на конце); шага нет.</summary>
        [Fact]
        public void RestartFromEnd_CallsRestartByEffect_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            playback.PrepareEndRestart(); // тот же шов, что у RestartFromEnd фичи
            Assert.Contains("RestartFromZeroByEffect", owner.Calls);
            Assert.False(flags.PauseMenuOpen); // ResumePrep
            Assert.Empty(owner.Steps);
        });

        /// <summary>Факт (B3): действие PauseFromStopPose — пауза с отметкой отката и меню,
        /// кнопка синхронна; шага нет: его пишет автомат.</summary>
        [Fact]
        public void PauseFromStopPose_SetsRollback_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.PauseMenu + PlaySteps.StopSuffix; // строка позы остановки ведёт в PauseMenu.Stop до действия
            playback.PauseFromStopPose();
            Assert.True(carrier.Halted);
            Assert.True(flags.StopPoseRollback);
            Assert.True(flags.PauseMenuOpen);
            Assert.Contains("SetPlayButton True", view.Calls);
            Assert.Empty(owner.Steps);
        });

        /// <summary>Записывающий владелец (IPlaybackOwner): читаемые флаги и вызовы тел AttemptPlayback.</summary>
        private sealed class RecordingOwner : IPlaybackOwner
        {
            public List<string> Calls = new List<string>(); public List<string> Steps = new List<string>();
            public (bool Done, double Sec)? EndPreviewArgs, AppendAttemptsArgs;
            public bool MediaOk { get; set; } public bool Media2Ok { get; set; } public bool VideoOk { get; set; }
            public bool MusicEnded { get; set; } public bool SpeedSoundOpened { get; set; }
            public double SpeedFactor { get; set; } = 1.0; public double SpeedSoundStep { get; set; } = 1.0;
            public int ViewCount { get; set; } = 1; public double StopPoseStartClock { get; set; } public double Seconds { get; set; }
            public DateTime RestartClockGuardUtc { set { } }
            public string? SpeedSoundFile { get; set; }
            public UiMode UiMode { get; set; } = UiMode.Debug; public string MenuHintText { get; } = "подсказка владельца";
            public StubClock TailClock { get; } = new StubClock(); // часы хвоста доступны факту для проверки скорости
            public IAttemptClock MusicTailClock => TailClock;
            public string Pos() => "pos"; public double ClockSeconds() => Seconds;
            public void EndPreview(bool done, double sec) { EndPreviewArgs = (done, sec); Calls.Add("EndPreview"); }
            public void AppendAttemptsForAll(bool done, double sec) { AppendAttemptsArgs = (done, sec); Calls.Add("AppendAttemptsForAll"); }
            public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
            public void StepTo(string step) { Steps.Add(step); Calls.Add("StepTo " + step); }
            public void StepByFlags() => Calls.Add("StepByFlags");
            public void RestartFromZeroCore(bool viaStartGate) { } // в фактах не зовётся: ветки с носителем закрыты охранами
            public void RestartFromZeroByEffect(string fromStep) => Calls.Add("RestartFromZeroByEffect"); // пуск с нуля действием Restart задачи B2 (B1)
            public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
            public void ShowFinalOverlayByMode() => Calls.Add("ShowFinalOverlayByMode");
        }

        /// <summary>Заглушка часов трека (IAttemptClock): факты не ведут музыку, хранит запись скорости.</summary>
        internal sealed class StubClock : IAttemptClock
        {
            public double LastRate = -1;
            public void SetRate(double rate) => LastRate = rate;
            public void Restart() { }
        }
    }
}
