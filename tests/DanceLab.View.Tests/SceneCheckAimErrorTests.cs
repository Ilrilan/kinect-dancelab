using System;
using System.Windows;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты метрики точки быстрой проверки (T111f8sl20, SceneCheckAimError):
    /// прицел по макету в координатах курсора и средняя ошибка зафиксированных точек.</summary>
    public class SceneCheckAimErrorTests
    {
        /// <summary>Экран перед камерой (2 м, 1×1 м) и остановленный луч указания на него.</summary>
        private static (ScreenPlane Plane, PointingState Pointing) MakePlaneAndPointing(double tipX)
        {
            var plane = new ScreenPlane(new DanceLab.Core.Scene.Vec3(0.0, 0.0, -2.0), 0.0, 0.0, 1.0, 1.0);
            var pointing = new PointingState(PointingHand.Right, 0.0, 0.0, true,
                new DanceLab.Core.Scene.Vec3(0.0, 0.0, 0.0),
                new DanceLab.Core.Scene.Vec3(tipX, 0.0, -1.0),
                true,
                new DanceLab.Core.Scene.Vec3(0.0, 0.0, 0.0),
                new DanceLab.Core.Scene.Vec3(tipX, 0.0, -1.0));
            return (plane, pointing);
        }

        /// <summary>Факт 1: средняя ошибка — арифметическое среднее зафиксированных точек (S114).</summary>
        [Fact]
        public void Mean_AveragesErrors()
        {
            Assert.Equal(0.03, SceneCheckAimError.Mean(new double[] { 0.02, 0.04, 0.03 }), 9);
        }

        /// <summary>Факт 2: незафиксированная точка (NaN) делает среднюю ошибку NaN —
        /// проверка не может пройти случайно.</summary>
        [Fact]
        public void Mean_NaNPropagates()
        {
            Assert.True(double.IsNaN(SceneCheckAimError.Mean(new double[] { 0.02, double.NaN, 0.03 })));
        }

        /// <summary>Факт 3: экрана курсора нет — ошибка точки NaN (S122).</summary>
        [Fact]
        public void Residual_NoPlane_IsNaN()
        {
            var (_, pointing) = MakePlaneAndPointing(0.0);
            var error = SceneCheckAimError.Residual(
                new Rect(0, 0, 100, 100), 0.5, 0.5, 100.0, 100.0, pointing, null);
            Assert.True(double.IsNaN(error));
        }

        /// <summary>Факт 4: прицел в центр экрана — ошибка около нуля; луч мимо центра —
        /// ошибка заметно больше (S114, S122).</summary>
        [Fact]
        public void Residual_CenterAim_IsNearZeroAndOffsetGrows()
        {
            var mock = new Rect(0, 0, 100, 100); // макет совпадает с площадкой: доли идут в прицел как есть
            var (plane, centered) = MakePlaneAndPointing(0.0);
            var centerError = SceneCheckAimError.Residual(mock, 0.5, 0.5, 100.0, 100.0, centered, plane);
            Assert.True(centerError < 1e-6);

            var (_, shifted) = MakePlaneAndPointing(0.5); // луч уходит вбок от центра
            var offsetError = SceneCheckAimError.Residual(mock, 0.5, 0.5, 100.0, 100.0, shifted, plane);
            Assert.True(offsetError > centerError + 0.1);
        }
    }
}
