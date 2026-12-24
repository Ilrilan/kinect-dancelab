using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.SceneTestHelpers;

namespace DanceLab.Core.Tests
{
    public partial class SceneTests
    {
        [Fact]
        public void WithMethods_ReplaceFieldsAndDates()
        {
            var calibrated = Utc(2026, 12, 18, 9, 0, 0);
            var checkedUtc = Utc(2026, 12, 18, 10, 0, 0);
            var screen = new ScreenPlane(new Vec3(0, 1.2, 0), 0, 0, 1.439, 0.809);

            var updated = SceneSettings.Empty
                .WithDiagonal(70.0)
                .WithScreen(screen, calibrated)
                .WithFloor(new FloorInfo(1.1, 1.0, -1.0))
                .WithFacing(8.0, new Vec3(0, 0, 2.6))
                .WithCheck(0.05, checkedUtc);

            Assert.Equal(70.0, updated.DiagonalIn);
            Assert.Equal(utcSeconds(calibrated), utcSeconds(updated.CalibratedUtc!.Value));
            Assert.Equal(1.439, updated.Screen!.WidthM);
            Assert.Equal(1.1, updated.Floor!.SensorHeightM);
            Assert.Equal(-1.0, updated.Floor.RollDeg);
            Assert.Equal(8.0, updated.FacingDeg);
            Assert.Equal(new Vec3(0, 0, 2.6), updated.PlayerStart);
            Assert.Equal(0.05, updated.CheckErrorM);
            Assert.Equal(utcSeconds(checkedUtc), utcSeconds(updated.CheckedUtc!.Value));
            Assert.Single(updated.Sensors);
            Assert.Equal("kinect", updated.Sensors[0]);
        }

        // Экран по предположению (S120, T110a): формулы по контракту, допуск 0,001.
        // Сверка чисел спеки с формулой (калькулятор в тесте): 65" даёт 1,43896 и 0,80942 —
        // сходится с 1,439 и 0,809; 43" даёт 0,95193 м — число спеки 0,953 от формулы
        // на 0,0011, больше допуска (вероятно, считано по аспекту 1,78), в тесте число формулы.

        /// <summary>Пустая сцена: экрана по предположению нет.</summary>
        [Fact]
        public void AssumedScreen_EmptyScene_GivesNull()
        {
            Assert.Null(SceneSettings.Empty.AssumedScreen());
        }

        /// <summary>Пол 1,07, направление 180, точка (0; −0,27; 2,35): центр (0; −0,07; −0,15), азимут 0, наклон 0, стороны 65".</summary>
        [Fact]
        public void AssumedScreen_OwnerCase_GivesCenterYawPitchAndSize()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            var screen = scene.AssumedScreen();

            Assert.NotNull(screen);
            AssertNear(0.0, screen!.Center.X, 0.001, "центр X");
            AssertNear(-0.07, screen.Center.Y, 0.001, "центр Y");
            AssertNear(-0.15, screen.Center.Z, 0.001, "центр Z");
            AssertNear(0.0, screen.YawDeg, 0.001, "азимут");
            AssertNear(0.0, screen.PitchDeg, 0.001, "наклон");
            AssertNear(1.439, screen.WidthM, 0.001, "ширина");
            AssertNear(0.809, screen.HeightM, 0.001, "высота");
        }

        /// <summary>Направление 90: экран в 2,5 м к +X, центр (2,5; −0,07; 2,35), азимут −90 (нормаль на игрока).</summary>
        [Fact]
        public void AssumedScreen_Facing90_GivesCenterAndYawMinus90()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(90.0, new Vec3(0.0, -0.27, 2.35));

            var screen = scene.AssumedScreen();

            Assert.NotNull(screen);
            AssertNear(2.5, screen!.Center.X, 0.001, "центр X");
            AssertNear(-0.07, screen.Center.Y, 0.001, "центр Y");
            AssertNear(2.35, screen.Center.Z, 0.001, "центр Z");
            AssertNear(-90.0, screen.YawDeg, 0.001, "азимут");
        }

        /// <summary>Экран по предположению сцену не меняет: Screen остаётся null.</summary>
        [Fact]
        public void AssumedScreen_DoesNotTouchScene()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            scene.AssumedScreen();

            Assert.Null(scene.Screen);
        }

        /// <summary>Диагональ 43": ширина по формуле 43·0,0254·(16/9)/√((16/9)²+1) ≈ 0,9519 м (число спеки 0,953 не сходится).</summary>
        [Fact]
        public void AssumedScreen_Diagonal43_GivesFormulaWidth()
        {
            var scene = SceneSettings.Empty
                .WithDiagonal(43.0)
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            var screen = scene.AssumedScreen();

            Assert.NotNull(screen);
            var expected = 43.0 * 0.0254 * ScreenSolver.Aspect / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            AssertNear(expected, screen!.WidthM, 1e-9, "ширина 43\" по формуле");
            AssertNear(0.9519, screen.WidthM, 0.001, "ширина 43\" число формулы");
        }

        /// <summary>Направление NaN (ритуал не калибровал) при известном поле и точке: null.</summary>
        [Fact]
        public void AssumedScreen_NanFacing_GivesNull()
        {
            var scene = SceneSettings.Empty
                .WithFloor(new FloorInfo(1.07, 0.0, 0.0))
                .WithFacing(double.NaN, new Vec3(0.0, -0.27, 2.35));

            Assert.Null(scene.AssumedScreen());
        }

        /// <summary>Сцена без пола при известном направлении и точке: null.</summary>
        [Fact]
        public void AssumedScreen_NoFloor_GivesNull()
        {
            var scene = SceneSettings.Empty
                .WithFacing(180.0, new Vec3(0.0, -0.27, 2.35));

            Assert.Null(scene.AssumedScreen());
        }
    }
}
