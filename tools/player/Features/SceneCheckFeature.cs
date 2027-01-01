// Features/SceneCheckFeature.cs — быстрая проверка сцены и параметры сцены как фича (T111f5b,
// specs/player/architecture.md, раздел «Фичи», шаблон выноса фичи): состояние и методы
// области переехали из MainWindow.SceneCheck.cs слово в слово (принцип 11). Окно и вид общаются
// с фичей через две узкие поверхности: ISceneCheckView — показ (реализует PreGameChrome),
// ISceneCheckHost — члены окна вне области. T111f8sl20: поверхности и чистые расчёты разнесены
// по своим файлам (ISceneCheckView.cs, ISceneCheckHost.cs, ISceneCheckActions.cs,
// SceneRitualCalibration.cs, SceneParamsCalc.cs, SceneCheckAimError.cs). T111f8sl29: состояние
// (SceneCheckState.cs), запуск и тик (SceneCheckRunner.cs), итог (SceneCheckFinish.cs) и запись
// сцены (SceneCheckSceneStore.cs) разнесены по своим файлам; здесь — координация, обёртки
// поверхностей и параметры сцены. Состояние читают и пишут окно (MainWindow.cs) и тесты
// напрямую, поэтому одноимённые члены остались пересылками с прежними именами.
using System;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Быстрая проверка сцены и параметры сцены (specs/player/scene.md, S114, S117,
    /// S133): фича области «scene check» окна (T111f5b). Журнал и счётчик приёма показа фича
    /// получает напрямую; остальные члены окна — через ISceneCheckHost, показ — через
    /// ISceneCheckView. Состояние и шаги проверки живут в SceneCheckState, SceneCheckRunner,
    /// SceneCheckFinish и SceneCheckSceneStore (T111f8sl29).</summary>
    internal sealed class SceneCheckFeature : ISceneCheckActions
    {
        private readonly ISceneCheckHost host;
        private readonly ISceneCheckView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SceneCheckState state; // состояние проверки: одноимённые пересылки ниже (T111f8sl29)
        private readonly SceneCheckRunner run; // запуск и тик проверки (T111f8sl29)
        private readonly SceneCheckFinish finish; // итог проверки (T111f8sl29)
        private readonly SceneCheckSceneStore save; // запись сцены в файл (T111f8sl29)

        // члены окна вне области, которые оставшиеся тела зовут по именам: чтение через поверхность,
        // имена сохранены — тела не менялись
        private SceneSettings scene { get => host.Scene; set => host.Scene = value; }
        private double ritualFacingRad => host.RitualFacingRad;
        private DanceLab.Core.Scene.Vec3? ritualRootPos => host.RitualRootPos;
        private double measuredFloorHeightM => host.MeasuredFloorHeightM;

        // состояние области (T111f8sl29): одноимённые пересылки — прежняя внутренняя поверхность
        // для окна (MainWindow.cs), регрессий и тестов, читающих и пишущих поля напрямую
        /// <summary>Точки быстрой проверки на экране (S114, T109s): левый верхний квадрант,
        /// правый нижний, центр; u — 0 левый край, v — 0 низ.</summary>
        internal static readonly (double U, double V)[] SceneCheckPoints = SceneCheckState.SceneCheckPoints;

        /// <summary>Допуск средней ошибки быстрой проверки, м: не больше — сцена верна (S114, на глаз).</summary>
        internal const double SceneCheckTolM = SceneCheckState.SceneCheckTolM;

        /// <summary>Быстрая проверка сцены идёт (S114, T109s).</summary>
        internal bool sceneCheckActive { get => state.sceneCheckActive; set => state.sceneCheckActive = value; }

        /// <summary>Номер подсвеченной точки быстрой проверки, 0..2.</summary>
        internal int sceneCheckIndex { get => state.sceneCheckIndex; set => state.sceneCheckIndex = value; }

        /// <summary>Ошибки зафиксированных точек, м (S114).</summary>
        internal double[] sceneCheckErrors => state.sceneCheckErrors;

        /// <summary>До каких часов проверки итог простоя стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        internal double sceneCheckDoneUntil { get => state.sceneCheckDoneUntil; set => state.sceneCheckDoneUntil = value; }

        /// <summary>Итог проверки выше допуска (T111f4, часть e): тот же признак, который
        /// вид ставит через SetSceneCheckOverTolerance(true); читатель шага даёт Failed.</summary>
        internal bool sceneCheckFailed { get => state.sceneCheckFailed; set => state.sceneCheckFailed = value; }

        /// <summary>Конструктор фичи только запоминает переданное и собирает сущности
        /// (шаблон выноса, п. 2; T111f8sl29).</summary>
        public SceneCheckFeature(ISceneCheckHost host, ISceneCheckView preGame, SessionJournal? journal,
            SceneSetupShowAccept sceneCheckAccept, IPreGameFlow flow, IClock? clock = null)
        {
            this.host = host;
            this.preGame = preGame;
            state = new SceneCheckState();
            run = new SceneCheckRunner(host, preGame, state, sceneCheckAccept, flow, journal);
            finish = new SceneCheckFinish(host, this, preGame, state, journal);
            finish.Clock = clock ?? SystemClock.Instance; // итог проверки живёт на часах окна (T112s-a9)
            save = new SceneCheckSceneStore(host, preGame, journal);
        }

        // --- Методы области: координация и обёртки. Шаги проверки — SceneCheckRunner,
        // итог — SceneCheckFinish, запись сцены — SceneCheckSceneStore (T111f8sl29) ---

        // явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы и
        // признаки остаются internal, члены поверхности ведут к ним
        void ISceneCheckActions.SaveScene() => SaveScene();

        bool ISceneCheckActions.SceneCheckActive { get => sceneCheckActive; set => sceneCheckActive = value; }

        double ISceneCheckActions.SceneCheckDoneUntil { get => sceneCheckDoneUntil; set => sceneCheckDoneUntil = value; }

        void ISceneCheckActions.OpenSceneCheckAfterLogin() => OpenSceneCheckAfterLogin();

        void ISceneCheckActions.CalibrateSceneFromRitual(SceneInfo? frameScene) => CalibrateSceneFromRitual(frameScene);

        /// <summary>
        /// Ритуал калибрует сцену (specs/player/scene.md, S111, T109s): направление корпуса и
        /// точка игрока из стойки, пол — из плоскости пола сенсора в кадре, если она есть; запись в
        /// файл сцены этого запуска. В профиль по-прежнему пишутся только мерки. Расчёт —
        /// SceneRitualCalibration.Apply (T111f8sl20).
        /// </summary>
        internal void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
            var (updated, measured, changed) = SceneRitualCalibration.Apply(scene, ritualFacingRad, ritualRootPos, frameScene);
            if (!double.IsNaN(measured))
            {
                preGame.SetMeasuredSensorHeight(measured); // измеренная для «рядом» на параметрах (S133)
            }

            if (!changed)
            {
                return;
            }

            scene = updated;
            SaveScene();
        }

        /// <summary>Пишет сцену в файл этого запуска (S110, T109s); тело — SceneCheckSceneStore
        /// (T111f8sl29).</summary>
        internal void SaveScene() => save.SaveScene();

        /// <summary>«Сохранить» на параметрах сцены (S117, T109t1; S133): выбранная ступень диагонали
        /// и/или выбранная высота сенсора пишутся в сцену и в хранилище; ничего не выбрано — кнопка
        /// ничего не меняет. Внесённая высота становится высотой пола сцены (наклон и крен от
        /// сенсора); «по сенсору» возвращает полу измеренную высоту под камерой. Расчёт —
        /// SceneParamsCalc.Apply (T111f8sl20).</summary>
        internal void ApplySceneParamsSave()
        {
            var (shown, changed) = SceneParamsCalc.Apply(scene, preGame.SelectedDiagonalStep,
                preGame.SelectedSensorHeightStep, preGame.SelectedSensorHeightBySensor,
                measuredFloorHeightM, value => scene = value);
            if (shown.HasValue)
            {
                preGame.SetMeasuredSensorHeight(shown.Value); // измеренная для показа «рядом» (S133)
            }

            if (!changed)
            {
                return;
            }

            SaveScene();
        }

        /// <summary>Известная сцена для снимка «Параметров сцены» (scene S119, T109t1):
        /// демо-экран 65 дюймов из GestureDemo.Scene, пол 1,2 метра, ритуал дал направление 0 и
        /// точку (0; 0,95; −1,25), проверка 0,05 метра. Расчёт — SceneParamsCalc.Demo (T111f8sl20).</summary>
        internal static SceneSettings DemoSceneParams(IClock? clock = null) => SceneParamsCalc.Demo(clock);

        /// <summary>Быстрая проверка открывается после входа (S114, T110d) — SceneCheckRunner
        /// (T111f8sl29).</summary>
        internal void OpenSceneCheckAfterLogin() => run.OpenSceneCheckAfterLogin();

        /// <summary>Запуск быстрой проверки (S114, T109s) — SceneCheckRunner (T111f8sl29).</summary>
        internal void StartSceneCheck() => run.StartSceneCheck();

        /// <summary>Тик быстрой проверки (S114, T110s3) — SceneCheckRunner (T111f8sl29).</summary>
        internal void StepSceneCheck(double dt) => run.StepSceneCheck(dt);

        /// <summary>Шаг линзы таблицы (T111f4, часть e) — SceneCheckRunner (T111f8sl29).</summary>
        internal string Step() => run.Step();

        /// <summary>Приём точки по строке таблицы (T111f4, часть e) — SceneCheckRunner (T111f8sl29).</summary>
        internal void PointTaken() => run.PointTaken();

        /// <summary>«Позже» на быстрой проверке (S114, T109s) — SceneCheckRunner (T111f8sl29).</summary>
        internal void SkipSceneCheck() => run.SkipSceneCheck();

        /// <summary>Средняя ошибка в допуске (T111f4, часть e) — SceneCheckFinish (T111f8sl29).</summary>
        internal bool SceneCheckPassed() => finish.SceneCheckPassed();

        /// <summary>Итог быстрой проверки (S114, T110s3) — SceneCheckFinish (T111f8sl29).</summary>
        internal void FinishSceneCheck(bool passed) => finish.FinishSceneCheck(passed);

        /// <summary>Итог «сцена верна» от строки таблицы (T111f4, часть e) — SceneCheckFinish (T111f8sl29).</summary>
        internal void FinishPassed() => finish.FinishPassed();

        /// <summary>Итог «точность ниже допуска» от строки таблицы (T111f4, часть e) — SceneCheckFinish (T111f8sl29).</summary>
        internal void FinishFailed() => finish.FinishFailed();
    }
}
