// ViewsFeatureTests.cs — безоконная проверка фичи «Ракурсы и второй ракурс» (T111f5b,
// specs/player/trial-architecture.md, раздел «Фичи», шаблон выноса фичи п. 6): фича с
// подставными поверхностями — записывающие заглушки вида (IViewsView, IViewsPreGameView)
// и окна (IViewsHost); после вызова метода фичи заглушка хранит вызовы вида и окна с
// аргументами, а состояние фичи меняется как в сегодняшнем коде. Методы, работающие
// с медиа, элементами управления и таймерами, без окна не проверяются и перечислены
// в отчёте T111f5b (UpdateSecondView, UpdateSecondViewLabel, ApplySecondViewSource,
// SetViewCount на смену числа, SwitchAngle с видео, PopulateAngles, AddRingButton,
// StyleRingButton, OnZoomChanged, YawRad). Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича ракурсов и второго вида без окна: подписи ракурсов, выбор положения
    /// карточки, состояние рядов «Ракурс»/«Ракурсы эталона» на заглушках вида, сохранение
    /// выбора в хранилище оформления.</summary>
    public class ViewsFeatureTests : IDisposable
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

        /// <summary>Записывающая заглушка игрового вида (GameChrome).</summary>
        private sealed class FakeGame : IViewsView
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
        }

        /// <summary>Записывающая заглушка вида до игры (PreGameChrome).</summary>
        private sealed class FakePreGame : IViewsPreGameView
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
        private sealed class FakeHost : IViewsHost
        {
            public List<string> Calls { get; } = new List<string>();

            public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
            public string? FindVideo(string? fileName) => null;
            public void ApplyVideoLayout() => Calls.Add("ApplyVideoLayout");
            public void ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
            public void SetStatus(string text) => Calls.Add("SetStatus " + text);

            public int viewCount { get; set; } = 1;
            public Grid views { get; } = null!;
            public Grid duoViews { get; } = null!;
            public Grid ghostPanel { get; } = null!;
            public Grid duoCenter { get; } = null!;
            public Grid secondViewPanel { get; } = null!;
            public TextBlock secondViewLabel { get; } = null!;
            public TextBlock zoomValue { get; } = null!;
            public Slider zoomSlider { get; } = null!;
            public Canvas angleRing { get; } = null!;
            public List<Button> ringButtons { get; } = new List<Button>();
            public MediaElement media { get; } = null!;
            public MediaElement media2 { get; } = null!;
            public GhostCanvas ghost { get; } = null!;
            public GhostCanvas secondGhost { get; } = null!;
            public bool videoOk { get; set; }
            public bool mediaOk { get; set; }
            public bool paused { get; set; }
            public bool musicEnded { get; set; }
            public bool switchingCamera { get; set; }
            public bool pendingResume { get; set; }
            public TimeSpan? pendingRestore { get; set; }
            public DateTime restartClockGuardUtc { get; set; }
            public string? currentCamera { get; set; } = "c05";
            public string? viewCamera { get; set; } = "c09";
            public string? currentVideoFile { get; set; }
            public string? currentVideoFile2 { get; set; }
            public bool media2Ok { get; set; }
            public int secondViewCorrections { get; set; }
            public string secondViewCamera { get; set; } = "c02";
            public string cardSeq { get; } = "mXX1";
            public string appearancePath { get; set; } = string.Empty;
            public List<RecordEntry> catalog { get; } = new List<RecordEntry>();
            public UiMode uiMode { get; set; } = UiMode.Debug;
            public Brush Text { get; } = null!;
            public Brush RingIdle { get; } = null!;
            public Brush RingActive { get; } = null!;
            public Brush RingActiveText { get; } = null!;
        }

        /// <summary>Фича с заглушками: каталог записи пуст — все девять положений доступны.</summary>
        private static (ViewsFeature Feature, FakeHost Host, FakeGame Game, FakePreGame PreGame) Make()
        {
            var host = new FakeHost();
            var game = new FakeGame();
            var preGame = new FakePreGame();
            return (new ViewsFeature(host, game, preGame), host, game, preGame);
        }

        [Fact]
        public void AngleButtonLabel_Game_ShowsNumberWithoutLeadingZero()
        {
            var (feature, host, _, _) = Make();
            host.uiMode = UiMode.Game;

            Assert.Equal("5", feature.AngleButtonLabel("c05"));
            Assert.Equal("1", feature.AngleButtonLabel("c01"));
        }

        [Fact]
        public void AngleButtonLabel_Debug_ShowsCameraCode()
        {
            var (feature, host, _, _) = Make();
            host.uiMode = UiMode.Debug;

            Assert.Equal("c05", feature.AngleButtonLabel("c05"));
        }

        [Fact]
        public void CameraNumber_ParsesCode_OutOfRangeAndAlienDefaultToOne()
        {
            Assert.Equal(7, ViewsFeature.CameraNumber("c07"));
            Assert.Equal(9, ViewsFeature.CameraNumber("c09"));
            Assert.Equal(1, ViewsFeature.CameraNumber("c99")); // вне 1..9 — умолчание
            Assert.Equal(1, ViewsFeature.CameraNumber("x"));   // чужой код — умолчание
            Assert.Equal(1, ViewsFeature.CameraNumber(null));
        }

        [Fact]
        public void PickCardView_StoresCamera_AndShowsCardRows()
        {
            var (feature, host, _, preGame) = Make();
            host.uiMode = UiMode.Game;

            feature.PickCardView(3);

            Assert.Equal("c03", host.viewCamera); // выбор положения запомнен
            Assert.Equal(new[]
            {
                "SetCameraPositions 9",       // каталог без видео: все девять положений
                "SetViewCamera c03 9 True",   // подпись «Ракурса» карточки в игровой форме
                "SetViewsState 1 c02",        // состояние ракурсов из хранилища
            }, preGame.Calls);
        }

        [Fact]
        public void UpdateCardViewCamera_AlienCameraCode_ShowsDefaultC01_KeepsPick()
        {
            var (feature, host, _, preGame) = Make();
            host.viewCamera = "c99"; // чужой код камеры

            feature.UpdateCardViewCamera();

            // чужой код CameraNumber сжимает к 1: экран «Ракурс» показывает умолчание c01,
            // сохранённый выбор не переписывается (откат к c01 — только когда 1 нет среди
            // доступных положений с файлами; без файлов данных этот путь не проверяется)
            Assert.Equal("c99", host.viewCamera);
            Assert.Contains("SetViewCamera c01 9 False", preGame.Calls);
            Assert.Contains("SetCameraPositions 9", preGame.Calls);
        }

        [Fact]
        public void VoiceViewAngle_OnCard_StoresCamera_AndUpdatesLabel()
        {
            var (feature, host, game, preGame) = Make();
            host.uiMode = UiMode.Debug;

            feature.VoiceViewAngle(7, onPause: false);

            Assert.Equal("c07", host.viewCamera);
            Assert.Contains("SetViewCamera c07 9 False", preGame.Calls);
            Assert.Empty(game.Calls); // игровое оформление не трогается
        }

        [Fact]
        public void VoiceViewAngle_OnPause_SameCamera_ClosesCameraScreensOnly()
        {
            var (feature, host, game, _) = Make();
            host.uiMode = UiMode.Game;
            host.videoOk = false;      // запись без видео: меняются только ракурс и экраны
            host.currentCamera = "c05";

            feature.VoiceViewAngle(5, onPause: true); // выбор текущего положения

            Assert.Contains("ClosePauseCameraScreens", host.Calls); // экраны ракурсов закрыты (S55)
            Assert.Equal("c05", host.currentCamera); // ракурс не менялся
            Assert.Empty(game.Calls); // SetCamera не зовётся
        }

        [Fact]
        public void SetViewsCount_SameCount_KeepsLayout_SavesAppearance()
        {
            var (feature, host, _, preGame) = Make();
            host.uiMode = UiMode.Debug;
            host.viewCount = 1;
            host.appearancePath = Path.Combine(root, "appearance.json");

            feature.SetViewsCount(1); // число ракурсов не меняется: носитель второго вида не трогается

            Assert.Contains("ApplyVideoLayout", host.Calls); // видимость панели согласована
            Assert.DoesNotContain(host.Calls, c => c.StartsWith("SetStatus")); // сохранение удалось без сообщений
            Assert.True(File.Exists(host.appearancePath)); // выбор сохранён в хранилище сразу (S130)
            Assert.Contains("SetViewsState 1 c02", preGame.Calls);
            Assert.Equal(1, host.viewCount);
        }
    }
}
