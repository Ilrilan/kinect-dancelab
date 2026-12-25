// Regression/DuoLoginProfilesRegression.cs — сегмент «цели и профили правого места на входе
// вдвоём» прогона duo (T107c2, T107c3, T109lc, T110y2, S3, S11, S145, нарезка
// DuoRegression.cs, T111f8sr10, specs/player/trial-architecture.md): карточка записи показывает
// цели «Один» и «Вдвоём» и несёт «Ракурс ›»; «Войти одному» входит одним и целей на карточке
// нет; одиночный демо-вход даёт пустые строки и duo ложно; правый без совпадения — «выберите
// профиль», «Выбрать профиль» и «Новый профиль», созданный профиль закрепляется за местом;
// правый с предложением — «Это я» открывает «Играть вдвоём»; «Выбрать профиль» с «Назад»
// возвращает на вход вдвоём с сохранёнными строками, выбор «Гость» закрепляет его за правым
// местом. Код перенесён слово в слово (T111f8sr10); обращение к членам окна — через window,
// к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «цели и профили правого места на входе вдвоём» прогона duo: карточка
    /// записи с целями и «Ракурсом», «Войти одному», одиночный демо-вход, правое место без
    /// совпадения и с предложением, создание и выбор профиля правого места (S3, S11, S145,
    /// T107c2, T107c3, T109lc, T110y2).</summary>
    internal sealed class DuoLoginProfilesRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoLoginProfilesRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public void Run(double step)
        {
            // 4: карточка записи: цели «Один»/«Вдвоём» видны при duo и меняют playersCount (S3;
            // S145, T109lc)
            window.OpenRecord(window.opts.Seq);
            window.shell.UpdateLayout();
            checks.Say("шаг=карточка один=" + (window.preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                + ", двое=" + (window.preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет")
                + ", screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.preGame.PlayersOneButton != null && window.preGame.PlayersOneButton.Visibility == Visibility.Visible
                    && window.preGame.PlayersTwoButton != null && window.preGame.PlayersTwoButton.Visibility == Visibility.Visible,
                "при duo на карточке видны цели «Один» и «Вдвоём»",
                "кнопка1=" + (window.preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                + ", кнопка2=" + (window.preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет")
                + ", screen=" + window.preGame.CurrentScreen);
            window.preGame.PlayersOneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.playersCount == 1, "«Один» ставит playersCount 1", "playersCount=" + window.playersCount.ToString(inv));
            window.preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.playersCount == 2, "«Вдвоём» возвращает playersCount 2", "playersCount=" + window.playersCount.ToString(inv));

            // 4a: карточка при duo умещается в сетку и несёт «Ракурс ›» (S145, T109lc); проверка
            // ширины ряда 240 ушла с прежним рядом «Игроки и ракурс» (раздел 13, T108c)
            window.shell.UpdateLayout();
            checks.Say("шаг=карточка-ракурс кнопка=" + (window.preGame.RecordCameraButton != null ? "есть" : "нет"));
            checks.Assert(window.preGame.RecordCameraButton != null && window.preGame.RecordCameraButton.Visibility == Visibility.Visible,
                "на карточке при duo есть кнопка «Ракурс ›»",
                "кнопка=" + (window.preGame.RecordCameraButton != null ? window.preGame.RecordCameraButton.Visibility.ToString() : "нет"));

            // 5: «Войти одному» — одиночный вход, целей «Один»/«Вдвоём» на карточке нет (S11;
            // содержание trial-duel остаётся: переключатель виден только при duo, S145, T109lc)
            window.ShowLogin();
            for (var spent = 0.0; spent < 1.0; spent += step)
            {
                window.StepRitualDuo(step);
            }

            window.shell.UpdateLayout();
            window.preGame.LoginDuoLeftSoloButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Say("шаг=войти-одному duo=" + window.duo + " screen=" + window.preGame.CurrentScreen);
            checks.Assert(!window.duo && window.playersCount == 1 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«Войти одному» вошёл одним: duo ложно, главное меню открыто",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);
            window.OpenRecord(window.opts.Seq);
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.PlayersOneButton == null && window.preGame.PlayersTwoButton == null,
                "после входа одного целей «Один»/«Вдвоём» на карточке нет (ряда нет, T110y2)",
                "кнопка1=" + (window.preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                + ", кнопка2=" + (window.preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет"));

            // 6: одиночный демо-вход (ritualDemo без duoLoginDemo): строки «Слева» пустые,
            // duo ложно, вход ведёт одиночный путь (S11, T107c2)
            window.duoLoginDemo = false;
            window.SwitchLoginMode(toDuo: false);
            window.ritualState.RitualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
            window.UpdateRitual(); // как тик окна: демо без вдвоём — вход ведёт одиночный путь
            checks.Say("шаг=демо-вход-один left=" + window.preGame.LoginDuoLeftLine + " duo=" + window.duo
                + " duoMode=" + window.preGame.LoginDuoMode);
            checks.Assert(!window.duo && !window.preGame.LoginDuoMode && window.preGame.LoginDuoLeftLine.Length == 0,
                "одиночный демо-вход даёт пустые строки «Слева» и duo ложно",
                "left=" + window.preGame.LoginDuoLeftLine + ", duo=" + window.duo
                + ", duoMode=" + window.preGame.LoginDuoMode);
            window.duoLoginDemo = true;

            // 7: правый без совпадения (T107c2): строка «выберите профиль», у правого кнопки
            // «Выбрать профиль» и «Новый профиль», у левого «Войти одному», «Играть вдвоём» нет
            window.windowLoginState.DuoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
            window.ShowLogin();
            var bothFinished = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !bothFinished; spent += step)
            {
                window.StepRitualDuo(step);
                bothFinished = window.windowLoginState.DuoRitualFinished[0] && window.windowLoginState.DuoRitualFinished[1];
            }

            window.shell.UpdateLayout();
            checks.Say("шаг=правый-без-совпадения left=" + window.preGame.LoginDuoLeftLine + " right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoRightLine.StartsWith("Справа: выберите профиль", StringComparison.Ordinal),
                "правый без совпадения: строка начинается с «Справа: выберите профиль»",
                "right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(LoginScreenProbe.DuoSideButton(window.preGame, 1, "Выбрать профиль") != null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 1, "Новый профиль") != null,
                "у правого места есть «Выбрать профиль» и «Новый профиль»",
                "right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(LoginScreenProbe.DuoSideButton(window.preGame, 0, "Войти одному") != null,
                "у левого места есть «Войти одному»", "left=" + window.preGame.LoginDuoLeftLine);
            checks.Assert(window.preGame.LoginDuoPlayButton == null,
                "«Играть вдвоём» без профиля правого места нет",
                "right=" + window.preGame.LoginDuoRightLine);

            // 8: «Новый профиль» правого: «Отмена» карточки возвращает на вход вдвоём без
            // изменений (T107c3), повторное открытие и «Сохранить» — профиль в списке
            // хранилища, текущим не стал, место получает профиль, «Играть вдвоём» появилась (T107c2)
            LoginScreenProbe.DuoSideButton(window.preGame, 1, "Новый профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Say("шаг=новый-профиля screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                "«Новый профиль» правого открыл экран «Изменить»", "screen=" + window.preGame.CurrentScreen);
            var rightLineBeforeCard = window.preGame.LoginDuoRightLine;
            (window.preGame.ProfileCancelButtonElement as Button)?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Say("шаг=отмена-карточки screen=" + window.preGame.CurrentScreen + " duoMode=" + window.preGame.LoginDuoMode
                + " right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode
                    && window.preGame.LoginDuoRightLine == rightLineBeforeCard,
                "«Отмена» карточки создания вернула на вход вдвоём без изменений",
                "screen=" + window.preGame.CurrentScreen + ", duoMode=" + window.preGame.LoginDuoMode
                + ", right=" + window.preGame.LoginDuoRightLine + " (до: " + rightLineBeforeCard + ")");
            LoginScreenProbe.DuoSideButton(window.preGame, 1, "Новый профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                "повторное «Новый профиль» снова открыло «Изменить»", "screen=" + window.preGame.CurrentScreen);
            window.CreateProfile("Тест", "#7FD3FF"); // как «Сохранить» карточки (образец — регрессия pregame)
            window.shell.UpdateLayout();
            checks.Say("шаг=создан-тест current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет")
                + " right=" + window.preGame.LoginDuoRightLine
                + " play=" + (window.preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
            checks.Assert(window.profiles.Profiles.Any(p => p.Name == "Тест")
                    && window.profiles.Current != null && window.profiles.Current.Name == "Аня",
                "«Новый профиль» правого попал в список, текущим не стал",
                "тест=" + (window.profiles.Profiles.Any(p => p.Name == "Тест") ? "есть" : "нет")
                + ", current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode,
                "«Новый профиль» правого вернул на вход вдвоём",
                "screen=" + window.preGame.CurrentScreen + ", duoMode=" + window.preGame.LoginDuoMode);
            checks.Assert(window.preGame.LoginDuoRightLine == "Справа: Тест",
                "созданный профиль закрепился за правым местом",
                "right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoPlayButton != null,
                "после закрепления профиля правого «Играть вдвоём» появилась",
                "right=" + window.preGame.LoginDuoRightLine);

            // 9: правый с предложением (T107c2): строка «похоже, вы …», есть «Это я»,
            // после нажатия «Играть вдвоём» появилась
            window.windowLoginState.DuoDemoMatchKind = DuoDemoMatchKind.RightSuggest;
            window.ShowLogin();
            bothFinished = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !bothFinished; spent += step)
            {
                window.StepRitualDuo(step);
                bothFinished = window.windowLoginState.DuoRitualFinished[0] && window.windowLoginState.DuoRitualFinished[1];
            }

            window.shell.UpdateLayout();
            checks.Say("шаг=правый-с-предложением right=" + window.preGame.LoginDuoRightLine
                + " play=" + (window.preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
            checks.Assert(window.preGame.LoginDuoRightLine.StartsWith("Справа: похоже, вы", StringComparison.Ordinal),
                "правый с предложением: строка начинается с «Справа: похоже, вы»",
                "right=" + window.preGame.LoginDuoRightLine);
            var me = LoginScreenProbe.DuoSideButton(window.preGame, 1, "Это я");
            checks.Assert(me != null, "у правого места есть «Это я»", "right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoPlayButton == null,
                "до «Это я» кнопки «Играть вдвоём» нет", "right=" + window.preGame.LoginDuoRightLine);
            me?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.LoginDuoPlayButton != null,
                "после «Это я» кнопка «Играть вдвоём» появилась",
                "right=" + window.preGame.LoginDuoRightLine);

            // 10: «Выбрать профиль» правого (T107c2): «Назад» с экрана профилей возвращает
            // на вход вдвоём с сохранёнными строками; выбор «Гость» закрепляет его за правым местом
            window.windowLoginState.DuoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
            window.ShowLogin();
            bothFinished = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !bothFinished; spent += step)
            {
                window.StepRitualDuo(step);
                bothFinished = window.windowLoginState.DuoRitualFinished[0] && window.windowLoginState.DuoRitualFinished[1];
            }

            window.shell.UpdateLayout();
            LoginScreenProbe.DuoSideButton(window.preGame, 1, "Выбрать профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profiles,
                "«Выбрать профиль» правого открыл «Кто играет»", "screen=" + window.preGame.CurrentScreen);
            var rightLineBefore = window.preGame.LoginDuoRightLine;
            var profilesBack = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Назад"); // шапка, экран возврата вход
            checks.Assert(profilesBack != null, "«‹ Назад» шапки найдена на «Кто играет»",
                "screen=" + window.preGame.CurrentScreen);
            profilesBack!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Say("шаг=назад screen=" + window.preGame.CurrentScreen + " right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode
                    && window.preGame.LoginDuoRightLine == rightLineBefore,
                "«Назад» с экрана профилей вернул на вход вдвоём с сохранёнными строками",
                "screen=" + window.preGame.CurrentScreen + ", duoMode=" + window.preGame.LoginDuoMode
                + ", right=" + window.preGame.LoginDuoRightLine + " (до: " + rightLineBefore + ")");
            LoginScreenProbe.DuoSideButton(window.preGame, 1, "Выбрать профиль")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.SelectProfile(window.profiles.Profiles.First(p => p.Name == "Гость").Id); // как клик «Выбрать» (образец — pregame)
            window.shell.UpdateLayout();
            checks.Say("шаг=выбран-гость right=" + window.preGame.LoginDuoRightLine
                + " play=" + (window.preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
            checks.Assert(window.preGame.LoginDuoRightLine == "Справа: Гость",
                "выбранный «Гость» закрепился за правым местом",
                "right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoPlayButton != null,
                "с профилями обоих мест «Играть вдвоём» появилась",
                "right=" + window.preGame.LoginDuoRightLine);
        }
    }
}
