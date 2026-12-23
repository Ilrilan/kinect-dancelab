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
            // Поверхности чужих фич — заглушки FakeCard, FakeAttempt, FakeMedia ниже.

            public Grid Views { get; } = null!;
            public Grid DuoViews { get; } = null!;
            public Grid GhostPanel { get; } = null!;
            public Grid DuoCenter { get; } = null!;
            public Grid SecondViewPanel { get; } = null!;
            public TextBlock SecondViewLabel { get; } = null!;
            public TextBlock ZoomValue { get; } = null!;
            public Slider ZoomSlider { get; } = null!;
            public Canvas AngleRing { get; } = null!;
            public List<Button> RingButtons { get; } = new List<Button>();
            public MediaElement Media { get; } = null!;
            public MediaElement Media2 { get; } = null!;
            public GhostCanvas Ghost { get; } = null!;
            public GhostCanvas SecondGhost { get; } = null!;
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
        private sealed class FakeCard : IRecordCardActions
        {
            public List<string> Calls { get; } = new List<string>();
            public void SetStatus(string text) => Calls.Add("SetStatus " + text);
            public void BackToLibrary() { }
            public RecordEntry? TitleEntry(string seq) => null;
        }

        /// <summary>Записывающая заглушка фичи хода танца (правило 9, T111f5b3-2): ракурсы зовут
        /// закрытие экранов ракурсов на прежнем месте.</summary>
        private sealed class FakeAttempt : IAttemptActions
        {
            public List<string> Calls { get; } = new List<string>();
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
        private sealed class FakeMedia : IMediaActions
        {
            public List<string> Calls { get; } = new List<string>();
            public string Pos() => "0.000";
            public void EndPreview(bool done, double sec) { }
            public void ApplyVideoLayout() => Calls.Add("ApplyVideoLayout");
            public System.Threading.Tasks.Task EnsureMusicOpenedAsync(int generation, string musicPath) => System.Threading.Tasks.Task.CompletedTask;
            public void ApplySpeedSound() { }
            public void RemoveSpeedSound() { }
            public string? FindVideo(string? fileName) => null;
            public string? FindMusic(string seq) => null;
            public string? MusicFromCatalog(string seq) => null;
        }

        /// <summary>Фича с заглушками: каталог записи пуст — все девять положений доступны.</summary>
        private static (ViewsFeature Feature, FakeHost Host, FakeGame Game, FakePreGame PreGame, FakeCard Card, FakeAttempt Attempt, FakeMedia Media) Make()
        {
            var host = new FakeHost();
            var game = new FakeGame();
            var preGame = new FakePreGame();
            var card = new FakeCard();
            var attempt = new FakeAttempt();
            var media = new FakeMedia();
            return (new ViewsFeature(host, game, preGame, () => card, () => attempt, () => media), host, game, preGame, card, attempt, media);
        }

        [Fact]
        public void AngleButtonLabel_Game_ShowsNumberWithoutLeadingZero()
        {
            var (feature, host, _, _, _, _, _) = Make();
            host.UiMode = UiMode.Game;

            Assert.Equal("5", feature.AngleButtonLabel("c05"));
            Assert.Equal("1", feature.AngleButtonLabel("c01"));
        }

        [Fact]
        public void AngleButtonLabel_Debug_ShowsCameraCode()
        {
            var (feature, host, _, _, _, _, _) = Make();
            host.UiMode = UiMode.Debug;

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
            var (feature, host, _, preGame, _, _, _) = Make();
            host.UiMode = UiMode.Game;
            feature.SecondViewCamera = "c02"; // состояние ракурсов теперь во фиче: было умолчанием заглушки окна

            feature.PickCardView(3);

            Assert.Equal("c03", host.ViewCamera); // выбор положения запомнен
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
            var (feature, host, _, preGame, _, _, _) = Make();
            host.ViewCamera = "c99"; // чужой код камеры

            feature.UpdateCardViewCamera();

            // чужой код CameraNumber сжимает к 1: экран «Ракурс» показывает умолчание c01,
            // сохранённый выбор не переписывается (откат к c01 — только когда 1 нет среди
            // доступных положений с файлами; без файлов данных этот путь не проверяется)
            Assert.Equal("c99", host.ViewCamera);
            Assert.Contains("SetViewCamera c01 9 False", preGame.Calls);
            Assert.Contains("SetCameraPositions 9", preGame.Calls);
        }

        [Fact]
        public void VoiceViewAngle_OnCard_StoresCamera_AndUpdatesLabel()
        {
            var (feature, host, game, preGame, _, _, _) = Make();
            host.UiMode = UiMode.Debug;

            feature.VoiceViewAngle(7, onPause: false);

            Assert.Equal("c07", host.ViewCamera);
            Assert.Contains("SetViewCamera c07 9 False", preGame.Calls);
            Assert.Empty(game.Calls); // игровое оформление не трогается
        }

        [Fact]
        public void VoiceViewAngle_OnPause_SameCamera_ClosesCameraScreensOnly()
        {
            var (feature, host, game, _, _, attempt, _) = Make();
            host.UiMode = UiMode.Game;
            host.VideoOk = false;      // запись без видео: меняются только ракурс и экраны
            feature.CurrentCamera = "c05";

            feature.VoiceViewAngle(5, onPause: true); // выбор текущего положения

            Assert.Contains("ClosePauseCameraScreens", attempt.Calls); // экраны ракурсов закрыты (S55, поверхность хода танца T111f5b3-2)
            Assert.Equal("c05", feature.CurrentCamera); // ракурс не менялся
            Assert.Empty(game.Calls); // SetCamera не зовётся
        }

        [Fact]
        public void SetViewsCount_SameCount_KeepsLayout_SavesAppearance()
        {
            var (feature, host, _, preGame, card, _, media) = Make();
            host.UiMode = UiMode.Debug;
            feature.ViewCount = 1;
            feature.SecondViewCamera = "c02"; // состояние ракурсов теперь во фиче: было умолчанием заглушки окна
            host.AppearancePath = Path.Combine(root, "appearance.json");

            feature.SetViewsCount(1); // число ракурсов не меняется: носитель второго вида не трогается

            Assert.Contains("ApplyVideoLayout", media.Calls); // видимость панели согласована (поверхность носителей T111f5b3-2)
            Assert.Empty(card.Calls); // сохранение удалось без сообщений (строка состояния — поверхность карточки)
            Assert.True(File.Exists(host.AppearancePath)); // выбор сохранён в хранилище сразу (S130)
            Assert.Contains("SetViewsState 1 c02", preGame.Calls);
            Assert.Equal(1, feature.ViewCount);
        }

        /// <summary>Условие строки «ракурс доступен» (B5): зеркалит охранные возвраты SwitchAngle
        /// по тем же данным: пустой код — нет; запись без видео — всегда; нет текущего файла — нет;
        /// текущий ракурс — да (выбор закрывает экраны, S55); файла другого ракурса нет — нет,
        /// есть — да. Ничего не меняет.</summary>
        [Fact]
        public void AngleAvailable_MirrorsSwitchAngleGuards()
        {
            var (feature, host, game, _, _, attempt, _) = Make();

            Assert.False(feature.AngleAvailable(string.Empty)); // пустой код: нет

            host.VideoOk = false;
            Assert.True(feature.AngleAvailable("c05")); // запись без видео: всегда

            host.VideoOk = true;
            Assert.False(feature.AngleAvailable("c05")); // нет текущего файла: нет

            var dir = Path.Combine(root, "rec");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, "mXX1_c05_video.mp4");
            File.WriteAllText(file, "x"); // файл текущего ракурса
            host.CurrentVideoFile = file;

            Assert.True(feature.AngleAvailable("c05")); // текущий ракурс: да
            Assert.False(feature.AngleAvailable("c09")); // файла другого ракурса нет: нет

            File.WriteAllText(Path.Combine(dir, "mXX1_c09_video.mp4"), "x");
            Assert.True(feature.AngleAvailable("c09")); // файл другого ракурса есть: да

            Assert.Empty(game.Calls); // условие только читает: вид не трогается
            Assert.Empty(attempt.Calls); // экраны ракурсов не закрываются
        }
    }
}
