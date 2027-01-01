// AngleRingTests.cs — кольцо кнопок ракурсов без окна (T111f8sl1): построение ряда по файлу
// видео и без него, текущий ракурс, выбор игрока за камерой файла. T112s-c8 (правило 9
// шаблона): тесты проверяют вызовы операций вида (ClearAngleRing, AddAngleRingButton,
// SetGhostCameraYaw) на записывающей заглушке; T112s-c8a: операции — часть IAngleRingView,
// факты — на заглушке вида (FakeGame); WPF-элементы не создаются, StaRunner не нужен.
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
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

            Assert.Equal(1, game.ClearAngleRingCalls); // операция вида «очистить кольцо» вызвана
            Assert.Equal(9, game.RingCanvasCount); // девять кнопок на кольце
            Assert.Equal("c01", game.AddedRingButtons[0].Cam); // умолчание «актёр лицом в камеру» (T109b)
            Assert.True(game.AddedRingButtons[0].Selected); // текущая кнопка в выбранном состоянии
            Assert.Equal("c01", ring.CurrentCamera);
            Assert.Equal(CameraCodes.YawRad("c01"), game.GhostYawRad); // операция вида «азимут призрака»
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

            Assert.Single(game.AddedRingButtons);
            Assert.Equal("c05", game.AddedRingButtons[0].Cam);
            Assert.True(game.AddedRingButtons[0].Selected);
            Assert.Equal("c05", ring.CurrentCamera);
            Assert.Equal("c05", host.ViewCamera); // выбор игрока следует за камерой файла (T108b)
            Assert.Equal(CameraCodes.YawRad("c05"), game.GhostYawRad);
            Assert.Contains("SetCamera c05 False", game.Calls);
        }

        [Fact]
        public void PopulateAngles_VideoNameWithoutCode_AddsNothing()
        {
            var file = Path.Combine(root, "video.mp4");
            File.WriteAllText(file, "x");

            var (host, game, ring) = Make();
            ring.PopulateAngles(file); // в имени нет кода камеры: ряд не строится

            Assert.Empty(game.AddedRingButtons);
            Assert.Null(ring.CurrentCamera);
            Assert.Equal(double.NaN, game.GhostYawRad); // до операции вида «азимут» вызов не дошёл
            Assert.Empty(game.Calls);
        }

        [Fact]
        public void PopulateAngles_Twice_ReplacesPreviousButtons()
        {
            var (host, game, ring) = Make();

            ring.PopulateAngles(null);
            ring.PopulateAngles(null);

            Assert.Equal(2, game.ClearAngleRingCalls); // кольцо чистится перед каждым построением
            Assert.Equal(18, game.AddedRingButtons.Count); // добавлено по девяти за построение
            Assert.Equal(9, game.RingCanvasCount); // прежние кнопки сняты: на кольце последние девять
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
    internal sealed class ViewsPaneHost : IViewsHost, ISecondSceneView
    {
        public List<string> Calls { get; } = new List<string>();

        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);

        public void ShowZoom(double value, string text) { }

        public int ShowSecondSceneLayersCalls; // вызовы правила окна слоёв (T112a8-a)
        public void ShowSecondSceneLayers() => ShowSecondSceneLayersCalls++;

        // --- операции панели видео (ISecondSceneView, T112s-c6f): записывающие поля без элемента ---
        public int VideoPanelColumnWrites;
        public int LastVideoPanelColumn = -1;
        public int LastVideoPanelColumnSpan = -1;
        public int ShowVideoPanelWrites;
        public bool? LastShowVideoPanel;
        public void SetVideoPanelColumn(int column, int columnSpan)
        {
            VideoPanelColumnWrites++;
            LastVideoPanelColumn = column;
            LastVideoPanelColumnSpan = columnSpan;
        }

        public void ShowVideoPanel(bool visible) { ShowVideoPanelWrites++; LastShowVideoPanel = visible; }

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
        private ICarrierView? media;
        public ICarrierView Media => media ??= new StubCarrierView(); // заглушка вида носителя (T112s-c6d), без элемента WPF
        private ICarrierView? media2;
        public ICarrierView Media2 => media2 ??= new StubCarrierView();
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
        public DateTime RestartClockGuardUtcValue = DateTime.MinValue;
        public DateTime RestartClockGuardUtc => RestartClockGuardUtcValue; // только чтение (T112s-c10b): запись — операцией владельца, кольцо её не зовёт
        public string? ViewCamera { get; set; } = "c09";
        public string? CurrentVideoFile { get; set; }
        public string? CurrentVideoFile2 { get; set; }
        public bool Media2Ok { get; set; }
        public int SecondViewCorrections { get; set; }
        public string CardSeq { get; } = "mXX1";
        public string AppearancePath { get; set; } = string.Empty;
        public List<RecordEntry> Catalog { get; } = new List<RecordEntry>();
        public UiMode UiMode { get; set; } = UiMode.Debug;

        // --- ISecondSceneView (T112s-c6b): вид второго вида над теми же ленивыми элементами;
        // нужен фактам раскладки с Measure/Arrange, безоконные факты идут на StubSecondSceneView ---
        public bool SecondViewVisible => SecondViewPanel.Visibility == Visibility.Visible;
        public bool ViewsVisible => Views.Visibility == Visibility.Visible;
        public bool DuoViewsVisible => DuoViews.Visibility == Visibility.Visible;
        public bool SecondGhostVisible { set => SecondGhost.Visibility = value ? Visibility.Visible : Visibility.Collapsed; }
        public string SecondViewLabelText { set => SecondViewLabel.Text = value; }
        public double SecondGhostHeight { set => SecondGhost.Height = value; }
        public void SetSecondViewSize(double width, double height)
        {
            SecondViewPanel.Width = width;
            SecondViewPanel.Height = height;
        }

        public void SetGhostPanelColumn(int column, int columnSpan)
        {
            Grid.SetColumn(GhostPanel, column);
            Grid.SetColumnSpan(GhostPanel, columnSpan);
        }

        public void ShowGhostPanel(bool visible) => GhostPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        public void ShowSecondViewPanel(bool visible) => SecondViewPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

        public bool SecondViewInDuoCenter => SecondViewPanel.Parent == DuoCenter;
        public double DuoCenterHeight => DuoCenter.ActualHeight;
        public double GhostAreaWidth => GhostPanel.ActualWidth;
        public double GhostAreaHeight => GhostPanel.ActualHeight;
        public IReadOnlyList<IGhostCanvasView> SecondSceneLayers => SecondSceneCanvases;
    }
}
