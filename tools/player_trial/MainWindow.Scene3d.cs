// MainWindow.Scene3d.cs — вид 3D-сцены и пол: UpdateScene, расчёт пола.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Пол сцены (S15): за кадр — минимум высот валидных лодыжек ближайшего пользователя, окно до 300 значений.</summary>
        private void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs)
        {
            if (deviceTimeUs == lastFloorSampleUs)
            {
                return;
            }

            lastFloorSampleUs = deviceTimeUs;
            var best = double.MaxValue;
            foreach (var aliases in AnkleNames)
            {
                ReconstructedJoint? ankle = null;
                foreach (var name in aliases)
                {
                    ankle = pose.Find(name);
                    if (ankle != null)
                    {
                        break;
                    }
                }

                if (ankle != null && ankle.Origin != JointOrigin.Invalid && ankle.Y < best)
                {
                    best = ankle.Y;
                }
            }

            if (best == double.MaxValue)
            {
                return;
            }

            if (floorAnkleHeights.Count >= FloorSampleCap)
            {
                floorAnkleHeights.RemoveAt(0);
            }

            floorAnkleHeights.Add(best);
        }


        /// <summary>Оценка пола по лодыжкам (S15, fallback T17): 2-й перцентиль окна; пока меньше 30 значений — не готово.
        /// Считается всегда: когда FloorY Kinect исчезает, fallback подхватывается без паузы.</summary>
        private void RecalcFloor()
        {
            if (floorAnkleHeights.Count < FloorMinSamples)
            {
                ankleReady = false;
                ankleFloorYm = 0;
                return;
            }

            var sorted = new List<double>(floorAnkleHeights);
            sorted.Sort();
            var idx = (int)Math.Ceiling(sorted.Count * 0.02) - 1;
            idx = Math.Max(0, Math.Min(sorted.Count - 1, idx));
            ankleFloorYm = sorted[idx];
            ankleReady = true;
        }


        /// <summary>FloorY последнего сырого кадра сенсора (поток трекера): реконструктор строит новые
        /// SkeletonFrame и поле не переносит, поэтому пол берётся с первоисточника (T17).</summary>
        private void TrackFloorY(SkeletonFrame f)
        {
            lock (floorYSync)
            {
                rawFloorY = f.FloorY;
            }
        }


        /// <summary>Итоговый пол сцены (T17): FloorY Kinect (валидный, |y| &lt; 3 м) приоритетен над лодыжками;
        /// сглаживание 0.3 на тик для стабильности HUD и призрака, первое валидное значение принимается сразу.
        /// Когда в сцене есть внесённая рулеткой высота сенсора (S133), пол сдвигается параллельно себе
        /// на разницу измеренной и внесённой высот; запасной пол по лодыжкам сдвигается на ту же разницу;
        /// сглаживание ведётся по сырому полу без сдвига, иначе разница постепенно исчезала бы из накопителя.</summary>
        private void UpdateFloor()
        {
            double? frameFloorY;
            lock (floorYSync)
            {
                frameFloorY = rawFloorY;
            }

            var wasTracker = floorSource == FloorSource.Tracker;
            floorSource = SkeletonFrame.PickFloorSource(frameFloorY, ankleReady);
            var manualHeight = scene.SensorHeightManualM;
            if (floorSource == FloorSource.Tracker && frameFloorY.HasValue)
            {
                // измеренная высота пола прямо под камерой: пол ниже камеры, координата отрицательна
                measuredFloorHeightM = -frameFloorY.Value;
                floorYmSmoothed = wasTracker
                    ? floorYmSmoothed + (KinectFloorAlpha * (frameFloorY.Value - floorYmSmoothed))
                    : frameFloorY.Value;
                floorYm = DanceLab.Core.Scene.FloorGeometry.ShiftForManualHeight(floorYmSmoothed, measuredFloorHeightM, manualHeight);
            }
            else
            {
                // запасной пол по лодыжкам сдвигается на ту же разницу; измеренной высоты ещё не было — без сдвига
                floorYm = double.IsNaN(measuredFloorHeightM)
                    ? ankleFloorYm
                    : DanceLab.Core.Scene.FloorGeometry.ShiftForManualHeight(ankleFloorYm, measuredFloorHeightM, manualHeight);
            }
        }


        /// <summary>Сглаженный пол трекера без сдвига (S133): сдвиг не входит в накопитель сглаживания.</summary>
        private double floorYmSmoothed;


        /// <summary>Измеренная сенсором высота пола прямо под камерой, м (S133); NaN — плоскости пола
        /// ещё не было. Служит разницей для сдвига запасного пола и показом «рядом» на параметрах сцены.</summary>
        private double measuredFloorHeightM = double.NaN;


        private string FloorHudLine(CultureInfo inv)
        {
            switch (floorSource)
            {
                case FloorSource.Tracker:
                    return "пол: " + floorYm.ToString("0.00", inv) + " м (kinect)";
                case FloorSource.Ankles:
                    return "пол: " + floorYm.ToString("0.00", inv) + " м (лодыжки)";
                default:
                    return "пол: оцениваю";
            }
        }


        /// <summary>Режим «Сцена сенсора» (S16): скелеты всех людей в оба вида, статистика потока; без сессии — «сенсор не запущен».</summary>
        private void UpdateScene()
        {
            var s = session;
            var users = new List<(int id, ReconstructedPose pose)>();
            var nearest = -1;
            var rootY = double.NaN;
            if (s != null)
            {
                var frame = s.Latest;
                if (frame != null)
                {
                    nearest = NearestUserId(frame, s.TrackerId);
                    foreach (var u in frame.Users)
                    {
                        if (!s.TryGetUser(u.Id, out var pose, out _))
                        {
                            continue;
                        }

                        users.Add((u.Id, pose));
                        if (u.Id == nearest)
                        {
                            CollectFloorSample(pose, frame.DeviceTimeUs);
                            rootY = RootHeight(pose);
                        }
                    }
                }
            }

            var trackerId = s?.TrackerId ?? Topology.Kinect;
            sceneFront.TrackerId = trackerId;
            sceneTop.TrackerId = trackerId;
            sceneFront.SetUsers(users);
            sceneTop.SetUsers(users);
            sceneFront.SetFloor(floorYm, floorSource != FloorSource.Estimating);
            if (tick % 6 == 0)
            {
                var inv = CultureInfo.InvariantCulture;
                sceneStats.Text = "скелет: " + (s?.SkeletonFps ?? 0).ToString("0.0", inv) + " fps" + Environment.NewLine
                    + "людей в кадре: " + users.Count.ToString(inv) + Environment.NewLine
                    + "ближайший: " + (nearest >= 0 ? "id " + nearest.ToString(inv) : "—") + Environment.NewLine
                    + FloorHudLine(inv) + Environment.NewLine
                    + "корень ближайшего: " + (double.IsNaN(rootY) ? "—" : rootY.ToString("0.00", inv) + " м");
                sceneNoSensor.Visibility = s == null ? Visibility.Visible : Visibility.Collapsed;
            }
        }


        /// <summary>Высота корня (таз) над нулём сенсора, м; NaN, если корень недоступен.</summary>
        private static double RootHeight(ReconstructedPose pose)
        {
            foreach (var name in new[] { "SpineBase", "Waist", "root" })
            {
                var j = pose.Find(name);
                if (j != null && j.Origin != JointOrigin.Invalid)
                {
                    return j.Y;
                }
            }

            return double.NaN;
        }
    }
}
