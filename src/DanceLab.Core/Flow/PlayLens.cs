// T111f3b0: правило чтения шага ступени Play по значениям флагов хода — линза
// (specs/player/trial-play-states.md, «Правило чтения шага по сегодняшним полям (линза, этапы b)»).

namespace DanceLab.Core.Flow
{
    /// <summary>
    /// Значения флагов хода танца в том виде, в каком окно читает их из фичи попытки
    /// и вида; запись собирает окно, сама линза — без WPF и окна.
    /// </summary>
    /// <param name="PreviewMode">Показ записи (S106).</param>
    /// <param name="FinalShown">Итоги показаны (T20, S28).</param>
    /// <param name="StartGate">Ожидание начальной позы (S104).</param>
    /// <param name="CountdownRemaining">Секунды отсчёта попытки; ноль и меньше — отсчёта нет.</param>
    /// <param name="ResumeCountdown">Отсчёт после паузы с откатом: «приготовиться», три секунды (S102).</param>
    /// <param name="Paused">Носитель на паузе.</param>
    /// <param name="PauseViewsOpen">Экран «Ракурсы эталона» открыт (S148).</param>
    /// <param name="PauseCameraOpen">Экран положений открыт (S146, S148).</param>
    /// <param name="PauseMenuOpen">Меню паузы открыто (S103).</param>
    /// <param name="StopPoseRollback">Отметка отката к начальной позе (S102): у строк паузы даёт суффикс .Stop.</param>
    public readonly record struct PlayFlags(
        bool PreviewMode,
        bool FinalShown,
        bool StartGate,
        double CountdownRemaining,
        bool ResumeCountdown,
        bool Paused,
        bool PauseViewsOpen,
        bool PauseCameraOpen,
        bool PauseMenuOpen,
        bool StopPoseRollback);

    /// <summary>
    /// Правило чтения шага по сегодняшним полям (контракт trial-play-states.md): десять строк,
    /// порядок проверки сверху вниз, первая подошедшая строка даёт шаг; для строк 7–10
    /// <see cref="PlayFlags.StopPoseRollback"/> даёт суффикс <see cref="PlaySteps.StopSuffix"/>.
    /// До T111f3c1 координатор читает по нему шаг; после — сверка «шаг = линза(поля)»
    /// и вычисление шага на программных входах.
    /// </summary>
    public static class PlayLens
    {
        /// <summary>Шаг ступени Play по значениям флагов хода: первая подошедшая строка правила.</summary>
        public static string StepOf(PlayFlags flags)
        {
            string step;
            if (flags.PreviewMode)
            {
                step = PlaySteps.Preview;
            }
            else if (flags.FinalShown)
            {
                step = PlaySteps.Final;
            }
            else if (flags.StartGate)
            {
                step = PlaySteps.WaitStartPose;
            }
            else if (flags.CountdownRemaining > 0 && flags.ResumeCountdown)
            {
                step = PlaySteps.Prepare;
            }
            else if (flags.CountdownRemaining > 0)
            {
                step = PlaySteps.Countdown;
            }
            else if (!flags.Paused)
            {
                step = PlaySteps.Playing;
            }
            else if (flags.PauseViewsOpen)
            {
                step = PlaySteps.PauseViews;
            }
            else if (flags.PauseCameraOpen)
            {
                step = PlaySteps.PauseCamera;
            }
            else if (flags.PauseMenuOpen)
            {
                step = PlaySteps.PauseMenu;
            }
            else
            {
                step = PlaySteps.Paused;
            }

            return flags.StopPoseRollback && PlaySteps.IsPauseStep(step) ? PlaySteps.WithStop(step) : step;
        }
    }
}
