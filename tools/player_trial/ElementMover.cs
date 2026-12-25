// ElementMover.cs — перенос элемента в новую панель. Вынесено из PreGameChrome.MoveTo
// (T111f8sl27, specs/player/trial-architecture.md): код перенесён слово в слово, только
// вызов сменил закрытую часть класса на открытую поверхность типа.

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Перенос элемента в новую панель (S112, T110s2): WPF не переносит сам — Add на занятого
    /// родителя бросает исключение; элемент уже там — ничего не делает (T111f8sl27).
    /// </summary>
    internal static class ElementMover
    {
        /// <summary>Переносит элемент в целевую панель; у занятого родителя элемент снимается.</summary>
        internal static void Move(FrameworkElement element, Panel target)
        {
            if (ReferenceEquals(element.Parent, target))
            {
                return;
            }

            (element.Parent as Panel)?.Children.Remove(element);
            target.Children.Add(element);
        }
    }
}
