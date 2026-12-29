// T111f8ce1: безоконная проверка CarrierEvents (specs/player/architecture.md, раздел «Фичи»,
// шаг 6): обработчики событий носителей вызываются с записывающей заглушкой ICarrierEventsHost;
// состояние окна хранят простые поля, элементы создаются в STA-потоке, окно не создаётся.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка окна: члены ICarrierEventsHost; состояние окна (флаги и
    /// счётчики области) хранят простые поля, элементы создаются в STA (SetupWpf).</summary>
    internal sealed class StubCarrierEventsHost : ICarrierEventsHost
    {
        public List<string> Calls { get; } = new List<string>();

        // полный текст вызовов RestartDiag (who + extra) для проверок диагностики (SW8, T112w-d)
        public List<string> DiagCalls { get; } = new List<string>();

        // возвращаемое значение HoldAtZero: управление веткой hold обработчика (T112w-d)
        public bool HoldAtZeroReturnValue;

        // возвращаемое значение ApplyStepToCarrier: ветка hold на ступени Play (T112w-d2)
        public bool ApplyStepToCarrierReturnValue;

        // состояние окна, которое читают и пишут обработчики
        public bool MediaOkValue;
        public bool Media2OkValue;
        public bool VideoOkValue;
        public double SpeedFactorValue = 1.0;
        public UiMode UiModeValue = UiMode.Debug;
        public string? CurrentVideoFileValue = null;
        public string? CurrentVideoFile2Value = null;
        public TimeSpan? PendingRestoreValue;
        public bool PendingResumeValue;
        public bool SwitchingCameraValue = true;
        public Stage StageValue = Stage.Play;
        public PreGameScreen CurrentScreenValue = PreGameScreen.Menu;
        public bool PausedValue = false;
        public int ViewCountValue = 1;
        public bool PauseCameraOpenValue;
        public bool PauseViewsOpenValue = false;
        public int MediaEndedCountValue;
        public double MusicEndSecondsValue = double.NaN;
        public bool MusicEndedValue;
        public bool SpeedSoundOpenedValue = true;
        public int SpeedSoundRetriesValue = 2;
        public int SpeedMediaOpenedCountValue;
        public int SpeedMediaFailedCountValue;
        public string? SpeedSoundFailMessageValue = "старая причина";
        public string? SpeedSoundFailedFileValue = "старый.wav";
        public double SpeedSoundFailedStepValue = 0.5;
        public string? SpeedSoundFileValue = "варианты.wav";
        public double SpeedSoundStepValue = 1.5;

        // WPF-элементы окна: создаются в STA-потоке (SetupWpf)
        public MediaElement MediaValue = null!;
        public MediaElement Media2Value = null!;
        public MediaElement SpeedMediaValue = null!;
        public GhostCanvas SecondGhostValue = null!;
        public GhostCanvas SecondUserLeftValue = null!;   // слои игроков второй сцены (S6, T109ze-b2)
        public GhostCanvas SecondUserRightValue = null!;

        public void SetupWpf()
        {
            // ручное управление, как в окне (MainWindow.cs:73,82,109): обработчики зовут Play/Pause (T112w-d)
            MediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            Media2Value = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            SpeedMediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            SecondGhostValue = new GhostCanvas();
            SecondUserLeftValue = new GhostCanvas();
            SecondUserRightValue = new GhostCanvas();
        }

        // операции окна: записывают вызовы
        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public void RestartDiag(string who, string extra)
        {
            Calls.Add("RestartDiag " + who);
            DiagCalls.Add(who + " " + extra); // полный текст строки диагностики (SW8, T112w-d)
        }
        public void UpdatePlayButton() => Calls.Add("UpdatePlayButton");
        public double ClockSeconds() => 12.0;
        public void ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
        public void PauseScreensClosedByWindow() => Calls.Add("PauseScreensClosedByWindow");
        public void FinishPlayback() => Calls.Add("FinishPlayback");
        public void ShowSecondSceneLayers() => Calls.Add("ShowSecondSceneLayers"); // правило слоёв на окне (T109ze-a5)
        public void ApplySpeedSound() => Calls.Add("ApplySpeedSound");
        public bool ApplyStepToCarrier() { Calls.Add("ApplyStepToCarrier"); return ApplyStepToCarrierReturnValue; }
        public void ResumeOrHold(bool resume) => Calls.Add("ResumeOrHold " + resume);
        public bool HoldAtZero(bool previewScreenOpen) { Calls.Add("HoldAtZero " + previewScreenOpen); return HoldAtZeroReturnValue; }

        // элементы окна: созданы в STA
        public MediaElement media => MediaValue;
        public MediaElement media2 => Media2Value;
        public MediaElement speedMedia => SpeedMediaValue;
        public GhostCanvas secondGhost => SecondGhostValue;
        public GhostCanvas secondUserLeft => SecondUserLeftValue;
        public GhostCanvas secondUserRight => SecondUserRightValue;

        // флаги и счётчики окна
        public bool mediaOk { set => MediaOkValue = value; }
        public bool media2Ok { get => Media2OkValue; set => Media2OkValue = value; }
        public bool videoOk => VideoOkValue;
        public double speedFactor => SpeedFactorValue;
        public UiMode uiMode => UiModeValue;
        public string? currentVideoFile => CurrentVideoFileValue;
        public string? currentVideoFile2 => CurrentVideoFile2Value;
        public TimeSpan? pendingRestore { get => PendingRestoreValue; set => PendingRestoreValue = value; }
        public bool pendingResume { get => PendingResumeValue; set => PendingResumeValue = value; }
        public bool switchingCamera { set => SwitchingCameraValue = value; }
        public Stage stage => StageValue;
        public PreGameScreen CurrentScreen => CurrentScreenValue;
        public bool paused => PausedValue;
        public int viewCount => ViewCountValue;
        public SessionJournal? journal => null;
        public bool PauseCameraOpen => PauseCameraOpenValue;
        public bool PauseViewsOpen => PauseViewsOpenValue;
        public int mediaEndedCount { get => MediaEndedCountValue; set => MediaEndedCountValue = value; }
        public double musicEndSeconds { set => MusicEndSecondsValue = value; }
        public StopwatchLike musicTailClock { get; } = new StopwatchLike();
        public bool musicEnded { set => MusicEndedValue = value; }
        public bool speedSoundOpened { set => SpeedSoundOpenedValue = value; }
        public int speedSoundRetries { set => SpeedSoundRetriesValue = value; }
        public int speedMediaOpenedCount { get => SpeedMediaOpenedCountValue; set => SpeedMediaOpenedCountValue = value; }
        public int speedMediaFailedCount { get => SpeedMediaFailedCountValue; set => SpeedMediaFailedCountValue = value; }
        public string? speedSoundFailMessage { set => SpeedSoundFailMessageValue = value; }
        public string? speedSoundFailedFile { get => SpeedSoundFailedFileValue; set => SpeedSoundFailedFileValue = value; }
        public double speedSoundFailedStep { set => SpeedSoundFailedStepValue = value; }
        public string? speedSoundFile => SpeedSoundFileValue;
        public double speedSoundStep => SpeedSoundStepValue;
    }

    public class CarrierEventsTests
    {
        [Fact]
        public void MediaOpened_SetsOpenFlag()
        {
            var host = new StubCarrierEventsHost();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host);

                events.MediaOpened();

                Assert.True(host.MediaOkValue);
                Assert.Equal(host.SpeedFactorValue, host.MediaValue.SpeedRatio);
                Assert.Contains("RestartDiag музыка-открыта", host.Calls);
                Assert.Contains("UpdatePlayButton", host.Calls);
            });
        }

        [Fact]
        public void MediaFailed_SetsStatusWithMessage()
        {
            var host = new StubCarrierEventsHost { PauseCameraOpenValue = true };
            var events = new CarrierEvents(host);

            events.MediaFailed("файл исчез");

            Assert.False(host.SwitchingCameraValue);
            Assert.Contains("ClosePauseCameraScreens", host.Calls);
            Assert.Contains("PauseScreensClosedByWindow", host.Calls);
            Assert.Contains("SetStatus Видео не открылось: файл исчез", host.Calls);
        }

        [Fact]
        public void MediaEnded_MusicOnly_SetsMusicEndedWithoutFinish()
        {
            var host = new StubCarrierEventsHost { VideoOkValue = false };
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host);

                events.MediaEnded();

                Assert.Equal(1, host.MediaEndedCountValue);
                Assert.True(host.MusicEndedValue);
                Assert.DoesNotContain("FinishPlayback", host.Calls);
            });
        }

        [Fact]
        public void MediaEnded_Video_CallsFinishPlayback()
        {
            var host = new StubCarrierEventsHost { VideoOkValue = true };
            var events = new CarrierEvents(host);

            events.MediaEnded();

            Assert.Equal(1, host.MediaEndedCountValue);
            Assert.Contains("FinishPlayback", host.Calls);
            Assert.False(host.MusicEndedValue);
        }

        [Fact]
        public void SpeedMediaFailed_MarksTargetAndReappliesSpeedSound()
        {
            var host = new StubCarrierEventsHost();
            var events = new CarrierEvents(host);

            events.SpeedMediaFailed("нет файла вариантов");

            Assert.Equal(1, host.SpeedMediaFailedCountValue);
            Assert.Equal("варианты.wav", host.SpeedSoundFailedFileValue);
            Assert.Equal(1.5, host.SpeedSoundFailedStepValue);
            Assert.Equal("нет файла вариантов", host.SpeedSoundFailMessageValue);
            Assert.Contains("SetStatus Файл вариантов не открылся: нет файла вариантов", host.Calls);
            Assert.Contains("ApplySpeedSound", host.Calls);
        }

        /// <summary>Отказ файла второй камеры (S133, S6, T109ze-b2): вторая сцена показана,
        /// видимость слоёв игроков передана правилу окна (показываются только вдвоём,
        /// T109ze-a5), носитель второго вида скрыт.</summary>
        [Fact]
        public void Media2Failed_ShowsSecondScene_AndUserLayers()
        {
            var host = new StubCarrierEventsHost();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host);

                events.Media2Failed("нет файла второй камеры");

                Assert.Equal(Visibility.Visible, host.secondGhost.Visibility);
                Assert.Contains("ShowSecondSceneLayers", host.Calls);
                Assert.Equal(Visibility.Collapsed, host.media2.Visibility);
            });
        }
    }
}
