// AngleRingTests.cs — кольцо кнопок ракурсов без окна (T111f8sl1): построение ряда по файлу
// видео и без него, текущий ракурс, выбор игрока за камерой файла. T112s-c8 (правило 9
// шаблона): кнопки строит окно, тесты проверяют вызовы операций вида (ClearAngleRing,
// AddAngleRingButton, SetGhostCameraYaw) на записывающей заглушке; WPF-элементы не
// создаются, StaRunner не нужен.
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AngleRingTests : IDisposable
    {
        private readonly string root;

        public AngleRingTests()
        {
            root = Path.Combine(Path.GetTempPath(), "angle-ring-tests-" + Guid.NewGuid().ToString("N"));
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

        [Fact]
        public void PopulateAngles_WithoutVideo_AddsNineButtons_DefaultsC01()
        {
            var (host, game, ring) = Make();

            ring.PopulateAngles(null); // запись без видео: все девять положений

            Assert.Equal(1, host.ClearAngleRingCalls); // операция вида «очистить кольцо» вызвана
            Assert.Equal(9, host.RingCanvasCount); // девять кнопок на кольце
            Assert.Equal("c01", host.AddedRingButtons[0].Cam); // умолчание «актёр лицом в камеру» (T109b)
            Assert.True(host.AddedRingButtons[0].Selected); // текущая кнопка в выбранном состоянии
            Assert.Equal("c01", ring.CurrentCamera);
            Assert.Equal(CameraCodes.YawRad("c01"), host.GhostYawRad); // операция вида «азимут призрака»
            Assert.Equal(new[] { "SetCamera c01 False" }, game.Calls); // отладка: код камеры
        }

        [Fact]
        public void PopulateAngles_WithVideo_AddsOnlyExistingCamera_FollowsPlayerChoice()
        {
            var dir = Path.Combine(root, "rec");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, "mXX1_c05_video.mp4");
            File.WriteAllText(file, "x");

            var (host, game, ring) = Make();
            ring.PopulateAngles(file); // с видео — только камеры с существующим файлом

            Assert.Single(host.AddedRingButtons);
            Assert.Equal("c05", host.AddedRingButtons[0].Cam);
            Assert.True(host.AddedRingButtons[0].Selected);
            Assert.Equal("c05", ring.CurrentCamera);
            Assert.Equal("c05", host.ViewCamera); // выбор игрока следует за камерой файла (T108b)
            Assert.Equal(CameraCodes.YawRad("c05"), host.GhostYawRad);
            Assert.Contains("SetCamera c05 False", game.Calls);
        }

        [Fact]
        public void PopulateAngles_VideoNameWithoutCode_AddsNothing()
        {
            var file = Path.Combine(root, "video.mp4");
            File.WriteAllText(file, "x");

            var (host, game, ring) = Make();
            ring.PopulateAngles(file); // в имени нет кода камеры: ряд не строится

            Assert.Empty(host.AddedRingButtons);
            Assert.Null(ring.CurrentCamera);
            Assert.Equal(double.NaN, host.GhostYawRad); // до операции вида «азимут» вызов не дошёл
            Assert.Empty(game.Calls);
        }

        [Fact]
        public void PopulateAngles_Twice_ReplacesPreviousButtons()
        {
            var (host, _, ring) = Make();

            ring.PopulateAngles(null);
            ring.PopulateAngles(null);

            Assert.Equal(2, host.ClearAngleRingCalls); // кольцо чистится перед каждым построением
            Assert.Equal(18, host.AddedRingButtons.Count); // добавлено по девяти за построение
            Assert.Equal(9, host.RingCanvasCount); // прежние кнопки сняты: на кольце последние девять
        }

        internal static (ViewsPaneHost Host, FakeGame Game, AngleRing Ring) Make()
        {
            var host = new ViewsPaneHost();
            var game = new FakeGame();
            return (host, game, new AngleRing(host, game, cam => { }));
        }
    }

    /// <summary>Записывающая заглушка окна (T112s-c8): операции вида кольца и призрака
    /// пишут данные вместо элементов, поэтому тесты кольца идут без окна. Элементы прежних
    /// областей (носители, второй вид) ленивые: элементы создают только тесты, которые их
    /// трогают, на STA-потоке — создание любого элемента WPF падает в новом процессе.</summary>
    internal sealed class ViewsPaneHost : IViewsHost
    {
        public List<string> Calls { get; } = new List<string>();

        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);

        public void ShowZoom(double value, string text) { }

        public int ShowSecondSceneLayersCalls; // вызовы правила окна слоёв (T112a8-a)
        public void ShowSecondSceneLayers() => ShowSecondSceneLayersCalls++;

        // --- операции вида кольца ракурсов и призрака (T112s-c8): данные вместо элементов ---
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

        // --- элементы прежних областей: ленивые, после первого обращения тот же экземпляр ---
        private Grid? views;
        public Grid Views => views ??= new Grid();
        private Grid? duoViews;
        public Grid DuoViews => duoViews ??= new Grid();
        private Grid? ghostPanel;
        public Grid GhostPanel => ghostPanel ??= new Grid();
        private Grid? duoCenter;
        public Grid DuoCenter => duoCenter ??= new Grid();
        private Grid? secondViewPanel;
        public Grid SecondViewPanel => secondViewPanel ??= new Grid();
        private TextBlock? secondViewLabel;
        public TextBlock SecondViewLabel => secondViewLabel ??= new TextBlock();
        public List<Button> RingButtons { get; } = new List<Button>();
        private MediaElement? media;
        public MediaElement Media => media ??= new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close }; // Manual — иначе Pause/Stop бросает NotSupportedException
        private MediaElement? media2;
        public MediaElement Media2 => media2 ??= new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
        private GhostCanvas? ghost;
        public GhostCanvas Ghost => ghost ??= new GhostCanvas();
        private GhostCanvas? secondGhost;
        public GhostCanvas SecondGhost => secondGhost ??= new GhostCanvas();
        private GhostCanvas? secondUserLeft;
        public GhostCanvas SecondUserLeft => secondUserLeft ??= new GhostCanvas();   // слои игроков второй сцены (S6, T109ze-b)
        private GhostCanvas? secondUserRight;
        public GhostCanvas SecondUserRight => secondUserRight ??= new GhostCanvas();
        /// <summary>Холсты второй сцены одним членом (T112a3): призрак эталона, слой левого
        /// игрока, слой правого игрока — те же холсты, что заглушка держит поимённо.</summary>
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
}
