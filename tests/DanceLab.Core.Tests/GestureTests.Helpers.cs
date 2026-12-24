using System;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие помощники тестов ядра жестов (выделены из GestureTests.cs при дроблении, T111f8u2):
    /// шаг кадра, окно регрессий, курсор по лучу указания и близкое сравнение.
    /// </summary>
    internal static class GestureTestsHelpers
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        internal const double Step = 1.0 / 30.0;

        /// <summary>Окно регрессий, пиксели (specs/player/trial-scene.md, тесты курсора по сцене).</summary>
        internal const double WindowW = 1320.0;

        internal const double WindowH = 780.0;

        /// <summary>Курсор по лучу указания (Origin → Tip) из состояния наведения на экране демо-сцены.</summary>
        internal static (double X, double Y) Cursor(PointingState pointing)
        {
            var ray = new DanceLab.Core.Scene.AimRay(
                pointing.Origin,
                (pointing.Tip - pointing.Origin).Normalized());
            var cursor = GestureMath.ToScreen(ray, GestureDemo.Scene, WindowW, WindowH);
            Assert.True(cursor.HasValue, "луч указания не пересёк экран");
            return cursor!.Value;
        }

        internal static void AssertClose(double expected, double actual)
        {
            Assert.True(Math.Abs(actual - expected) <= 1e-9, $"ожидалось {expected}, получено {actual}");
        }
    }
}
