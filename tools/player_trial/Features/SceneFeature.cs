// Features/SceneFeature.cs — фича «3D сцена и привязка сцены» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», T111f5b): живой вид сцены сенсора (S16) и расчёт пола
// (S15, T17, S133). Методы переехали из MainWindow.Scene3d.cs слово в слово (принцип 11);
// допустимое отличие — private -> internal в подписях методов, зовущихся из чужих файлов окна.
// Поверхности: ISceneView — показ (реализует MainWindow: элементы сцены — его поля),
// ISceneHost — члены окна вне области, включая общие поля пола, которые зовут Play, Capture,
// SceneCheck, Tutorial и Login через свои поверхности.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>Поверхность показа живой 3D-сцены (принцип 5): ровно те члены, которые перенесённый
    /// код зовёт сегодня. Реализует MainWindow явной реализацией: холсты сцены и подписи — поля окна,
    /// сцена показывается самим окном (панель «Сцена сенсора»); у видов-хромов членов живой сцены нет.</summary>
    internal interface ISceneView
    {
        /// <summary>Холст «вид спереди (x, y)»: TrackerId, SetUsers, SetFloor.</summary>
        SceneCanvas SceneFront { get; }

        /// <summary>Холст «вид сверху (x, z)»: TrackerId, SetUsers.</summary>
        SceneCanvas SceneTop { get; }

        /// <summary>Строка статистики потока под холстами: Text.</summary>
        TextBlock SceneStats { get; }

        /// <summary>Подпись «сенсор не запущен»: Visibility.</summary>
        TextBlock SceneNoSensor { get; }
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области —
    /// общие поля пола (их зовут другие области и фичи через свои поверхности) и члены сцены;
    /// сужается с каждым шагом, к T111f7 — пустая. Реализует MainWindow явной реализацией:
    /// закрытые поля окна остаются закрытыми.</summary>
    internal interface ISceneHost
    {
        /// <summary>Измеренная высота пола прямо под камерой, м (S133); NaN — ещё не было. Читает SceneCheck.</summary>
        double MeasuredFloorHeightM { get; set; }

        /// <summary>Настройка сцены: внесённая высота сенсора для сдвига пола (S133).</summary>
        SceneSettings Scene { get; }

        /// <summary>Сенсорная сессия: кадры и статистика живой сцены (S16); null — сенсор не запущен.</summary>
        PlayerSession? Session { get; }

        /// <summary>Счётчик тиков окна: HUD сцены обновляется каждый шестой тик.</summary>
        int Tick { get; }

        /// <summary>Ближайший человек кадра по модулю Z, его id или -1 (MainWindow.Capture).</summary>
        int NearestUserId(SkeletonFrame frame, string trackerId);
    }

    /// <summary>Узкая поверхность фичи сцены для чужих фич (правило 9 шаблона выноса,
    /// T111f5b3-2): сэмплы пола и строка HUD пола. Реализует SceneFeature явно; зовёт попытка.</summary>
    internal interface ISceneActions
    {
        /// <summary>Сэмпл высоты пола по лодыжкам кадра (S15, T17).</summary>
        void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs);

        /// <summary>Строка HUD «Пол: …» (S15).</summary>
        string FloorHudLine(CultureInfo inv);

        /// <summary>Итоговый пол сцены, м: чтение пола попыткой (правило 10, T111f8aa).</summary>
        double FloorYm { get; }

        /// <summary>Сброс пола при сбросе калибровки тела (спека: «сброс калибровки зовёт сцену»).</summary>
        void ResetFloor();
    }

    /// <summary>Фича «3D сцена и привязка сцены» (T111f5b): живой вид сцены сенсора (S16) и расчёт
    /// пола (S15, T17, S133). Устройств и таймеров у фичи нет: сырой пол приходит вызовом TrackFloorY
    /// из обработчика кадров окна, сессия читается через ISceneHost; попытка зовёт сэмплы пола и
    /// строку HUD через узкую поверхность ISceneActions (T111f5b3-2).</summary>
    internal sealed class SceneFeature : ISceneActions
    {
        private readonly ISceneHost host;
        private readonly ISceneView view;

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение и запись через
        // поверхность, имена сохранены — перенесённые тела не менялись (образец: TutorialFeature)
        private double measuredFloorHeightM { get => host.MeasuredFloorHeightM; set => host.MeasuredFloorHeightM = value; }
        private SceneSettings scene => host.Scene;
        private PlayerSession? session => host.Session;
        private int tick => host.Tick;
        private int NearestUserId(SkeletonFrame frame, string trackerId) => host.NearestUserId(frame, trackerId);

        // --- Состояние пола (правило 10, T111f8aa): хранится во фиче, прежде это были поля окна.
        // Начальные значения те же. rawFloorY пишется и читается под блокировкой floorYSync:
        // писатели — поток кадров сенсора (TrackFloorY) и остановка сенсора (ClearRawFloor). ---
        private long lastFloorSampleUs = -1;
        private readonly List<double> floorAnkleHeights = new List<double>();
        private bool ankleReady;
        private double ankleFloorYm;
        private readonly object floorYSync = new object();
        private double? rawFloorY;
        private FloorSource floorSource = FloorSource.Estimating;
        private double floorYm;

        /// <summary>Итоговый пол сцены для окна (тик, вход, обучение): чтение без блокировки,
        /// как прежде читалось поле окна.</summary>
        internal double FloorYm => floorYm;

        /// <summary>Сенсор остановлен: сырого пола от трекера нет, пол снова от лодыжек или
        /// «оцениваю». Зовёт окно (StopAsync, StopNow); тело прежних двух блокировок окна.</summary>
        internal void ClearRawFloor()
        {
            lock (floorYSync)
            {
                rawFloorY = null;
            }
        }

        /// <summary>Сброс пола при сбросе калибровки тела (спека: «сброс калибровки зовёт сцену»):
        /// тело прежних строк ResetBodyCalibration попытки, порядок записей тот же.</summary>
        internal void ResetFloor()
        {
            ClearRawFloor();
            floorAnkleHeights.Clear();
            ankleReady = false;
            ankleFloorYm = 0;
            lastFloorSampleUs = -1;
            floorSource = FloorSource.Estimating;
            floorYm = 0;
        }

        // --- Доступ тестов к состоянию пола (T111f8aa): на игру не влияет. ---
        internal long LastFloorSampleUsForChecks { get => lastFloorSampleUs; set => lastFloorSampleUs = value; }
        internal List<double> FloorAnkleHeightsForChecks => floorAnkleHeights;
        internal bool AnkleReadyForChecks { get => ankleReady; set => ankleReady = value; }
        internal double AnkleFloorYmForChecks { get => ankleFloorYm; set => ankleFloorYm = value; }
        internal double? RawFloorYForChecks
        {
            get
            {
                lock (floorYSync)
                {
                    return rawFloorY;
                }
            }

            set
            {
                lock (floorYSync)
                {
                    rawFloorY = value;
                }
            }
        }

        internal FloorSource FloorSourceForChecks { get => floorSource; set => floorSource = value; }
        internal double FloorYmForChecks { get => floorYm; set => floorYm = value; }

        // элементы показа: имена прежние — тела методов не менялись
        private SceneCanvas sceneFront => view.SceneFront;
        private SceneCanvas sceneTop => view.SceneTop;
        private TextBlock sceneStats => view.SceneStats;
        private TextBlock sceneNoSensor => view.SceneNoSensor;

        // состояние области (перенесено из MainWindow.cs: им пользуются только методы этой области;
        // measuredFloorHeightM остался в окне — его читает SceneCheck)
        private const int FloorSampleCap = 300;
        private const int FloorMinSamples = 30;
        private const double KinectFloorAlpha = 0.3; // сглаживание FloorY на тик (T17)
        private static readonly string[][] AnkleNames =
        {
            new[] { "AnkleLeft", "LeftAnkle", "ankle_l" },
            new[] { "AnkleRight", "RightAnkle", "ankle_r" },
        };

        /// <summary>Сглаженный пол трекера без сдвига (S133): сдвиг не входит в накопитель сглаживания.</summary>
        private double floorYmSmoothed;

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2).</summary>
        internal SceneFeature(ISceneHost host, ISceneView view)
        {
            this.host = host;
            this.view = view;
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3-2): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void ISceneActions.CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => CollectFloorSample(pose, deviceTimeUs);

        string ISceneActions.FloorHudLine(CultureInfo inv) => FloorHudLine(inv);

        double ISceneActions.FloorYm => floorYm;

        void ISceneActions.ResetFloor() => ResetFloor();

        /// <summary>Пол сцены (S15): за кадр — минимум высот валидных лодыжек ближайшего пользователя, окно до 300 значений.</summary>
        internal void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs)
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
        internal void RecalcFloor()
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
        internal void TrackFloorY(SkeletonFrame f)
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
        internal void UpdateFloor()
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

        internal string FloorHudLine(CultureInfo inv)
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
        internal void UpdateScene()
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
