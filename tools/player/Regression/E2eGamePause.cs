// Regression/E2eGamePause.cs: часть «игра» набора e2e, фаза паузы (T112z-b2): экран
// положений жестом из меню паузы (camera, camera-view-pause), команда «ракурс N» из таблицы
// VoicePhraseTable закрывает экран в меню паузы, «два ракурса» и «один ракурс» голосом
// (число видов на паузе, настройка сохраняется сразу), «продолжить» с откатом и «сначала»
// голосом, пассивная проверка скорости: 0,5 задаётся «медленнее» на карточке записи,
// здесь «быстрее» и «обычная скорость» её не меняют. Ввод только
// жестами и голосом (E2eGameWalk.cs); после отказа шага путь продолжается с достижимого
// состояния: фаза показа выходит из попытки голосом «к трекам».
using System;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Фаза паузы части «игра»: экраны ракурсов меню паузы, число видов, продолжение,
    /// рестарт и пассивная проверка скорости (0,5 задаётся на карточке записи);
    /// конец фазы это фаза показа (E2eGamePreview.cs).</summary>
    internal sealed partial class E2eGame
    {
        /// <summary>Фаза паузы: шаги из меню паузы после позы остановки. Отказ шага не
        /// останавливает фазу: следующий идёт с достижимого состояния, конец всегда в фазе
        /// показа (RunPreviewPhase выходит из попытки сам).</summary>
        private async Task<bool> RunPausePhase()
        {
            var cameraRoot = window.game.PauseMenuRoot;
            var camera = cameraRoot == null ? null : walk.GameButton("Ракурс", cameraRoot);
            if (camera == null)
            {
                // замечание 3 review-t112zb2: меню паузы или кнопки нет: строка отказа, путь продолжается
                walk.StepGame("camera", "жест", false, "«Ракурс» меню паузы открывает экран положений",
                    "кнопки «Ракурс» нет");
                return await RunPreviewPhase();
            }

            if (!await walk.GesturePressGame(camera, "camera",
                    "«Ракурс» меню паузы открывает экран положений (camera-view-pause)",
                    () => window.game.PauseCameraOpen && window.paused))
            {
                return await RunPreviewPhase();
            }

            if (!await walk.VoiceGame("ракурс пять", "pause-menu", "«ракурс пять» закрывает экран положений в меню паузы",
                () => !window.game.PauseCameraOpen && window.pauseMenuOpen && window.viewsFeature.CurrentCamera == "c05"))
            {
                return await RunPreviewPhase();
            }

            // запись без видео (сочетание novideo): при двух видах состояние
            // two-views-no-video, основной вид показан призраком, файла второй камеры нет
            var novideo = !window.carrierState.VideoOk;
            if (!await walk.VoiceGame("два ракурса", novideo ? "two-views-no-video" : "two-views",
                "«два ракурса» ставит два вида на паузе",
                () => window.viewsFeature.ViewCount == 2 && window.secondViewPanel.Visibility == Visibility.Visible
                    && window.paused && (!novideo || SoloNoVideoTwoViews()),
                5.0, novideo ? "two-views-no-video: основной вид призрак, второго файла камеры нет" : null))
            {
                return await RunPreviewPhase();
            }

            await walk.VoiceGame("один ракурс", "pause-menu", "«один ракурс» возвращает один вид (настройка сохраняется сразу)",
                () => window.viewsFeature.ViewCount == 1 && window.secondViewPanel.Visibility == Visibility.Collapsed
                    && window.paused && window.pauseMenuOpen
                    && (!novideo || window.videoPanel.Visibility == Visibility.Collapsed),
                5.0, novideo ? "two-views-no-video: основной вид остаётся призраком" : null);

            if (!await ContinueAfterStop())
            {
                return await RunPreviewPhase();
            }

            if (!await walk.VoiceGame("сначала", "play", "«сначала» перезапускает попытку с нуля",
                () => !window.paused && window.stage == Stage.Play && window.media.Position.TotalSeconds < 1.0))
            {
                return await RunPreviewPhase();
            }

            // T112z-r5-b, S92 (specs/player/voice-menu.md:39): «медленнее» подаётся на
            // карточке записи до «старта» (E2ePreGameCard.RunVoice), во время игры
            // микрофон не слушает; здесь проверка переноса скорости попытки: карточка
            // пишет speedFactor окна (RecordCardSpeed.cs:100, MainWindow.Card.cs:56),
            // игра берёт его при входе (MainWindow.ModeView.cs:94, game.SetSpeed).
            var cardSpeed = Math.Abs(window.speedFactor - 0.5) <= 0.01;
            walk.StepGame("play", "голос", cardSpeed, "«медленнее» даёт 0.5",
                "скорость попытки не 0.5, перенос с карточки (S92)");
            if (!cardSpeed)
            {
                return await RunPreviewPhase();
            }

            if (!await walk.VoiceGame("быстрее", "play", "«быстрее» на Play скорость не меняет",
                () => Math.Abs(window.speedFactor - 0.5) <= 0.01))
            {
                return await RunPreviewPhase();
            }

            await walk.VoiceGame("обычная скорость", "play", "«обычная скорость» на Play скорость не меняет",
                () => Math.Abs(window.speedFactor - 0.5) <= 0.01);
            return await RunPreviewPhase();
        }

        /// <summary>«продолжить» с паузы после позы: откат к моменту начала позы и отсчёт
        /// «Приготовиться» 3 с (S102), затем танец; предел: отсчёт по спеке + 2 с.</summary>
        private async Task<bool> ContinueAfterStop()
        {
            return await walk.VoiceGame("продолжить", "play", "«продолжить» с откатом: «Приготовиться» и танец",
                () => !window.paused && !window.resumeCountdown, 5.0,
                "предел 5 с: отсчёт «Приготовиться» 3 с по спеке + 2 с");
        }

        /// <summary>Факт two-views-no-video у записи без видео (соло): основной вид показан
        /// призраком, файла второй камеры нет (DuoNoVideoRegression.cs:88-91: media2 закрыт,
        /// второй призрак виден).</summary>
        private bool SoloNoVideoTwoViews()
        {
            return window.ghostPanel.Visibility == Visibility.Visible
                && window.videoPanel.Visibility == Visibility.Collapsed
                && window.media2.Visibility == Visibility.Collapsed
                && !window.carrierState.Media2Ok
                && window.secondGhost.Visibility == Visibility.Visible;
        }
    }
}
