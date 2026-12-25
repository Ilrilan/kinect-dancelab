// Regression/ControlSearch.cs — поиск контролов и текстов в визуальном дереве
// (T111f8sd9, выделено из Regression/Drivers.cs): кнопка по содержимому, текстовое
// поле, счёт заголовков карточек «Связка N», карточка по заголовку. Окна не читает:
// работает по корню дерева, который передаёт вызывающий.
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace DanceLab.Player
{
    /// <summary>Поиск контролов и текстов в визуальном дереве (T76, T96, T109a, S146).</summary>
    internal static class ControlSearch
    {
        /// <summary>Первая кнопка под корнем с таким текстом (строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел — кнопки положений «Ракурса» двумя строками, S146,
        /// T109lm): регрессия и снимки жестов (T76).</summary>
        internal static Button? FindButtonByText(DependencyObject root, string text)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && ButtonContentText(button) == text)
                {
                    return button;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindButtonByText(child, text);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>Текст содержимого кнопки для поиска: строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел (двухстрочные подписи положений «Ракурса», S146,
        /// T109lm); прочее содержимое (панели без текста, составные карточки) — пустая строка.</summary>
        internal static string ButtonContentText(Button button)
        {
            return button.Content switch
            {
                string text => text,
                TextBlock block => block.Text,
                Panel panel => string.Join(" ", panel.Children.OfType<TextBlock>().Select(b => b.Text)),
                _ => string.Empty,
            };
        }

        /// <summary>Первое текстовое поле под корнем (поле имени редактора профиля, T109a).</summary>
        internal static TextBox? FindTextBox(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBox box)
                {
                    return box;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindTextBox(child);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>Заголовки карточек библиотеки «Связка N» под корнем: по числу карточек в сетке (T96).</summary>
        internal static int CountCardTitles(DependencyObject root)
        {
            var count = 0;
            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock block && block.Text.StartsWith("Связка ", StringComparison.Ordinal))
                {
                    count++;
                }

                if (child is Visual || child is Visual3D)
                {
                    count += CountCardTitles(child);
                }
            }

            return count;
        }

        /// <summary>Первый TextBlock с таким текстом под корнем — регрессия каталога (T96).</summary>
        internal static TextBlock? FindTextBlockByText(DependencyObject root, string text)
        {
            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock block && block.Text == text)
                {
                    return block;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindTextBlockByText(child, text);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>Карточка связки библиотеки по заголовку: рамка карточки — первый Border над заголовком (T96).</summary>
        internal static Border? FindCardByTitle(DependencyObject root, string title)
        {
            var titleBlock = FindTextBlockByText(root, title);
            var node = titleBlock == null ? null : VisualTreeHelper.GetParent(titleBlock);
            while (node != null && node is not Border)
            {
                node = VisualTreeHelper.GetParent(node);
            }

            return node as Border;
        }
    }
}
