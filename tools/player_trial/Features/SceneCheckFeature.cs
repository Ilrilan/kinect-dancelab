// Features/SceneCheckFeature.cs — быстрая проверка сцены и параметры сцены как фича (T111f5b,
// specs/player/trial-architecture.md, раздел «Фичи», шаблон выноса фичи): состояние и методы
// области переехали из MainWindow.SceneCheck.cs слово в слово (принцип 11). Окно и вид общаются
// с фичей через две узкие поверхности: ISceneCheckView — показ (реализует PreGameChrome),
// ISceneCheckHost — члены окна вне области.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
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

namespace PlayerTrial
{
    /// <summary>Поверхность показа быстрой проверки сцены и параметров сцены (принцип 5): ровно те члены вида, которые перенесённый код зовёт сегодня.</summary>
    internal interface ISceneCheckView
    {
        /// <summary>Показ экрана до игры: проверка открывает экран проверки и главное меню.
        /// Сигнатура повторяет метод вида Show; второй параметр фичей не подаётся.</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Экран, показанный видом сейчас: уход из проверки и автоуход итога.</summary>
        PreGameScreen CurrentScreen { get; }

        /// <summary>Вариант проверки «экрана сцены нет»: предложение «Настроить сцену»/«Позже» (S114, T110b).</summary>
        void SetSceneCheckNoScreen(bool noScreen = true);

        /// <summary>Вариант проверки «ошибка выше допуска»: те же кнопки с ответом головой (S114, T110s3).</summary>
        void SetSceneCheckOverTolerance(bool overTolerance = true);

        /// <summary>Кольцо заполнения удержания точки проверки (S114, T110s3).</summary>
        void SetSceneCheckHold(double progress);

        /// <summary>Прямоугольник макета проверки в координатах корня; не размечен — Rect.Empty (T109t4).</summary>
        Rect SceneCheckViewRect();

        /// <summary>Ход проверки: показанная точка с единицы (итог — 0), всего точек и строка результата.</summary>
        void SetSceneCheck(int shown, int total, string result);

        /// <summary>Подсвеченная точка проверки на макете: доли u и v (S114, T109s).</summary>
        void SetSceneCheckPoint(double u, double v);

        /// <summary>Измеренная высота сенсора для показа «рядом» на параметрах сцены (S133).</summary>
        void SetMeasuredSensorHeight(double measuredM);

        /// <summary>Свежая сцена на экране «Параметры сцены» (S117, T109t1).</summary>
        void SetScene(SceneSettings scene);

        /// <summary>Выбранная ступень диагонали на параметрах сцены (S117); null — не выбрана.</summary>
        double? SelectedDiagonalStep { get; }

        /// <summary>Выбранная ступень внесённой высоты сенсора (S133); null — не выбрана.</summary>
        double? SelectedSensorHeightStep { get; }

        /// <summary>Включён вариант «по сенсору» на параметрах сцены (S133).</summary>
        bool SelectedSensorHeightBySensor { get; }
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области,
    /// которые перенесённый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.</summary>
    internal interface ISceneCheckHost
    {
        /// <summary>Сцена комнаты (S110): проверка читает экран и пол и пишет итог проверки.</summary>
        SceneSettings Scene { get; set; }

        /// <summary>Файл сцены этого запуска (S110, T109s): пуст — сохранение не пишется.</summary>
        string ScenePath { get; }

        /// <summary>Азимут корпуса игрока в стойке из ритуала (S111); NaN — стойки не было.</summary>
        double RitualFacingRad { get; }

        /// <summary>Корень игрока в стойке из ритуала (S111); null — стойки не было.</summary>
        DanceLab.Core.Scene.Vec3? RitualRootPos { get; }

        /// <summary>Измеренная высота сенсора, м (S133); NaN — измерения нет.</summary>
        double MeasuredFloorHeightM { get; }

        /// <summary>Сенсорная сессия: проверка и предложение открываются только при запущенной (S114).</summary>
        PlayerSession? Session { get; }

