// Shots/GameScreenShotsCarrier.cs — вторая часть GameScreenShots (T112z-e2, дробление по правилу
// размера файла: первая часть GameScreenShots.cs у самой границы 200 строк кода). Класс объявлен
// partial, обращения к членам окна — через window, как в первой части (T111f8sl35b).
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Носитель снимка и таймауты входа (T112z-e2, факты facts-shots-ladder.md,
    /// пункты 2-4): состояние носителя перед состояниями пауза/стоп-поза/показ задаётся явно,
    /// блок входа на таймаутах ставится явно в фазу TimedOut.</summary>
    internal sealed partial class GameScreenShots
    {
        // Состояния без плана, ждущие открытого носителя: шаги паузы ставят паузу и меню
        // только при MediaOk (GameScreenShots.cs:118, :229), preview ждёт игру с нуля
        // (GameScreenShots.cs:283-285). Хода им не нужно — ход ведёт план (T112z-e2-e,
        // замечание «а» первого контура: отдельный список состояний с ходом убран).
        private static readonly string[] WaitsForOpenCarrier = { "pause", "pause-menu", "gesture-pause", "preview" };

        /// <summary>Носитель к снимку открыт и идёт (T112z-e2, пункты 3-4 фактов; T112z-e2-d
        /// добавил game-duo-lost — у потери игрока носитель идёт, продукт его не останавливает):
        /// у записи без видео носитель — музыка, MediaOk ставит только событие MediaOpened
        /// (Features/CarrierEvents.cs:40) после загрузки записи (Features/RecordCardLoader.cs:164-165),
        /// лестница его не ждёт; состояния ставят паузу только при открытом носителе
        /// (GameScreenShots.cs:118, :157, :219, :234) — без него меню паузы, кнопка «Нет»
        /// и возобновление не срабатывают. Ход носителя ведёт план: ждут состояния с
        /// plan.CarrierRunning (T112z-e2-e, замечание «а» первого контура — отдельный список
        /// состояний с ходом убран). Без плана ждут открытия четыре состояния, чьи шаги ставят
        /// паузу и меню только при открытом носителе — у них плана нет (ShotGameStatePlan.Plan
        /// задаёт планы только трём состояниям). Ждём открытия, как лестница duo
        /// (Startup/StartupRecordShots.cs:108), и снимаем паузу явно: носитель в начале каждого
        /// снимка задан заново, не перенесён из прежнего состояния. Остальные состояния ведут
        /// носитель сами (start-gate держит на нуле, two-views и итоги остаются на паузе).
        /// Возврат: true — снимок можно делать; false — носитель не открылся за 15 с, напечатана
        /// строка отказа вида лестницы (matrix_shots.sh:86, :90) и снимок не делается
        /// (T112z-e2-e, замечание «б» — результат WaitFor не отбрасывается).</summary>
        private async Task<bool> WaitCarrierRunningForShot()
        {
            var state = window.opts.GameState;
            if (state == null)
            {
                return true; // --game-state нет: снимок без постановки состояния, носитель не ждём
            }

            var plan = ShotGameStatePlan.Plan(state);
            var wantRunning = plan?.CarrierRunning == true;
            if (!wantRunning && Array.IndexOf(WaitsForOpenCarrier, state) < 0)
            {
                return true; // состояние не ждёт носитель: ведёт его само по открытому носителю
            }

            var opened = await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));
            if (!opened)
            {
                Console.WriteLine("state " + state + ": FAIL носитель не открыт за 15 с, снимок не сделан");
                return false;
            }

            if (wantRunning && window.paused)
            {
                window.Checks.StagePlay(PlaySteps.Playing);
                window.media.Play(); // носитель идёт к моменту снимка, как у записи с видео
            }

            window.UpdatePlayButton();
            return true;
        }

        /// <summary>Таймауты входа показывают фазу TimedOut (T112z-e2, S63): последний шаг цикла
        /// лестницы завершает счёт событием без показа блока (Features/LoginSoloStep.cs:135-156),
        /// блок обновляет действие строки Login.RitualResult, когда координатор разберёт команду
        /// очереди уже после старта окна (Flow/PreGameFlow.cs:34-37, Input/UserInput.cs:74-76);
        /// кто возвращает экран к Waiting к моменту кадра (вид показа ShowLogin,
        /// Features/LoginEntryStep.cs:113-114, или действие перезапуска Login.RitualRestart,
        /// Features/LoginSoloStep.cs:181-192), по коду не подтверждено. Блок ставится явно из
        /// состояния лестницы, как у login-suggest (Startup/StartupLoginShots.cs:99-104):
        /// заголовок «Не получилось, повторим» (LoginBlockUpdater.cs:90-93), пояснение и кнопки
        /// таймаута (:113-118, :204-217).</summary>
        private void ShowLoginTimeoutForShot()
        {
            var state = window.opts.GameState;
            if (state != "login-timeout" && state != "login-timeout-new" && state != "ritual-timeout")
            {
                return;
            }

            window.preGame.SetRitual(window.ritualState.LastRitualState, window.ritualState.RitualMatch, string.Empty);
        }

        /// <summary>Применение плана состояния к окну (T112z-e2-d): входы те же, что в
        /// продукте — StagePlay (признаки хода выводятся из шага, C1c-1), SetPauseMenu (S103),
        /// остановка таймера отсчёта, остаток отсчёта нулевой — та же запись, что «ноль при
        /// входе в показ» (Features/AttemptFlowCommands.cs:98, AttemptRestart.cs:270),
        /// ShowCountdown — тот же вход, что у AttemptHudOps (Features/AttemptHudOps.cs:115),
        /// скрытие индикатора — тот же вызов, что у делегата hideStopPose (GameChrome.cs:172).
        /// Носитель «идёт» из плана подводит WaitCarrierRunningForShot: данных носителя здесь
        /// нет (T112z-e2-d, пункт 1).</summary>
        internal void ApplyPlan(ShotGameStatePlan plan)
        {
            window.Checks.StagePlay(plan.PlayStep); // шаг носителя: признаки паузы и меню выводятся из шага (C1c-1)
            window.SetPauseMenu(plan.PauseMenuOpen); // меню паузы по плану (S103)
            if (!plan.CountdownTicks)
            {
                window.countdownTimer.Stop(); // тики отсчёта остановлены: цифра не уползёт к снимку (T112z-e2-c)
            }

            if (plan.CountdownDigit is int digit)
            {
                window.debugPanel.CountdownText.Text = digit.ToString(CultureInfo.InvariantCulture);
                window.game.ShowCountdown(digit); // цифра задана явно (S57)
            }
            else
            {
                window.attemptFeature.CountdownRemaining = 0; // остаток отсчёта нулевой: отсчёта нет (T112z-e2-d)
                window.game.ShowCountdown(null); // цифра убрана тем же входом, что у AttemptHudOps (T112z-e5)
            }

            if (plan.StopPoseHold != ShotStopPoseHold.Idle)
            {
                window.ResetStopPoseTrackers(); // выдержка заново: пауза по позе к снимку не приходит (S101)
            }

            if (plan.StopPoseHold == ShotStopPoseHold.Frozen)
            {
                // Заморозка тика позы (T112z-e2-e): остаток отсчёта больше нуля при стоящих
                // тиках отсчёта (строка выше) даёт running = false (AttemptStopPoseOps.cs:101),
                // тик выходит рано (:104-107) и SetStopPoseHold не зовёт — скрытие защёлкнуто
                // до снимка при любом кадре в окне; пишется тем же членом, что остаток нулём
                // (:90) и вход «ноль при входе в показ» (Features/AttemptFlowCommands.cs:98).
                window.attemptFeature.CountdownRemaining = 1;
                window.game.SetStopPoseHold(false, 0); // индикатор скрыт тем же входом, что у продукта (GameChrome.cs:172)
            }
        }
    }
}
