// Regression/E2ePreGameDuoLogin.cs — часть «до игры» набора e2e, вход вдвоём (T112z-b1,
// довесок b1-b): ShowLogin один раз в начале набора (бриф b1-b, пункт 1), вопрос «Играем
// вдвоём?» с ответом жестом «Да, вдвоём» (пункт 9), duo-счёт мест, выбор профиля места
// жестом — наведение и кивок по карточке места и «Танцевать» на «Профиле» (механика
// регрессии DuoProfiles, T110aa-3, T107c2), кивок левого места входит вдвоём (T110aa-9).
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Вход набора e2e вдвоём: вопрос «Играем вдвоём?», duo-ритуал, выбор профиля
    /// места жестом и возврат, вход кивком места; главное меню с duo и двумя именами.</summary>
    internal sealed class E2ePreGameDuoLogin
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;
        private readonly CultureInfo inv;

        public E2ePreGameDuoLogin(MainWindow window, E2eWalk walk, CultureInfo inv)
        {
            this.window = window;
            this.walk = walk;
            this.inv = inv;
        }

        public async Task<bool> Run()
        {
            window.ritualState.RitualDemo = true; // демо-ритуал (--ritual-demo, S71, T72b)
            window.duoLoginDemo = false; // вопрос «Играем вдвоём?» показывают на одиночном входе (T110z1)
            window.SwitchLoginMode(toDuo: false); // старт с одиночного входа: отказ и вопрос сброшены (DuoLoginConfirmRegression.cs:43-44)
            window.ShowLogin();
            window.shell.UpdateLayout();
            walk.StepFact(PreGameScreen.Login, "жест", window.preGame.CurrentScreen == PreGameScreen.Login, "экран входа открыт");

            var asked = await new E2ePreGameDuoAsk(window, walk).Run(answerDuo: true);
            window.duoLoginDemo = true; // счёт мест ведёт демо-вход вдвоём (LoginEntryStep.DuoLoginEngaged)
            if (!asked)
            {
                return false; // вопрос не показан или «да» не принято: вход вдвоём недостижим
            }

            DuoCount(DuoDemoMatchKind.RightSuggest); // правое место с предложением профиля
            window.shell.UpdateLayout();
            walk.StepFact(PreGameScreen.Login, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Login
                    && window.windowLoginState.DuoRitualFinished[0] && window.windowLoginState.DuoRitualFinished[1],
                "вход вдвоём, счёт окончен");

            DuoShake(1); // покачивание места с предложением открывает выбор профиля (T110aa-3)
            walk.StepFact(PreGameScreen.Profiles, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Profiles && window.duoSlotChoosing == 1,
                "выбор профиля правого места, место " + (window.duoSlotChoosing?.ToString(inv) ?? "нет"));

            walk.DriveSilence(); // тишина перед жестом: взвод с чистого состояния, как у GestureShake (T112z-b1-e-d, пункт 3)
            walk.DriveShake(); // покачивание с «Кто играет» возвращает на вход вдвоём (Cancel шага DuoSlot, T111f4)
            walk.StepFact(PreGameScreen.Login, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode,
                "возврат на вход вдвоём");

            if (!await ChooseSlotProfile())
            {
                walk.EnsureMenu();
                return false;
            }

            DuoNod(0); // кивок левого места начинает игру вдвоём (T110aa-9)
            window.ritualState.RitualDemo = false;
            window.shell.UpdateLayout();
            var ok = window.preGame.CurrentScreen == PreGameScreen.Menu && window.duo && window.playersCount == 2;
            walk.StepFact(PreGameScreen.Menu, "жест", ok,
                "вход вдвоём, игроков " + window.playersCount.ToString(inv) + ", duo=" + window.duo.ToString(inv));
            if (!ok)
            {
                walk.EnsureMenu();
            }

            return ok;
        }

        /// <summary>Выбор профиля места жестом (бриф T112z-b1-b, пункт 1): наведение и кивок
        /// по карточке места открывает «Профиль», «Танцевать» закрепляет профиль за местом
        /// (SelectProfile шага DuoSlot, T107c2) и возвращает на вход вдвоём.</summary>
        private async Task<bool> ChooseSlotProfile()
        {
            DuoShake(1); // снова в список: карточку места выбирают жестом, а не подменой экрана
            walk.StepFact(PreGameScreen.Profiles, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Profiles && window.duoSlotChoosing == 1,
                "снова выбор профиля места");

            var profile = window.profiles.Profiles.FirstOrDefault(p =>
                    p.Id != window.duoSlotProfiles[0]?.Id && p.Id != window.duoSlotProfiles[1]?.Id)
                ?? window.profiles.Profiles.First(); // замечание 6 review-t112zb1b: профиль, свободный для места, как в DuoLoginProfilesRegression.cs:223
            // цели нет — FAIL с именем карточки печатает GesturePressTarget (T112z-b1-e-d, пункт 4),
            // тихого возврата нет
            return await walk.GesturePressTarget(Targets.ProfileCard(profile.Id), PreGameScreen.Profile,
                "карточка профиля места")
                && await walk.GesturePressButton("Танцевать", PreGameScreen.Login,
                "«Танцевать» закрепляет профиль за местом",
                () => window.preGame.LoginDuoMode && window.preGame.LoginDuoPlayButton != null);
        }

        /// <summary>Счёт мест до конца обоих без ShowLogin (бриф b1-b, пункт 1: ShowLogin
        /// в наборе один): образец DuoLoginHeadAnswersRegression.cs:212-224.</summary>
        private void DuoCount(DuoDemoMatchKind kind)
        {
            window.windowLoginState.DuoDemoMatchKind = kind;
            var bothFinished = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !bothFinished; spent += 1.0 / 30.0)
            {
                window.StepRitualDuo(1.0 / 30.0);
                bothFinished = window.windowLoginState.DuoRitualFinished[0] && window.windowLoginState.DuoRitualFinished[1];
            }

            window.shell.UpdateLayout();
        }

        /// <summary>Кивок места: стойка ставит базу, голова на 10 см ниже — кивок.</summary>
        private void DuoNod(int side)
        {
            window.DriveDuoHead(side, GestureDemo.Stance(), 30);
            window.DriveDuoHead(side, MainWindow.WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
        }

        /// <summary>Покачивание места: стойка ставит базу, в стороны по 10 см.</summary>
        private void DuoShake(int side)
        {
            window.DriveDuoHead(side, GestureDemo.Stance(), 30);
            window.DriveDuoHead(side, GestureDemo.Shake(0.10), 9);
            window.DriveDuoHead(side, GestureDemo.Shake(-0.10), 9);
        }
    }
}
