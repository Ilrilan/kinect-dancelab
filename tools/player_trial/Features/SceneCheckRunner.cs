// Features/SceneCheckRunner.cs — запуск и тик быстрой проверки сцены как сущность (T111f8sl29,
// specs/player/trial-architecture.md, раздел «Фичи», шаблон выноса фичи): тела переехали из
// SceneCheckFeature.cs слово в слово (принцип 11). Данные — через узкие поверхности
// ISceneCheckHost, ISceneCheckView и состояние SceneCheckState; приём показа передан из окна,
// раковина событий до игры — та же, что у фичи.
using System;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Запуск и тик быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s,
    /// T110s3): открытие после входа, старт, тик приёма точек, шаг линзы таблицы, приём точки,
    /// пропуск. Состояние — SceneCheckState, показ — ISceneCheckView, члены окна вне области —
    /// ISceneCheckHost.</summary>
    internal sealed class SceneCheckRunner
    {
        private readonly ISceneCheckHost host;
        private readonly ISceneCheckView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SceneCheckState state; // состояние проверки (T111f8sl29)
        private readonly SceneSetupShowAccept sceneCheckAccept; // передан из окна: создаётся в его конструкторе с константой дрейфа окна (T110ae2)
        private readonly IPreGameFlow flow; // раковина событий до игры: приём точки и автоуход итога ведут события (T111f4, часть e)
        private readonly SessionJournal? journal;

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение через поверхность,
        // имена сохранены — перенесённые тела не менялись
        private SceneSettings scene => host.Scene;
        private PlayerSession? session => host.Session;
        private bool gesturesFrozen => host.GesturesFrozen;
        private ReconstructedPose? gestureDemoPose => host.GestureDemoPose;
        private ReconstructedPose? NearestPoseForGestures() => host.NearestPoseForGestures();
        private ScreenPlane? GestureScreenPlane() => host.GestureScreenPlane();
        private double shellWidth => host.ShellWidth;
        private double shellHeight => host.ShellHeight;

        /// <summary>Трекер руки быстрой проверки (S114, T110s3): тот же GestureTracker, что на
        /// шаге показов полной настройки (T110s2); даёт признак остановки и точку остановки.</summary>
        private readonly GestureTracker sceneCheckTracker = new GestureTracker();

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public SceneCheckRunner(ISceneCheckHost host, ISceneCheckView preGame, SceneCheckState state,
            SceneSetupShowAccept sceneCheckAccept, IPreGameFlow flow, SessionJournal? journal)
        {
            this.host = host;
            this.preGame = preGame;
            this.state = state;
            this.sceneCheckAccept = sceneCheckAccept;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            this.journal = journal;
        }

        /// <summary>
        /// Быстрая проверка сцены открывается после входа с пройденным ритуалом (S114) и после
        /// обучения (T110d: прежде для профиля без пройденного обучения она не показывалась
        /// никогда). Экран сцены есть: проверка трёх точек (specs/player/trial-scene.md, S114,
        /// T109s). Экрана нет: проверка не идёт — предложение «Настроить сцену»/«Позже» с ответом
        /// головой (S114, S121, T110b). Если после входа открылось обучение, ни то ни другое его
        /// не перебивает. Без сенсорной сессии ни проверка, ни предложение не открываются (S114:
        /// проверка после ритуала, а ритуал есть только с сенсором; без сенсора нет и ожидания
        /// начальной позы, S105): EnterAs из регрессий и входа без сенсора ничего не открывает.
        /// </summary>
        internal void OpenSceneCheckAfterLogin()
        {
            if (session == null || preGame.CurrentScreen != PreGameScreen.Menu)
            {
                return;
            }

            if (scene.Screen == null)
            {
                // Экрана сцены нет (S114, T110b): не оставлять игрока в меню — предложение настройки
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                return;
            }

            StartSceneCheck();
        }

        /// <summary>Запуск быстрой проверки (S114, T109s): игрок стоит в точке ритуала, игра
        /// подсвечивает первую точку и ждёт показ остановленной рукой; «Позже» пропускает.</summary>
        internal void StartSceneCheck()
        {
            preGame.SetSceneCheckNoScreen(false); // обычная проверка точками, не предложение (T110b)
            preGame.SetSceneCheckOverTolerance(false); // обычная проверка, не результат выше допуска (T110s3)
            state.sceneCheckFailed = false; // новая проверка: признак «выше допуска» сброшен (T111f4, часть e)
            state.sceneCheckActive = true;
            state.sceneCheckIndex = 0;
            state.sceneCheckClock = 0.0;
            sceneCheckTracker.Reset();
            sceneCheckAccept.Reset();
            preGame.SetSceneCheckHold(0.0);
            Array.Clear(state.sceneCheckErrors, 0, state.sceneCheckErrors.Length);
            preGame.Show(PreGameScreen.SceneCheck);
            UpdateSceneCheckUi();
        }

        /// <summary>
        /// Тик быстрой проверки (specs/player/trial-scene.md, S114, T110s3): курсор жеста на этом
        /// экране спрятан, руку читает трекер проверки из кадра жестов. Приём показа — тот же
        /// механизм, что на шаге показов полной настройки (T110s2): удержание копится, пока луч
        /// остановлен (Pointing.Still), время удержания из настроек (S125, T110ac, T110ae2), сброс при
        /// дрейфе точки остановки больше SceneSetupHoldDriftDeg; вокруг точки растёт кольцо заполнения.
        /// Кружок стоит на макете в долях SceneCheckPoints; образец — положение кружка в системе
        /// координат курсора (u = x/ширина площади, v = 1 − y/высота). Ошибка точки —
        /// SceneCheckAimError.Residual (T111f8sl20), ResidualM по экрану, которым играл бы курсор
        /// (GestureScreenPlane()). После третьей точки средняя ошибка решает (FinishSceneCheck).
        /// </summary>
        internal void StepSceneCheck(double dt)
        {
            if (state.sceneCheckDoneUntil > 0.0)
            {
                // итог проверки простаивает на экране с результатом (S126, T110ac):
                // часы проверки идут, по достижении срока шаг ведёт строка таблицы —
                // фича подаёт Elapsed, Show(Menu) делает действие строки (T111f4, часть e)
                state.sceneCheckClock += dt;
                if (state.sceneCheckClock >= state.sceneCheckDoneUntil)
                {
                    journal?.Reason("часы: итог проверки"); // автоуход итога не от ввода (T110ad4)
                    // сначала событие: автомат читает шаг Done, пока срок стоит (T111f4n)
                    flow.Emit(CommandKind.Elapsed, null); // строка шага Done: Menu, SceneCheck.Skipped
                    state.sceneCheckDoneUntil = -1.0; // после подачи срок сбрасывается, чтобы тик не подавал событие повторно
                }

                return;
            }

            if (gesturesFrozen || !state.sceneCheckActive || preGame.CurrentScreen != PreGameScreen.SceneCheck)
            {
                return;
            }

            journal?.Reason("часы: быстрая проверка"); // шаги проверки ведут часы (T110ad2, таблица контракта)
            var mock = preGame.SceneCheckViewRect();
            if (mock.IsEmpty || mock.Width <= 0 || mock.Height <= 0)
            {
                return; // макет ещё не размечен: кадры не идут, удержание не копится
            }

            state.sceneCheckClock += dt;
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var frame = sceneCheckTracker.Update(state.sceneCheckClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillTip - pointing.StillOrigin).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);
            var accepted = sceneCheckAccept.Feed(state.sceneCheckClock, still, stopDir);
            preGame.SetSceneCheckHold(sceneCheckAccept.Progress); // кольцо заполнения (S114, T110s3)
            if (!accepted)
            {
                return;
            }

            // образец: кружок на макете в долях SceneCheckPoints, в системе координат курсора
            // (та же площадь, в которой ходит курсор жеста, S114, T110s3); прицел и остаток
            // считаются в SceneCheckAimError.Residual (T111f8sl20)
            var (targetU, targetV) = SceneCheckState.SceneCheckPoints[state.sceneCheckIndex];
            state.sceneCheckErrors[state.sceneCheckIndex] = SceneCheckAimError.Residual(
                mock, targetU, targetV, shellWidth, shellHeight, pointing, GestureScreenPlane());
            System.Media.SystemSounds.Asterisk.Play(); // сигнал приёма, как в полной настройке (T110s2)
            // приём точки: шаг ведёт строка таблицы (T111f4, часть e) — фича подаёт
            // SceneCheckPoint, счётчик и экран обновляет действие строки (PointTaken),
            // на третьей точке строка шага Point3 выбирает итог условием SceneCheckPassed
            flow.Emit(CommandKind.SceneCheckPoint, null);
        }

        /// <summary>Шаг быстрой проверки для линзы таблицы (T111f4, часть e,
        /// specs/player/trial-pregame-states.md, «Быстрая проверка (экран SceneCheck)»):
        /// срок итога задан — Done; проверка не идёт и итог выше допуска — Failed;
        /// проверка не идёт и экрана сцены нет — NoScreen; иначе по номеру точки —
        /// Point1, Point2, Point3.</summary>
        internal string Step()
        {
            if (state.sceneCheckDoneUntil > 0.0)
            {
                return "Done"; // итог стоит с результатом до автоухода (S126, T110ac)
            }

            if (!state.sceneCheckActive && state.sceneCheckFailed)
            {
                return "Failed"; // точность ниже допуска (S114, T110s3)
            }

            if (!state.sceneCheckActive && scene.Screen == null)
            {
                return "NoScreen"; // «Настроить сцену»/«Позже» (S114, T110b)
            }

            return state.sceneCheckIndex switch
            {
                0 => "Point1",
                1 => "Point2",
                _ => "Point3",
            };
        }

        /// <summary>Приём точки по строке таблицы (T111f4, часть e): счётчик точек плюс
        /// один и обновление экрана; зовётся действием SceneCheck.PointTaken.</summary>
        internal void PointTaken()
        {
            state.sceneCheckIndex++;
            UpdateSceneCheckUi();
        }

        /// <summary>«Позже» на быстрой проверке (S114, T109s): пропуск без записи, главное меню;
        /// состояние «ошибка выше допуска» сбрасывается (T110s3).</summary>
        internal void SkipSceneCheck()
        {
            state.sceneCheckActive = false;
            state.sceneCheckFailed = false; // уход из проверки: признак «выше допуска» сброшен (T111f4, часть e)
            preGame.SetSceneCheckOverTolerance(false);
            if (preGame.CurrentScreen == PreGameScreen.SceneCheck)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }

        /// <summary>Экран быстрой проверки: подсвеченная точка и счётчик «1 из 3» (S114, T109s).</summary>
        private void UpdateSceneCheckUi()
        {
            var (u, v) = SceneCheckState.SceneCheckPoints[state.sceneCheckIndex];
            preGame.SetSceneCheckPoint(u, v);
            preGame.SetSceneCheck(state.sceneCheckIndex + 1, SceneCheckState.SceneCheckPoints.Length, string.Empty);
        }
    }
}
