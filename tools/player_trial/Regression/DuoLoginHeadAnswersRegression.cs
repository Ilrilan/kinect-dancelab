// Regression/DuoLoginHeadAnswersRegression.cs — сегмент «ответ головой и голосом за своё
// место на входе вдвоём» прогона duo (T110aa, trial-login-no-mouse-change, S17-S27, нарезка
// DuoRegression.cs, T111f8sr10, specs/player/trial-architecture.md): голос «нет» при двух
// готовых местах ничего не делает; кивок места с предложением подтверждает «Это я»,
// покачивание открывает выбор профиля; кивок места без совпадения открывает создание профиля;
// покачивание места с профилем показывает вопрос «войти одному?», повторное снимает, кивок
// на вопросе входит этим игроком; кивок слева или справа при двух готовых местах и голос
// «да» начинают игру вдвоём; голос при одном месте с вопросом входит одним, при двух
// адресатах ничего не делает; подсказка про ответ головой показана; восстановление шага 11.
// Код перенесён слово в слово (T111f8sr10); обращение к членам окна — через window,
// к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Voice;
using DuoDemoMatchKind = PlayerTrial.MainWindow.DuoDemoMatchKind;

namespace PlayerTrial
{
    /// <summary>Сегмент «ответ головой и голосом за своё место на входе вдовоём» прогона duo:
    /// кивок и покачивание мест с предложением, без совпадения и с профилем, вход одним и
    /// вдвоём кивком и голосом, голос с одним адресатом и без адресата (S17-S27, T110aa).</summary>
    internal sealed class DuoLoginHeadAnswersRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoLoginHeadAnswersRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public void Run(double step)
        {
            // --- Новые шаги T110aa (trial-login-no-mouse-change, S17-S27): ответ головой
            // за своё место и голосом. Состояния мест шаги ставят так же, как прежние
            // шаги 7-10: duoDemoMatchKind и прогон счёта. Кивок и покачивание места
            // подаются зацепкой DriveDuoHead с позами GestureDemo.Stance() и сдвигом
            // головы (как в шаге 7 T110z1): 30 тиков стойки ставят базу и остужают
            // кулдаун трекера, 3 тика с головой на 10 см ниже — кивок, по 9 тиков в
            // стороны — покачивание; шаг тика 1/30 с, как у DriveGestures.

            // T110aa-1 (S23): на входе вдвоём задан ответ голосом «да» и «нет»; здесь оба
            // места готовы после прежнего шага 10, голос «нет» ничего не делает (закончены оба)
            checks.Assert(window.preGame.HeadAnswer.Yes != null && window.preGame.HeadAnswer.No != null,
                "на входе вдвоём задан ответ голосом: «да» и «нет»",
                "head=" + (window.preGame.HeadAnswer.Yes != null) + "/" + (window.preGame.HeadAnswer.No != null));
            window.OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode
                    && window.preGame.LoginDuoPlayButton != null,
                "голос «нет» при двух готовых местах ничего не делает",
                "screen=" + window.preGame.CurrentScreen + ", duoMode=" + window.preGame.LoginDuoMode
                + ", play=" + (window.preGame.LoginDuoPlayButton != null));

            // T110aa-2 (S19): кивок правого места с предложением подтверждает «Это я»
            DuoCount(DuoDemoMatchKind.RightSuggest, step);
            checks.Assert(window.preGame.LoginDuoSideButton(1, "Это я") != null && window.preGame.LoginDuoPlayButton == null,
                "правое место с предложением до кивка: «Это я» есть, «Играть вдвоём» нет",
                "right=" + window.preGame.LoginDuoRightLine + ", play=" + (window.preGame.LoginDuoPlayButton != null));
            DuoNod(1);
            checks.Say("шаг=кивок-предложение right=" + window.preGame.LoginDuoRightLine
                + " play=" + (window.preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
            checks.Assert(window.preGame.LoginDuoPlayButton != null,
                "кивок места с предложением подтверждает «Это я»",
                "right=" + window.preGame.LoginDuoRightLine + ", play=" + (window.preGame.LoginDuoPlayButton != null));

            // T110aa-3 (S19): покачивание места с предложением открывает выбор профиля этого места
            DuoCount(DuoDemoMatchKind.RightSuggest, step);
            DuoShake(1);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profiles && window.duoSlotChoosing == 1,
                "покачивание места с предложением открывает выбор профиля для этого места",
                "screen=" + window.preGame.CurrentScreen + ", choosing=" + window.duoSlotChoosing?.ToString(inv));
            window.CloseProfiles(); // как «‹ Назад»: возврат на вход вдвоём (T107c2)

            // T110aa-4 (S20): кивок места без совпадения открывает создание профиля этого места
            DuoCount(DuoDemoMatchKind.RightNoMatch, step);
            DuoNod(1);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileEdit && window.duoSlotCreating == 1,
                "кивок места без совпадения открывает создание профиля для этого места",
                "screen=" + window.preGame.CurrentScreen + ", creating=" + window.duoSlotCreating?.ToString(inv));
            (window.preGame.ProfileCancelButtonElement as Button)?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();

