using System;
using System.Windows;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>
    /// Оформление главного окна и подписки носителей (T111f8mw3): куски конструктора MainWindow
    /// «размер окна, рабочая область, границы полного экрана, фон», «отладочная панель,
    /// её подписки», «кольцо камер», «события
    /// носителей и их подписки» вынесены слово в слово; обращения к членам окна идут через
    /// window. Поля окна readonly (debugPanel, cameraRing, carrierEvents) строит Make*,
    /// присваивает конструктор.
    /// </summary>
    internal static class WindowChromeSetup
    {
        // окно целиком помещается в рабочую область экрана (S31): при масштабе 150% окно 1320x780 шире и выше экрана,
        // правый край уходил за экран, низ оказывался под панелью задач
        internal static void ApplyWindowChrome(MainWindow window)
        {
            window.Title = "DanceLab: игрок (" + window.opts.Seq + ")";
            var workArea = SystemParameters.WorkArea; // DIPs, без панели задач
            window.Width = Math.Min(1320, workArea.Width);
            window.Height = Math.Min(780, workArea.Height);
            window.MaxWidth = Math.Max(320, workArea.Width);
            window.MaxHeight = Math.Max(240, workArea.Height);
            window.settingsState.NormalMaxWidth = window.MaxWidth; // запомнить для выхода из полного экрана (specs/player/fullscreen.md, S2)
            window.settingsState.NormalMaxHeight = window.MaxHeight;
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.Background = new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));
        }

        // отладочная панель (B7b) — подвид DebugPanelView (T111f8vw4): тёмные стили окна
        // (S23, E32), наполнение селекторов и сборка bar/controls/bars построены у подвида;
        // status и sensorButton — поля окна. Поле окна readonly, присваивание в конструкторе.
        // Стартовые --zoom/--speed подаёт окно после сборки — ApplyStartValues (T111f12d)
        internal static DebugPanelView MakeDebugPanel(MainWindow window)
        {
            return new DebugPanelView(WindowBrushes.Text, WindowBrushes.Panel, window.Resources,
                window.CreateDarkButtonStyle(), SettingsFeature.CreateDarkComboBoxStyle(), SettingsFeature.CreateDarkComboBoxItemStyle(),
                MainWindow.IndexOfTracker(window.opts.Tracker), window.status, window.sensorButton, window.angleRing);
        }

        internal static void SubscribeDebugPanel(MainWindow window)
        {
            window.debugPanel.TrackerBox.SelectionChanged += async (s, e) => await window.OnTrackerChanged();
            window.sensorButton.Click += async (s, e) => await window.OnSensorButton();
            window.debugPanel.RecordButton.Click += (s, e) => window.ToggleRecord();
            window.debugPanel.ModeBox.SelectionChanged += (s, e) => window.OnModeChanged();
            window.debugPanel.SpeedSlider.ValueChanged += (s, e) => window.OnSpeedChanged(window.debugPanel.SpeedSlider.Value);
            window.debugPanel.ZoomSlider.ValueChanged += (s, e) => window.OnZoomChanged(window.debugPanel.ZoomSlider.Value);
            window.countdownTimer.Tick += (s, e) => window.CountdownTick();
        }

        // стартовые значения скорости и кадра (T111f12d): ключи --speed и --zoom, иначе 1,0; зовёт
        // конструктор окна после сборки частей и входа команд (сразу после SubscribeScreens): разнос
        // скорости доходит до хода танца, поэтому раньше его подавать нельзя; повтор со значением 1,0
        // ничего не делает (идемпотентность методов фич)
        internal static void ApplyStartValues(MainWindow window)
        {
            window.OnZoomChanged(window.opts.Zoom ?? 1.0);
            window.OnSpeedChanged(window.opts.Speed ?? 1.0);
        }

        // стрелка танцора в центре кольца камер (S13, S24, T108e) — подвид
        // CameraRingView (T111f8vw3): стрелка и подпись «танцор» построены у подвида,
        // окно держит переходник ringArrow; порядок детей angleRing прежний.
        // Поле окна readonly, присваивание в конструкторе
        internal static CameraRingView MakeCameraRing(MainWindow window)
        {
            return new CameraRingView(window.angleRing, WindowBrushes.Text);
        }

        // кнопка «Игровой экран» в строке режима отладки (S50)
        internal static void SubscribeUiButton(MainWindow window)
        {
            window.debugPanel.UiButton.Click += (s, e) => window.SetUiMode(UiMode.Game);
        }

        // обработчики событий носителей (T111f8ce1): тела семи обработчиков уехали в
        // Features/CarrierEvents.cs, окно подставляет переходник CarrierWindowHost (T111f8mw4).
        // Поле окна readonly, присваивание в конструкторе
        internal static CarrierEvents MakeCarrierEvents(MainWindow window)
        {
            return new CarrierEvents(new CarrierWindowHost(window), window, () => window.attempt); // окно — и ISecondSceneView (T112s-c6e)
        }

        internal static void SubscribeCarriers(MainWindow window)
        {
            window.media.MediaOpened += (s, e) => window.carrierEvents.MediaOpened();
            window.media.MediaFailed += (s, e) => window.carrierEvents.MediaFailed(e.ErrorException.Message);
            window.media2.MediaOpened += (s, e) => window.carrierEvents.Media2Opened();
            window.media2.MediaFailed += (s, e) => window.carrierEvents.Media2Failed(e.ErrorException.Message);
            window.media.MediaEnded += (s, e) => window.carrierEvents.MediaEnded();
            window.speedMedia.MediaOpened += (s, e) => window.carrierEvents.SpeedMediaOpened();
            window.speedMedia.MediaFailed += (s, e) => window.carrierEvents.SpeedMediaFailed(e.ErrorException.Message);
        }
    }
}
