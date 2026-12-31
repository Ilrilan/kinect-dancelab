// Shots/GameScreenShotsCarrier.cs — вторая часть GameScreenShots (T112z-e2, дробление по правилу
// размера файла: первая часть GameScreenShots.cs у самой границы 200 строк кода). Класс объявлен
// partial, обращения к членам окна — через window, как в первой части (T111f8sl35b).
using System;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Носитель снимка и таймауты входа (T112z-e2, факты facts-shots-ladder.md,
    /// пункты 2-4): состояние носителя перед состояниями пауза/стоп-поза/показ задаётся явно,
    /// блок входа на таймаутах ставится явно в фазу TimedOut.</summary>
    internal sealed partial class GameScreenShots
    {
        /// <summary>Носитель к снимку открыт и идёт (T112z-e2, пункты 3-4 фактов): у записи без
        /// видео носитель — музыка, MediaOk ставит только событие MediaOpened
        /// (Features/CarrierEvents.cs:40) после загрузки записи (Features/RecordCardLoader.cs:164-165),
        /// лестница его не ждёт; состояния ставят паузу только при открытом носителе
        /// (GameScreenShots.cs:107, :146, :180, :195, :220) — без него меню паузы, кнопка «Нет»
        /// и возобновление не срабатывают. Ждём открытия, как лестница duo
        /// (Startup/StartupRecordShots.cs:104), и снимаем паузу явно: носитель в начале каждого
        /// снимка задан заново, не перенесён из прежнего состояния. Остальные состояния ведут
        /// носитель сами (start-gate держит на нуле, two-views и итоги остаются на паузе).</summary>
        private async Task WaitCarrierRunningForShot()
        {
            var state = window.opts.GameState;
            if (state != "pause" && state != "pause-menu" && state != "gesture-pause"
                && state != "stop-pose" && state != "preview")
            {
                return;
            }

            await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));
            if (window.carrierState.MediaOk && window.paused)
            {
                window.Checks.StagePlay(PlaySteps.Playing);
                window.media.Play(); // носитель идёт к моменту снимка, как у записи с видео
            }

            window.UpdatePlayButton();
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
    }
}
