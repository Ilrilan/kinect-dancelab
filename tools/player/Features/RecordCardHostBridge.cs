// RecordCardHostBridge.cs — мост к хосту чтения записи (T111f7f-c2, правило размеров файлов):
// имена членов окна и чужих фич, которые зовёт перенесённый код; вынесен из RecordCardLoader.
// Тела перенесены слово в слово, поведение не меняется.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Мост к хосту чтения записи: свойства и методы-переходники к членам окна
    /// и чужих фич, которые зовёт перенесённый код (вынесен из RecordCardLoader,
    /// T111f7f-c2).</summary>
    internal class RecordCardHostBridge
    {
        protected readonly IRecordCardHost host;
        protected readonly Func<IAttemptActions> attemptFactory;
        protected readonly Func<IMediaActions> mediaFactory;
        protected readonly Func<IViewsActions> viewsFactory;

        protected RecordCardHostBridge(IRecordCardHost host,
            Func<IAttemptActions> attemptFactory, Func<IMediaActions> mediaFactory, Func<IViewsActions> viewsFactory)
        {
            this.host = host;
            this.attemptFactory = attemptFactory;
            this.mediaFactory = mediaFactory;
            this.viewsFactory = viewsFactory;
        }

        protected IAttemptActions Attempt => attemptFactory();
        protected IMediaActions Media => mediaFactory();
        protected IViewsActions Views => viewsFactory();

        // --- члены окна вне области, чьи имена зовёт перенесённый код (через host) ---
        protected TextBlock status => host.Status;
        protected Options opts { get => host.Opts; set => host.Opts = value; }
        protected AttemptScorer? scorer { get => host.Scorer; set => host.Scorer = value; }
        protected AttemptScore? lastScore { get => host.LastScore; set => host.LastScore = value; }
        protected bool attemptOpen { get => host.AttemptOpen; set => host.AttemptOpen = value; }
        protected double coverageSum { get => host.CoverageSum; set => host.CoverageSum = value; }
        protected int coverageCount { get => host.CoverageCount; set => host.CoverageCount = value; }
        protected double lastScoredT { get => host.LastScoredT; set => host.LastScoredT = value; }
        protected GhostLengths ghostLen { get => host.GhostLen; set => host.GhostLen = value; }
        protected IRecordCardClock fallbackClock => host.FallbackClock;
        protected int secondViewCorrections { get => host.SecondViewCorrections; set => host.SecondViewCorrections = value; }
        protected string? currentVideoFile2 { get => host.CurrentVideoFile2; set => host.CurrentVideoFile2 = value; }
        protected string? currentVideoFile { get => host.CurrentVideoFile; set => host.CurrentVideoFile = value; }
        protected double referenceGroundShift { get => host.ReferenceGroundShift; set => host.ReferenceGroundShift = value; }
        protected CanonicalTrack? track { get => host.Track; set => host.Track = value; }
        protected Dictionary<string, CamTrack> camTracks { get => host.CamTracks; set => host.CamTracks = value; }
        protected FrameFollower follower { get => host.Follower; set => host.Follower = value; }
        protected ScoringParams attemptParams => host.AttemptParams;
        protected string? currentMusicFile { get => host.CurrentMusicFile; set => host.CurrentMusicFile = value; }
        protected bool musicEnded { get => host.MusicEnded; set => host.MusicEnded = value; }
        protected int mediaGeneration { get => host.MediaGeneration; set => host.MediaGeneration = value; }
        protected double lastVideoSeconds { get => host.LastVideoSeconds; set => host.LastVideoSeconds = value; }
        protected MediaElement media => host.Media;
        protected MediaElement media2 => host.Media2;
        protected GhostCanvas ghost => host.Ghost;
        protected GhostCanvas secondGhost => host.SecondGhost;
        protected GhostCanvas secondUserLeft => host.SecondUserLeft;     // слои игроков второй сцены (S6, T109ze-b)
        protected GhostCanvas secondUserRight => host.SecondUserRight;
        protected GhostCanvas zoneGhostLeft => host.ZoneGhostLeft;
        protected GhostCanvas zoneGhostRight => host.ZoneGhostRight;
        protected bool mediaOk { get => host.MediaOk; set => host.MediaOk = value; }
        protected bool videoOk { get => host.VideoOk; set => host.VideoOk = value; }
        protected bool media2Ok { get => host.Media2Ok; set => host.Media2Ok = value; }
        protected string? currentCamera { get => host.CurrentCamera; set => host.CurrentCamera = value; }
        protected string? viewCamera => host.ViewCamera;
        protected UiMode uiMode => host.UiMode;

        // --- методы окна и чужих фич, чьи имена зовёт перенесённый код ---
        protected void HideFinalOverlay() => Attempt.HideFinalOverlay();
        protected void RecomputeStopPoseIntervals() => Attempt.RecomputeStopPoseIntervals();
        protected void ApplySecondViewSource() => Views.ApplySecondViewSource();
        protected void PopulateAngles(string? videoPath) => Views.PopulateAngles(videoPath);
        protected void RestartFromZero() => Attempt.RestartFromZero();
        protected Task EnsureMusicOpenedAsync(int generation, string musicPath) => Media.EnsureMusicOpenedAsync(generation, musicPath);
        protected void ApplySpeedSound() => Media.ApplySpeedSound();
        protected void RemoveSpeedSound() => Media.RemoveSpeedSound();
        protected string? FindVideo(string? fileName) => Media.FindVideo(fileName);
        protected string? FindMusic(string seq) => Media.FindMusic(seq);
        protected string? MusicFromCatalog(string seq) => Media.MusicFromCatalog(seq);
        /// <summary>Строка состояния (S25): как в RecordCardFeature.SetStatus, своей копией —
        /// свойство status здесь своё.</summary>
        protected void SetStatus(string text)
        {
            status.Text = text;
            status.ToolTip = text;
        }
    }
}
