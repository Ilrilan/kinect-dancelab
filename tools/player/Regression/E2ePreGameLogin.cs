// Regression/E2ePreGameLogin.cs — часть «до игры» набора e2e, вход (T112z-b1,
// specs/player/arch-critic-t109-change.md, секция T112z): демо-ритуал входа, как
// в PreGameLoginRegression (RitualDemo, ShowLogin, StepRitual до Done, вход по
// приветствию), главное меню. Тела шагов по образцу Regression/PreGameLoginRegression.cs:52-126.
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Вход набора e2e соло: демо-ритуал до Done и вход по приветствию,
    /// главное меню; строка шага и отказ останавливают набор (бриф T112z-b1, пункт 5).</summary>
    internal sealed class E2ePreGameLogin
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;

        public E2ePreGameLogin(MainWindow window, E2eWalk walk, CultureInfo inv)
        {
            this.window = window;
            this.walk = walk;
        }

        public bool Run()
        {
            window.ritualState.RitualDemo = true; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
            window.ShowLogin();
            window.shell.UpdateLayout();
            walk.StepFact(PreGameScreen.Login, "жест", window.preGame.CurrentScreen == PreGameScreen.Login, "экран входа открыт");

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
                + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));
            if (!ok)
            {
                walk.EnsureMenu();
            }

            return ok;
        }
    }
}
