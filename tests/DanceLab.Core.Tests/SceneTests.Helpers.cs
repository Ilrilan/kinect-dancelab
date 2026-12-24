using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    internal static class SceneTestHelpers
    {
        internal const double TrueDiagonalIn = 65.0;
        internal const double TrueYawDeg = 10.0;
        internal const double TruePitchDeg = 3.0;

        /// <summary>Плечо игрока в тестах решателя по точкам (S112): игрок стоит лицом к экрану на своём месте.</summary>
        internal static readonly Vec3 AimShoulder = new Vec3(0.1, 1.35, 2.7);

        /// <summary>Пять точек калибровки (S112): центр и четыре точки ближе к углам, порядок показа.</summary>
        internal static readonly (double U, double V)[] CalibrationTargets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        internal static readonly Vec3 TrueCenter = new Vec3(-0.4, 1.1, 0.2);

        /// <summary>Эталонный экран из теста решателя: 65 дюймов, центр, азимут и наклон из спеки.</summary>
        internal static ScreenPlane Truth()
        {
            return Truth(TrueCenter, TrueYawDeg, TruePitchDeg);
        }

        /// <summary>Эталонный экран 65 дюймов с заданными центром, азимутом и наклоном (T109q2).</summary>
        internal static ScreenPlane Truth(Vec3 center, double yawDeg, double pitchDeg)
        {
            var diagonalM = TrueDiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(center, yawDeg, pitchDeg, widthM, heightM);
        }

        /// <summary>Луч руки из плеча в точку экрана (доли u, v) — через GestureMath.FromScreen.</summary>
        internal static ScreenAim TargetAim(ScreenPlane screen, (double U, double V) target, Vec3 shoulder)
        {
            return new ScreenAim(target.U, target.V, GestureMath.FromScreen(target.U, target.V, screen, shoulder));
        }

        /// <summary>Точные показы на пять точек калибровки из заданного плеча.</summary>
        internal static List<ScreenAim> CalibrationAims(ScreenPlane screen, Vec3 shoulder)
        {
            var aims = new List<ScreenAim>();
            foreach (var target in CalibrationTargets)
            {
                aims.Add(TargetAim(screen, target, shoulder));
            }

            return aims;
        }

        internal static void AssertNear(double expected, double actual, double tolerance, string name)
        {
            Assert.True(Math.Abs(expected - actual) <= tolerance,
                $"{name}: ожидалось {expected}, получено {actual}, допуск {tolerance}");
        }

        internal static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }

        internal static DateTime utcSeconds(DateTime utc)
        {
            return new DateTime(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc);
        }
    }

    public partial class SceneTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public SceneTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-scene-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_dir, true);
            }
            catch
            {
                // каталог во временной папке: мгновенная занятость Windows не должна ломать тест
            }
        }
    }
}
