using System;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Кадр сцены призрака с камерой и проекцией (S18, S26): следящий кадр SceneFollower (масштаб,
    /// линия пола, цель камеры), перспектива f = D / (D + pz'') и измерения габаритов призрака
    /// в пикселях панели сцены той же проекцией (S34, S43). Вынесено из GhostCanvas (T111f8ea2):
    /// состояние позы эталона (reference, длины костей, поправка корня, сдвиги головы) передаётся
    /// явными параметрами, WPF-элемент и отрисовка остаются на холсте. Без зеркала: вид призрака
    /// совпадает с ракурсом видео (сверено с keypoints2d по всем камерам).
    /// </summary>
    internal sealed class GhostSceneView
    {
        /// <summary>Расстояние камеры сцены, м (S18).</summary>
        internal const double CameraDistanceM = 4.0;

        /// <summary>Высота центра сцены: камера смотрит на эту высоту, м.</summary>
        internal const double SceneCenterYm = 0.9;

        private readonly SceneFollower sceneFollower = new SceneFollower();

        /// <summary>Последний кадр сцены от SceneFollower.</summary>
        private SceneFollower.Frame sceneFrame;

        /// <summary>Кадр сцены ведётся SceneFollower (рамка видео пришла хотя бы раз).</summary>
        private bool framed;

        private double cameraYawRad;

        /// <summary>Цель камеры сцены в мире, м (S26): из SceneFollower при framed, иначе (0, 0); точка (targetXm, 0, targetZm) проецируется в (cx, FloorScreenY).</summary>
        private double targetXm, targetZm;

        /// <summary>Последний известный корень эталона в мире (цель камеры), старт (0, 0, 0).</summary>
        private GhostVec lastRoot;

        /// <summary>Азимут камеры сцены (S18): радиан относительно фронта сцены; 0 — фронтальный вид (c05). Синхронизируется свойством GhostCanvas.CameraYawRad.</summary>
        internal double CameraYawRad { get => cameraYawRad; set => cameraYawRad = value; }

        /// <summary>Последний кадр сцены от SceneFollower (S26): масштаб, линия пола, центр и цель камеры.</summary>
        internal SceneFollower.Frame Frame => sceneFrame;

        /// <summary>Кадр сцены ведётся SceneFollower (рамка видео пришла хотя бы раз).</summary>
        internal bool Framed => framed;

        /// <summary>Цель камеры по X после <see cref="UpdateCameraTarget"/> (S26): холст держит зеркало для DrawFloor/DrawLabels.</summary>
        internal double TargetXm => targetXm;

        /// <summary>Цель камеры по Z после <see cref="UpdateCameraTarget"/> (S26).</summary>
        internal double TargetZm => targetZm;

        /// <summary>
        /// Масштаб кадра сцены (S26) с защитой: NaN, Infinity и <= 0 заменяются на запасной
        /// fallbackScale (холст передаёт ActualHeight / 3.2 — запасной широкий вид, как в OnRender).
        /// </summary>
        internal double EffectiveScale(double fallbackScale)
        {
            var scale = sceneFrame.ScalePxPerM;
            return double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0 ? fallbackScale : scale;
        }

        /// <summary>
        /// Кадр сцены из рамки танцора (S26, S44, S45) — расчёт перенесён из GhostCanvas.SetFrame
        /// (T111f8ea2): габарит позы эталона в метрах считается здесь (GhostPoseSolver.PoseSize с
        /// поправкой корня groundShiftU и сдвигами головы) и идёт в SceneFollower вместе с ростом
        /// призрака (lengths.HeightM). Призрак получает тот же размер на экране, что танцор (с допуском
        /// S44), стоит в точке корня танцора (S45), камера следует за корнем эталона (lastRoot).
        /// </summary>
        internal void SetFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
                double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
                double curLeftPx, double curRightPx, double panelW, double panelH, double sliderZoom,
                CanonicalFrame? reference, GhostLengths lengths, double groundShiftU, double headShiftXM, double headShiftYM)
        {
            if (reference != null)
            {
                lastRoot = GhostPoseSolver.RootOf(reference, lengths);
            }

            GhostPoseSolver.PoseSize(reference, lengths, groundShiftU, headShiftXM, headShiftYM, cameraYawRad, out var poseW, out var poseH);
            sceneFrame = sceneFollower.Update(hasBox, topPx, bottomPx, leftPx, rightPx, feetYPx, rootXpx,
                    curTopPx, curBottomPx, curFeetYPx, curLeftPx, curRightPx,
                    poseW, poseH, lengths.HeightM, panelW, panelH, sliderZoom, lastRoot.X, lastRoot.Z);
            framed = true;
        }

        /// <summary>
        /// Статичный вид для миниатюр (specs/player/trial-pre-game.md, S65, T69): масштаб, линия пола
        /// и экранная ось корня заданы напрямую, цель камеры — корень позы эталона (rootXm, rootZm),
        /// фигура не смещается вбок, когда корень не в центре сцены; SceneFollower не вызывается,
        /// рендер идёт по этому кадру. Перенесено из GhostCanvas.SetStaticView (T111f8ea2).
        /// </summary>
        internal void SetStaticView(double scalePxPerM, double floorScreenY, double centerScreenX, double rootXm, double rootZm)
        {
            sceneFrame = new SceneFollower.Frame(scalePxPerM, floorScreenY, centerScreenX, rootXm, rootZm);
            framed = true;
            UpdateCameraTarget();
        }

        /// <summary>Сброс кадра сцены для нового прогона сглаживания: тур (S34) пересоздаёт следящий кадр и прокручивает сглаживание заново.</summary>
        internal void Reset()
        {
            framed = false;
            sceneFollower.Reset();
        }

        /// <summary>Цель камеры сцены из последнего кадра SceneFollower (S26) — общая для OnRender и измерений габаритов.</summary>
        internal void UpdateCameraTarget()
        {
            targetXm = sceneFrame.TargetXm;
            targetZm = sceneFrame.TargetZm;
        }

        /// <summary>
        /// Проекция точки мира (S18) относительно цели камеры (S26): сначала вычитается (targetXm, targetZm),
        /// затем поворот мира на -(yaw + фронт сцены) вокруг вертикали матрицей 3x3, камера на D м:
        /// f = D / (D + pz''), экран x' = cx + px''·f·s, y' = cy - (py - центр)·f·s.
        /// Без зеркала: вид призрака совпадает с ракурсом видео (сверено с keypoints2d по всем камерам).
        /// </summary>
        internal Point Project(double x, double y, double z, double cx, double cy, double scale)
        {
            x -= targetXm;
            z -= targetZm;
            var th = cameraYawRad + GhostPoseSolver.StageFrontOffsetRad;
            var c = Math.Cos(th);
            var s = Math.Sin(th);
            var px = (x * c) - (z * s);    // поворот мира на -тета
            var pz = -((x * s) + (z * c)); // глубина после поворота: вперёд от камеры — минус
            var f = CameraDistanceM / (CameraDistanceM + pz);
            return new Point(cx + (px * f * scale), cy - ((y - SceneCenterYm) * f * scale));
        }

        /// <summary>Перспективный множитель f той же проекции по (x, z) — для радиуса капсулы и толщины линий.</summary>
        internal double DepthFactor(double x, double z)
        {
            x -= targetXm;
            z -= targetZm;
            var th = cameraYawRad + GhostPoseSolver.StageFrontOffsetRad;
            var c = Math.Cos(th);
            var s = Math.Sin(th);
            return CameraDistanceM / (CameraDistanceM - ((x * s) + (z * c)));
        }

        /// <summary>
        /// Габарит нарисованного кадра в пикселях панели сцены — общий расчёт ReferenceBounds и UserBounds
        /// GhostCanvas (S34, S43): голова с куполом бейсболки (радиус 1.06) и козырьком, концы костей,
        /// расширенные на радиусы конусов в суставах (S43), по масштабу, центру и цели камеры текущего
        /// кадра сцены (S26). Перенесено из GhostCanvas.BoundsOf (T111f8ea2): длины костей и запасной
        /// масштаб (у холста ActualHeight / 3.2) передаются параметрами.
        /// </summary>
        internal Rect BoundsOf(CanonicalFrame rf, GhostLengths lengths, double rootShiftU, double headShiftXM, double headShiftYM, double fallbackScale)
        {
            UpdateCameraTarget();

            // масштаб и центр — те же формулы кадра сцены, что в OnRender (S26), с той же защитой масштаба
            var scale = EffectiveScale(fallbackScale);

            var cx = sceneFrame.CenterScreenX;
            var cy = sceneFrame.FloorScreenY - (SceneCenterYm * scale);

            var l = lengths;
            var j = GhostPoseSolver.Solve(rf, l, rootShiftU, headShiftXM, headShiftYM);
            Point P(GhostVec p) => Project(p.X, p.Y, p.Z, cx, cy, scale);
            double F(GhostVec p) => DepthFactor(p.X, p.Z);

            var minX = double.PositiveInfinity;
            var minY = double.PositiveInfinity;
            var maxX = double.NegativeInfinity;
            var maxY = double.NegativeInfinity;
            void Take(Point p)
            {
                minX = Math.Min(minX, p.X);
                maxX = Math.Max(maxX, p.X);
                minY = Math.Min(minY, p.Y);
                maxY = Math.Max(maxY, p.Y);
            }

            // голова: центр, расширенный на купольные радиусы (купол 1.06 накрывает эллипс головы 1.0)
            var fHead = F(j.HeadC);
            var headP = P(j.HeadC);
            var rx = l.HeadR * scale * fHead * 1.06;
            var ry = l.HeadR * 1.15 * scale * fHead * 1.06;
            Take(new Point(headP.X - rx, headP.Y - ry));
            Take(new Point(headP.X + rx, headP.Y + ry));

            // козырёк бейсболки: та же геометрия, что в DrawGhost (S20, S27)
            var tilt = 22 * Math.PI / 180;
            var fv = (j.FwdH * Math.Cos(tilt)) - (new GhostVec(0, 1, 0) * Math.Sin(tilt));
            var brimBaseL = j.HeadC - (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimBaseR = j.HeadC + (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimTipL = brimBaseL + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR)) + (j.LeftH * (0.55 * l.HeadR));
            var brimTipR = brimBaseR + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR)) - (j.LeftH * (0.55 * l.HeadR));
            Take(P(brimBaseL));
            Take(P(brimBaseR));
            Take(P(brimTipL));
            Take(P(brimTipR));

            // кость: оба конца валидной кости, расширенные на радиус конуса сустава в пикселях
            // (те же радиусы проксимального и дистального концов, что Capsule, S43)
            void Bone(int index, GhostVec a, GhostVec b, double radiusA, double radiusB)
            {
                if (!rf.BoneValid[index])
                {
                    return;
                }

                var pa = P(a);
                var ra = radiusA * scale * F(a);
                Take(new Point(pa.X - ra, pa.Y - ra));
                Take(new Point(pa.X + ra, pa.Y + ra));
                var pb = P(b);
                var rb = radiusB * scale * F(b);
                Take(new Point(pb.X - rb, pb.Y - rb));
                Take(new Point(pb.X + rb, pb.Y + rb));
            }

            var rHip = 0.17 * l.Thigh;
            var rKnee = 0.5 * ((0.17 * l.Thigh) + (0.12 * l.Shin));
            var rAnkle = 0.12 * l.Shin;
            var rSh = 0.17 * l.UpperArm;
            var rElbow = 0.5 * ((0.17 * l.UpperArm) + (0.14 * l.LowerArm));
            var rWrist = 0.14 * l.LowerArm;
            Bone(0, j.ShL, j.ElbowL, rSh, rElbow);
            Bone(1, j.ShR, j.ElbowR, rSh, rElbow);
            Bone(2, j.ElbowL, j.WristL, rElbow, rWrist);
            Bone(3, j.ElbowR, j.WristR, rElbow, rWrist);
            Bone(4, j.HipL, j.KneeL, rHip, rKnee);
            Bone(5, j.HipR, j.KneeR, rHip, rKnee);
            Bone(6, j.KneeL, j.AnkleL, rKnee, rAnkle);
            Bone(7, j.KneeR, j.AnkleR, rKnee, rAnkle);

            return new Rect(minX, minY, maxX - minX, maxY - minY);
        }

        /// <summary>
        /// Экранная точка корня эталон-призрака: проекция мировой точки (Root.X, Root.Y, Root.Z) из
        /// Solve(reference, lengths, −groundShiftU) той же проекцией, что ReferenceBounds — те же
        /// масштаб, центр и цель камеры. Эталона нет — null. Перенесено из GhostCanvas
        /// (T111f8ea2): длина костей и запасной масштаб передаются параметрами.
        /// </summary>
        internal Point? ReferenceRootPoint(CanonicalFrame? reference, GhostLengths lengths, double groundShiftU, double headShiftXM, double headShiftYM, double fallbackScale)
        {
            if (reference == null)
            {
                return null;
            }

            var rf = reference;
            UpdateCameraTarget();

            // масштаб и центр — те же формулы кадра сцены, что в OnRender и ReferenceBounds (S26)
            var scale = EffectiveScale(fallbackScale);

            var cx = sceneFrame.CenterScreenX;
            var cy = sceneFrame.FloorScreenY - (SceneCenterYm * scale);

            var j = GhostPoseSolver.Solve(rf, lengths, -groundShiftU, headShiftXM, headShiftYM);
            return Project(j.Root.X, j.Root.Y, j.Root.Z, cx, cy, scale);
        }
    }
}
