// Startup/WindowFlowActions.cs — регистрации действий и условий строк окна (T111f8in3): тела
// RegisterFlowActions() и RegisterFlowGuards() из MainWindow.Input.cs перенесены слово в слово;
// в окне остаются переходники одной строкой. Члены окна читаются через параметр window,
// в том числе внутри лямбд.
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Регистрации действий и условий строк окна (T111f8in3): мосты зовут прежние методы окна
    /// и фичи попытки, условия строк только читают данные.
    /// </summary>
    internal static class WindowFlowActions
    {
        /// <summary>Регистрация действий по именам из таблицы переходов (T111f2b2, принцип 9):
        /// мосты зовут прежний код окна (время действия не менялось, К2); строки «нет» ступени
        /// Play зовут код веток снятого моста LegacyShake (T111f3b0), остальные действия
        /// ступени Play — существующие методы окна. Строки Back и прочие источники приходят
        /// в T111f2c — здесь не регистрируются.</summary>
        internal static void RegisterActions(MainWindow window)
        {
            // мёртвые регистрации мостов сняты (T111f4k3a): LegacyHeadYes и LegacyHeadNo
            // сняты раньше (T111f4k2), у LegacyTutorialShake, LegacyCameraRowBack,
            // LegacyCloseProfiles и LegacyCancelEditor строк в таблице нет: покачивание и
            // «назад» ведут строки шагов (S80, T111f4c, T111f4f)
            // «назад» шапки (T111f2c2): команда Back кнопки ведёт через таблицу в тот же
            // GoBack(), куда шапка звала прямо; переключатель внутри решает по текущему
            // экрану.
            window.actions.Register("HeaderBack", step => window.preGame.GoBack());

            // листание экранов до игры (T111f11b, S4): строка PageNext/PagePrev ведёт
            // командой, как листание у края на паузе; знак даёт вид команды
            window.actions.Register(Targets.PreGamePage, step => window.preGame.TurnPage(step.Command.Kind == CommandKind.PageNext ? 1 : -1));

            // строки «нет» экранов (T111f2b2): действие строки; ответ головой, как и мышь,
            // идёт командами Confirm и Cancel по строкам шагов (T111f4k3a: перехват
            // «нет» экрана-вопроса в обёртке снят)
            window.actions.Register("ShowMenu", step => window.preGame.Show(PreGameScreen.Menu));
            window.actions.Register("ShowStyles", step => window.preGame.Show(PreGameScreen.Styles));
            window.actions.Register("ShowRecords", step => window.preGame.Show(PreGameScreen.Records));
            window.actions.Register("ShowCamera", step => window.preGame.Show(PreGameScreen.Camera));
            window.actions.Register("CardBack", step => window.preGame.GoBack());
            window.actions.Register("ProfileBack", step => window.preGame.GoBack());
            window.actions.Register("ShowProfileEdit", step => window.preGame.GoBack());

            // строки Cancel ступени Play (T111f3a2): имена из таблицы переходов; с T111f3b0
            // покачивание и «Нет» идут по настоящим строкам — мост LegacyShake снят

            // продолжение с паузы: одна строка-действие на три вида команды (Cancel покачиванием,
            // кнопка, Resume)
            window.actions.Register("Resume", step => window.attemptFeature.Resume());
            window.actions.Register("ResumeTail", step => window.attemptFeature.ResumeTail());
            window.actions.Register("ResumeWithRollback", step => window.attemptFeature.ResumeWithRollback());
            window.actions.Register("RestartFromEnd", step => window.attemptFeature.RestartFromEnd(step.From.Name));
            window.actions.Register("PauseCameraClose", step => window.attemptFeature.PauseCameraClose()); // действие по эффекту (B5): шаг пишет автомат
            window.actions.Register("PauseViewsClose", step => window.attemptFeature.ClosePauseViewsToCamera()); // тонкий метод фичи (T111f3b3)

            // действия ступени Play (T111f3b0, T111f3b3): тела — существующие методы окна и
            // фичи попытки; с T111f3b3 зарегистрированы все действия ступени Play, включая
            // тонкие методы экранов паузы. С задач этапа B (изменение
            // specs/player/architecture-change.md) действия ступени Play по эффекту
            // зовут фичу напрямую; регистрация AttemptStart снята в B7d-2: строк с этим
            // действием в таблице нет с B4. С задачи C1b изменения автомата третий аргумент
            // регистрации — причина журнала для смен не от ввода (часы, поза остановки, конец
            // носителя): её ставит координатор до смены шага, тела действий причин не пишут
            window.actions.Register("Start", step => window.attemptFeature.Start());
            window.actions.Register("StartHeld", step => window.attemptFeature.StartHeld(step.From.Name)); // From.Name — прежний шаг строки для диагностики рестарта (C1c-2)
            window.actions.Register("Restart", step => window.attemptFeature.Restart(step.From.Name));
            window.actions.Register("RestartHeld", step => window.attemptFeature.RestartHeld(step.From.Name));
            window.actions.Register("RestartCountdown", step => window.attemptFeature.RestartCountdown(step.From.Name));
            window.actions.Register("Pause", step => window.attemptFeature.Pause());
            window.actions.Register("PauseByStopPose", step => window.attemptFeature.PauseByStopPose(Targets.Number(step)), "поза остановки танца");
            window.actions.Register("PrepareEnd", step => window.attemptFeature.PrepareEnd(), "часы: отсчёт");
            window.actions.Register("PrepareEndTail", step => window.attemptFeature.PrepareEndTail(), "часы: отсчёт");
            window.actions.Register("PrepareEndRestart", step => window.attemptFeature.PrepareEndRestart(step.From.Name), "часы: отсчёт");
            window.actions.Register("PrepareEndHalted", step => window.attemptFeature.PrepareEndHalted(), "часы: отсчёт");
            window.actions.Register("PauseCameraOpen", step => window.attemptFeature.PauseCameraOpen()); // действие по эффекту (B5)
            window.actions.Register("PauseAndOpenPauseCamera", step => window.attemptFeature.PauseAndOpenPauseCamera());
            window.actions.Register("AttemptFinish", step => window.attemptFeature.AttemptFinish(), "конец трека"); // действие по эффекту (B4): шаг пишет автомат
            window.actions.Register("PreviewEnd", step => window.StopPreviewByButton());
            window.actions.Register("PreviewCountdownEnd", step => window.attemptFeature.PreviewCountdownEnd(), "часы: отсчёт"); // конец отсчёта поверх показа (B4)
            window.actions.Register("CountdownTickStep", step => window.attemptFeature.CountdownTickStep());
            window.actions.Register("CountdownEnd", step => window.attemptFeature.CountdownEnd(step.From.Name), "часы: отсчёт");
            window.actions.Register("CountdownRestart", step => window.attemptFeature.CountdownRestart()); // выход из ожидания позы (редакция 4, T111f3b4)
            window.actions.Register("LeaveAttempt", step => window.BackToLibrary());
            window.actions.Register("LeaveFinal", step => window.FinalToTracks()); // снятие карточки итогов и выход без записи шага (B6): FinalToTracks зовёт ядро без перехода

            // выбор положения, второй ракурс и число ракурсов: аргумент составной цели
            // «имя:значение» — часть цели после двоеточия
            window.actions.Register("SwitchAngle", step => window.SwitchAngle(Targets.AfterColon(step)));
            window.actions.Register("PauseSecondView", step =>
            {
                window.PickSecondView(Targets.Number(step)); // второй ракурс запоминается, сохраняется, второй вид сразу (S132, S134)
                window.RefreshPauseCameraScreens(); // после второго ракурса — обновление экранов (спека, «Действия», T111f3b3)
            });
            window.actions.Register("PauseViewsCount", step =>
            {
                window.SetViewsCount(Targets.Number(step)); // число ракурсов сразу и с сохранением (S130, S134)
                window.RefreshPauseCameraScreens(); // «Второй ›» и подсветка числа — как у game.PauseViewsCountSelected
            });
            window.actions.Register("PreviewEndByCarrier", step => window.attemptFeature.PreviewEndByCarrier(), "конец трека"); // конец носителя в показе (B4)
            window.actions.Register("PreviewEndByPose", step => window.attemptFeature.PreviewEndByPose(), "поза остановки танца"); // поза остановки в показе (B4): шаг пишет автомат

            // тонкие методы экранов паузы (T111f3b3): вид поднимает событие, окно подаёт
            // команду Press, экран меняет действие таблицы
            window.actions.Register("PauseViewsOpen", step => window.attemptFeature.OpenPauseViewsScreen());
            window.actions.Register("PauseSecondRowOpen", step => window.attemptFeature.OpenPauseSecondRow());
            window.actions.Register("PauseMainRow", step => window.attemptFeature.OpenPauseMainRow());
            window.actions.Register("PauseCameraPage", step => window.attemptFeature.TurnPauseCameraPage(step.Command.Kind == CommandKind.PageNext ? 1 : -1));
        }


        /// <summary>Регистрация условий строк по именам из таблицы (specs/player/architecture-change.md,
        /// этап B: рестарт и старт — B2, плей/пауза и поза остановки — B1 и B3): условие только
        /// читает данные и прежний шаг.</summary>
        internal static void RegisterGuards(MainWindow window)
        {
            window.guards.Register(PlayGuards.GateWanted, step => window.attemptFeature.StartGateWanted());
            window.guards.Register(PlayGuards.CountdownRunning, step => window.attemptFeature.CountdownRunning());
            window.guards.Register(PlayGuards.CountdownNotLastTick, step => window.attemptFeature.CountdownNotLastTick());
            window.guards.Register(PlayGuards.CarrierOpen, step => window.attemptFeature.CarrierOpen());
            window.guards.Register(PlayGuards.CarrierClosed, step => window.attemptFeature.CarrierClosed());
            window.guards.Register(PlayGuards.CarrierAtEnd, step => window.attemptFeature.CarrierAtEnd());
            window.guards.Register(PlayGuards.MusicEnded, step => window.attemptFeature.MusicEnded());
            window.guards.Register(PlayGuards.CarrierMoving, step => window.attemptFeature.CarrierMoving());
            window.guards.Register(PlayGuards.Rollback, step => PlaySteps.HasStopSuffix(step.From.Step));
            window.guards.Register(PlayGuards.GameUi, step => window.attemptFeature.GameUi());
            window.guards.Register(PlayGuards.CameraScreensOnPlay, step => window.attemptFeature.CameraScreensOnPlay());
            window.guards.Register(PlayGuards.AngleAvailable, step => window.AngleAvailable(Targets.AfterColon(step)));
        }
    }
}
