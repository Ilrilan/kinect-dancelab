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
        /// <summary>Чередование: null, кадр, null (0,2 с), кадр в другом месте — с последнего непустого кадра
        /// прошло 0,4 с (короче 0,5), якорь прежний, фигура со сдвигом от эталона (0; +0,4 м).</summary>
        [Fact]
        public void Alternation_NullThenFrameThenNull_GapCountedFromLastNonNull()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.78, -0.04 + (0.4 / Leg));
            Rect? userBounds = null;
            Rect? directBounds = null;
            CanonicalFrame? anchorSeen = null;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                canvas.SetUser(null, null);   // пустой кадр до первого непустого
                canvas.SetUser(anchor, null); // первый непустой кадр — якорь
                clock.AdvanceSec(0.2);
                canvas.SetUser(null, null);   // пропадание 0,2 с: якорь и отсчёт не трогает
                clock.AdvanceSec(0.2);        // суммарно 0,4 с от последнего непустого кадра
                canvas.SetUser(returned, null);
                anchorSeen = canvas.UserAnchor;
                userBounds = canvas.UserBounds();

                var direct = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                direct.SetUser(ReRoot(reference, 0.0, 0.4 / Leg), null);
                directBounds = direct.UserBounds();
            });

            Assert.Same(anchor, anchorSeen);
            Assert.True(userBounds.HasValue);
            Assert.True(directBounds.HasValue);
            Within(directBounds.Value, userBounds.Value, 2.0);
        }
    }
}