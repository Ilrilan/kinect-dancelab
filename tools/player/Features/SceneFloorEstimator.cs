// Features/SceneFloorEstimator.cs — расчёт пола сцены (S15, T17, S133), выделен из
// Features/SceneFeature.cs (T111f8sl11): состояние пола и его вычисление; показ живой
// сцены (S16) остался в SceneFeature. Тела перенесены слово в слово; обращения к членам
// окна идут через ISceneHost (поверхность MainWindow), как прежде через свойства фичи.
using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Расчёт пола сцены (S15, T17, S133), выделен из SceneFeature (T111f8sl11):
    /// сэмплы лодыжек, запасной пол по лодыжкам, сырой пол трекера и итоговый сглаженный пол
    /// со сдвигом на внесённую высоту сенсора. Показ сцены (S16) остался в SceneFeature;
    /// фича сохраняет прежнюю внутреннюю поверхность и делегирует сюда.</summary>
    internal sealed class SceneFloorEstimator
    {
        // члены окна вне области, которые перенесённые тела зовут по именам: чтение и запись через
        // поверхность, имена сохранены — перенесённые тела не менялись (образец: TutorialFeature)
        private readonly ISceneHost host;
        private double measuredFloorHeightM { get => host.MeasuredFloorHeightM; set => host.MeasuredFloorHeightM = value; }
        private SceneSettings scene => host.Scene;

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

        /// <summary>Источник текущего пола: для показа SetFloor в SceneFeature.UpdateScene.</summary>
        internal FloorSource FloorSource => floorSource;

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

        /// <summary>Конструктор запоминает окно: измеренная высота пола и настройка сцены читаются через него.</summary>
        internal SceneFloorEstimator(ISceneHost host)
        {
            this.host = host;
        }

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
    }
}
