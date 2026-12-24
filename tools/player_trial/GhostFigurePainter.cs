using System;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Фигура призрака (S43, S20): тело капсулами-конусами одним проходом — конечности тремя слоями
    /// (ободок + перед/зад со смещением в 3D по forward торса до проекции), панели торса, бейсболка
    /// с козырьком вперёд по heading, стрелка направления на полу. Построение фигуры вынесено из
    /// GhostCanvas.DrawGhost слово в слово (T111f8ea3); состояние холста (длины костей, флаг стрелки,
    /// проекция сцены, сдвиги головы) передаётся параметрами.
    /// </summary>
    internal static class GhostFigurePainter
    {
        /// <summary>Смещение слоёв переда/зада капсул в 3D: радиус кости * 0.75 — при виде в лоб/спину один слой почти полностью перекрывает другой (S20, E7).</summary>
        private const double FrontBackOffsetFrac = 0.75;

        /// <summary>Толщина слоёв переда/зада: ~85% прежней базовой капсулы — ядро поверхности (S20, E7).</summary>
        private const double FrontBackWidthFrac = 0.85;

        /// <summary>Смещение панелей торса: доли длины ноги (0.08 * рост в долях, S20).</summary>
        private const double TorsoPanelOffsetFrac = 0.08;

        /// <summary>Длина стрелки направления на полу: доли длины ноги (S20).</summary>
        private const double ArrowLengthFrac = 0.35;

        /// <summary>Непрозрачность стрелки на полу.</summary>
        private const double ArrowOpacity = 0.55;

        /// <summary>Угол косок наконечника стрелки от оси, радиан (~26°).</summary>
        private const double ArrowBarbAngleRad = 0.45;

        /// <summary>
        /// Прямая кинематика: корень от RootForward/RootSide/RootHeight с heading, торс по lean/turn, кости по направлениям
        /// канонической позы. Разметка переда/зада (S20): конечности — конусы с закруглёнными концами тремя слоями
        /// (ободок + перед/зад со смещением в 3D по fwdT до проекции, ближний слой поверх дальнего), панели торса
        /// ±fwdT*0.08*leg, бейсболка с козырьком вперёд по heading, стрелка направления на полу от проекции корня
        /// вперёд по heading.
        /// rootShiftU — сдвиг корня по вертикали в долях длины ноги (S32: эталон опускается на пол, у пользователя 0).
        /// </summary>
        internal static void DrawGhost(DrawingContext dc, CanonicalFrame f, Color baseColor, GhostSkin skin, double[]? deviation, double opacity,
                double cx, double cy, double scale, double rootShiftU, GhostLengths lengths, GhostSceneView scene, bool showDirectionArrow,
                double headShiftXM = 0.0, double headShiftYM = 0.0)
        {
            var l = lengths;
            var j = GhostPoseSolver.Solve(f, l, rootShiftU, headShiftXM, headShiftYM); // сдвиг головы только у эталона (S81, T78)
            var leg = Math.Max(l.LegLength, 0.1);

            // экран: 3D-проекция сцены (S18); F — перспективный множитель для радиусов
            Point P(GhostVec p) => scene.Project(p.X, p.Y, p.Z, cx, cy, scale);
            double F(GhostVec p) => scene.DepthFactor(p.X, p.Z);
            void Line(GhostVec a, GhostVec b, double widthPx, Color color, double alpha)
            {
                var brush = GhostSkin.Fade(color, alpha);
                dc.DrawLine(new Pen(brush, widthPx) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, P(a), P(b));
            }

            // капсула конечности — конус с закруглёнными концами (S43): пиксельный радиус каждого конца =
            // радиус сустава в метрах × scale × глубина конца; три слоя одной формы (S20, E7): тонкий
            // ободок базы, поверх зад и перед ядром ~85% со смещением концов в 3D по fwdT до проекции;
            // слои красятся цветом стороны (S1 trial-ghost-sides.md): чётные индексы — левые кости
            // (uArmL, lArmL, thighL, shinL), нечётные — правые; ближний к камере слой рисуется последним —
            // сзади виден тёмный оттенок стороны, спереди яркий, в профиль слои сходятся на ребре ободка
            void Capsule(int index, GhostVec a, GhostVec b, double radiusA, double radiusB)
            {
                if (!f.BoneValid[index])
                {
                    return;
                }

                void Cone(GhostVec from, GhostVec to, double raPx, double rbPx, Color color, double alpha)
                {
                    dc.DrawGeometry(GhostSkin.Fade(color, alpha), null, GhostRenderHelpers.ConeGeometry(P(from), P(to), raPx, rbPx));
                }

                var raPx = radiusA * scale * F(a);
                var rbPx = radiusB * scale * F(b);
                var side = (index & 1) == 0 ? skin.Left : skin.Right;
                var paint = deviation != null ? GhostSkin.DeviationColor(deviation[index], baseColor) : side.Rim;
                Cone(a, b, raPx, rbPx, paint, 1.0);
                var offA = j.FwdT * (radiusA * FrontBackOffsetFrac);
                var offB = j.FwdT * (radiusB * FrontBackOffsetFrac);
                var layerRa = raPx * FrontBackWidthFrac;
                var layerRb = rbPx * FrontBackWidthFrac;
                if (F(a + offA) >= F(a - offA))
                {
                    Cone(a - offA, b - offB, layerRa, layerRb, side.Back, skin.BackOpacity);
                    Cone(a + offA, b + offB, layerRa, layerRb, side.Front, skin.FrontOpacity);
                }
                else
                {
                    Cone(a + offA, b + offB, layerRa, layerRb, side.Front, skin.FrontOpacity);
                    Cone(a - offA, b - offB, layerRa, layerRb, side.Back, skin.BackOpacity);
                }
            }

            // стрелка направления на полу (S20): от проекции корня на пол вперёд по heading, до полупрозрачной фигуры
            if (showDirectionArrow)
            {
                var rootFloor = new GhostVec(j.Root.X, 0, j.Root.Z);
                var arrowLen = ArrowLengthFrac * leg;
                var arrowTip = rootFloor + (j.FwdH * arrowLen);
                var arrowWidth = Math.Max(2.0 * F(rootFloor), 1.5);
                Line(rootFloor, arrowTip, arrowWidth, baseColor, ArrowOpacity);
                var barbLen = arrowLen * 0.3;
                Line(arrowTip, arrowTip + (GhostVec.RotateY(j.FwdH, ArrowBarbAngleRad) * (-barbLen)), arrowWidth * 0.8, baseColor, ArrowOpacity);
                Line(arrowTip, arrowTip + (GhostVec.RotateY(j.FwdH, -ArrowBarbAngleRad) * (-barbLen)), arrowWidth * 0.8, baseColor, ArrowOpacity);
            }

            dc.PushOpacity(opacity);

            // туловище: базовый четырёхугольник с краской отклонений + панели переда/зада ±fwdT (S20)
            Color torsoColor;
            if (deviation != null)
            {
                var sum = 0.0;
                var n = 0;
                for (var i = 0; i < deviation.Length; i++)
                {
                    if (f.BoneValid[i])
                    {
                        sum += deviation[i];
                        n++;
                    }
                }

                torsoColor = n > 0 ? GhostSkin.DeviationColor(sum / n, baseColor) : baseColor;
            }
            else
            {
                torsoColor = baseColor;
            }

            var torsoBrush = new SolidColorBrush(torsoColor);
            var fNeck = F(j.Neck); // толщина торса и позвоночника по глубине шеи
            dc.DrawGeometry(torsoBrush, new Pen(torsoBrush, 0.04 * scale * fNeck) { LineJoin = PenLineJoin.Round }, GhostRenderHelpers.Quad(P(j.ShL), P(j.ShR), P(j.HipR), P(j.HipL)));

            // панели торса: те же слои перед/зад, что у капсул; ближний к камере поверх
            var panelOff = j.FwdT * (TorsoPanelOffsetFrac * leg);
            var panelPenWidth = 0.02 * scale * fNeck;
            var frontNearer = F(j.Neck + panelOff) >= F(j.Neck - panelOff);
            void Panel(GhostVec off, Color color, double alpha)
            {
                var brush = GhostSkin.Fade(color, alpha);
                dc.DrawGeometry(brush, new Pen(brush, panelPenWidth) { LineJoin = PenLineJoin.Round }, GhostRenderHelpers.Quad(P(j.ShL + off), P(j.ShR + off), P(j.HipR + off), P(j.HipL + off)));
            }

            if (frontNearer)
            {
                Panel(-panelOff, skin.Back, skin.PanelBackOpacity);
                Panel(panelOff, skin.Front, skin.PanelFrontOpacity);
            }
            else
            {
                Panel(panelOff, skin.Front, skin.PanelFrontOpacity);
                Panel(-panelOff, skin.Back, skin.PanelBackOpacity);
            }

            dc.DrawLine(new Pen(torsoBrush, 0.02 * scale * fNeck) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, P(j.Root), P(j.Neck));

            // голова и бейсболка (S20, S27): купол — верх эллипса головы над хордой, увеличен на 6%,
            // сплошная заливка Cap — виден спереди, сзади и сбоку; козырёк наклонён вниз на 22° и
            // торчит вперёд по heading — маркер переда фигуры. Порядок: сзади козырёк за головой —
            // рисуется до эллипса, спереди — после эллипса и до купола
            var fHead = F(j.HeadC);
            var headP = P(j.HeadC);
            var rx = l.HeadR * scale * fHead;
            var ry = l.HeadR * 1.15 * scale * fHead;
            var capK = 0.25; // хорда купола на 0.25*ry выше центра эллипса головы
            var capRx = rx * 1.06;
            var capRy = ry * 1.06;
            var capHalfW = capRx * Math.Sqrt(1 - (capK * capK));
            var capChordY = headP.Y - (capK * capRy);
            var tilt = 22 * Math.PI / 180; // козырёк наклонён вниз (S27)
            var fv = (j.FwdH * Math.Cos(tilt)) - (new GhostVec(0, 1, 0) * Math.Sin(tilt));
            var brimBaseL = j.HeadC - (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimBaseR = j.HeadC + (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimTipL = brimBaseL + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR)) + (j.LeftH * (0.55 * l.HeadR));
            var brimTipR = brimBaseR + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR)) - (j.LeftH * (0.55 * l.HeadR));
            void Brim()
            {
                dc.DrawGeometry(GhostSkin.Fade(skin.Brim, 1.0), null, GhostRenderHelpers.Quad(P(brimBaseL), P(brimBaseR), P(brimTipR), P(brimTipL)));
            }

            var brimAhead = F(j.HeadC + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR * 0.5))) > fHead;
            if (!brimAhead)
            {
                Brim();
            }

            dc.DrawEllipse(torsoBrush, null, headP, rx, ry);
            if (brimAhead)
            {
                Brim();
            }

            var crown = new StreamGeometry();
            using (var ctx = crown.Open())
            {
                ctx.BeginFigure(new Point(headP.X - capHalfW, capChordY), true, true);
                ctx.ArcTo(new Point(headP.X + capHalfW, capChordY), new Size(capRx, capRy), 0, false, SweepDirection.Clockwise, true, false);
            }

            crown.Freeze();
            dc.DrawGeometry(GhostSkin.Fade(skin.Cap, 1.0), null, crown);

            // капсулы по костям: индекс = порядок CanonicalFrame.BoneNames (индекс отклонения и цвет
            // стороны — чётные левые, нечётные правые, S1 trial-ghost-sides.md); радиусы суставов
            // (S43): соседние сегменты делят радиус в общем суставе (колено и локоть — среднее соседних)
            var rHip = 0.17 * l.Thigh;
            var rKnee = 0.5 * ((0.17 * l.Thigh) + (0.12 * l.Shin));
            var rAnkle = 0.12 * l.Shin;
            var rSh = 0.17 * l.UpperArm;
            var rElbow = 0.5 * ((0.17 * l.UpperArm) + (0.14 * l.LowerArm));
            var rWrist = 0.14 * l.LowerArm;
            Capsule(0, j.ShL, j.ElbowL, rSh, rElbow);
            Capsule(1, j.ShR, j.ElbowR, rSh, rElbow);
            Capsule(2, j.ElbowL, j.WristL, rElbow, rWrist);
            Capsule(3, j.ElbowR, j.WristR, rElbow, rWrist);
            Capsule(4, j.HipL, j.KneeL, rHip, rKnee);
            Capsule(5, j.HipR, j.KneeR, rHip, rKnee);
            Capsule(6, j.KneeL, j.AnkleL, rKnee, rAnkle);
            Capsule(7, j.KneeR, j.AnkleR, rKnee, rAnkle);

            dc.Pop();
        }
    }
}
