using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты кадра сцены с камерой и проекцией GhostSceneView (T111f8ea2): запасной масштаб
    /// EffectiveScale при отсутствии кадра, статичный вид SetStaticView (масштаб, линия пола, цель камеры
    /// равна корню), проекция точки цели камеры в центр экрана и перспективный множитель 1 на цели,
    /// сброс Reset, габарит BoundsOf содержит проекцию центра головы и расширяется валидными костями ног,
    /// ReferenceRootPoint проецирует корень нулевой позы на линию пола и null без эталона.
    /// </summary>
    public class GhostSceneViewTests
    {
        private static readonly GhostLengths Unit = GhostLengths.FromLeg(1.0);

        private static CanonicalFrame ZeroFrame()
        {
            return new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);
        }

        /// <summary>Статичный вид 30 px/м, линия пола 400, центр 210, цель камеры (1.5, -0.5) м.</summary>
        private static GhostSceneView SceneWithStaticView()
        {
            var scene = new GhostSceneView();
            scene.SetStaticView(30, 400, 210, 1.5, -0.5);
            return scene;
        }

        [Fact]
        public void EffectiveScale_FallsBackWhenNoFrame()
        {
            var scene = new GhostSceneView();
            Assert.Equal(123.0, scene.EffectiveScale(123.0), 10);
        }

        [Fact]
        public void SetStaticView_KeepsScaleFloorCenterAndTarget()
        {
            var scene = SceneWithStaticView();
            Assert.True(scene.Framed);
            Assert.Equal(30, scene.Frame.ScalePxPerM, 10);
            Assert.Equal(400, scene.Frame.FloorScreenY, 10);
            Assert.Equal(210, scene.Frame.CenterScreenX, 10);

            scene.UpdateCameraTarget();
            Assert.Equal(1.5, scene.TargetXm, 10);
            Assert.Equal(-0.5, scene.TargetZm, 10);
        }

        [Fact]
        public void Project_PutsCameraTargetAtScreenCenter()
        {
            var scene = SceneWithStaticView();
            scene.UpdateCameraTarget();
            var cy = 400 - (GhostSceneView.SceneCenterYm * 30);
            var p = scene.Project(1.5, GhostSceneView.SceneCenterYm, -0.5, 210, cy, 30);
            Assert.Equal(210, p.X, 10);
            Assert.Equal(cy, p.Y, 10);
        }

        [Fact]
        public void DepthFactor_AtTargetIsOne()
        {
            var scene = SceneWithStaticView();
            scene.UpdateCameraTarget();
            Assert.Equal(1.0, scene.DepthFactor(1.5, -0.5), 10);
        }

        /// <summary>Reset снимает только флаг кадра (как прежний GhostCanvas.ResetFrame): последний кадр
        /// сцены не чистится, EffectiveScale продолжает возвращать его масштаб, а не запасной.</summary>
        [Fact]
        public void Reset_ClearsFramedFlag_ButKeepsLastFrame()
        {
            var scene = SceneWithStaticView();
            scene.Reset();
            Assert.False(scene.Framed);
            Assert.Equal(30, scene.EffectiveScale(55.0), 10);
        }

        [Fact]
        public void BoundsOf_ContainsHeadProjection()
        {
            var scene = new GhostSceneView();
            scene.SetStaticView(30, 400, 210, 0, 0);
            var bounds = scene.BoundsOf(ZeroFrame(), Unit, 0.0, 0.0, 0.0, 100.0);
            var j = GhostPoseSolver.Solve(ZeroFrame(), Unit, 0.0);
            var cy = 400 - (GhostSceneView.SceneCenterYm * 30);
            var headP = scene.Project(j.HeadC.X, j.HeadC.Y, j.HeadC.Z, 210, cy, 30);
            Assert.False(bounds.IsEmpty);
            Assert.True(bounds.Contains(headP), $"bounds {bounds} vs head {headP}");
        }

        [Fact]
        public void BoundsOf_ValidLegBonesExtendBoundsDown()
        {
            var scene = new GhostSceneView();
            scene.SetStaticView(30, 400, 210, 0, 0);
            var bare = scene.BoundsOf(ZeroFrame(), Unit, 0.0, 0.0, 0.0, 100.0);
            var withLegs = ZeroFrame();
            withLegs.BoneValid[4] = true;
            withLegs.BoneValid[6] = true;
            var boned = scene.BoundsOf(withLegs, Unit, 0.0, 0.0, 0.0, 100.0);
            Assert.True(boned.Bottom > bare.Bottom + 1.0, $"boned {boned.Bottom} vs bare {bare.Bottom}");
        }

        [Fact]
        public void ReferenceRootPoint_NullWithoutReference_AndZeroPoseOnFloorLine()
        {
            var scene = new GhostSceneView();
            Assert.Null(scene.ReferenceRootPoint(null, Unit, 0.0, 0.0, 0.0, 100.0));

            scene.SetStaticView(30, 400, 210, 0, 0);
            var p = scene.ReferenceRootPoint(ZeroFrame(), Unit, 0.0, 0.0, 0.0, 100.0);
            Assert.NotNull(p);
            Assert.Equal(210, p!.Value.X, 10);
            Assert.Equal(400, p.Value.Y, 10);
        }
    }
}
