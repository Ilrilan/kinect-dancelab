// Фабрики кнопок HUD: круглая с глифом, главная, вторичная, сегментная (таблица стиля
// в specs/player/player.md). Вынесен из GameStyle.cs, задача T111f8sd5, правило о размерах
// файлов (specs/player/architecture.md, «Размеры и размещение»); палитра и кисть — в GameStyle.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DanceLab.Player
{
    /// <summary>Фабрики кнопок HUD: круглая с глифом, главная «Старт», вторичная, сегментная
    /// скорости и выделение сегмента (таблица стиля в specs/player/player.md); палитра — в GameStyle.</summary>
    internal static class GameButtons
    {
        /// <summary>Круглая кнопка с глифом; TextBlock глифа лежит в Tag, чтобы менять текст снаружи.</summary>
        public static Button MakeRoundButton(string glyph, double size = 48.0)
        {
            var glyphText = new TextBlock
            {
                Text = glyph,
                FontSize = size * 0.42,
                Foreground = GameStyle.Solid(GameStyle.TextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(size / 2.0));
            border.SetValue(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonColor));
            border.SetValue(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.PanelBorder));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonHover), "border"));
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.AccentColor), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonPressed), "border"));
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
                Foreground = GameStyle.Solid(GameStyle.AccentTextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(22.0));
            border.SetValue(Border.BackgroundProperty, GameStyle.Solid(GameStyle.AccentColor));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.AccentHover), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.AccentPressed), "border"));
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
                Foreground = GameStyle.Solid(GameStyle.TextColor),
            };

            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(22.0));
            border.SetValue(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonColor));
            border.SetValue(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.PanelBorder));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };

            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonHover), "border"));
            template.Triggers.Add(hover);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonPressed), "border"));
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
            button.Background = GameStyle.Solid(selected ? GameStyle.AccentColor : GameStyle.TrackColor);
            if (button.Content is TextBlock label)
            {
                label.Foreground = GameStyle.Solid(selected ? GameStyle.AccentTextColor : GameStyle.TextColor);
            }
        }
    }
}
