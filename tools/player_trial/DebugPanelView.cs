// T111f8vw4: отладочная панель (B7b, оформление UiMode.Debug) — подвид окна: строка режима,
// строка управления (S12, S14, S17, S21), HUD отладки и затмение отсчёта. Построение
// перенесено из конструктора MainWindow слово в слово; тёмные стили окна (S23, E32)
// применяет подвид (стили и словарь приходят параметрами — методы стилей в чужих файлах);
// стартовые --zoom/--speed применяет подвид. Обработчики событий, читающие состояние окна,
// остаются в окне: подвид отдаёт элементы свойствами только с get (образец: HudShellView).
// Спека: specs/player/trial-architecture.md (раздел «Виды»), specs/player/trial.md.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlayerTrial
{
    /// <summary>
    /// Отладочная панель (B7b) — подвид окна (T111f8vw4): элементы отладочного оформления
    /// и их сборка в bars; окно держит переходники с прежними именами, типами и доступностью.
    /// </summary>
    internal sealed class DebugPanelView
    {
        private readonly ComboBox _trackerBox;
        private readonly Button _recordButton;
        private readonly TextBlock _modeLabel;
        private readonly ComboBox _modeBox;
        private readonly Button _playButton;
        private readonly Button _restartButton;
        private readonly Button _attemptButton;
        private readonly TextBlock _countdownLabel;
        private readonly ComboBox _countdownBox;
        private readonly TextBlock _speedLabel;
        private readonly Slider _speedSlider;
        private readonly TextBlock _speedValue;
        private readonly TextBlock _soundValue;
        private readonly TextBlock _zoomLabel;
        private readonly Slider _zoomSlider;
        private readonly TextBlock _zoomValue;
        private readonly TextBlock _countdownText;
        private readonly Button _uiButton;
        private readonly StackPanel _controls;
        private readonly StackPanel _bars;
        private readonly TextBlock _hud;

        /// <summary>Построение отладочной панели: кисти, словарь ресурсов окна, тёмные стили
        /// (S23, E32), индекс трекера и стартовые --zoom/--speed приходят параметрами;
        /// status и sensorButton — поля окна из чужих файлов, angleRing — элемент подвида
        /// CameraRingView (T111f8vw3), пришиваются на прежних местах сборки.</summary>
        public DebugPanelView(Brush text, Brush panel, ResourceDictionary windowResources,
            Style darkButtonStyle, Style darkComboBoxStyle, Style darkComboBoxItemStyle,
            int trackerIndex, double? startZoom, double? startSpeed,
            TextBlock status, Button sensorButton, Canvas angleRing)
        {
            // элементы: код построения перенесён из инициализаторов полей окна слово в слово
            _trackerBox = new ComboBox { Width = 150, Margin = new Thickness(10, 8, 8, 8) };
            _recordButton = new Button { Content = "Запись", Width = 90, Margin = new Thickness(0, 8, 8, 8) };
            _modeLabel = new TextBlock { Foreground = text, Text = "Режим:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 8, 4, 8) };
            _modeBox = new ComboBox { Width = 140, Margin = new Thickness(0, 8, 8, 8) };
            _playButton = new Button { Content = "⏸ Пауза", Width = 100, FontSize = 20, Margin = new Thickness(10, 8, 8, 8) };
            _restartButton = new Button { Content = "⟳ Рестарт", Width = 100, FontSize = 20, Margin = new Thickness(0, 8, 8, 8) };
            _attemptButton = new Button { Content = "Попытка", Width = 100, FontSize = 20, Margin = new Thickness(0, 8, 8, 8) };
            _countdownLabel = new TextBlock { Foreground = text, Text = "Отсчёт:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 8, 4, 8) };
            _countdownBox = new ComboBox { Width = 70, Height = 40, FontSize = 18, VerticalAlignment = VerticalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
            _speedLabel = new TextBlock { Foreground = text, Text = "Скорость", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 8, 4, 8) };
            _speedSlider = new Slider { Width = 120, Minimum = 0.2, Maximum = 2.0, TickFrequency = 0.1, IsSnapToTickEnabled = true, SmallChange = 0.1, Value = 1.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
            _speedValue = new TextBlock { Foreground = text, Text = "x1.0", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
            _soundValue = new TextBlock { Foreground = text, Text = string.Empty, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 8, 12, 8) };
            _zoomLabel = new TextBlock { Foreground = text, Text = "Кадр", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 8, 4, 8) };
            _zoomSlider = new Slider { Width = 120, Minimum = 1.0, Maximum = 3.0, TickFrequency = 0.1, IsSnapToTickEnabled = true, SmallChange = 0.1, Value = 1.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
            _zoomValue = new TextBlock { Foreground = text, Text = "x1.0 × авто", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
            _countdownText = new TextBlock
            {
                Foreground = text,
                Background = new SolidColorBrush(Color.FromArgb(0xb0, 0x10, 0x11, 0x14)),
                FontSize = 110,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(24),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                Visibility = Visibility.Collapsed,
            };
            _uiButton = new Button { Content = "Игровой экран", Width = 125 };
            _controls = new StackPanel { Orientation = Orientation.Horizontal, Background = panel };
            _bars = new StackPanel { Background = panel };
            _hud = new TextBlock
            {
                Foreground = text,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 15,
                IsHitTestVisible = false,
            };

            ApplyWindowStyles(windowResources, darkButtonStyle, darkComboBoxStyle, darkComboBoxItemStyle);
            FillSelectors(trackerIndex);
            ApplyStartValues(startZoom, startSpeed);
            Assemble(panel, status, sensorButton, angleRing);
        }

        /// <summary>Тёмные стили — умолчания окна: тулбар целиком в одной тёмной теме
        /// (стили строятся в чужих файлах окна, приходят параметрами).</summary>
        private void ApplyWindowStyles(ResourceDictionary windowResources, Style darkButtonStyle,
            Style darkComboBoxStyle, Style darkComboBoxItemStyle)
        {
            // S23: window-level тёмный стиль кнопки — тулбар, кольцо камер и финальная карта;
            // наведение и нажатие не белят кнопку и не прячут подпись
            windowResources.Add(typeof(Button), darkButtonStyle);

            // E32: тёмные ComboBox и ComboBoxItem как умолчания окна — тулбар целиком в одной
            // тёмной теме; стилизация свойствами не перекрашивает popup (шаблон Aero2 красит
            // его системными кистями), поэтому полный шаблон из XAML-строки
            windowResources.Add(typeof(ComboBox), darkComboBoxStyle);
            windowResources.Add(typeof(ComboBoxItem), darkComboBoxItemStyle);
        }

        /// <summary>Селекторы: трекер по индексу из аргументов окна, режим «Проба», отсчёт 5 (S14).</summary>
        private void FillSelectors(int trackerIndex)
        {
            _trackerBox.Items.Add("Kinect SDK 2.0");
            _trackerBox.Items.Add("Nuitrack нативный");
            _trackerBox.Items.Add("Nuitrack AI");
            _trackerBox.SelectedIndex = trackerIndex;
            _modeBox.Items.Add("Проба");
            _modeBox.Items.Add("Сцена сенсора");
            _modeBox.SelectedIndex = 0;

            _countdownBox.Items.Add("3");
            _countdownBox.Items.Add("4");
            _countdownBox.Items.Add("5");
            _countdownBox.SelectedIndex = 2;
        }

        /// <summary>Стартовые значения --zoom и --speed из аргументов окна.</summary>
        private void ApplyStartValues(double? startZoom, double? startSpeed)
        {
            // стартовый множитель кадра (S21): --zoom либо умолчание слайдера 1.0 (ValueChanged на инициализатор не срабатывает)
            if (startZoom.HasValue)
            {
                _zoomSlider.Value = startZoom.Value;
            }

            // стартовая скорость (--speed, раздел 2 specs/player/trial-sound.md, T106e):
            // скорость задана до открытия записи (LoadRecord идёт позже, по Loaded), как выбор
            // ступени в ряду «Скорость» карточки записи: OnSpeedChanged ведёт speedFactor и
            // подсветку ступени на карточке и на игровом экране; запись грузится уже с ней
            if (startSpeed.HasValue)
            {
                _speedSlider.Value = startSpeed.Value;
            }
        }

        /// <summary>Сборка bar/controls/bars: порядок детей прежний; status и sensorButton —
        /// поля окна, angleRing — элемент подвида CameraRingView (T111f8vw3).</summary>
        private void Assemble(Brush panel, TextBlock status, Button sensorButton, Canvas angleRing)
        {
            var bar = new DockPanel { Background = panel, LastChildFill = false };
            DockPanel.SetDock(status, Dock.Right);
            bar.Children.Add(status);
            bar.Children.Add(_modeLabel);
            bar.Children.Add(_modeBox);
            _uiButton.Margin = new Thickness(8, 8, 8, 8);
            bar.Children.Add(_uiButton);
            bar.Children.Add(_trackerBox);
            bar.Children.Add(sensorButton);
            bar.Children.Add(_recordButton);

            _controls.Children.Add(_playButton);
            _controls.Children.Add(_restartButton);
            _controls.Children.Add(_attemptButton);
            _controls.Children.Add(_countdownLabel);
            _controls.Children.Add(_countdownBox);
            _controls.Children.Add(angleRing);
            _controls.Children.Add(_speedLabel);
            _controls.Children.Add(_speedSlider);
            _controls.Children.Add(_speedValue);
            _controls.Children.Add(_soundValue); // подпись звука рядом со значением скорости (T106b, S10)
            _controls.Children.Add(_zoomLabel);
            _controls.Children.Add(_zoomSlider);
            _controls.Children.Add(_zoomValue);
            _bars.Children.Add(bar);
            _bars.Children.Add(_controls);
        }

        public ComboBox TrackerBox => _trackerBox;
        public Button RecordButton => _recordButton;
        public ComboBox ModeBox => _modeBox;
        public Button PlayButton => _playButton;
        public Button RestartButton => _restartButton;
        public Button AttemptButton => _attemptButton;
        public ComboBox CountdownBox => _countdownBox;
        public Slider SpeedSlider => _speedSlider;
        public TextBlock SpeedValue => _speedValue;

        /// <summary>Подпись звука в отладочной полосе рядом со значением скорости (specs/player/trial-sound.md,
        /// раздел 5, T106b, S10): «Звук: подготовленный файл, 0,5×» или «Звук носителя, тон изменён»; на
        /// ступени 1 пустая. Отдельная от строки SetStatus (её перезаписывают сообщения); полоса bars в
        /// игре скрыта.</summary>
        public TextBlock SoundValue => _soundValue;
        public Slider ZoomSlider => _zoomSlider;
        public TextBlock ZoomValue => _zoomValue;
        public TextBlock CountdownText => _countdownText;
        public Button UiButton => _uiButton;

        /// <summary>Панель управления отладки (вторая строка тулбара).</summary>
        public StackPanel Controls => _controls;

        /// <summary>Обе панели отладки (строка режима и управление).</summary>
        public StackPanel Bars => _bars;

        /// <summary>HUD отладки: строка состояния сцены.</summary>
        public TextBlock Hud => _hud;
    }
}