        /// <summary>Часы жестов стоят (снимки состояний): кадры проверки не идут.</summary>
        bool GesturesFrozen { get; }

        /// <summary>Синтетический человек вместо сенсора (снимки, регрессия): кадр руки проверки.</summary>
        ReconstructedPose? GestureDemoPose { get; }

        /// <summary>Ближайший человек по жестовым целям: кадр руки проверки.</summary>
        ReconstructedPose? NearestPoseForGestures();

        /// <summary>Экран, которым играл бы курсор жеста: ошибка точки по ResidualM (S122, T110ab).</summary>
        ScreenPlane? GestureScreenPlane();

        /// <summary>Отладочная строка окна: неудача сохранения сцены.</summary>
        void SayDebug(string line);

        /// <summary>Ширина игровой площадки окна в пикселях (S114, T109s): доли точки проверки
        /// переводятся в координаты курсора.</summary>
        double ShellWidth { get; }

        /// <summary>Высота игровой площадки окна в пикселях (S114, T109s).</summary>
        double ShellHeight { get; }
    }

    /// <summary>Узкая поверхность фичи быстрой проверки для чужих фич (правило 9 шаблона
    /// выноса; правка после влива T111f5b-SceneCheck, проходные члены сняты T111f5b3):
    /// запись сцены для фичи настройки, признаки проверки для фичи истории, открытие
    /// проверки и калибровка для фич входа и обучения. Реализует SceneCheckFeature.</summary>
    internal interface ISceneCheckActions
    {
        /// <summary>Пишет сцену в файл этого запуска (S110, T109s): зовёт «Сохранить как есть» полной настройки.</summary>
        void SaveScene();

        /// <summary>Быстрая проверка сцены идёт (S114, T109s): поле области, его читает и пишет
        /// фича истории при уходе шапкой с проверки (T109t4).</summary>
        bool SceneCheckActive { get; set; }

        /// <summary>До каких часов проверки стоит итог, затем меню само (S126, T110ac); итога
        /// нет — −1. Читает и пишет фича истории: уход с итога шапкой отменяет автоуход (T110ac).</summary>
        double SceneCheckDoneUntil { get; set; }

        /// <summary>Быстрая проверка сцены открывается после входа с пройденным ритуалом (S114,
        /// T109s): зовут фичи входа и обучения (S114, T110d).</summary>
        void OpenSceneCheckAfterLogin();

        /// <summary>Ритуал калибрует сцену (S111, T109s): направление корпуса и точка игрока из
        /// стойки, пол — из плоскости пола сенсора; зовёт фича входа (S111).</summary>
        void CalibrateSceneFromRitual(SceneInfo? frameScene);
    }

    /// <summary>Быстрая проверка сцены и параметры сцены (specs/player/trial-scene.md, S114, S117,
    /// S133): фича области «scene check» окна (T111f5b). Журнал и счётчик приёма показа фича
    /// получает напрямую; остальные члены окна — через ISceneCheckHost, показ — через ISceneCheckView.</summary>
    internal sealed class SceneCheckFeature : ISceneCheckActions
    {
        private readonly ISceneCheckHost host;
        private readonly ISceneCheckView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SessionJournal? journal; // устройство: назначается в конструкторе окна до создания фичи
        private readonly SceneSetupShowAccept sceneCheckAccept; // передан из окна: создаётся в его конструкторе с константой дрейфа окна (T110ae2)
        private readonly IPreGameFlow flow; // раковина событий до игры: приём точки и автоуход итога ведут события (T111f4, часть e)

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение через поверхность,
        // имена сохранены — перенесённые тела не менялись
        private SceneSettings scene { get => host.Scene; set => host.Scene = value; }
        private string scenePath => host.ScenePath;
        private double ritualFacingRad => host.RitualFacingRad;
        private DanceLab.Core.Scene.Vec3? ritualRootPos => host.RitualRootPos;
        private double measuredFloorHeightM => host.MeasuredFloorHeightM;
        private PlayerSession? session => host.Session;
        private bool gesturesFrozen => host.GesturesFrozen;
        private ReconstructedPose? gestureDemoPose => host.GestureDemoPose;
        private ReconstructedPose? NearestPoseForGestures() => host.NearestPoseForGestures();
        private ScreenPlane? GestureScreenPlane() => host.GestureScreenPlane();
        private void SayDebug(string line) => host.SayDebug(line);
        private double shellWidth => host.ShellWidth;
        private double shellHeight => host.ShellHeight;

