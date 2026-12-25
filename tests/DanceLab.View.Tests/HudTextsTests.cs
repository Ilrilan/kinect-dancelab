// T111f8q: безоконная проверка текстов показа попытки HudTexts (вынесены из
// Features/AttemptFeature.cs: UpdateHud, UpdateGameChrome, LegHudLine): «без сенсора»
// и строка времени, «не вижу» с ногой и без, на паузе «поза: —»/«поза: NN%» и итог
// с грубыми — отдельными аргументами SetPauseHud, в ходу «Бегущий… Итог… Грубые…
// Покрытие… Сдвиг…», числа игрового экрана SetTime/SetScore/SetPlaying/SetPaused/
// SetSpeed/SetZoom (зум — округление до одной десятой), строка ноги «калибрую N с»
// (потолок окна BodyCalibration.CalibrationSeconds) и «готово». Заглушка —
// StubAttemptView; окно не создаётся.

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тексты показа попытки без окна (T111f8q): таблица HudTexts по состояниям.</summary>
    public class HudTextsTests
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Снимок оценки: бегущий 0.5, итог 0.75, грубых 2, покрытие 0.8, сдвиг 0.12 с.</summary>
        private static AttemptScore Score() => new AttemptScore(0.5, 0.75, 2, 0.8, 0.12);

        /// <summary>Калибровка с началом окна заданное число секунд назад (окно Collect не закрывает).</summary>
        private static BodyCalibration Calibration(double secondsAgo)
        {
            var cal = new BodyCalibration();
            Assert.Null(cal.Collect(new Dictionary<string, LimbLengths>(), 1, DateTime.UtcNow.AddSeconds(-secondsAgo)));
            return cal;
        }

        [Fact]
        public void ShowHud_NoSensor_TimeOnly_NoPauseHud()
        {
            var game = new StubAttemptView();
            HudTexts.ShowHud(game, 65, sensorOff: true, seen: false, floorLine: "пол: оцениваю",
                legLine: null, score: null, paused: false, livePoseValid: false, livePose01: 0);
            Assert.Equal("SetHud без сенсора | Время: 01:05", game.Calls[0]);
            Assert.Single(game.Calls); // SetPauseHud не зовётся
        }

        [Fact]
        public void ShowHud_UserNotSeen_LegLineAppendedOnlyWhenPresent()
        {
            var game = new StubAttemptView();
            HudTexts.ShowHud(game, 0, false, seen: false, "пол: 1.00 м (kinect)", null, Score(), false, false, 0);
            Assert.Equal("SetHud не вижу | Время: 00:00 | пол: 1.00 м (kinect)", game.Calls[0]);

            var withLeg = new StubAttemptView();
            HudTexts.ShowHud(withLeg, 0, false, false, "пол: 1.00 м (kinect)", "нога: калибрую 1 с", Score(), false, false, 0);
            Assert.Equal("SetHud не вижу | Время: 00:00 | пол: 1.00 м (kinect) | нога: калибрую 1 с", withLeg.Calls[0]);
        }

        [Fact]
        public void ShowHud_Paused_PoseDashAndPercent()
        {
            var dash = new StubAttemptView();
            HudTexts.ShowHud(dash, 10, false, true, "пол", null, Score(), paused: true, livePoseValid: false, livePose01: 0);
            Assert.StartsWith("SetPauseHud поза: —", dash.Calls[0]);

            var percent = new StubAttemptView();
            HudTexts.ShowHud(percent, 10, false, true, "пол", null, Score(), paused: true, livePoseValid: true, livePose01: 0.456);
            Assert.StartsWith("SetPauseHud поза: 46%", percent.Calls[0]); // формат «0»
        }

        [Fact]
        public void ShowHud_Paused_TotalErrorsTimeFloorLeg_SeparateArgs()
        {
            var game = new StubAttemptView();
            HudTexts.ShowHud(game, 10, false, true, "пол", "нога: 0.90 м, готово", Score(),
                paused: true, livePoseValid: true, livePose01: 0.5);
            var nl = Environment.NewLine;
            Assert.Contains("| Итог: 75%" + nl + "| Грубые: 2" + nl + "| Время: 00:10" + nl + "| пол| нога: 0.90 м, готово", game.Calls[0]);
        }

        [Fact]
        public void ShowHud_Running_RunningTotalErrorsCoverageShift()
        {
            var game = new StubAttemptView();
            HudTexts.ShowHud(game, 65, false, true, "пол: 1.00 м (kinect)", null, Score(), paused: false, livePoseValid: true, livePose01: 0.5);
            Assert.Equal("SetHud Бегущий: 50%   Итог: 75% | Грубые: 2   Покрытие: 80% | Сдвиг: 0.12 с   Время: 01:05 | пол: 1.00 м (kinect)", game.Calls[0]);

            var withLeg = new StubAttemptView();
            HudTexts.ShowHud(withLeg, 65, false, true, "пол", "нога: 0.90 м, готово", Score(), false, true, 0.5);
            Assert.EndsWith("| пол | нога: 0.90 м, готово", withLeg.Calls[0]);
        }

        [Fact]
        public void ShowChrome_TimeScoreSpeed_PassedThrough()
        {
            var game = new StubAttemptView();
            HudTexts.ShowChrome(game, 12.5, 180.0, Score(), hasScore: true, paused: true, speed: 1.5);
            Assert.Equal(12.5, game.TimeArgs!.Value.TSec, 10);
            Assert.Equal(180.0, game.TimeArgs.Value.DurationSec, 10);
            Assert.True(game.ScoreArgs!.Value.HasScore);
            Assert.Equal(0.5, game.ScoreArgs.Value.Running01, 10);
            Assert.Equal(0.75, game.ScoreArgs.Value.Total01, 10);
            Assert.Equal(2, game.ScoreArgs.Value.Errors);
            Assert.Equal(1.5, game.LastSpeed!.Value, 10);
            Assert.Contains("SetPlaying False", game.Calls);
            Assert.Contains("SetPaused True", game.Calls);
        }

        [Fact]
        public void ShowChrome_NotPaused_PlayingTruePausedFalse()
        {
            var game = new StubAttemptView();
            HudTexts.ShowChrome(game, 0, 0, null, hasScore: false, paused: false, speed: 1.0);
            Assert.Contains("SetPlaying True", game.Calls);
            Assert.Contains("SetPaused False", game.Calls);
        }

        [Fact]
        public void ShowChrome_NoScore_ZerosAndHasScoreFalse()
        {
            var game = new StubAttemptView();
            HudTexts.ShowChrome(game, 0, 0, null, hasScore: false, paused: false, speed: 1.0);
            Assert.False(game.ScoreArgs!.Value.HasScore);
            Assert.Equal(0, game.ScoreArgs.Value.Running01, 10);
            Assert.Equal(0, game.ScoreArgs.Value.Total01, 10);
            Assert.Equal(0, game.ScoreArgs.Value.Errors);
        }

        [Fact]
        public void ShowChrome_Zoom_RoundsToTenths()
        {
            // Math.Round до одной десятой: середина 1,25 — к чётной (1,2), выше середины 1,26 — 1,3
            var half = new StubAttemptView { ZoomValueValue = 1.25 };
            HudTexts.ShowChrome(half, 0, 0, null, false, false, 1.0);
            Assert.Equal(1.2, half.LastZoom!.Value, 10);

            var up = new StubAttemptView { ZoomValueValue = 1.26 };
            HudTexts.ShowChrome(up, 0, 0, null, false, false, 1.0);
            Assert.Equal(1.3, up.LastZoom!.Value, 10);

            var exact = new StubAttemptView { ZoomValueValue = 1.8 };
            HudTexts.ShowChrome(exact, 0, 0, null, false, false, 1.0);
            Assert.Equal(1.8, exact.LastZoom!.Value, 10);
        }

        [Fact]
        public void LegLine_NoSensorOrNotSeen_Null()
        {
            var cal = new BodyCalibration();
            Assert.Null(HudTexts.LegLine(Inv, sensorOff: true, seen: true, cal));
            Assert.Null(HudTexts.LegLine(Inv, sensorOff: false, seen: false, cal));
        }

        [Fact]
        public void LegLine_NoCalibrationStart_Null()
        {
            Assert.Null(HudTexts.LegLine(Inv, sensorOff: false, seen: true, new BodyCalibration()));
        }

        [Fact]
        public void LegLine_Calibrating_WindowClamped()
        {
            Assert.Equal("нога: калибрую 2 с", HudTexts.LegLine(Inv, false, true, Calibration(2)));
            Assert.Equal("нога: калибрую 5 с", HudTexts.LegLine(Inv, false, true, Calibration(100)));
        }

        [Fact]
        public void LegLine_Calibrated_LegReady()
        {
            var cal = Calibration(10);
            var lengths = new Dictionary<string, LimbLengths>
            {
                ["LegLeft"] = new LimbLengths(0.50, 0.45),
                ["LegRight"] = new LimbLengths(0.50, 0.45),
            };
            Assert.NotNull(cal.Collect(lengths, 2, DateTime.UtcNow)); // окно закрылось — фиксация
            Assert.Equal("нога: 0.95 м, готово", HudTexts.LegLine(Inv, false, true, cal));
        }
    }
}
