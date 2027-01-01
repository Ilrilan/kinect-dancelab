// Regression/PreGamePlaybackRegression.cs — сегмент «воспроизведение записи после карточки»
// прогона pregame (нарезка водителей регрессий, specs/player/architecture.md): жесты
// не читаются при отсчёте, пауза и её голосовые команды скорости, покачивание продолжает
// танец, меню паузы с жестом «К трекам» возвращает к экранам до трека, отладка F4 с той же
// записью, возврат в игру, полный экран F11. Основа из переноса T111f8sr; с T112z-r6
// отказ ZoneNodAim завершает только текущий шаг, последующие шаги выполняются;
// обращение к членам окна — через window, к журналу проверок — через checks,
// к проверкам интерфейса — через ui.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Сегмент «воспроизведение записи после карточки»: жесты при отсчёте не читаются,
    /// пауза, команды скорости на паузе, покачивание продолжает танец, меню паузы и «К трекам»
    /// жестом, отладка с той же записью, возврат в игру, полный экран
    /// (S72, S74-S76, S92, S103, S148, T77, T110y3d).</summary>
    internal sealed class PreGamePlaybackRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGamePlaybackRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        private string Tr() => ui.Tr();

        


        public async Task Run(PlayerSession? sessionBefore)
        {
                // 4b: во время отсчёта попытки и трека жесты не читаются (S72)
                var playSteps = window.gestures.StepCount;
                window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 5);
                checks.Assert(window.gestures.StepCount == playSteps, "во время отсчёта попытки и трека жесты не читаются",
                    "paused=" + window.paused + ", countdown=" + window.countdownRemaining + ", StepCount+" + (window.gestures.StepCount - playSteps).ToString(inv));

                // 5: на паузе удержание руки на «К трекам» ведёт назад к библиотеке (S72, S74-S75, T77), сенсор не перезапускается
                // отсчёт попытки закончился: на паузе жесты читаются (S72)
                await MainWindow.WaitFor(() => window.countdownRemaining <= 0, TimeSpan.FromSeconds(8));
                if (window.carrierState.MediaOk && !window.paused)
                {
                    window.journal?.Reason("регрессия"); // паузу ставит проверка напрямую: причина по контракту «Регрессии» (B7e)
                    window.media.Pause();
                    window.Checks.StagePlay(PlaySteps.Paused);
                    window.UpdatePlayButton();
                }

                // 5b: на паузе команды скорости не действуют (S92): «быстрее» скорость не меняет,
                // остаётся 1.0; нет модели или фикстуры — шаг пропущен
                var pauseFaster = MainWindow.VoiceFixturePath("быстрее");
                if (window.voice.ModelPresent && pauseFaster != null && File.Exists(pauseFaster))
                {
                    var pcm = MainWindow.ReadWavPcm16(pauseFaster);
                    window.voice.FeedFixture(pcm, pcm.Length);
                    await Task.Delay(1500); // команда пришла бы через очередь диспетчера
                    checks.Say("шаг=пауза-скорость speedFactor=" + window.speedFactor.ToString("0.0", inv));
                    checks.Assert(Math.Abs(window.speedFactor - 1.0) <= 0.01, "на паузе «быстрее» скорость не меняет",
                        "speedFactor=" + window.speedFactor.ToString("0.0", inv));
                }
                else
                {
                    checks.Say("шаг=пауза-скорость пропущен: нет модели или фикстуры");
                }

                // 5a: покачивание на паузе без открытого меню ракурса продолжает танец (S76, редакция 2)
                window.DriveGestures(GestureDemo.Stance(), 3);
                window.DriveGestures(GestureDemo.Shake(0.10), 5);
                window.DriveGestures(GestureDemo.Shake(-0.10), 15);
                checks.Assert(!window.paused, "покачивание на паузе продолжает танец",
                    "paused=" + window.paused + ", countdown=" + window.countdownRemaining);
                if (window.carrierState.MediaOk && !window.paused)
                {
                    window.journal?.Reason("регрессия"); // паузу ставит проверка напрямую: причина по контракту «Регрессии» (B7e)
                    window.media.Pause();
                    window.Checks.StagePlay(PlaySteps.Paused);
                    window.UpdatePlayButton();
                }

                // 5c: кивок на «К трекам» меню паузы при выбранном ореоле возвращает к экранам до
                // трека (S72, редакция 2; S103, S148 layout-gesture.md): пауза клавишей
                // открывает меню паузы, его кнопки — цели жеста, полосы HUD целей не имеют
                window.shell.UpdateLayout();
                if (window.carrierState.MediaOk && window.paused)
                {
                    window.SendKey(Key.Space); // снять прямую паузу шага 5a: продолжение с места ведёт автомат строкой Paused | Press PlayPause (C0)
                }

                await Task.Delay(200);
                window.SendKey(Key.Space); // пауза клавишей: меню паузы открыто (S103)
                await Task.Delay(300);
                checks.Assert(window.paused && window.pauseMenuOpen, "меню паузы открыто для жеста",
                    "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);
                var tracksButton = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "К трекам");
                checks.Assert(tracksButton != null, "кнопка «К трекам» меню паузы найдена для жеста",
                    "paused=" + window.paused + ", countdown=" + window.countdownRemaining);
                // прицел кивка — центр зоны без сдвига к свободному краю (T112z-e5-e): кивок
                // смещает курсор вверх, точка прицела обязана остаться в зоне цели с запасом
                var tracksNodOk = ui.ZoneNodAim(window.CollectPauseGestureTargets(), tracksButton!, "жесты-пауза",
                        out var tracksAimPoint, out var tracksZone);
                checks.Assert(tracksNodOk,
                    "зона «К трекам» вмещает кивок", "кнопка=К трекам, "
                    + PreGameUiChecks.NodAimText(tracksZone, tracksAimPoint, window.shell.ActualHeight));
                // отказ помощника завершает только текущий шаг (T112z-r6): отметка отказа
                // уже в checks.Assert выше, прицел NaN не подаётся, зависимые проверки
                // шага не выполняются, последующие шаги Run выполняются (T112z-e5-e-b)
                if (tracksNodOk)
                {
                    var tracksPointing = window.GesturePointAt(tracksAimPoint.X, tracksAimPoint.Y);
                    window.DriveGestures(tracksPointing, 10);
                    checks.Assert(ReferenceEquals(window.gestures.ActiveElement, tracksButton) && window.gestures.HasTarget,
                        "на паузе наведение выбирает «К трекам»",
                        "target=" + window.gestures.HasTarget);
                    window.DriveGestures(MainWindow.WithHeadShift(tracksPointing, 0.0, -0.10), 3);
                    checks.Assert(window.stage == Stage.PreGame, "кивок на «К трекам» возвращает к экранам до трека", "stage=" + window.stage
                        + ", " + PreGameUiChecks.NodAimText(tracksZone, tracksAimPoint, window.shell.ActualHeight,
                            window.gestures.CursorX, window.gestures.CursorY));
                    checks.Say("шаг=к-трекам stage=" + window.stage + " paused=" + window.paused + " session=" + (ReferenceEquals(window.session, sessionBefore) ? "тот же" : "другой"));
                    checks.Assert(window.stage == Stage.PreGame, "возврат на ступень PreGame", "stage=" + window.stage);
                    checks.Assert(window.paused, "видео на паузе", "paused=" + window.paused);
                    checks.Assert(window.preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + window.preGame.Root.Visibility);
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "«К трекам» открыло главное меню (S140)",
                        "screen=" + window.preGame.CurrentScreen);
                    checks.Assert(ReferenceEquals(window.session, sessionBefore), "сенсор не перезапускается",
                        "session=" + (ReferenceEquals(window.session, sessionBefore) ? "тот же" : "другой"));
                }

                // 6: F4 — отладка с загруженной записью
                window.SetUiMode(UiMode.Debug);
                checks.Say("шаг=отладка uiMode=" + window.settingsState.UiMode + " playRoot=" + window.hudShell.PlayRoot.Visibility + " track=" + Tr());
                checks.Assert(window.settingsState.UiMode == UiMode.Debug, "отладка включена", "uiMode=" + window.settingsState.UiMode);
                checks.Assert(window.hudShell.PlayRoot.Visibility == Visibility.Visible, "игровой корень показан в отладке", "playRoot=" + window.hudShell.PlayRoot.Visibility);
                checks.Assert(window.preGame.Root.Visibility == Visibility.Collapsed, "экраны до трека скрыты в отладке", "Root=" + window.preGame.Root.Visibility);
                checks.Assert(window.track != null, "запись осталась загруженной", "track=" + Tr());
                checks.Assert(window.opts.Seq == window.cardSeq, "запись та же", "seq=" + window.opts.Seq + ", cardSeq=" + window.cardSeq);

                // 7: возврат в игру попадает на ту же ступень
                window.SetUiMode(UiMode.Game);
                checks.Say("шаг=возврат-в-игру stage=" + window.stage + " Root=" + window.preGame.Root.Visibility);
                checks.Assert(window.stage == Stage.PreGame, "возврат в игру на ступень PreGame", "stage=" + window.stage);
                checks.Assert(window.preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + window.preGame.Root.Visibility);

                // 8: F11 переключает полный экран и обычное окно в обе стороны
                // (specs/player/fullscreen.md, S2): стиль, изменение размера и состояние окна,
                // после второго F11 ширина содержимого как до переключения
                window.shell.UpdateLayout();
                var contentWidthBefore = window.shell.ActualWidth;
                var contentHeightBefore = window.shell.ActualHeight;
                window.SendKey(Key.F11);
                window.shell.UpdateLayout();
                checks.Assert(window.WindowStyle == WindowStyle.None && window.ResizeMode == ResizeMode.NoResize
                        && window.WindowState == WindowState.Maximized,
                    "F11 включает полный экран",
                    "style=" + window.WindowStyle + ", resize=" + window.ResizeMode + ", state=" + window.WindowState);
                window.SendKey(Key.F11);
                window.shell.UpdateLayout();
                // фактический размер окна, как у реального пользователя (T110y3d): смена
                // состояния окна доезжает асинхронно, дальше шаги меряют площадь
                var windowRestored = await MainWindow.WaitFor(
                    () => Math.Abs(window.shell.ActualHeight - contentHeightBefore) <= 1.0,
                    TimeSpan.FromSeconds(3));
                checks.Assert(windowRestored, "повторный F11 вернул прежнюю высоту площади",
                    "высота " + window.shell.ActualHeight.ToString("0.0", inv)
                    + " против " + contentHeightBefore.ToString("0.0", inv));
                checks.Assert(window.WindowStyle == WindowStyle.SingleBorderWindow && window.ResizeMode == ResizeMode.CanResize
                        && window.WindowState == WindowState.Normal && Math.Abs(window.shell.ActualWidth - contentWidthBefore) <= 1.0,
                    "повторный F11 возвращает обычное окно той же ширины",
                    "style=" + window.WindowStyle + ", resize=" + window.ResizeMode + ", state=" + window.WindowState
                    + ", ширина " + window.shell.ActualWidth.ToString("0.0", inv)
                    + " против " + contentWidthBefore.ToString("0.0", inv));

                // тот же экран до игры при уменьшившемся окне: рамка следует за площадью
                // без смены экрана (T110y3d2)
                ui.AssertScreenFits("после полного экрана");
        }
    }
}
