using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты раскладки кольца камер (T24, S24; ориентация T108e): девять кнопок на эллипсе
    /// целиком внутри холста (запас от краёв около 2 px), без перекрытий и касаний (зазор не
    /// меньше 2 px), c05 — самая нижняя кнопка, c01 — самая высокая; кольцо — вид сверху:
    /// камеры 1..4 правее центра (правый бок), 6..9 левее (левый бок), взгляд танцора вверх,
    /// к камере 1; камеры вне 1..9 — исключение.
    /// </summary>
    public class CameraRingTests
    {
        /// <summary>Требуемый запас от краёв холста, px.</summary>
        private const double Margin = 2.0;

        /// <summary>Допуск геометрических сравнений (направления, совпадение с центром).</summary>
        private const double Eps = 1e-9;

        [Fact]
        public void AllButtons_InsideCanvasWithMargin()
        {
            for (var camera = 1; camera <= 9; camera++)
            {
                var (left, top) = CameraRing.Layout(camera);
                Assert.InRange(left, Margin, CameraRing.CanvasW - Margin - CameraRing.ButtonW);
                Assert.InRange(top, Margin, CameraRing.CanvasH - Margin - CameraRing.ButtonH);
            }
        }

        [Fact]
        public void Buttons_PairwiseGapAtLeast2px_NoOverlapsOrTouching()
        {
            var rects = new (double Left, double Top)[9];
            for (var camera = 1; camera <= 9; camera++)
            {
                rects[camera - 1] = CameraRing.Layout(camera);
            }

            for (var a = 0; a < 9; a++)
            {
                for (var b = a + 1; b < 9; b++)
                {
                    // зазор между прямоугольниками по каждой оси (отрицательный = перекрытие)
                    var gapX = Math.Max(rects[a].Left - (rects[b].Left + CameraRing.ButtonW),
                            rects[b].Left - (rects[a].Left + CameraRing.ButtonW));
                    var gapY = Math.Max(rects[a].Top - (rects[b].Top + CameraRing.ButtonH),
                            rects[b].Top - (rects[a].Top + CameraRing.ButtonH));
                    Assert.True(Math.Max(gapX, gapY) >= Margin,
                            $"кнопки c0{a + 1} и c0{b + 1} перекрываются или касаются: gapX={gapX}, gapY={gapY}");
                }
            }
        }

        [Fact]
        public void C05_IsLowest_C01_IsHighest()
        {
            var tops = new double[9];
            for (var camera = 1; camera <= 9; camera++)
            {
                tops[camera - 1] = CameraRing.Layout(camera).Top;
            }

            for (var camera = 1; camera <= 9; camera++)
            {
                Assert.True(tops[4] >= tops[camera - 1] - 1e-9, "c05 должна быть самой нижней кнопкой кольца");
                Assert.True(tops[0] <= tops[camera - 1] + 1e-9, "c01 должна быть самой высокой кнопкой кольца");
            }
        }

        [Fact]
        public void Layout_ThrowsForCameraOutside1To9()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CameraRing.Layout(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => CameraRing.Layout(10));
        }

        /// <summary>Центр кнопки камеры на холсте.</summary>
        private static (double X, double Y) ButtonCenter(int camera)
        {
            var (left, top) = CameraRing.Layout(camera);
            return (left + CameraRing.ButtonW / 2, top + CameraRing.ButtonH / 2);
        }

        [Fact]
        public void Centers_RightHalfRightOfCenter_LeftHalfLeftOfCenter()
        {
            // вид сверху (T108e): камеры 1..4 — правая половина кольца (правый бок танцора)
            for (var camera = 1; camera <= 4; camera++)
            {
                Assert.True(ButtonCenter(camera).X > CameraRing.CenterX + Eps,
                    $"c0{camera} должна быть правее центра кольца");
            }

            // камеры 6..9 — левая половина (левый бок)
            for (var camera = 6; camera <= 9; camera++)
            {
                Assert.True(ButtonCenter(camera).X < CameraRing.CenterX - Eps,
                    $"c0{camera} должна быть левее центра кольца");
            }

            // камера 5 — строго на вертикали центра (внизу кольца)
            Assert.True(Math.Abs(ButtonCenter(5).X - CameraRing.CenterX) <= Eps,
                "c05 должна совпадать с центром кольца по горизонтали");
        }

        /// <summary>Угол между двумя направлениями (векторами), градусы.</summary>
        private static double AngleBetweenDeg(double ax, double ay, double bx, double by)
        {
            var dot = ax * bx + ay * by;
            var len = Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by));
            return Math.Acos(Math.Max(-1.0, Math.Min(1.0, dot / len))) * 180.0 / Math.PI;
        }

        [Fact]
        public void DancerGaze_PointsUp_TowardCamera1_AwayFromCamera5()
        {
            var gazeRad = CameraRing.DancerGazeDeg * Math.PI / 180.0;
            var gx = Math.Cos(gazeRad);
            var gy = Math.Sin(gazeRad);
            Assert.True(gy < 0, "взгляд танцора идёт вверх: вертикальная составляющая отрицательна");

            // направление на кнопку в угловой системе кольца (AngleDeg — угол позиции кнопки;
            // эллипс искажает луч на центр кнопки, поэтому сравнение в угловой системе кольца):
            // камера 1 стоит на угле -70°, взгляд вверх (270°) отличается ровно на полшага,
            // поэтому допуск Eps
            var c1Rad = CameraRing.AngleDeg(1) * Math.PI / 180.0;
            var diffC1 = AngleBetweenDeg(gx, gy, Math.Cos(c1Rad), Math.Sin(c1Rad));
            Assert.True(diffC1 < CameraRing.StepDeg / 2 + Eps,
                "взгляд танцора направлен к камере 1 (лицо у острия): отличие от её направления не больше полшага");

            // камера 5 внизу (спина напротив острия): отличие примерно 180°, в пределах 20°
            var c5Rad = CameraRing.AngleDeg(5) * Math.PI / 180.0;
            var diffC5 = AngleBetweenDeg(gx, gy, Math.Cos(c5Rad), Math.Sin(c5Rad));
            Assert.True(Math.Abs(diffC5 - 180.0) <= CameraRing.StepDeg / 2,
                "взгляд танцора противоположен направлению на камеру 5 (спина)");
        }

        private static readonly int[] AllNine = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        [Fact]
        public void Step_NeighborPosition_OnFullRing()
        {
            Assert.Equal(6, CameraRing.Step(5, 1, AllNine));
            Assert.Equal(1, CameraRing.Step(9, 1, AllNine)); // по возрастанию через край: 9 → 1
            Assert.Equal(9, CameraRing.Step(1, -1, AllNine)); // по убыванию через край: 1 → 9
        }

        [Fact]
        public void Step_SkipsUnavailablePositions()
        {
            Assert.Equal(9, CameraRing.Step(5, 1, new[] { 1, 2, 3, 4, 5, 9 })); // 6, 7, 8 недоступны
            Assert.Equal(3, CameraRing.Step(5, -1, new[] { 2, 3, 5 })); // 4 недоступна
            Assert.Equal(7, CameraRing.Step(5, 1, new[] { 2, 7 }));
        }

        [Fact]
        public void Step_NoAvailableNeighbor_ReturnsCameraItself()
        {
            Assert.Equal(5, CameraRing.Step(5, 1, new[] { 5 })); // соседей нет, восемь шагов мимо
            Assert.Equal(5, CameraRing.Step(5, 1, new int[0])); // пустой список
            Assert.Equal(5, CameraRing.Step(5, 1, null)); // null
        }

        [Fact]
        public void Step_ThrowsForCameraOutside1To9_AndDirectionNotPlusMinus1()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CameraRing.Step(0, 1, AllNine));
            Assert.Throws<ArgumentOutOfRangeException>(() => CameraRing.Step(5, 0, AllNine));
        }
    }
}
