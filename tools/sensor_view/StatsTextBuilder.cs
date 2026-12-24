// T111f8sh1: построение текста статистики правой панели просмотра (вынесено из MainWindow.cs).
// Код FaceText, BuildStats и AppendUser перенесён слово в слово; вход, который раньше читался
// из полей окна (depthBox, lastFloor, LimitMinutes), передаётся параметрами.

using System;
using System.Globalization;
using System.Text;
using DanceLab.Capture;
using DanceLab.View;

namespace SensorView
{
    /// <summary>Строки правой панели просмотра: лицо, сводка сеанса и суставы человека в кадре.</summary>
    internal static class StatsTextBuilder
    {
        /// <summary>Результат Kinect Face API из Scene.Other кадра: лицо найдено только когда оно обращено к сенсору.</summary>
        public static string? FaceText(SkeletonFrame? frame, out bool ok)
        {
            ok = false;
            if (frame == null || frame.Users.Count == 0)
            {
                return frame?.Scene?.Other != null && frame.Scene.Other.ContainsKey("faceTracked") ? "человека нет" : null;
            }

            var other = frame.Scene?.Other;
            if (other == null || !other.TryGetValue("faceTracked", out var ft) || !(ft is bool tracked))
            {
                return null;
            }

            ok = tracked;
            if (!tracked)
            {
                return "ЛИЦА НЕТ (спиной или боком)";
            }

            var yaw = other.TryGetValue("faceYawDeg", out var y) && y is double yd ? yd : 0;
            return "ЛИЦО НАЙДЕНО, поворот головы " + yaw.ToString("0", CultureInfo.InvariantCulture) + " град";
        }

        public static string BuildStats(LiveSession s, SkeletonFrame? frame, bool depthEnabled, double limitMinutes, double[]? floor)
        {
            var inv = CultureInfo.InvariantCulture;
            var snap = s.Snapshot();
            var sb = new StringBuilder();
            sb.AppendLine("Трекер: " + s.TrackerId + " " + s.Version + (s.Engine != null ? " (" + s.Engine + ")" : string.Empty));
            if (s.Sensor.Serial != null)
            {
                sb.AppendLine("Сенсор: " + s.Sensor.Serial);
            }

            if (s.Sensor.Depth != null)
            {
                sb.AppendLine("Глубина: " + s.Sensor.Depth.Width + "x" + s.Sensor.Depth.Height + " " + s.Sensor.Depth.Fps.ToString("0", inv) + " кадр/с (паспорт)");
            }

            sb.AppendLine("Работает: " + s.Elapsed.ToString(@"mm\:ss") + " из " + limitMinutes.ToString("0.#", inv) + " мин");
            sb.AppendLine();
            sb.AppendLine("СКЕЛЕТ");
            sb.AppendLine("  частота:  " + snap.Fps.ToString("0.0", inv) + " кадр/с");
            sb.AppendLine("  интервал: " + snap.MeanMs.ToString("0.0", inv) + " мс, разброс " + snap.JitterMs.ToString("0.0", inv) + ", максимум " + snap.MaxMs.ToString("0.0", inv));
            sb.AppendLine("  кадров:   " + snap.Total);
            if (depthEnabled)
            {
                sb.AppendLine("ГЛУБИНА");
                sb.AppendLine("  частота:  " + snap.DepthFps.ToString("0.0", inv) + " кадр/с, кадров " + snap.DepthTotal);
            }

            sb.AppendLine();
            if (frame == null)
            {
                sb.AppendLine("Кадров от трекера пока нет.");
                if (s.LastError != null)
                {
                    sb.AppendLine("Ошибка трекера: " + s.LastError);
                }

                return sb.ToString();
            }

            var faceLine = FaceText(frame, out _);
            if (faceLine != null)
            {
                sb.AppendLine(faceLine);
            }

            sb.AppendLine("ЛЮДИ В КАДРЕ: " + frame.Users.Count);
            if (frame.Users.Count > 0)
            {
                AppendUser(sb, s.TrackerId, frame.Users[0], floor);
            }

            sb.AppendLine();
            sb.AppendLine("ПОЛ");
            if (floor == null)
            {
                sb.AppendLine("  трекер плоскость пола не отдаёт");
                sb.AppendLine("  (из глубины: tools/capture_report/scene.ts)");
            }
            else
            {
                var g = FloorGeometry.FromPlane(floor);
                sb.AppendLine("  плоскость: " + string.Join(", ", Array.ConvertAll(floor, v => v.ToString("0.000", inv))));
                if (g.HasValue)
                {
                    sb.AppendLine("  высота сенсора: " + g.Value.HeightM.ToString("0.000", inv) + " м");
                    sb.AppendLine("  наклон: " + g.Value.PitchDeg.ToString("0.0", inv) + " град, крен: " + g.Value.RollDeg.ToString("0.0", inv) + " град");
                }
            }

            if (s.LastError != null)
            {
                sb.AppendLine();
                sb.AppendLine("Ошибка трекера: " + s.LastError);
            }

            return sb.ToString();
        }

        public static void AppendUser(StringBuilder sb, string trackerId, TrackedUser u, double[]? floor)
        {
            var inv = CultureInfo.InvariantCulture;
            int tracked = 0, inferred = 0, missing = 0, rebuilt = 0;
            double confSum = 0;
            int confN = 0;
            RawJoint? ls = null, rs = null, root = null, head = null;
            foreach (var j in u.Joints)
            {
                var gone = j.State == "not-tracked" || j.Conf == 0 || (Math.Abs(j.X) < 0.01 && Math.Abs(j.Y) < 0.01 && Math.Abs(j.Z) < 0.01);
                if (gone)
                {
                    missing++;
                }
                else if (j.State == "reconstructed" || j.State == "extrapolated")
                {
                    rebuilt++;
                }
                else if (j.State == "inferred")
                {
                    inferred++;
                }
                else
                {
                    tracked++;
                }

                if (j.Conf.HasValue && !gone)
                {
                    confSum += j.Conf.Value;
                    confN++;
                }

                if (j.Name == Topology.LeftShoulder(trackerId))
                {
                    ls = j;
                }
                else if (j.Name == Topology.RightShoulder(trackerId))
                {
                    rs = j;
                }
                else if (j.Name == Topology.Root(trackerId))
                {
                    root = j;
                }
                else if (j.Name == "Head")
                {
                    head = j;
                }
            }

            sb.AppendLine("  id " + u.Id + ", суставов: " + tracked + " надёжных, " + inferred + " достроено трекером, " + rebuilt + " достроено нами, " + missing + " нет");
            if (confN > 0)
            {
                sb.AppendLine("  уверенность в среднем: " + (confSum / confN).ToString("0.00", inv));
            }

            if (root != null)
            {
                sb.AppendLine("  расстояние до таза: " + root.Z.ToString("0.00", inv) + " м, смещение x " + root.X.ToString("0.00", inv) + " м");
            }

            if (head != null && floor != null)
            {
                sb.AppendLine("  голова над полом: " + FloorGeometry.HeightAbove(floor, head.X, head.Y, head.Z).ToString("0.00", inv) + " м");
            }

            if (ls != null && rs != null)
            {
                var faces = Topology.FacesSensorByLabels(trackerId, ls.X, rs.X);
                sb.AppendLine("  по меткам плеч: " + (faces ? "лицом к сенсору" : "спиной к сенсору"));
                sb.AppendLine("  ширина плеч: " + Math.Sqrt(((ls.X - rs.X) * (ls.X - rs.X)) + ((ls.Z - rs.Z) * (ls.Z - rs.Z))).ToString("0.00", inv) + " м");
            }
        }
    }
}
