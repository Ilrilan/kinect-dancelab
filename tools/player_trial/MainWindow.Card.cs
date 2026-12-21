// MainWindow.Card.cs — окно: пересылки области «карточка записи и каталог» в RecordCardFeature
// (T111f5b, specs/player/trial-architecture.md, раздел «Фичи», шаблон выноса). Методы и поля области
// переехали в Features/RecordCardFeature.cs слово в слово; здесь остались пересылки методов, которые
// зовут чужие области окна и проверки, свойство recordCard и явные реализации поверхности окна
// IRecordCardHost (члены окна вне области не менялись).
//
// Поверхности вида (IRecordCardView, IRecordCardGameView) объявлены в файле фичи; вид PreGameChrome
// объявляет IRecordCardView в строке класса PreGameChrome.Card.cs, GameChrome — в частице
// GameChrome.RecordCard.cs (файл GameChrome.cs общий с параллельными задачами).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.View;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : IRecordCardHost
    {
        private RecordCardFeature? _recordCard;

        /// <summary>Фича карточки записи и каталога (T111f5b): вид и окно передаются поверхностями.</summary>
        private RecordCardFeature recordCard => _recordCard ??= new RecordCardFeature(this, preGame, game);

        // --- пересылки (шаблон выноса, шаг 5): зовут другие области окна и проверки ---
        private void SetStatus(string text) => recordCard.SetStatus(text);
        private void OpenRecord(string seq) => recordCard.OpenRecord(seq);
        private List<RecordEntry> TakesOf(RecordEntry entry) => recordCard.TakesOf(entry);
        private string ResolveTake(string seq) => recordCard.ResolveTake(seq);
        private void StartFromCard() => recordCard.StartFromCard();
        private void BackToLibrary() => recordCard.BackToLibrary();
        private void LoadRecord(string seq) => recordCard.LoadRecord(seq);
        private RecordEntry? TitleEntry(string seq) => recordCard.TitleEntry(seq);
        private void OnSpeedChanged() => recordCard.OnSpeedChanged();
        private static string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry) => RecordCardFeature.GameTrackTitle(seq, gameForm, entry);

        // --- IRecordCardHost: члены окна вне области, которые зовёт перенесённый код фичи ---
        TextBlock IRecordCardHost.Status => status;
        TextBlock IRecordCardHost.SpeedValue => speedValue;
        Options IRecordCardHost.Opts { get => opts; set => opts = value; }
        List<RecordEntry> IRecordCardHost.Catalog { get => catalog; set => catalog = value; }
        TrialScorer? IRecordCardHost.Scorer { get => scorer; set => scorer = value; }
        TrialScore? IRecordCardHost.LastScore { get => lastScore; set => lastScore = value; }
        bool IRecordCardHost.AttemptOpen { get => attemptOpen; set => attemptOpen = value; }
        double IRecordCardHost.CoverageSum { get => coverageSum; set => coverageSum = value; }
        int IRecordCardHost.CoverageCount { get => coverageCount; set => coverageCount = value; }
        double IRecordCardHost.LastScoredT { get => lastScoredT; set => lastScoredT = value; }
        GhostLengths IRecordCardHost.GhostLen { get => ghostLen; set => ghostLen = value; }
        string IRecordCardHost.CardSeq { get => cardSeq; set => cardSeq = value; }
        double IRecordCardHost.SpeedFactor { get => speedFactor; set => speedFactor = value; }
        string? IRecordCardHost.PreviewOfferShownSeq { get => previewOfferShownSeq; set => previewOfferShownSeq = value; }
        int IRecordCardHost.SecondViewCorrections { get => secondViewCorrections; set => secondViewCorrections = value; }
        string? IRecordCardHost.CurrentVideoFile2 { get => currentVideoFile2; set => currentVideoFile2 = value; }
        string? IRecordCardHost.CurrentVideoFile { get => currentVideoFile; set => currentVideoFile = value; }
        int IRecordCardHost.ViewCount => viewCount;
        double IRecordCardHost.ReferenceGroundShift { get => referenceGroundShift; set => referenceGroundShift = value; }
        IReadOnlyList<TrialAttempt> IRecordCardHost.History => history;
        CanonicalTrack? IRecordCardHost.Track { get => track; set => track = value; }
        Dictionary<string, CamTrack> IRecordCardHost.CamTracks { get => camTracks; set => camTracks = value; }
        FrameFollower IRecordCardHost.Follower { get => follower; set => follower = value; }
        TrialParams IRecordCardHost.TrialParams => trialParams;
        string? IRecordCardHost.CurrentMusicFile { get => currentMusicFile; set => currentMusicFile = value; }
        bool IRecordCardHost.MusicEnded { get => musicEnded; set => musicEnded = value; }
        int IRecordCardHost.MediaGeneration { get => mediaGeneration; set => mediaGeneration = value; }
        double IRecordCardHost.LastVideoSeconds { get => lastVideoSeconds; set => lastVideoSeconds = value; }
        bool IRecordCardHost.StopPoseRollback { get => stopPoseRollback; set => stopPoseRollback = value; }
        bool IRecordCardHost.ResumeCountdown { get => resumeCountdown; set => resumeCountdown = value; }
        bool IRecordCardHost.StartGate { get => startGate; set => startGate = value; }
        bool IRecordCardHost.PreviewMode { get => previewMode; set => previewMode = value; }
        Slider IRecordCardHost.SpeedSlider => speedSlider;
        System.Windows.Threading.DispatcherTimer IRecordCardHost.CountdownTimer => countdownTimer;
        MediaElement IRecordCardHost.Media => media;
        MediaElement IRecordCardHost.Media2 => media2;
        MediaElement IRecordCardHost.SpeedMedia => speedMedia;
        GhostCanvas IRecordCardHost.Ghost => ghost;
        GhostCanvas IRecordCardHost.SecondGhost => secondGhost;
        GhostCanvas IRecordCardHost.ZoneGhostLeft => zoneGhostLeft;
        GhostCanvas IRecordCardHost.ZoneGhostRight => zoneGhostRight;
        bool IRecordCardHost.Paused { get => paused; set => paused = value; }
        bool IRecordCardHost.MediaOk { get => mediaOk; set => mediaOk = value; }
        bool IRecordCardHost.VideoOk { get => videoOk; set => videoOk = value; }
        bool IRecordCardHost.Media2Ok { get => media2Ok; set => media2Ok = value; }
        string? IRecordCardHost.SpeedSoundFile => speedSoundFile;
        string? IRecordCardHost.CurrentCamera { get => currentCamera; set => currentCamera = value; }
        string? IRecordCardHost.ViewCamera => viewCamera;
        UiMode IRecordCardHost.UiMode => uiMode;
        DateTime IRecordCardHost.RestartClockGuardUtc { get => restartClockGuardUtc; set => restartClockGuardUtc = value; }
        IRecordCardClock IRecordCardHost.FallbackClock => fallbackClockForward;
        IRecordCardClock IRecordCardHost.MusicTailClock => musicTailClockForward;
        IRecordCardDuoRun[] IRecordCardHost.DuoPlayers => duoPlayersForward;
        void IRecordCardHost.EnsureHistory() => EnsureHistory();
        void IRecordCardHost.UpdateCardViewCamera() => UpdateCardViewCamera();
        void IRecordCardHost.PopulateAngles(string? videoPath) => PopulateAngles(videoPath);
        void IRecordCardHost.UpdatePlayButton() => UpdatePlayButton();
        void IRecordCardHost.ShowPreGame(bool on) => ShowPreGame(on);
        void IRecordCardHost.StartAttempt() => StartAttempt();
        double IRecordCardHost.ClockSeconds() => ClockSeconds();
        void IRecordCardHost.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);
        void IRecordCardHost.ResetStartGateHold() => ResetStartGateHold();
        void IRecordCardHost.SetPauseMenu(bool open) => SetPauseMenu(open);
        void IRecordCardHost.ClosePauseCameraScreens() => ClosePauseCameraScreens();
        void IRecordCardHost.ResetStopPoseTrackers() => ResetStopPoseTrackers();
        void IRecordCardHost.HideFinalOverlay() => HideFinalOverlay();
        void IRecordCardHost.RecomputeStopPoseIntervals() => RecomputeStopPoseIntervals();
        void IRecordCardHost.ApplySecondViewSource() => ApplySecondViewSource();
        void IRecordCardHost.ApplyVideoLayout() => ApplyVideoLayout();
        void IRecordCardHost.RestartFromZero() => RestartFromZero();
        Task IRecordCardHost.EnsureMusicOpenedAsync(int generation, string musicPath) => EnsureMusicOpenedAsync(generation, musicPath);
        void IRecordCardHost.ApplySpeedSound() => ApplySpeedSound();
        void IRecordCardHost.RemoveSpeedSound() => RemoveSpeedSound();
        string? IRecordCardHost.FindVideo(string? fileName) => FindVideo(fileName);
        string? IRecordCardHost.FindMusic(string seq) => FindMusic(seq);
        string? IRecordCardHost.MusicFromCatalog(string seq) => MusicFromCatalog(seq);
        Dictionary<string, CamTrack> IRecordCardHost.LoadCamRoot(string path) => LoadCamRoot(path);
        string IRecordCardHost.RepoRoot() => RepoRoot();
        bool IRecordCardHost.DuoAttemptOn() => DuoAttemptOn();
        string IRecordCardHost.HistoryPath(string profileId) => HistoryPath(profileId);

        /// <summary>Часы носителя: StopwatchLike — закрытый вложенный тип окна, фича зовёт Restart/SetRate
        /// через IRecordCardClock; адаптер пересылает к полю окна (поведение то же).</summary>
        private IRecordCardClock? _fallbackClockForward;
        private IRecordCardClock fallbackClockForward => _fallbackClockForward ??= new ClockForward(this, fallback: true);
        private IRecordCardClock? _musicTailClockForward;
        private IRecordCardClock musicTailClockForward => _musicTailClockForward ??= new ClockForward(this, fallback: false);

        /// <summary>Игроки пары: PlayerRun — закрытый вложенный тип окна; адаптер отдаёт фиче ProfileId.
        /// Один набор адаптеров на состав пары (T111f5b2, правка критика): состав фиксирован — поле
        /// duoPlayers только для чтения и создаётся с окном, элементы не переназначаются, поэтому
        /// набор кешируется лениво и заменяется только с новым составом пары.</summary>
        private IRecordCardDuoRun[]? _duoPlayersForward;
        private IRecordCardDuoRun[] duoPlayersForward => _duoPlayersForward ??= new IRecordCardDuoRun[]
        {
            new DuoRunForward(duoPlayers[0]),
            new DuoRunForward(duoPlayers[1]),
        };

        /// <summary>Пересылка к часам окна: ровно члены, которые зовёт перенесённый код фичи.</summary>
        private sealed class ClockForward : IRecordCardClock
        {
            private readonly MainWindow window;
            private readonly bool fallback;

            public ClockForward(MainWindow window, bool fallback)
            {
                this.window = window;
                this.fallback = fallback;
            }

            public void Restart()
            {
                if (fallback) { window.fallbackClock.Restart(); } else { window.musicTailClock.Restart(); }
            }

            public void SetRate(double rate)
            {
                if (fallback) { window.fallbackClock.SetRate(rate); } else { window.musicTailClock.SetRate(rate); }
            }
        }

        /// <summary>Пересылка к игроку пары: ровно члены, которые зовут перенесённый код карточки
        /// и истории (T111f5b2: историю зовёт через тот же набор адаптеров duoPlayersForward).</summary>
        private sealed class DuoRunForward : IRecordCardDuoRun
        {
            private readonly PlayerRun run;

            public DuoRunForward(PlayerRun run) { this.run = run; }

            public string? ProfileId => run.ProfileId;

            public bool AttemptOpen { get => run.AttemptOpen; set => run.AttemptOpen = value; }

            public TrialScore? LastScore => run.LastScore;

            public double CoverageSum => run.CoverageSum;

            public int CoverageCount => run.CoverageCount;
        }
    }
}
