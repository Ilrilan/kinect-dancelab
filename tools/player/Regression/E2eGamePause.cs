// Regression/E2eGamePause.cs: часть «игра» набора e2e, фаза паузы (T112z-b2): экран
// положений жестом из меню паузы (camera, camera-view-pause), команда «ракурс N» из таблицы
// VoicePhraseTable закрывает экран в меню паузы, «два ракурса» и «один ракурс» голосом
// (число видов на паузе, настройка сохраняется сразу), «продолжить» с откатом и «сначала»
// голосом, скорость голосом («медленнее», «быстрее», «обычная скорость»). Ввод только
// жестами и голосом (E2eGameWalk.cs); после отказа шага путь продолжается с достижимого
// состояния: фаза показа выходит из попытки голосом «к трекам».
using System;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Фаза паузы части «игра»: экраны ракурсов меню паузы, число видов, продолжение,
    /// рестарт и скорость голосом; конец фазы это фаза показа (E2eGamePreview.cs).</summary>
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

            if (!await walk.VoiceGame("два ракурса", "two-views", "«два ракурса» ставит два вида на паузе",
                () => window.viewsFeature.ViewCount == 2 && window.secondViewPanel.Visibility == Visibility.Visible && window.paused))
            {
                return await RunPreviewPhase();
            }

            await walk.VoiceGame("один ракурс", "pause-menu", "«один ракурс» возвращает один вид (настройка сохраняется сразу)",
                () => window.viewsFeature.ViewCount == 1 && window.secondViewPanel.Visibility == Visibility.Collapsed
                    && window.paused && window.pauseMenuOpen);

            if (!await ContinueAfterStop())
            {
                return await RunPreviewPhase();
            }

            if (!await walk.VoiceGame("сначала", "play", "«сначала» перезапускает попытку с нуля",
                () => !window.paused && window.stage == Stage.Play && window.media.Position.TotalSeconds < 1.0))
            {
                return await RunPreviewPhase();
            }

            if (!await walk.VoiceGame("медленнее", "play", "«медленнее» даёт 0.5",
                () => Math.Abs(window.speedFactor - 0.5) <= 0.01))
            {
                return await RunPreviewPhase();
            }

            if (!await walk.VoiceGame("быстрее", "play", "«быстрее» даёт 1.0",
                () => Math.Abs(window.speedFactor - 1.0) <= 0.01))
            {
                return await RunPreviewPhase();
            }

            await walk.VoiceGame("обычная скорость", "play", "«обычная скорость» оставляет 1.0",
                () => Math.Abs(window.speedFactor - 1.0) <= 0.01);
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
    }
}
