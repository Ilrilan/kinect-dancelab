// T111f8t: держатель состояния хода PlayState (вынесен из Features/AttemptFeature.cs,
// задача T111f8): значения по умолчанию всех двенадцати свойств (false, 0, null),
// запись и чтение каждого свойства, два экземпляра не влияют друг на друга. Без окна.

using System;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Держатель состояния хода PlayState (T111f8t): дефолты, запись/чтение,
    /// независимость экземпляров.</summary>
    public class PlayStateTests
    {
        /// <summary>Дефолты как у прежних полей фичи: false, 0, null.</summary>
        [Fact]
        public void Defaults_AreFalseZeroNull()
        {
            var s = new PlayState();
            Assert.False(s.Paused);
            Assert.False(s.PreviewMode);
            Assert.False(s.ResumeCountdown);
            Assert.False(s.StopPoseRollback);
            Assert.False(s.StartGate);
            Assert.Equal(0, s.CountdownRemaining);
            Assert.False(s.FinalShown);
            Assert.False(s.PauseMenuOpen);
            Assert.Equal(0.0, s.FinalDurationSec);
            Assert.Null(s.LastUserSeen);
            Assert.Equal(0.0, s.LivePose01);
            Assert.False(s.LivePoseValid);
        }

        /// <summary>Запись и чтение каждого свойства в обе стороны.</summary>
        [Fact]
        public void WriteRead_RoundTripsEachProperty()
        {
            var stamp = new DateTime(2026, 12, 22, 7, 0, 0, DateTimeKind.Utc);
            var s = new PlayState
            {
                Paused = true,
                PreviewMode = true,
                ResumeCountdown = true,
                StopPoseRollback = true,
                StartGate = true,
                CountdownRemaining = 3,
                FinalShown = true,
                PauseMenuOpen = true,
                FinalDurationSec = 125.5,
                LastUserSeen = stamp,
                LivePose01 = 0.75,
                LivePoseValid = true,
            };
            Assert.True(s.Paused);
            Assert.True(s.PreviewMode);
            Assert.True(s.ResumeCountdown);
            Assert.True(s.StopPoseRollback);
            Assert.True(s.StartGate);
            Assert.Equal(3, s.CountdownRemaining);
            Assert.True(s.FinalShown);
            Assert.True(s.PauseMenuOpen);
            Assert.Equal(125.5, s.FinalDurationSec);
            Assert.Equal(stamp, s.LastUserSeen);
            Assert.Equal(0.75, s.LivePose01);
            Assert.True(s.LivePoseValid);
            s.Paused = false;
            s.CountdownRemaining = 0;
            Assert.False(s.Paused);
            Assert.Equal(0, s.CountdownRemaining);
        }

        /// <summary>Два экземпляра не влияют друг на друга.</summary>
        [Fact]
        public void TwoInstances_AreIndependent()
        {
            var a = new PlayState();
            var b = new PlayState();
            a.Paused = true;
            a.CountdownRemaining = 5;
            a.LastUserSeen = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            Assert.False(b.Paused);
            Assert.Equal(0, b.CountdownRemaining);
            Assert.Null(b.LastUserSeen);
            b.FinalDurationSec = 10.0;
            b.LivePoseValid = true;
            Assert.Equal(0.0, a.FinalDurationSec);
            Assert.False(a.LivePoseValid);
        }
    }
}
