using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.PointingRayHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Инвариант записи владельца по фикстуре показов (S127): сходимость решателя.</summary>
    public class PointingRayOwnerRecordingTests
    {
        /// <summary>Диагональ экрана владельца в фикстуре, дюймы.</summary>
        private const double FixtureDiagonalIn = 65.0;

        /// <summary>Поиск корня репозитория от каталога сборки тестов вверх до DanceLab.sln.</summary>
        private static string? FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName;
        }

        private sealed class AimItem
        {
            public int Cycle;
            public int Pass;
            public int Point;
            public double U;
            public double V;
            public string Hand = "";
            public Dictionary<string, Vec3> Joints = new Dictionary<string, Vec3>();
        }

        private static List<AimItem> LoadItems(string fixturePath)
        {
            var root = JsonNode.Parse(File.ReadAllText(fixturePath));
            var items = new List<AimItem>();
            foreach (var node in root.Get("items").Array)
            {
                var item = new AimItem
                {
                    Cycle = (int)node.GetNum("cycle"),
                    Pass = (int)node.GetNum("pass"),
                    Point = (int)node.GetNum("point"),
                    U = node.GetNum("u"),
                    V = node.GetNum("v"),
                    Hand = node.GetStr("hand"),
                };
                foreach (var pair in node.Get("joints").Object!)
                {
                    var j = pair.Value;
                    item.Joints[pair.Key] = new Vec3(j.GetNum("x"), j.GetNum("y"), j.GetNum("z"));
                }

                items.Add(item);
            }

            return items;
        }

        /// <summary>Поза показа из суставов фикстуры (позиции в метрах; происхождение фикстура не хранит — все считаются измеренными).</summary>
        private static ReconstructedPose PoseOf(AimItem item)
        {
            var list = new List<ReconstructedJoint>(item.Joints.Count);
            foreach (var pair in item.Joints)
            {
                list.Add(new ReconstructedJoint(pair.Key, pair.Value.X, pair.Value.Y, pair.Value.Z, JointOrigin.Measured, 1.0));
            }

            return new ReconstructedPose(0, list);
        }

        private static PointingHand HandOf(string hand)
        {
            return hand == "Left" ? PointingHand.Left : PointingHand.Right;
        }

        /// <summary>Луч показа: указанный вариант луча или null, если нужного сустава нет.</summary>
        private static AimRay? TryRay(AimItem item, bool eyeRay)
        {
            var joints = item.Joints;
            var hand = HandOf(item.Hand);
            if (!joints.TryGetValue("Head", out var head)
                || !joints.TryGetValue("Shoulder" + item.Hand, out var shoulder)
                || !joints.TryGetValue("Wrist" + item.Hand, out var wrist))
            {
                return null;
            }

            if (!eyeRay)
            {
                return new AimRay(shoulder, wrist - shoulder);
            }

            var tip = PointingRay.Tip(PoseOf(item), hand);
            if (tip == null)
            {
                return null;
            }

            var origin = PointingRay.Eye(head, shoulder, tip.Value);
            return new AimRay(origin, tip.Value - origin);
        }

        private static List<ScreenAim> Aims(IEnumerable<AimItem> subset, bool eyeRay)
        {
            var aims = new List<ScreenAim>();
            foreach (var item in subset)
            {
                if (TryRay(item, eyeRay) is AimRay ray)
                {
                    aims.Add(new ScreenAim(item.U, item.V, ray));
                }
            }

            return aims;
        }

        /// <summary>
        /// Инвариант записи владельца (20.12.2026, 40 принятых показов, два круга настройки):
        /// луч указания «точка глаз → кончик кисти» по показам проходов 1..k сходится — после
        /// k = 2 среднее остатков показов прохода 2 не больше 0,100 м (факт 0,080 и 0,060),
        /// после k = 4 MeanResidualM не больше 0,070 м (факт 0,052 и 0,059); прежний луч
        /// «плечо → запястье» после k = 4 даёт MeanResidualM не меньше 0,150 м (факт 0,160
        /// и 0,172). Файла фикстуры нет — пропуск.
        /// </summary>
        [SkippableFact]
        public void OwnerRecording_PointingRay_SolverConverges()
        {
            var fixturePath = FindRepoRoot() == null
                ? null
                : Path.Combine(FindRepoRoot()!, "data", "preview", "pointing-fixture-20261220.json");
            Skip.IfNot(fixturePath != null && File.Exists(fixturePath),
                "нет фикстуры записи владельца (" + (fixturePath ?? "корень репозитория не найден") + ")");

            var items = LoadItems(fixturePath!);
            Assert.True(items.Count > 0, "фикстура без показов");
            foreach (var cycle in new[] { 1, 2 })
            {
                var ordered = items.Where(i => i.Cycle == cycle)
                    .OrderBy(i => i.Pass).ThenBy(i => i.Point).ToList();
                Assert.True(ordered.Count > 0, "круг " + cycle + " без показов");

                // Последовательные решения: после прохода k решатель по показам проходов 1..k,
                // начальное приближение — плоскость прошлого решения (первое — null).
                ScreenPlane? previousEye = null;
                ScreenPlane? previousShoulder = null;
                for (var k = 1; k <= 4; k++)
                {
                    var subset = ordered.Where(i => i.Pass <= k).ToList();
                    var eye = ScreenSolver.SolveByTargets(Aims(subset, eyeRay: true), FixtureDiagonalIn, previousEye);
                    previousEye = eye.Plane;

                    var shoulder = ScreenSolver.SolveByTargets(Aims(subset, eyeRay: false), FixtureDiagonalIn, previousShoulder);
                    previousShoulder = shoulder.Plane;

                    if (k == 2)
                    {
                        // Среднее остатков показов прохода 2 на решённой плоскости.
                        var pass2 = Aims(ordered.Where(i => i.Pass == 2).ToList(), eyeRay: true);
                        Assert.True(eye.Plane != null, "круг " + cycle + ": после прохода 2 плоскости нет");
                        var mean = pass2.Average(a => ScreenSolver.ResidualM(eye.Plane!, a));
                        Assert.True(mean <= 0.100, "круг " + cycle + ": среднее остатков прохода 2 после k=2 "
                            + mean.ToString("0.000", CultureInfo.InvariantCulture) + " м при допуске 0,100");
                    }

                    if (k == 4)
                    {
                        Assert.True(eye.Plane != null, "круг " + cycle + ": после прохода 4 плоскости нет");
                        Assert.True(eye.MeanResidualM <= 0.070, "круг " + cycle + ": MeanResidualM луча указания после k=4 "
                            + eye.MeanResidualM.ToString("0.000", CultureInfo.InvariantCulture) + " м при допуске 0,070");
                        Assert.True(shoulder.MeanResidualM >= 0.150, "круг " + cycle + ": MeanResidualM луча «плечо → запястье» после k=4 "
                            + shoulder.MeanResidualM.ToString("0.000", CultureInfo.InvariantCulture) + " м, ожидалось не меньше 0,150");
                    }
                }
            }
        }
    }
}
