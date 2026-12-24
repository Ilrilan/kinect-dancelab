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
    /// <summary>
    /// Луч указания (specs/player/trial-scene-change.md, S127 и Contract «Ядро: луч указания»,
    /// «Ядро: состояние наведения»): формула PointingRay.Eye, запас кончика PointingRay.Tip,
    /// PointAt из трёх сдвигов и инвариант записи владельца (фикстура
    /// data/preview/pointing-fixture-20261220.json; файла нет — тест пропускается).
    /// </summary>
    public class PointingRayEyeTests
    {
        [Fact]
        public void Eye_Formula_NumbersFromSpec()
        {
            // Числа из Contract «Ядро: луч указания»: голова (0; 1,6; 2,3), плечо (0,2; 1,45; 2,3),
            // кончик (0,1; 1,5; 1,6) → Eye = (0,0468; 1,6; 2,2057).
            var eye = PointingRay.Eye(V(0.0, 1.6, 2.3), V(0.2, 1.45, 2.3), V(0.1, 1.5, 1.6));
            AssertEye(eye, 0.0468, 1.6, 2.2057);
        }

        [Fact]
        public void Eye_ShoulderUnderHead_NoSideShift()
        {
            // Плечо под головой: сдвиг в сторону нулевой; кончик на одной вертикали с головой:
            // fwd вырожден и равен (0, 0, −1) → Eye = head + (0, 0, −0,10).
            var eye = PointingRay.Eye(V(0.0, 1.6, 2.3), V(0.0, 1.45, 2.3), V(0.0, 1.5, 2.3));
            AssertEye(eye, 0.0, 1.6, 2.2);
        }

        [Fact]
        public void Eye_TipOnHeadVertical_SideShiftOnly()
        {
            // Кончик на одной вертикали с головой (fwd = (0, 0, −1)), плечо (0,2; 1,45; 2,3):
            // сдвиг только в сторону плеча → Eye = (0,0330; 1,6; 2,2).
            var eye = PointingRay.Eye(V(0.0, 1.6, 2.3), V(0.2, 1.45, 2.3), V(0.0, 1.5, 2.3));
            AssertEye(eye, 0.0330, 1.6, 2.2);
        }

        private static void AssertEye(Vec3 eye, double x, double y, double z)
        {
            Assert.True(Math.Abs(eye.X - x) <= 0.001, "x " + eye.X.ToString("0.0000", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(eye.Y - y) <= 0.001, "y " + eye.Y.ToString("0.0000", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(eye.Z - z) <= 0.001, "z " + eye.Z.ToString("0.0000", CultureInfo.InvariantCulture));
        }
    }
}
