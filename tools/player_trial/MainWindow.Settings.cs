// MainWindow.Settings.cs — настройки игры: пересылки области в фичу SettingsFeature (T111f5b).
// Тела методов области переехали в Features/SettingsFeature.cs слово в слово (шаблон выноса
// фичи, specs/player/trial-architecture.md, раздел «Фичи»). Здесь остались: свойство создания
// фичи, пересылки для вызывающих из других областей окна и из проверок (Regression/), явные
// реализации поверхности окна ISettingsHost — члены окна живут в файлах других областей
// и остаются приватными, поэтому реализация явная.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, ISettingsHost
    {
        private SettingsFeature? _settingsFeature;

        /// <summary>Фича настроек игры (экран «Настройки», применение настроек): создаётся
        /// лениво, при первом обращении из пересылок (T111f5b). Вид и устройства (журнал,
        /// курсор жестов, голос, вход, приёмники удержания, счётчик позы остановки, листалка)
        /// переданы напрямую.</summary>
        private SettingsFeature settingsFeature => _settingsFeature ??= new SettingsFeature(
            this, preGame, journal, gestures, voice, inputOptions,
            sceneSetupAccept, sceneCheckAccept, stopPoseParams, edgePager);

        // Пересылки области настроек (T111f5b): тела — в SettingsFeature; пересылки остаются,
        // пока методы зовут другие области окна и проверки (шаблон выноса фичи, п. 5).
        private static Brush Frozen(Brush brush) => SettingsFeature.Frozen(brush);

        private void ApplyPlayArea() => settingsFeature.ApplyPlayArea();

        private void ApplyFullScreen(bool on) => settingsFeature.ApplyFullScreen(on);

        /// <summary>Пересылка стиля кнопки: тело переехало в SettingsFeature (T111f5b); метод
        /// стал экземплярным — кисти окна фича читает через ISettingsHost.</summary>
        private Style CreateDarkButtonStyle() => settingsFeature.CreateDarkButtonStyle();

        private static Style CreateDarkComboBoxStyle() => SettingsFeature.CreateDarkComboBoxStyle();

        private static Style CreateDarkComboBoxItemStyle() => SettingsFeature.CreateDarkComboBoxItemStyle();

        private void ApplyTuning(TuningSettings next) => settingsFeature.ApplyTuning(next);

        private ConfirmMethods MethodsMask() => settingsFeature.MethodsMask();

        private void ApplyMethodToggle(PreGameChrome.SettingsMethod method, bool value) => settingsFeature.ApplyMethodToggle(method, value);

        // Поверхность окна ISettingsHost: явные реализации ведут к существующим членам окна.
        TuningSettings ISettingsHost.Tuning { get => tuning; set => tuning = value; }

        string ISettingsHost.TuningPath => tuningPath;

        UiMode ISettingsHost.UiMode => uiMode;

        RitualTracker ISettingsHost.Ritual { get => ritual; set => ritual = value; }

        RitualTracker[] ISettingsHost.DuoRitual => duoRitual;

        RitualLeader ISettingsHost.RitualLeader { get => ritualLeader; set => ritualLeader = value; }

        double ISettingsHost.NormalMaxWidth => normalMaxWidth;

        double ISettingsHost.NormalMaxHeight => normalMaxHeight;

        Brush ISettingsHost.RingIdle => RingIdle;

        Brush ISettingsHost.Text => Text;

        Grid ISettingsHost.PlayAreaHost => playAreaHost;

        Grid ISettingsHost.PlayArea => playArea;

        double ISettingsHost.MaxWidth { set => MaxWidth = value; }

        double ISettingsHost.MaxHeight { set => MaxHeight = value; }

        System.Windows.WindowStyle ISettingsHost.WindowStyle { set => WindowStyle = value; }

        System.Windows.ResizeMode ISettingsHost.ResizeMode { set => ResizeMode = value; }

        System.Windows.WindowState ISettingsHost.WindowState { set => WindowState = value; }

        void ISettingsHost.SetStatus(string text) => SetStatus(text);
    }
}
