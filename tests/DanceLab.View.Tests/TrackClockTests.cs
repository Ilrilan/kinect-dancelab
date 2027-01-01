using System;
using System.Collections.Generic;
using System.Threading;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка часов трека (T111f8st3) на заглушке ITrackClockHost: часы берут
    /// позицию носителя, пока он открыт, иначе резервные часы, ноль в ожидании начальной позы,
    /// последнее видео при смене ракурса и конец музыки с резервным ходом; защита часов после
    /// «Сначала» возвращает скачок на линию и молчит после простоя; диагностика рестарта
    /// пишет строку с номером, именем и добавкой по смене состояния (T112x): повтор
    /// подряд не пишется, обращение к закрытому каналу очищает память; шаг сцены нулевой
    /// до первого тика и ограничен сверху десятой секунды.
    /// </summary>
    public class TrackClockTests
    {
        /// <summary>Заглушка поверхности окна: поля вместо носителей и состояния рестарта.</summary>
        private sealed class StubHost : ITrackClockHost
        {
            public bool StartGate { get; set; }
            public bool MediaOk { get; set; }
            public bool VideoOk { get; set; }
            public StopwatchLike FallbackClock { get; } = new StopwatchLike();
            public bool SwitchingCamera { get; set; }
            public bool MusicEnded { get; set; }
            public double MusicEndSeconds { get; set; }
            public StopwatchLike MusicTailClock { get; } = new StopwatchLike();
            public TimeSpan MediaPosition { get; set; }
            public double LastVideoSeconds { get; set; }
            public DateTime RestartClockGuardUtc { get; set; }
            public DateTime RestartClockStartUtc { get; set; } = DateTime.MinValue;
            public double SpeedFactor { get; set; } = 1.0;
            public int RestartClockFixes { get; set; }
            public bool RestartDiagActive { get; set; }
            public List<string> RestartDiagLines { get; } = new List<string>();
            public int RestartDiagRun { get; set; }
            public System.Diagnostics.Stopwatch RestartDiagClock { get; } = new System.Diagnostics.Stopwatch();
        }

        [Fact]
        public void ClockSecondsUsesCarrierPositionWhileOpen()
        {
            var host = new StubHost { MediaOk = true, MediaPosition = TimeSpan.FromSeconds(7.3) };
            var clock = new TrackClock(host);
            Assert.Equal(7.3, clock.ClockSeconds());
            Assert.Equal(7.3, host.LastVideoSeconds); // позиция запоминается для смены ракурса (S19)
        }

        [Fact]
        public void SceneDt_FakeClock_FirstZeroThenClampedToTenth()
        {
            var fake = new ClockTests.FakeClock(new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc));
            var track = new TrackClock(new StubHost()) { Clock = fake };
            Assert.Equal(0.0, track.SceneDt()); // первый тик: прошлого показания нет
            fake.AdvanceSeconds(1.0);
            Assert.Equal(0.1, track.SceneDt()); // секунда между тиками не нужна: зажим 0.1 (T109t3)
        }

        [Fact]
        public void ClockSecondsFallsBackToReserveClockWhenCarrierClosed()
        {
            var host = new StubHost { MediaOk = false, MediaPosition = TimeSpan.FromSeconds(9.0) };
            host.FallbackClock.SetRate(0); // резервные часы заморожены
            var reserve = host.FallbackClock.TotalSeconds;
            var clock = new TrackClock(host);
            Assert.Equal(reserve, clock.ClockSeconds()); // значение резервных часов
            Assert.Equal(0.0, host.LastVideoSeconds); // позицию носителя часы не трогают
        }

        [Fact]
        public void ClockSecondsStandsAtZeroOnStartGateHoldsOnCameraSwitchAndAfterMusicEnd()
        {
            var host = new StubHost { MediaOk = true, MediaPosition = TimeSpan.FromSeconds(4.0), StartGate = true };
            var clock = new TrackClock(host);
            Assert.Equal(0.0, clock.ClockSeconds()); // ожидание начальной позы (S104): часы на нуле

            host.StartGate = false;
            host.SwitchingCamera = true; // перезагрузка носителя (S19): позиция держится
            host.LastVideoSeconds = 5.0;
            Assert.Equal(5.0, clock.ClockSeconds());

            host.SwitchingCamera = false;
            host.MusicEnded = true; // конец файла музыки (S4): конец плюс резервный ход
            host.MusicEndSeconds = 30.0;
            host.MusicTailClock.SetRate(0);
            var tail = host.MusicTailClock.TotalSeconds;
            Assert.Equal(30.0 + tail, clock.ClockSeconds());
        }

        [Fact]
        public void GuardRestartClockPullsJumpedClockBackToLine()
        {
            var host = new StubHost { MediaOk = true, RestartDiagActive = true };
            host.RestartClockGuardUtc = DateTime.UtcNow.AddSeconds(-0.2); // «Сначала» только что
            var clock = new TrackClock(host);

            host.MediaPosition = TimeSpan.FromSeconds(0.5);
            clock.GuardRestartClock(); // первый ход часов: момент запоминается, молчание
            Assert.NotEqual(DateTime.MinValue, host.RestartClockStartUtc);

            host.RestartClockStartUtc = DateTime.UtcNow.AddSeconds(-1.0); // часы пошли секунду назад
            host.MediaPosition = TimeSpan.FromSeconds(3.0); // скачок переоткрытия (T106h)
            clock.GuardRestartClock();
            Assert.Equal(1.0, host.MediaPosition.TotalSeconds, 2); // на линию «время × ступень»
            Assert.Equal(1, host.RestartClockFixes);
            var line = Assert.Single(host.RestartDiagLines);
            Assert.StartsWith("диаг R#", line);
            Assert.Contains("защита-часов", line);
        }

        [Fact]
        public void GuardRestartClockIgnoresClockAfterIdleBeyondTwoSeconds()
        {
            var host = new StubHost { MediaOk = true };
            host.RestartClockGuardUtc = DateTime.UtcNow.AddSeconds(-5.0); // простой больше окна 2 с
            host.RestartClockStartUtc = DateTime.UtcNow.AddSeconds(-1.0);
            host.MediaPosition = TimeSpan.FromSeconds(3.0);
            var clock = new TrackClock(host);
            clock.GuardRestartClock();
            Assert.Equal(3.0, host.MediaPosition.TotalSeconds); // позицию не трогает
            Assert.Equal(0, host.RestartClockFixes);
            Assert.Empty(host.RestartDiagLines);
        }

        [Fact]
        public void RestartDiagWritesLineWithNameAndExtra()
        {
            var host = new StubHost();
            var clock = new TrackClock(host);
            clock.RestartDiag("тест", "доп"); // диагностика неактивна: строк нет
            Assert.Empty(host.RestartDiagLines);

            host.RestartDiagActive = true;
            host.RestartDiagRun = 3;
            host.RestartDiagClock.Start();
            clock.RestartDiag("музыка-открыта", "clock=0.500");
            var line = Assert.Single(host.RestartDiagLines);
            Assert.StartsWith("диаг R#3", line); // номер рестарта с нуля
            Assert.Contains("музыка-открыта", line);
            Assert.Contains("clock=0.500", line);
        }

        [Fact]
        public void RestartDiag_SameStateManyTicksWritesOnce() // С1
        {
            var host = new StubHost { RestartDiagActive = true, RestartDiagRun = 2 };
            host.RestartDiagClock.Start(); // часы идут: dt каждого тика свой, в сравнении не участвует
            var clock = new TrackClock(host);
            clock.RestartDiag("тик-пауза-второго", "");
            Thread.Sleep(20);
            clock.RestartDiag("тик-пауза-второго", ""); // тот же номер, имя и дополнение
            Assert.Contains("тик-пауза-второго", Assert.Single(host.RestartDiagLines)); // пишется один раз
        }

        [Fact]
        public void RestartDiag_StateChangeWritesEachNewName() // С2
        {
            var host = new StubHost { RestartDiagActive = true };
            var clock = new TrackClock(host);
            clock.RestartDiag("тик-пауза-второго", "");
            clock.RestartDiag("тик-пуск-второго", "");
            clock.RestartDiag("тик-поправка", "");
            Assert.Equal(3, host.RestartDiagLines.Count); // каждая смена даёт одну строку
            Assert.Contains("тик-пуск-второго", host.RestartDiagLines[1]);
        }

        [Fact]
        public void RestartDiag_ClosedChannelClearsMemoryAndReopenWritesAgain() // С3
        {
            var host = new StubHost { RestartDiagActive = true };
            var clock = new TrackClock(host);
            clock.RestartDiag("тик-пауза-второго", "");
            host.RestartDiagActive = false; // канал закрылся
            clock.RestartDiag("тик-пауза-второго", "");
            Assert.Single(host.RestartDiagLines); // закрытый канал: строка не пишется
            host.RestartDiagActive = true;
            clock.RestartDiag("тик-пауза-второго", ""); // номер, имя и дополнение как у прошлой строки
            Assert.Contains("тик-пауза-второго", host.RestartDiagLines[1]); // память очищена: пишется снова
        }

        [Fact]
        public void RestartDiag_NewRestartNumberWritesWithSameNameAndExtra() // С4
        {
            var host = new StubHost { RestartDiagActive = true, RestartDiagRun = 2 };
            var clock = new TrackClock(host);
            clock.RestartDiag("тик-пауза-второго", "пауза=0.3");
            host.RestartDiagRun = 3; // номер рестарта вырос, имя и дополнение те же
            clock.RestartDiag("тик-пауза-второго", "пауза=0.3");
            Assert.StartsWith("диаг R#3", host.RestartDiagLines[1]); // строка с новым номером пишется
        }

        [Fact]
        public void RestartDiag_EventLineDifferentFromPreviousWrites() // С5
        {
            var host = new StubHost { RestartDiagActive = true };
            var clock = new TrackClock(host);
            clock.RestartDiag("музыка-открыта", "clock=0.500");
            clock.RestartDiag("рестарт-попытки", ""); // писатель события: строка отлична от предыдущей
            Assert.Contains("рестарт-попытки", host.RestartDiagLines[1]); // пишется как раньше
        }

        [Fact]
        public void RestartDiag_AlternatingStatesWriteEveryTime() // С6
        {
            var host = new StubHost { RestartDiagActive = true };
            var clock = new TrackClock(host);
            clock.RestartDiag("тик-пауза-второго", "");
            clock.RestartDiag("тик-пуск-второго", "");
            clock.RestartDiag("тик-пауза-второго", "");
            clock.RestartDiag("тик-пуск-второго", "");
            Assert.Equal(4, host.RestartDiagLines.Count); // чередование повтором не считается
        }

        [Fact]
        public void RestartDiag_ClosedFromStartWritesOnFirstOpenCall() // С7
        {
            var host = new StubHost(); // канал закрыт с начала запуска
            var clock = new TrackClock(host);
            clock.RestartDiag("музыка-открыта", "");
            Assert.Empty(host.RestartDiagLines); // обращений при активном канале не было: строк нет
            host.RestartDiagActive = true;
            clock.RestartDiag("музыка-открыта", "");
            Assert.Contains("музыка-открыта", Assert.Single(host.RestartDiagLines)); // первое открытое пишет строку
        }

        [Fact]
        public void SceneDtZeroBeforeFirstTickAndCappedAtTenth()
        {
            var clock = new TrackClock(new StubHost());
            Assert.Equal(0.0, clock.SceneDt()); // до первого тика часов нет (T109t3)
            var dt = clock.SceneDt(); // сразу второй тик: маленький неотрицательный шаг
            Assert.InRange(dt, 0.0, 0.1);
            Thread.Sleep(150); // простой больше предела: шаг сверху ограничен 0.1 с
            Assert.Equal(0.1, clock.SceneDt());
        }
    }
}
