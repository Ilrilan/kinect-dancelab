// Regression/UiSettingsRegression.cs — сегмент «экран „Настройки“» прогона ui
// (T111f8sr, нарезка сценария прогона ui на сегменты, specs/player/trial-architecture.md):
// T156 (S156): включатели способов на второй странице, ошибка контракта при
// попытке выключить последний способ «да». Код перенесён слово в слово из
// UiRegression.cs (T111f5a1); обращение к членам окна — через window, к журналу
// проверок — через checks.
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>Сегмент «экран „Настройки“» прогона ui (T156): страница способов,
    /// выключение и возврат кивка, ошибка при выключении последнего способа «да»,
    /// возврат всех включателей.</summary>
    internal sealed class UiSettingsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiSettingsRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public void Run()
        {
            // T156 (S156): экран «Настройки» — включатели способов: шесть строк на второй
            // странице с кнопками «‹»/«›»; нажатие выключает кивок — маска контроллера и
            // подсказка меняются сразу, обратное нажатие возвращает; попытка выключить
            // все способы «да» (кивок, вторая рука, нога, удержание, голос) — на последнем
            // экран показывает ошибку контракта и в настройках остаётся прежний набор;
            // демонстрационный файл настроек (без новых полей) читается как все включены —
            // покрыто тестом ядра TuningSwitchesTests
            checks.Assert(Math.Abs(window.settingsState.Tuning.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9,
                "перед проверкой включателей время удержания по умолчанию",
                "holdSec=" + window.settingsState.Tuning.HoldSec.ToString("0.0", inv));
            window.preGame.Show(PreGameScreen.Settings);
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.SettingsPage == 1
                    && window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod) == null
                    && window.preGame.SettingsMethodsForwardButton != null,
                "экран «Настройки» открыт на странице удержания, «›» ведёт к способам",
                "страница=" + window.preGame.SettingsPage + ", «›»=" + (window.preGame.SettingsMethodsForwardButton != null));
            window.preGame.SettingsMethodsForwardButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.SettingsPage == 2
                    && PreGameChrome.MethodRows.All(row => window.preGame.SettingsMethodButton(row.Method) != null
                        && (window.preGame.SettingsMethodButton(row.Method)!.Content is TextBlock onLabel && onLabel.Text == "вкл"))
                    && window.preGame.StatusLineText == GestureHints.GestureHintBand,
                "страница способов: шесть строк-переключателей «вкл», подсказка прежняя",
                "страница=" + window.preGame.SettingsPage + ", подсказка=" + window.preGame.StatusLineText);

            // нажатие выключает кивок: маска контроллера ложь, файл настройки пишет nod:false,
            // подсказка без «Кивок: да» (S156, T156)
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(!window.gestures.Methods.Nod && window.gestures.Methods.Shake && window.gestures.Methods.SideArm
                    && window.gestures.Methods.Foot && window.gestures.Methods.CursorHold
                    && Math.Abs(window.settingsState.Tuning.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9
                    && !TuningStore.Load(window.settingsState.TuningPath).Nod,
                "нажатие выключило кивок: маска и демо-файл настроек",
                "Methods.Nod=" + window.gestures.Methods.Nod
                + ", файл.Nod=" + TuningStore.Load(window.settingsState.TuningPath).Nod
                + ", holdSec=" + window.settingsState.Tuning.HoldSec.ToString("0.0", inv));
            checks.Assert(window.preGame.StatusLineText == GestureHints.GestureHint(pause: false, nod: false, shake: true),
                "подсказка после выключения кивка без «Кивок: да»",
                "подсказка=" + window.preGame.StatusLineText);

            // обратное нажатие возвращает кивок (S156, T156)
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.gestures.Methods.Nod && window.preGame.StatusLineText == GestureHints.GestureHintBand,
                "обратное нажатие включило кивок: маска и подсказка прежние",
                "Methods.Nod=" + window.gestures.Methods.Nod + ", подсказка=" + window.preGame.StatusLineText);

            // попытка выключить все способы «да»: кивок, вторая рука, нога, удержание
            // применяются, на последнем (голос) экран показывает ошибку и настройки
            // не меняются — голос остаётся включённым (S156, T156)
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.SideArm)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Foot)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.CursorHold)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(!window.gestures.Methods.Nod && !window.gestures.Methods.SideArm && !window.gestures.Methods.Foot
                    && !window.gestures.Methods.CursorHold && window.gestures.Methods.Shake
                    && string.IsNullOrEmpty(window.preGame.SettingsErrorText),
                "четыре способа «да» выключаются по одному",
                "Nod=" + window.gestures.Methods.Nod + ", SideArm=" + window.gestures.Methods.SideArm
                + ", Foot=" + window.gestures.Methods.Foot + ", CursorHold=" + window.gestures.Methods.CursorHold
                + ", ошибка=" + window.preGame.SettingsErrorText);
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.SettingsErrorText == PreGameChrome.SettingsConfirmMethodsError
                    && window.settingsState.Tuning.Voice // голос остаётся включённым: прежний набор в настройках
                    && !window.gestures.Methods.Nod && !window.gestures.Methods.SideArm && !window.gestures.Methods.Foot
                    && !window.gestures.Methods.CursorHold
                    && TuningStore.Load(window.settingsState.TuningPath).Voice,
                "выключение последнего способа «да»: ошибка на экране, настройки не меняются",
                "ошибка=" + (window.preGame.SettingsErrorText.Length == 0 ? "нет" : window.preGame.SettingsErrorText)
                + ", голос=" + window.settingsState.Tuning.Voice + ", файл.голос=" + TuningStore.Load(window.settingsState.TuningPath).Voice);

            // включатели возвращаются: кивок, вторая рука, нога, удержание; ошибка сброшена
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.SideArm)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Foot)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.CursorHold)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.gestures.Methods.Nod && window.gestures.Methods.SideArm && window.gestures.Methods.Foot
                    && window.gestures.Methods.CursorHold && window.gestures.Methods.Shake && window.settingsState.Tuning.Voice
                    && string.IsNullOrEmpty(window.preGame.SettingsErrorText),
                "включатели возвращены: все способы «да» включены, ошибки нет",
                "Nod=" + window.gestures.Methods.Nod + ", SideArm=" + window.gestures.Methods.SideArm
                + ", Foot=" + window.gestures.Methods.Foot + ", CursorHold=" + window.gestures.Methods.CursorHold
                + ", голос=" + window.settingsState.Tuning.Voice + ", ошибка=" + window.preGame.SettingsErrorText);
            window.preGame.Show(PreGameScreen.Menu);
            window.shell.UpdateLayout();
        }
    }
}
