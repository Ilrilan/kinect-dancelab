// Regression/CatalogUi.cs — помощники каталога (К16-cat1, нарезка водителей регрессий,
// specs/player/trial-architecture.md): Tr, OpenCard, IsSelected, FindButtonStartingWith.
// Тела из RunCatalogRegression перенесены слово в слово (раздел 5.3
// arch-facts-regression-drivers-split.md); их зовут обе половины сценария — просмотр
// каталога (CatalogBrowseRegression) и кольцо ракурсов с запуском танца (корень).

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace PlayerTrial
{
    /// <summary>Помощники чтения каталога: строка загрузки трека, клик по карточке
    /// библиотеки, подсветка выбранной вкладки, поиск кнопки по началу текста.</summary>
    internal sealed class CatalogUi
    {
        private readonly MainWindow window;

        public CatalogUi(MainWindow window)
        {
            this.window = window;
        }

        public string Tr() => window.TrackForChecks == null ? "null" : "загружен";

        // клик по карточке библиотеки по её реальному пути: рамка карточки ловит MouseLeftButtonDown (T96)
        public void OpenCard(Border? card)
        {
            card?.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
            {
                RoutedEvent = UIElement.MouseLeftButtonDownEvent,
            });
        }

        public bool IsSelected(Button? button) => button != null
            && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;

        // первая кнопка с текстом на таком начале: вкладка «Полные N» — число танцев своё
        // у каждого стиля, по точному тексту вкладку не найти (T101d)
        public Button? FindButtonStartingWith(DependencyObject root, string prefix)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button)
                {
                    var text = button.Content as string ?? (button.Content as TextBlock)?.Text;
                    if (text != null && text.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        return button;
                    }
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindButtonStartingWith(child, prefix);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }
    }
}
