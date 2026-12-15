using System;
using System.Windows;

namespace PlayerTrial
{
    /// <summary>
    /// Действие элемента для жестов (specs/player/trial-gesture-menu.md, S74, T76): то же, что обработчик
    /// нажатия мыши у карточки записи, строки профиля или круга палитры. Кнопкам не нужно: кнопка нажимается сама.
    /// </summary>
    internal static class Gesture
    {
        public static readonly DependencyProperty ActionProperty = DependencyProperty.RegisterAttached(
            "Action", typeof(Action), typeof(Gesture), new PropertyMetadata(null));

        public static Action? GetAction(DependencyObject element)
        {
            return (Action?)element.GetValue(ActionProperty);
        }

        public static void SetAction(DependencyObject element, Action? value)
        {
            element.SetValue(ActionProperty, value);
        }
    }
}
