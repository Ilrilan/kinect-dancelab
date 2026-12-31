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
        public DateTime RestartClockGuardUtcValue = DateTime.MinValue; // default состояния окна: защиты нет (T112y-b2)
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

        public void SetupWpf()
        {
            // ручное управление, как в окне (MainWindow.cs:73,82,109): обработчики зовут Play/Pause (T112w-d)
            MediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            Media2Value = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            SpeedMediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            SecondGhostValue = new GhostCanvas();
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

        // элементы окна: созданы в STA
        public MediaElement Media => MediaValue;
        public MediaElement Media2 => Media2Value;
        public MediaElement SpeedMedia => SpeedMediaValue;
        public GhostCanvas SecondGhost => SecondGhostValue;

        // флаги и счётчики окна
        public bool MediaOk { get => MediaOkValue; set => MediaOkValue = value; } // чтение добавлено T112y-b2
        public bool Media2Ok { get => Media2OkValue; set => Media2OkValue = value; }
        public bool VideoOk => VideoOkValue;
        public double SpeedFactor => SpeedFactorValue;
        public UiMode UiMode => UiModeValue;
        public string? CurrentVideoFile => CurrentVideoFileValue;
        public string? CurrentVideoFile2 => CurrentVideoFile2Value;
        public TimeSpan? PendingRestore { get => PendingRestoreValue; set => PendingRestoreValue = value; }
        public bool PendingResume { get => PendingResumeValue; set => PendingResumeValue = value; }
        public bool SwitchingCamera { set => SwitchingCameraValue = value; }
        public Stage Stage => StageValue;
        public PreGameScreen CurrentScreen => CurrentScreenValue;
        public bool Paused => PausedValue;
        public int ViewCount => ViewCountValue;
        public DateTime RestartClockGuardUtc => RestartClockGuardUtcValue; // T112y-b2
        public SessionJournal? Journal => null;
        public bool PauseCameraOpen => PauseCameraOpenValue;
        public bool PauseViewsOpen => PauseViewsOpenValue;
        public int MediaEndedCount { get => MediaEndedCountValue; set => MediaEndedCountValue = value; }
        public double MusicEndSeconds { set => MusicEndSecondsValue = value; }
        public StopwatchLike MusicTailClock { get; } = new StopwatchLike();
        public bool MusicEnded { set => MusicEndedValue = value; }
        public bool SpeedSoundOpened { set => SpeedSoundOpenedValue = value; }
        public int SpeedSoundRetries { set => SpeedSoundRetriesValue = value; }
        public int SpeedMediaOpenedCount { get => SpeedMediaOpenedCountValue; set => SpeedMediaOpenedCountValue = value; }
        public int SpeedMediaFailedCount { get => SpeedMediaFailedCountValue; set => SpeedMediaFailedCountValue = value; }
        public string? SpeedSoundFailMessage { set => SpeedSoundFailMessageValue = value; }
        public string? SpeedSoundFailedFile { get => SpeedSoundFailedFileValue; set => SpeedSoundFailedFileValue = value; }
        public double SpeedSoundFailedStep { set => SpeedSoundFailedStepValue = value; }
        public string? SpeedSoundFile => SpeedSoundFileValue;
        public double SpeedSoundStep => SpeedSoundStepValue;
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
                var attempt = new StubCarrierAttempt();
                var events = new CarrierEvents(host, () => attempt);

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
            var events = new CarrierEvents(host, () => new StubCarrierAttempt());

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
                var events = new CarrierEvents(host, () => new StubCarrierAttempt());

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
            var events = new CarrierEvents(host, () => new StubCarrierAttempt());

            events.MediaEnded();

            Assert.Equal(1, host.MediaEndedCountValue);
            Assert.Contains("FinishPlayback", host.Calls);
            Assert.False(host.MusicEndedValue);
        }

        [Fact]
        public void SpeedMediaFailed_MarksTargetAndReappliesSpeedSound()
        {
            var host = new StubCarrierEventsHost();
            var events = new CarrierEvents(host, () => new StubCarrierAttempt());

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
                var events = new CarrierEvents(host, () => new StubCarrierAttempt());

                events.Media2Failed("нет файла второй камеры");

                Assert.Equal(Visibility.Visible, host.SecondGhost.Visibility);
                Assert.Contains("ShowSecondSceneLayers", host.Calls);
                Assert.Equal(Visibility.Collapsed, host.Media2.Visibility);
            });
        }
    }
}