        // состояние области (перенесено из MainWindow.cs; sceneCheckAccept передан через конструктор)
        /// <summary>Точки быстрой проверки на экране (S114, T109s): левый верхний квадрант,
        /// правый нижний, центр; u — 0 левый край, v — 0 низ.</summary>
        internal static readonly (double U, double V)[] SceneCheckPoints = { (0.25, 0.75), (0.75, 0.25), (0.5, 0.5) };

        /// <summary>Допуск средней ошибки быстрой проверки, м: не больше — сцена верна (S114, на глаз).</summary>
        internal const double SceneCheckTolM = 0.10;

        /// <summary>Сколько секунд итог быстрой проверки стоит с результатом, потом меню
        /// открывается само (S126, T110ac).</summary>
        private const double SceneCheckDoneSec = 3.0;

        /// <summary>Быстрая проверка сцены идёт (S114, T109s).</summary>
        internal bool sceneCheckActive;

        /// <summary>Номер подсвеченной точки быстрой проверки, 0..2.</summary>
        internal int sceneCheckIndex;

        /// <summary>Ошибки зафиксированных точек, м (S114).</summary>
        internal readonly double[] sceneCheckErrors = new double[SceneCheckPoints.Length];

        /// <summary>Часы быстрой проверки (S114, T110s3): ведут кадры трекера руки и удержания
        /// приёма — те же часы, что копят удержание.</summary>
        private double sceneCheckClock;

        /// <summary>До каких часов проверки итог простоя стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        internal double sceneCheckDoneUntil = -1.0;

        /// <summary>Итог проверки выше допуска (T111f4, часть e): тот же признак, который
        /// вид ставит через SetSceneCheckOverTolerance(true); читатель шага даёт Failed.</summary>
        internal bool sceneCheckFailed;

        /// <summary>Трекер руки быстрой проверки (S114, T110s3): тот же GestureTracker, что на
        /// шаге показов полной настройки (T110s2); даёт признак остановки и точку остановки.</summary>
        private readonly GestureTracker sceneCheckTracker = new GestureTracker();


        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2).</summary>
        public SceneCheckFeature(ISceneCheckHost host, ISceneCheckView preGame, SessionJournal? journal,
            SceneSetupShowAccept sceneCheckAccept, IPreGameFlow flow)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.sceneCheckAccept = sceneCheckAccept;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
        }

        // --- Методы области (перенесены из MainWindow.SceneCheck.cs слово в слово) ---

        // явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы и
        // признаки остаются internal, члены поверхности ведут к ним
        void ISceneCheckActions.SaveScene() => SaveScene();

        bool ISceneCheckActions.SceneCheckActive { get => sceneCheckActive; set => sceneCheckActive = value; }

        double ISceneCheckActions.SceneCheckDoneUntil { get => sceneCheckDoneUntil; set => sceneCheckDoneUntil = value; }

        void ISceneCheckActions.OpenSceneCheckAfterLogin() => OpenSceneCheckAfterLogin();

        void ISceneCheckActions.CalibrateSceneFromRitual(SceneInfo? frameScene) => CalibrateSceneFromRitual(frameScene);

