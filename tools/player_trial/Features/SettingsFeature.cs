// Features/SettingsFeature.cs — фича «настройки игры» (экран «Настройки», применение настроек)
// (T111f5b, specs/player/trial-architecture.md, раздел «Фичи», «Шаблон выноса фичи»): методы
// области переехали из MainWindow.Settings.cs слово в слово (принципы 1, 2, 4, 5, 7, 11).
// Окно и вид общаются с фичей через две узкие поверхности: ISettingsView — показ (реализует
// PreGameChrome), ISettingsHost — члены окна вне области (реализует MainWindow явными
// реализациями в MainWindow.Settings.cs). Состояния у фичи нет: поля области — общее
// состояние приложения и поля окна, фича читает и пишет их через ISettingsHost; устройства
// (журнал, курсор жестов, голос, вход, приёмники удержания, листалка) фича получает напрямую
// в конструкторе.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи «настройки игры» (принцип 5): ровно те члены вида,
    /// которые переносимый код зовёт сегодня; все уже открыты (public), доступность вида
    /// не менялась.</summary>
    internal interface ISettingsView
    {
        /// <summary>Окно подаёт значение удержания и включатели способов (S3, T110ae2, S156, T156).</summary>
        void SetTuning(TuningSettings tuning);

        /// <summary>Окно подаёт маску включённых способов: подсказки экранов (S156, T156).</summary>
        void SetConfirmMethods(ConfirmMethods methods);

        /// <summary>Окно подаёт счёт обучения из настройки (S1, T110ae4).</summary>
        void SetTutorialHoldText(string text);

        /// <summary>Ошибка нажатия, выключающего последний способ сказать «да» (S156, T156).</summary>
        void ShowSettingsError(string message);
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области,
    /// которые переносимый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.
    /// Реализует MainWindow явными реализациями в MainWindow.Settings.cs.</summary>
    internal interface ISettingsHost
    {
        // --- Общее состояние приложения (живёт в окне) ---
        TuningSettings Tuning { get; set; }     // настройка игры: читают методы области, пишет ApplyTuning
        string TuningPath { get; }              // путь файла настройки (TuningStore)
        UiMode UiMode { get; }                  // режим окна: текст статуса при неудаче записи настройки
        RitualTracker Ritual { get; set; }      // трекер ритуала: пересоздаётся при смене удержания
        RitualTracker[] DuoRitual { get; }      // трекеры ритуала вдвоём: пересоздаются при смене удержания
        RitualLeader RitualLeader { get; set; } // лидер ритуала: пересоздаётся при каждом ApplyTuning

        // --- Оформление окна (живёт в окне) ---
        Grid PlayAreaHost { get; }                      // обёртка игровой площади: размеры меряются по ней
        Grid PlayArea { get; }                          // игровая площадь: размеры и сдвиг ставит ApplyPlayArea
        double NormalMaxWidth { get; }                  // обычный максимум ширины: выход из полного экрана
        double NormalMaxHeight { get; }                 // обычный максимум высоты: выход из полного экрана
        double MaxWidth { set; }                        // максимум ширины окна (полный экран)
        double MaxHeight { set; }                       // максимум высоты окна (полный экран)
        System.Windows.WindowStyle WindowStyle { set; } // рамка окна (полный экран)
        System.Windows.ResizeMode ResizeMode { set; }   // изменение размера окна (полный экран)
        System.Windows.WindowState WindowState { set; } // состояние окна (полный экран)
        Brush RingIdle { get; }                         // кисть спокойного кольца: стиль кнопки
        Brush Text { get; }                             // кисть текста: стиль кнопки

        // --- Устройства и члены окна, создаваемые в конструкторе окна: фича читает их
        // в момент вызова (правка после влива 03c8cd4: конструктор фичи не запоминает
        // члены окна, создаваемые позже первого обращения к свойству фичи) ---
        SessionJournal? Journal { get; }                // журнал занятия: назначается окном, может остаться null
        GestureController Gestures { get; }             // владелец курсора жестов
        VoiceController Voice { get; }                  // владелец голосового управления
        InputOptions InputOptions { get; }              // включатели источников команд на сеанс
        SceneSetupShowAccept SceneSetupAccept { get; }  // приёмник удержания проверки сцены (T110ae2)
        SceneSetupShowAccept SceneCheckAccept { get; }  // приёмник удержания быстрой проверки сцены (T110ae2)
        StopPoseParams StopPoseParams { get; }          // общие параметры счётчика позы остановки
        EdgePager EdgePager { get; }                    // листалка краёв: удержание из настройки
    }

    /// <summary>Узкая поверхность фичи настроек для чужих фич (правило 9 шаблона выноса):
    /// маска способов подтверждения из включателей настройки. Реализует SettingsFeature;
    /// обучение зовёт TutorialFeature (T111f5b3).</summary>
    internal interface ISettingsActions
    {
        /// <summary>Маска способов из включателей настройки (S156, T156): пять полей настройки,
        /// окно — единственный писатель маски контроллеру.</summary>
        ConfirmMethods MethodsMask();
    }

    /// <summary>Фича «настройки игры»: экран «Настройки» и применение настройки (T111f5b).
    /// Устройства — журнал, курсор жестов, голос, вход, приёмники удержания проверки сцены
    /// и быстрой проверки сцены, счётчик позы остановки, листалка краёв — читаются в момент
    /// вызова через ISettingsHost (правка после влива: фича создаётся в конструкторе окна
    /// раньше, чем окно создаёт устройства); состояние настройки живёт в окне и читается
    /// и пишется через ISettingsHost. Поведение не менялось: методы перенесены слово в слово.</summary>
    internal sealed class SettingsFeature : ISettingsActions
    {
        private readonly ISettingsHost host;
        private readonly ISettingsView preGame; // поверхность показа; имя прежнее — тела методов не менялись

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение в момент
        // вызова через поверхность, имена сохранены — перенесённые тела не менялись
        private TuningSettings tuning { get => host.Tuning; set => host.Tuning = value; }
        private string tuningPath => host.TuningPath;
        private UiMode uiMode => host.UiMode;
        private RitualTracker ritual { get => host.Ritual; set => host.Ritual = value; }
        private RitualTracker[] duoRitual => host.DuoRitual;
        private RitualLeader ritualLeader { get => host.RitualLeader; set => host.RitualLeader = value; }
        private double normalMaxWidth => host.NormalMaxWidth;
        private double normalMaxHeight => host.NormalMaxHeight;
        private Brush RingIdle => host.RingIdle;
        private Brush Text => host.Text;
        private Grid playAreaHost => host.PlayAreaHost;
        private Grid playArea => host.PlayArea;
        private SessionJournal? journal => host.Journal;                // устройство: назначается окном, может остаться null
        private GestureController gestures => host.Gestures;            // устройство: владелец курсора, ссылка постоянная
        private VoiceController voice => host.Voice;                    // устройство: владелец голосового управления
        private InputOptions inputOptions => host.InputOptions;         // устройство: включатели источников команд на сеанс
        private SceneSetupShowAccept sceneSetupAccept => host.SceneSetupAccept; // приёмник удержания проверки сцены (T110ae2)
        private SceneSetupShowAccept sceneCheckAccept => host.SceneCheckAccept; // приёмник удержания быстрой проверки сцены (T110ae2)
        private StopPoseParams stopPoseParams => host.StopPoseParams;   // общие параметры счётчика позы остановки
        private EdgePager edgePager => host.EdgePager;                  // листалка краёв: удержание из настройки
        private double MaxWidth { set => host.MaxWidth = value; }
        private double MaxHeight { set => host.MaxHeight = value; }
        private System.Windows.WindowStyle WindowStyle { set => host.WindowStyle = value; }
        private System.Windows.ResizeMode ResizeMode { set => host.ResizeMode = value; }
        private System.Windows.WindowState WindowState { set => host.WindowState = value; }

        // статические поля зависимостей WPF: в окне они виделись по наследованию от Control,
        // в фиче — свойства с теми же именами над теми же полями, тела методов не менялись
        private DependencyProperty BackgroundProperty => Control.BackgroundProperty;
        private DependencyProperty ForegroundProperty => Control.ForegroundProperty;
        private DependencyProperty BorderBrushProperty => Control.BorderBrushProperty;
        private DependencyProperty BorderThicknessProperty => Control.BorderThicknessProperty;
        private DependencyProperty FocusVisualStyleProperty => FrameworkElement.FocusVisualStyleProperty;
        private DependencyProperty IsMouseOverProperty => UIElement.IsMouseOverProperty;
        private DependencyProperty OpacityProperty => UIElement.OpacityProperty;
        private DependencyProperty IsEnabledProperty => UIElement.IsEnabledProperty;
        private DependencyProperty TemplateProperty => Control.TemplateProperty;
        private void SetStatus(string text) => Card.SetStatus(text);

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): метод
        // остаётся internal, член поверхности ведёт к нему. ---
        ConfirmMethods ISettingsActions.MethodsMask() => MethodsMask();

        private readonly Func<IRecordCardActions> cardFactory; // лениво: настройка зовёт карточку записи в ответ (правило 9, T111f5b3-2)

        /// <summary>Фича карточки записи: resolving в момент вызова, не в конструкторе
        /// (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();

        /// <summary>Конструктор фичи запоминает только host, вид и отложенную поверхность карточки
        /// записи (Func&lt;IRecordCardActions&gt;); устройства окно отдаёт
        /// в момент вызова через ISettingsHost (правка после влива: члены окна, создаваемые
        /// позже первого обращения к фиче, в конструкторе запоминать нельзя).</summary>
        public SettingsFeature(ISettingsHost host, ISettingsView preGame, Func<IRecordCardActions> card)
        {
            this.host = host;
            this.preGame = preGame;
            this.cardFactory = card;
        }


        internal static Brush Frozen(Brush brush)
        {
            brush.Freeze();
            return brush;
        }

        /// <summary>Размеры игровой площади в окне (T109lf): считает PreGameChrome.PlayArea.
        /// Окно не уже 1,65 к 1 — площадь равна окну; окно уже — площадь ниже и по центру
        /// по вертикали, сверху и снизу полосы цвета фона окна (фон окна и так заливает).</summary>
        internal void ApplyPlayArea()
        {
            var (width, height, top) = PlayArea.Layout(playAreaHost.ActualWidth, playAreaHost.ActualHeight);
            playArea.Width = width;
            playArea.Height = height;
            playArea.Margin = new Thickness(0, top, 0, 0);
        }

        /// <summary>
        /// Полный экран (specs/player/trial-fullscreen.md, контракт): при истине окно без стиля,
        /// без изменения размера, развёрнутое на максимум — закрывает экран целиком; при лжи —
        /// обычное окно: рамка и заголовок, прежние MaxWidth и MaxHeight из конструктора (S2).
        /// </summary>
        internal void ApplyFullScreen(bool on)
        {
            if (on)
            {
                MaxWidth = double.PositiveInfinity;
                MaxHeight = double.PositiveInfinity;
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                WindowState = WindowState.Maximized;
            }
            else
            {
                MaxWidth = normalMaxWidth;
                MaxHeight = normalMaxHeight;
                WindowStyle = WindowStyle.SingleBorderWindow;
                ResizeMode = ResizeMode.CanResize;
                WindowState = WindowState.Normal;
            }
        }

        /// <summary>
        /// Тёмный стиль кнопки (S23, аудит 2026-11-23): фон RingIdle и светлая подпись всегда;
        /// наведение и нажатие — светлая полупрозрачная вуаль поверх (hover Opacity 0.12,
        /// pressed 0.24), цвет фона и подпись триггеры не меняют — текст читаем под курсором.
        /// Отключённая кнопка тускнеет (bg Opacity 0.4). Шаблон построен кодом (FrameworkElementFactory),
        /// регистрируется как умолчание окна: Resources.Add(typeof(Button), ...).
        /// </summary>
        internal Style CreateDarkButtonStyle()
        {
            var style = new Style(typeof(Button));
            style.Setters.Add(new Setter(BackgroundProperty, RingIdle));
            style.Setters.Add(new Setter(ForegroundProperty, Text));
            style.Setters.Add(new Setter(BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0x3a, 0x3d, 0x47))));
            style.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(FocusVisualStyleProperty, null));

            var grid = new FrameworkElementFactory(typeof(Grid));

            var bg = new FrameworkElementFactory(typeof(Border), "bg");
            bg.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            bg.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            bg.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            bg.SetValue(Border.CornerRadiusProperty, new CornerRadius(3));
            grid.AppendChild(bg);

            var hover = new FrameworkElementFactory(typeof(Border), "hover");
            hover.SetValue(Border.BackgroundProperty, Brushes.White);
            hover.SetValue(Border.OpacityProperty, 0.0);
            hover.SetValue(Border.CornerRadiusProperty, new CornerRadius(3));
            hover.SetValue(Border.IsHitTestVisibleProperty, false);
            grid.AppendChild(hover);

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            grid.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = grid };

            // S23: сеттеры с TargetName допустимы только в Template.Triggers, не в Style.Triggers
            var over = new Trigger { Property = IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(OpacityProperty, 0.12, "hover"));
            template.Triggers.Add(over);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(OpacityProperty, 0.24, "hover"));
            template.Triggers.Add(pressed);

            var disabled = new Trigger { Property = IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(OpacityProperty, 0.4, "bg"));
            template.Triggers.Add(disabled);

            style.Setters.Add(new Setter(TemplateProperty, template));

            return style;
        }

        /// <summary>
        /// Тёмный стиль ComboBox (E32, 2026-11-23): полный шаблон по образцу Aero2 —
        /// стилизация одними свойствами не перекрашивает popup, шаблон Aero2 красит его
        /// системными кистями. XAML строится в коде (XamlReader.Parse, XAML-файлов в
        /// проекте нет). Части с x:Name обязательны — их ищет код ComboBox: templateRoot,
        /// toggleButton, contentPresenter, PART_Popup, dropDownBorder. Бокс #FF2A2C34,
        /// рамка #FF3A3D47; при наведении и открытом списке рамка #FF5FB3F8, фон не меняется;
        /// отключённый бокс Opacity 0.5. Список: dropDownBorder #FF1B1C22, радиус 4,
        /// отступ сверху 2. Регистрируется как умолчание окна: Resources.Add(typeof(ComboBox), ...).
        /// </summary>
        internal static Style CreateDarkComboBoxStyle()
        {
            const string xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='ComboBox'>
  <Setter Property='Background' Value='#FF2A2C34' />
  <Setter Property='Foreground' Value='#FFE6E6EA' />
  <Setter Property='BorderBrush' Value='#FF3A3D47' />
  <Setter Property='BorderThickness' Value='1' />
  <Setter Property='Padding' Value='8,2,4,2' />
  <Setter Property='SnapsToDevicePixels' Value='True' />
  <Setter Property='Template'>
    <Setter.Value>
      <ControlTemplate TargetType='ComboBox'>
        <Grid x:Name='templateRoot' SnapsToDevicePixels='True'>
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width='*' />
            <ColumnDefinition Width='32' />
          </Grid.ColumnDefinitions>
          <ToggleButton x:Name='toggleButton' Grid.ColumnSpan='2'
                        Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}'
                        BorderThickness='{TemplateBinding BorderThickness}'
                        Focusable='False' ClickMode='Press'
                        IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>
            <ToggleButton.Template>
              <ControlTemplate TargetType='ToggleButton'>
                <Border x:Name='border' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}'
                        BorderThickness='{TemplateBinding BorderThickness}'
                        CornerRadius='3' SnapsToDevicePixels='True'>
                  <Path Data='M 0 0 L 4 4 L 8 0 Z' Fill='{TemplateBinding Foreground}'
                        HorizontalAlignment='Right' VerticalAlignment='Center'
                        Margin='0,0,10,0' IsHitTestVisible='False' />
                </Border>
                <ControlTemplate.Triggers>
                  <Trigger Property='IsMouseOver' Value='True'>
                    <Setter TargetName='border' Property='BorderBrush' Value='#FF5FB3F8' />
                  </Trigger>
                  <Trigger Property='IsChecked' Value='True'>
                    <Setter TargetName='border' Property='BorderBrush' Value='#FF5FB3F8' />
                  </Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </ToggleButton.Template>
          </ToggleButton>
          <ContentPresenter x:Name='contentPresenter' Grid.Column='0'
                            Content='{TemplateBinding SelectionBoxItem}'
                            ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'
                            ContentTemplateSelector='{TemplateBinding ItemTemplateSelector}'
                            ContentStringFormat='{TemplateBinding SelectionBoxItemStringFormat}'
                            Margin='{TemplateBinding Padding}'
                            HorizontalAlignment='Left' VerticalAlignment='Center'
                            IsHitTestVisible='False' />
          <Popup x:Name='PART_Popup' AllowsTransparency='True' Focusable='False'
                 IsOpen='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'
                 Placement='Bottom' PopupAnimation='Fade'>
            <Border x:Name='dropDownBorder' Background='#FF1B1C22' BorderBrush='#FF3A3D47'
                    BorderThickness='1' CornerRadius='4' Margin='0,2,0,0'
                    MaxHeight='{TemplateBinding MaxDropDownHeight}'
                    MinWidth='{Binding ActualWidth, ElementName=templateRoot}'
                    SnapsToDevicePixels='True'>
              <ScrollViewer Margin='2' VerticalScrollBarVisibility='Auto'
                            HorizontalScrollBarVisibility='Auto' SnapsToDevicePixels='True'>
                <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Contained' />
              </ScrollViewer>
            </Border>
          </Popup>
        </Grid>
        <ControlTemplate.Triggers>
          <Trigger Property='IsEnabled' Value='False'>
            <Setter Property='Opacity' Value='0.5' />
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";
            return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
        }

        /// <summary>
        /// Тёмный стиль ComboBoxItem (E32, 2026-11-23): пункты выпадающего списка — фон
        /// #FF1B1C22, текст #FFE6E6EA; наведение #FF2F323C, выбран — #FF42A5F5 с тёмным
        /// текстом #FF101114, отключённый — Opacity 0.5. Шаблон: Border (Background и
        /// BorderBrush от шаблона) + ContentPresenter с отступом 10,6. Вторая XAML-строка,
        /// регистрируется как умолчание окна: Resources.Add(typeof(ComboBoxItem), ...).
        /// </summary>
        internal static Style CreateDarkComboBoxItemStyle()
        {
            const string xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='ComboBoxItem'>
  <Setter Property='Background' Value='#FF1B1C22' />
  <Setter Property='Foreground' Value='#FFE6E6EA' />
  <Setter Property='SnapsToDevicePixels' Value='True' />
  <Setter Property='Template'>
    <Setter.Value>
      <ControlTemplate TargetType='ComboBoxItem'>
        <Border x:Name='bd' Background='{TemplateBinding Background}'
                BorderBrush='{TemplateBinding BorderBrush}' SnapsToDevicePixels='True'>
          <ContentPresenter Margin='10,6' HorizontalAlignment='Left' VerticalAlignment='Center' />
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property='IsMouseOver' Value='True'>
            <Setter TargetName='bd' Property='Background' Value='#FF2F323C' />
          </Trigger>
          <Trigger Property='IsSelected' Value='True'>
            <Setter TargetName='bd' Property='Background' Value='#FF42A5F5' />
            <Setter Property='Foreground' Value='#FF101114' />
          </Trigger>
          <Trigger Property='IsEnabled' Value='False'>
            <Setter Property='Opacity' Value='0.5' />
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";
            return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
        }

        /// <summary>Применение настройки удержания и включателей способов (specs/player/
        /// trial-settings.md, S3, T110ae2; specs/player/trial-gesture-menu-confirmation.md, S156,
        /// T156): значение действует сразу — потребители читают его на каждом шаге; накопленные
        /// секунды приёмников показа сохраняются. Трекеры ритуала и наставник пересоздаются с
        /// новым удержанием: экран настроек открывается только из главного меню, ритуал в это
        /// время не идёт. Маска способов и выключатель голоса раздаются сразу; значение пишется
        /// в файл настройки; неудача записи — сообщение в строке состояния, игру не ломает
        /// (как SaveAppearance).</summary>
        internal void ApplyTuning(TuningSettings next)
        {
            var changed = Math.Abs(next.HoldSec - tuning.HoldSec) > 1e-9;
            tuning = next;
            gestures.HoldSec = tuning.HoldSec; // удержание курсора — из настройки (S154, T154a)
            gestures.Methods = MethodsMask(); // маска способов — из настройки, действует сразу (S156, T156)
            voice.VoiceAllowed = tuning.Voice; // выключатель голоса (S156, T156): выключен — управление отключено целиком
            inputOptions.Microphone = tuning.Voice && voice.Enabled; // источник голоса молчит при выключенном в настройках (S156)
            sceneSetupAccept.NeedHoldSec = tuning.HoldSec;
            sceneCheckAccept.NeedHoldSec = tuning.HoldSec;
            stopPoseParams.HoldSec = tuning.HoldSec;
            edgePager.HoldSec = tuning.HoldSec;
            if (changed)
            {
                journal?.Note("event", "настройка: удержание " + tuning.HoldSec.ToString("0.0", CultureInfo.InvariantCulture)
                    + " с"); // смена удержания (T110ad2; причина — клик кнопки, он пишется общим обработчиком)
                ritual = new RitualTracker(tuning.HoldSec);
                for (var i = 0; i < duoRitual.Length; i++)
                {
                    duoRitual[i] = new RitualTracker(tuning.HoldSec);
                }
            }

            ritualLeader = new RitualLeader(tuning.HoldSec);
            preGame.SetConfirmMethods(gestures.Methods); // подсказки собираются по включённым способам (S156, T156)
            preGame.SetTuning(tuning);
            preGame.SetTutorialHoldText("Держите " + TuningSettings.HoldWords(tuning.HoldSec)); // счёт обучения из настройки (S1, T110ae4)
            try
            {
                TuningStore.Save(tuningPath, tuning);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                SetStatus(uiMode == UiMode.Game
                    ? "Настройку удержания сохранить не удалось."
                    : "Настройку удержания сохранить не удалось: " + tuningPath + " (" + e.Message + ")");
            }
        }
        /// <summary>Маска способов подтверждения из настройки (S156, T156): пять полей настройки,
        /// окно — единственный писатель маски контроллеру.</summary>
        internal ConfirmMethods MethodsMask()
        {
            return new ConfirmMethods
            {
                Nod = tuning.Nod,
                Shake = tuning.Shake,
                SideArm = tuning.SideArm,
                Foot = tuning.Foot,
                CursorHold = tuning.CursorHold
            };
        }
        /// <summary>Нажатие включателя способа на экране настроек (S156, T156): действует сразу
        /// и сохраняется, как время удержания. Если после переключения не остаётся ни одного
        /// способа сказать «да» (TuningSettings.HasConfirmMethod), настройки не меняются и не
        /// сохраняются — на экране настроек вместо сообщения о сохранении показывается ошибка
        /// контракта, до следующего успешного нажатия.</summary>
        internal void ApplyMethodToggle(PreGameChrome.SettingsMethod method, bool value)
        {
            var next = method switch
            {
                PreGameChrome.SettingsMethod.Nod => new TuningSettings(tuning.HoldSec, nod: value, shake: tuning.Shake, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                PreGameChrome.SettingsMethod.Shake => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: value, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                PreGameChrome.SettingsMethod.SideArm => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: value, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                PreGameChrome.SettingsMethod.Foot => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: tuning.SideArm, foot: value, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                PreGameChrome.SettingsMethod.CursorHold => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: value, voice: tuning.Voice),
                PreGameChrome.SettingsMethod.Voice => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: value),
                _ => tuning
            };

            if (!next.HasConfirmMethod)
            {
                preGame.ShowSettingsError(PreGameChrome.SettingsConfirmMethodsError); // нельзя выключить всё (S156, T156)
                return;
            }

            ApplyTuning(next);
        }
    }
}
