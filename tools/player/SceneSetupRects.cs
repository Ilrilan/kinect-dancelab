// SceneSetupRects.cs — прямоугольники элементов полной настройки сцены в координатах корня
// (T109t4; T111f8sl7). Вынесено из PreGameChrome.SceneSetup.cs: общее тело проверок
// SceneSetupMockRect и SceneSetupTextRect, поведение прежнее.

using System;
using System.Windows;

namespace DanceLab.Player
{
    /// <summary>
    /// Прямоугольник элемента полной настройки сцены в координатах корня окна (T109t4):
    /// TransformToAncestor с уходом от исключения, когда элемент ещё не в визуальном дереве.
    /// T111f8sl7: вынесено из PreGameChrome.SceneSetup.cs без изменения поведения.
    /// </summary>
    internal static class SceneSetupRects
    {
        /// <summary>Прямоугольник элемента в координатах корня (T109t4) — для проверок
        /// раскладки и снимков; элемент ещё не размечен или вне дерева — Rect.Empty.</summary>
        public static Rect Of(FrameworkElement element, FrameworkElement root)
        {
            try
            {
                return element.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, element.ActualWidth, element.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty;
            }
        }
    }
}
