// Regression/E2ePreGameLogin.cs — часть «до игры» набора e2e, вход (T112z-b1, довесок
// b1-b): ShowLogin один раз в начале набора (бриф b1-b, пункт 1), блок «Играем вдвоём?»
// с ответом «нет» голосом и возврат к одиночному входу (пункт 9), демо-ритуал до Done
// и вход по приветствию, главное меню. Тела шагов по образцу
// Regression/PreGameLoginRegression.cs:52-126.
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Вход набора e2e соло: блок «Играем вдвоём?», демо-ритуал до Done и вход
    /// по приветствию, главное меню; отказ входа останавливает набор (бриф T112z-b1, пункт 5).</summary>
    internal sealed class E2ePreGameLogin
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;

        public E2ePreGameLogin(MainWindow window, E2eWalk walk)
        {
            this.window = window;
            this.walk = walk;
        }

        public async Task<bool> Run()
        {
            window.ritualState.RitualDemo = true; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
            window.duoLoginDemo = false; // вопрос «Играем вдвоём?» показывают на одиночном входе (T110z1)
            window.SwitchLoginMode(toDuo: false); // старт с одиночного входа: отказ и вопрос сброшены (DuoLoginConfirmRegression.cs:43-44)
            window.ShowLogin();
            window.shell.UpdateLayout();
            walk.StepFact(PreGameScreen.Login, "жест", window.preGame.CurrentScreen == PreGameScreen.Login, "экран входа открыт");

            // «Играем вдвоём?»: подмена числа людей демо-сенсора и ответ «нет» голосом
            // (бриф T112z-b1-b, пункт 9); отказ блока не останавливает соло-вход
            await new E2ePreGameDuoAsk(window, walk).Run(answerDuo: false);
            window.shell.UpdateLayout();

            var done = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !done; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0); // счёт ритуала идёт телом демо-человека
                done = window.ritualState.LastRitualState.Phase == RitualPhase.Done;
            }

            // вход выполняется сам по приветствию (S60, S61; PreGameLoginRegression.cs:114-120)
            for (var spent = 0.0; spent < 2.5 && window.preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
            }

            window.ritualState.RitualDemo = false;
            window.shell.UpdateLayout();
            var ok = window.preGame.CurrentScreen == PreGameScreen.Menu && window.profiles.Current != null;
            walk.StepFact(PreGameScreen.Menu, "жест", ok, "вход демо-ритуалом, профиль "
                + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"),
                ok ? null : NotEnteredReason());
            if (!ok)
            {
                walk.EnsureMenu();
            }

            return ok;
        }

        /// <summary>Причина незавершённого входа (бриф T112z-b1-c): счёт не окончен за предел,
        /// исход счёта не доставлен или фактический экран; на меню без профиля причины нет —
        /// экран совпал, отказ в профиле.</summary>
        private string? NotEnteredReason()
        {
            if (window.ritualState.LastRitualState.Phase != RitualPhase.Done)
            {
                return "счёт не окончен за " + window.RitualDemoLimitSec.ToString("0.#", CultureInfo.InvariantCulture) + " с";
            }

            if (window.preGame.CurrentScreen == PreGameScreen.Login)
            {
                return "исход счёта не доставлен";
            }

            return window.preGame.CurrentScreen == PreGameScreen.Menu ? null : "экран " + window.preGame.CurrentScreen;
        }
    }
}
