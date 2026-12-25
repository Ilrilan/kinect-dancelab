// MainWindow.Input.cs — ввод: детекция и обработчики жестов, голос, мосты Legacy и RegisterFlowActions, SetUiMode, CancelRow.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IGameChecks
    {

        /// <summary>
        /// Тик жестов (S72-S77): в игровом оформлении на экранах до трека, где разрешены жесты, и на паузе
        /// без отсчёта попытки и без итоговой карточки; иначе слой пуст.
        /// </summary>
        internal void UpdateGestures() // internal: Regression/PreGameSceneDemos (К16-c)
        {
            if (gesturesFrozen)
            {
                return; // часы жестов стоят: слой остаётся как нарисован (снимки состояний, S83)
            }

            var screen = stage == Stage.PreGame ? preGame.CurrentScreen : (PreGameScreen?)null;
            if (screen != gestureScreen)
            {
                gestureScreen = screen;
                gestures.Reset(); // при смене экрана курсор и кольцо начинаются заново
                edgePager.Reset(); // листание у края: при входе на экран взвод и прогресс заново (S149)
            }

            var preGameRoot = stage == Stage.PreGame ? preGame.GestureRoot : null;
            // пауза и итоговая карточка (S151, T110y4): слой жестов работает и на итогах —
            // цели даёт CollectPauseGestureTargets (первой проверкой — полоса итогов)
            var onPause = stage == Stage.Play && paused && countdownRemaining <= 0;
            if (!gestures.Enabled || uiMode != UiMode.Game || (preGameRoot == null && !onPause))
            {
                // Вход после ритуала (S121, T110b): на экране-вопросе кивок и покачивание считаются
                // без курсора и целей; перечень шагов-вопросов входа ведёт VoiceQuestionStep
                // (T111f4, поправка 25.12.2026 11:20: пара ответов вида на входе снята);
                // целей нет и в остальных случаях — жесты стоят
                if (gestures.Enabled && uiMode == UiMode.Game && stage == Stage.PreGame
                    && preGame.CurrentScreen == PreGameScreen.Login
                    && VoiceQuestionStep(PreGameScreen.Login, stepReaders.Read(PreGameScreen.Login)))
                {
                    var loginPose = gestureDemoPose ?? NearestPoseForGestures();
                    gestures.Step(1.0 / 30.0, loginPose,
                        NoGestureTargets, shell.ActualWidth, shell.ActualHeight, null);
                }
                else
                {
                    gestures.Reset();
                }

                gestureOverlay.Clear(); // слой поверх остаётся пустым: курсора на вопросе нет (S121)
                return;
            }

            var targets = preGameRoot != null ? CollectGestureTargets(preGameRoot) : CollectPauseGestureTargets();
            var sceneSetupScreen = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.SceneSetup;
            var sceneCheckScreen = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.SceneCheck;
            var pointsStep = sceneSetupScreen && sceneSetupStage == SceneSetupStage.Points;
            var cursorHidden = pointsStep || sceneCheckScreen; // курсор спрятан: шаг показов настройки (S112, T110s2) и проверка сцены (S114, T110s3)
            var screenPlane = cursorHidden
                ? null // руку читает трекер настройки/проверки, кивок и покачивание работают
                : sceneSetupScreen && sceneSetupSolved != null
                    ? sceneSetupSolved // решённый экран приоритетен: точная поправка (T109t3) — только на экране полной настройки (S122: «на шагах после решённого прохода приоритетен решённый экран настройки»)
                    : GestureScreenPlane(); // прочие экраны до игры, включая полную настройку до решённого прохода (S122, T110ab): сохранённый экран, иначе экран по предположению, иначе демо-сцена в отладке и регрессиях
            if (screenPlane == null)
            {
                // Плоскости нет — сцены нет (S115, T110b), шаг показов (S112, T110s2) или
                // проверка сцены (S114, T110s3): кивок и покачивание считаются, курсора и ореолов нет
                var noPlanePose = gestureDemoPose ?? NearestPoseForGestures();
                gestures.Step(1.0 / 30.0, noPlanePose,
                    targets, shell.ActualWidth, shell.ActualHeight, null);
                gestureOverlay.Clear();
                if (!cursorHidden && status.Text != GestureSceneMissingText)
                {
                    SetStatus(GestureSceneMissingText);
                }

                return;
            }


            var gesturePose = gestureDemoPose ?? NearestPoseForGestures();
            gestures.Step(
                1.0 / 30.0, gesturePose, targets,
                shell.ActualWidth, shell.ActualHeight, screenPlane);
            if (gestures.CursorVisible)
            {
                gestureOverlay.SetCursor(gestures.CursorX, gestures.CursorY); // курсор строго под рукой (S73)
                var selected = -1;
                for (var i = 0; i < targets.Count; i++)
                {
                    if (ReferenceEquals(targets[i].Element, gestures.ActiveElement))
                    {
                        selected = i;
                        break;
                    }
                }

                gestureOverlay.ShowHalos(targets, selected); // ореолы всех целей, выбранный горит ярче (S95)
                // заполнение удержания на цели (S154, T154a): рисует GestureOverlay по
                // состоянию контроллера — единственная строка связи, остальное в оверлее
                gestureOverlay.SetHold(targets, gestures.HoldTarget, gestures.HoldProgress);
            }
            else
            {
                gestureOverlay.Clear();
            }

            UpdateEdgePager(screen); // листание у края листаемых экранов, индикатор каждый тик (S149, T110y2)

            // список экранов на переразбивку (specs/player/trial-gesture-targets.md, S99, T109g):
            // в регрессии окно пишет в строку состояния экраны, где зоны целей не помещаются;
            // сам слой работает по подрезанным зонам (контракт целей, раздел «Проба: слой жестов»)
            if (opts.Regress != null && gestures.CursorVisible && gestures.HaloBounds.Count > 0)
            {
                var zonesForFits = new Zone[gestures.HaloBounds.Count];
                for (var i = 0; i < zonesForFits.Length; i++)
                {
                    var halo = gestures.HaloBounds[i];
                    zonesForFits[i] = new Zone(halo.Left, halo.Top, halo.Width, halo.Height);
                }

                if (!ScreenFit.Fits(zonesForFits, shell.ActualHeight) && gestureFitsNote.Length == 0)
                {
                    gestureFitsNote = "Жесты: целей " + targets.Count.ToString(CultureInfo.InvariantCulture)
                        + ", зоны не помещаются: экран на переразбивку (S99)";
                    SetStatus(gestureFitsNote);
                }
                else if (ScreenFit.Fits(zonesForFits, shell.ActualHeight))
                {
                    gestureFitsNote = string.Empty;
                }
            }
        }


        /// <summary>
        /// Листание у края листаемых экранов (specs/player/trial-layout-gesture.md, S149, T110y2;
        /// T110y3a): каждый тик обновления жестов подаёт EdgePager курсор в долях ширины игровой
        /// площади (курсор ограничен пределами −0,1..1,1 ширины — для зоны от 1,03 этого хватает),
        /// покой руки (Pointing.Still последнего кадра основного контроллера жестов) и
        /// доступность страниц; событие переворота зовёт preGame.TurnPage. На «Стиле», «Ракурсе»,
        /// «Кто играет» индикатор — в PreGameChrome на высоте полосы; на «Записях», «Истории» и
        /// «Что потренировать» — на высоте ряда карточек (T110y3a); на паузе, когда открыт экран
        /// положений (не «Ракурсы эталона»), — GameChrome.SetPausePageIndicator, событие зовёт
        /// gestureInput.TurnPage (команда через общий вход, T111f3b3). На прочих экранах
        /// индикатор скрыт.
        /// </summary>
        private void UpdateEdgePager(PreGameScreen? screen)
        {
            if (stage == Stage.Play)
            {
                UpdatePauseEdgePager(); // экран положений на паузе листается у края (S148, T110y2)
                return;
            }

            if (screen != PreGameScreen.Styles && screen != PreGameScreen.Camera
                && screen != PreGameScreen.Profiles
                && screen != PreGameScreen.Records
                && screen != PreGameScreen.History
                && screen != PreGameScreen.NextUp)
            {
                preGame.SetPageIndicator(false, false, 0.0, 0.0); // вне листаемых экранов индикатор скрыт (S149)
                return;
            }

            if (!gestures.CursorVisible)
            {
                return; // указывающей руки нет: листание стоит, индикатор держит последний показ
            }

            var pointing = gestures.LastPointing;
            var still = pointing != null && pointing.Hand != PointingHand.None && pointing.Still;
            var pageEvent = edgePager.Feed(
                gestures.StepCount / 30.0,
                gestures.CursorX / Math.Max(1.0, shell.ActualWidth),
                still,
                preGame.CanTurnForward,
                preGame.CanTurnBackward);
            if (pageEvent == EdgePageEvent.Forward)
            {
                preGame.TurnPage(1);
            }
            else if (pageEvent == EdgePageEvent.Backward)
            {
                preGame.TurnPage(-1);
            }

            preGame.SetPageIndicator(preGame.CanTurnForward, preGame.CanTurnBackward,
                edgePager.ForwardProgress, edgePager.BackwardProgress);
        }


        /// <summary>Листание у края на паузе (S148, S149, T110y2): экран положений открыт —
        /// EdgePager кормит gestureInput.TurnPage (команды PageNext/PagePrev через общий
        /// вход, T111f3b3) и индикатор GameChrome; «Ракурсы эталона» и прочие экраны паузы
        /// не листаются. Чтение страницы и индикатора после листания — сразу в потоке
        /// интерфейса: команда исполняется синхронно.</summary>
        private void UpdatePauseEdgePager()
        {
            var pauseCameraList = game.PauseCameraOpen && !game.PauseViewsOpen;
            if (pauseCameraList != _pauseCameraList)
            {
                _pauseCameraList = pauseCameraList;
                edgePager.Reset(); // вход и выход с экрана: недодержанный прогресс у края не переносится (T110y2f)
            }

            if (!pauseCameraList)
            {
                game.SetPausePageIndicator(false, false, 0.0, 0.0); // вне листаемого экрана индикатор скрыт
                return;
            }

            if (!gestures.CursorVisible)
            {
                return; // указывающей руки нет: листание стоит, индикатор держит последний показ
            }

            var pointing = gestures.LastPointing;
            var still = pointing != null && pointing.Hand != PointingHand.None && pointing.Still;
            var canForward = game.PauseCameraPage < game.PauseCameraPagesCount() - 1;
            var canBackward = game.PauseCameraPage > 0;
            var pageEvent = edgePager.Feed(
                gestures.StepCount / 30.0,
                gestures.CursorX / Math.Max(1.0, shell.ActualWidth),
                still,
                canForward,
                canBackward);
            if (pageEvent == EdgePageEvent.Forward)
            {
                gestureInput.TurnPage(1); // команда PageNext через общий вход (T111f3b3)
            }
            else if (pageEvent == EdgePageEvent.Backward)
            {
                gestureInput.TurnPage(-1); // команда PagePrev через общий вход (T111f3b3)
            }

            game.SetPausePageIndicator(
                game.PauseCameraPage < game.PauseCameraPagesCount() - 1,
                game.PauseCameraPage > 0,
                edgePager.ForwardProgress, edgePager.BackwardProgress);
        }


        /// <summary>Цели жестов на паузе и итогах (S103, S148, S151 trial-layout-gesture.md,
        /// T109le, T110y4): на итоговой карточке — только две кнопки полосы итогов («Старт» и
        /// «К трекам», жесты работают как на паузе); открытый экран «Ракурсы эталона» — только
        /// его кнопки, открытый экран положений — только его кнопки; иначе открытое меню паузы —
        /// четыре главные кнопки по центру. Исключение из «полосы HUD вне жестов» (решение
        /// ведущего, S155: кнопка «работает с любым способом подтверждения»): кнопка «Нет»
        /// шапки — первая цель, когда видима (все ветки паузы: меню, экран положений,
        /// «Ракурсы эталона»); на итогах и в танце она скрыта и среди целей её нет. Полосы HUD
        /// прочие целей не имеют (Tag «no-gesture» целиком).</summary>
        internal List<GestureTarget> CollectPauseGestureTargets() // internal: Regression/UiStartRegression, UiGameScreensRegression (T111f8sr)
        {
            var targets = game.FinalShown
                ? CollectGestureTargets(game.FinalBandRoot) // итоги: две кнопки полосы (S151)
                : game.PauseViewsOpen
                    ? CollectGestureTargets(game.PauseViewsRoot)
                    : game.PauseCameraOpen
                        ? CollectGestureTargets(game.PauseCameraRoot)
                        : pauseMenuOpen
                            ? CollectGestureTargets(game.PauseMenuRoot)
                            : new List<GestureTarget>(); // без меню паузы целей жеста нет (S148)
            if (game.NoButton.Visibility == Visibility.Visible)
            {
                try
                {
                    targets.Insert(0, new GestureTarget(game.NoButton,
                        game.NoButton.TransformToAncestor(shell).TransformBounds(new Rect(game.NoButton.RenderSize))));
                }
                catch (InvalidOperationException)
                {
                    // ещё не в визуальном дереве корня: цели нет
                }
            }

            return targets;
        }


        /// <summary>
        /// Поза для жестов (trial-duel, S10, T107f). Экран входа с вопросом «Играем вдвоём?»
        /// (trial-duel-change, T110z1, S15): ближайший к сенсору человек, и при двух и больше
        /// людях в кадре — ответ головой читается у того, кто ближе. Вход вдвоём
        /// (trial-login-no-mouse-change, T110aa, S18): null — кивок и покачивание мест ведут
        /// смотрители голов (StepRitualDuo), главный слой жестов головы не читает, двойной счёт
        /// повторил бы нажатие. Экраны профилей для места (trial-login-no-mouse-change, T110aa,
        /// S24): тело этого места, и при двух людях в кадре; тела места в кадре нет — null.
        /// Игра вдвоём (trial-duel, S10, T107f): тело занятого места — левого, если оно занято,
        /// иначе правого; места идут через PlayerSlots.Update на тиках меню (пауза попытки —
        /// attemptSlots, его каждый тик ведёт UpdateLiveDuo; экраны до трека — gestureMenuSlots).
        /// Прочее (S131, T131b1): жесты читаются у человека пикера — поле gesturePersonId,
        /// его каждый тик пишет UpdatePlayerPicker (PlayerPicker.PlayerId); обе дороги (поток
        /// интерфейса и hold == false) читают одно поле. Нет сессии, кадра или человека: null.
        /// </summary>
        // hold: ложь — вызывающий не в потоке интерфейса; поле пишет только UpdatePlayerPicker, читается одинаково (T131b1)
        private ReconstructedPose? NearestPoseForGestures(bool hold = true)
        {
            var s = session;
            var frame = s?.Latest;
            if (s == null || frame == null || frame.Users.Count == 0)
            {
                return null;
            }

            // вопрос «Играем вдвоём?» (trial-duel-change, T110z1, S15): ответ головой читается у
            // того, кто ближе к сенсору, — и при двух и больше людях в кадре
            if (preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoConfirmOffer)
            {
                var confirmUserId = NearestUserId(frame, s.TrackerId);
                return confirmUserId >= 0 && s.TryGetUser(confirmUserId, out var confirmPose, out _) ? confirmPose : null;
            }

            // вход вдвоём (T110aa, S18): главный слой жестов головы не читает — кивок и
            // покачивание мест ведут смотрители голов (StepRitualDuo), двойной счёт повторил бы
            // нажатие; курсора на входе всё равно нет (GestureRoot пуст)
            if (preGame.LoginDuoMode && duoSlotChoosing == null && duoSlotCreating == null)
            {
                return null;
            }

            // экраны профилей для места (T110aa, S24): курсор ведёт рука игрока этого места
            // и при двух людях в кадре; тела места в кадре нет — null
            if (duoSlotChoosing != null || duoSlotCreating != null)
            {
                var slot = (duoSlotChoosing ?? duoSlotCreating)!.Value;
                var slotBodyId = loginSlots.Slots[slot].Id;
                return slotBodyId != null && s.TryGetUser(slotBodyId.Value, out var slotPose, out _) ? slotPose : null;
            }

            if (duo && frame.Users.Count >= 2)
            {
                var duoBodyId = DuoGestureBody.IdFor(GestureDuoSlotViews());
                return duoBodyId != null && s.TryGetUser(duoBodyId.Value, out var duoPose, out _)
                    ? duoPose
                    : null;
            }

            // без duo: жесты читаются у человека пикера (S131, T131b1) — поле gesturePersonId
            // каждый тик пишет UpdatePlayerPicker (PlayerPicker.PlayerId); обе дороги (поток
            // интерфейса и hold == false) читают одно и то же значение поля
            var personId = gesturePersonId;
            return personId != null && s.TryGetUser(personId.Value, out var pose, out _) ? pose : null;
        }


        /// <summary>Места для выбора позы жестов при duo (S10, T107f): на паузе попытки — места
        /// attemptSlots (каждый тик ведёт UpdateLiveDuo, крепление попытки держится), на экранах
        /// до трека — тела кадра через gestureMenuSlots, тот же PlayerSlots.Update на тиках меню.</summary>
        private IReadOnlyList<SlotView> GestureDuoSlotViews()
        {
            if (stage == Stage.Play)
            {
                return attemptSlots.Slots;
            }

            var s = session!;
            var frame = s.Latest;
            gestureMenuSec += 1.0 / 30.0;
            return gestureMenuSlots.Update(frame != null ? CollectBodySpots(frame, s.TrackerId) : new List<BodySpot>(), gestureMenuSec);
        }


        /// <summary>Цели жестов видимого экрана: кнопки и элементы с прикреплённым действием, в границах окна (S74).</summary>
        internal List<GestureTarget> CollectGestureTargets(DependencyObject root) // internal: Regression/PreGameUiChecks (К16-b)
        {
            var list = new List<GestureTarget>();
            CollectGestureTargets(root, list);
            return list;
        }

        private void CollectGestureTargets(DependencyObject node, List<GestureTarget> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && element.IsVisible
                    && (element.Tag as string) != "no-gesture"
                    && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null
                        || FlowDecl.GetKind(element) != null)) // некнопочный с командой — тоже цель (T111f5d2i)
                {
                    try
                    {
                        var bounds = element.TransformToAncestor(shell).TransformBounds(new Rect(element.RenderSize));
                        if (bounds.Width > 0 && bounds.Height > 0)
                        {
                            list.Add(new GestureTarget(element, bounds));
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // элемент ещё не в визуальном дереве корня: цели нет
                    }
                }

                if (child is Visual || child is Visual3D)
                {
                    CollectGestureTargets(child, list);
                }
            }
        }


        /// <summary>Ответ головой «да»/«нет» на экране-вопросе (specs/player/trial-scene.md, S121,
        /// T110b): в игровом оформлении на ступени PreGame при включённых жестах выполняет
        /// preGame.HeadAnswer; вернуло истину — действие было.</summary>
        private bool AnswerHead(bool yes)
        {
            if (uiMode != UiMode.Game || stage != Stage.PreGame || !gestures.Enabled)
            {
                return false;
            }

            var (yesAction, noAction) = preGame.HeadAnswer;
            var action = yes ? yesAction : noAction;
            if (action == null)
            {
                return false;
            }

            action();
            return true;
        }


        /// <summary>Проверки зовут тот же путь, что событие жеста (T111f2b2): строку ввода
        /// пишет источник (GestureInput), команду «нет, назад» ведёт общий вход по таблице.</summary>
        internal void OnGestureShake() // internal: Regression/CatalogBrowseRegression (К16-cat1)
        {
            gestureInput.Shake();
        }


        /// <summary>Временная линза состояния окна для координатора (T111f2b2, правило
        /// «Временная линза»): экран пока пишет окно, поэтому координатор берёт состояние
        /// здесь; снимается в T111f5d вместе с последним писателем экрана. На ступени Play —
        /// шаг автомата (C1c-2): признаки хода выводятся из шага, сверка «шаг = линза(поля)» снята
        /// с задачей C2. Окно на игровой ступени без попытки (снимки и регрессии
        /// открывают игру без входа в попытку) — шаг по данным носителя: Paused, если носитель стоит,
        /// иначе Playing: так автомат входит на ступень по первому событию. Шаг экрана до игры
        /// читает реестр читателей (T111f4b): читатели регистрируют семейства экранов в своих
        /// файлах MainWindow.Flow.<семейство>.cs; чтение экрана и шага остаётся временной линзой
        /// (снимается в T111f5d). На границе ступени и
        /// вне её координатор по ней ведёт автомат за окном (правило границы в Handle).</summary>
        private FlowState ReadFlowState()
        {
            if (stage != Stage.Play)
            {
                return FlowState.PreGame(preGame.CurrentScreen, stepReaders.Read(preGame.CurrentScreen));
            }

            var step = attemptFlow.Step; // шаг ступени Play у автомата; вне её — пустая строка
            return step.Length > 0
                ? FlowState.Play(step)
                : FlowState.Play(carrierState.Halted ? PlaySteps.Paused : PlaySteps.Playing); // игра без попытки: вход на ступень по данным носителя
        }


        /// <summary>Регистрация действий по именам из таблицы переходов (T111f2b2, принцип 9):
        /// мосты зовут прежний код окна (время действия не менялось, К2); строки «нет» ступени
        /// Play зовут код веток снятого моста LegacyShake (T111f3b0), остальные действия
        /// ступени Play — существующие методы окна. Строки Back и прочие источники приходят
        /// в T111f2c — здесь не регистрируются.</summary>
        private void RegisterFlowActions()
        {
            // мосты (принцип 11, К2): путь решает прежний код окна
            actions.Register("LegacyHeadYes", step =>
            {
                if (step.Command.Source == FlowSource.Gesture
                    && sceneSetupActive && sceneSetupStage == SceneSetupStage.AccuracyLow
                    && !SceneSetupAccuracyLowNodAllowed())
                {
                    return; // в первые AccuracyLowNodDelaySec шага кивок ничего не делает (S130, T110af3b); голосовое «да» задержки не имеет и сегодня — различие живёт в мосте до T111f4
                }

                AnswerHead(true);
            });
            actions.Register("LegacyHeadNo", step => AnswerHead(false));
            actions.Register("LegacyTutorialShake", step =>
            {
                if (tutorialOn && tutorialStep == TutorialStep.Shake)
                {
                    NextTutorialStep(); // покачивание на шаге «Отмена»: обучение пройдено (S80, T78)
                }
            });
            actions.Register("LegacyCameraRowBack", step => preGame.CameraRowBack());
            CancelRow("LegacyCloseProfiles", step => preGame.GoBack()); // путь ведёт по ProfileReturnScreen/remeasureProfileId: мост до внутренних шагов (T111f4)
            CancelRow("LegacyCancelEditor", step => preGame.GoBack()); // путь ведёт по editBack/editBackCloses: мост до внутренних шагов (T111f4)
            // «назад» шапки (T111f2c2): команда Back кнопки ведёт через таблицу в тот же
            // GoBack(), куда шапка звала прямо; переключатель внутри решает по текущему
            // экрану. Повторы имён уже зарегистрированных строк «назад» не нужны: реестр
            // запрещает, и обработчики зовут тот же код — LegacyCameraRowBack зовёт
            // CameraRowBack (та же ветка, что Camera-случай GoBack()), LegacyCloseProfiles
            // и LegacyCancelEditor зарегистрированы выше с preGame.GoBack().
            actions.Register("HeaderBack", step => preGame.GoBack());

            // настоящие строки «нет» (T111f2b2): общий порядок прежней цепочки — сначала «нет»
            // экрана-вопроса (S121, T110b), потом действие экрана
            CancelRow("ShowMenu", step => preGame.Show(PreGameScreen.Menu));
            CancelRow("ShowStyles", step => preGame.Show(PreGameScreen.Styles));
            CancelRow("ShowRecords", step => preGame.Show(PreGameScreen.Records));
            CancelRow("ShowCamera", step => preGame.Show(PreGameScreen.Camera));
            CancelRow("CardBack", step => preGame.GoBack());
            CancelRow("ProfileBack", step => preGame.GoBack());
            CancelRow("ShowProfileEdit", step => preGame.GoBack());

            // строки Cancel ступени Play (T111f3a2): имена из таблицы переходов; с T111f3b0
            // покачивание и «Нет» идут по настоящим строкам — мост LegacyShake снят

            // продолжение с паузы: одна строка-действие на три вида команды (Cancel покачиванием,
            // кнопка, Resume); «нет» экрана-вопроса перехватывает только команду Cancel, как прежде в CancelRow
            actions.Register("Resume", step => ResumeRow(step, () => attemptFeature.Resume()));
            actions.Register("ResumeTail", step => ResumeRow(step, () => attemptFeature.ResumeTail()));
            actions.Register("ResumeWithRollback", step => ResumeRow(step, () => attemptFeature.ResumeWithRollback()));
            actions.Register("RestartFromEnd", step => ResumeRow(step, () => attemptFeature.RestartFromEnd(step.From.Name)));
            CancelRow("PauseCameraClose", step => attemptFeature.PauseCameraClose()); // действие по эффекту (B5): шаг пишет автомат
            CancelRow("PauseViewsClose", step => attemptFeature.ClosePauseViewsToCamera()); // тонкий метод фичи (T111f3b3)

            // действия ступени Play (T111f3b0, T111f3b3): тела — существующие методы окна и
            // фичи попытки; с T111f3b3 зарегистрированы все действия ступени Play, включая
            // тонкие методы экранов паузы. С задач этапа B (изменение
            // specs/player/trial-architecture-change.md) действия ступени Play по эффекту
            // зовут фичу напрямую; регистрация AttemptStart снята в B7d-2: строк с этим
            // действием в таблице нет с B4. С задачи C1b изменения автомата третий аргумент
            // регистрации — причина журнала для смен не от ввода (часы, поза остановки, конец
            // носителя): её ставит координатор до смены шага, тела действий причин не пишут
            actions.Register("Start", step => attemptFeature.Start());
            actions.Register("StartHeld", step => attemptFeature.StartHeld(step.From.Name)); // From.Name — прежний шаг строки для диагностики рестарта (C1c-2)
            actions.Register("Restart", step => attemptFeature.Restart(step.From.Name));
            actions.Register("RestartHeld", step => attemptFeature.RestartHeld(step.From.Name));
            actions.Register("RestartCountdown", step => attemptFeature.RestartCountdown(step.From.Name));
            actions.Register("Pause", step => attemptFeature.Pause());
            actions.Register("PauseByStopPose", step => attemptFeature.PauseByStopPose(Targets.Number(step)), "поза остановки танца");
            actions.Register("PrepareEnd", step => attemptFeature.PrepareEnd(), "часы: отсчёт");
            actions.Register("PrepareEndTail", step => attemptFeature.PrepareEndTail(), "часы: отсчёт");
            actions.Register("PrepareEndRestart", step => attemptFeature.PrepareEndRestart(step.From.Name), "часы: отсчёт");
            actions.Register("PrepareEndHalted", step => attemptFeature.PrepareEndHalted(), "часы: отсчёт");
            actions.Register("PauseCameraOpen", step => attemptFeature.PauseCameraOpen()); // действие по эффекту (B5)
            actions.Register("PauseAndOpenPauseCamera", step => attemptFeature.PauseAndOpenPauseCamera());
            actions.Register("AttemptFinish", step => attemptFeature.AttemptFinish(), "конец трека"); // действие по эффекту (B4): шаг пишет автомат
            actions.Register("PreviewEnd", step => StopPreviewByButton());
            actions.Register("PreviewCountdownEnd", step => attemptFeature.PreviewCountdownEnd(), "часы: отсчёт"); // конец отсчёта поверх показа (B4)
            actions.Register("CountdownTickStep", step => attemptFeature.CountdownTickStep());
            actions.Register("CountdownEnd", step => attemptFeature.CountdownEnd(step.From.Name), "часы: отсчёт");
            actions.Register("CountdownRestart", step => attemptFeature.CountdownRestart()); // выход из ожидания позы (редакция 4, T111f3b4)
            actions.Register("LeaveAttempt", step => BackToLibrary());
            actions.Register("LeaveFinal", step => FinalToTracks()); // снятие карточки итогов и выход без записи шага (B6): FinalToTracks зовёт ядро без перехода

            // выбор положения, второй ракурс и число ракурсов: аргумент составной цели
            // «имя:значение» — часть цели после двоеточия
            actions.Register("SwitchAngle", step => SwitchAngle(Targets.AfterColon(step)));
            actions.Register("PauseSecondView", step =>
            {
                PickSecondView(Targets.Number(step)); // второй ракурс запоминается, сохраняется, второй вид сразу (S132, S134)
                RefreshPauseCameraScreens(); // после второго ракурса — обновление экранов (спека, «Действия», T111f3b3)
            });
            actions.Register("PauseViewsCount", step =>
            {
                SetViewsCount(Targets.Number(step)); // число ракурсов сразу и с сохранением (S130, S134)
                RefreshPauseCameraScreens(); // «Второй ›» и подсветка числа — как у game.PauseViewsCountSelected
            });
            actions.Register("PreviewEndByCarrier", step => attemptFeature.PreviewEndByCarrier(), "конец трека"); // конец носителя в показе (B4)
            actions.Register("PreviewEndByPose", step => attemptFeature.PreviewEndByPose(), "поза остановки танца"); // поза остановки в показе (B4): шаг пишет автомат

            // тонкие методы экранов паузы (T111f3b3): вид поднимает событие, окно подаёт
            // команду Press, экран меняет действие таблицы
            actions.Register("PauseViewsOpen", step => attemptFeature.OpenPauseViewsScreen());
            actions.Register("PauseSecondRowOpen", step => attemptFeature.OpenPauseSecondRow());
            actions.Register("PauseMainRow", step => attemptFeature.OpenPauseMainRow());
            actions.Register("PauseCameraPage", step => attemptFeature.TurnPauseCameraPage(step.Command.Kind == CommandKind.PageNext ? 1 : -1));
        }


        /// <summary>Регистрация условий строк по именам из таблицы (specs/player/trial-architecture-change.md,
        /// этап B: рестарт и старт — B2, плей/пауза и поза остановки — B1 и B3): условие только
        /// читает данные и прежний шаг.</summary>
        private void RegisterFlowGuards()
        {
            guards.Register(PlayGuards.GateWanted, step => attemptFeature.StartGateWanted());
            guards.Register(PlayGuards.CountdownRunning, step => attemptFeature.CountdownRunning());
            guards.Register(PlayGuards.CountdownNotLastTick, step => attemptFeature.CountdownNotLastTick());
            guards.Register(PlayGuards.CarrierOpen, step => attemptFeature.CarrierOpen());
            guards.Register(PlayGuards.CarrierClosed, step => attemptFeature.CarrierClosed());
            guards.Register(PlayGuards.CarrierAtEnd, step => attemptFeature.CarrierAtEnd());
            guards.Register(PlayGuards.MusicEnded, step => attemptFeature.MusicEnded());
            guards.Register(PlayGuards.CarrierMoving, step => attemptFeature.CarrierMoving());
            guards.Register(PlayGuards.Rollback, step => PlaySteps.HasStopSuffix(step.From.Step));
            guards.Register(PlayGuards.GameUi, step => attemptFeature.GameUi());
            guards.Register(PlayGuards.CameraScreensOnPlay, step => attemptFeature.CameraScreensOnPlay());
            guards.Register(PlayGuards.AngleAvailable, step => AngleAvailable(Targets.AfterColon(step)));
        }


        /// <summary>Настоящая строка «нет» (T111f2b2): прежний порядок цепочки покачивания —
        /// сначала «нет» экрана-вопроса, оно было — действие экрана не исполняется.</summary>
        private void CancelRow(string action, Action<FlowStep> code)
        {
            actions.Register(action, step =>
            {
                if (AnswerHead(false))
                {
                    return; // «нет» экрана-вопроса выполнено (S121, T110b)
                }

                code(step);
            });
        }


        /// <summary>Действие продолжения с паузы (B1): для команды Cancel сначала «нет» экрана-вопроса,
        /// как у настоящих строк «нет» (T111f2b2); оно было — действие не исполняется.</summary>
        private void ResumeRow(FlowStep step, Action code)
        {
            if (step.Command.Kind == CommandKind.Cancel && AnswerHead(false))
            {
                return;
            }

            code();
        }


        /// <summary>Нажатие жестом (S82, редакция 2): кивок на учебной кнопке в шаге кивка засчитывает шаг.
        /// Строка activate того же текста, в конце — суффикс источника нажатия по
        /// LastConfirmSource (S154, T110ah2b): «side-arm» — вторая рука, «foot» — нога,
        /// «hold» — удержание; «nod» и пусто — без суффикса.</summary>
        private void OnGestureActivated(FrameworkElement element)
        {
            journal?.Input("activate", "нажатие цели жестом: " + ElementLabels.Label(element)
                + "; " + gestures.JournalCursor() + "; " + gestures.JournalHead()
                + ConfirmSources.Suffix(gestures.LastConfirmSource)); // ввод (T110ad2; курсор и голова — T110ai1; суффикс — S154, T110ah2b)
            if (!tutorialOn || !ReferenceEquals(element, preGame.TutorialPracticeButton))
            {
                return;
            }

            if (tutorialStep == TutorialStep.Nod)
            {
                NextTutorialStep();
            }
        }


        /// <summary>Голос слушает в меню и на паузе (S84): экраны стиля, записей, карточки записи
        /// и профиля, экраны-вопросы входа и сцены («да» и «нет», S87) либо пауза без отсчёта
        /// и без итоговой карточки; шаги экранов-вопросов сцены и настроек перечисляет
        /// VoiceQuestionStep (T111f4b3); индикатор показывает уровень и последнюю фразу.</summary>
        private void UpdateVoice()
        {
            if (voiceFrozen)
            {
                return; // часы индикатора стоят: снимок состояния остаётся как нарисован (S88)
            }

            var allowed = uiMode == UiMode.Game
                && (stage == Stage.PreGame
                    ? preGame.CurrentScreen == PreGameScreen.Records || preGame.CurrentScreen == PreGameScreen.Styles
                        || preGame.CurrentScreen == PreGameScreen.Record
                        || PreGameChrome.IsProfileScreen(preGame.CurrentScreen)
                        || VoiceQuestionStep(PreGameScreen.Login, stepReaders.Read(PreGameScreen.Login)) // экран входа: шаги-вопросы голоса (T111f4, поправка 25.12.2026 11:20)
                        || VoiceQuestionStep(preGame.CurrentScreen, stepReaders.Read(preGame.CurrentScreen)) // шаги-вопросы сцены и настроек: перечень VoiceQuestionStep (T111f4b3)
                    : paused && countdownRemaining <= 0); // пауза и итоговая карточка (S151, T110y4)
            voice.SetAllowed(allowed);
            if (voice.Status == VoiceStatus.Listening)
            {
                preGame.SetVoice(VoiceStatus.Listening, voice.Level01, voice.LastPhrase);
            }

            // на паузе шапки нет: последняя фраза показывается пластиной под таблеткой «Пауза» (S88)
            game.ShowVoicePhrase(stage == Stage.Play && paused ? voice.LastPhrase : null);
        }


        /// <summary>Индикатор голоса в шапке (S86).</summary>
        private void OnVoiceStatusChanged(VoiceStatus status)
        {
            journal?.Note("event", "голос: " + status); // смена состояния голоса (T110ad2, S6; NoModel/NoDevice — те же строки)
            preGame.SetVoice(status, voice.Level01, voice.LastPhrase);
        }


        /// <summary>Клавиша V и кнопка микрофона: голос включается и выключается (S90).
        /// Голос, выключенный в настройках игры (S156, T156), не переключается.</summary>
        private void ToggleVoice()
        {
            if (!voice.VoiceAllowed)
            {
                return; // выключен в «Настройках»: клавиша V и кнопка микрофона не действуют (S156)
            }

            voice.Enabled = !voice.Enabled;
            inputOptions.Microphone = voice.Enabled; // включатель источника — в общий вход (T111f2b2)
            journal?.Input("voice-toggle", voice.Enabled ? "вкл" : "выкл"); // выключение микрофона (S4, T110ad2, контракт «Ввод»)
        }


        /// <summary>Голосовая команда вызывает то же действие, что и кнопка текущего экрана (S87); чужая команда ничего не делает.
        /// Проверки зовут тот же путь, что событие голоса (T111f2b3).</summary>
        internal void OnVoiceCommand(VoiceCommand command) // internal: Regression/PreGameSceneCheckRegression (К16-e)
        {
            voiceInput.Command(command);
        }


        /// <summary>Временный маршрут голосовых действий, ещё не перенесённых в таблицу
        /// (T111f3, T111f5c): голосовое «назад» остаётся здесь до решения владельца (заметка
        /// в спеке под T111f2b2), команды экранов до игры — до T111f4; команды ступени Play
        /// («продолжить», «сначала», «старт», «к трекам», «ракурс N», «два/один ракурс»,
        /// «дальше» и «назад» на экране положений) переводит VoiceInput по таблице
        /// PlayCommandOf (T111f3b2). «Нет» ушёл в таблицу как Cancel(Voice) (S155, T155).
        /// Строку ввода «voice» и проверку режима оформления делает источник (VoiceInput).
        /// Дальше — прежний OnVoiceCommand без первой строки, без проверки оформления и без
        /// случаев Yes, No и команд ступени Play: всё в том же порядке.</summary>
        private void LegacyVoiceCommand(VoiceCommand command)
        {
            var records = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.Records;
            var record = stage == Stage.PreGame && preGame.CurrentScreen == PreGameScreen.Record;
            var profile = stage == Stage.PreGame && PreGameChrome.IsProfileScreen(preGame.CurrentScreen);
            // листание голосом (T110x2, T110y3a): на листаемом экране до игры зовёт TurnPage;
            // на паузе при открытом экране положений листание ушла в таблицу (PageNext/PagePrev
            // ступени Play, T111f3b2); на «Ракурсах эталона» и в меню паузы, как и вне листаемых
            // экранов, игнорируется. Курсор и направленная рука не нужны: листание голосом
            // работает и с опущенной рукой.
            var pagedPreGame = stage == Stage.PreGame && preGame.HasPages;
            switch (command.Action)
            {
                case VoiceAction.Style when records:
                    preGame.SetGenre(command.GenreCode!); // стиль голосом открывает его записи (S143)
                    break;
                case VoiceAction.FilterBasic when records:
                    preGame.SetClass(false); // вкладка класса (T95, раздел 9)
                    break;
                case VoiceAction.FilterAdvanced when records:
                    preGame.SetClass(true);
                    break;
                case VoiceAction.FilterFull when records:
                    preGame.SetClass(false, true); // вкладка «Полные» (T98, раздел 12)
                    break;
                case VoiceAction.OpenType when records && command.TypeNumber != null:
                    var entry = preGame.RecordOfType(command.TypeNumber.Value);
                    if (entry != null)
                    {
                        OpenRecord(entry.Seq);
                    }

                    break;
                case VoiceAction.Profile when records:
                    OpenProfiles();
                    break;
                case VoiceAction.Start when record:
                    StartFromCard();
                    break;
                case VoiceAction.Back when record:
                    preGame.Show(PreGameScreen.Records); // «назад» голосом ведёт к записям стиля (S145)
                    break;
                case VoiceAction.SpeedDown when record: // скорость голосом только до запуска трека (S92, T93)
                    StepSpeedVoice(-1);
                    break;
                case VoiceAction.SpeedUp when record:
                    StepSpeedVoice(1);
                    break;
                case VoiceAction.SpeedNormal when record:
                    speedSlider.Value = 1.0;
                    break;
                case VoiceAction.ViewAngle when command.TypeNumber != null && record: // ракурс голосом на карточке записи (S93, T108c); на паузе ракурс уходит в таблицу (T111f3b2)
                    VoiceViewAngle(command.TypeNumber.Value, onPause: false);
                    break;
                case VoiceAction.ViewsTwo when record: // «два ракурса» на карточке записи (S134, T109zc); на паузе — таблица (T111f3b2)
                    SetViewsCount(2);
                    break;
                case VoiceAction.ViewsOne when record: // «один ракурс» на карточке записи (S134, T109zc); на паузе — таблица (T111f3b2)
                    SetViewsCount(1);
                    break;
                case VoiceAction.Back when profile:
                    preGame.GoBack(); // «назад» голосом ведёт, куда ведёт «‹ Назад» шапки (S142, S147)
                    break;
                // случай VoiceAction.No убран (S155, T155): «нет» голосом идёт через таблицу
                // как Cancel(Voice) — тот же путь, что покачивание и кнопка «Нет» шапки
                // ветки команд ступени Play убраны (T111f3b2): «продолжить», «сначала», «старт»,
                // «к трекам», «ракурс N», «два/один ракурс» и листание экрана положений переводит
                // VoiceInput таблицей PlayCommandOf — путь решает таблица переходов
                case VoiceAction.PageNext when pagedPreGame:
                    preGame.TurnPage(1); // следующая страница листаемого экрана (T110x2, T110y3a)
                    break;
                case VoiceAction.PagePrev when pagedPreGame:
                    preGame.TurnPage(-1); // предыдущая страница; на первой TurnPage ничего не делает
                    break;
            }
        }


        /// <summary>Скорость голосом на карточке записи (S92, T93): одна ступень среди ступеней
        /// GameChrome.SpeedSteps — direction −1 «медленнее» (ближайшая меньшая, не выше 0.5 — на месте),
        /// +1 «быстрее» (ближайшая большая, не меньше 2 — на месте). Значение идёт через speedSlider,
        /// как от кнопок игрового экрана.</summary>
        private void StepSpeedVoice(int direction)
        {
            const double tolerance = 0.01;
            var target = speedFactor;
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (direction < 0
                    && step < speedFactor - tolerance
                    && (target == speedFactor || step > target))
                {
                    target = step; // ближайшая меньшая ступень
                }

                if (direction > 0
                    && step > speedFactor + tolerance
                    && (target == speedFactor || step < target))
                {
                    target = step; // ближайшая большая ступень
                }
            }

            if (Math.Abs(target - speedFactor) > tolerance)
            {
                speedSlider.Value = target;
            }
        }


        /// <summary>
        /// Экран сцены для курсора жеста (S115, S120): экран из загруженной сцены; живой запуск
        /// без настроенного экрана — экран по предположению (S120, T110d); в отладке без сенсора
        /// и в регрессиях, если у сцены нет экрана, — демо-сцена; null — плоскости нет, курсор
        /// жеста не показывается. gestureSceneSuppressed — выключатель «плоскости нет вовсе»
        /// для отладки и регрессии (T109u): прячет и демо-подмену. gesturePlaneFromScene —
        /// выключатель регрессии (S120, T110d): плоскость только из сцены (сохранённый экран,
        /// иначе экран по предположению), демо-подмены нет даже без сенсора.
        /// </summary>
        internal ScreenPlane? GestureScreenPlane() // internal: Regression/PreGameSceneCheckRegression (К16-e)
        {
            if (gestureSceneSuppressed)
            {
                return null;
            }

            if (!gesturePlaneFromScene && opts.NoSensor && (opts.Regress != null || opts.GameState != null))
            {
                // детерминированность (решение по T109li): в регрессиях и снимках состояний без
                // сенсора курсор жеста всегда по демо-сцене, не по файлу сцены — файл
                // data/preview/scene-demo.json пишут шаги T109s и T109t1, и его экран не должен
                // менять наведение демо-лучей в остальных шагах
                return GestureDemo.Scene;
            }

            if (scene.Screen != null)
            {
                return scene.Screen;
            }

            // Экран по предположению (S120, T110d): живой запуск после ритуала; включённый
            // gesturePlaneFromScene берёт плоскость из сцены и в регрессии без сенсора
            var assumed = scene.AssumedScreen();
            if (assumed != null && (gesturePlaneFromScene || (!opts.NoSensor && opts.Regress == null)))
            {
                return assumed;
            }

            // Плоскость только из сцены (S120, T110d): демо-подмены нет, курсора нет
            if (gesturePlaneFromScene)
            {
                return null;
            }

            return opts.NoSensor || opts.Regress != null ? GestureDemo.Scene : null;
        }


        /// <summary>
        /// Переключение оформления (S50, S51). В «Игре» скрыты панели отладки и подложка HUD, показаны полосы HUD,
        /// у панелей видео и сцены поля игрового экрана, кольцо камер перенесено в меню ракурса,
        /// подписи сцены отключены, открыта только «Проба». Заголовок трека, ракурс и подписи кольца
        /// ставятся в форму текущего оформления (specs/player/trial-labels.md, раздел 3).
        /// В «Отладке» всё возвращается. Видео, сенсор и состояние
        /// воспроизведения не трогаются; следящий кадр и кадр сцены сбрасываются под новые размеры панелей.
        /// Скругление маской не применяется: видео MediaElement аппаратное и маску не уважает.
        /// </summary>
        internal void SetUiMode(UiMode ui) // internal: Regression/PreGamePlaybackRegression (T111f8sr)
        {
            if (ui == uiMode)
            {
                return;
            }

            uiMode = ui;
            inputOptions.Mode = uiMode; // режим оформления — включатель источников: меняет только окно (К3, T111f2b2)
            var isGame = ui == UiMode.Game;
            if (!isGame)
            {
                // экраны до трека существуют только в игровом оформлении (S69, T68); ступень не меняется —
                // возврат в игру открывает ту же ступень (specs/player/trial-pre-game.md, S69, T70)
                preGame.Root.Visibility = Visibility.Collapsed;
                playRoot.Visibility = Visibility.Visible;
            }
            else
            {
                ApplyStage();
            }

            if (isGame && mode == AppMode.Scene)
            {
                modeBox.SelectedIndex = 0; // игровое оформление только в «Пробе» (S16)
            }

            var on = isGame ? Visibility.Visible : Visibility.Collapsed;
            var off = isGame ? Visibility.Collapsed : Visibility.Visible;
            bars.Visibility = off;
            game.Top.Visibility = on;
            game.UpdateBottomVisibility(isGame); // нижняя полоса по одному правилу: видна в игре без меню паузы (T110y1b)
            game.Overlay.Visibility = on;
            hudPlate.Visibility = off;
            ghost.ShowLabels = !isGame;
            views.Margin = new Thickness(isGame ? 16 : 0, isGame ? 8 : 0, isGame ? 16 : 0, isGame ? 8 : 0);
            duoViews.Margin = views.Margin; // сетка вдвоём живёт в той же области, что views (T107e)
            videoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
            ghostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
            Background = isGame ? GameStyle.StageBrush() : new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));
            // кольцо камер осталось в отладочном оформлении (T109le): в игре ракурс меняют
            // экраны крупных кнопок меню паузы и кнопки «◉» (S148); смена оформления закрывает
            // экраны ракурсов: на ступени Play шаг после закрытия пишет автомат (B7c)
            var pauseScreensWereOpen = game.PauseCameraOpen || game.PauseViewsOpen;
            ClosePauseCameraScreens();
            if (pauseScreensWereOpen)
            {
                PauseScreensClosedByWindow();
            }
            if (!isGame)
            {
                game.HideAllOverlays();
            }

            game.SetTrack(GameTrackTitle(opts.Seq, isGame, TitleEntry(opts.Seq))); // заголовок и ракурс в двух формах (specs/player/trial-labels.md, раздел 3)
            game.SetCamera(currentCamera ?? "c01", isGame);
            foreach (var b in ringButtons)
            {
                b.Content = AngleButtonLabel((string)b.Tag); // подписи кольца ракурсов по оформлению
            }

            game.SetSpeed(speedFactor);
            UpdateCardViewCamera(); // подпись ракурса карточки в двух формах (specs/player/trial-labels.md, раздел 1, T108c)
            game.SetZoom(Math.Round(zoomSlider.Value, 1));
            UpdatePlayButton();
            follower?.Reset(Math.Round(zoomSlider.Value, 1));
            ghost.ResetFrame();
            SetStatus(isGame ? "Игровое оформление: F4 или шестерёнка возвращают отладку." : "Режим пробы: " + opts.Seq + ".");
        }

        // --- Поверхность проверок IGameChecks (T111f5a2): запись заморозки часов жестов от водителей
        // снимков. Когда поле переедет к владельцу, поменяется только эта строка — водители зовут
        // IGameChecks. ---
        void IGameChecks.SetGesturesFrozen(bool value) => gesturesFrozen = value;

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal readonly TextBlock status = new TextBlock { Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0), MaxWidth = 640, TextTrimming = TextTrimming.CharacterEllipsis }; // internal: Regression/PreGameStyleGesturesRegression (К16-j)
        /// <summary>Игровое оформление (S50-S56): полосы HUD и слой над сценой; в отладке скрыты.</summary>
        internal readonly GameChrome game = new GameChrome(); // internal: Regression/CatalogBrowseRegression (К16-cat1)
        /// <summary>Место, ждущее выбор профиля на экране профилей (T107c2): 0 — левое, 1 — правое.</summary>
        internal int? duoSlotChoosing { get => Profiles.duoSlotChoosing; set => Profiles.duoSlotChoosing = value; } // internal: Regression/DuoLoginHeadAnswersRegression (T111f8sr)
        /// <summary>Место, ждущее новый профиль на карточке создания (T107c2): 0 — левое, 1 — правое.</summary>
        internal int? duoSlotCreating { get => Profiles.duoSlotCreating; set => Profiles.duoSlotCreating = value; } // internal: Regression/DuoLoginHeadAnswersRegression (T111f8sr)
        /// <summary>Часы мест жестов, секунды: монотонные, для EmptySinceSec мест меню.</summary>
        private double gestureMenuSec;
        /// <summary>Жесты (specs/player/trial-gesture-menu.md, редакция 2, S72-S77): курсор строго за рукой,
        /// выбор по ореолу, нажатие кивком, покачивание.</summary>
        internal readonly GestureController gestures = new GestureController(); // internal: Regression/PreGameUiChecks (К16-b)
        /// <summary>Листание у края листаемых экранов (T110y2, S149): на экране один листаемый
        /// список — один EdgePager; Reset при входе на экран. Покой руки — LastPointing
        /// основного контроллера жестов (второго трекера нет, пункт 10 брифа).</summary>
        internal readonly EdgePager edgePager; // создаётся в конструкторе с удержанием из настройки (T110ae2); internal: Regression/PreGameUiChecks (К16-b)
        /// <summary>Экран положений паузы был листаемым на прошлом тике (правка T110y2f):
        /// смена входа-выхода сбрасывает EdgePager, прогресс у края не переносится.</summary>
        private bool _pauseCameraList;
        /// <summary>Слой жестов поверх обеих ступеней окна (S74, S75).</summary>
        internal readonly GestureOverlay gestureOverlay = new GestureOverlay(); // internal: Regression/PreGameStyleGesturesRegression (К16-j)
        /// <summary>Отладочная строка, когда сцены нет и курсор жеста не показывается (S115).</summary>
        internal const string GestureSceneMissingText = "жесты: сцена не настроена"; // internal: Regression/PreGameStyleGesturesRegression (К16-j)
        /// <summary>Внутренний выключатель регрессии (S120, T110d): плоскость курсора берётся
        /// только из сцены — сохранённый экран, иначе экран по предположению, иначе null;
        /// демо-подмены нет даже без сенсора.</summary>
        private bool gesturePlaneFromScene;
        internal ReconstructedPose? gestureDemoPose = null;       // синтетический человек вместо сенсора (снимки, регрессия); internal: Regression/PreGameStyleGesturesRegression (К16-j)
        private PreGameScreen? gestureScreen;                    // экран прошлого тика: при смене жесты сбрасываются
        private string gestureFitsNote = string.Empty;           // последняя заметка о непомещающихся зонах (регрессия, S99)
        /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; редакция 3, S137: шаг «Остановка танца»): шаг, часы наставника, голос.</summary>
        private bool tutorialOn { get => tutorial.tutorialOn; } // пересылка: поле переехало в TutorialFeature (T111f5b); зовёт вход
        private TutorialStep tutorialStep { get => tutorial.tutorialStep; } // пересылка: поле переехало в TutorialFeature (T111f5b); зовёт вход
        /// <summary>Голосовые команды (specs/player/trial-voice-menu.md, S84-S90, T82).</summary>
        internal readonly VoiceController voice; // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2), поле только для чтения
        /// <summary>Текущая ступень окна (S66, T70): PreGame до «Старта», Play с загруженной записью.</summary>
        internal Stage stage = Stage.Play; // internal: Regression/CaptureRunRegression (T111f8sr)
        /// <summary>Корень игровой площади (S69, T68): игровой экран или экраны до трека;
        /// размеры задаёт обёртка (ApplyPlayArea), все расчёты размеров меряют shell, то есть
        /// площадь, а не окно (T109lf).</summary>
        internal readonly Grid shell = new Grid(); // internal: Regression/PreGameUiChecks (К16-b)
        internal double speedFactor { get => carrierState.SpeedFactor; set => carrierState.SpeedFactor = value; } // internal: Regression/PreGameVoiceSpeedAngleRegression (К16-j)
        internal readonly GestureInput gestureInput;
    }
}
