// ElementMover.cs — перенос элемента в новую панель. Вынесено из PreGameChrome.MoveTo
// (T111f8sl27, specs/player/architecture.md): код перенесён слово в слово, только
// вызов сменил закрытую часть класса на открытую поверхность типа.

using System;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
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

        /// <summary>Ставит элемент в конец целевой панели (T112z-e3-b-b): чужой — обычный
        /// перенос Move, «свой» переукладывает снятием и добавлением — порядок детей StackPanel
        /// иначе не меняется, Move «своего» не двигает. Порядок «результат над инструкцией»
        /// (ux-scene, замечание 1, T112z-e3-b) держит он: инструкция возвращается в конец
        /// колонки текстов даже когда уже стоит в ней.</summary>
        internal static void MoveToEnd(FrameworkElement element, Panel target)
        {
            if (!ReferenceEquals(element.Parent, target))
            {
                Move(element, target);
                return;
            }

            target.Children.Remove(element);
            target.Children.Add(element);
        }
    }
}
