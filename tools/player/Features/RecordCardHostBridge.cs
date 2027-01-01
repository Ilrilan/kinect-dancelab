// RecordCardHostBridge.cs — мост к хосту чтения записи (T111f7f-c2, правило размеров файлов):
// имена членов окна и чужих фич, которые зовёт перенесённый код; вынесен из RecordCardLoader.
// Тела перенесены слово в слово, поведение не меняется. Строка состояния и призраки зон
// идут операциями поверхностей окна (правило 9 шаблона, T112s-c7).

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
        protected readonly IRecordCardLoaderHost host;
        protected readonly IRecordCardView cardView; // строка состояния — операция вида (T112s-c8a)
        protected readonly ISecondSceneView secondScene; // вид второго вида: слои второй сцены (T112s-c6e)
        protected readonly Func<IAttemptActions> attemptFactory;
        protected readonly Func<IMediaActions> mediaFactory;
        protected readonly Func<IViewsActions> viewsFactory;

        protected RecordCardHostBridge(IRecordCardLoaderHost host, IRecordCardView cardView, ISecondSceneView secondScene,
            Func<IAttemptActions> attemptFactory, Func<IMediaActions> mediaFactory, Func<IViewsActions> viewsFactory)
        {
            this.host = host;
            this.cardView = cardView;
            this.secondScene = secondScene;
            this.attemptFactory = attemptFactory;
            this.mediaFactory = mediaFactory;
            this.viewsFactory = viewsFactory;
        }

        protected IAttemptActions Attempt => attemptFactory();
        protected IMediaActions Media => mediaFactory();
        protected IViewsActions Views => viewsFactory();

        // --- члены окна вне области, чьи имена зовёт перенесённый код (через host) ---
        protected Options opts => host.Opts; // загрузчик Opts только читает (T112a4-b)
        protected IRecordCardClock fallbackClock => host.FallbackClock;
        protected int secondViewCorrections { get => host.SecondViewCorrections; set => host.SecondViewCorrections = value; }
        protected string? currentVideoFile2 { get => host.CurrentVideoFile2; set => host.CurrentVideoFile2 = value; }
        protected string? currentVideoFile { get => host.CurrentVideoFile; set => host.CurrentVideoFile = value; }
        protected double referenceGroundShift { get => host.ReferenceGroundShift; set => host.ReferenceGroundShift = value; }
        protected CanonicalTrack? track { get => host.Track; set => host.Track = value; }
        protected Dictionary<string, CamTrack> camTracks { get => host.CamTracks; set => host.CamTracks = value; }
        protected FrameFollower follower { get => host.Follower; set => host.Follower = value; }
        protected string? currentMusicFile { get => host.CurrentMusicFile; set => host.CurrentMusicFile = value; }
        protected int mediaGeneration => host.MediaGeneration; // поколение пишет сброс носителей на фиче Media (T112s-c3), загрузчик читает
        protected double lastVideoSeconds { get => host.LastVideoSeconds; set => host.LastVideoSeconds = value; }
        protected ICarrierView media => host.Media; // вид носителя окна (T112s-c6a)
        protected ICarrierView media2 => host.Media2; // вид второго носителя окна (T112s-c6a)
        protected IGhostCanvasView ghost => host.Ghost;
        protected IReadOnlyList<IGhostCanvasView> secondSceneCanvases => secondScene.SecondSceneLayers; // слои второй сцены отдаёт вид (T112s-c6e), порядок прежний (T112a3)
        protected IGhostCanvasView zoneGhostLeft => host.ZoneGhostLeft;
        protected IGhostCanvasView zoneGhostRight => host.ZoneGhostRight;
        protected bool videoOk { get => host.VideoOk; set => host.VideoOk = value; }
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
        protected string? FindVideo(string? fileName) => Media.FindVideo(fileName);
        protected string? FindMusic(string seq) => Media.FindMusic(seq);
        protected string? MusicFromCatalog(string seq) => Media.MusicFromCatalog(seq);
        /// <summary>Строка состояния (S25): одна операция показа вида — текст и полная
        /// подсказка, две записи в прежнем порядке (T112s-c7, T112s-c8a).</summary>
        protected void SetStatus(string text)
        {
            cardView.ShowStatus(text, text);
        }
    }
}
