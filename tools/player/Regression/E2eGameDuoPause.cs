// Regression/E2eGameDuoPause.cs: часть «игра» набора e2e вдвоём, фазы паузы и итогов
// (T112z-b2-b): поза остановки демо-кадром ставит паузу с меню и откатом, «два ракурса» и
// «один ракурс» голосом как в соло (E2eGamePause.cs); у записи без видео при двух видах
// состояние two-views-no-video: основной вид показан призраком, файла второй камеры нет.
// «продолжить» с откатом голосом, доигрывание записи до итогов вдвоём (две колонки с именами,
// DuoPlayFinalRegression.cs:66-75) и «к трекам» голосом с итогов. После отказа шага путь
// продолжается с достижимого состояния и без циклов: без паузы итоги достижимы доигрыванием,
// без продолжения попытка закрывается «к трекам» голосом.
using System;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Фазы паузы и итогов части «игра» вдвоём: два ракурса на паузе, продолжение,
    /// доигрывание до итогов вдвоём и возврат «к трекам» голосом.</summary>
    internal sealed partial class E2eGameDuo
    {
        /// <summary>Фаза паузы: поза остановки демо-кадром (пауза с меню и откатом), «два
        /// ракурса» и «один ракурс» голосом, «продолжить»; затем доигрывание до итогов.
        /// Отказ позы остановки: пауза недостижима, путь идёт к итогам доигрыванием.</summary>
        private async Task<bool> RunPausePhaseDuo()
        {
            var hold = window.settingsState.StopPoseParams.HoldSec;
            window.stopPoseDemoFrame = StopPoseDemo.Pose(); // поза остановки демо-кадром (E2ePreGameCard.cs:171)
            walk.Say("e2e: подмена среды: демо-кадр позы остановки: пауза ставится без сенсора");
            bool stopped;
            try
            {
                stopped = await walk.AwaitGame(() => window.paused && window.stopPoseRollback && window.pauseMenuOpen, hold + 2.0);
            }
            finally
            {
                // подмена снимается на всех путях, включая отказные (замечание 3 review-t112zb2b)
                window.stopPoseDemoFrame = null;
            }

            walk.StepGame("stop-pose", "жест", stopped, "поза остановки: пауза с меню и откатом", null,
                "демо-кадр позы остановки, предел " + Sec(hold + 2.0) + ": удержание позы по настройкам + 2 с");
            if (!stopped)
            {
                return await RunFinalTailDuo(); // пауза не встала: итоги достижимы доигрыванием
            }

            var novideo = !window.carrierState.VideoOk;
            await walk.VoiceGame("два ракурса", TwoViewsState(novideo), "«два ракурса» ставит два вида на паузе",
                TwoViewsFact(2, menuOpen: false), 5.0, TwoViewsNote(novideo));
            await walk.VoiceGame("один ракурс", "pause-menu", "«один ракурс» возвращает один вид (настройка сохраняется сразу)",
                TwoViewsFact(1, menuOpen: true), 5.0, novideo ? "two-views-no-video: основной вид остаётся призраком" : null);

            var resume = await walk.VoiceGame("продолжить", "play", "«продолжить» с откатом: «Приготовиться» и танец",
                () => !window.paused && !window.resumeCountdown, 5.0,
                "предел 5 с: отсчёт «Приготовиться» 3 с по спеке + 2 с");
            if (!resume)
            {
                await walk.VoiceGame("к трекам", "Menu", "«к трекам» голосом выходит из попытки",
                    () => window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.Menu);
                return false; // танец не продолжился: итоги недостижимы
            }

            // T112z-r5-d: пассивная проверка скорости, как в соло (E2eGamePause.cs:83): «медленнее»
            // подаётся на карточке записи до «старта», во время игры микрофон не слушает,
            // ничего не подаётся, только отметка в журнале шага.
            var cardSpeed = Math.Abs(window.speedFactor - 0.5) <= 0.01;
            walk.StepGame("play", "голос", cardSpeed, "«медленнее» даёт 0.5",
                "скорость попытки не 0.5, перенос с карточки (S92)");

            return await RunFinalTailDuo();
        }

        /// <summary>Итоги вдвоём и возврат: запись доигрывает до конца, итог с двумя колонками
        /// имён игроков (DuoPlayFinalRegression.cs:66-75), «к трекам» голосом с итогов.</summary>
        private async Task<bool> RunFinalTailDuo()
        {
            var duration = window.TrackDurationSec();
            var limit = E2eGame.TrackLimitSec(duration, window.speedFactor); // как в соло (E2eGame.cs:245)
            var final = await walk.AwaitGame(() => window.finalShown
                && window.game.DuoColumnName(0) == window.duoPlayers[0].Name
                && window.game.DuoColumnName(1) == window.duoPlayers[1].Name, limit);
            walk.StepGame("final", "запись", final, "запись доиграла до итогов вдвоём: две колонки с именами игроков", null,
                "предел " + Sec(limit) + ": доигрывание записи с множителем скорости + 2 с");
            if (!final)
            {
                return false; // итоги не достигнуты: «к трекам» с итогов недостижим
            }

            return await walk.VoiceGame("к трекам", "Menu", "«к трекам» голосом с итогов вдвоём",
                () => window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.Menu);
        }

        /// <summary>Имя состояния шага числа видов: вдвоём при двух видах это two-views-duo,
        /// у записи без видео two-views-no-video (основной вид призрак, второго файла нет).</summary>
        private string TwoViewsState(bool novideo)
        {
            return novideo ? "two-views-no-video" : "two-views-duo";
        }

        /// <summary>Факт числа видов на паузе: панель второго вида и меню паузы; у записи без
        /// видео (two-views-no-video) основной вид показан призраком и файла второй камеры
        /// нет (DuoNoVideoRegression.cs:88-91: media2 закрыт, второй призрак виден).</summary>
        private Func<bool> TwoViewsFact(int count, bool menuOpen)
        {
            var novideo = !window.carrierState.VideoOk;
            return () => window.viewsFeature.ViewCount == count
                && window.secondViewPanel.Visibility == (count == 2 ? Visibility.Visible : Visibility.Collapsed)
                && window.paused && (!menuOpen || window.pauseMenuOpen)
                && (!novideo || (window.ghostPanel.Visibility == Visibility.Visible
                    && window.videoPanel.Visibility == Visibility.Collapsed
                    && (count != 2 || (window.media2.Visibility == Visibility.Collapsed
                        && !window.carrierState.Media2Ok
                        && window.secondGhost.Visibility == Visibility.Visible))));
        }

        /// <summary>Пометка шага «два ракурса» у записи без видео: состояние two-views-no-video.</summary>
        private string? TwoViewsNote(bool novideo)
        {
            return novideo ? "two-views-no-video: основной вид призрак, второго файла камеры нет" : null;
        }
    }
}
