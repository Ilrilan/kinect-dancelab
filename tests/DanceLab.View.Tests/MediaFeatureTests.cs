// T111f5b (+ дополнение): безоконная проверка фичи «носители» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IMediaView и IMediaHost; после вызова метода фичи заглушки записали ожидаемые вызовы
// вида и окна с ожидаемыми аргументами, состояние окна (поля области живут в окне) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами
// (EnsureMusicOpenedAsync, ApplySpeedSound, TrackSpeedSound, Pos, Dur), без окна не проверяются.
// Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubMediaView : IMediaView
    {
        public List<string> Calls { get; } = new List<string>();
        public void ShowCountdown(int? seconds) => Calls.Add("ShowCountdown " + (seconds?.ToString() ?? "null"));
        public void ShowPrepare(string? text) => Calls.Add("ShowPrepare " + (text ?? "null"));
        public void SetPreview(bool on) => Calls.Add("SetPreview " + on);
        public void HideAllOverlays() => Calls.Add("HideAllOverlays");
    }

    /// <summary>Записывающая заглушка окна: члены IMediaHost с их аргументами; состояние
    /// (поля области в окне) хранят простые поля и WPF-элементы из SetupWpf.</summary>
    internal sealed class StubMediaHost : IMediaHost
    {
        public List<string> Calls { get; } = new List<string>();
        public double ClockSecondsValue = 7.5;
        public bool DuoAttemptOnValue;
        public IReadOnlyList<string?> DuoProfileIdsValue = Array.Empty<string?>();
        public string TempRoot;

        // состояние окна (дополнение к T111f5b)
        public Options? OptsValue;
        public UiMode UiModeValue = UiMode.Debug;
        public ProfileStoreState ProfilesValue = ProfileStoreState.Empty;
        public List<RecordEntry> CatalogValue = new List<RecordEntry>();
        public IReadOnlyList<TrialAttempt> HistoryValue = Array.Empty<TrialAttempt>();
        public string HistoryOwnerValue = string.Empty;
        public bool DemoHistoryValue;
        public bool PausedValue = false, PreviewModeValue = false, ResumeCountdownValue = false, StopPoseRollbackValue = false;
        public int CountdownRemainingValue;
        public bool MediaOkValue = false, VideoOkValue = false, MusicEndedValue = false, Media2OkValue = false;
        public int ViewCountValue = 1;
        public string? CurrentMusicFileValue;
        public int MediaGenerationValue = 0;
        public double SpeedFactorValue = 1.0;
        public string? SpeedSoundFileValue;
        public double SpeedSoundStepValue = 1.0;
        public bool SpeedSoundOpenedValue = false;
        public string? SpeedSoundFailedFileValue = null;
        public double SpeedSoundFailedStepValue = 0.0;
        public string? SpeedSoundFailMessageValue = null;
        public DateTime SpeedSoundAppliedUtcValue = default;
        public string? SpeedSoundPendingSourceValue = null;
        public int SpeedSoundRetriesValue = 0;

        // WPF-элементы окна: создаются в STA-потоке (SetupWpf)
        public MediaElement MediaValue = null!;
        public TextBlock SoundValueValue = null!;
        public TextBlock CountdownTextValue = null!;
        public DispatcherTimer CountdownTimerValue = null!;
        public MediaElement Media2Value = null!;
        public MediaElement SpeedMediaValue = null!;
        public Grid VideoPanelValue = null!;
        public Grid GhostPanelValue = null!;
        public Grid SecondViewPanelValue = null!;

        public StubMediaHost(string tempRoot) => TempRoot = tempRoot;

        public void SetupWpf()
        {
            MediaValue = new MediaElement();
            SoundValueValue = new TextBlock();
            CountdownTextValue = new TextBlock();
            CountdownTimerValue = new DispatcherTimer();
            Media2Value = new MediaElement();
            SpeedMediaValue = new MediaElement();
            VideoPanelValue = new Grid();
            GhostPanelValue = new Grid();
            SecondViewPanelValue = new Grid();
        }

        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public void HideFinalOverlay() => Calls.Add("HideFinalOverlay");
        public void SetPauseMenu(bool open) => Calls.Add("SetPauseMenu " + open);
        public void ResetStopPoseTrackers() => Calls.Add("ResetStopPoseTrackers");
        public void RestartFromZero() => Calls.Add("RestartFromZero");
        public void ShowPreGame(bool on) => Calls.Add("ShowPreGame " + on);
        public double ClockSeconds() => ClockSecondsValue;
        public void UpdatePlayButton() => Calls.Add("UpdatePlayButton");
        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        {
            style = "style"; level = "level"; typeNo = "type"; title = "title";
            Calls.Add("CatalogHistoryFields");
        }
        public string HistoryPath(string profileId) => Path.Combine(TempRoot, "history-" + profileId + ".txt");
        public void SayDebug(string line) => Calls.Add("SayDebug " + line);
        public string RepoRoot() => TempRoot;
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public void ShowPreviewDoneScreen() => Calls.Add("ShowPreviewDoneScreen");
        public void PreviewHistoryUpdated(IReadOnlyList<TrialAttempt> attempts)
        {
            Calls.Add("PreviewHistoryUpdated " + attempts.Count);
            HistoryValue = attempts; // как preGame.SetHistory: строка видна без перечитывания файла
        }
        public void SetTailClockRate(double rate) => Calls.Add("SetTailClockRate " + rate);
        public IEnumerable<string?> DuoProfileIds() => DuoProfileIdsValue;

        public Options Opts => OptsValue!;
        public UiMode UiMode => UiModeValue;
        public ProfileStoreState Profiles => ProfilesValue;
        public IReadOnlyList<RecordEntry> Catalog => CatalogValue;
        public IReadOnlyList<TrialAttempt> History { get => HistoryValue; set => HistoryValue = value; }
        public string HistoryOwner => HistoryOwnerValue;
        public bool DemoHistory => DemoHistoryValue;
        public bool Paused { get => PausedValue; set => PausedValue = value; }
        public bool PreviewMode { get => PreviewModeValue; set => PreviewModeValue = value; }
        public bool ResumeCountdown { get => ResumeCountdownValue; set => ResumeCountdownValue = value; }
        public bool StopPoseRollback { get => StopPoseRollbackValue; set => StopPoseRollbackValue = value; }
        public int CountdownRemaining { get => CountdownRemainingValue; set => CountdownRemainingValue = value; }
        public bool MediaOk => MediaOkValue;
        public bool VideoOk => VideoOkValue;
        public bool MusicEnded => MusicEndedValue;
        public bool Media2Ok => Media2OkValue;
        public int ViewCount => ViewCountValue;
        public string? CurrentMusicFile => CurrentMusicFileValue;
        public int MediaGeneration => MediaGenerationValue;
        public double SpeedFactor => SpeedFactorValue;
        public DispatcherTimer CountdownTimer => CountdownTimerValue;
        public MediaElement Media2 => Media2Value;
        public MediaElement SpeedMedia => SpeedMediaValue;
        public Grid VideoPanel => VideoPanelValue;
        public Grid GhostPanel => GhostPanelValue;
        public Grid SecondViewPanel => SecondViewPanelValue;
        public string? SpeedSoundFile { get => SpeedSoundFileValue; set => SpeedSoundFileValue = value; }
        public double SpeedSoundStep { get => SpeedSoundStepValue; set => SpeedSoundStepValue = value; }
        public bool SpeedSoundOpened { get => SpeedSoundOpenedValue; set => SpeedSoundOpenedValue = value; }
        public string? SpeedSoundFailedFile { get => SpeedSoundFailedFileValue; set => SpeedSoundFailedFileValue = value; }
        public double SpeedSoundFailedStep { get => SpeedSoundFailedStepValue; set => SpeedSoundFailedStepValue = value; }
        public string? SpeedSoundFailMessage { set => SpeedSoundFailMessageValue = value; }
        public DateTime SpeedSoundAppliedUtc { get => SpeedSoundAppliedUtcValue; set => SpeedSoundAppliedUtcValue = value; }
        public string? SpeedSoundPendingSource { get => SpeedSoundPendingSourceValue; set => SpeedSoundPendingSourceValue = value; }
        public int SpeedSoundRetries { get => SpeedSoundRetriesValue; set => SpeedSoundRetriesValue = value; }
    }

    /// <summary>Фича «носители» без окна (T111f5b): поведение показа, скорости и поиска музыки;
    /// состояние — в заглушке окна.</summary>
    public class MediaFeatureTests : IDisposable
    {
        private readonly string root;

        public MediaFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "media-feature-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private void Run(Action<MediaFeature, StubMediaView, StubMediaHost> body, bool videoOk = false, int viewCount = 1)
        {
            StaRunner.Run(() =>
            {
                var view = new StubMediaView();
                var host = new StubMediaHost(root);
                host.SetupWpf();
                var feature = new MediaFeature(host, view, host.MediaValue, host.SoundValueValue, host.CountdownTextValue);
                host.VideoOkValue = videoOk;
                host.ViewCountValue = viewCount;
                body(feature, view, host);
            });
        }

        /// <summary>Факт 1: раскладка с видео (T96) — видео в колонке 0, призрак в 1, обе панели видимы.</summary>
        [Fact]
        public void ApplyVideoLayout_WithVideo_PlacesVideoAndGhost()
        {
            Run((feature, _, host) =>
            {
                feature.ApplyVideoLayout();
                Assert.Equal(0, Grid.GetColumn(host.VideoPanel));
                Assert.Equal(1, Grid.GetColumn(host.GhostPanel));
                Assert.Equal(Visibility.Visible, host.VideoPanel.Visibility);
                Assert.Equal(Visibility.Visible, host.GhostPanel.Visibility);
                Assert.Equal(Visibility.Collapsed, host.SecondViewPanel.Visibility); // viewCount = 1 (S136)
            }, videoOk: true);
        }

        /// <summary>Факт 2: раскладка без видео (T96) — призрак занимает обе колонки views, панель видео скрыта;
        /// при двух ракурсах панель второго вида видима (S136).</summary>
        [Fact]
        public void ApplyVideoLayout_WithoutVideo_GhostTakesViews_TwoViewsShowsSecondPanel()
        {
            Run((feature, _, host) =>
            {
                feature.ApplyVideoLayout();
                Assert.Equal(0, Grid.GetColumn(host.GhostPanel));
                Assert.Equal(2, Grid.GetColumnSpan(host.GhostPanel));
                Assert.Equal(Visibility.Collapsed, host.VideoPanel.Visibility);
                Assert.Equal(Visibility.Visible, host.GhostPanel.Visibility);
                Assert.Equal(Visibility.Visible, host.SecondViewPanel.Visibility);
            }, viewCount: 2);
        }

        /// <summary>Факт 3: «Посмотреть» (S106) — показ начинается: вид и окно получили свои вызовы
        /// в порядке исполнения, отсчёт сброшен, состояние показа включено.</summary>
        [Fact]
        public void StartPreview_ShowsPreviewStateAndCalls()
        {
            Run((feature, view, host) =>
            {
                host.ResumeCountdown = true; // показ перебивает отсчёт «Приготовиться»
                host.CountdownRemaining = 4;
                feature.StartPreview();
                Assert.True(host.PreviewMode);
                Assert.False(host.ResumeCountdown);
                Assert.Equal(0, host.CountdownRemaining);
                Assert.Equal(new[]
                {
                    "ShowCountdown null", "ShowPrepare null", "SetPreview True",
                    "HideFinalOverlay", "SetPauseMenu False", "ResetStopPoseTrackers", "RestartFromZero", "ShowPreGame False",
                }, view.Calls.Concat(host.Calls).ToArray());
            });
        }

        /// <summary>Факт 4: конец показа (S106) — состояние снято, экран «Показ закончен»; в состоянии
        /// снимков история не пишется (S12), часы хвоста музыки не тронуты (музыка не закончилась).</summary>
        [Fact]
        public void StopPreviewByButton_EndsPreviewWithExpectedCalls()
        {
            Run((feature, view, host) =>
            {
                host.DemoHistoryValue = true; // состояние снимков: история в памяти, файл не пишется (S12)
                feature.StartPreview();
                view.Calls.Clear();
                host.Calls.Clear();
                host.ClockSecondsValue = 12.25;
                feature.StopPreviewByButton();
                Assert.False(host.PreviewMode);
                Assert.Equal(new[] { "SetPreview False", "HideAllOverlays", "UpdatePlayButton", "ShowPreGame True", "ShowPreviewDoneScreen" }, view.Calls.Concat(host.Calls).ToArray());
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SetTailClockRate")); // musicEnded=false: часы не тронуты
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("PreviewHistoryUpdated"));
            });
        }

        /// <summary>Факт 5: кнопка «Остановить показ» вне показа ничего не делает (S106).</summary>
        [Fact]
        public void StopPreviewByButton_OutsidePreview_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.StopPreviewByButton();
                Assert.False(host.PreviewMode);
                Assert.Empty(view.Calls);
                Assert.Empty(host.Calls);
            });
        }

        /// <summary>Факт 6: игровая ступень скорости (T106b) — совпадение со SpeedSteps (0,5/1/1,5/2),
        /// ступень 1 и внеступенчатая скорость — null.</summary>
        [Fact]
        public void SpeedSoundStep_MatchesSpeedStepsOnly()
        {
            Run((feature, _, host) =>
            {
                host.SpeedFactorValue = 1.5;
                Assert.Equal(1.5, feature.SpeedSoundStep());
                host.SpeedFactorValue = 1.0;
                Assert.Null(feature.SpeedSoundStep());
                host.SpeedFactorValue = 0.9;
                Assert.Null(feature.SpeedSoundStep());
            });
        }

        /// <summary>Факт 7: каталог ступени (T106b) — без хвостового нуля, инвариантно к культуре.</summary>
        [Fact]
        public void SpeedStepDir_FormatsStep()
        {
            Run((_, _, _) =>
            {
                Assert.Equal("0.5", MediaFeature.SpeedStepDir(0.5));
                Assert.Equal("1.5", MediaFeature.SpeedStepDir(1.5));
                Assert.Equal("2", MediaFeature.SpeedStepDir(2));
            });
        }

        /// <summary>Факт 8: имя файла вариантов (T106b) — из файла музыки или токен mXXN из имени записи.</summary>
        [Fact]
        public void SpeedSoundName_FromMusicFileOrSeq()
        {
            Run((feature, _, host) =>
            {
                host.CurrentMusicFileValue = Path.Combine(root, "mLO1.wav");
                Assert.Equal("mLO1", feature.SpeedSoundName());
                host.CurrentMusicFileValue = null;
                host.OptsValue = Options.Parse(Array.Empty<string>()); // Seq по умолчанию: ..._mLO5_ch02
                Assert.Equal("mLO5", feature.SpeedSoundName());
            });
        }

        /// <summary>Факт 9: подпись звука в отладочной полосе (S10) — три состояния.</summary>
        [Fact]
        public void UpdateSoundStatusLine_SwitchesCaption()
        {
            Run((feature, _, host) =>
            {
                host.SpeedSoundFile = "x.wav";
                feature.UpdateSoundStatusLine();
                Assert.Contains("подготовленный файл", host.SoundValueValue.Text);
                host.SpeedSoundFile = null;
                host.SpeedFactorValue = 1.5;
                feature.UpdateSoundStatusLine();
                Assert.Equal("Звук носителя, тон изменён", host.SoundValueValue.Text);
                host.SpeedFactorValue = 1.0;
                feature.UpdateSoundStatusLine();
                Assert.Equal(string.Empty, host.SoundValueValue.Text);
            });
        }

        /// <summary>Факт 10: музыка записи (trial-sound, раздел 1) — файл от корня по токену mXXN;
        /// токена или файла нет — null.</summary>
        [Fact]
        public void FindMusic_ResolvesFromRepoRoot()
        {
            Directory.CreateDirectory(Path.Combine(root, "data", "aist", "audio", "wav"));
            File.WriteAllText(Path.Combine(root, "data", "aist", "audio", "wav", "mXX1.wav"), "wav");
            Run((feature, _, _) =>
            {
                Assert.Equal(Path.Combine(root, "data", "aist", "audio", "wav", "mXX1.wav"), feature.FindMusic("mXX1_hogehoge"));
                Assert.Null(feature.FindMusic("hogehoge"));
                Assert.Null(feature.FindMusic("mYY2_hogehoge"));
            });
        }

        /// <summary>Факт 11: музыка из строки каталога (trial-catalog, раздел 1, токен music=):
        /// путь существующего файла; записи нет в каталоге — null.</summary>
        [Fact]
        public void MusicFromCatalog_ResolvesCatalogEntry()
        {
            File.WriteAllText(Path.Combine(root, "music.wav"), "wav");
            Run((feature, _, host) =>
            {
                var entry = new RecordEntry("mZZ3_hogehoge", "ZZ", false, "3", "smpl", music: "music.wav");
                host.CatalogValue = new List<RecordEntry> { entry };
                Assert.Equal(Path.Combine(root, "music.wav"), feature.MusicFromCatalog("mZZ3_hogehoge"));
                Assert.Null(feature.MusicFromCatalog("mQQ4_hogehoge")); // записи нет в каталоге
            });
        }

        /// <summary>Факт 12: строка показа пишется по игроку вдвоём (trial-duel, T107d): HistoryPath
        /// окна получает оба профиля, строка в памяти окна дополняется — preGame.SetHistory через окно.</summary>
        [Fact]
        public void WritePreviewRows_Duo_WritesRowPerProfile()
        {
            Run((feature, _, host) =>
            {
                host.DuoAttemptOnValue = true;
                host.DuoProfileIdsValue = new string?[] { "p1", "p2" };
                host.OptsValue = Options.Parse(Array.Empty<string>());
                host.DemoHistoryValue = false;
                host.HistoryOwnerValue = "p1";
                feature.WritePreviewRows(12.25, done: true);
                Assert.True(File.Exists(host.HistoryPath("p1")));
                Assert.True(File.Exists(host.HistoryPath("p2")));
                Assert.Contains("PreviewHistoryUpdated 1", host.Calls); // владелец p1: одна строка в памяти окна
                Assert.Single(host.History); // та же строка в списке в памяти окна
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SayDebug")); // ошибок записи нет
            });
        }

        /// <summary>Факт 13: вдвоём выключен — строка по текущему профилю; профиль пуст — строки нет
        /// и ошибок записи нет.</summary>
        [Fact]
        public void WritePreviewRows_Single_EmptyProfileSkipped()
        {
            Run((feature, _, host) =>
            {
                host.DuoAttemptOnValue = false;
                host.DemoHistoryValue = false;
                host.ProfilesValue = ProfileStoreState.Empty; // CurrentId пуст: строки нет, ошибок нет
                feature.WritePreviewRows(1, done: false);
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SayDebug"));
                Assert.Empty(Directory.GetFiles(root, "history-*.txt"));
            });
        }

        /// <summary>Факт 14: снятие подготовленного звука (S10, S12) идемпотентно: без активного
        /// звука состояние остаётся сброшенным.</summary>
        [Fact]
        public void RemoveSpeedSound_WithoutActiveSound_IsNoop()
        {
            Run((feature, _, host) =>
            {
                feature.RemoveSpeedSound();
                Assert.Null(host.SpeedSoundFile);
                Assert.Equal(1.0, host.SpeedSoundStep);
                Assert.False(host.SpeedSoundOpened);
                Assert.Null(host.SpeedSoundPendingSource);
            });
        }
    }
}
