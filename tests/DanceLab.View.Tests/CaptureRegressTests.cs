using System;
using System.Collections.Generic;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Чистые расчёты ожиданий регрессии --regress capture (T111c, specs/player/trial-replay.md,
    /// разделы «Ожидания по записи владельца „movements"» и «Спокойный курсор по записи владельца
    /// „pointing"»): подсчёт событий в интервале секунд записи (T110y3i: метрики курсора
    /// считает честный CursorMetrics, проверки старого расчёта удалены).
    /// Окно не запускается: проверяется только математика CaptureMath.
    /// </summary>
    public class CaptureRegressTests
    {
        [Fact]
        public void CountEvents_SplitsNodIntervals()
        {
            // границы интервала входят; 26,2 и 26,25 лежат вне окна кивков 26,3-47,0
            var nods = new List<double> { 0.5, 26.2, 26.25, 26.3, 27.5, 46.99, 47.0 };
            Assert.Equal(4, CaptureMath.CountEvents(nods, 26.3, 47.0));
            Assert.Equal(2, CaptureMath.CountEvents(nods, 0.0, 26.2));
            Assert.Equal(0, CaptureMath.CountEvents(nods, 100.0, 110.0));
            Assert.Equal(0, CaptureMath.CountEvents(new List<double>(), 0.0, 100.0));
        }

        [Fact]
        public void CountEvents_NodsTailInterval()
        {
            // пятое ожидание «movements» (T111c3): кивков в 47,0–100,0 с ни одного;
            // 57,27 и 79,34 — кивки в окне (протокол T110m), 3,0 и 46,9 — вне окна
            var nodsInWindow = new List<double> { 57.27, 79.34 };
            Assert.Equal(2, CaptureMath.CountEvents(nodsInWindow, 47.0, 100.0));
            Assert.Equal(0, CaptureMath.CountEvents(
                new List<double> { 3.0, 46.9 }, 47.0, 100.0));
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
            Assert.Equal(CaptureMath.Expectations.Movements,
                CaptureMath.ExpectationsOf(
                    "data/captures/20261219-175210_kinect_movements/skeleton.jsonl"));
        }

        [Fact]
        public void ExpectationsOf_PointingCatalogPathSelectsPointing()
        {
            Assert.Equal(CaptureMath.Expectations.Pointing,
                CaptureMath.ExpectationsOf(
                    "data/captures/20261219-173636_kinect_pointing/skeleton.jsonl"));
        }

        [Fact]
        public void ExpectationsOf_OtherPathGivesNone()
        {
            Assert.Equal(CaptureMath.Expectations.None,
                CaptureMath.ExpectationsOf(
                    "data/captures/20261219-170000_kinect_free/skeleton.jsonl"));
            Assert.Equal(CaptureMath.Expectations.None,
                CaptureMath.ExpectationsOf(string.Empty));
        }

        [Fact]
        public void ExpectationsOf_IsCaseInsensitive()
        {
            // регистр каталога и файла не мешает выбору (T111c2)
            Assert.Equal(CaptureMath.Expectations.Movements,
                CaptureMath.ExpectationsOf(
                    "Data/Captures/20261219-175210_KINECT_MOVEMENTS/Skeleton.jsonl"));
            Assert.Equal(CaptureMath.Expectations.Pointing,
                CaptureMath.ExpectationsOf(
                    "Data/Captures/20261219-173636_Kinect_Pointing/Skeleton.jsonl"));
        }
    }
}