        /// <summary>
        /// Ритуал калибрует сцену (specs/player/trial-scene.md, S111, T109s): направление корпуса и
        /// точка игрока из стойки, пол — из плоскости пола сенсора в кадре, если она есть; запись в
        /// файл сцены этого запуска. В профиль по-прежнему пишутся только мерки.
        /// </summary>
        internal void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
            var updated = scene;
            var changed = false;
            if (!double.IsNaN(ritualFacingRad) && ritualRootPos is { } start)
            {
                updated = updated.WithFacing(ritualFacingRad * 180.0 / Math.PI, start);
                changed = true;
            }

            var plane = frameScene?.FloorPlane;
            if (plane is { Length: 4 })
            {
                try
                {
                    var measuredFloor = DanceLab.Core.Scene.FloorGeometry.FromPlane(plane[0], plane[1], plane[2], plane[3]);
                    preGame.SetMeasuredSensorHeight(measuredFloor.SensorHeightM); // измеренная для «рядом» на параметрах (S133)
                    // внесённая высота есть — высота пола сцены равна внесённой, наклон и крен от сенсора (S133)
                    updated = updated.WithFloor(DanceLab.Core.Scene.FloorGeometry.WithManualHeight(measuredFloor, scene.SensorHeightManualM));
                    changed = true;
                }
                catch (ArgumentException)
                {
                    // вырожденная плоскость пола: высоту и наклоны не пишем
                }
            }

            if (!changed)
            {
                return;
            }

