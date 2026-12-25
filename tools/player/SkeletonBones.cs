// T111f8ea4: топология костей и отрисовка скелета человека, вынесены из SceneCanvas.cs
// (дробление длинного файла по правилу размеров). Код перенесён слово в слово; отрисовка
// подписи id идёт через делегат drawText, замер текста (MakeText) остаётся в SceneCanvas.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Скелет человека (specs/player/player.md S16): кости парами суставов
    /// (корень-грудь-шея-голова, линия плеч, линия бёдер, плечо-локоть-кисть,
    /// бедро-колено-стопа, крест плечо-бедро своего борта); измеренные суставы (Measured)
    /// сплошной линией цветом человека, достроенные (Reconstructed/Extrapolated) золотым,
    /// Invalid пропускаются. Цвет человека — по id (палитра из 4), подпись id рядом с корнем.
    /// Общий для всех видов SceneCanvas: рисует в контекст или собирает фигуры в sink.</summary>
    internal static class SkeletonBones
    {
        private static readonly Color Gold = Colors.Gold;

        /// <summary>Палитра цветов людей по id (4 цвета, id берётся по модулю).</summary>
        private static readonly Color[] PersonColors =
        {
            Color.FromRgb(0x64, 0xb5, 0xf6),
            Color.FromRgb(0xff, 0xb7, 0x4d),
            Color.FromRgb(0x81, 0xc7, 0x84),
            Color.FromRgb(0xba, 0x68, 0xc8),
        };

        /// <summary>Группы имён суставов у реконструкции: Kinect, Nuitrack и канонические (как в Canonicalizer.Names).</summary>
        private static readonly string[] RootNames = { "SpineBase", "Waist", "root" };
        private static readonly string[] ChestNames = { "SpineMid", "Torso", "Chest", "chest" };
        private static readonly string[] NeckNames = { "Neck", "neck" };
        private static readonly string[] HeadNames = { "Head", "head" };
        private static readonly string[] ShoulderLNames = { "ShoulderLeft", "LeftShoulder", "shoulder_l" };
        private static readonly string[] ShoulderRNames = { "ShoulderRight", "RightShoulder", "shoulder_r" };
        private static readonly string[] ElbowLNames = { "ElbowLeft", "LeftElbow", "elbow_l" };
        private static readonly string[] ElbowRNames = { "ElbowRight", "RightElbow", "elbow_r" };
        private static readonly string[] WristLNames = { "WristLeft", "LeftWrist", "wrist_l" };
        private static readonly string[] WristRNames = { "WristRight", "RightWrist", "wrist_r" };
        private static readonly string[] HipLNames = { "HipLeft", "LeftHip", "hip_l" };
        private static readonly string[] HipRNames = { "HipRight", "RightHip", "hip_r" };
        private static readonly string[] KneeLNames = { "KneeLeft", "LeftKnee", "knee_l" };
        private static readonly string[] KneeRNames = { "KneeRight", "RightKnee", "knee_r" };
        private static readonly string[] AnkleLNames = { "AnkleLeft", "LeftAnkle", "ankle_l" };
        private static readonly string[] AnkleRNames = { "AnkleRight", "RightAnkle", "ankle_r" };

        private static readonly string[][][] BonePairs =
        {
            new[] { RootNames, ChestNames },
            new[] { ChestNames, NeckNames },
            new[] { NeckNames, HeadNames },
            new[] { ShoulderLNames, ShoulderRNames },
            new[] { ShoulderLNames, ElbowLNames },
            new[] { ElbowLNames, WristLNames },
            new[] { ShoulderRNames, ElbowRNames },
            new[] { ElbowRNames, WristRNames },
            new[] { HipLNames, HipRNames },
            new[] { HipLNames, KneeLNames },
            new[] { KneeLNames, AnkleLNames },
            new[] { HipRNames, KneeRNames },
            new[] { KneeRNames, AnkleRNames },
            new[] { ShoulderLNames, HipLNames },
            new[] { ShoulderRNames, HipRNames },
        };

        /// <summary>Суставы позы без Invalid: первое вхождение имени выигрывает (S16).</summary>
        private static Dictionary<string, ReconstructedJoint> ValidJoints(ReconstructedPose pose)
        {
            var joints = new Dictionary<string, ReconstructedJoint>();
            foreach (var j in pose.Joints)
            {
                if (j.Origin != JointOrigin.Invalid && !joints.ContainsKey(j.Name))
                {
                    joints[j.Name] = j;
                }
            }

            return joints;
        }

        /// <summary>Отрисовка скелета одного человека (S16): кости парами, точки суставов и
        /// подпись id. sink != null — фигуры собираются в список (аксонометрия), иначе
        /// рисуются в контекст (виды спереди и сверху).</summary>
        internal static void Draw(
            DrawingContext? dc,
            int id,
            ReconstructedPose pose,
            Func<ReconstructedJoint, Point> map,
            List<AxonShape>? sink,
            Action<DrawingContext, string, double, double, double, Brush> drawText)
        {
            var color = PersonColors[((id % PersonColors.Length) + PersonColors.Length) % PersonColors.Length];
            var joints = ValidJoints(pose);

            ReconstructedJoint? Find(string[] names)
            {
                foreach (var n in names)
                {
                    if (joints.TryGetValue(n, out var j))
                    {
                        return j;
                    }
                }

                return null;
            }

            void Line(Pen pen, Point a, Point b)
            {
                if (sink != null)
                {
                    sink.Add(new AxonShape { Kind = AxonShapeKind.Line, Pen = pen, A = a, B = b });
                }
                else
                {
                    dc!.DrawLine(pen, a, b); // без сборщика фигур контекст рисования обязателен
                }
            }

            void Dot(Brush? brush, Pen? pen, Point p, double r)
            {
                if (sink != null)
                {
                    sink.Add(new AxonShape { Kind = AxonShapeKind.Ellipse, Pen = pen ?? AxonGeometry.Freeze(new Pen(brush!, 1)), A = p, R = r });
                }
                else
                {
                    dc!.DrawEllipse(brush, pen, p, r, r);
                }
            }

            Point P(ReconstructedJoint j) => map(j);

            foreach (var pair in BonePairs)
            {
                var a = Find(pair[0]);
                var b = Find(pair[1]);
                if (a == null || b == null)
                {
                    continue;
                }

                var rebuilt = a.Origin != JointOrigin.Measured || b.Origin != JointOrigin.Measured;
                var brush = rebuilt ? new SolidColorBrush(Gold) : new SolidColorBrush(color);
                var pen = new Pen(brush, 3) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                Line(pen, P(a), P(b));
            }

            // точки суставов: измеренные — цветом человека, достроенные — золотым кольцом
            foreach (var j in joints.Values)
            {
                var p = P(j);
                if (j.Origin == JointOrigin.Measured)
                {
                    Dot(new SolidColorBrush(color), null, p, 3);
                }
                else
                {
                    Dot(null, new Pen(new SolidColorBrush(Gold), 1.5), p, 4);
                }
            }

            var root = Find(RootNames);
            if (root != null)
            {
                var label = "id " + id.ToString(CultureInfo.InvariantCulture);
                if (sink != null)
                {
                    sink.Add(new AxonShape { Kind = AxonShapeKind.Label, Text = label, A = new Point(P(root).X + 8, P(root).Y - 8) });
                }
                else
                {
                    drawText(dc!, label, P(root).X + 8, P(root).Y - 8, 13, new SolidColorBrush(color));
                }
            }
        }
    }
}
