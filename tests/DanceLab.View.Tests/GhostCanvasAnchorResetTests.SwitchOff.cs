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
        /// <summary>Переключатель выключен: перерыв ничего не меняет — фигура рисуется как прежде, по реальному
        /// корню кадра (равна холсту с тем же кадром без перерыва, с эталоном не совпадает).</summary>
        [Fact]
        public void SwitchOff_BreakChangesNothing_FigureAsBefore()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.78, -0.04 + (0.4 / Leg));
            Rect? userBounds = null;
            Rect? directBounds = null;
            Rect referenceBounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                canvas.SetUser(anchor, null);
                clock.AdvanceSec(0.7);
                canvas.SetUser(returned, null);
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();

                var direct = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                direct.SetUser(returned, null);
                directBounds = direct.UserBounds();
            });

            Assert.True(userBounds.HasValue);
            Assert.True(directBounds.HasValue);
            Within(directBounds.Value, userBounds.Value, 2.0);
            var b = userBounds.Value;
            Assert.True(Math.Abs(referenceBounds.Left - b.Left) > 2, $"left: {referenceBounds.Left} vs {b.Left}");
            Assert.True(Math.Abs(referenceBounds.Top - b.Top) > 2, $"top: {referenceBounds.Top} vs {b.Top}");
            Assert.True(Math.Abs(referenceBounds.Right - b.Right) > 2, $"right: {referenceBounds.Right} vs {b.Right}");
            Assert.True(Math.Abs(referenceBounds.Bottom - b.Bottom) > 2, $"bottom: {referenceBounds.Bottom} vs {b.Bottom}");
        }
    }
}