using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты кадра сцены (T49, T52; S44, S45, S47): масштаб по рамке танцора с поправкой на
    /// фактический габарит позы (выступ за рамку не больше допуска 30 px, меньшая из
    /// поправок по ширине и высоте; габарит 0/NaN — поправка 1), рамка — текущего кадра,
    /// если валидна, иначе объединённая; пол — линия обуви выбранной рамки, центр — корень
    /// танцора текущего кадра; масштаб и пол сглаживаются по времени (первый тик после
    /// конструктора или Reset — снап, остаток после десяти тиков равен (1 − gain)^10 от
    /// скачка); без рамки — прежний широкий вид без сглаживания; цель камеры — два
    /// последовательных звена с шагом min(0.5, 0.2 · sliderZoom), первый тик и Reset снапят
    /// оба звена к корню.
    /// </summary>
    public class SceneFollowerTests
    {
        // типовой кадр: рамка 100..540 по X и 90..340 по Y, обувь на 328, корень танцора на 320
        private const double Top = 90.0;
        private const double Bottom = 340.0;
        private const double Left = 100.0;
        private const double Right = 540.0;
        private const double FeetY = 328.0;
        private const double RootXpx = 320.0;
        private const double GhostHeightM = 1.78;

        // рамка текущего кадра по умолчанию невалидна: объединённая рамка, как до S47
        private const double NoCur = double.NaN;

        private static SceneFollower.Frame Tick(SceneFollower f,
                double boxTopPx = Top, double boxBottomPx = Bottom,
                double boxLeftPx = Left, double boxRightPx = Right,
                double feetYPx = FeetY, double rootXpx = RootXpx,
                double curTopPx = NoCur, double curBottomPx = NoCur, double curFeetYPx = NoCur,
                double curLeftPx = NoCur, double curRightPx = NoCur,
                double poseWidthM = 0.9, double poseHeightM = 1.9,
                double ghostHeightM = GhostHeightM,
                double panelWpx = 640.0, double panelHpx = 360.0, double sliderZoom = 1.0,
                double rootXm = 0.5, double rootZm = 2.0, bool hasBox = true)
        {
            return f.Update(hasBox, boxTopPx, boxBottomPx, boxLeftPx, boxRightPx, feetYPx, rootXpx,
                    curTopPx, curBottomPx, curFeetYPx, curLeftPx, curRightPx,
                    poseWidthM, poseHeightM, ghostHeightM, panelWpx, panelHpx, sliderZoom,
                    rootXm, rootZm);
        }

        private static double BaseScale => (Bottom - Top) / GhostHeightM;

        [Fact]
        public void FittingPose_KeepsBaseScale_FloorAtFeet_CenterAtRoot()
        {
            var f = new SceneFollower();

            // поза 0.9 x 1.9 м при базе 250/1.78: по высоте 266.9 px <= 268 (допуск), по ширине 126 px <= 470
            var fr = Tick(f);

            Assert.Equal(BaseScale, fr.ScalePxPerM, 12);
            Assert.Equal(FeetY, fr.FloorScreenY, 12);
            Assert.Equal(RootXpx, fr.CenterScreenX, 12);
            // первый вызов после конструктора: цель камеры снапится к корню призрака
            Assert.Equal(0.5, fr.TargetXm, 12);
            Assert.Equal(2.0, fr.TargetZm, 12);
        }

        [Fact]
        public void PoseWiderThanBox_ScaleShrinksToWidthLimit()
        {
            var f = new SceneFollower();

            // узкая объединённая рамка 200..380 (180 px), поза 2 м шириной: 280.9 px > 180 + 30 → поправка по ширине
            var fr = Tick(f, boxLeftPx: 200.0, boxRightPx: 380.0, poseWidthM: 2.0);

            Assert.Equal((380.0 - 200.0 + SceneFollower.Tolerance) / 2.0, fr.ScalePxPerM, 12);
            // пол и центр не зависят от поправки масштаба
            Assert.Equal(FeetY, fr.FloorScreenY, 12);
            Assert.Equal(RootXpx, fr.CenterScreenX, 12);
        }

        [Fact]
        public void PoseTallerThanBox_ScaleShrinksToHeightLimit()
        {
            var f = new SceneFollower();

            // по высоте от обуви до верха 238 px, поза 2.3 м: 323 px > 238 + 30 → поправка по высоте
            var fr = Tick(f, poseHeightM: 2.3);

            Assert.Equal((FeetY - Top + SceneFollower.Tolerance) / 2.3, fr.ScalePxPerM, 12);
        }

        [Fact]
        public void PoseExceedsBoth_SmallerCorrectionWins()
        {
            var f = new SceneFollower();

            // узкая объединённая рамка 200..380, поза 3 x 3 м: по ширине 210/421.3 меньше, чем по высоте 268/421.3
            var fr = Tick(f, boxLeftPx: 200.0, boxRightPx: 380.0, poseWidthM: 3.0, poseHeightM: 3.0);

            Assert.Equal((380.0 - 200.0 + SceneFollower.Tolerance) / 3.0, fr.ScalePxPerM, 12);
            // проверка допущения теста: поправка по ширине действительно меньше
            Assert.True((380.0 - 200.0 + SceneFollower.Tolerance) < (FeetY - Top + SceneFollower.Tolerance));
        }

        [Fact]
        public void InvalidPoseDimension_SkipsThatCorrection_OtherStillApplies()
        {
            // ширина 0: поправка по ширине 1, работающая поправка по высоте остаётся
            var fW = new SceneFollower();
            var frW = Tick(fW, boxLeftPx: 200.0, boxRightPx: 380.0, poseWidthM: 0.0, poseHeightM: 3.0);
            Assert.Equal((FeetY - Top + SceneFollower.Tolerance) / 3.0, frW.ScalePxPerM, 12);

            // NaN ширина: то же
            var fNanW = new SceneFollower();
            var frNanW = Tick(fNanW, boxLeftPx: 200.0, boxRightPx: 380.0, poseWidthM: double.NaN, poseHeightM: 3.0);
            Assert.Equal((FeetY - Top + SceneFollower.Tolerance) / 3.0, frNanW.ScalePxPerM, 12);

            // высота NaN: поправка по высоте 1, работающая поправка по ширине остаётся
            var fNanH = new SceneFollower();
            var frNanH = Tick(fNanH, boxLeftPx: 200.0, boxRightPx: 380.0, poseWidthM: 2.0, poseHeightM: double.NaN);
            Assert.Equal((380.0 - 200.0 + SceneFollower.Tolerance) / 2.0, frNanH.ScalePxPerM, 12);
        }

        [Fact]
        public void CurrentFrame_UsedOverMerged_WhenValid()
        {
            var f = new SceneFollower();

            // текущая рамка ниже и меньше объединённой: масштаб и пол по ней, не по объединённой
            var fr = Tick(f, curTopPx: 200.0, curBottomPx: 320.0, curFeetYPx: 312.0,
                    curLeftPx: 180.0, curRightPx: 460.0);

            Assert.Equal((320.0 - 200.0) / GhostHeightM, fr.ScalePxPerM, 12);
            Assert.Equal(312.0, fr.FloorScreenY, 12);
            // центр — корень танцора, не зависит от выбора рамки
            Assert.Equal(RootXpx, fr.CenterScreenX, 12);
        }

        [Fact]
        public void CurrentFrame_Invalid_FallsBackToMerged()
        {
            const double curLeft = 180.0;
            const double curRight = 460.0;

            // NaN в рамке текущего кадра
            var fNan = new SceneFollower();
            var frNan = Tick(fNan, curTopPx: 200.0, curBottomPx: double.NaN, curFeetYPx: 312.0,
                    curLeftPx: curLeft, curRightPx: curRight);
            Assert.Equal(BaseScale, frNan.ScalePxPerM, 12);
            Assert.Equal(FeetY, frNan.FloorScreenY, 12);

            // curBottom <= curTop (граница равенства)
            var fZero = new SceneFollower();
            var frZero = Tick(fZero, curTopPx: 200.0, curBottomPx: 200.0, curFeetYPx: 312.0,
                    curLeftPx: curLeft, curRightPx: curRight);
            Assert.Equal(BaseScale, frZero.ScalePxPerM, 12);
            Assert.Equal(FeetY, frZero.FloorScreenY, 12);

            // бесконечность среди пяти чисел рамки текущего кадра
            var fInf = new SceneFollower();
            var frInf = Tick(fInf, curTopPx: 200.0, curBottomPx: 320.0, curFeetYPx: 312.0,
                    curLeftPx: curLeft, curRightPx: double.PositiveInfinity);
            Assert.Equal(BaseScale, frInf.ScalePxPerM, 12);
            Assert.Equal(FeetY, frInf.FloorScreenY, 12);
        }

        [Fact]
        public void Tolerance_AppliesToSelectedCurrentFrame()
        {
            var f = new SceneFollower();

            // текущая рамка узкая по X (200..380), объединённая широкая (100..540): поза 2 м
            // выступает за текущую — поправка считается по текущей рамке, не по объединённой
            var fr = Tick(f, curTopPx: Top, curBottomPx: Bottom, curFeetYPx: FeetY,
                    curLeftPx: 200.0, curRightPx: 380.0, poseWidthM: 2.0);

            Assert.Equal((380.0 - 200.0 + SceneFollower.Tolerance) / 2.0, fr.ScalePxPerM, 12);
            Assert.Equal(FeetY, fr.FloorScreenY, 12);
        }

        [Fact]
        public void ScaleAndFloor_SmoothedByTime()
        {
            const double gain = 0.2; // sliderZoom 1: min(0.5, 0.2 * 1)
            var f = new SceneFollower();

            // первый тик — снап к целям по текущей рамке A
            var frA = Tick(f, curTopPx: 200.0, curBottomPx: 320.0, curFeetYPx: 312.0,
                    curLeftPx: 180.0, curRightPx: 460.0);
            var scaleA = (320.0 - 200.0) / GhostHeightM;
            Assert.Equal(scaleA, frA.ScalePxPerM, 12);
            const double floorA = 312.0;
            Assert.Equal(floorA, frA.FloorScreenY, 12);

            // цель меняется (рамка B ниже и крупнее), десять тиков сглаживания
            SceneFollower.Frame fr = default;
            for (var i = 0; i < 10; i++)
            {
                fr = Tick(f, curTopPx: 220.0, curBottomPx: 360.0, curFeetYPx: 352.0,
                        curLeftPx: 180.0, curRightPx: 460.0);
            }

            var scaleB = (360.0 - 220.0) / GhostHeightM;
            const double floorB = 352.0;
            var remainderFactor = Math.Pow(1.0 - gain, 10);

            // остаток скачка масштаба равен (1 − gain)^10 от скачка
            var expectedScale = scaleB + remainderFactor * (scaleA - scaleB);
            Assert.True(Math.Abs(fr.ScalePxPerM - expectedScale) < 1e-9,
                    $"масштаб после десяти тиков {fr.ScalePxPerM}, ожидалось {expectedScale}");

            // отдельно линия пола: тот же закон сглаживания
            var expectedFloor = floorB + remainderFactor * (floorA - floorB);
            Assert.True(Math.Abs(fr.FloorScreenY - expectedFloor) < 1e-9,
                    $"пол после десяти тиков {fr.FloorScreenY}, ожидалось {expectedFloor}");
        }

        [Fact]
        public void WithoutBox_FallbackWideViewFollowsFormula()
        {
            var f = new SceneFollower();

            var fr1 = Tick(f, hasBox: false, poseWidthM: 0, poseHeightM: 0, ghostHeightM: 0,
                    rootXm: 3.0, rootZm: -1.0);
            var fr2 = Tick(f, hasBox: false, poseWidthM: 0, poseHeightM: 0, ghostHeightM: 0,
                    sliderZoom: 2.0, rootXm: 3.0, rootZm: -1.0);

            var expectedBase = 360.0 / SceneFollower.FallbackFieldHeightM * FrameFollower.AutoZoomFallback;
            Assert.Equal(expectedBase * 1.0, fr1.ScalePxPerM, 12);
            Assert.Equal(expectedBase * 2.0, fr2.ScalePxPerM, 12);
            Assert.Equal(0.86 * 360.0, fr1.FloorScreenY, 12);
            Assert.Equal(0.86 * 360.0, fr2.FloorScreenY, 12);
            Assert.Equal(320.0, fr1.CenterScreenX, 12);
            Assert.Equal(320.0, fr2.CenterScreenX, 12);
        }

        [Fact]
        public void CameraTarget_TwoSerialLinks_IndependentRecomputation()
        {
            var f = new SceneFollower();
            const double gain = 0.2; // sliderZoom 1: min(0.5, 0.2 * 1)
            var rootX = new double[10];
            var rootZ = new double[10];
            for (var i = 0; i < 10; i++)
            {
                rootX[i] = 0.1 * (i + 1); // равномерное движение по X
                rootZ[i] = 0.02 * (i + 1);
            }

            SceneFollower.Frame fr = default;
            for (var i = 0; i < 10; i++)
            {
                fr = Tick(f, rootXm: rootX[i], rootZm: rootZ[i]);
            }

            // независимый пересчёт: первый тик — снап обоих звеньев, дальше два звена с шагом gain
            var aX = rootX[0];
            var aZ = rootZ[0];
            var bX = rootX[0];
            var bZ = rootZ[0];
            for (var i = 1; i < 10; i++)
            {
                aX += gain * (rootX[i] - aX);
                aZ += gain * (rootZ[i] - aZ);
                bX += gain * (aX - bX);
                bZ += gain * (aZ - bZ);
            }

            Assert.Equal(bX, fr.TargetXm, 12);
            Assert.Equal(bZ, fr.TargetZm, 12);

            // остаток расстояния до корня после десяти тиков равен остатку двухзвенной модели
            var remainderX = rootX[9] - fr.TargetXm;
            Assert.True(Math.Abs(remainderX - (rootX[9] - bX)) < 1e-9);
            Assert.True(Math.Abs(rootZ[9] - fr.TargetZm - (rootZ[9] - bZ)) < 1e-9);

            // Reset: следующий тик снова снапит оба звена к корню
            f.Reset();
            var frAfterReset = Tick(f, rootXm: -3.0, rootZm: 4.0);
            Assert.Equal(-3.0, frAfterReset.TargetXm, 12);
            Assert.Equal(4.0, frAfterReset.TargetZm, 12);
        }

        [Fact]
        public void CameraTarget_HigherZoomConvergesFaster()
        {
            const int ticks = 10;
            var slow = new SceneFollower(); // sliderZoom 1: gain 0.2
            var fast = new SceneFollower(); // sliderZoom 3: gain min(0.5, 0.6) = 0.5

            SceneFollower.Frame frSlow = default;
            SceneFollower.Frame frFast = default;
            for (var i = 1; i <= ticks; i++)
            {
                var x = 0.3 * i;
                frSlow = Tick(slow, rootXm: x, rootZm: 0.0, sliderZoom: 1.0);
                frFast = Tick(fast, rootXm: x, rootZm: 0.0, sliderZoom: 3.0);
            }

            var remainderSlow = 0.3 * ticks - frSlow.TargetXm;
            var remainderFast = 0.3 * ticks - frFast.TargetXm;
            Assert.True(remainderFast < remainderSlow,
                    $"остаток на x3 ({remainderFast}) должен быть меньше остатка на x1 ({remainderSlow})");
        }
    }
}
