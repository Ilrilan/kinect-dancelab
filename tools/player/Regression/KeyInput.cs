// Regression/KeyInput.cs — подача клавиши окну по реальному пути ввода (T111f8sd9,
// выделено из Regression/Drivers.cs, T109a): PreviewKeyDown окну (обработчик Space/R
// и гард текстового поля), если не обработана — KeyDown и TextInput на фокусе.
// Окно передаёт вызывающий; безоконная проверка невозможна.
using System.Windows;
using System.Windows.Input;

namespace DanceLab.Player
{
    /// <summary>Подача клавиши окну по реальному пути ввода (T109a).</summary>
    internal static class KeyInput
    {
        /// <summary>Клавиша по реальному пути ввода (T109a): PreviewKeyDown окну (обработчик
        /// Space/R и гард текстового поля), если не обработана — KeyDown и TextInput на фокусе,
        /// буква доходит до текстового поля. Обработанная окном клавиша дальше не идёт,
        /// как в настоящем вводе.</summary>
        internal static void Send(Window window, Key key)
        {
            var preview = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(window), 0, key)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            };
            window.RaiseEvent(preview);
            if (preview.Handled)
            {
                return;
            }

            var target = Keyboard.FocusedElement as IInputElement;
            if (target == null || (key != Key.Space && key != Key.V && key != Key.R))
            {
                return;
            }

            var source = PresentationSource.FromVisual(window);
            var down = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key)
            {
                RoutedEvent = Keyboard.KeyDownEvent,
            };
            target.RaiseEvent(down);
            if (down.Handled)
            {
                return;
            }

            var text = key == Key.Space ? " " : key == Key.V ? "v" : "r";
            target.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice,
                new TextComposition(InputManager.Current, target, text))
            {
                RoutedEvent = TextCompositionManager.TextInputEvent,
            });
        }
    }
}
