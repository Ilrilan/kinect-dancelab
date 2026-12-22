// T111f8w: AttemptPlayback без окна (spec T111f8w): сущность строится со StubAttemptView, новым
// PlayState (с двойником потока StubAttemptFlow, T111f3c2b), записывающим владельцем
// RecordingOwner (IPlaybackOwner) и настоящим DispatcherTimer; носители и журнал переданы как
// null! (заглушки) — охраны тел гарантируют, что носители не тронуты (MediaOk = false либо
// Paused на входе FinishPlayback); факт 4a берёт настоящий MediaElement с Manual. Все факты —
// без обращения к носителям, кроме факта 4a.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Управление воспроизведением без окна (T111f8w): плей/пауза, меню паузы, конец носителя.
    /// С T111f3c2b факты держат двойник потока StubAttemptFlow: признаки хода читаются из данных
    /// держателя и шага двойника.</summary>
    public class AttemptPlaybackTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: таймер и носитель).</summary>
        private void Run(Action<AttemptPlayback, StubAttemptView, RecordingOwner, PlayState, StubAttemptFlow> body,
            bool withMedia = false)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var flow = new StubAttemptFlow();
                var state = new PlayState(flow);
                var owner = new RecordingOwner();
                var media = withMedia ? new MediaElement { LoadedBehavior = MediaState.Manual } : null; // носитель: Manual — как в RestartMediaTests
                body(new AttemptPlayback(view, state, media!, null!, null!, new DispatcherTimer(), null, owner), view, owner, state, flow); // остальные носители null: охраны тел гарантируют, что их не трогают
            });
        }

        /// <summary>Факт 1: кнопка плей/пауза синхронна паузе — при паузе и без неё.</summary>
        [Fact]
        public void UpdatePlayButton_ReflectsPaused() => Run((playback, view, _, state, _) =>
        {
            state.Held = true;
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            state.Held = false;
            view.Calls.Clear();
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton False", "SetPlaying True", "SetPaused False" }, view.Calls);
        });

        /// <summary>Факт 2: ядро меню паузы — подсказка с текстом владельца и меню; закрытие без подсказки.
        /// Записи PauseMenuOpen нет (T111f3c2b): признак читается из шага.</summary>
        [Fact]
        public void SetPauseMenuCore_SetsFlagHintAndView() => Run((playback, view, owner, state, _) =>
        {
            playback.SetPauseMenuCore(true);
            Assert.Equal(new[] { "SetPauseMenuHint " + owner.MenuHintText, "SetPauseMenu True" }, view.Calls);
            view.Calls.Clear();
            playback.SetPauseMenuCore(false);
            Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls); // закрытие подсказку не ставит
        });

        /// <summary>Факт 3: вход меню паузы пишет шаг через владельца — открытие PauseMenu, закрытие по полям
        /// (меню закрыто группой: пометка PauseMenuOpen = false, T111f3c2b).</summary>
        [Fact]
        public void SetPauseMenu_StepsViaOwner() => Run((playback, view, owner, state, flow) =>
        {
            flow.Step = PlaySteps.Paused; // «на ступени»: пауза без меню
            playback.SetPauseMenu(true);
            Assert.Equal(new[] { PlaySteps.PauseMenu }, owner.Steps); // открытие: шаг через владельца
            playback.SetPauseMenu(false);
            Assert.Equal(new[] { "StepTo " + PlaySteps.PauseMenu, "StepByFlags " + state.Paused }, owner.Calls); // закрытие: шаг по полям (пауза носителя остаётся)
        });

        /// <summary>Факт 4: охраны TogglePlay (носитель, ожидание позы, показ, отсчёт «Приготовиться») —
        /// ни одного вызова вида и владельца, записи флагов нет.</summary>
        [Fact]
        public void TogglePlay_Guards_Quiet() => Run((playback, view, owner, state, flow) =>
        {
            playback.TogglePlay(); // носитель не открыт (MediaOk = false)
            owner.MediaOk = true;
            state.Gate = true;
            playback.TogglePlay(); // ожидание начальной позы
            state.Gate = false; state.PreviewOn = true;
            playback.TogglePlay(); // показ
            state.PreviewOn = false;
            state.Held = true;
            flow.Step = PlaySteps.Prepare; // отсчёт «Приготовиться» отмечен шагом (T111f3c2b)
            playback.TogglePlay(); // отсчёт «Приготовиться» не перебивается
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(state.StopPoseRollback); // записи флагов нет
        });

        /// <summary>Факт 4a (T111f3c2b): продолжение по концу отсчёта «Приготовиться» проходит охрану:
        /// на шаге Prepare с паузой вызов ResumeAfterPrepareCountdown доходит до ветки продолжения
        /// (носитель — настоящий MediaElement с Manual: продолжение пишет шаг Playing).</summary>
        [Fact]
        public void ResumeAfterPrepareCountdown_OnPrepare_PassesGuard() => Run((playback, view, owner, state, flow) =>
        {
            owner.MediaOk = true;
            state.Held = true;
            flow.Step = PlaySteps.Prepare;
            playback.ResumeAfterPrepareCountdown(); // охрана «отсчёт не перебивается» не действует (T111f3c2b)
            Assert.Contains("SetPauseMenu False", view.Calls); // меню закрыто в ветке продолжения
            Assert.Contains("StepTo " + PlaySteps.Playing, owner.Calls); // продолжение с места паузы
            Assert.False(state.Held); // пауза снята
        }, withMedia: true);

        /// <summary>Факт 5: маршрутизация PlayOrResume — ожидание позы без вызовов, пауза с откатом
        /// уходит в продолжение (отсчёт «Приготовиться»), пауза с итогом — в TogglePlay (тихо).</summary>
        [Fact]
        public void PlayOrResume_RoutesByState() => Run((playback, view, owner, state, flow) =>
        {
            state.Held = true; state.Gate = true;
            playback.PlayOrResume(); // ожидание начальной позы: возврат без вызовов
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            state.Gate = false;
            flow.Step = PlaySteps.Paused + PlaySteps.StopSuffix; // откат несёт шаг с суффиксом (T111f3c2b)
            playback.PlayOrResume(); // продолжение с откатом: отсчёт «Приготовиться» (носитель не тронут)
            Assert.Equal(3, state.CountdownRemaining);
            Assert.Contains("StepTo " + PlaySteps.Prepare, owner.Calls);
            view.Calls.Clear(); owner.Calls.Clear();
            state.FinalOn = true;
            playback.PlayOrResume(); // пауза с итогом: TogglePlay молчит по охране носителя
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
        });

        /// <summary>Факт 6: ResumeFromPause без отметки отката зовёт TogglePlay — выход по охране носителя, ничего не пишет.</summary>
        [Fact]
        public void ResumeFromPause_WithoutRollback_IsQuiet() => Run((playback, view, owner, state, _) =>
        {
            state.Held = true;
            playback.ResumeFromPause();
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(state.ResumeCountdown);
            Assert.False(state.StopPoseRollback);
        });

        /// <summary>Факт 7: FinishPlayback в показе — только конец показа через владельца, без итога и без шага.</summary>
        [Fact]
        public void FinishPlayback_InPreview_EndsPreviewOnly() => Run((playback, view, owner, state, _) =>
        {
            state.PreviewOn = true;
            owner.Seconds = 12.5;
            playback.FinishPlayback();
            Assert.Equal((true, 12.5), owner.EndPreviewArgs); // часы владельца
            Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
            Assert.Empty(owner.Steps); // StepTo не зовётся
            Assert.Empty(view.Calls);
        });

        /// <summary>Факт 8: FinishPlayback на паузе — длительность и история через владельца, шаг Final один раз,
        /// экраны закрываются через владельца; носитель уже стоит, media.Pause не зовётся.</summary>
        [Fact]
        public void FinishPlayback_OnPause_WritesFinalViaOwner() => Run((playback, view, owner, state, _) =>
        {
            state.Held = true;
            owner.MediaOk = true;
            owner.Seconds = 7.25;
            playback.FinishPlayback();
            Assert.Equal(7.25, state.FinalDurationSec);
            Assert.Equal((true, 7.25), owner.AppendAttemptsArgs); // те же часы владельца
            Assert.Equal(new[] { PlaySteps.Final }, owner.Steps); // шаг Final — один раз
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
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
            public IAttemptClock MusicTailClock { get; } = new StubClock();
            public string Pos() => "pos"; public double ClockSeconds() => Seconds;
            public void EndPreview(bool done, double sec) { EndPreviewArgs = (done, sec); Calls.Add("EndPreview"); }
            public void AppendAttemptsForAll(bool done, double sec) { AppendAttemptsArgs = (done, sec); Calls.Add("AppendAttemptsForAll"); }
            public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
            public void StepTo(string step) { Steps.Add(step); Calls.Add("StepTo " + step); }
            public void StepByFlags(PlayFlags flags) => Calls.Add("StepByFlags " + flags.Paused);
            public string RestartFromZeroCore(bool viaStartGate) => PlaySteps.Playing; // в фактах не зовётся: ветки с носителем закрыты охранами
            public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
            public void ShowFinalOverlayByMode() => Calls.Add("ShowFinalOverlayByMode");
        }

        /// <summary>Заглушка часов трека (IAttemptClock): факты не ведут музыку, хранит только запись скорости.</summary>
        private sealed class StubClock : IAttemptClock
        {
            public double LastRate = -1;
            public void SetRate(double rate) => LastRate = rate;
            public void Restart() { }
        }
    }
}