            scene = updated;
            SaveScene();
        }

        /// <summary>Пишет сцену в файл этого запуска (S110, T109s): прежняя версия сохраняется,
        /// новая становится текущей; неудача — строка в отладке, окно продолжает работать.</summary>
        internal void SaveScene()
        {
            if (scenePath.Length == 0)
            {
                return;
            }

            try
            {
                var previous = SceneStore.Load(scenePath);
                var versions = new List<SceneSettings>(previous.Versions) { previous.Current };
                SceneStore.Save(scenePath, new SceneStoreState(scene, versions));
                preGame.SetScene(scene); // экран «Параметры сцены» показывает свежую сцену (S117, T109t1)
                journal?.Note("event", "сцена сохранена: версия " + versions.Count.ToString(CultureInfo.InvariantCulture)
                    + ", экран " + (scene.Screen != null ? "записан" : "не записан")); // сохранение сцены (T110ad2)
            }
            catch (Exception ex)
            {
                SayDebug("Сцена не сохранена (" + scenePath + "): " + ex.Message);
            }
        }

        /// <summary>«Сохранить» на параметрах сцены (S117, T109t1; S133): выбранная ступень диагонали
        /// и/или выбранная высота сенсора пишутся в сцену и в хранилище; ничего не выбрано — кнопка
        /// ничего не меняет. Внесённая высота становится высотой пола сцены (наклон и крен от
        /// сенсора); «по сенсору» возвращает полу измеренную высоту под камерой.</summary>
        internal void ApplySceneParamsSave()
        {
            var changed = false;
            if (preGame.SelectedDiagonalStep is { } diagonal)
            {
                scene = scene.WithDiagonal(diagonal);
                changed = true;
            }

            if (preGame.SelectedSensorHeightStep.HasValue || preGame.SelectedSensorHeightBySensor)
            {
                var manual = preGame.SelectedSensorHeightStep;
                preGame.SetMeasuredSensorHeight(measuredFloorHeightM); // измеренная для показа «рядом» (S133)
                var measuredFloor = scene.Floor;
                scene = scene.WithSensorHeightManual(manual);
                if (measuredFloor is { } floor)
                {
                    scene = scene.WithFloor(DanceLab.Core.Scene.FloorGeometry.WithManualHeight(floor, manual));
                    if (!manual.HasValue && !double.IsNaN(measuredFloorHeightM))
                    {
                        // «по сенсору»: полу возвращается измеренная высота, наклон и крен прежние
                        scene = scene.WithFloor(new FloorInfo(measuredFloorHeightM, floor.PitchDeg, floor.RollDeg));
                    }
                }

                changed = true;
            }

            if (!changed)
            {
                return;
            }

            SaveScene();
        }

        /// <summary>Известная сцена для снимка «Параметров сцены» (trial-scene S119, T109t1):
        /// демо-экран 65 дюймов из GestureDemo.Scene, пол 1,2 метра, ритуал дал направление 0 и
        /// точку (0; 0,95; 0), проверка 0,05 метра.</summary>
        internal static SceneSettings DemoSceneParams()
        {
            var utc = DateTime.UtcNow;
            return SceneSettings.Empty
                .WithScreen(GestureDemo.Scene, utc)
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0))
                .WithCheck(0.05, utc);
        }

        /// <summary>
        /// Быстрая проверка сцены открывается после входа с пройденным ритуалом (S114) и после
        /// обучения (T110d: прежде для профиля без пройденного обучения она не показывалась
        /// никогда). Экран сцены есть: проверка трёх точек (specs/player/trial-scene.md, S114,
        /// T109s). Экрана нет: проверка не идёт — предложение «Настроить сцену»/«Позже» с ответом
        /// головой (S114, S121, T110b). Если после входа открылось обучение, ни то ни другое его
        /// не перебивает. Без сенсорной сессии ни проверка, ни предложение не открываются (S114:
        /// проверка после ритуала, а ритуал есть только с сенсором; без сенсора нет и ожидания
        /// начальной позы, S105): EnterAs из регрессий и входа без сенсора ничего не открывает.
        /// </summary>
        internal void OpenSceneCheckAfterLogin()
        {
            if (session == null || preGame.CurrentScreen != PreGameScreen.Menu)
            {
                return;
            }

            if (scene.Screen == null)
            {
                // Экрана сцены нет (S114, T110b): не оставлять игрока в меню — предложение настройки
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                return;
            }

            StartSceneCheck();
        }

        /// <summary>Запуск быстрой проверки (S114, T109s): игрок стоит в точке ритуала, игра
        /// подсвечивает первую точку и ждёт показ остановленной рукой; «Позже» пропускает.</summary>
        internal void StartSceneCheck()
        {
            preGame.SetSceneCheckNoScreen(false); // обычная проверка точками, не предложение (T110b)
            preGame.SetSceneCheckOverTolerance(false); // обычная проверка, не результат выше допуска (T110s3)
            sceneCheckFailed = false; // новая проверка: признак «выше допуска» сброшен (T111f4, часть e)
            sceneCheckActive = true;
            sceneCheckIndex = 0;
            sceneCheckClock = 0.0;
            sceneCheckTracker.Reset();
            sceneCheckAccept.Reset();
            preGame.SetSceneCheckHold(0.0);
            Array.Clear(sceneCheckErrors, 0, sceneCheckErrors.Length);
            preGame.Show(PreGameScreen.SceneCheck);
            UpdateSceneCheckUi();
        }

        /// <summary>
        /// Тик быстрой проверки (specs/player/trial-scene.md, S114, T110s3): курсор жеста на этом
        /// экране спрятан, руку читает трекер проверки из кадра жестов. Приём показа — тот же
        /// механизм, что на шаге показов полной настройки (T110s2): удержание копится, пока луч
        /// остановлен (Pointing.Still), время удержания из настроек (S125, T110ac, T110ae2), сброс при
        /// дрейфе точки остановки больше SceneSetupHoldDriftDeg; вокруг точки растёт кольцо заполнения.
        /// Кружок стоит на макете в долях SceneCheckPoints; образец — положение кружка в системе
        /// координат курсора (u = x/ширина площади, v = 1 − y/высота). Ошибка точки —
        /// ScreenSolver.ResidualM по экрану, которым играл бы курсор (GestureScreenPlane()).
        /// После третьей точки средняя ошибка решает (FinishSceneCheck).
        /// </summary>
        internal void StepSceneCheck(double dt)
        {
            if (sceneCheckDoneUntil > 0.0)
            {
                // итог проверки простаивает на экране с результатом (S126, T110ac):
                // часы проверки идут, по достижении срока шаг ведёт строка таблицы —
                // фича подаёт Elapsed, Show(Menu) делает действие строки (T111f4, часть e)
                sceneCheckClock += dt;
                if (sceneCheckClock >= sceneCheckDoneUntil)
                {
                    journal?.Reason("часы: итог проверки"); // автоуход итога не от ввода (T110ad4)
                    sceneCheckDoneUntil = -1.0;
                    flow.Emit(CommandKind.Elapsed, null); // строка шага Done: Menu, SceneCheck.Skipped
                }

                return;
            }

            if (gesturesFrozen || !sceneCheckActive || preGame.CurrentScreen != PreGameScreen.SceneCheck)
            {
                return;
            }

            journal?.Reason("часы: быстрая проверка"); // шаги проверки ведут часы (T110ad2, таблица контракта)
            var mock = preGame.SceneCheckViewRect();
            if (mock.IsEmpty || mock.Width <= 0 || mock.Height <= 0)
            {
                return; // макет ещё не размечен: кадры не идут, удержание не копится
            }

            sceneCheckClock += dt;
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var frame = sceneCheckTracker.Update(sceneCheckClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillTip - pointing.StillOrigin).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);
            var accepted = sceneCheckAccept.Feed(sceneCheckClock, still, stopDir);
            preGame.SetSceneCheckHold(sceneCheckAccept.Progress); // кольцо заполнения (S114, T110s3)
            if (!accepted)
            {
                return;
            }

            // образец: кружок на макете в долях SceneCheckPoints, в системе координат курсора
            // (та же площадь, в которой ходит курсор жеста, S114, T110s3)
            var (targetU, targetV) = SceneCheckPoints[sceneCheckIndex];
            var circleX = mock.Left + (targetU * mock.Width);
            var circleY = mock.Top + ((1.0 - targetV) * mock.Height);
            var aim = new ScreenAim(
                circleX / shellWidth,
                1.0 - (circleY / shellHeight),
                new AimRay(pointing.StillOrigin, (pointing.StillTip - pointing.StillOrigin).Normalized()));
            var plane = GestureScreenPlane();
            sceneCheckErrors[sceneCheckIndex] = plane == null
                ? double.NaN
                : ScreenSolver.ResidualM(plane, aim);
            System.Media.SystemSounds.Asterisk.Play(); // сигнал приёма, как в полной настройке (T110s2)
            // приём точки: шаг ведёт строка таблицы (T111f4, часть e) — фича подаёт
            // SceneCheckPoint, счётчик и экран обновляет действие строки (PointTaken),
            // на третьей точке строка шага Point3 выбирает итог условием SceneCheckPassed
            flow.Emit(CommandKind.SceneCheckPoint, null);
        }

        /// <summary>Шаг быстрой проверки для линзы таблицы (T111f4, часть e,
        /// specs/player/trial-pregame-states.md, «Быстрая проверка (экран SceneCheck)»):
        /// срок итога задан — Done; проверка не идёт и экрана сцены нет — NoScreen;
        /// проверка не идёт и итог выше допуска — Failed; иначе по номеру точки —
        /// Point1, Point2, Point3.</summary>
        internal string Step()
        {
            if (sceneCheckDoneUntil > 0.0)
            {
                return "Done"; // итог стоит с результатом до автоухода (S126, T110ac)
            }

            if (!sceneCheckActive && scene.Screen == null)
            {
                return "NoScreen"; // «Настроить сцену»/«Позже» (S114, T110b)
            }

            if (!sceneCheckActive && sceneCheckFailed)
            {
                return "Failed"; // точность ниже допуска (S114, T110s3)
            }

            return sceneCheckIndex switch
            {
                0 => "Point1",
                1 => "Point2",
                _ => "Point3",
            };
        }

        /// <summary>Средняя ошибка зафиксированных точек в допуске (T111f4, часть e):
        /// та же формула, что в FinishSceneCheck; условие строки шага Point3.</summary>
        internal bool SceneCheckPassed()
        {
            var mean = 0.0;
            foreach (var error in sceneCheckErrors)
            {
                mean += error;
            }

            mean /= sceneCheckErrors.Length;
            return mean <= SceneCheckTolM;
        }

        /// <summary>Приём точки по строке таблицы (T111f4, часть e): счётчик точек плюс
        /// один и обновление экрана; зовётся действием SceneCheck.PointTaken.</summary>
        internal void PointTaken()
        {
            sceneCheckIndex++;
            UpdateSceneCheckUi();
        }

        /// <summary>Итог быстрой проверки (S114, T110s3): решение приходит от строки
        /// таблицы (T111f4, часть e) — на шаге Point3 условие SceneCheckPassed выбирает
        /// действие SceneCheck.Passed или SceneCheck.Failed. Средняя ошибка по ResidualM
        /// не больше SceneCheckTolM — сцена верна, результат пишется в файл сцены и итог
        /// стоит до автоухода. Иначе — «точность ниже допуска», кнопки «Настроить сцену»
        /// и «Позже» с ответом головой; запись проверки в файл не делается.</summary>
        internal void FinishSceneCheck(bool passed)
        {
            var mean = 0.0;
            foreach (var error in sceneCheckErrors)
            {
                mean += error;
            }

            mean /= sceneCheckErrors.Length;
            journal?.Note("event", "проверка: средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см → " + (passed ? "верна" : "неверна")); // итог быстрой проверки (T110ad2, контракт «Явные причины»)
            var result = "Средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см — "
                + (passed ? "сцена верна" : "точность ниже допуска");
            sceneCheckActive = false;
            sceneCheckFailed = !passed; // тот же признак, что ставит вид (SetSceneCheckOverTolerance(true)) (T111f4, часть e)
            if (passed)
            {
                preGame.SetSceneCheck(0, SceneCheckPoints.Length, result);
                scene = scene.WithCheck(mean, DateTime.UtcNow);
                SaveScene();
                sceneCheckDoneUntil = sceneCheckClock + SceneCheckDoneSec; // итог стоит с результатом, меню само (S126, T110ac)
                return;
            }

            // ошибка выше допуска (S114, T110s3): предложение полной настройки теми же
            // кнопками и ответом головой, что на варианте без экрана; перестройка экрана
            // стирает счётчик и результат — результат ставится следом
            preGame.SetSceneCheckOverTolerance(true);
            preGame.SetSceneCheck(0, SceneCheckPoints.Length, result);
        }

        /// <summary>Итог «сцена верна» от строки таблицы (T111f4, часть e): счётчик точек
        /// плюс один и итог; зовётся действием SceneCheck.Passed.</summary>
        internal void FinishPassed()
        {
            sceneCheckIndex++;
            FinishSceneCheck(true);
        }

        /// <summary>Итог «точность ниже допуска» от строки таблицы (T111f4, часть e):
        /// счётчик точек плюс один и итог; зовётся действием SceneCheck.Failed.</summary>
        internal void FinishFailed()
        {
            sceneCheckIndex++;
            FinishSceneCheck(false);
        }

        /// <summary>«Позже» на быстрой проверке (S114, T109s): пропуск без записи, главное меню;
        /// состояние «ошибка выше допуска» сбрасывается (T110s3).</summary>
        internal void SkipSceneCheck()
        {
            sceneCheckActive = false;
            sceneCheckFailed = false; // уход из проверки: признак «выше допуска» сброшен (T111f4, часть e)
            preGame.SetSceneCheckOverTolerance(false);
            if (preGame.CurrentScreen == PreGameScreen.SceneCheck)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }

        /// <summary>Экран быстрой проверки: подсвеченная точка и счётчик «1 из 3» (S114, T109s).</summary>
        private void UpdateSceneCheckUi()
        {
            var (u, v) = SceneCheckPoints[sceneCheckIndex];
            preGame.SetSceneCheckPoint(u, v);
            preGame.SetSceneCheck(sceneCheckIndex + 1, SceneCheckPoints.Length, string.Empty);
        }
    }
}
