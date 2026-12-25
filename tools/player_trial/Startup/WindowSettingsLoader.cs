using System.IO;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Чтение настроек запуска главного окна (T111f8mw3): куски конструктора MainWindow
    /// «настройка игры» (tuning.json и создание объектов, которым нужно удержание) и
    /// «настройка вида „Ракурсы эталона“» (appearance.json и перекрытия --views и --camera2)
    /// вынесены слово в слово; обращения к членам окна идут через window. Поля окна readonly
    /// (duoRitual, tutorialStopTracker, stopPoseTrackers, edgePager) строит Make*,
    /// присваивает конструктор.
    /// </summary>
    internal static class WindowSettingsLoader
    {
        // настройка игры (specs/player/trial-settings.md, S4, T110ae2): tuning.json читается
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
        // путь как у профилей (AppearanceStore.DefaultPath); --views и --camera2 перекрывают файл.
        // В регрессиях и снимках состояний файл настройки демонстрационный (T109zc): рабочий
        // data/settings/appearance.json не читается и не пишется
        internal static void ApplyAppearance(MainWindow window)
        {
            window.settingsState.AppearancePath = window.opts.Regress != null || window.opts.GameState != null
                ? Path.Combine(MainWindow.RepoRoot(), "data", "preview", "appearance-demo.json")
                : AppearanceStore.DefaultPath;
            var appearance = AppearanceStore.Load(window.settingsState.AppearancePath);
            window.viewsFeature.ViewCount = appearance.ViewCount;
            window.viewsFeature.SecondViewCamera = appearance.SecondCamera;
            if (window.opts.Views.HasValue)
            {
                window.viewsFeature.ViewCount = window.opts.Views.Value;
            }

            if (window.opts.Camera2 != null)
            {
                window.viewsFeature.SecondViewCamera = window.opts.Camera2;
            }
        }

        // места входа вдвоём (trial-duel, раздел 4): счёт «Три счёта» — экземпляр на место;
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
