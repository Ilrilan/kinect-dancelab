using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.PointingRayHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Запас кончика луча PointingRay.Tip (S127): цепочка HandTip → Hand → Wrist.</summary>
    public class PointingRayTipTests
    {
        [Fact]
        public void Tip_FallbackChain_HandTipThenHandThenWrist()
        {
            var handTip = V(0.30, 1.20, 1.80);
            var hand = V(0.28, 1.24, 1.90);
            var wrist = V(0.26, 1.28, 2.00);

            // Кончик пальца есть — вернулся он.
            var full = Pose(new[]
            {
                ("HandTipRight", handTip, JointOrigin.Measured),
                ("HandRight", hand, JointOrigin.Measured),
                ("WristRight", wrist, JointOrigin.Measured),
            });
            Assert.Equal(handTip, PointingRay.Tip(full, PointingHand.Right));

            // Кончика нет — центр ладони.
            var noTip = Pose(new[]
            {
                ("HandRight", hand, JointOrigin.Measured),
                ("WristRight", wrist, JointOrigin.Measured),
            });
            Assert.Equal(hand, PointingRay.Tip(noTip, PointingHand.Right));

            // Нет и ладони — запястье.
            var wristOnly = Pose(new[] { ("WristRight", wrist, JointOrigin.Measured) });
            Assert.Equal(wrist, PointingRay.Tip(wristOnly, PointingHand.Right));

            // Сустав с происхождением Invalid пропускается: кончик потерян — вернулась ладонь.
            var tipInvalid = Pose(new[]
            {
                ("HandTipRight", handTip, JointOrigin.Invalid),
                ("HandRight", hand, JointOrigin.Measured),
                ("WristRight", wrist, JointOrigin.Measured),
            });
            Assert.Equal(hand, PointingRay.Tip(tipInvalid, PointingHand.Right));

            // Левая рука берёт свои суставы.
            var leftTip = V(-0.30, 1.20, 1.80);
            var left = Pose(new[]
            {
                ("HandTipLeft", leftTip, JointOrigin.Measured),
                ("WristLeft", wrist, JointOrigin.Measured),
                ("HandTipRight", handTip, JointOrigin.Measured),
            });
            Assert.Equal(leftTip, PointingRay.Tip(left, PointingHand.Left));

            // Рука не указана или суставов нет — null.
            Assert.Null(PointingRay.Tip(full, PointingHand.None));
            Assert.Null(PointingRay.Tip(Pose(new[] { ("HandTipLeft", leftTip, JointOrigin.Measured) }), PointingHand.Right));
            Assert.Null(PointingRay.Tip(null!, PointingHand.Right));
        }
    }
}
