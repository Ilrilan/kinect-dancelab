// Кнопки-цели жестов экранов до трека: фабрики кнопок, подсветка выбранной цели,
// отвязка элемента от прежнего хозяина. Вынесены из PreGameChrome.cs, задача T111f8e,
// правило о размерах файлов (specs/player/architecture.md, «Размеры и размещение»).

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    internal static class TargetButtons
    {
        /// <summary>Отвязывает элемент от любого прежнего хозяина (правило перевоза, дефект
        /// T110y2): панель — Children.Remove, Border — Child = null, ContentControl —
        /// Content = null; иначе повторное добавление бросает «элемент уже является
        /// логическим дочерним» (так делает BuildEditorContent, T110y2f).</summary>
        internal static void DetachFromParent(FrameworkElement element)
        {
            switch (element.Parent)
            {
                case Panel panel:
                    panel.Children.Remove(element);
                    break;
                case Border border:
                    border.Child = null;
                    break;
                case ContentControl contentControl:
                    contentControl.Content = null;
                    break;
            }
        }

        /// <summary>Запасные слоты ряда до первой разметки окна (T110y2): пять кнопок шириной
        /// 0,25 H подряд; раскладку ведёт UpdateContentRowGeometry.</summary>
        internal static IReadOnlyList<Zone> RepeatSlot(double width)
        {
            var slots = new List<Zone>();
            for (var i = 0; i < 5; i++)
            {
                slots.Add(new Zone(i * width, 0, width, 0));
            }

            return slots;
        }

        /// <summary>Кнопка полосы (T110y1, «Считалка»): тот же вид, что у MakeTargetButton (цвета,
        /// рамка, две строки текста), шрифт 0,028 H; высоту и ширину задаёт слот. Статическая:
        /// те же кнопки строит меню паузы (GameChrome).</summary>
        internal static Button MakeBandButton(string text, double width, double height, FrameworkElement? view = null)
        {
            var button = MakeTemplatedButton(10.0, new Thickness(6), true);
            button.Width = width;
            button.Height = height;
            button.HorizontalAlignment = HorizontalAlignment.Left;
            button.VerticalAlignment = VerticalAlignment.Top;
            if (view != null)
            {
                button.Content = view; // своё содержимое (положения «Ракурса», S146)
                return button;
            }

            // шрифт 0,028 H: H восстанавливается из высоты кнопки (BandHeightFrac)
            var font = 0.028 * (height / StripMath.BandHeightFrac);
            var label = GameStyle.MakeText(text, font, GameStyle.Solid(GameStyle.TextColor));
            label.TextWrapping = TextWrapping.Wrap;
            label.TextAlignment = TextAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            button.Content = label;
            return button;
        }

        /// <summary>Цель жеста («Считалка», контракт): кнопка во всю ячейку, шрифт 22, текст
        /// в две строки. Статический с T109le: те же кнопки строит экран положений на паузе
        /// (GameChrome); в рамке с полосой геометрию ведёт UpdateBandButtonsGeometry.</summary>
        internal static Button MakeTargetButton(string text)
        {
            var button = MakeTemplatedButton(10.0, new Thickness(6), true);
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.VerticalAlignment = VerticalAlignment.Stretch;
            var label = GameStyle.MakeText(text, 22, GameStyle.Solid(GameStyle.TextColor));
            label.TextWrapping = TextWrapping.Wrap;
            label.TextAlignment = TextAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            button.Content = label;
            return button;
        }

        /// <summary>Подсветка выбранной цели: фон акцента и тёмный текст, как у прежних кнопок стиля.
        /// Открыта для T109le: подсветку на экране положений паузы ведёт тот же метод.</summary>
        internal static void MarkTargetSelected(Button button, bool selected)
        {
            button.Background = GameStyle.Solid(selected ? GameStyle.AccentColor : GameStyle.ButtonColor);
            button.BorderBrush = GameStyle.Solid(GameStyle.PanelBorder);
            if (button.Content is TextBlock label)
            {
                label.Foreground = GameStyle.Solid(selected ? GameStyle.AccentTextColor : GameStyle.TextColor);
            }
        }

        /// <summary>Кнопка-плашка шапки: радиус 22, отступ текста 14 по бокам и 4 по вертикали
        /// (T109lm: отступ 14 со всех сторон делал содержимое 20-26 выше плашки 0,05 H, текст
        /// обрезался; с отступом 4 текст 15 и круг 26 помещаются в 0,05 H); фон и рамка задаются
        /// на кнопке (S70, T68).</summary>
        internal static Button MakePlateButton()
        {
            var button = MakeTemplatedButton(22.0, new Thickness(14, 4, 14, 4), true);
            FlowDecl.SetHeaderPlate(button, true); // зона полосы шапки «Считалки» в HaloLayout.Build (T112z-e4-a)
            return button;
        }

        /// <summary>
        /// Кнопка с шаблоном из Border с TemplateBinding фона и рамки; триггеры наведения
        /// и нажатия меняют фон «border», как в GameStyle (S70, T68). withHover false — триггеров нет.
        /// </summary>
        internal static Button MakeTemplatedButton(double radius, Thickness padding, bool withHover)
        {
            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            border.SetValue(Border.PaddingProperty, padding);

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };
            if (withHover)
            {
                var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
                hover.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonHover), "border"));
                template.Triggers.Add(hover);

                var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
                pressed.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonPressed), "border"));
                template.Triggers.Add(pressed);
            }

            return new Button
            {
                Cursor = Cursors.Hand,
                Template = template,
            };
        }
    }
}