            // T110aa-5 (S20): покачивание места без совпадения открывает выбор профиля
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode,
                "«Отмена» карточки вернула на вход вдвоём, правое место без совпадения",
                "screen=" + window.preGame.CurrentScreen + ", right=" + window.preGame.LoginDuoRightLine);
            DuoShake(1);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profiles && window.duoSlotChoosing == 1,
                "покачивание места без совпадения открывает выбор профиля",
                "screen=" + window.preGame.CurrentScreen + ", choosing=" + window.duoSlotChoosing?.ToString(inv));
            window.CloseProfiles();

            // T110aa-6 (S21): покачивание места с профилем показывает вопрос «войти одному?»
            // и не входит: строка места с вопросом, игра не начата
            DuoCount(DuoDemoMatchKind.RightSuggest, step);
            DuoNod(1); // «Это я»: «Гость» закреплён за правым местом
            checks.Assert(window.preGame.LoginDuoPlayButton != null,
                "правое место с профилем после кивка: «Играть вдвоём» видна",
                "right=" + window.preGame.LoginDuoRightLine + ", play=" + (window.preGame.LoginDuoPlayButton != null));
            DuoShake(1);
            checks.Say("шаг=вопрос-войти-одному right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoRightLine == "Справа: войти одному? Кивните — да, покачайте — нет"
                    && window.preGame.CurrentScreen == PreGameScreen.Login && !window.duo,
                "покачивание места с профилем показывает вопрос «войти одному» и не входит",
                "right=" + window.preGame.LoginDuoRightLine + ", screen=" + window.preGame.CurrentScreen + ", duo=" + window.duo);

            // T110aa-7 (S21): повторное покачивание снимает вопрос
            DuoShake(1);
            checks.Assert(window.preGame.LoginDuoRightLine == "Справа: Гость" && window.preGame.CurrentScreen == PreGameScreen.Login,
                "повторное покачивание снимает вопрос «войти одному»",
                "right=" + window.preGame.LoginDuoRightLine + ", screen=" + window.preGame.CurrentScreen);

            // T110aa-8 (S21, S22): кивок на вопросе «войти одному» входит этим игроком
            DuoShake(1); // вопрос снова
            DuoNod(1); // кивок этого места: вопрос отвечает раньше «Играть вдвоём»
            checks.Assert(!window.duo && window.playersCount == 1 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "кивок на вопросе «войти одному» входит этим игроком",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);

            // T110aa-9 (S22): при двух готовых местах кивок игрока слева начинает игру вдвоём
            DuoCount(DuoDemoMatchKind.Normal, step);
            checks.Assert(window.preGame.LoginDuoPlayButton != null,
                "два готовых места: «Играть вдвоём» видна",
                "left=" + window.preGame.LoginDuoLeftLine + ", right=" + window.preGame.LoginDuoRightLine);
            DuoNod(0);
            checks.Assert(window.duo && window.playersCount == 2 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "при двух готовых местах кивок игрока слева начинает игру вдвоём",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);

            // T110aa-10 (S22): при двух готовых местах кивок игрока справа начинает игру вдвоём
            DuoCount(DuoDemoMatchKind.Normal, step);
            DuoNod(1);
            checks.Assert(window.duo && window.playersCount == 2 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "при двух готовых местах кивок игрока справа начинает игру вдвоём",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);

            // T110aa-11 (S23): голос «да» при двух готовых местах начинает игру вдвоём
            DuoCount(DuoDemoMatchKind.Normal, step);
            window.OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
            checks.Assert(window.duo && window.playersCount == 2 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "голос «да» при двух готовых местах начинает игру вдвоём",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);

            // T110aa-12 (S23): голос «да» относится к единственному месту с вопросом — входит
            // одним; в демо левое место всегда узнано (DemoDuoMatch), поэтому готовность
            // левого места снимается зацепкой напрямую, как duoDemoMatchKind у прежних шагов
            DuoCount(DuoDemoMatchKind.RightSuggest, step);
            DuoNod(1); // «Гость» закреплён за правым местом
            DuoShake(1); // вопрос «войти одному?» у правого
            window.duoRitualFinished[0] = false;
            window.duoSlotProfiles[0] = null;
            window.UpdateDuoLoginPanel();
            window.shell.UpdateLayout();
            window.OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
            checks.Assert(!window.duo && window.playersCount == 1 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "голос «да» относится к единственному месту с вопросом",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen + ", right=" + window.preGame.LoginDuoRightLine);

            // T110aa-13 (S23): голос ничего не делает, когда у обоих мест предложение (однозначного
            // адресата нет): экран входа, строки не изменились; предложение слева ставится
            // зацепкой напрямую — в демо левое место всегда узнано
            DuoCount(DuoDemoMatchKind.RightSuggest, step);
            window.duoSlotProfiles[0] = null;
            window.duoRitualMatch[0] = new ProfileMatch(
                window.profiles.Profiles.First(p => p.Name == "Аня"),
                (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
            window.UpdateDuoLoginPanel();
            window.shell.UpdateLayout();
            var leftLinesBefore = window.preGame.LoginDuoLeftLine;
            var rightLinesBefore = window.preGame.LoginDuoRightLine;
            window.OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
            window.OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode && !window.duo
                    && window.preGame.LoginDuoLeftLine == leftLinesBefore
                    && window.preGame.LoginDuoRightLine == rightLinesBefore,
                "голос ничего не делает, когда адресата два",
                "screen=" + window.preGame.CurrentScreen + ", duo=" + window.duo
                + ", left=" + window.preGame.LoginDuoLeftLine + " (до: " + leftLinesBefore + ")"
                + ", right=" + window.preGame.LoginDuoRightLine + " (до: " + rightLinesBefore + ")");

            // T110aa-14 (S25): на входе вдвоём с законченным счётом показана подсказка
            // про ответ головой
            checks.Assert(HasText(window.preGame.Root, "Отвечайте головой за своё место"),
                "на входе вдвоём с законченным счётом показана подсказка про ответ головой",
                "подсказка=" + HasText(window.preGame.Root, "Отвечайте головой за своё место"));

            // восстановление прежнего шага 11: оба места с профилями, «Играть вдвоём» видна
            DuoCount(DuoDemoMatchKind.Normal, step);
            checks.Assert(window.preGame.LoginDuoPlayButton != null && window.preGame.CurrentScreen == PreGameScreen.Login,
                "восстановление после шагов T110aa: оба места с профилями",
                "screen=" + window.preGame.CurrentScreen + ", play=" + (window.preGame.LoginDuoPlayButton != null));
        }

        private void DuoCount(DuoDemoMatchKind kind, double step) // счёт мест до конца обоих (образец — шаги 7-10)
        {
            window.duoDemoMatchKind = kind;
            window.ShowLogin();
            var bothFinished = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !bothFinished; spent += step)
            {
                window.StepRitualDuo(step);
                bothFinished = window.duoRitualFinished[0] && window.duoRitualFinished[1];
            }

            window.shell.UpdateLayout();
        }

        private void DuoNod(int side) // кивок места: стойка ставит базу, голова на 10 см ниже — кивок
        {
            window.DriveDuoHead(side, GestureDemo.Stance(), 30);
            window.DriveDuoHead(side, MainWindow.WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
        }

        private void DuoShake(int side) // покачивание места: стойка ставит базу, в стороны по 10 см
        {
            window.DriveDuoHead(side, GestureDemo.Stance(), 30);
            window.DriveDuoHead(side, GestureDemo.Shake(0.10), 9);
            window.DriveDuoHead(side, GestureDemo.Shake(-0.10), 9);
        }

        private bool HasText(DependencyObject rootObject, string needle) // по образцу регрессии pregame
        {
            var children = VisualTreeHelper.GetChildrenCount(rootObject);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(rootObject, i);
                if (child is TextBlock text && text.Text.Contains(needle))
                {
                    return true;
                }

                if ((child is Visual || child is Visual3D) && HasText(child, needle))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
