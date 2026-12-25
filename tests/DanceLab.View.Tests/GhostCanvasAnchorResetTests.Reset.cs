using System;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    public partial class GhostCanvasAnchorResetTests
    {
        /// <summary>После ResetFrame якорь ставится заново следующим кадром независимо от времени (5 с назад).</summary>
        [Fact]
        public void ResetFrame_NewAnchor_RegardlessOfTime()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.28, 0.10);
            Rect? userBounds = null;
            Rect referenceBounds = Rect.Empty;
            CanonicalFrame? anchorSeen = null;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                canvas.SetUser(anchor, null);
                clock.AdvanceSec(5.0);
                canvas.ResetFrame(); // сброс обнуляет и отсчёт времени перерыва
                canvas.SetUser(returned, null);
                anchorSeen = canvas.UserAnchor;
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();
            });

            Assert.Same(returned, anchorSeen);
            Assert.True(userBounds.HasValue);
            Within(referenceBounds, userBounds.Value, 2.0);
        }
    }
}