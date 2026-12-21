// Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/trial.md).
// Вынесен из GameChrome.cs, задача T111f8d,
// правило о размерах файлов (specs/player/trial-architecture.md, «Размеры и размещение»).

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PlayerTrial
{
    /// <summary>Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/trial.md).</summary>
    internal static class GameStyle
    {
        /// <summary>Радиус скругления панелей.</summary>
        public const double Radius = 14.0;

        internal static readonly Color StageCenter = Color.FromRgb(0x1B, 0x1E, 0x28);
        internal static readonly Color StageEdge = Color.FromRgb(0x0B, 0x0C, 0x10);
        internal static readonly Color PanelColor = Color.FromArgb(0xE6, 0x16, 0x18, 0x1F);
        internal static readonly Color PanelBorder = Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF);
        internal static readonly Color TextColor = Color.FromRgb(0xF2, 0xF3, 0xF5);
        internal static readonly Color DimColor = Color.FromRgb(0x9A, 0xA0, 0xAA);
        internal static readonly Color AccentColor = Color.FromRgb(0x7F, 0xD3, 0xFF);
        internal static readonly Color AccentTextColor = Color.FromRgb(0x0B, 0x0C, 0x10);
        internal static readonly Color ScoreColor = Color.FromRgb(0xFF, 0xC2, 0x4A);
        internal static readonly Color TrackColor = Color.FromRgb(0x2A, 0x2C, 0x34);
        internal static readonly Color ButtonColor = Color.FromArgb(0xE6, 0x2A, 0x2C, 0x34);
        internal static readonly Color ButtonHover = Color.FromRgb(0x3A, 0x3D, 0x47);
        internal static readonly Color ButtonPressed = Color.FromRgb(0x4A, 0x4D, 0x57);
        internal static readonly Color AccentHover = Color.FromRgb(0xA5, 0xE1, 0xFF);
        internal static readonly Color AccentPressed = Color.FromRgb(0x5F, 0xB8, 0xE6);

        /// <summary>Замороженная одноцветная кисть (как в GhostCanvas).</summary>
        internal static SolidColorBrush Solid(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        /// <summary>Фон сцены: радиальный градиент от #1B1E28 (центр 0.5, 0.42) к #0B0C10.</summary>
        public static Brush StageBrush()
        {
            var brush = new RadialGradientBrush(StageCenter, StageEdge)
            {
                Center = new Point(0.5, 0.42),
                GradientOrigin = new Point(0.5, 0.42),
                RadiusX = 1.0,
                RadiusY = 1.0,
            };
            brush.Freeze();
            return brush;
        }

        /// <summary>Полупрозрачная скруглённая панель с рамкой 1px #40FFFFFF.</summary>
        public static Border MakePlate()
        {
            return new Border
            {
                Background = Solid(PanelColor),
                BorderBrush = Solid(PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(Radius),
            };
        }

        /// <summary>Текст заданного размера и цвета.</summary>
        public static TextBlock MakeText(string text, double size, Brush brush, bool semiBold = false)
        {
            var block = new TextBlock
            {
                Text = text,
                FontSize = size,
                Foreground = brush,
            };
            if (semiBold)
            {
                block.FontWeight = FontWeights.SemiBold;
            }

            return block;
        }

        /// <summary>Круглая кнопка с глифом; TextBlock глифа лежит в Tag, чтобы менять текст снаружи.</summary>
        public static Button MakeRoundButton(string glyph, double size = 48.0)
        {
            var glyphText = new TextBlock
            {
                Text = glyph,
                FontSize = size * 0.42,
                Foreground = Solid(TextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(size / 2.0));
            border.SetValue(Border.BackgroundProperty, Solid(ButtonColor));
            border.SetValue(Border.BorderBrushProperty, Solid(PanelBorder));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonHover), "border"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, Solid(AccentColor), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonPressed), "border"));
            template.Triggers.Add(pressed);

            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
            template.Triggers.Add(disabled);

            return new Button
            {
                Width = size,
                Height = size,
                Content = glyphText,
                Tag = glyphText,
                Cursor = Cursors.Hand,
                Template = template,
            };
        }

        /// <summary>Главная кнопка «Старт»: высота 44, радиус 22, фон акцента.</summary>
        public static Button MakePrimaryButton(string text, double width)
        {
            var labelText = new TextBlock
            {
                Text = text,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = Solid(AccentTextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(22.0));
            border.SetValue(Border.BackgroundProperty, Solid(AccentColor));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Solid(AccentHover), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Solid(AccentPressed), "border"));
            template.Triggers.Add(pressed);

            // выключенная кнопка прозрачна, как круглые: «Выбрать» у текущего профиля, «Сохранить» при пустом имени
            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
            template.Triggers.Add(disabled);

            return new Button
            {
                Width = width,
                Height = 44,
                Content = labelText,
                Cursor = Cursors.Hand,
                Template = template,
            };
        }

        /// <summary>Вторичная кнопка (например, «К трекам»): высота 44, радиус 22, фон ButtonColor.</summary>
        public static Button MakeSecondaryButton(string text, double width)
        {
            var labelText = new TextBlock
            {
                Text = text,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = Solid(TextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(22.0));
            border.SetValue(Border.BackgroundProperty, Solid(ButtonColor));
            border.SetValue(Border.BorderBrushProperty, Solid(PanelBorder));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonHover), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Solid(ButtonPressed), "border"));
            template.Triggers.Add(pressed);

            // выключенная кнопка прозрачна (например, «Перезаписать мерки» без сенсора)
            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
            template.Triggers.Add(disabled);

            return new Button
            {
                Width = width,
                Height = 44,
                Content = labelText,
                Cursor = Cursors.Hand,
                Template = template,
            };
        }

        /// <summary>Сегментная кнопка скорости: 44 на 32, радиус 6; фон задаёт SetSegmentSelected.</summary>
        public static Button MakeSegmentButton(string text)
        {
            var labelText = new TextBlock
            {
                Text = text,
                FontSize = 13,
            };

            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(6.0));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Border.BackgroundProperty));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            return new Button
            {
                Width = 44,
                Height = 32,
                Content = labelText,
                Cursor = Cursors.Hand,
                Template = new ControlTemplate(typeof(Button)) { VisualTree = border },
            };
        }

        /// <summary>Отметить сегмент выбранным (фон акцента, текст тёмный) или снять выделение.</summary>
        public static void SetSegmentSelected(Button button, bool selected)
        {
            button.Background = Solid(selected ? AccentColor : TrackColor);
            if (button.Content is TextBlock label)
            {
                label.Foreground = Solid(selected ? AccentTextColor : TextColor);
            }
        }
    }
}
