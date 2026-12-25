// WindowKeys (T111f8mw1, вынесен из MainWindow.cs): обработчик нажатий клавиш окна —
// тело подписки PreviewKeyDown конструктора MainWindow. Тело перенесено слово в слово,
// обращения к членам окна — через window.
using System.Windows;
using System.Windows.Input;
using DanceLab.Core.Flow; // Stage

namespace PlayerTrial
{
    /// <summary>Клавиши окна: Space пауза/плей, R рестарт с нуля, F4 оформление, F11 полный
    /// экран, G жесты и V голос на игровом экране.</summary>
    internal static class WindowKeys
    {
        internal static void OnPreviewKeyDown(MainWindow window, KeyEventArgs e)
        {
            if (e.IsRepeat)
            {
                return; // зажатая клавиша даёт одну команду: повторы отбрасываются на входе (S7)
            }

            // клавиатурный фокус-гард (specs/player/trial-pre-game.md, S100, T109a): при фокусе
            // в текстовом поле клавиша уходит полю, горячие клавиши окна молчат; Esc как раньше
            if (e.Key != Key.Escape
                && (Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase
                    || Keyboard.FocusedElement is System.Windows.Controls.PasswordBox))
            {
                return;
            }

            // клавиша в журнал (T110ad2, контракт «Ввод»): только те, на которые окно реагирует ниже;
            // строку «key» командных клавиш Space и R пишет KeyboardInput (принцип 3: строку
            // ввода пишет источник, T111f3b1)
            if (e.Key == Key.F4 || e.Key == Key.F11
                || (window.settingsState.UiMode == UiMode.Game && (e.Key == Key.G || e.Key == Key.V)))
            {
                window.journal?.Input("key", e.Key.ToString());
            }

            if (e.Key == Key.Space)
            {
                e.Handled = true;
                window.keyboardInput.PlayPause(window.stage == Stage.Play); // команда через общий вход (T111f3b1); строку «key» пишет переходник
                if (window.stage != Stage.Play)
                {
                    window.PlayOrResume(); // вне ступени Play клавиша дублирует кнопки окна (S12), до T111f4
                }
            }
            else if (e.Key == Key.R)
            {
                e.Handled = true;
                window.keyboardInput.Restart(window.stage == Stage.Play); // команда через общий вход (T111f3b1)
                if (window.stage != Stage.Play)
                {
                    window.RestartFromZero(viaStartGate: true); // «Сначала» через ожидание позы (S104); вне ступени Play — как сегодня (S12, до T111f4)
                }
            }
            else if (e.Key == Key.F4)
            {
                e.Handled = true; // оформление окна (S50): отладка и игра по кругу
                window.SetUiMode(window.settingsState.UiMode == UiMode.Game ? UiMode.Debug : UiMode.Game);
            }
            else if (e.Key == Key.F11)
            {
                e.Handled = true; // полный экран по F11 в обе стороны, в любом оформлении и на любой ступени (specs/player/trial-fullscreen.md, S2)
                window.ApplyFullScreen(!(window.WindowStyle == WindowStyle.None));
            }
            else if (e.Key == Key.G && window.settingsState.UiMode == UiMode.Game)
            {
                e.Handled = true; // жесты включены и выключены клавишей G (S79)
                window.gestures.Enabled = !window.gestures.Enabled;
                window.inputOptions.Gestures = window.gestures.Enabled; // включатель источника — в общий вход (T111f2b2)
            }
            else if (e.Key == Key.V && window.settingsState.UiMode == UiMode.Game)
            {
                e.Handled = true; // голос включается и выключается клавишей V (S90, T82)
                window.ToggleVoice();
            }
        }
    }
}
