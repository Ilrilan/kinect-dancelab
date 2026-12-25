// SceneCheckViewRects.cs — прямоугольник макета быстрой проверки в координатах корня
// (T109t4; T111f8sl31). Вынесено из PreGameChrome.SceneCheck.cs: тело SceneCheckViewRect,
// поведение прежнее; элементы передаются параметрами.

using System;
using System.Windows;

namespace DanceLab.Player
{
    /// <summary>
    /// Прямоугольник макета быстрой проверки в координатах корня окна (S114, T109t4):
    /// TransformToAncestor с уходом от исключения, когда макет ещё не в визуальном дереве.
    /// T111f8sl31: вынесено из PreGameChrome.SceneCheck.cs без изменения поведения.
    /// </summary>
    internal static class SceneCheckViewRects
    {
        /// <summary>Прямоугольник макета проверки в координатах корня: доли точек проверки
        /// и цели окна меряются от него; макет ещё не в дереве или не размечен — Rect.Empty.</summary>
        public static Rect Of(FrameworkElement view, FrameworkElement root)
        {
            try
            {
                return view.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, view.ActualWidth, view.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty; // макет ещё не в дереве или не размечен
            }
        }
    }
}
