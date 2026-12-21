// MainWindow.Media.cs — носители и музыка: пересылки области в MediaFeature.
// Фича вынесена в Features/MediaFeature.cs (T111f5b, specs/player/trial-architecture.md,
// «Шаблон выноса фичи»): методы области переехали туда слово в слово; здесь остались
// пересылки для чужих вызовов (шаг 5 шаблона), свойство фичи и явные реализации
// IMediaHost — члены окна (в том числе поля области, оставшиеся в окне по дополнению
// к задаче), одноимённые методы private в файлах других областей, их видимость задача
// не меняет.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IMediaHost, IGameChecks
    {
        private MediaFeature? _mediaFeature;

        /// <summary>Фича «носители» (видео, музыка, скорость) и показ (T111f5b): создаётся
        /// лениво, при первом обращении из пересылок.</summary>
        private MediaFeature mediaFeature => _mediaFeature ??= new MediaFeature(this, game, media, soundValue, countdownText);

        // --- Пересылки: методы зовутся из других областей окна и из проверок (шаблон, шаг 5) ---
        private void ApplyVideoLayout() => mediaFeature.ApplyVideoLayout();
        private Task EnsureMusicOpenedAsync(int generation, string musicPath) => mediaFeature.EnsureMusicOpenedAsync(generation, musicPath);
        private void StartPreview() => mediaFeature.StartPreview();
        private void StopPreviewByButton() => mediaFeature.StopPreviewByButton();
        private void EndPreview(bool done, double sec) => mediaFeature.EndPreview(done, sec);
        private void ApplySpeedSound() => mediaFeature.ApplySpeedSound();
        private void RemoveSpeedSound() => mediaFeature.RemoveSpeedSound();
        private void TrackSpeedSound() => mediaFeature.TrackSpeedSound();
        private string? FindVideo(string? fileName) => mediaFeature.FindVideo(fileName);
        private string? FindMusic(string seq) => mediaFeature.FindMusic(seq);
        private string? MusicFromCatalog(string seq) => mediaFeature.MusicFromCatalog(seq);
        private string Pos() => mediaFeature.Pos();
        private string Dur() => mediaFeature.Dur();

        // --- Поведение окна вне области, которое зовёт переносимый код фичи. Явные
        // реализации: одноимённые методы окна private в файлах других областей (Card,
        // Play, Login, Startup, Journal, Duo, Other) — задача их видимость не меняет. ---
        void IMediaHost.SetStatus(string text) => SetStatus(text);
        void IMediaHost.HideFinalOverlay() => HideFinalOverlay();
        void IMediaHost.SetPauseMenu(bool open) => SetPauseMenu(open);
        void IMediaHost.ResetStopPoseTrackers() => ResetStopPoseTrackers();
        void IMediaHost.RestartFromZero() => RestartFromZero();
        void IMediaHost.ShowPreGame(bool on) => ShowPreGame(on);
        double IMediaHost.ClockSeconds() => ClockSeconds();
        void IMediaHost.UpdatePlayButton() => UpdatePlayButton();
        bool IMediaHost.DuoAttemptOn() => DuoAttemptOn();
        void IMediaHost.CatalogHistoryFields(out string style, out string level, out string typeNo, out string title) => CatalogHistoryFields(out style, out level, out typeNo, out title);
        string IMediaHost.HistoryPath(string profileId) => HistoryPath(profileId);
        void IMediaHost.SayDebug(string line) => SayDebug(line);
        string IMediaHost.RepoRoot() => RepoRoot();
        void IMediaHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        void IMediaHost.ShowPreviewDoneScreen() => preGame.Show(PreGameScreen.PreviewDone);
        void IMediaHost.PreviewHistoryUpdated(IReadOnlyList<TrialAttempt> attempts) => preGame.SetHistory(attempts);
        void IMediaHost.SetTailClockRate(double rate) => musicTailClock.SetRate(rate);
        IEnumerable<string?> IMediaHost.DuoProfileIds() => duoPlayers.Select(run => run.ProfileId);

        // --- Поля области, оставшиеся в окне (дополнение к T111f5b): доступ фичи через
        // поверхность. Только чтение — если переносимый код их не пишет. ---
        Options IMediaHost.Opts => opts;
        UiMode IMediaHost.UiMode => uiMode;
        ProfileStoreState IMediaHost.Profiles => profiles;
        IReadOnlyList<RecordEntry> IMediaHost.Catalog => catalog;
        IReadOnlyList<TrialAttempt> IMediaHost.History { get => history; set => history = value; }
        string IMediaHost.HistoryOwner => historyOwner;
        bool IMediaHost.DemoHistory => demoHistory;
        bool IMediaHost.Paused { get => paused; set => paused = value; }
        bool IMediaHost.PreviewMode { get => previewMode; set => previewMode = value; }
        bool IMediaHost.ResumeCountdown { get => resumeCountdown; set => resumeCountdown = value; }
        bool IMediaHost.StopPoseRollback { get => stopPoseRollback; set => stopPoseRollback = value; }
        int IMediaHost.CountdownRemaining { get => countdownRemaining; set => countdownRemaining = value; }
        bool IMediaHost.MediaOk => mediaOk;
        bool IMediaHost.VideoOk => videoOk;
        bool IMediaHost.MusicEnded => musicEnded;
        bool IMediaHost.Media2Ok => media2Ok;
        int IMediaHost.ViewCount => viewCount;
        string? IMediaHost.CurrentMusicFile => currentMusicFile;
        int IMediaHost.MediaGeneration => mediaGeneration;
        double IMediaHost.SpeedFactor => speedFactor;
        DispatcherTimer IMediaHost.CountdownTimer => countdownTimer;
        MediaElement IMediaHost.Media2 => media2;
        MediaElement IMediaHost.SpeedMedia => speedMedia;
        Grid IMediaHost.VideoPanel => videoPanel;
        Grid IMediaHost.GhostPanel => ghostPanel;
        Grid IMediaHost.SecondViewPanel => secondViewPanel;
        string? IMediaHost.SpeedSoundFile { get => speedSoundFile; set => speedSoundFile = value; }
        double IMediaHost.SpeedSoundStep { get => speedSoundStep; set => speedSoundStep = value; }
        bool IMediaHost.SpeedSoundOpened { get => speedSoundOpened; set => speedSoundOpened = value; }
        string? IMediaHost.SpeedSoundFailedFile { get => speedSoundFailedFile; set => speedSoundFailedFile = value; }
        double IMediaHost.SpeedSoundFailedStep { get => speedSoundFailedStep; set => speedSoundFailedStep = value; }
        string? IMediaHost.SpeedSoundFailMessage { set => speedSoundFailMessage = value; }
        DateTime IMediaHost.SpeedSoundAppliedUtc { get => speedSoundAppliedUtc; set => speedSoundAppliedUtc = value; }
        string? IMediaHost.SpeedSoundPendingSource { get => speedSoundPendingSource; set => speedSoundPendingSource = value; }
        int IMediaHost.SpeedSoundRetries { get => speedSoundRetries; set => speedSoundRetries = value; }

        // --- Поверхность проверок IGameChecks (T111f5a2): записи флагов носителей от водителей
        // проверок и снимков. Когда флаги переедут к владельцу (MediaFeature, T111f3-lite),
        // поменяются только эти строки — водители зовут IGameChecks. ---
        void IGameChecks.SetMediaOk(bool value) => mediaOk = value;
        void IGameChecks.SetMusicEnded(bool value) => musicEnded = value;
    }
}
