// Regression/PreGameProfileEditorRegression.cs — сегмент «перезапись мерок, редактор профиля,
// фокус клавиатуры» прогона pregame (К16-i, нарезка водителей регрессий,
// specs/player/trial-architecture.md): перезапись мерок с экрана профиля дописывает версию
// и возвращает на экран профиля, отмена перезаписи не пишет мерок; в поле имени редактора
// буквы и пробел доходят до поля и не трогают микрофон, носитель и паузу; «Цвет ›», «Отмена»,
// «‹ Кто играет» и возврат в главное меню. Код перенесён слово в слово (К16, строка
// T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок —
// через checks, к проверкам интерфейса — через ui.

using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «перезапись мерок, редактор профиля, фокус клавиатуры» прогона
    /// pregame: перезапись мерок и её отмена, клавиатурный фокус в поле имени редактора,
    /// экран цвета и выходы из редактора (S67, S100, S147, T109a, T109ld, T109lg).</summary>
    internal sealed class PreGameProfileEditorRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameProfileEditorRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
            // 1f: перезапись мерок с экрана профиля (S67): профили открыты с главного меню; после ритуала версия
            // дописана, текущий профиль прежний, возврат на экран профиля; «Отмена» без записи; «Назад» — в меню
            window.preGame.Show(PreGameScreen.Profile);
            var anyaBefore = window.profiles.Profiles.First(p => p.Name == "Аня");
            var versionsBefore = anyaBefore.Versions.Count;
            window.Profiles.remeasureProfileId = anyaBefore.Id; // как «Перезаписать мерки» (команда Ritual.RemeasureMeasures)
            window.ShowLogin();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login, "перезапись мерок открывает экран входа",
                "screen=" + window.preGame.CurrentScreen);
            window.ritualState.RitualDemo = true;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && window.preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
            }

            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profile, "после ритуала перезапись возвращает на экран профиля",
                "screen=" + window.preGame.CurrentScreen);
            var anyaAfter = window.profiles.Profiles.First(p => p.Name == "Аня");
            checks.Assert(anyaAfter.Versions.Count == versionsBefore + 1, "перезапись дописывает версию мерок",
                "было=" + versionsBefore.ToString(inv) + ", стало=" + anyaAfter.Versions.Count.ToString(inv));
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Тест", "перезапись не меняет текущий профиль",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "null"));

            window.Profiles.remeasureProfileId = anyaAfter.Id;
            window.ShowLogin();
            window.CloseProfiles(); // «Отмена» на входе
            checks.Assert(window.Profiles.remeasureProfileId == null && window.preGame.CurrentScreen == PreGameScreen.Profile,
                "отмена перезаписи возвращает на экран профиля", "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.profiles.Profiles.First(p => p.Name == "Аня").Versions.Count == versionsBefore + 1,
                "отмена перезаписи не пишет мерок",
                "versions=" + window.profiles.Profiles.First(p => p.Name == "Аня").Versions.Count.ToString(inv));
            window.CloseProfiles(); // «Назад»
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "после перезаписи «Назад» возвращает туда, откуда открыты профили", "screen=" + window.preGame.CurrentScreen);
            window.ritualState.RitualDemo = false;

            // 1f-фокус: клавиатурный фокус-гард на экране «Изменить» (specs/player/trial-layout-gesture.md,
            // S147, T109ld; specs/player/trial-pre-game.md, S100): при фокусе в поле имени буквы
            // и пробел доходят до поля, окно не переключает голос и не дёргает носитель и паузу (T109a)
            window.preGame.Show(PreGameScreen.Profile);
            window.shell.UpdateLayout();
            var editTile = window.preGame.GestureRoot == null ? null : MainWindow.FindButtonByText(window.preGame.GestureRoot, "Изменить");
            checks.Assert(editTile != null, "кнопка «Изменить» на «Профиле» найдена",
                "screen=" + window.preGame.CurrentScreen);
            editTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                "«Изменить» открывает экран правки", "screen=" + window.preGame.CurrentScreen);
            // семь: шапка и полоса с «Перезаписать мерки» (S67); в регрессии флаг сенсора включён
            // демо-ритуалом входа (ShowLogin ставит SetSensor по ritualDemo), кнопка доступна (T109t5e)
            ui.AssertScreenFits("изменение профиля", expectedTargets: 7);
            var nameBox = window.preGame.GestureRoot == null ? null : MainWindow.FindTextBox(window.preGame.GestureRoot);
            checks.Assert(nameBox != null, "поле имени на «Изменить» найдено в строке состояния",
                "screen=" + window.preGame.CurrentScreen);
            checks.Assert(nameBox != null && nameBox.Focus() && ReferenceEquals(Keyboard.FocusedElement, nameBox),
                "фокус клавиатуры в поле имени",
                "focused=" + (Keyboard.FocusedElement?.GetType().Name ?? "нет"));
            // T109lg: поле имени предзаполнено именем выбранного профиля (S147), каретка после
            // программного фокуса стоит в начале текста, символы вставляются перед именем;
            // проверка читает длину до клавиши и ждёт прибавление одного символа, горячие
            // клавиши молчат (S100, T109a)
            var nameLength0 = nameBox!.Text.Length;
            var voiceBeforeKey = window.voice.Enabled;
            window.SendKey(Key.V);
            checks.Assert(nameBox.Text.Length == nameLength0 + 1 && window.voice.Enabled == voiceBeforeKey,
                "в поле имени клавиша V вводит символ и не переключает микрофон",
                "длина было=" + nameLength0.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                + ", голос было=" + voiceBeforeKey + ", стало=" + window.voice.Enabled);
            var positionBeforeKey = window.media.Position.TotalSeconds;
            var nameLength1 = nameBox.Text.Length;
            window.SendKey(Key.R);
            checks.Assert(nameBox.Text.Length == nameLength1 + 1 && window.media.Position.TotalSeconds == positionBeforeKey,
                "в поле имени клавиша R вводит символ и не перезапускает носитель",
                "длина было=" + nameLength1.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                + ", позиция было=" + positionBeforeKey.ToString("0.000", inv)
                + ", стало=" + window.media.Position.TotalSeconds.ToString("0.000", inv));
            var pausedBeforeKey = window.paused;
            var nameLength2 = nameBox.Text.Length;
            window.SendKey(Key.Space);
            checks.Assert(nameBox.Text.Length == nameLength2 + 1 && window.paused == pausedBeforeKey,
                "в поле имени пробел вводится и не ставит паузу",
                "длина было=" + nameLength2.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                + ", пауза было=" + pausedBeforeKey + ", стало=" + window.paused);

            // «Цвет ›» открывает экран шести пятен; выбор пятна подсвечен и возвращает на «Изменить» (S147)
            var colourTile = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Цвет ›");
            checks.Assert(colourTile != null, "кнопка «Цвет ›» на «Изменить» найдена",
                "screen=" + window.preGame.CurrentScreen);
            colourTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileColours,
                "«Цвет ›» открывает экран цвета", "screen=" + window.preGame.CurrentScreen);
            ui.AssertScreenFits("цвет");
            var colourSpot = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Выбран");
            checks.Assert(colourSpot != null, "выбранный цвет подсвечен словом «Выбран»",
                "screen=" + window.preGame.CurrentScreen);
            colourSpot!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                "выбор цвета возвращает на «Изменить»", "screen=" + window.preGame.CurrentScreen);
            var editorCancel = window.preGame.ProfileCancelButtonElement as Button;
            checks.Assert(editorCancel != null, "кнопка «Отмена» на «Изменить» найдена",
                "screen=" + window.preGame.CurrentScreen);
            editorCancel!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profile, "«Отмена» возвращает на «Профиль»",
                "screen=" + window.preGame.CurrentScreen);
            var hubBackButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Кто играет");
            checks.Assert(hubBackButton != null, "«‹ Кто играет» шапки найдена на «Профиле»",
                "screen=" + window.preGame.CurrentScreen);
            hubBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profiles,
                "«‹ Кто играет» ведёт на «Кто играет»", "screen=" + window.preGame.CurrentScreen);
            window.CloseProfiles(); // «‹ Главное»: экран возврата — главное меню — 1new ждёт главное меню
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "после редактора «Назад» возвращает в главное меню", "screen=" + window.preGame.CurrentScreen);
        }
    }
}
