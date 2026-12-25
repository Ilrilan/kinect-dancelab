// StartupDuoShots (T111f8st2, вынесен из MainWindow.Startup.cs): ветки лестницы ApplyStartup
// для снимков входа вдвоём — login-duo, login-duo-confirm, login-duo-result.
// Тела веток перенесены слово в слово, обращения к членам окна — через window.
using DanceLab.Core.Profiles;
using DuoDemoMatchKind = PlayerTrial.MainWindow.DuoDemoMatchKind;

namespace PlayerTrial
{
    /// <summary>Состояния снимков входа вдвоём (trial-duel, trial-duel-change): лестница ApplyStartup.</summary>
    internal static class StartupDuoShots
    {
        internal static bool Apply(MainWindow window, string preGameState)
        {
            if (preGameState == "login-duo")
            {
                // снимок входа вдвоём (trial-duel, S12, T107c): два демо-человека, прогон шагом
                // 1/30 с без задержек до середины счёта 1, потом часы стоят
                window.ritualDemo = true;
                window.duoLoginDemo = true;
                window.ShowLogin();
                var step = 1.0 / 30.0;
                for (var spent = 0.0; spent < window.ritualLeader.DurationSec + RitualDemo.LagSec + RitualTracker.SettleSec; spent += step)
                {
                    window.StepRitualDuo(step);
                    if (window.duoRitualState[0].Phase == RitualPhase.ArmsOut && window.duoRitualState[0].Progress01 >= 0.5)
                    {
                        break; // снимок на середине счёта 1 (S71); граница от констант (T110v)
                    }
                }

                window.ritualFrozen = true;
                return true;
            }
            else if (preGameState == "login-duo-confirm")
            {
                // снимок вопроса «Играем вдвоём?» (trial-duel-change, T110z1, S16): демо
                // ритуала с двумя демо-людьми зацепкой LoginDemoPeople, экран входа, тик
                // входа напрямую (UpdateLoginMode + StepRitual, как у состояний ритуала S71)
                // без общего UpdateRitual — вопрос показан, счёт одного не идёт, часы стоят
                window.ritualDemo = true;
                window.LoginDemoPeople = 2;
                window.ShowLogin();
                window.UpdateLoginMode(0.0);
                window.StepRitual(1.0 / 30.0);
                window.ritualFrozen = true;
                return true;
            }
            else if (preGameState == "login-duo-result")
            {
                // снимок результата входа вдвоём (trial-duel, раздел 5, T107c2): демо-прогон
                // до конца счёта в варианте «правый без совпадения» — слева «Аня», справа
                // «выберите профиль» с кнопками, потом часы стоят
                window.ritualDemo = true;
                window.duoLoginDemo = true;
                window.duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                window.ShowLogin();
                var step = 1.0 / 30.0;
                for (var spent = 0.0; spent < window.RitualDemoLimitSec; spent += step)
                {
                    window.StepRitualDuo(step);
                    if (window.duoRitualFinished[0] && window.duoRitualFinished[1])
                    {
                        break; // оба закончили счёт; граница от констант (T110v)
                    }
                }

                window.ritualFrozen = true;
                return true;
            }

            return false;
        }
    }
}
