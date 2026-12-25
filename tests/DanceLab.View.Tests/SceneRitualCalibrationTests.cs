using System;
using DanceLab.Capture;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты чистого расчёта калибровки сцены по кадру (T111f8sl20,
    /// SceneRitualCalibration): без окна и без фичи, входы и выход — значения.</summary>
    public class SceneRitualCalibrationTests
    {
        /// <summary>Факт 1: ритуал не дал ни направления с точкой, ни плоскости пола —
        /// сцена не меняется, измерения нет.</summary>
        [Fact]
        public void Apply_NoRitualData_NoChange()
        {
            var scene = SceneSettings.Empty;
            var (updated, measured, changed) = SceneRitualCalibration.Apply(scene, double.NaN, null, null);
            Assert.False(changed);
            Assert.True(double.IsNaN(measured));
            Assert.Equal(scene, updated);
        }

        /// <summary>Факт 2: ритуал дал направление и точку без кадра — сцена получает
        /// направление корпуса и точку игрока, измерения нет (S111).</summary>
        [Fact]
        public void Apply_FacingOnly_WritesFacing()
        {
            var root = new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0);
            var (updated, measured, changed) = SceneRitualCalibration.Apply(
                SceneSettings.Empty, 0.2, root, null);
            Assert.True(changed);
            Assert.True(double.IsNaN(measured));
            Assert.Equal(0.2 * 180.0 / Math.PI, updated.FacingDeg, 9);
            Assert.Equal(0.95, updated.PlayerStart!.Value.Y, 9);
        }

        /// <summary>Факт 3: кадр дал плоскость пола без стойки ритуала — пол сенсора пишется
        /// в сцену, измеренная высота возвращается для показа (S111, S133).</summary>
        [Fact]
        public void Apply_PlaneOnly_MeasuresFloor()
        {
            var frameScene = new SceneInfo(new double[] { 0.0, 1.0, 0.0, -1.25 }); // пол 1,25 м под сенсором
            var (updated, measured, changed) = SceneRitualCalibration.Apply(
                SceneSettings.Empty, double.NaN, null, frameScene);
            Assert.True(changed);
            Assert.Equal(1.25, measured, 9);
            Assert.Equal(new FloorInfo(1.25, 0.0, 0.0), updated.Floor);
        }

        /// <summary>Факт 4: вырожденная плоскость пола (нулевая нормаль) — расчёт не падает,
        /// высоту и наклоны не пишет, измерения нет.</summary>
        [Fact]
        public void Apply_DegeneratePlane_NoFloorChange()
        {
            var scene = SceneSettings.Empty;
            var frameScene = new SceneInfo(new double[] { 0.0, 0.0, 0.0, -1.25 });
            var (updated, measured, changed) = SceneRitualCalibration.Apply(
                scene, double.NaN, null, frameScene);
            Assert.False(changed);
            Assert.True(double.IsNaN(measured));
            Assert.Equal(scene, updated);
        }
    }
}
