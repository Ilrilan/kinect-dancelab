// AngleRingTests.cs — кольцо кнопок ракурсов без окна (T111f8sl1): построение ряда по файлу
// видео и без него, текущий ракурс, выбор игрока за камерой файла. Носители Media/Media2
// живые (файлы не открывают, T109ze-a), медиа-пути кольцо не трогает; WPF-элементы требуют
// STA, каждый факт идёт через StaRunner. Окно не создаётся.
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
            StaRunner.Run(() =>
            {
                var (host, game, ring) = Make();

                ring.PopulateAngles(null); // запись без видео: все девять положений

                Assert.Equal(9, host.RingButtons.Count);
                Assert.Equal("c01", ring.CurrentCamera); // умолчание «актёр лицом в камеру» (T109b)
                Assert.Equal(new[] { "SetCamera c01 False" }, game.Calls); // отладка: код камеры
            });
        }

        [Fact]
        public void PopulateAngles_WithVideo_AddsOnlyExistingCamera_FollowsPlayerChoice()
        {
            StaRunner.Run(() =>
            {
                var (host, game, ring) = Make();
                var dir = Path.Combine(root, "rec");
                Directory.CreateDirectory(dir);
                var file = Path.Combine(dir, "mXX1_c05_video.mp4");
                File.WriteAllText(file, "x");

                ring.PopulateAngles(file); // с видео — только камеры с существующим файлом

                Assert.Single(host.RingButtons);
                Assert.Equal("c05", (string)host.RingButtons[0].Tag);
                Assert.Equal("c05", ring.CurrentCamera);
                Assert.Equal("c05", host.ViewCamera); // выбор игрока следует за камерой файла (T108b)
                Assert.Contains("SetCamera c05 False", game.Calls);
            });
        }

        [Fact]
        public void PopulateAngles_VideoNameWithoutCode_AddsNothing()
        {
            StaRunner.Run(() =>
            {
                var (host, game, ring) = Make();
                var file = Path.Combine(root, "video.mp4");
                File.WriteAllText(file, "x");

                ring.PopulateAngles(file); // в имени нет кода камеры: ряд не строится

                Assert.Empty(host.RingButtons);
                Assert.Null(ring.CurrentCamera);
                Assert.Empty(game.Calls);
            });
        }

        [Fact]
        public void PopulateAngles_Twice_ReplacesPreviousButtons()
        {
            StaRunner.Run(() =>
            {
                var (host, _, ring) = Make();

                ring.PopulateAngles(null);
                ring.PopulateAngles(null);

                Assert.Equal(9, host.RingButtons.Count);
                Assert.Equal(9, host.AngleRing.Children.Count); // прежние кнопки сняты с холста
            });
        }

        internal static (ViewsPaneHost Host, FakeGame Game, AngleRing Ring) Make()
        {
            var host = new ViewsPaneHost();
            var game = new FakeGame();
            return (host, game, new AngleRing(host, game, cam => { }));
        }
    }

    /// <summary>Заглушка окна с настоящими лёгкими элементами (T111f8sl1): кольцо и второй вид
    /// работают с сетками, холстом и носителями; файлы носители не открывают — тестируемые
    /// части медиа-путей не трогают. Создавать только на STA-потоке (StaRunner).</summary>
    internal sealed class ViewsPaneHost : IViewsHost
    {
        public List<string> Calls { get; } = new List<string>();

        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);

        public void ShowZoom(double value, string text) { }

        public int ShowSecondSceneLayersCalls; // вызовы правила окна слоёв (T112a8-a)
        public void ShowSecondSceneLayers() => ShowSecondSceneLayersCalls++;

        public Grid Views { get; } = new Grid();
        public Grid DuoViews { get; } = new Grid();
        public Grid GhostPanel { get; } = new Grid();
        public Grid DuoCenter { get; } = new Grid();
        public Grid SecondViewPanel { get; } = new Grid();
        public TextBlock SecondViewLabel { get; } = new TextBlock();
        public Canvas AngleRing { get; } = new Canvas();
        public List<Button> RingButtons { get; } = new List<Button>();
        public MediaElement Media { get; } = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close }; // живые носители: ApplySecondViewSource ведёт видимость (T109ze-a); Manual — иначе Pause/Stop бросает NotSupportedException
        public MediaElement Media2 { get; } = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
        public GhostCanvas Ghost { get; } = new GhostCanvas();
        public GhostCanvas SecondGhost { get; } = new GhostCanvas();
        public GhostCanvas SecondUserLeft { get; } = new GhostCanvas();   // слои игроков второй сцены (S6, T109ze-b)
        public GhostCanvas SecondUserRight { get; } = new GhostCanvas();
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
