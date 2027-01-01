// Features/SceneFeature.cs — фича «3D сцена и привязка сцены» (specs/player/architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», T111f5b): живой вид сцены сенсора (S16) и расчёт пола
// (S15, T17, S133). Методы переехали из MainWindow.Scene3d.cs слово в слово (принцип 11);
// допустимое отличие — private -> internal в подписях методов, зовущихся из чужих файлов окна.
// Поверхности: ISceneView — показ (реализует MainWindow: элементы сцены — его поля),
// ISceneHost — члены окна вне области, включая общие поля пола, которые зовут Play, Capture,
// SceneCheck, Tutorial и Login через свои поверхности. Холсты сцены приходят как узкая
// поверхность ISceneLayerView (T112s-c7), текст статистики и надпись «нет сенсора» —
// две операции ISceneView (правило 9 шаблона, критик D второго круга, находка 1).
// T111f8sl11: расчёт пола вынесен в SceneFloorEstimator (тот же файл-папка); SceneFeature
// сохраняет прежнюю внутреннюю поверхность (её читают MainWindow, чужие фичи и тесты)
// и делегирует в расчёт пола.
using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа живой 3D-сцены (принцип 5): ровно те члены, которые перенесённый
    /// код зовёт сегодня. Реализует MainWindow явной реализацией: холсты сцены и подписи — поля окна,
    /// сцена показывается самим окном (панель «Сцена сенсора»); у видов-хромов членов живой сцены нет.
    /// Холсты типизированы узкой поверхностью ISceneLayerView, типы окна в поверхности нет
    /// (правило 9 шаблона выноса, T112s-c7).</summary>
    internal interface ISceneView
    {
        /// <summary>Слой «вид спереди (x, y)»: TrackerId, SetUsers, SetFloor.</summary>
        ISceneLayerView SceneFront { get; }

        /// <summary>Слой «вид сверху (x, z)»: TrackerId, SetUsers.</summary>
        ISceneLayerView SceneTop { get; }

        /// <summary>Строка статистики потока под холстами: задать текст (одно знание показа).</summary>
        void SetSceneStats(string text);

        /// <summary>Надпись «сенсор не запущен»: показать или скрыть (одно знание показа).</summary>
        void ShowNoSensor(bool visible);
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
    /// T111f5b3-2): сэмплы пола, строка HUD пола и сброс сырого пола. Реализует SceneFeature
    /// явно; сэмплы и строку HUD зовёт попытка, сброс сырого пола — контроллер сеанса сенсора.</summary>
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

        /// <summary>Сенсор остановлен: сырого пола от трекера нет, пол снова от лодыжек или
        /// «оцениваю» (T112a2-a); зовёт контроллер сеанса сенсора.</summary>
        void ClearRawFloor();
    }

    /// <summary>Фича «3D сцена и привязка сцены» (T111f5b): живой вид сцены сенсора (S16) и расчёт
    /// пола (S15, T17, S133), вынесенный в SceneFloorEstimator (T111f8sl11). Устройств и таймеров
    /// у фичи нет: сырой пол приходит вызовом TrackFloorY из обработчика кадров окна, сессия
    /// читается через ISceneHost; попытка зовёт сэмплы пола и строку HUD через узкую поверхность
    /// ISceneActions (T111f5b3-2).</summary>
    internal sealed class SceneFeature : ISceneActions
    {
        private readonly ISceneHost host;
        private readonly ISceneView view;

        // расчёт пола — своя сущность (T111f8sl11): состояние и вычисление пола живут в нём
        private readonly SceneFloorEstimator floor;

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение и запись через
        // поверхность, имена сохранены — перенесённые тела не менялись (образец: TutorialFeature)
        private PlayerSession? session => host.Session;
        private int tick => host.Tick;
        private int NearestUserId(SkeletonFrame frame, string trackerId) => host.NearestUserId(frame, trackerId);

        /// <summary>Итоговый пол сцены для окна (тик, вход, обучение): чтение без блокировки,
        /// как прежде читалось поле окна.</summary>
        internal double FloorYm => floor.FloorYm;

        /// <summary>Сенсор остановлен: сырого пола от трекера нет, пол снова от лодыжек или
        /// «оцениваю». Зовёт окно (StopNow) и контроллер сеанса сенсора (StopAsync, через явный
        /// переходник интерфейса ниже); тело прежних двух блокировок окна.</summary>
        internal void ClearRawFloor()
        {
            floor.ClearRawFloor();
        }

        /// <summary>Сброс пола при сбросе калибровки тела (спека: «сброс калибровки зовёт сцену»):
        /// тело прежних строк ResetBodyCalibration попытки, порядок записей тот же.</summary>
        internal void ResetFloor()
        {
            floor.ResetFloor();
        }

        // --- Доступ тестов к состоянию пола (T111f8aa): на игру не влияет; состояние в SceneFloorEstimator. ---
        internal long LastFloorSampleUsForChecks { get => floor.LastFloorSampleUsForChecks; set => floor.LastFloorSampleUsForChecks = value; }
        internal List<double> FloorAnkleHeightsForChecks => floor.FloorAnkleHeightsForChecks;
        internal bool AnkleReadyForChecks { get => floor.AnkleReadyForChecks; set => floor.AnkleReadyForChecks = value; }
        internal double AnkleFloorYmForChecks { get => floor.AnkleFloorYmForChecks; set => floor.AnkleFloorYmForChecks = value; }
        internal double? RawFloorYForChecks
        {
            get => floor.RawFloorYForChecks;
            set => floor.RawFloorYForChecks = value;
        }

        internal FloorSource FloorSourceForChecks { get => floor.FloorSourceForChecks; set => floor.FloorSourceForChecks = value; }
        internal double FloorYmForChecks { get => floor.FloorYmForChecks; set => floor.FloorYmForChecks = value; }

        // слои показа: имена прежние, тип — узкая поверхность слоя (T112s-c7)
        private ISceneLayerView sceneFront => view.SceneFront;
        private ISceneLayerView sceneTop => view.SceneTop;

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2);
        /// расчёт пола — своя сущность на том же окне (T111f8sl11).</summary>
        internal SceneFeature(ISceneHost host, ISceneView view)
        {
            this.host = host;
            this.view = view;
            floor = new SceneFloorEstimator(host);
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3-2): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void ISceneActions.CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => CollectFloorSample(pose, deviceTimeUs);

        string ISceneActions.FloorHudLine(CultureInfo inv) => FloorHudLine(inv);

        double ISceneActions.FloorYm => FloorYm;

        void ISceneActions.ResetFloor() => ResetFloor();

        void ISceneActions.ClearRawFloor() => ClearRawFloor();

        /// <summary>Пол сцены (S15): за кадр — минимум высот валидных лодыжек ближайшего пользователя, окно до 300 значений.</summary>
        internal void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs)
        {
            floor.CollectFloorSample(pose, deviceTimeUs);
        }

        /// <summary>Оценка пола по лодыжкам (S15, fallback T17): 2-й перцентиль окна; пока меньше 30 значений — не готово.
        /// Считается всегда: когда FloorY Kinect исчезает, fallback подхватывается без паузы.</summary>
        internal void RecalcFloor()
        {
            floor.RecalcFloor();
        }

        /// <summary>FloorY последнего сырого кадра сенсора (поток трекера): реконструктор строит новые
        /// SkeletonFrame и поле не переносит, поэтому пол берётся с первоисточника (T17).</summary>
        internal void TrackFloorY(SkeletonFrame f)
        {
            floor.TrackFloorY(f);
        }

        /// <summary>Итоговый пол сцены (T17): расчёт в SceneFloorEstimator (T111f8sl11).</summary>
        internal void UpdateFloor()
        {
            floor.UpdateFloor();
        }

        internal string FloorHudLine(CultureInfo inv)
        {
            return floor.FloorHudLine(inv);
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
            sceneFront.SetFloor(floor.FloorYm, floor.FloorSource != FloorSource.Estimating);
            if (tick % 6 == 0)
            {
                var inv = CultureInfo.InvariantCulture;
                view.SetSceneStats("скелет: " + (s?.SkeletonFps ?? 0).ToString("0.0", inv) + " fps" + Environment.NewLine
                    + "людей в кадре: " + users.Count.ToString(inv) + Environment.NewLine
                    + "ближайший: " + (nearest >= 0 ? "id " + nearest.ToString(inv) : "—") + Environment.NewLine
                    + FloorHudLine(inv) + Environment.NewLine
                    + "корень ближайшего: " + (double.IsNaN(rootY) ? "—" : rootY.ToString("0.00", inv) + " м"));
                view.ShowNoSensor(s == null);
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
