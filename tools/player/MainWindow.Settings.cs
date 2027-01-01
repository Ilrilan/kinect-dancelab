// MainWindow.Settings.cs — настройки игры: пересылки области в фичу SettingsFeature (T111f5b).
// Тела методов области переехали в Features/SettingsFeature.cs слово в слово (шаблон выноса
// фичи, specs/player/architecture.md, раздел «Фичи»). Здесь остались: свойство создания
// фичи, сборка тёмного стиля кнопки окном (T112s-c6g), пересылки для вызывающих из других
// областей окна и из проверок (Regression/), явные реализации поверхности окна ISettingsHost
// — члены окна живут в файлах других областей и остаются приватными, поэтому реализация явная.
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, ISettingsHost
    {
        private SettingsFeature? _settingsFeature;

        /// <summary>Фича настроек игры (экран «Настройки», применение настроек): создаётся
        /// лениво, при первом обращении из пересылок (T111f5b). Вид передан напрямую; устройства
        /// и остальные члены окна фича читает в момент вызова через ISettingsHost (правка после
        /// влива 03c8cd4: первое обращение к фиче — в конструкторе окна, до создания устройств).</summary>
        private SettingsFeature settingsFeature => _settingsFeature ??= new SettingsFeature(this, preGame, () => recordCard); // площадка приходит методом UsePlayAreaView после создания hudShell (T112s-c8a, ревью)

        // Пересылки области настроек (T111f5b): тела — в SettingsFeature; пересылки остаются,
        // пока методы зовут другие области окна и проверки (шаблон выноса фичи, п. 5).
        internal void ApplyPlayArea() => settingsFeature.ApplyPlayArea(); // internal: WindowViewParts (T111f8mw2)

        internal void ApplyFullScreen(bool on) => settingsFeature.ApplyFullScreen(on); // internal: WindowKeys (T111f8mw1)

        /// <summary>Тёмный стиль кнопки (S23, аудит 2026-11-23): сборка переехала из фичи в окно
        /// (T112s-c6g) — те же кисти окна, что возвращали снятые члены ISettingsHost
        /// (WindowBrushes.RingIdle и WindowBrushes.Text), идут тем же статическим способом
        /// SettingsStyles.CreateDarkButtonStyle (T111f8sl8): единое место сборки стиля.</summary>
        internal Style CreateDarkButtonStyle() => SettingsStyles.CreateDarkButtonStyle(WindowBrushes.RingIdle, WindowBrushes.Text); // internal: WindowChromeSetup (T111f8mw3)



        internal void ApplyTuning(TuningSettings next) => settingsFeature.ApplyTuning(next); // internal: Regression/PreGameMenuRegression (К16-f)

        internal ConfirmMethods MethodsMask() => settingsFeature.MethodsMask(); // internal: WindowSettingsLoader (T111f8mw3)

        private void ApplyMethodToggle(SettingsMethod method, bool value) => settingsFeature.ApplyMethodToggle(method, value);

        // Поверхность окна ISettingsHost: явные реализации ведут к существующим членам окна.
        TuningSettings ISettingsHost.Tuning { get => settingsState.Tuning; set => settingsState.Tuning = value; }

        string ISettingsHost.TuningPath => settingsState.TuningPath;

        UiMode ISettingsHost.UiMode => settingsState.UiMode;

        RitualTracker ISettingsHost.Ritual { get => ritualState.Ritual; set => ritualState.Ritual = value; }

        RitualTracker[] ISettingsHost.DuoRitual => windowLoginState.DuoRitual;

        RitualLeader ISettingsHost.RitualLeader { get => ritualState.RitualLeader; set => ritualState.RitualLeader = value; }

        double ISettingsHost.NormalMaxWidth => settingsState.NormalMaxWidth;

        double ISettingsHost.NormalMaxHeight => settingsState.NormalMaxHeight;

        double ISettingsHost.MaxWidth { set => MaxWidth = value; }

        double ISettingsHost.MaxHeight { set => MaxHeight = value; }

        System.Windows.WindowStyle ISettingsHost.WindowStyle { set => WindowStyle = value; }

        System.Windows.ResizeMode ISettingsHost.ResizeMode { set => ResizeMode = value; }

        System.Windows.WindowState ISettingsHost.WindowState { set => WindowState = value; }

        // --- Устройства и члены окна, создаваемые в конструкторе окна: фича читает их
        // в момент вызова (правка после влива 03c8cd4) ---
        SessionJournal? ISettingsHost.Journal => journal;

        ISettingsGestures ISettingsHost.Gestures => gestures;

        VoiceController ISettingsHost.Voice => voice;

        InputOptions ISettingsHost.InputOptions => inputOptions;

        SceneSetupShowAccept ISettingsHost.SceneSetupAccept => sceneSetupState.SceneSetupAccept;

        SceneSetupShowAccept ISettingsHost.SceneCheckAccept => sceneCheckAccept;

        StopPoseParams ISettingsHost.StopPoseParams => settingsState.StopPoseParams;

        EdgePager ISettingsHost.EdgePager => edgePager;
    }
}
