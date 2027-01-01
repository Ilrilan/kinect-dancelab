// Fakes файла RecordCardSpeedTests.cs (T111f8sl23): заглушки окна, хода танца и носителей
// для проверки смены скорости без окна — шаблон RecordCardFeatureTests.Stubs.cs: STA через
// StaRunner, элементы WPF создаются в STA-потоке, наружу выходят числа и строки.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Flow;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardSpeedTests
    {
        /// <summary>Записывающая заглушка вида карточки: только скорость.</summary>
        private sealed class SpeedView : IRecordCardView
        {
            public double Speed = -1;
            public void SetRecord(RecordEntry entry) { }
            public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
            public void SetSpeed(double speed) { Speed = speed; }
            public void ShowStatus(string text, string toolTip) { } // строка состояния: в фактах скорости не проверяется (T112s-c8a)
        }

        /// <summary>Записывающая заглушка игрового вида: только скорость.</summary>
        private sealed class SpeedGameView : IRecordCardGameView
        {
            public double Speed = -1;
            public void SetTrack(string title) { }
            public void SetPreview(bool on) { }
            public void SetSpeed(double speed) { Speed = speed; }
            public void HideAllOverlays() { }
            public void SetGhostUser(DanceLab.Core.Canonical.CanonicalFrame? frame, double[]? deviationRad) { } // канал фичи попытки (S135)
        }

        /// <summary>Заглушка часов (StopwatchLike остаётся в окне).</summary>
        private sealed class StubClock : IRecordCardClock
        {
            public readonly List<string> Log = new List<string>();
            public void Restart() { Log.Add("Restart"); }
            public void SetRate(double rate) { Log.Add("SetRate " + rate.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
        }

        /// <summary>Записывающая заглушка команд хода танца.</summary>
        private sealed class StubAttempt : IAttemptActions
        {
            public readonly List<string> Log = new List<string>();
            public bool PausedState;

            private void Note(string entry) => Log.Add(entry);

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
            public void CloseAttempt() { AttemptOpenValue = false; Note("CloseAttempt"); }
            public void ResetAttemptState() => Note("ResetAttemptState");
            public GhostLengths SetAttemptTrack(CanonicalTrack track) { SetAttemptTrackValue = track; Note("SetAttemptTrack"); return GhostLengths.FromLeg(track.LegLengthM); }

            public bool CarrierHalted => PausedState;
            public void Hold() { PausedState = true; Note("Hold"); }
            public void ResetForNewRecord() { PausedState = false; Note("ResetForNewRecord"); }
            public void LeaveToPreGame() { Note("LeaveToPreGame"); }
            public void BeginPreview() { Note("BeginPreview"); }
            public void PreviewEnded() { Note("PreviewEnded"); }
            public void ResumeOrHold(bool resume) { PausedState = !resume; Note("ResumeOrHold " + resume); }
            public bool HoldAtZero(bool previewScreenOpen) { Note("HoldAtZero " + previewScreenOpen); return true; }
            public bool ApplyStepToCarrier() { Note("ApplyStepToCarrier"); return PausedState; }
            public void UpdatePlayButton() { Note("UpdatePlayButton"); }
            public void StartAttempt() { Note("StartAttempt"); }
            public void HideFinalOverlay() { Note("HideFinalOverlay"); }
            public void RecomputeStopPoseIntervals() { Note("RecomputeStopPoseIntervals"); }
            public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>();
            public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
            public void RestartFromZero() { Note("RestartFromZero"); }
            public void ClosePauseCameraScreens() { Note("ClosePauseCameraScreens"); }
            public void ResetBodyCalibration() { Note("ResetBodyCalibration"); }
        }

        /// <summary>Записывающая заглушка фичи носителей.</summary>
        private sealed class StubMedia : IMediaActions
        {
            public readonly List<string> Log = new List<string>();
            public string Pos() { Log.Add("Pos"); return "0.000"; }
            public void EndPreview(bool done, double sec) { Log.Add("EndPreview " + done); }
            public void ApplyVideoLayout() { Log.Add("ApplyVideoLayout"); }
            public Task EnsureMusicOpenedAsync(int generation, string musicPath) { Log.Add("EnsureMusicOpenedAsync " + generation); return Task.CompletedTask; }
            public void ApplySpeedSound() { Log.Add("ApplySpeedSound"); }
            public void ResetForNewRecord() { Log.Add("ResetForNewRecord"); }
            public string? FindVideo(string? fileName) { Log.Add("FindVideo " + (fileName ?? "null")); return null; }
            public string? FindMusic(string seq) { Log.Add("FindMusic " + seq); return null; }
            public string? MusicFromCatalog(string seq) { Log.Add("MusicFromCatalog " + seq); return null; }
        }

        /// <summary>Заглушка окна: состояние, которое читает и пишет смена скорости
        /// (T112a4-b: поверхность IRecordCardSpeedHost).</summary>
        private sealed class StubHost : IRecordCardSpeedHost, IRestartClockGuardOps // второй интерфейс: операции владельца над окном защиты часов (T112s-c10b)
        {
            public readonly TextBlock SpeedValueBlock = new TextBlock { Text = "x1.0" };
            public double SpeedFactorValue = 1.0;
            public int ViewCountValue = 1;
            public bool MusicEndedValue;
            public readonly Slider SpeedSliderValue = new Slider { Minimum = 0.0, Maximum = 10.0, Value = 1.0 };
            public readonly StubCarrierView MediaValue = new StubCarrierView(); // вид носителя без элемента WPF (T112s-c6a)
            public readonly StubCarrierView Media2Value = new StubCarrierView(); // второй вид, заглушка без элемента WPF (T112s-c6a)
            public bool MediaOkValue;
            public bool Media2OkValue;
            public DateTime RestartClockGuardUtcValue;
            public readonly List<string> GuardLog = new List<string>(); // вызовы операций владельца (T112s-c10b)
            public int ShowSpeedCalls;
            public readonly StubClock Fallback = new StubClock();
            public readonly StubClock MusicTail = new StubClock();

            double IRecordCardSpeedHost.SpeedFactor { get => SpeedFactorValue; set => SpeedFactorValue = value; }
            int IRecordCardSpeedHost.ViewCount => ViewCountValue;
            bool IRecordCardSpeedHost.MusicEnded => MusicEndedValue;
            ICarrierView IRecordCardSpeedHost.Media => MediaValue;
            ICarrierView IRecordCardSpeedHost.Media2 => Media2Value;
            bool IRecordCardSpeedHost.MediaOk => MediaOkValue;
            bool IRecordCardSpeedHost.Media2Ok => Media2OkValue;
            DateTime IRecordCardSpeedHost.RestartClockGuardUtc => RestartClockGuardUtcValue;
            // операции владельца (T112s-c10b): пишут то же поле, что читает заглушка хоста
            void IRestartClockGuardOps.ClearRestartClockGuard() { GuardLog.Add("ClearRestartClockGuard"); RestartClockGuardUtcValue = DateTime.MinValue; }
            void IRestartClockGuardOps.ArmRestartClockGuard(DateTime nowUtc) { GuardLog.Add("ArmRestartClockGuard " + nowUtc.Ticks); RestartClockGuardUtcValue = nowUtc; }
            public void ShowSpeed(double value, string text)
            {
                ShowSpeedCalls++;
                SpeedSliderValue.Value = value;
                SpeedValueBlock.Text = text;
            }
            IRecordCardClock IRecordCardSpeedHost.FallbackClock => Fallback;
            IRecordCardClock IRecordCardSpeedHost.MusicTailClock => MusicTail;
        }

        /// <summary>Смена скорости выполняется в STA-потоке (элементы WPF), наружу выходят числа и строки.</summary>
        private static T InSta<T>(Func<StubHost, SpeedView, SpeedGameView, StubAttempt, StubMedia, T> action)
        {
            T result = default!;
            StaRunner.Run(() =>
            {
                var host = new StubHost();
                var view = new SpeedView();
                var game = new SpeedGameView();
                var attempt = new StubAttempt();
                var media = new StubMedia();
                result = action(host, view, game, attempt, media);
            });
            return result;
        }
    }
}
