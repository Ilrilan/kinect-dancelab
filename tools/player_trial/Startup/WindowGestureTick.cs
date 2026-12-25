// Startup/WindowGestureTick.cs — тик жестов окна (T111f8in3): тело UpdateGestures() из
// MainWindow.Input.cs перенесено слово в слово; в окне остаётся переходник одной строкой.
// Члены окна читаются через параметр window, статические члены окна — через MainWindow.
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>
    /// Тик жестов окна (T111f8in3): курсор, цели, удержания и вызовы фич за тик;
    /// состояние тика остаётся полями окна (в процессе тестов окон несколько).
    /// </summary>
    internal static class WindowGestureTick
    {
        /// <summary>Пустой список целей (S121, T110b): вход-вопрос подаёт его в Step — курсора
        /// и ореолов нет, кивок и покачивание считаются.</summary>
        private static readonly IReadOnlyList<GestureTarget> NoGestureTargets = new GestureTarget[0];

        /// <summary>
        /// Тик жестов (S72-S77): в игровом оформлении на экранах до трека, где разрешены жесты, и на паузе
        /// без отсчёта попытки и без итоговой карточки; иначе слой пуст.
        /// </summary>
        internal static void Update(MainWindow window)
        {
            if (window.gesturesFrozen)
            {
                return; // часы жестов стоят: слой остаётся как нарисован (снимки состояний, S83)
            }

            var screen = window.stage == Stage.PreGame ? window.preGame.CurrentScreen : (PreGameScreen?)null;
            if (screen != window.gestureScreen)
            {
                window.gestureScreen = screen;
                window.gestures.Reset(); // при смене экрана курсор и кольцо начинаются заново
                window.edgePager.Reset(); // листание у края: при входе на экран взвод и прогресс заново (S149)
            }

            var preGameRoot = window.stage == Stage.PreGame ? window.preGame.GestureRoot : null;
            // пауза и итоговая карточка (S151, T110y4): слой жестов работает и на итогах —
            // цели даёт CollectPauseGestureTargets (первой проверкой — полоса итогов)
            var onPause = window.stage == Stage.Play && window.paused && window.countdownRemaining <= 0;
            if (!window.gestures.Enabled || window.settingsState.UiMode != UiMode.Game || (preGameRoot == null && !onPause))
            {
                // Вход после ритуала (S121, T110b): на экране-вопросе кивок и покачивание считаются
                // без курсора и целей; перечень шагов-вопросов входа ведёт VoiceQuestionStep
                // (T111f4, поправка 25.12.2026 11:20: пара ответов вида на входе снята);
                // целей нет и в остальных случаях — жесты стоят
                if (window.gestures.Enabled && window.settingsState.UiMode == UiMode.Game && window.stage == Stage.PreGame
                    && window.preGame.CurrentScreen == PreGameScreen.Login
                    && MainWindow.VoiceQuestionStep(PreGameScreen.Login, window.stepReaders.Read(PreGameScreen.Login)))
                {
                    var loginPose = window.gestureDemoPose ?? window.NearestPoseForGestures();
                    window.gestures.Step(1.0 / 30.0, loginPose,
                        NoGestureTargets, window.shell.ActualWidth, window.shell.ActualHeight, null);
                }
                else
                {
                    window.gestures.Reset();
                }

                window.gestureOverlay.Clear(); // слой поверх остаётся пустым: курсора на вопросе нет (S121)
                return;
            }

            var targets = preGameRoot != null ? window.CollectGestureTargets(preGameRoot) : window.CollectPauseGestureTargets();
            var sceneSetupScreen = window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.SceneSetup;
            var sceneCheckScreen = window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.SceneCheck;
            var pointsStep = sceneSetupScreen && window.sceneSetupState.Stage == SceneSetupStage.Points;
            var cursorHidden = pointsStep || sceneCheckScreen; // курсор спрятан: шаг показов настройки (S112, T110s2) и проверка сцены (S114, T110s3)
            var screenPlane = cursorHidden
                ? null // руку читает трекер настройки/проверки, кивок и покачивание работают
                : sceneSetupScreen && window.sceneSetupState.SceneSetupSolved != null
                    ? window.sceneSetupState.SceneSetupSolved // решённый экран приоритетен: точная поправка (T109t3) — только на экране полной настройки (S122: «на шагах после решённого прохода приоритетен решённый экран настройки»)
                    : window.GestureScreenPlane(); // прочие экраны до игры, включая полную настройку до решённого прохода (S122, T110ab): сохранённый экран, иначе экран по предположению, иначе демо-сцена в отладке и регрессиях
            if (screenPlane == null)
            {
                // Плоскости нет — сцены нет (S115, T110b), шаг показов (S112, T110s2) или
                // проверка сцены (S114, T110s3): кивок и покачивание считаются, курсора и ореолов нет
                var noPlanePose = window.gestureDemoPose ?? window.NearestPoseForGestures();
                window.gestures.Step(1.0 / 30.0, noPlanePose,
                    targets, window.shell.ActualWidth, window.shell.ActualHeight, null);
                window.gestureOverlay.Clear();
                if (!cursorHidden && window.status.Text != MainWindow.GestureSceneMissingText)
                {
                    window.SetStatus(MainWindow.GestureSceneMissingText);
                }

                return;
            }


            var gesturePose = window.gestureDemoPose ?? window.NearestPoseForGestures();
            window.gestures.Step(
                1.0 / 30.0, gesturePose, targets,
                window.shell.ActualWidth, window.shell.ActualHeight, screenPlane);
            if (window.gestures.CursorVisible)
            {
                window.gestureOverlay.SetCursor(window.gestures.CursorX, window.gestures.CursorY); // курсор строго под рукой (S73)
                var selected = -1;
                for (var i = 0; i < targets.Count; i++)
                {
                    if (ReferenceEquals(targets[i].Element, window.gestures.ActiveElement))
                    {
                        selected = i;
                        break;
                    }
                }

                window.gestureOverlay.ShowHalos(targets, selected); // ореолы всех целей, выбранный горит ярче (S95)
                // заполнение удержания на цели (S154, T154a): рисует GestureOverlay по
                // состоянию контроллера — единственная строка связи, остальное в оверлее
                window.gestureOverlay.SetHold(targets, window.gestures.HoldTarget, window.gestures.HoldProgress);
            }
            else
            {
                window.gestureOverlay.Clear();
            }

            window.UpdateEdgePager(screen); // листание у края листаемых экранов, индикатор каждый тик (S149, T110y2)

            // список экранов на переразбивку (specs/player/trial-gesture-targets.md, S99, T109g):
            // в регрессии окно пишет в строку состояния экраны, где зоны целей не помещаются;
            // сам слой работает по подрезанным зонам (контракт целей, раздел «Проба: слой жестов»)
            if (window.opts.Regress != null && window.gestures.CursorVisible && window.gestures.HaloBounds.Count > 0)
            {
                var zonesForFits = new Zone[window.gestures.HaloBounds.Count];
                for (var i = 0; i < zonesForFits.Length; i++)
                {
                    var halo = window.gestures.HaloBounds[i];
                    zonesForFits[i] = new Zone(halo.Left, halo.Top, halo.Width, halo.Height);
                }

                if (!ScreenFit.Fits(zonesForFits, window.shell.ActualHeight) && window.gestureFitsNote.Length == 0)
                {
                    window.gestureFitsNote = "Жесты: целей " + targets.Count.ToString(CultureInfo.InvariantCulture)
                        + ", зоны не помещаются: экран на переразбивку (S99)";
                    window.SetStatus(window.gestureFitsNote);
                }
                else if (ScreenFit.Fits(zonesForFits, window.shell.ActualHeight))
                {
                    window.gestureFitsNote = string.Empty;
                }
            }
        }
    }
}
