// RecordCardSpeedTests.cs (T111f8sl23): безоконная проверка смены скорости карточки записи
// (RecordCardSpeed, вынесен из RecordCardFeature.OnSpeedChanged): ограничение диапазона,
// округление, носители и оба вида, резервные часы, часы хвоста музыки на паузе, пересчёт
// интервалов позы остановки и звук скорости.

using System;
using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardSpeedTests
    {
        [Fact]
        public void OnSpeedChanged_ClampsLowTo02()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.SpeedSliderValue.Value = 0.05;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return (Factor: host.SpeedFactorValue, Text: host.SpeedValueBlock.Text, ViewSpeed: view.Speed, GameSpeed: game.Speed);
            });
            Assert.Equal(0.2, r.Factor);
            Assert.Equal("x0.2", r.Text);
            Assert.Equal(0.2, r.ViewSpeed);
            Assert.Equal(0.2, r.GameSpeed);
        }

        [Fact]
        public void OnSpeedChanged_ClampsHighTo20()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.SpeedSliderValue.Value = 5.0;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return (Factor: host.SpeedFactorValue, Text: host.SpeedValueBlock.Text);
            });
            Assert.Equal(2.0, r.Factor);
            Assert.Equal("x2.0", r.Text);
        }

        [Fact]
        public void OnSpeedChanged_RoundsToTenth()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.SpeedSliderValue.Value = 1.234;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return (Factor: host.SpeedFactorValue, Text: host.SpeedValueBlock.Text);
            });
            Assert.Equal(1.2, r.Factor);
            Assert.Equal("x1.2", r.Text);
        }

        [Fact]
        public void OnSpeedChanged_AppliesToBothViews()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.MediaOkValue = true;
                host.Media2OkValue = true;
                host.ViewCountValue = 2;
                host.SpeedSliderValue.Value = 1.5;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return (Media: host.MediaValue.SpeedRatio, Media2: host.Media2Value.SpeedRatio, ViewSpeed: view.Speed, GameSpeed: game.Speed);
            });
            Assert.Equal(1.5, r.Media);
            Assert.Equal(1.5, r.Media2);
            Assert.Equal(1.5, r.ViewSpeed);
            Assert.Equal(1.5, r.GameSpeed);
        }

        [Fact]
        public void OnSpeedChanged_SetsFallbackRateAndGuardLine()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                host.SpeedSliderValue.Value = 1.3;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return (FallbackLog: host.Fallback.Log, Guard: host.RestartClockGuardUtcValue);
            });
            Assert.Equal(new[] { "SetRate 1.3" }, r.FallbackLog);
            Assert.Equal(DateTime.MinValue, r.Guard);
        }

        [Fact]
        public void OnSpeedChanged_MusicTailRateFollowsCarrier()
        {
            var playing = InSta((host, view, game, attempt, media) =>
            {
                host.MusicEndedValue = true;
                host.SpeedSliderValue.Value = 1.4;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return host.MusicTail.Log.Last();
            });
            Assert.Equal("SetRate 1.4", playing);
            var halted = InSta((host, view, game, attempt, media) =>
            {
                host.MusicEndedValue = true;
                attempt.PausedState = true;
                host.SpeedSliderValue.Value = 1.4;
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return host.MusicTail.Log.Last();
            });
            Assert.Equal("SetRate 0.0", halted);
        }

        [Fact]
        public void OnSpeedChanged_RecomputesIntervalsAndAppliesSound()
        {
            var r = InSta((host, view, game, attempt, media) =>
            {
                new RecordCardSpeed(host, view, game, () => attempt, () => media).OnSpeedChanged();
                return (AttemptLog: attempt.Log, MediaLog: media.Log);
            });
            Assert.Contains("RecomputeStopPoseIntervals", r.AttemptLog);
            Assert.Contains("ApplySpeedSound", r.MediaLog);
        }
    }
}
