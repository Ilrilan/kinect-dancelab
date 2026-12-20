using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Луч указания (specs/player/trial-scene-change.md, S127 и Contract «Ядро: луч указания»,
    /// «Ядро: состояние наведения»): формула PointingRay.Eye, запас кончика PointingRay.Tip,
    /// PointAt из трёх сдвигов и инвариант записи владельца (фикстура
    /// data/preview/pointing-fixture-20261220.json; файла нет — тест пропускается).
    /// </summary>
    public class PointingRayTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Окно регрессий, пиксели (как в GestureTests).</summary>
        private const double WindowW = 1320.0;

        private const double WindowH = 780.0;

        /// <summary>Диагональ экрана владельца в фикстуре, дюймы.</summary>
        private const double FixtureDiagonalIn = 65.0;

        private static Vec3 V(double x, double y, double z)
        {
            return new Vec3(x, y, z);
        }

        [Fact]
        public void Eye_Formula_NumbersFromSpec()
        {
            // Числа из Contract «Ядро: луч указания»: голова (0; 1,6; 2,3), плечо (0,2; 1,45; 2,3),
            // кончик (0,1; 1,5; 1,6) → Eye = (0,0468; 1,6; 2,2057).
            var eye = PointingRay.Eye(V(0.0, 1.6, 2.3), V(0.2, 1.45, 2.3), V(0.1, 1.5, 1.6));
            AssertEye(eye, 0.0468, 1.6, 2.2057);
        }

        [Fact]
        public void Eye_ShoulderUnderHead_NoSideShift()
        {
            // Плечо под головой: сдвиг в сторону нулевой; кончик на одной вертикали с головой:
            // fwd вырожден и равен (0, 0, −1) → Eye = head + (0, 0, −0,10).
            var eye = PointingRay.Eye(V(0.0, 1.6, 2.3), V(0.0, 1.45, 2.3), V(0.0, 1.5, 2.3));
            AssertEye(eye, 0.0, 1.6, 2.2);
        }

        [Fact]
        public void Eye_TipOnHeadVertical_SideShiftOnly()
        {
            // Кончик на одной вертикали с головой (fwd = (0, 0, −1)), плечо (0,2; 1,45; 2,3):
            // сдвиг только в сторону плеча → Eye = (0,0330; 1,6; 2,2).
            var eye = PointingRay.Eye(V(0.0, 1.6, 2.3), V(0.2, 1.45, 2.3), V(0.0, 1.5, 2.3));
            AssertEye(eye, 0.0330, 1.6, 2.2);
        }

        private static void AssertEye(Vec3 eye, double x, double y, double z)
        {
            Assert.True(Math.Abs(eye.X - x) <= 0.001, "x " + eye.X.ToString("0.0000", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(eye.Y - y) <= 0.001, "y " + eye.Y.ToString("0.0000", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(eye.Z - z) <= 0.001, "z " + eye.Z.ToString("0.0000", CultureInfo.InvariantCulture));
        }

        [Fact]
        public void Tip_FallbackChain_HandTipThenHandThenWrist()
        {
            var handTip = V(0.30, 1.20, 1.80);
            var hand = V(0.28, 1.24, 1.90);
            var wrist = V(0.26, 1.28, 2.00);

            // Кончик пальца есть — вернулся он.
            var full = Pose(new[]
            {
                ("HandTipRight", handTip, JointOrigin.Measured),
                ("HandRight", hand, JointOrigin.Measured),
                ("WristRight", wrist, JointOrigin.Measured),
            });
            Assert.Equal(handTip, PointingRay.Tip(full, PointingHand.Right));

            // Кончика нет — центр ладони.
            var noTip = Pose(new[]
            {
                ("HandRight", hand, JointOrigin.Measured),
                ("WristRight", wrist, JointOrigin.Measured),
            });
            Assert.Equal(hand, PointingRay.Tip(noTip, PointingHand.Right));

            // Нет и ладони — запястье.
            var wristOnly = Pose(new[] { ("WristRight", wrist, JointOrigin.Measured) });
            Assert.Equal(wrist, PointingRay.Tip(wristOnly, PointingHand.Right));

            // Сустав с происхождением Invalid пропускается: кончик потерян — вернулась ладонь.
            var tipInvalid = Pose(new[]
            {
                ("HandTipRight", handTip, JointOrigin.Invalid),
                ("HandRight", hand, JointOrigin.Measured),
                ("WristRight", wrist, JointOrigin.Measured),
            });
            Assert.Equal(hand, PointingRay.Tip(tipInvalid, PointingHand.Right));

            // Левая рука берёт свои суставы.
            var leftTip = V(-0.30, 1.20, 1.80);
            var left = Pose(new[]
            {
                ("HandTipLeft", leftTip, JointOrigin.Measured),
                ("WristLeft", wrist, JointOrigin.Measured),
                ("HandTipRight", handTip, JointOrigin.Measured),
            });
            Assert.Equal(leftTip, PointingRay.Tip(left, PointingHand.Left));

            // Рука не указана или суставов нет — null.
            Assert.Null(PointingRay.Tip(full, PointingHand.None));
            Assert.Null(PointingRay.Tip(Pose(new[] { ("HandTipLeft", leftTip, JointOrigin.Measured) }), PointingHand.Right));
            Assert.Null(PointingRay.Tip(null!, PointingHand.Right));
        }

        /// <summary>Поза из пар «имя сустава — положение» с указанным происхождением.</summary>
        private static ReconstructedPose Pose((string Name, Vec3 P, JointOrigin Origin)[] joints)
        {
            var list = new List<ReconstructedJoint>(joints.Length);
            foreach (var (name, p, origin) in joints)
            {
                list.Add(new ReconstructedJoint(name, p.X, p.Y, p.Z, origin, 1.0));
            }

            return new ReconstructedPose(0, list);
        }

        /// <summary>
        /// PointAt в точку окна кадрами шагом 1/30 с: при сдвигах демо-человека 0, −0,6 и +0,6
        /// метра курсор стоит в этой точке в пределах 3 пикселей; правая рука позы направлена
        /// к экрану (условие Directed по плечу и запястью), левая — нет.
        /// </summary>
        [Fact]
        public void PointAt_ThreeShifts_CursorOnPointAndDirectedRightOnly()
        {
            const double aimX = 950.0;
            const double aimY = 280.0;
            foreach (var shiftXM in new[] { 0.0, -0.6, 0.6 })
            {
                var pose = GestureDemo.PointAt(aimX, aimY, WindowW, WindowH, shiftXM);
                AssertDirectedToScreen(pose, "shift " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture));

                var tracker = new GestureTracker();
                GestureFrame frame = default!;
                for (var i = 0; i < 9; i++)
                {
                    frame = tracker.Update(i * Step, pose);
                }

                Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
                Assert.True(frame.Pointing.Directed, "Directed при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture));
                var ray = new AimRay(frame.Pointing.Origin, (frame.Pointing.Tip - frame.Pointing.Origin).Normalized());
                var cursor = GestureMath.ToScreen(ray, GestureDemo.Scene, WindowW, WindowH);
                Assert.True(cursor.HasValue, "луч указания не пересёк экран при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(cursor!.Value.X - aimX) <= 3.0,
                    "x при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture) + ": " + cursor.Value.X);
                Assert.True(Math.Abs(cursor!.Value.Y - aimY) <= 3.0,
                    "y при сдвиге " + shiftXM.ToString("0.0", CultureInfo.InvariantCulture) + ": " + cursor.Value.Y);
            }
        }

        /// <summary>Условие «рука направлена к экрану» по плечу и запястью порога трекера.</summary>
        private static void AssertDirectedToScreen(ReconstructedPose pose, string what)
        {
            Assert.True(DirectedToScreen(pose.Find("ShoulderRight")!, pose.Find("WristRight")!), "правая рука не направлена к экрану: " + what);
            Assert.False(DirectedToScreen(pose.Find("ShoulderLeft")!, pose.Find("WristLeft")!), "левая рука направлена к экрану: " + what);
        }

        private static bool DirectedToScreen(ReconstructedJoint s, ReconstructedJoint w)
        {
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;
            var elev = Math.Atan2(vY, Math.Sqrt((vX * vX) + (vZ * vZ)));
            var len = Math.Sqrt((vX * vX) + (vY * vY) + (vZ * vZ));
            return elev >= GestureTracker.PointElevMinRad && elev <= GestureTracker.PointElevMaxRad
                && len >= GestureTracker.ReachMinM && (s.Z - w.Z) >= GestureTracker.ForwardMinM;
        }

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

        /// <summary>Минимальный разбор JSON фикстуры (объекты, массивы, числа, строки, bool, null).</summary>
        internal sealed class JsonNode
        {
            private Dictionary<string, JsonNode>? Members;
            private List<JsonNode>? Elements;
            private double Number;
            private string Text = "";

            public Dictionary<string, JsonNode> Object => Members ?? throw new InvalidOperationException("узел не объект");

            public List<JsonNode> Array => Elements ?? throw new InvalidOperationException("узел не массив");

            public double GetNum(string key) => Get(key).Number;

            public string GetStr(string key) => Get(key).Text;

            public JsonNode Get(string key) => Object[key];

            public static JsonNode Parse(string text)
            {
                var index = 0;
                var value = ParseValue(text, ref index);
                SkipWhitespace(text, ref index);
                return value;
            }

            private static void SkipWhitespace(string s, ref int i)
            {
                while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n'))
                {
                    i++;
                }
            }

            private static JsonNode ParseValue(string s, ref int i)
            {
                SkipWhitespace(s, ref i);
                if (i >= s.Length)
                {
                    throw new FormatException("JSON оборван");
                }

                var c = s[i];
                switch (c)
                {
                    case '{':
                        return ParseObject(s, ref i);
                    case '[':
                        return ParseArray(s, ref i);
                    case '"':
                        return new JsonNode { Text = ParseString(s, ref i) };
                    case 't':
                        Expect(s, ref i, "true");
                        return new JsonNode();
                    case 'f':
                        Expect(s, ref i, "false");
                        return new JsonNode();
                    case 'n':
                        Expect(s, ref i, "null");
                        return new JsonNode();
                    default:
                        return ParseNumber(s, ref i);
                }
            }

            private static void Expect(string s, ref int i, string word)
            {
                if (i + word.Length > s.Length || s.Substring(i, word.Length) != word)
                {
                    throw new FormatException("ожидалось " + word);
                }

                i += word.Length;
            }

            private static JsonNode ParseObject(string s, ref int i)
            {
                var members = new Dictionary<string, JsonNode>();
                var node = new JsonNode { Members = members };
                i++;
                SkipWhitespace(s, ref i);
                if (i < s.Length && s[i] == '}')
                {
                    i++;
                    return node;
                }

                while (true)
                {
                    SkipWhitespace(s, ref i);
                    var key = ParseString(s, ref i);
                    SkipWhitespace(s, ref i);
                    if (i >= s.Length || s[i] != ':')
                    {
                        throw new FormatException("ожидалось двоеточие");
                    }

                    i++;
                    members[key] = ParseValue(s, ref i);
                    SkipWhitespace(s, ref i);
                    if (i >= s.Length)
                    {
                        throw new FormatException("JSON оборван в объекте");
                    }

                    if (s[i] == ',')
                    {
                        i++;
                        continue;
                    }

                    if (s[i] == '}')
                    {
                        i++;
                        return node;
                    }

                    throw new FormatException("ожидалась запятая или конец объекта");
                }
            }

            private static JsonNode ParseArray(string s, ref int i)
            {
                var elements = new List<JsonNode>();
                var node = new JsonNode { Elements = elements };
                i++;
                SkipWhitespace(s, ref i);
                if (i < s.Length && s[i] == ']')
                {
                    i++;
                    return node;
                }

                while (true)
                {
                    elements.Add(ParseValue(s, ref i));
                    SkipWhitespace(s, ref i);
                    if (i >= s.Length)
                    {
                        throw new FormatException("JSON оборван в массиве");
                    }

                    if (s[i] == ',')
                    {
                        i++;
                        continue;
                    }

                    if (s[i] == ']')
                    {
                        i++;
                        return node;
                    }

                    throw new FormatException("ожидалась запятая или конец массива");
                }
            }

            private static string ParseString(string s, ref int i)
            {
                if (s[i] != '"')
                {
                    throw new FormatException("ожидалась кавычка");
                }

                i++;
                var builder = new System.Text.StringBuilder();
                while (i < s.Length && s[i] != '"')
                {
                    var c = s[i];
                    if (c == '\\')
                    {
                        i++;
                        if (i >= s.Length)
                        {
                            throw new FormatException("JSON оборван в строке");
                        }

                        var e = s[i];
                        switch (e)
                        {
                            case '"': builder.Append('"'); break;
                            case '\\': builder.Append('\\'); break;
                            case '/': builder.Append('/'); break;
                            case 'b': builder.Append('\b'); break;
                            case 'f': builder.Append('\f'); break;
                            case 'n': builder.Append('\n'); break;
                            case 'r': builder.Append('\r'); break;
                            case 't': builder.Append('\t'); break;
                            case 'u':
                                if (i + 4 >= s.Length)
                                {
                                    throw new FormatException("JSON оборван в \\u");
                                }

                                builder.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                                i += 4;
                                break;
                            default:
                                throw new FormatException("неизвестный escape \\" + e);
                        }

                        i++;
                        continue;
                    }

                    builder.Append(c);
                    i++;
                }

                if (i >= s.Length)
                {
                    throw new FormatException("JSON оборван в строке");
                }

                i++;
                return builder.ToString();
            }

            private static JsonNode ParseNumber(string s, ref int i)
            {
                var start = i;
                while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0)
                {
                    i++;
                }

                var text = s.Substring(start, i - start);
                var value = double.Parse(text, CultureInfo.InvariantCulture);
                return new JsonNode { Number = value };
            }
        }
    }
}
