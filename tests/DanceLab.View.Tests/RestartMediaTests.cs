// T111f8x1: RestartMedia.FromZero без окна (T111f8x1, specs/player/architecture.md):
// записывающий владелец RecordingOwner (IRestartOwner) и заглушки вида StubCarrierView
// (T112s-c6d, без элементов WPF; каждый вызов носителя в журнале заглушки).
// Обязательные факты — при MediaOk = false носители гарантированно не трогаются.
// T112s-b11: строку статуса FromZero пишет в IRecordCardActions — владельцем же
// (RecordingOwner : IRecordCardActions, статусы в Statuses).

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Перезапуск носителей с нуля (T111f8x1) без окна: владелец записывает вызовы,
    /// носители — заглушки вида StubCarrierView (T112s-c6d).</summary>
    public class RestartMediaTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private void Run(Action<RecordingOwner, StubCarrierView, StubCarrierView, StubCarrierView> body)
        {
            StaRunner.Run(() =>
            {
                var owner = new RecordingOwner();
                // заглушки вида: каждый вызов носителя попадает в журнал заглушки (T112s-c6d)
                var media = new StubCarrierView();
                var media2 = new StubCarrierView();
                var speedMedia = new StubCarrierView();
                body(owner, media, media2, speedMedia);
            });
        }

        /// <summary>Факт 1 (без носителя, игра): поколение выросло на 1, одна строка статуса без
        /// имени файла, часы резерва перезапущены ровно один раз, остальное не трогается.</summary>
        [Fact]
        public void FromZero_NoMedia_Game_IncrementsGenerationAndStatuses()
        {
            Run((owner, media, media2, speedMedia) =>
            {
                media.Position = TimeSpan.FromSeconds(3); // носитель не трогается: позиция останется
                owner.CurrentMusicFile = "mLO1.wav";
                owner.UiMode = UiMode.Game;
                owner.MediaGeneration = 5;
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: false); // карточка статусов — владелец (T112s-b11)
                Assert.Equal(6, owner.MediaGeneration); // сторож остановлен: поколение выросло на 1
                Assert.Equal(new[] { "Музыка не открылась. Попытка пойдёт без звука." }, owner.Statuses);
                Assert.Empty(owner.Diag); // RestartDiag не зовётся
                Assert.Equal(1, owner.Fallback.Restarts); // часы резерва: ровно один Restart
                Assert.False(owner.RestartClockWritten || owner.SpeedSoundWritten); // записей RestartClock* и SpeedSound* нет
                Assert.Equal(3, media.Position.TotalSeconds); // носитель не тронут
            });
        }

        /// <summary>Факт 2 (без носителя, отладка): текст статуса с именем файла.</summary>
        [Fact]
        public void FromZero_NoMedia_Debug_StatusNamesFile()
        {
            Run((owner, media, media2, speedMedia) =>
            {
                owner.CurrentMusicFile = "mLO1.wav"; // UiMode.Debug по умолчанию
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: false);
                Assert.Equal(new[] { "Музыка не открылась: mLO1.wav. Часы трека идут без музыки." }, owner.Statuses);
                Assert.Equal(1, owner.MediaGeneration); // поколение выросло на 1
                Assert.Equal(1, owner.Fallback.Restarts);
                Assert.Empty(owner.Diag);
                Assert.False(owner.RestartClockWritten || owner.SpeedSoundWritten);
            });
        }

        /// <summary>Факт 3 (без носителя, музыки нет): только часы резерва перезапущены.</summary>
        [Fact]
        public void FromZero_NoMedia_NoMusic_OnlyFallbackClockRestarts()
        {
            Run((owner, media, media2, speedMedia) =>
            {
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: false);
                Assert.Equal(0, owner.MediaGeneration); // поколение не меняется
                Assert.Empty(owner.Statuses); // SetStatus не зовётся
                Assert.Empty(owner.Diag);
                Assert.Equal(1, owner.Fallback.Restarts); // часы резерва: ровно один Restart
                Assert.False(owner.RestartClockWritten || owner.SpeedSoundWritten);
            });
        }

        /// <summary>Факт 4 (видео, оба вида: носитель на нуле и рестарт на ходу): Stop+позиция
        /// нуль — оба вида на нуле, записей RestartClock*/SpeedSound*, диагностики и статуса нет.</summary>
        [Fact]
        public void FromZero_Video_PutsBothViewsOnZero()
        {
            Run((owner, media, media2, speedMedia) =>
            {
                owner.MediaOk = true;
                owner.VideoOk = true;
                owner.Media2Ok = true;
                owner.ViewCount = 2;
                media.Position = TimeSpan.FromSeconds(7);
                media2.Position = TimeSpan.FromSeconds(7);
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: true);
                Assert.Equal(0, media.Position.TotalSeconds);
                Assert.Equal(0, media2.Position.TotalSeconds);
                media.Position = TimeSpan.FromSeconds(7); // тот же путь при рестарте на ходу
                media2.Position = TimeSpan.FromSeconds(7);
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: false);
                Assert.Equal(0, media.Position.TotalSeconds);
                Assert.Equal(0, media2.Position.TotalSeconds);
                Assert.False(owner.RestartClockWritten || owner.SpeedSoundWritten); // videoOk: окна защиты нет
                Assert.Empty(owner.Diag);
            });
        }

        /// <summary>Факт 5 (музыка на ходу, второй носитель звука открыт): переоткрытие — источник
        /// тот же, диагностика «музыка-закрыта» и «второй-закрыт», окно защиты часов открыто,
        /// второй носитель звука ждёт переоткрытия.</summary>
        [Fact]
        public void FromZero_MusicRunning_SpeedSound_ReopensBoth()
        {
            Run((owner, media, media2, speedMedia) =>
            {
                owner.MediaOk = true;
                owner.VideoOk = false;
                owner.SpeedSoundFile = "x.wav";
                owner.SpeedSoundOpened = true;
                media.SourceValue = new Uri("file:///C:/tmp/x.wav"); // источник заглушки (T112s-c6d)
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: false);
                Assert.Equal(new[] { "музыка-закрыта", "второй-закрыт" }, owner.Diag);
                Assert.Equal("file:///C:/tmp/x.wav", media.Source!.ToString()); // источник тот же после закрытия
                Assert.False(owner.SpeedSoundOpened); // второй закрыт: ждёт переоткрытия
                Assert.Equal("x.wav", owner.SpeedSoundPendingSourceValue);
                Assert.True(owner.RestartClockWritten); // окно защиты часов открыто
                Assert.True(owner.RestartClockResetWritten); // часы сброшены (ревью T112s-c10a: ловит удаление вызова)
                Assert.True(owner.SpeedSoundWritten); // SpeedSoundAppliedUtc записан
            });
        }

        /// <summary>Факт 6 (носитель на нуле, без видео): окно защиты часов закрыто (MinValue).</summary>
        [Fact]
        public void FromZero_NoVideo_AtZero_ClosesClockGuardWindow()
        {
            Run((owner, media, media2, speedMedia) =>
            {
                owner.MediaOk = true;
                owner.VideoOk = false;
                media.Position = TimeSpan.FromSeconds(7);
                RestartMedia.FromZero(owner, media, media2, speedMedia, () => owner, stoppedAtZero: true);
                Assert.Equal(0, media.Position.TotalSeconds);
                Assert.Equal(DateTime.MinValue, owner.RestartClockGuardUtcValue);
                Assert.True(owner.RestartClockWritten); // MinValue и флаг пишет только Clear (ревью T112s-c10a: ловит удаление вызова)
                Assert.False(owner.SpeedSoundWritten);
                Assert.Empty(owner.Diag); // ветка музыки не идёт: диагностики нет
                Assert.Equal(0, owner.Fallback.Restarts);
            });
        }

        /// <summary>Записывающий владелец (IRestartOwner, с T112s-b11 ещё IRecordCardActions):
        /// строки статуса, вызовы диагностики, факт записи RestartClock*/SpeedSound* и их
        /// значения, счётчик поколения.</summary>
        private sealed class RecordingOwner : IRestartOwner, IRecordCardActions
        {
            public List<string> Statuses = new List<string>();
            public List<string> Diag = new List<string>();
            public bool RestartClockWritten, SpeedSoundWritten;
            public DateTime RestartClockGuardUtcValue; public string? SpeedSoundPendingSourceValue;
            public bool MediaOk { get; set; } public bool Media2Ok { get; set; } public bool VideoOk { get; set; }
            public int ViewCount { get; set; } = 1; public int MediaGeneration { get; set; }
            public string? CurrentMusicFile { get; set; } public string? SpeedSoundFile { get; set; }
            public bool SpeedSoundOpened { get; set; }
            // T112s-c10a: операции владельца IRestartStateOps вместо снятых set-членов: те же флаги и значения записей
            public void ClearRestartClockGuard() { RestartClockWritten = true; RestartClockGuardUtcValue = DateTime.MinValue; }
            public void ArmRestartClockGuard(DateTime nowUtc) { RestartClockWritten = true; RestartClockGuardUtcValue = nowUtc; }
            public bool RestartClockResetWritten; // отдельный флаг вызова ResetRestartClock (ревью T112s-c10a: ловит удаление вызова)
            public void ResetRestartClock() { RestartClockResetWritten = true; }
            public void ResetSpeedSoundForRestart(DateTime nowUtc, string? pendingSource) { SpeedSoundOpened = false; SpeedSoundWritten = true; SpeedSoundPendingSourceValue = pendingSource; }
            public void NextMediaGeneration() { MediaGeneration++; }
            public void ClearMusicEnded() { MusicEnded = false; }
            public void NextRestartDiagRun() { RestartDiagRun++; }
            public UiMode UiMode { get; set; } = UiMode.Debug;
            public void RestartDiag(string who, string extra) => Diag.Add(who); public void SetStatus(string text) => Statuses.Add(text); // SetStatus — IRecordCardActions (T112s-b11)
            public RecordingClock Fallback { get; } = new RecordingClock();
            public IAttemptClock FallbackClock => Fallback;

            // --- T111f8x2: контракт IRestartOwner дополнен телами группы «отсчёт и рестарт»
            // (AttemptRestart); реализации ниже — только для сборки, факты этого файла их не зовут.
            // T112s-b11: проходные AttemptParams, TogglePlay и AppendAttemptsForAll убраны из
            // контракта и из заглушки ---
            public bool MusicEnded { get; set; }
            public double SpeedSoundStep { get; } = 1.0;
            public System.Diagnostics.Stopwatch RestartDiagClock { get; } = new System.Diagnostics.Stopwatch();
            public int RestartDiagRun { get; set; }
            public List<string> RestartDiagLines { get; } = new List<string>();
            public int CountdownIndex { get; set; }
            public DanceLab.Core.Canonical.CanonicalTrack? Track { get; set; }
            public string Seq { get; } = "seq";
            public string? Regress { get; set; }
            public IAttemptBody SoloBody { get; } = new StubAttemptBody();
            public string AttemptPlayersText() => "игроки";
            public void HideFinalOverlayCore() { }
            public void SetPauseMenuCore(bool open) { }
            public void ClosePauseCameraScreensCore() { }
            public void UpdatePlayButton() { }
            public bool StartGateWanted() => false;
            public void ResetStopPoseTrackers() { }
            public void ResetStartGateHold() { }
            public bool DuoAttemptOn() => false;
            public void StartDuoAttempt() { }
            public double StopPoseStartClock { get; set; } // слой носителя (T112s-b9): не используется в этих тестах
            public string Pos() => "pos";
            public double ClockSeconds() => 0;
            // --- состояние попытки (T112a4-a2): не используется в этих тестах ---
            public void ResetScoreFields(bool closeAttempt) { }
            public void SetTrackScorer(DanceLab.Core.Canonical.CanonicalTrack? track) { }
            // --- IRecordCardActions (T112s-b11): статусы выше, прочее пусто ---
            public void BackToLibrary() { }
            public RecordEntry? TitleEntry(string seq) => null;
        }

        /// <summary>Часы резерва с подсчётом перезапусков (IAttemptClock): общий StubAttemptClock
        /// вызовы не запоминает, поэтому здесь свой класс с счётчиком Restart.</summary>
        private sealed class RecordingClock : IAttemptClock
        {
            public int Restarts;
            public void SetRate(double rate) { } public void Restart() => Restarts++;
        }
    }
}
