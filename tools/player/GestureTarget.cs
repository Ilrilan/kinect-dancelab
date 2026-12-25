using System.Windows;

namespace DanceLab.Player
{
    /// <summary>Цель жеста: кнопка или элемент с прикреплённым действием; границы в координатах корня окна (S74).
    /// Вынесено из GestureController при дроблении файла (T111f8, задача T111f8sk3).</summary>
    internal readonly struct GestureTarget
    {
        public GestureTarget(FrameworkElement element, Rect bounds)
        {
            Element = element;
            Bounds = bounds;
        }

        public FrameworkElement Element { get; }

        public Rect Bounds { get; }
    }
}
