using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{

    /// <summary>Общие помощники GestureTargetsTests (выделены при дроблении, T111f8u9): константы окна и проверка зоны.</summary>
    internal static class GestureTargetsHelpers
    {

        /// <summary>Окно из спеки: 1320 на 780; минимальная сторона зоны 0.25 · 780 = 195.</summary>
        internal const double Width = 1320.0;

        internal const double Height = 780.0;
        internal const double MinSide = 195.0;
        internal const double Gap = 78.0;
        internal const double Eps = 1e-9;

        internal static void AssertZone(Zone zone, double x, double y, double width, double height, string message)
        {
            Assert.True(Math.Abs(zone.X - x) <= Eps, message + ": X " + zone.X);
            Assert.True(Math.Abs(zone.Y - y) <= Eps, message + ": Y " + zone.Y);
            Assert.True(Math.Abs(zone.Width - width) <= Eps, message + ": ширина " + zone.Width);
            Assert.True(Math.Abs(zone.Height - height) <= Eps, message + ": высота " + zone.Height);
        }
    }
}