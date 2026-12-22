// T111f8w: AttemptPlayback без окна (spec T111f8w): сущность строится со StubAttemptView, новым
// PlayState, записывающим владельцем RecordingOwner (IPlaybackOwner) и настоящим DispatcherTimer;
// носители и журнал переданы как null! (заглушки) — охраны тел гарантируют, что носители не тронуты
// (MediaOk = false либо Paused на входе FinishPlayback). Все факты — без обращения к носителям.

using System;
using System.Collections.Generic;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Управление воспроизведением без окна (T111f8w): плей/пауза, меню паузы, конец носителя.</summary>
    public class AttemptPlaybackTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: таймер).</summary>
        private void Run(Action<AttemptPlayback, StubAttemptView, RecordingOwner, PlayState> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new RecordingOwner();
                body(new AttemptPlayback(view, state, null!, null!, null!, new DispatcherTimer(), null, owner), view, owner, state); // носители null: охраны тел гарантируют, что их не трогают
            });
        }

        /// <summary>Факт 1: кнопка плей/пауза синхронна паузе — при паузе и без неё.</summary>
        [Fact]
        public void UpdatePlayButton_ReflectsPaused() => Run((playback, view, _, state) =>
        {
            state.Paused = true;
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            state.Paused = false;
            view.Calls.Clear();
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton False", "SetPlaying True", "SetPaused False" }, view.Calls);
        });

        /// <summary>Факт 2: ядро меню паузы — флаг, подсказка с текстом владельца и меню; закрытие без подсказки.</summary>
        [Fact]
        public void SetPauseMenuCore_SetsFlagHintAndView() => Run((playback, view, owner, state) =>
        {
            playback.SetPauseMenuCore(true);
            Assert.True(state.PauseMenuOpen); // флаг в держателе состояния
            Assert.Equal(new[] { "SetPauseMenuHint " + owner.MenuHintText, "SetPauseMenu True" }, view.Calls);
            view.Calls.Clear();
            playback.SetPauseMenuCore(false);
            Assert.False(state.PauseMenuOpen);
            Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls); // закрытие подсказку не ставит
        });

        /// <summary>Факт 3: вход меню паузы пишет шаг через владельца — открытие PauseMenu, закрытие по полям.</summary>
        [Fact]
        public void SetPauseMenu_StepsViaOwner() => Run((playback, view, owner, _) =>
        {
            playback.SetPauseMenu(true);
            Assert.Equal(new[] { PlaySteps.PauseMenu }, owner.Steps); // открытие: шаг через владельца
            playback.SetPauseMenu(false);
            Assert.Equal(new[] { "StepTo " + PlaySteps.PauseMenu, "StepByFlags" }, owner.Calls); // закрытие: шаг по полям
        });

        /// <summary>Факт 4: охраны TogglePlay (носитель, ожидание позы, показ, отсчёт «Приготовиться») —
        /// ни одного вызова вида и владельца, записи флагов нет.</summary>
        [Fact]
        public void TogglePlay_Guards_Quiet() => Run((playback, view, owner, state) =>
        {
            playback.TogglePlay(); // носитель не открыт (MediaOk = false)
            owner.MediaOk = true;
            state.StartGate = true;
            playback.TogglePlay(); // ожидание начальной позы
            state.StartGate = false; state.PreviewMode = true;
            playback.TogglePlay(); // показ
            state.PreviewMode = false;
            state.Paused = true;
            state.ResumeCountdown = true;
            playback.TogglePlay(); // отсчёт «Приготовиться» не перебивается
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(state.StopPoseRollback); // записи флагов нет
        });

        /// <summary>Факт 5: маршрутизация PlayOrResume — ожидание позы без вызовов, пауза с откатом
        /// уходит в продолжение (отсчёт «Приготовиться»), пауза с итогом — в TogglePlay (тихо).</summary>
        [Fact]
        public void PlayOrResume_RoutesByState() => Run((playback, view, owner, state) =>
        {
            state.Paused = true; state.StartGate = true;
            playback.PlayOrResume(); // ожидание начальной позы: возврат без вызовов
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            state.StartGate = false; state.StopPoseRollback = true;
            playback.PlayOrResume(); // продолжение с откатом: отсчёт «Приготовиться» (носитель не тронут)
            Assert.True(state.ResumeCountdown);
            Assert.Equal(3, state.CountdownRemaining);
            Assert.Contains("StepTo " + PlaySteps.Prepare, owner.Calls);
            view.Calls.Clear(); owner.Calls.Clear();
            state.FinalShown = true;
            playback.PlayOrResume(); // пауза с итогом: TogglePlay молчит по охране носителя
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
        });

        /// <summary>Факт 6: ResumeFromPause без отметки отката зовёт TogglePlay — выход по охране носителя, ничего не пишет.</summary>
        [Fact]
        public void ResumeFromPause_WithoutRollback_IsQuiet() => Run((playback, view, owner, state) =>
        {
            state.Paused = true;
            playback.ResumeFromPause();
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(state.ResumeCountdown);
            Assert.False(state.StopPoseRollback);
        });

        /// <summary>Факт 7: FinishPlayback в показе — только конец показа через владельца, без итога и без шага.</summary>
        [Fact]
        public void FinishPlayback_InPreview_EndsPreviewOnly() => Run((playback, view, owner, state) =>
        {
            state.PreviewMode = true;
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
        public void FinishPlayback_OnPause_WritesFinalViaOwner() => Run((playback, view, owner, state) =>
        {
            state.Paused = true;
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
            public void StepByFlags() => Calls.Add("StepByFlags");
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
