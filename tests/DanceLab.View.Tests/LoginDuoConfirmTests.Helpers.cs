using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LoginDuoConfirmTests
    {
        /// <summary>Текст содержимого кнопки: TextBlock подписи или строка.</summary>
        private static string ContentText(Button button)
        {
            return button.Content switch
            {
                TextBlock label => label.Text,
                string text => text,
                _ => string.Empty,
            };
        }

        private static IEnumerable<DependencyObject> Descendants(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                yield return child;
                foreach (var nested in Descendants(child))
                {
                    yield return nested;
                }
            }
        }
    }
}
