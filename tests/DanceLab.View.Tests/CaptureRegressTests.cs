using System;
using System.Collections.Generic;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Чистые расчёты ожиданий регрессии --regress capture (T111c, specs/player/trial-replay.md,
    /// разделы «Ожидания по записи владельца „movements"» и «Спокойный курсор по записи владельца
    /// „pointing"»): подсчёт событий в интервале секунд записи и метрики курсора по буферу точек.
    /// Окно не запускается: проверяется только математика MainWindow.CaptureRegression.
    /// </summary>
    public class CaptureRegressTests
    {
        private static List<MainWindow.CaptureCursorSample> MakeSamples(
            int count, double startSec, double stepSec, double azDeg, double x0, double dx)
        {
            var list = new List<MainWindow.CaptureCursorSample>();
            for (var i = 0; i < count; i++)
            {
                list.Add(new MainWindow.CaptureCursorSample(startSec + (i * stepSec), azDeg, 0.0, x0 + (i * dx), 100.0));
            }

            return list;
        }

        [Fact]
        public void CountEvents_SplitsNodIntervals()
        {
            // границы интервала входят; 26,2 и 26,25 лежат вне окна кивков 26,3-47,0
            var nods = new List<double> { 0.5, 26.2, 26.25, 26.3, 27.5, 46.99, 47.0 };
            Assert.Equal(4, MainWindow.CaptureRegression.CountEvents(nods, 26.3, 47.0));
            Assert.Equal(2, MainWindow.CaptureRegression.CountEvents(nods, 0.0, 26.2));
            Assert.Equal(0, MainWindow.CaptureRegression.CountEvents(nods, 100.0, 110.0));
            Assert.Equal(0, MainWindow.CaptureRegression.CountEvents(new List<double>(), 0.0, 100.0));
        }

        [Fact]
        public void CountEvents_NodsTailInterval()
        {
            // пятое ожидание «movements» (T111c3): кивков в 47,0–100,0 с ни одного;
            // 57,27 и 79,34 — кивки в окне (протокол T110m), 3,0 и 46,9 — вне окна
            var nodsInWindow = new List<double> { 57.27, 79.34 };
            Assert.Equal(2, MainWindow.CaptureRegression.CountEvents(nodsInWindow, 47.0, 100.0));
            Assert.Equal(0, MainWindow.CaptureRegression.CountEvents(
                new List<double> { 3.0, 46.9 }, 47.0, 100.0));
        }

        [Fact]
        public void EmptyBuffer_GivesZeroMetrics()
        {
            var metrics = MainWindow.CaptureRegression.ComputeCursorMetrics(new List<MainWindow.CaptureCursorSample>());
            Assert.Equal(0, metrics.CalmCount);
            Assert.Equal(0, metrics.MoveCount);
            Assert.Equal(0, metrics.StepCount);
            Assert.Equal(0.0, metrics.ShareStepsOverPx, 10);
            Assert.Equal(0.0, metrics.StepP99Px, 10);
            Assert.Equal(0.0, metrics.SpreadP90Deg, 10);
            Assert.Equal(0.0, metrics.LagP90Deg, 10);
        }

        [Fact]
        public void CalmFramesWithoutNoise_GiveZeroShare()
        {
            // постоянное направление (скорость центрированного среднего 0), шаг курсора 3 пикселя
            var samples = MakeSamples(61, 0.0, 0.05, 10.0, 100.0, 3.0);
            var metrics = MainWindow.CaptureRegression.ComputeCursorMetrics(samples);
            Assert.Equal(61, metrics.CalmCount);
            Assert.Equal(0, metrics.MoveCount);
            Assert.Equal(60, metrics.StepCount);
            Assert.Equal(0.0, metrics.ShareStepsOverPx, 10); // шагов больше 10 пикселей нет
            Assert.Equal(3.0, metrics.StepP99Px, 6);
            Assert.Equal(0.0, metrics.SpreadP90Deg, 10);
        }

        [Fact]
        public void Step12Px_GivesShareOne()
        {
            // тот же спокойный курсор, но шаг 12 пикселей: каждый шаг больше порога
            var samples = MakeSamples(61, 0.0, 0.05, 10.0, 100.0, 12.0);
            var metrics = MainWindow.CaptureRegression.ComputeCursorMetrics(samples);
            Assert.Equal(60, metrics.StepCount);
            Assert.Equal(1.0, metrics.ShareStepsOverPx, 10);
            Assert.Equal(12.0, metrics.StepP99Px, 6);
        }

        [Fact]
        public void Jump30Deg_CountsAsMovementNotCalm()
        {
            // 0,6 с направление 10 градусов, потом разом 40: кадр после скачка — движение
            var samples = MakeSamples(13, 0.0, 0.05, 10.0, 100.0, 1.0);
            samples.AddRange(MakeSamples(12, 0.65, 0.05, 40.0, 112.0, 1.0));
            var speeds = MainWindow.CaptureRegression.MeanSpeedsDegPerSec(samples);
            Assert.True(speeds[13] > MainWindow.CaptureRegression.MoveSpeedDegPerSec,
                "кадр сразу после скачка 30 градусов должен быть движением, скорость=" + speeds[13]);
            Assert.True(speeds[0] < MainWindow.CaptureRegression.CalmSpeedDegPerSec,
                "кадр вдали от скачка должен быть спокойным, скорость=" + speeds[0]);
            Assert.True(speeds[24] < MainWindow.CaptureRegression.CalmSpeedDegPerSec,
                "кадр спустя полсекунды после скачка снова спокойный, скорость=" + speeds[24]);
            // кадры в пределах окна среднего от скачка — переходные: ни спокойные, ни движение
            Assert.True(double.IsNaN(speeds[5]) || speeds[5] < MainWindow.CaptureRegression.MoveSpeedDegPerSec,
                "кадр перед скачком не становится кадром движения, скорость=" + speeds[5]);

            var metrics = MainWindow.CaptureRegression.ComputeCursorMetrics(samples);
            Assert.True(metrics.MoveCount >= 1, "движений должен быть хотя бы один");
            Assert.True(metrics.CalmCount < samples.Count, "не все кадры могут быть спокойными");
        }

        [Fact]
        public void Percentile_InterpolatesLinearly()
        {
            var values = new List<double>();
            for (var i = 1; i <= 100; i++)
            {
                values.Add(i);
            }

            Assert.Equal(1.0, MainWindow.CaptureRegression.Percentile(values, 0.0), 10);
            Assert.Equal(100.0, MainWindow.CaptureRegression.Percentile(values, 1.0), 10);
            Assert.Equal(90.1, MainWindow.CaptureRegression.Percentile(values, 0.90), 6);
            Assert.Equal(99.01, MainWindow.CaptureRegression.Percentile(values, 0.99), 6);
            Assert.Equal(0.0, MainWindow.CaptureRegression.Percentile(new List<double>(), 0.5), 10);
        }

        [Fact]
        public void CaptureRegress_RequiresReplayKey()
        {
            // --regress capture без --replay: ошибка разбора (консоль и код выхода 2 до окна, T111c)
            var noReplay = Options.Parse(new[] { "--regress", "capture" });
            Assert.NotNull(noReplay.ParseError);
            Assert.Contains("--replay", noReplay.ParseError, StringComparison.Ordinal);

            var withReplay = Options.Parse(new[] { "--replay", "data/captures/x/skeleton.jsonl", "--regress", "capture" });
            Assert.Null(withReplay.ParseError);
            Assert.Equal("capture", withReplay.Regress);
            Assert.Equal("data/captures/x/skeleton.jsonl", withReplay.Replay);
            Assert.False(withReplay.NoSensor); // сенсор не выключается: источник поз сама запись
        }

        [Fact]
        public void ExpectationsOf_MovementsCatalogPathSelectsMovements()
        {
            // маркер лежит в имени каталога записи, файл — skeleton.jsonl (T111c2)
            Assert.Equal(MainWindow.CaptureRegression.Expectations.Movements,
                MainWindow.CaptureRegression.ExpectationsOf(
                    "data/captures/20261219-175210_kinect_movements/skeleton.jsonl"));
        }

        [Fact]
        public void ExpectationsOf_PointingCatalogPathSelectsPointing()
        {
            Assert.Equal(MainWindow.CaptureRegression.Expectations.Pointing,
                MainWindow.CaptureRegression.ExpectationsOf(
                    "data/captures/20261219-173636_kinect_pointing/skeleton.jsonl"));
        }

        [Fact]
        public void ExpectationsOf_OtherPathGivesNone()
        {
            Assert.Equal(MainWindow.CaptureRegression.Expectations.None,
                MainWindow.CaptureRegression.ExpectationsOf(
                    "data/captures/20261219-170000_kinect_free/skeleton.jsonl"));
            Assert.Equal(MainWindow.CaptureRegression.Expectations.None,
                MainWindow.CaptureRegression.ExpectationsOf(string.Empty));
        }

        [Fact]
        public void ExpectationsOf_IsCaseInsensitive()
        {
            // регистр каталога и файла не мешает выбору (T111c2)
            Assert.Equal(MainWindow.CaptureRegression.Expectations.Movements,
                MainWindow.CaptureRegression.ExpectationsOf(
                    "Data/Captures/20261219-175210_KINECT_MOVEMENTS/Skeleton.jsonl"));
            Assert.Equal(MainWindow.CaptureRegression.Expectations.Pointing,
                MainWindow.CaptureRegression.ExpectationsOf(
                    "Data/Captures/20261219-173636_Kinect_Pointing/Skeleton.jsonl"));
        }
    }
}
