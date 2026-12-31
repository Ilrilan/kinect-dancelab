// ShotBeams (T111f8st1, вынесен из MainWindow.Startup.cs): показ экранов до игры,
// подведение демо-луча и заморозки часов для снимков состояний. Работает с окном,
// как водители снимков (Shots/PreGameShots.cs, Shots/GameScreenShots.cs).
// Дробление длинного файла (T111f8, правило размеров).
using System.Windows;

namespace DanceLab.Player
{
    /// <summary>Демо-лучи снимков состояний: ShowPreGame, подведение руки, заморозки часов.</summary>
    internal static class ShotBeams
    {
        internal static void Apply(MainWindow window, string? preGameState)
        {
            // game-duo и game-duo-lost уже в игре: попытка стартовала по R (T107e); карточку
            // записи поверх игры не показываем — game-duo-lost тоже игровой экран (T107f2);
            // pause-duo и final-duo — то же: пауза и итог ставятся к снимку поверх игры (T112z-e2)
            window.ShowPreGame(preGameState != "game-duo" && preGameState != "game-duo-lost"
                && preGameState != "two-views-duo" && preGameState != "pause-duo" && preGameState != "final-duo");
            if (preGameState == "gesture-point")
            {
                // снимок жеста (S83, редакция 2): демо-человек ведёт руку на кнопку, потом часы жестов стоят
                window.shotDrivers.PreGame.ApplyGestureShot("Локинг");
            }

            if (preGameState == "styles-edge")
            {
                // снимок листания у края (S149, T110y1): рука демо-человека за правым краем
                // на высоте полосы (0,856 H); индикатор «›» с заполнением 0,5 окно ставит напрямую
                window.shell.UpdateLayout();
                window.DriveGestures(window.GesturePointAt(1.06 * window.shell.ActualWidth, 0.856 * window.shell.ActualHeight), 9);
                window.preGame.SetPageIndicator(true, false, 0.5, 0.0);
                window.gesturesFrozen = true;
            }

            if (preGameState == "scene-check")
            {
                // снимок быстрой проверки сцены (scene S119, T109s): демо-луч на подсвеченной
                // точке макета (макет на колонках 1-4, T109t4), потом часы жестов и проверки стоят
                window.shell.UpdateLayout();
                var checkMock = window.preGame.SceneCheckViewRect();
                var (su, sv) = SceneCheckFeature.SceneCheckPoints[0];
                var aimX = checkMock.IsEmpty ? su * window.shell.ActualWidth : checkMock.Left + (su * checkMock.Width);
                var aimY = checkMock.IsEmpty
                    ? (1.0 - sv) * window.shell.ActualHeight
                    : checkMock.Top + ((1.0 - sv) * checkMock.Height);
                window.DriveGestures(window.GesturePointAt(aimX, aimY), 9);
                window.gesturesFrozen = true;
            }

            if (preGameState == "scene-setup")
            {
                // снимок полной настройки (scene S119, T110s2): рука демо-человека
                // направлена на подсвеченную первую точку (центр игрового поля — та же
                // система координат, что у курсора жеста), потом часы жестов стоят
                window.shell.UpdateLayout();
                var (setupU, setupV) = SceneSetupState.Targets[0];
                window.DriveGestures(window.GesturePointAt(
                    setupU * window.shell.ActualWidth, (1.0 - setupV) * window.shell.ActualHeight), 9);
                window.gesturesFrozen = true;
            }

            if (preGameState == "scene-setup-place")
            {
                // снимок шага места (S128, T110af3b): часы настройки стоят — выдержка зоны
                // не тикает, подсказка остаётся, как её поставил BeginSceneSetupPlace
                window.gesturesFrozen = true;
            }

            if (preGameState == "scene-setup-low")
            {
                // снимок «Точность низка» (T110y3b): четыре прохода со смещением по
                // демо-лучам — после ShowPreGame, размеры площади известны; часы жестов
                // стоят — кадр стабилен
                window.DriveSceneSetupLowShot();
                window.gesturesFrozen = true;
            }

            if (preGameState == "scene-setup-done")
            {
                // снимок шага итога (S126, T110ac): часы жестов стоят — StepSceneSetup
                // не тикает и автоуход в меню через SceneSetupDoneSec не срабатывает
                window.gesturesFrozen = true;
            }

            if (preGameState == "voice-heard")
            {
                // снимок индикатора голоса (specs/player/voice-menu.md, S88, T82): фраза услышана, уровень 0.4
                window.voiceFrozen = true;
                window.preGame.SetVoice(VoiceStatus.Listening, 0.4, "услышал: старт");
            }

            if (preGameState == "tutorial-point" || preGameState == "tutorial-nod"
                || preGameState == "tutorial-sidearm" || preGameState == "tutorial-foot"
                || preGameState == "tutorial-hold"
                || preGameState == "tutorial-shake" || preGameState == "tutorial-stop")
            {
                // снимки обучения (S83, T78; T109ze; S157, T157 — шаги новых способов):
                // экран уже показан; наставник на 0.3 секунде показа, часы потом стоят
                window.shotDrivers.PreGame.ApplyTutorialShot(preGameState);
            }
        }
    }
}
