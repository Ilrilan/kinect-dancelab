using System.IO;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>
    /// Чтение настроек запуска главного окна (T111f8mw3): куски конструктора MainWindow
    /// «настройка игры» (tuning.json и создание объектов, которым нужно удержание) и
    /// «настройка вида „Ракурсы эталона“» (appearance.json и перекрытие --camera2) вынесены
    /// слово в слово; обращения к членам окна идут через window. Число ракурсов с перекрытием
    /// --views — ApplyViewCount (T112a8-b2): конструктор зовёт его после построения частей
    /// окна; файл настройки читается один раз в ApplyAppearance, шаг записи получает
    /// настройки параметром. Поля окна readonly (duoRitual, tutorialStopTracker,
    /// stopPoseTrackers, edgePager) строит Make*, присваивает конструктор.
    /// </summary>
    internal static class WindowSettingsLoader
    {
        // настройка игры (specs/player/settings.md, S4, T110ae2): tuning.json читается
        // при старте, путь как у вида; в регрессиях и снимках файл демонстрационный (S6) —
        // рабочий data/settings/tuning.json не читается и не пишется. Сначала настройка,
        // затем объекты, которым нужно удержание (S3)
        internal static void ApplyTuning(MainWindow window)
        {
            window.settingsState.TuningPath = window.opts.Regress != null || window.opts.GameState != null
                ? Path.Combine(MainWindow.RepoRoot(), "data", "preview", "tuning-demo.json")
                : TuningStore.DefaultPath;
            window.settingsState.Tuning = TuningStore.Load(window.settingsState.TuningPath);
            window.settingsState.StopPoseParams.HoldSec = window.settingsState.Tuning.HoldSec;
            window.gestures.HoldSec = window.settingsState.Tuning.HoldSec; // удержание курсора — из настройки при старте (S154, T154a)
            window.gestures.Methods = window.MethodsMask(); // маска способов — из настройки при старте (S156, T156)
            window.preGame.SetConfirmMethods(window.gestures.Methods); // подсказки собираются по включённым способам (S156, T156)
            window.preGame.SetTuning(window.settingsState.Tuning); // экран настроек при старте показывает значения из файла, включатели тоже (S4, S156)
            window.sceneSetupState.SceneSetupAccept.NeedHoldSec = window.settingsState.Tuning.HoldSec;
            window.sceneCheckAccept.NeedHoldSec = window.settingsState.Tuning.HoldSec;
            window.ritualState.Ritual = new RitualTracker(window.settingsState.Tuning.HoldSec);
            window.ritualState.RitualLeader = new RitualLeader(window.settingsState.Tuning.HoldSec);
            window.preGame.SetTutorialHoldText("Держите " + TuningSettings.HoldWords(window.settingsState.Tuning.HoldSec)); // счёт обучения из настройки (S1, T110ae4)
        }

        // настройка вида «Ракурсы эталона» (S130, T109za): appearance.json читается при старте,
        // путь как у профилей (AppearanceStore.DefaultPath); --camera2 перекрывает файл.
        // В регрессиях и снимках состояний файл настройки демонстрационный (T109zc): рабочий
        // data/settings/appearance.json не читается и не пишется. Файл настройки читается
        // здесь один раз, шаг записи ApplyViewCount получает настройки параметром
        internal static AppearanceSettings ApplyAppearance(MainWindow window)
        {
            window.settingsState.AppearancePath = window.opts.AppearanceDemoPath
                ?? (window.opts.Regress != null || window.opts.GameState != null
                    ? Path.Combine(MainWindow.RepoRoot(), "data", "preview", "appearance-demo.json")
                    : AppearanceStore.DefaultPath); // подмена пути demo-файла только для тестов (T112z-th); без неё выбор прежний
            var appearance = AppearanceStore.Load(window.settingsState.AppearancePath);
            window.viewsFeature.SecondViewCamera = appearance.SecondCamera; // ракурс второй камеры до числа: SetViewCount сам подгружает источник второго вида (S132)
            if (window.opts.Camera2 != null)
            {
                window.viewsFeature.SecondViewCamera = window.opts.Camera2;
            }
            return appearance;
        }

        // пишет число ракурсов через метод состояния вида; зовётся конструктором окна после
        // построения частей окна, потому что метод строит медиа-часть окна (T112a8-b2).
        // Настройки получены параметром из ApplyAppearance (файл настройки читается один
        // раз там), затем перекрытие --views (В7)
        internal static void ApplyViewCount(MainWindow window, AppearanceSettings appearance)
        {
            window.viewsFeature.SetViewCount(appearance.ViewCount); // число ракурсов через метод (T112a8-b, В6): панель и носитель согласованы при старте
            if (window.opts.Views.HasValue)
            {
                window.viewsFeature.SetViewCount(window.opts.Views.Value); // перекрытие параметром запуска тем же методом, после настройки (В7)
            }
        }

        // места входа вдвоём (duel, раздел 4): счёт «Три счёта» — экземпляр на место;
        // поле окна readonly, присваивание в конструкторе (T110ae2)
        internal static RitualTracker[] MakeDuoRitual(MainWindow window)
        {
            return new[] { new RitualTracker(window.settingsState.Tuning.HoldSec), new RitualTracker(window.settingsState.Tuning.HoldSec) };
        }

        // шаг «Остановка танца» обучения (S137, T109ze): трекер позы игрока с общими
        // параметрами остановки; поле окна readonly, присваивание в конструкторе (T110ae2)
        internal static StopPoseTracker MakeTutorialStopTracker(MainWindow window)
        {
            return new StopPoseTracker(window.settingsState.StopPoseParams);
        }

        // распознавание позы остановки (S101-S103): трекер на игрока; поле окна readonly,
        // присваивание в конструкторе (T110ae2)
        internal static StopPoseTracker[] MakeStopPoseTrackers(MainWindow window)
        {
            return new[] { new StopPoseTracker(window.settingsState.StopPoseParams), new StopPoseTracker(window.settingsState.StopPoseParams) };
        }

        // листание у края экрана (T110x): удержание из настройки и зона края из ядра;
        // поле окна readonly, присваивание в конструкторе (T110ae2)
        internal static EdgePager MakeEdgePager(MainWindow window)
        {
            return new EdgePager(window.settingsState.Tuning.HoldSec, GestureTracker.PageEdgeZone);
        }
    }
}
