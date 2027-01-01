using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ViewsFeatureTests
    {
        private readonly string root;

        public ViewsFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "views-feature-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }
        /// <summary>Фича с заглушками: каталог записи пуст — все девять положений доступны.</summary>
        internal static (ViewsFeature Feature, FakeHost Host, FakeGame Game, FakePreGame PreGame, FakeCard Card, FakeAttempt Attempt, FakeMedia Media) Make()
        {
            var host = new FakeHost();
            var game = new FakeGame();
            var preGame = new FakePreGame();
            var card = new FakeCard();
            var attempt = new FakeAttempt();
            var media = new FakeMedia();
            return (new ViewsFeature(host, new StubSecondSceneView(), game, preGame, () => card, () => attempt, () => media), host, game, preGame, card, attempt, media); // вид второго вида — заглушка (T112s-c6b)
        }
    }

    /// <summary>Записывающая заглушка игрового вида (GameChrome): операции кольца ракурсов
    /// и азимута призрака — части IAngleRingView (T112s-c8a) — пишут данные вместо элементов.</summary>
    internal sealed class FakeGame : IViewsView
    {
        public List<string> Calls { get; } = new List<string>();

        public void SetCamera(string camera, bool gameForm)
        {
            Calls.Add("SetCamera " + camera + " " + gameForm);
        }

        public void SetZoom(double zoom)
        {
            Calls.Add("SetZoom " + zoom.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
        }

        // --- операции вида кольца ракурсов и призрака (T112s-c8a): фича зовёт, заглушка записывает ---
        public int ClearAngleRingCalls { get; private set; }

        public void ClearAngleRing()
        {
            ClearAngleRingCalls++;
            RingCanvasCount = 0;
        }

        /// <summary>Кнопки «на холсте»: операция добавления увеличивает счётчик, очистка ставит ноль.</summary>
        public int RingCanvasCount { get; private set; }

        public List<(string Cam, string Label, double Left, double Top, bool Selected)> AddedRingButtons { get; } = new List<(string, string, double, double, bool)>();

        public void AddAngleRingButton(string cam, string label, double left, double top, bool selected, Action<string> picked)
        {
            AddedRingButtons.Add((cam, label, left, top, selected));
            RingCanvasCount++;
        }

        public double GhostYawRad { get; private set; } = double.NaN;

        public void SetGhostCameraYaw(double yawRad) => GhostYawRad = yawRad;
    }

    /// <summary>Записывающая заглушка вида до игры (PreGameChrome).</summary>
    internal sealed class FakePreGame : IViewsPreGameView
    {
        public List<string> Calls { get; } = new List<string>();

        public void SetCameraPositions(IReadOnlyList<int> positions)
        {
            Calls.Add("SetCameraPositions " + positions.Count);
        }

        public void SetViewCamera(string camera, int availableCount, bool gameForm)
        {
            Calls.Add("SetViewCamera " + camera + " " + availableCount + " " + gameForm);
        }

        public void SetViewsState(int viewCount, string secondCamera)
        {
            Calls.Add("SetViewsState " + viewCount + " " + secondCamera);
        }
    }

    /// <summary>Записывающая заглушка окна: состояние из IViewsHost пишется в поля,
    /// методы вне области — в журнал вызовов.</summary>
    internal sealed class FakeHost : IViewsHost
    {
        public List<string> Calls { get; } = new List<string>();

        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);

        // факты показа кадра (T111f12c)
        public double ShownZoomValue { get; private set; }
        public string ShownZoomText { get; private set; } = string.Empty;
        public int ShowZoomCalls { get; private set; }

        public void ShowZoom(double value, string text)
        {
            ShownZoomValue = value;
            ShownZoomText = text;
            ShowZoomCalls++;
        }

        // правило окна слоёв игроков второй сцены (T112a8-a)
        public int ShowSecondSceneLayersCalls { get; private set; }
        public void ShowSecondSceneLayers() => ShowSecondSceneLayersCalls++;

        // Поверхности чужих фич — заглушки FakeCard, FakeAttempt, FakeMedia ниже.

        public Grid Views { get; } = null!;
        public Grid DuoViews { get; } = null!;
        public Grid GhostPanel { get; } = null!;
        public Grid DuoCenter { get; } = null!;
        public Grid SecondViewPanel { get; } = null!;
        public TextBlock SecondViewLabel { get; } = null!;
        public List<Button> RingButtons { get; } = new List<Button>();
        // Media и Ghost устанавливаемые (T112y-b2): тесты цепочки смен ракурса подставляют
        // заглушку вида в STA (T112s-c6d), прежние тесты их не трогают
        public ICarrierView Media { get; set; } = null!;
        public ICarrierView Media2 { get; } = null!;
        public GhostCanvas Ghost { get; set; } = null!;
        public GhostCanvas SecondGhost { get; } = null!;
        public GhostCanvas SecondUserLeft { get; } = null!;   // слои игроков второй сцены (S6, T109ze-b)
        public GhostCanvas SecondUserRight { get; } = null!;
        /// <summary>Холсты второй сцены одним членом (T112a3): те же холсты, что заглушка держит поимённо.</summary>
        public IReadOnlyList<GhostCanvas> SecondSceneCanvases => new GhostCanvas[] { SecondGhost, SecondUserLeft, SecondUserRight };
        public bool VideoOk { get; set; }
        public bool MediaOk { get; set; }
        public bool Paused { get; set; }
        public bool MusicEnded { get; set; }
        public bool SwitchingCamera { get; set; }
        public bool PendingResume { get; set; }
        public TimeSpan? PendingRestore { get; set; }
        public DateTime RestartClockGuardUtc { get; set; }
        public string? ViewCamera { get; set; } = "c09";
        public string? CurrentVideoFile { get; set; }
        public string? CurrentVideoFile2 { get; set; }
        public bool Media2Ok { get; set; }
        public int SecondViewCorrections { get; set; }
        public string CardSeq { get; } = "mXX1";
        public string AppearancePath { get; set; } = string.Empty;
        public List<RecordEntry> Catalog { get; } = new List<RecordEntry>();
        public UiMode UiMode { get; set; } = UiMode.Debug;
        public Brush Text { get; } = null!;
        public Brush RingIdle { get; } = null!;
        public Brush RingActive { get; } = null!;
        public Brush RingActiveText { get; } = null!;
    }

    /// <summary>Записывающая заглушка фичи карточки записи (правило 9, T111f5b3-2): ракурсы
    /// зовут строку состояния карточки на прежнем месте (сохранение оформления).</summary>
    internal sealed class FakeCard : IRecordCardActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public void BackToLibrary() { }
        public RecordEntry? TitleEntry(string seq) => null;
    }

    /// <summary>Записывающая заглушка фичи хода танца (правило 9, T111f5b3-2): ракурсы зовут
    /// закрытие экранов ракурсов на прежнем месте.</summary>
    internal sealed class FakeAttempt : IAttemptActions
    {
        public List<string> Calls { get; } = new List<string>();
        // --- состояние попытки (T112a4-a): чтения — поля заглушки, операции пишут в журнал ---
        public bool AttemptOpenValue;
        public AttemptScore? LastScoreValue { get; set; }
        public double CoverageSumValue { get; set; }
        public int CoverageCountValue { get; set; }
        public CanonicalTrack? SetAttemptTrackValue;

        public bool AttemptOpen => AttemptOpenValue;
        public AttemptScore? LastScore => LastScoreValue;
        public double CoverageSum => CoverageSumValue;
        public int CoverageCount => CoverageCountValue;
        public void CloseAttempt() { AttemptOpenValue = false; Calls.Add("CloseAttempt"); }
        public void ResetAttemptState() => Calls.Add("ResetAttemptState");
        public GhostLengths SetAttemptTrack(CanonicalTrack track) { SetAttemptTrackValue = track; Calls.Add("SetAttemptTrack"); return GhostLengths.FromLeg(track.LegLengthM); }

        public bool CarrierHalted => false;
        public void Hold() { }
        public void ResetForNewRecord() { }
        public void LeaveToPreGame() { }
        public void BeginPreview() { }
        public void PreviewEnded() { }
        public void ResumeOrHold(bool resume) { }
        public bool HoldAtZero(bool previewScreenOpen) => false;
        public bool ApplyStepToCarrier() => false;
        public void UpdatePlayButton() { }
        public void StartAttempt() { }
        public void HideFinalOverlay() { }
        public void RecomputeStopPoseIntervals() { }
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>(); // T111f8c
        public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
        public void RestartFromZero() { }
        public void ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
        public void ResetBodyCalibration() { }
    }

    /// <summary>Записывающая заглушка фичи носителей (правило 9, T111f5b3-2): ракурсы зовут
    /// раскладку и поиск видео на прежнем месте.</summary>
    internal sealed class FakeMedia : IMediaActions
    {
        public List<string> Calls { get; } = new List<string>();
        public string Pos() => "0.000";
        public void EndPreview(bool done, double sec) { }
        public void ApplyVideoLayout() => Calls.Add("ApplyVideoLayout");
        public System.Threading.Tasks.Task EnsureMusicOpenedAsync(int generation, string musicPath) => System.Threading.Tasks.Task.CompletedTask;
        public void ApplySpeedSound() { }
        public void ResetForNewRecord() { }
        public string? FindVideo(string? fileName) => null;
        public string? FindMusic(string seq) => null;
        public string? MusicFromCatalog(string seq) => null;
    }
}