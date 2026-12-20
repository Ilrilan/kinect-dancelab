using System.Windows;

namespace PlayerTrial
{
    /// <summary>Подпись элемента для строк журнала (T110ad2): Name, иначе текст Content
    /// (строка или TextBlock.Content), иначе тип. Единый источник подписи (T111f2a,
    /// specs/player/trial-architecture.md, принцип 7): её берут окно и GestureController.</summary>
    internal static class ElementLabels
    {
        public static string Label(FrameworkElement element)
        {
            if (!string.IsNullOrEmpty(element.Name))
            {
                return element.Name;
            }

            if (element is System.Windows.Controls.ContentControl content)
            {
                if (content.Content is string text)
                {
                    return text;
                }

                if (content.Content is System.Windows.Controls.TextBlock block)
                {
                    return block.Text; // кнопки меню и многие другие держат текст в TextBlock (правка приёмки)
                }
            }

            return element.GetType().Name;
        }
    }
}
