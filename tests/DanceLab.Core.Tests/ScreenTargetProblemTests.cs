// T111f8sa3: тесты постановки задачи решателя экрана (дробление ScreenSolver.cs).

using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Постановка задачи (T111f8sa3): точки из показов, размеры, старт, расстояние до луча.</summary>
    public class ScreenTargetProblemTests
    {
        /// <summary>(1) PointsFromAims нормализует направление луча и сохраняет доли точки и начало луча.</summary>
        [Fact]
        public void PointsFromAims_NormalizesDirection_KeepsOriginAndFractions()
        {
            var aims = new List<ScreenAim>
            {
                new ScreenAim(0.25, 0.75, new AimRay(new Vec3(0.1, 1.3, 2.5), new Vec3(0.0, 0.0, 5.0))),
            };

            var points = ScreenTargetProblem.PointsFromAims(aims);

            Assert.Single(points);
            Assert.Equal(0.25, points[0].U);
            Assert.Equal(0.75, points[0].V);
            Assert.Equal(new Vec3(0.1, 1.3, 2.5), points[0].Ray.Origin);
            Assert.Equal(1.0, points[0].Ray.Direction.Length, 12);
            Assert.Equal(new Vec3(0.0, 0.0, 1.0), points[0].Ray.Direction);
        }

        /// <summary>(2) Dimensions: стороны в отношении Aspect, диагональ совпадает с заданной.</summary>
        [Fact]
        public void Dimensions_GivesAspectRectangle_OfGivenDiagonal()
        {
            var (widthM, heightM) = ScreenTargetProblem.Dimensions(65.0);

            Assert.Equal(ScreenSolver.Aspect, widthM / heightM, 12);
            var diagonalIn = Math.Sqrt((widthM * widthM) + (heightM * heightM)) / 0.0254;
            Assert.Equal(65.0, diagonalIn, 9);
        }

        /// <summary>(3) DefaultStart: центр (0, 1,2, 0), азимут и наклон нули.</summary>
        [Fact]
        public void DefaultStart_IsCenterWithZeroAngles()
        {
            var start = ScreenTargetProblem.DefaultStart();

            Assert.Equal(new[] { 0.0, 1.2, 0.0, 0.0, 0.0 }, start);
        }

        /// <summary>(4) DistanceToRay: поперечное расстояние до луча; точка за началом меряется от начала.</summary>
        [Fact]
        public void DistanceToRay_Perpendicular_AndFromOriginBehind()
        {
            var ray = new AimRay(new Vec3(0.0, 0.0, 0.0), new Vec3(0.0, 0.0, 1.0));

            Assert.Equal(0.5, ScreenTargetProblem.DistanceToRay(new Vec3(0.0, 0.5, 2.0), ray), 12);
            Assert.Equal(3.0, ScreenTargetProblem.DistanceToRay(new Vec3(0.0, 0.0, -3.0), ray), 12);
        }
    }
}
