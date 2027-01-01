// Features/SettingsStyles.cs — тёмные стили WPF окна: кнопка (S23), ComboBox и ComboBoxItem
// (E32), заморозка кистей. Вынесено из Features/SettingsFeature.cs слово в слово
// (T111f8sl8, правило о размерах файлов): стили — изолированная часть логики без состояния,
// от окна и фичи не зависят; кисти кнопки подаются параметрами (раньше фича читала их из
// окна через ISettingsHost). Обёртки SettingsFeature остались над ComboBox-стилями;
// тёмный стиль кнопки с T112s-c6g собирает окно тем же статическим способом, поведение
// не менялось.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>Тёмные стили окна (S23, E32): тёмная кнопка и полные шаблоны ComboBox
    /// и ComboBoxItem, окно регистрирует их как умолчания (Resources.Add(typeof(Button), ...)).
    /// Перенесено из SettingsFeature слово в слово (T111f8sl8).</summary>
    internal static class SettingsStyles
    {
        internal static Brush Frozen(Brush brush)
        {
            brush.Freeze();
            return brush;
        }

        /// <summary>
        /// Тёмный стиль кнопки (S23, аудит 2026-11-23): фон ringIdle и светлая подпись text всегда;
        /// наведение и нажатие — светлая полупрозрачная вуаль поверх (hover Opacity 0.12,
        /// pressed 0.24), цвет фона и подпись триггеры не меняют — текст читаем под курсором.
        /// Отключённая кнопка тускнеет (bg Opacity 0.4). Шаблон построен кодом (FrameworkElementFactory),
        /// регистрируется как умолчание окна: Resources.Add(typeof(Button), ...). Кисти подаются
        /// параметрами: раньше фича читала их из окна через ISettingsHost (T111f8sl8).
        /// </summary>
        internal static Style CreateDarkButtonStyle(Brush ringIdle, Brush text)
        {
            var style = new Style(typeof(Button));
            style.Setters.Add(new Setter(Control.BackgroundProperty, ringIdle));
            style.Setters.Add(new Setter(Control.ForegroundProperty, text));
            style.Setters.Add(new Setter(Control.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0x3a, 0x3d, 0x47))));
            style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(FrameworkElement.FocusVisualStyleProperty, null));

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
            var over = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(UIElement.OpacityProperty, 0.12, "hover"));
            template.Triggers.Add(over);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(UIElement.OpacityProperty, 0.24, "hover"));
            template.Triggers.Add(pressed);

            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4, "bg"));
            template.Triggers.Add(disabled);

            style.Setters.Add(new Setter(Control.TemplateProperty, template));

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
    }
}
