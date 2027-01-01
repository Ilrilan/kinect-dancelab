// RecordCardLoaderCarrierOpsTests.cs — потребительские тесты операций вида ICarrierView
// у чтения записи (ревью T112s-c6a): загрузчик открывает источник и запускает Play,
// прежний носитель закрывает Close, второй носитель в сбросе фичи носителей получает
// Stop и Close (порядок операций). Только заглушки, без STA: хост OpsHost не создаёт
// ни одного элемента WPF — строка состояния идёт операцией ShowStatus (T112s-c7),
// призраки — StubGhostCanvas, носители — StubCarrierView. Единственный элемент,
// которого без окна не избежать, — GhostCanvas; здесь его нет: SecondSceneCanvases
// отдаёт пустой список,LoadReference до холстов в этой ветке не доходит. Строка
// состояния — операция ShowStatus вида IRecordCardView (T112s-c7, T112s-c8a).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardLoaderCarrierOpsTests
    {
        /// <summary>Хост чтения записи без элементов WPF (T112s-c6a, T112s-c8a): строка
        /// состояния — на виде карточки, носители — заглушки, призраки — StubGhostCanvas.</summary>
        private sealed class OpsHost : IRecordCardLoaderHost
        {
            public readonly StubCarrierView MediaValue = new StubCarrierView();
            public readonly StubCarrierView Media2Value = new StubCarrierView();
            public readonly StubGhostCanvas GhostStub = new StubGhostCanvas();
            public readonly StubGhostCanvas ZoneLeftStub = new StubGhostCanvas();
            public readonly StubGhostCanvas ZoneRightStub = new StubGhostCanvas();
            public readonly SplitClock Fallback = new SplitClock();
            public string RepoRootValue = Path.GetTempPath();
            public CanonicalTrack? TrackValue;
            public FrameFollower FollowerValue = new FrameFollower(new Dictionary<string, CamTrack>());

            Options IRecordCardLoaderHost.Opts => new Options();
            IRecordCardClock IRecordCardLoaderHost.FallbackClock => Fallback;
            int IRecordCardLoaderHost.SecondViewCorrections { get; set; }
            string? IRecordCardLoaderHost.CurrentVideoFile2 { get; set; }
            string? IRecordCardLoaderHost.CurrentVideoFile { get; set; }
            double IRecordCardLoaderHost.ReferenceGroundShift { get; set; }
            CanonicalTrack? IRecordCardLoaderHost.Track { get => TrackValue; set => TrackValue = value; }
            Dictionary<string, CamTrack> IRecordCardLoaderHost.CamTracks { get; set; } = new Dictionary<string, CamTrack>();
            FrameFollower IRecordCardLoaderHost.Follower { get => FollowerValue; set => FollowerValue = value; }
            string? IRecordCardLoaderHost.CurrentMusicFile { get; set; }
            bool IRecordCardLoaderHost.MusicEnded => false;
            int IRecordCardLoaderHost.MediaGeneration => 1;
            double IRecordCardLoaderHost.LastVideoSeconds { get; set; }
            ICarrierView IRecordCardLoaderHost.Media => MediaValue;
            ICarrierView IRecordCardLoaderHost.Media2 => Media2Value;
            IGhostCanvasView IRecordCardLoaderHost.Ghost => GhostStub;
            IReadOnlyList<GhostCanvas> IRecordCardLoaderHost.SecondSceneCanvases => Array.Empty<GhostCanvas>();
            IGhostCanvasView IRecordCardLoaderHost.ZoneGhostLeft => ZoneLeftStub;
            IGhostCanvasView IRecordCardLoaderHost.ZoneGhostRight => ZoneRightStub;
            bool IRecordCardLoaderHost.MediaOk => false;
            bool IRecordCardLoaderHost.VideoOk { get; set; }
            bool IRecordCardLoaderHost.Media2Ok => false;
            string? IRecordCardLoaderHost.CurrentCamera { get; set; }
            string? IRecordCardLoaderHost.ViewCamera => null;
            UiMode IRecordCardLoaderHost.UiMode => UiMode.Debug;
            Dictionary<string, CamTrack> IRecordCardLoaderHost.LoadCamRoot(string path) => new Dictionary<string, CamTrack>();
            string IRecordCardLoaderHost.RepoRoot() => RepoRootValue;
        }

        /// <summary>Заглушка фичи носителей: сброс прежней записи закрывает второй носитель
        /// операциями вида в порядке фичи Media — Stop, затем Close (T112s-c3, T112s-c6a).</summary>
        private sealed class OpsMedia : IMediaActions
        {
            public OpsHost? Host;
            public Func<string, string?>? MusicResult;

            public string Pos() { return "0.000"; }
            public void EndPreview(bool done, double sec) { }
            public void ApplyVideoLayout() { }
            public Task EnsureMusicOpenedAsync(int generation, string musicPath) { return Task.CompletedTask; }
            public void ApplySpeedSound() { }
            public string? FindVideo(string? fileName) { return null; }
            public string? FindMusic(string seq) { return MusicResult?.Invoke(seq); }
            public string? MusicFromCatalog(string seq) { return null; }
            public void ResetForNewRecord()
            {
                if (Host == null) { return; }

                Host.Media2Value.Stop();
                Host.Media2Value.Close(); // снятие Source = null — в сбросе носителей фичи Media (T112s-c3)
            }
        }

        /// <summary>Записывающая заглушка вида карточки (T112s-c8a): вызовы ShowStatus — в список.</summary>
        private sealed class CarrierOpsCardView : IRecordCardView
        {
            public readonly List<string> StatusCalls = new List<string>();
            public void SetRecord(RecordEntry entry) { }
            public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
            public void SetSpeed(double speed) { }
            public void ShowStatus(string text, string toolTip) { StatusCalls.Add(text); }
        }

        /// <summary>Стенд: безэлементный хост, заглушки чужих фич и видов, чтение записи.</summary>
        private static RecordCardLoader Loader(OpsHost host, OpsMedia media, CarrierOpsCardView cardView)
        {
            return new RecordCardLoader(host, cardView, new SplitGameView(), () => new SplitAttempt(),
                () => media, () => new SplitViews(), _ => null);
        }

        /// <summary>Музыкальная ветка (эталона нет, видео нет): загрузчик закрывает прежний
        /// носитель Close, открывает музыку Open и запускает Play — ровно в этом порядке.</summary>
        [Fact]
        public void LoadRecord_Music_SequenceCloseOpenPlay_OnCarrier()
        {
            var musicPath = Path.Combine(Path.GetTempPath(), "carrier-ops-music-mLO5.wav");
            var host = new OpsHost();
            var cardView = new CarrierOpsCardView();
            var media = new OpsMedia { Host = host, MusicResult = _ => musicPath };
            Loader(host, media, cardView).LoadRecord("zz");
            Assert.Equal(new[] { "Close", "Open " + musicPath, "Play" }, host.MediaValue.Calls);
        }

        /// <summary>Сброс прежней записи: второй носитель получает Stop и Close операциями
        /// вида, и ничего больше (снятие Source — в сбросе фичи Media, задача c6d).</summary>
        [Fact]
        public void LoadRecord_Reset_SequenceStopClose_OnSecondCarrier()
        {
            var host = new OpsHost();
            var cardView = new CarrierOpsCardView();
            Loader(host, new OpsMedia { Host = host }, cardView).LoadRecord("zz");
            Assert.Equal(new[] { "Stop", "Close" }, host.Media2Value.Calls);
            Assert.Contains(cardView.StatusCalls, e => e.StartsWith("Видео ? не найдено")); // ветка без видео дошла до показа состояния
        }
    }
}
