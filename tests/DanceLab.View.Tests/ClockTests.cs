using System;
using System.Globalization;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Устройство часов (T112s-a6, D2): рабочие часы читают DateTime.UtcNow,
    /// подставные часы двигают интервал и штамп без реального ожидания.</summary>
    public class ClockTests
    {
        /// <summary>Подставные часы с фиксированным временем: показание двигает только тест.</summary>
            internal sealed class FakeClock : IClock
        {
            private DateTime utc;

            internal FakeClock(DateTime startUtc)
            {
                utc = startUtc;
            }

            public DateTime UtcNow => utc;

            internal void AdvanceSeconds(double seconds)
            {
                utc = utc.AddSeconds(seconds);
            }
        }

        [Fact]
        public void SystemClock_ReadsUtcNow()
        {
            var before = DateTime.UtcNow;
            var now = SystemClock.Instance.UtcNow;
            var after = DateTime.UtcNow;
            Assert.InRange(now.Ticks, before.Ticks, after.Ticks);
            Assert.Equal(DateTimeKind.Utc, now.Kind);
        }

        [Fact]
        public void VoicePhraseWindow_FakeClock_Interval()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var window = new VoicePhraseWindow { Clock = clock };
            window.Set("да"); // момент фразы берётся из подставных часов
            Assert.Equal("да", window.Current);
            clock.AdvanceSeconds(VoiceController.PhraseShowSec); // ровно на границе окна показа
            Assert.Equal("да", window.Current);
            clock.AdvanceSeconds(0.1); // окно показа прошло: пусто
            Assert.Equal(string.Empty, window.Current);
        }

        [Fact]
        public void LocalStamp_FromUtc_MatchesLocalTimeAndFormat()
        {
            var utc = new DateTime(2027, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            Assert.Equal(utc.ToLocalTime(), LocalStamp.FromUtc(utc));
            Assert.Equal(
                utc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                LocalStamp.Text(utc, "yyyy-MM-dd HH:mm:ss"));
        }

        [Fact]
        public void SceneParamsCalc_Demo_FakeClock_Stamp()
        {
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            var scene = SceneParamsCalc.Demo(clock); // штампы демо-сцены от подставных часов (D2, T112s-a8)
            Assert.Equal(clock.UtcNow, scene.CalibratedUtc);
            Assert.Equal(clock.UtcNow, scene.CheckedUtc);
        }

        /// <summary>Часы носителя под тестом: TotalSeconds задаёт сам тест (T112s-b6-a).</summary>
        internal sealed class FakeMusicClock : IMusicClock
        {
            public double Seconds { get; set; }

            public double Rate { get; private set; } = 1.0;

            public double TotalSeconds => Seconds;

            public void SetRate(double rate) { Rate = rate; }

            public void Restart() { Seconds = 0; }
        }

        [Fact]
        public void CarrierState_MusicTailClock_Injected()
        {
            var clock = new FakeMusicClock { Seconds = 3.25 };
            var carrier = new CarrierState(clock);
            Assert.Same(clock, carrier.MusicTailClock); // состояние отдаёт именно переданные часы
            Assert.Equal(3.25, carrier.MusicTailClock.TotalSeconds);
            carrier.MusicTailClock.SetRate(0.5);
            Assert.Equal(0.5, ((FakeMusicClock)carrier.MusicTailClock).Rate);
        }

        [Fact]
        public void CarrierState_MusicTailClock_DefaultWithoutParameter()
        {
            var carrier = new CarrierState(); // прежнее построение без аргументов
            Assert.IsAssignableFrom<StopwatchLike>(carrier.MusicTailClock); // часы по умолчанию
            carrier.MusicTailClock.SetRate(0); // члены интерфейса работают на умолчании
            var frozen = carrier.MusicTailClock.TotalSeconds;
            Assert.Equal(frozen, carrier.MusicTailClock.TotalSeconds); // при нулевом коэффициенте показание стабильно
            carrier.MusicTailClock.Restart();
            Assert.Equal(0, carrier.MusicTailClock.TotalSeconds);
        }

        [Fact]
        public void RestartState_FallbackClock_Injected()
        {
            var clock = new FakeMusicClock { Seconds = 2.5 };
            var restart = new RestartState(clock);
            Assert.Same(clock, restart.FallbackClock); // состояние отдаёт именно переданные часы
            Assert.Equal(2.5, restart.FallbackClock.TotalSeconds);
        }

        [Fact]
        public void RestartState_FallbackClock_DefaultWithoutParameter()
        {
            var restart = new RestartState(); // прежнее построение без аргументов
            Assert.IsAssignableFrom<StopwatchLike>(restart.FallbackClock); // часы по умолчанию
            restart.FallbackClock.SetRate(0);
            var frozen = restart.FallbackClock.TotalSeconds;
            Assert.Equal(frozen, restart.FallbackClock.TotalSeconds); // при нулевом коэффициенте показание стабильно
            restart.FallbackClock.Restart();
            Assert.Equal(0, restart.FallbackClock.TotalSeconds);
        }
    }
}
