// Regression/E2ePreGameDuoLogin.cs — часть «до игры» набора e2e, вход вдвоём (T112z-b1):
// duo-ритуал и ответы мест, как в DuoLoginEntrance и DuoLoginHeadAnswers регрессиях:
// счёт демо-людей до конца обоих мест, покачивание места с предложением открывает выбор
// профиля (T110aa-3), покачивание в списке возвращает на вход, кивок левого места при двух
// готовых местах входит вдвоём (T110aa-9). Зацепки — DriveDuoHead, демо-виды мест —
// DuoDemoMatchKind, как в Regression/DuoLoginHeadAnswersRegression.cs:212-237.
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Вход набора e2e вдвоём: duo-ритуал, выбор профиля места и возврат,
    /// вход кивком места; главное меню с duo и двумя именами.</summary>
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

        public bool Run()
        {
            window.ritualState.RitualDemo = true; // демо-ритуал (--ritual-demo, S71, T72b)
            window.duoLoginDemo = true; // демо-вход вдвоём, как у регрессии duo (WindowStartupGame.cs:62-66)
            DuoCount(DuoDemoMatchKind.RightSuggest); // правое место с предложением профиля
            walk.StepFact(PreGameScreen.Login, "жест", window.preGame.CurrentScreen == PreGameScreen.Login, "вход вдвоём открыт, счёт окончен");

            // покачивание места с предложением открывает выбор профиля этого места (T110aa-3)
            DuoShake(1);
            walk.StepFact(PreGameScreen.Profiles, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Profiles && window.duoSlotChoosing == 1,
                "выбор профиля правого места, место " + (window.duoSlotChoosing?.ToString(inv) ?? "нет"));

            // покачивание с «Кто играет» возвращает на вход вдвоём (Cancel шага DuoSlot, T111f4)
            walk.DriveShake();
            walk.StepFact(PreGameScreen.Login, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Login && window.preGame.LoginDuoMode,
                "возврат на вход вдвоём");

            DuoCount(DuoDemoMatchKind.Normal); // оба места с профилями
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

        /// <summary>Счёт мест до конца обоих (образец DuoLoginHeadAnswersRegression.cs:212-224).</summary>
        private void DuoCount(DuoDemoMatchKind kind)
        {
            window.windowLoginState.DuoDemoMatchKind = kind;
            window.ShowLogin();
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
