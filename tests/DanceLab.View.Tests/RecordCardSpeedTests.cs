// RecordCardSpeedTests.cs (T111f8sl23): безоконная проверка смены скорости карточки записи
// (RecordCardSpeed; с T111f12b значение приходит методом SetSpeed): ограничение диапазона,
// округление, носители и оба вида, резервные часы, часы хвоста музыки на паузе, пересчёт
// интервалов позы остановки, звук скорости и идемпотентность повтора с тем же значением.

using System;
using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardSpeedTests
    {
        [Fact]
        public void SetSpeed_ClampsLowTo02()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(0.05);
                return (Factor: host.SpeedFactorValue, Text: host.SpeedValueBlock.Text, ViewSpeed: view.Speed, GameSpeed: game.Speed);
            });
            Assert.Equal(0.2, r.Factor);
            Assert.Equal("x0.2", r.Text);
            Assert.Equal(0.2, r.ViewSpeed);
            Assert.Equal(0.2, r.GameSpeed);
        }

        [Fact]
        public void SetSpeed_ClampsHighTo20()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(5.0);
                return (Factor: host.SpeedFactorValue, Text: host.SpeedValueBlock.Text);
            });
            Assert.Equal(2.0, r.Factor);
            Assert.Equal("x2.0", r.Text);
        }

        [Fact]
        public void SetSpeed_RoundsToTenth()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.234);
                return (Factor: host.SpeedFactorValue, Text: host.SpeedValueBlock.Text);
            });
            Assert.Equal(1.2, r.Factor);
            Assert.Equal("x1.2", r.Text);
        }

        [Fact]
        public void SetSpeed_AppliesToBothViews()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.MediaOkValue = true;
                host.Media2OkValue = true;
                host.ViewCountValue = 2;
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.5);
                return (Media: host.MediaValue.SpeedValue, Media2: host.Media2Value.SpeedValue, ViewSpeed: view.Speed, GameSpeed: game.Speed); // операция Speed вида (T112s-c6a)
            });
            Assert.Equal(1.5, r.Media);
            Assert.Equal(1.5, r.Media2);
            Assert.Equal(1.5, r.ViewSpeed);
            Assert.Equal(1.5, r.GameSpeed);
        }

        [Fact]
        public void SetSpeed_SetsFallbackRateAndGuardLine()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.RestartClockGuardUtcValue = DateTime.UtcNow; // поле предустановлено: тест умеет падать (ревью, замечание 3)
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.3);
                return (FallbackLog: host.Fallback.Log, Guard: host.RestartClockGuardUtcValue, GuardLog: host.GuardLog);
            });
            Assert.Equal(new[] { "SetRate 1.3" }, r.FallbackLog);
            Assert.Equal(DateTime.MinValue, r.Guard);
            Assert.Contains("ClearRestartClockGuard", r.GuardLog); // сброс — операцией владельца (T112s-c10b)
        }

        [Fact]
        public void SetSpeed_MusicTailRateFollowsCarrier()
        {
            var playing = InSta((host, view, game, attempt, media) =>
            {
                host.MusicEndedValue = true;
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.4);
                return host.MusicTail.Log.Last();
            });
            Assert.Equal("SetRate 1.4", playing);
            var halted = InSta((host, view, game, attempt, media) =>
            {
                host.MusicEndedValue = true;
                attempt.PausedState = true;
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.4);
                return host.MusicTail.Log.Last();
            });
            Assert.Equal("SetRate 0.0", halted);
        }

        [Fact]
        public void SetSpeed_RecomputesIntervalsAndAppliesSound()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.5);
                return (AttemptLog: attempt.Log, MediaLog: media.Log);
            });
            Assert.Contains("RecomputeStopPoseIntervals", r.AttemptLog);
            Assert.Contains("ApplySpeedSound", r.MediaLog);
        }

        [Fact]
        public void SetSpeed_SecondCallWithSameValueDoesNothing()
        {
            var calls = InSta((host, view, game, attempt, media) =>
            {
                var speed = new RecordCardSpeed(host, view, game, () => attempt, () => media, host);
                speed.SetSpeed(1.5);
                speed.SetSpeed(1.5);
                return host.ShowSpeedCalls;
            });
            Assert.Equal(1, calls);
        }

        [Fact]
        public void SetSpeed_ShowsValueAndCaptionOnce()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.5);
                return (Calls: host.ShowSpeedCalls, Text: host.SpeedValueBlock.Text, Slider: host.SpeedSliderValue.Value);
            });
            Assert.Equal(1, r.Calls);
            Assert.Equal("x1.5", r.Text);
            Assert.Equal(1.5, r.Slider);
        }

        [Fact]
        public void SetSpeed_SameAsStartValueDoesNothing()
        {
            var calls = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media, host).SetSpeed(1.0);
                return host.ShowSpeedCalls;
            });
            Assert.Equal(0, calls);
        }
    }
}
