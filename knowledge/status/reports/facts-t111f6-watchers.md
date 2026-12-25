# T111f6a: facts: journal watchers and journal line authors (read-only)

Repo copy: C:/work/dancelab-wt/ja6. Brief: .pm/briefs/audit/T111f6a.md. Facts only, refs file:line, no recommendations.

Коммит копии: 35132dd7 (git rev-parse). Все пути относительно корня копии.

## 0. Механизм наблюдателей (факты)

- SessionJournal.Watch: определение tools/player/SessionJournal.cs:87-95; регистрирует наблюдателя в ValueWatchers.Add (SessionJournal.cs:94; tools/player/ValueWatchers.cs:38-41).
- Опрос: приватный Observe() зовётся из BeginTick (SessionJournal.cs:105), EndTick (SessionJournal.cs:121), Input (SessionJournal.cs:148), Reason (SessionJournal.cs:161). Строку kind "state" пишет SessionJournal.cs:268 (what, from, to, reason).
- Правила опроса: ValueWatchers.Observe: tools/player/ValueWatchers.cs:46-81; значения по порядку регистрации (48), первое наблюдение без строки (60-64), причина строки = pendingReason ?? reasonWithoutInput (72), причина "auto" инкрементирует счётчик Unexplained (74-77).
- BeginTick/EndTick окна: tools/player/MainWindow.Startup.cs:47 (BeginTick), :54 (EndTick).
- Регистрация наблюдателей окна: RegisterJournalWatchers: tools/player/MainWindow.Journal.cs:40-64; вызывается из tools/player/Startup/WindowJournal.cs:51.
- Методы с именем Watch вне журнала (не наблюдатели журнала): AttemptSessionWatchdog.Watch: tools/player/Features/AttemptSessionWatchdog.cs:53 (сторож сессии Nuitrack: проверка SkeletonFps и рестарт, строки 55-68; обращений к журналу в теле нет); SensorSessionController.WatchAttemptSession: tools/player/Features/SensorSessionController.cs:88 (пересылка в watchdog.Watch).

## 1. Таблица наблюдателей (12 строк)

Автомат: таблица PlayerFlow: src/DanceLab.Core/Flow/PlayerFlow.cs:44; ступени Stage: src/DanceLab.Core/Flow/Screens.cs:8-12; экраны PreGameScreen: src/DanceLab.Core/Flow/Screens.cs:18-81; шаги ступени Play: src/DanceLab.Core/Flow/PlaySteps.cs:14-66 (WaitStartPose, Countdown, Prepare, Playing, Paused, PauseMenu, PauseCamera, PauseViews, Final, Preview + четыре с суффиксом .Stop); имя состояния: Stage.Screen.Step: src/DanceLab.Core/Flow/FlowModel.cs:29-43. Строки переходов автомата (kind "flow") пишет координатор: tools/player/Flow/FlowCoordinator.cs:169 (переход по строке таблицы), :64 (программный переход NoteProgram), :116 (догон шага на том же экране), :140 (отказ по условию); вне ступени Play автомат следует за окном через Jump без строки (FlowCoordinator.cs:104-118), кроме догона (:116).

| N | file:line | Имя | Что читает при опросе (объявления) | Пишет | Относится к автомату | Та же смена отдельной строкой | Итог |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | MainWindow.Journal.cs:43 | stage | поле stage (MainWindow.Input.cs:262, тип Stage из src/DanceLab.Core/Flow/Screens.cs:8) | state: what=stage, from, to (SessionJournal.cs:268); причина auto | ступень: часть состояния автомата (FlowModel.cs:29-43) | да: flow-строки координатора (FlowCoordinator.cs:169, 64, 116, 140); вне координатора stage пишут напрямую (MainWindow.Login.cs:45, сеттер ILoginHost.Stage): покрыты ли все такие смены flow-строкой, не подтверждено | дублирует (для переходов, проведённых координатором); полнота покрытия: не подтвердил |
| 2 | MainWindow.Journal.cs:44 | screen | preGame.CurrentScreen (MainWindow.Startup.cs:186; PreGameChrome.cs:158; запись PreGameChrome.Navigation.cs:114) | state; причина auto | экран до игры: часть состояния автомата | да: flow-строки (FlowCoordinator.cs:169, 64, 116, 140) | дублирует (для переходов координатора); полнота: не подтвердил |
| 3 | MainWindow.Journal.cs:45 | ui | settingsState.UiMode (MainWindow.cs:90; tools/player/Startup/WindowSettingsState.cs:34) | state; причина auto | вне автомата (оформление окна) | в месте переключения клавишей F4: строка input "key" (WindowKeys.cs:36, условие 33-34; переключение :57-61 через SetUiMode -> UiModeSwitcher.cs:108); в tools/player/Features/UiModeSwitcher.cs обращений к журналу grep не нашёл | не дублирует (автоматом не пишется) |
| 4 | MainWindow.Journal.cs:46 | gestures | gestures.Enabled (MainWindow.Input.cs:240; GestureController.cs:64) | state; причина auto | вне автомата | в месте переключения клавишей G: строка input "key" (WindowKeys.cs:36; присваивание Enabled: WindowKeys.cs:70); других записей Enabled grep не нашёл | не дублирует |
| 5 | MainWindow.Journal.cs:47 | duo | DuoLoginEngaged(): MainWindow.Login.cs:99 -> login (MainWindow.Login.cs:42, LoginFeature) -> LoginFeature.cs:140 -> LoginEntryStep.cs:175 | state; причина auto | вне автомата (признак фичи входа; шаги входа в таблице: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs:15-19) | при выборе места вдвоём: input nod/shake «место: …» (Features/LoginDuoAnswers.cs:85); flow-строки шагов входа (FlowCoordinator.cs:169). Отдельной строки о смене самого булева признака duo не найдено | не подтвердил (отдельная строка не найдена поиском по вызовам Input/Note/Reason) |
| 6 | MainWindow.Journal.cs:48-50 | ritual | DuoLoginEngaged() + windowLoginState.DuoRitualState (MainWindow.cs:92; Features/WindowLoginState.cs:47) либо ritualState.LastRitualState.Phase (MainWindow.cs:91; Features/WindowRitualState.cs:37; enum RitualPhase: src/DanceLab.Core/Profiles/RitualPhase.cs:4-27: Waiting, Settle, ArmsOut, ArmsUp, ArmsDown, Done, TimedOut) | state; причина «счёт ритуала телом игрока» | вне автомата (фаза ритуала фичи; фича подаёт событие LoginOutcome, шаги Done.*, TimedOut.*: PlayerFlow.PreGame.Login.cs:40-53) | Reason «счёт ритуала телом игрока» (Features/LoginEntryStep.cs:156); event узнавания (Features/LoginSoloStep.cs:154; Features/LoginDuoStep.cs:130); Reason «часы: приветствие» (LoginSoloStep.cs:160); flow-строки шагов входа (FlowCoordinator.cs:169). Отдельной строки о смене самой фазы не найдено | не подтвердил |
| 7 | MainWindow.Journal.cs:51-57 | scene-setup | sceneSetupState (MainWindow.cs:93): SceneSetupActive (tools/player/SceneSetup/SceneSetupState.cs:45), Stage (там :47; enum SceneSetupStage: tools/player/SceneSetup/SceneSetupStage.cs:10-26: Diagonal, Ready, Place, Points, Retry, AccuracyLow, Done), SceneSetupRound (:92), Place (:54), SceneSetupPoint (:57) | state; причина «часы: настройка сцены» | экран SceneSetup имеет шаги в таблице (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs:33-38: строки шагов SceneSetup, 21 вариант на семи шагах); соответствие enum SceneSetupStage шагам таблицы: не прослежено | event «место: круг …» (Features/SceneSetupPlaceStep.cs:78); event отчёта точки (Features/SceneSetupPointsStep.cs:116); Reason «часы: итог настройки» (Features/SceneSetupTickRouter.cs:59); пересылка Note решателя (MainWindow.Solver.cs:86); flow-строки шагов (FlowCoordinator.cs:169) | дублирует частично (шаги экрана ведутся строками таблицы: PlayerFlow.PreGame.Scene.cs:3-8); смена полей SceneSetupState отдельной строкой: не подтвердил |
| 8 | MainWindow.Journal.cs:58-60 | scene-check | sceneCheckFeature (MainWindow.SceneCheck.cs:21): sceneCheckActive (Features/SceneCheckFeature.cs:50), sceneCheckIndex (Features/SceneCheckFeature.cs:53) | state; причина «часы: быстрая проверка» | экран SceneCheck с шагами NoScreen, Point1, Point2, Point3, Failed, Done (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs:31-38, 57-61) | приём точки идёт событием SceneCheckPoint из тика фичи (PlayerFlow.PreGame.Scene.cs:57-61) -> flow-строка (FlowCoordinator.cs:169); Reason «часы: быстрая проверка» (Features/SceneCheckRunner.cs:136); Reason «часы: итог проверки» (SceneCheckRunner.cs:122); event «проверка: средняя ошибка …» (Features/SceneCheckFinish.cs:55) | дублирует частично |
| 9 | MainWindow.Journal.cs:61 | paused | paused => attemptFeature.Paused (MainWindow.Play.cs:59, :54; AttemptFlags.cs:49-56: из flow.Step через PlaySteps.CarrierHalted (src/DanceLab.Core/Flow/PlaySteps.cs:119-122), вне ступени Play: carrier.Halted) | state; причина «поза остановки танца» | да: признак вычисляется из шага автомата; шаги паузы Paused/PauseMenu/PauseCamera/PauseViews (+.Stop): PlaySteps.cs:29-38, 62-65; строки шагов паузы: src/DanceLab.Core/Flow/PlayerFlow.PlayPause.cs:34-56 | flow-строка перехода шага (FlowCoordinator.cs:169); команда паузы идёт через общий вход (WindowKeys.cs:42 -> Input/KeyboardInput.cs:34, input "key" Space) | дублирует |
| 10 | MainWindow.Journal.cs:62 | final | finalShown => attemptFeature.FinalShown (MainWindow.Play.cs:62; AttemptFlags.cs:31: PlaySteps.IsFinal(flow.Step)) | state; причина «конец трека» | да: признак равен шагу Final автомата (PlaySteps.cs:41) | Reason «конец трека» (tools/player/Attempt/AttemptFinalizer.cs:97); event «попытка окончена» (AttemptFinalizer.cs:50); flow-строка перехода (FlowCoordinator.cs:169) | дублирует |
| 11 | MainWindow.Journal.cs:63 | people | PeopleWatch (MainWindow.Journal.cs:70-95): session (MainWindow.Capture.cs:245, PlayerSession), Latest (tools/player/PlayerSession.cs:140), TrackerId (PlayerSession.cs:83), NearestUserId, gesturePersonId (MainWindow.cs:168), playerPicker (MainWindow.Capture.cs:52; src/DanceLab.Core/Play/PlayerPicker.cs:88 PlayerId, :91 DuoId, :94 PlayerLost, :100 NewcomerId) | state; причина «сенсор» | вне автомата (сенсор, пикер людей) | sensor-такт раз в секунду с «людей N» (MainWindow.Journal.cs:102-125; GestureJournalState.cs:134 через Heartbeat: SessionJournal.cs:190-206); вход новичка: программный переход NoteProgram «возврат в начало» (MainWindow.Login.cs:128; FlowCoordinator.cs:64; specs/player/debug-journal.md:103). Отдельной строки о смене списка id/пикера не найдено | не подтвердил (частично: число людей повторяется в sensor-строке) |
| 12 | GestureController.cs:295 | hover | HoverWatch (GestureController.cs:320): selection.Element (GestureController.cs:48, GestureSelection) | state; причина «курсор жеста» | вне автомата (курсор жестов) | sensor-такт несёт курсор и цель (GestureJournalState.cs:134; комментарий MainWindow.Journal.cs:98-101; GestureController.cs:303-308); строки input несут курсор и голову (MainWindow.Input.cs:126-128; Input/GestureInput.cs:46, 59; GesturePresses.cs:152, 180). Отдельной строки именно о смене цели не найдено | дублирует частично (цель под курсором повторяется в sensor и input); отдельная строка смены: не подтвердил |

## 2. Авторы строк журнала

### 2.1. Открытые методы SessionJournal (tools/player/SessionJournal.cs)

| Метод | file:line | Сигнатура | Какая строка |
| --- | --- | --- | --- |
| Start | SessionJournal.cs:59 и :65 (перегрузка с часами, internal) | public static SessionJournal? Start(string sessionsRoot, string startDetails) | start (:73) |
| Watch | SessionJournal.cs:87 | public void Watch(string name, Func<string> value, string reasonWithoutInput = "auto") | строк сам не пишет |
| BeginTick | SessionJournal.cs:98 | public void BeginTick() | сам не пишет (опрос) |
| EndTick | SessionJournal.cs:114 | public void EndTick() | slow (:125, :130) |
| Input | SessionJournal.cs:141 | public void Input(string what, string details) | input (:149) |
| Reason | SessionJournal.cs:154 | public void Reason(string text) | сам не пишет (опрос, :161) |
| Note | SessionJournal.cs:166 | public void Note(string kind, string details) | строка заданного вида (:183); debug подряд не повторяется (:173-181) |
| Heartbeat | SessionJournal.cs:190 | public bool Heartbeat(string details) | sensor (:204), не чаще раза в секунду |
| Error | SessionJournal.cs:209 | public void Error(string where, Exception error) | error (:228), сразу на диск |
| Dispose | SessionJournal.cs:233 | public void Dispose() | exit (:245) |
| Print | SessionJournal.cs:260 | public static string Print(IEnumerable<string> lines) | читает, не пишет |
| Unexplained | SessionJournal.cs:49 | public int Unexplained { get; } | счётчик state с причиной auto (ValueWatchers.cs:36) |

kind "state" пишет приватный Observe (SessionJournal.cs:266-268). Вызовы BeginTick/EndTick окна: MainWindow.Startup.cs:47 и :54. Start зовёт Startup/WindowJournal.cs:33; Dispose: MainWindow.Capture.cs:240.

### 2.2. Места вызова записи строк вне SessionJournal.cs и вне Flow/

Занятие: попытка, вход, настройка сцены, быстрая проверка, профили, сцена, настройки, голос, журнал и т.д. «Посторонний»: часть окна, источник ввода, стартовая обвязка или проверка Regression/.

| N | file:line | Класс.метод | Строка (kind, имя) | Занятие | Кто пишет |
| --- | --- | --- | --- | --- | --- |
| 1 | GestureController.cs:282 | GestureController.Step | input "hold" | попытка/меню: нажатие удержанием курсора | источник ввода (владелец курсора: MainWindow.Journal.cs:99-101) |
| 2 | GesturePresses.cs:152 | GesturePresses.HandleSideArmPress | input "side-arm" | ввод жестов | источник ввода |
| 3 | GesturePresses.cs:180 | GesturePresses.HandleFootPress | input "foot" | ввод жестов | источник ввода |
| 4 | GestureJournalState.cs:134 | GestureJournalState.WriteSensorLine | sensor (Heartbeat) | сенсор: такт, часть курсора и головы | владелец курсора (GestureController.WriteSensorLine: GestureController.cs:303) |
| 5 | MainWindow.Capture.cs:238 | MainWindow (StopNow) | event «запись скелета: N кадров» | журнал: закрытие сеанса | окно (MainWindow.*) |
| 6 | MainWindow.Journal.cs:112 | MainWindow.JournalSensor | gap «нет кадров N с» | сенсор: пропуск кадров | окно |
| 7 | MainWindow.Journal.cs:198 | MainWindow.SayDebug | debug | журнал: отладочная строка окна | окно |
| 8 | MainWindow.Login.cs:120 | MainWindow.ReturnToStart | Reason «возврат в начало: …» | вход/выход из попытки | окно |
| 9 | MainWindow.Login.cs:124 | MainWindow.ReturnToStart | Reason «возврат в начало: …» | вход | окно |
| 10 | MainWindow.Login.cs:128 | MainWindow.ReturnToStart -> coordinator.NoteProgram | flow (тело в FlowCoordinator.cs:64) | программный переход «возврат в начало» | окно вызывает координатора |
| 11 | MainWindow.Input.cs:126 | MainWindow.OnGestureActivated | input "activate" | ввод жестов | окно |
| 12 | MainWindow.Solver.cs:86 | MainWindow.ISceneSetupSolverHost.Note | Note(kind, details) пересылкой | настройка сцены | окно (пересылка фиче) |
| 13 | Attempt/AttemptFinalizer.cs:50 | AttemptFinalizer.ShowFinalCore | event «попытка окончена» | попытка: итоги | владелец попытки (Attempt/) |
| 14 | Attempt/AttemptFinalizer.cs:97 | AttemptFinalizer.FinishPlayback | Reason «конец трека» | попытка | владелец попытки |
| 15 | Attempt/AttemptRestart.cs:77 | AttemptRestart.StartCore | event «попытка: <запись>, игроки …» | попытка: старт | владелец попытки |
| 16 | Features/AttemptFlowCommands.cs:123 | AttemptFlowCommands.ResumeOrHold | Reason «смена ракурса» | попытка: пауза/ракурс | владелец попытки (Features/) |
| 17 | Features/AttemptFlowCommands.cs:139 | AttemptFlowCommands.HoldAtZero | Reason «носитель открыт» | попытка | владелец попытки |
| 18 | Features/CarrierEvents.cs:170 | CarrierEvents.MediaFailed | event «видео не открылось» | попытка: носитель | фича ракурсов/носителя |
| 19 | Features/LoginDuoAnswers.cs:85 | LoginDuoAnswers.ApplyDuoAnswer | input "nod"/"shake" «место: слева/справа» | вход вдвоём | фича входа |
| 20 | Features/LoginSoloStep.cs:154 | LoginSoloStep.StepRitual | event «узнавание: …» (DuoLoginText.RecognitionLine) | вход: счёт ритуала | фича входа |
| 21 | Features/LoginSoloStep.cs:160 | LoginSoloStep.StepRitual | Reason «часы: приветствие» | вход | фича входа |
| 22 | Features/LoginEntryStep.cs:156 | LoginEntryStep.UpdateRitual | Reason «счёт ритуала телом игрока» | вход: счёт ритуала | фича входа |
| 23 | Features/LoginDuoStep.cs:130 | LoginDuoStep.StepRitualDuo | event «узнавание: слева/справа …» | вход вдвоём | фича входа |
| 24 | Features/ProfilesFeature.cs:239 | ProfilesFeature.SaveProfiles | event «профили сохранены: N профилей» | профили | фича профилей |
| 25 | Features/SceneCheckRunner.cs:122 | SceneCheckRunner.StepSceneCheck | Reason «часы: итог проверки» | быстрая проверка | фича проверки сцены |
| 26 | Features/SceneCheckRunner.cs:136 | SceneCheckRunner.StepSceneCheck | Reason «часы: быстрая проверка» | быстрая проверка | фича проверки сцены |
| 27 | Features/SceneCheckSceneStore.cs:49 | SceneCheckSceneStore.SaveScene | event «сцена сохранена: версия N» | сцена | фича сцены |
| 28 | Features/SceneCheckFinish.cs:55 | SceneCheckFinish.FinishSceneCheck | event «проверка: средняя ошибка …» | быстрая проверка | фича проверки сцены |
| 29 | Features/SceneSetupPointsStep.cs:116 | SceneSetupPointsStep.StepSceneSetupPoints | event (report.Journal) | настройка сцены: приём точки | фича настройки сцены |
| 30 | Features/SceneSetupPlaceStep.cs:78 | SceneSetupPlaceStep.StepSceneSetupPlace | event «место: круг N …» | настройка сцены | фича настройки сцены |
| 31 | Features/SceneSetupTickRouter.cs:59 | SceneSetupTickRouter.StepSceneSetup | Reason «часы: итог настройки» | настройка сцены | фича настройки сцены |
| 32 | Features/SettingsFeature.cs:226 | SettingsFeature.ApplyTuning | event «настройка: удержание …» | настройки | фича настроек |
| 33 | Features/VoiceGate.cs:90 | VoiceGate.OnVoiceStatusChanged | event «голос: <состояние>» | голос | фича голоса |
| 34 | Features/VoiceGate.cs:106 | VoiceGate.ToggleVoice | input "voice-toggle" «вкл/выкл» | голос | фича голоса |
| 35 | Input/KeyboardInput.cs:34 | KeyboardInput.PlayPause | input "key" Space | попытка: пауза/продолжение | источник ввода |
| 36 | Input/KeyboardInput.cs:45 | KeyboardInput.Restart | input "key" R | попытка: рестарт | источник ввода |
| 37 | Input/GestureInput.cs:46 | GestureInput.Shake | input "shake" «покачивание…» | ввод жестов | источник ввода |
| 38 | Input/GestureInput.cs:59 | GestureInput.Nod | input "nod" «кивок без выбранного элемента…» | ввод жестов | источник ввода |
| 39 | Input/VoiceInput.cs:66 | VoiceInput.Command | input "voice" «фраза: действие» | голос: команды | источник ввода |
| 40 | Regression/PreGamePlaybackRegression.cs:59 | PreGamePlaybackRegression.Run | Reason «регрессия» | проверка паузы | проверка Regression/ (посторонний) |
| 41 | Regression/PreGamePlaybackRegression.cs:90 | PreGamePlaybackRegression.Run | Reason «регрессия» | проверка паузы | проверка Regression/ |
| 42 | Regression/RegressionChecks.cs:34 | RegressionChecks.Assert | Reason «регрессия» | проверки | проверка Regression/ |
| 43 | Startup/WindowJournal.cs:33 | WindowJournal.Start | SessionJournal.Start -> start | журнал: старт сеанса | стартовая обвязка окна |
| 44 | Startup/WindowJournal.cs:43 | WindowJournal.Start | Error (dispatcher) | журнал: ошибки | стартовая обвязка окна |
| 45 | Startup/WindowJournal.cs:46 | WindowJournal.Start | Error (appdomain) | журнал: ошибки | стартовая обвязка окна |
| 46 | Startup/WindowJournal.cs:49 | WindowJournal.Start | Error (task) | журнал: ошибки | стартовая обвязка окна |
| 47 | Startup/WindowJournal.cs:71 | WindowJournal.RegisterClickHandler | input "click" «имя кнопки» | ввод: клик мышью | стартовая обвязка окна |
| 48 | Startup/WindowStartup.cs:30 | WindowStartup.Apply | event «сцена при старте: …» | сцена: старт | стартовая обвязка окна |
| 49 | Startup/WindowKeys.cs:36 | WindowKeys.OnPreviewKeyDown | input "key" (F4, F11; в Game: G, V) | ввод: клавиши | окно (Startup/) |
| 50 | MainWindow.Capture.cs:240 | MainWindow (StopNow) | Dispose -> exit | журнал: закрытие сеанса | окно |
| 51 | Regression/CatalogRegression.cs:44 |: | только комментарий про journal?.Reason(«регрессия»), вызова в файле нет |: | комментарий |

### 2.3. Счёт мест записи

- Мест вызова записи строк журнала вне SessionJournal.cs и вне Flow/: 50 (строки 1-50 таблицы выше; строка 51: комментарий без вызова; строка 10: вызов NoteProgram, тело строки в FlowCoordinator.cs:64).
- Из них фичи (владельцы занятия, Features/ и Attempt/): строки 13-34: 22 места. Окно (MainWindow.*.cs): 5, 6, 7, 8, 9, 10, 11, 12, 50: 9 мест. Источники ввода (Input/, GestureController/GesturePresses/GestureJournalState): 1, 2, 3, 4, 35, 36, 37, 38, 39: 9 мест. Стартовая обвязка окна (Startup/): 43, 44, 45, 46, 47, 48, 49: 7 мест. Проверки (Regression/): 40, 41, 42: 3 места.

## 3. Спека specs/player/debug-journal.md (166 строк, прочитана целиком)

### 3.1. Пункты про наблюдателей (слова «наблюдател», Watch, Observe, опрос)

| file:line | Первые слова |
| --- | --- |
| specs/player/debug-journal.md:18 | «S3. Каждая смена состояния игры: строка журнала…»: перечислены состояния наблюдения, включая строку hover и «строки наведения не считаются необъяснёнными сменами» |
| specs/player/debug-journal.md:34 | «S11. Запись проверяется без сенсора: …наблюдателей…» |
| specs/player/debug-journal.md:68 | «public void Watch(string name, Func<string> value, string reasonWithoutInput = "auto"); // наблюдаемое состояние» |
| specs/player/debug-journal.md:76 | «public int Unexplained { get; } // сколько строк состояния написано с причиной "auto"» |
| specs/player/debug-journal.md:94 | «- Виды строк…: …state (наблюдаемое состояние изменилось: what: имя, from и to…)» |
| specs/player/debug-journal.md:95 | «- Watch(name, value, reasonWithoutInput): регистрирует наблюдателя. Наблюдение (внутренний Observe) вычисляет значения всех наблюдателей…» |
| specs/player/debug-journal.md:96 | «- Input(what, details): сначала наблюдает…» |
| specs/player/debug-journal.md:97 | «- Reason(text): сначала наблюдает…» |
| specs/player/debug-journal.md:98 | «- BeginTick: наблюдает… EndTick: наблюдает…» |
| specs/player/debug-journal.md:106 | «- Unexplained считает строки state с причиной auto.» |
| specs/player/debug-journal.md:108 | «- Безоконные тесты…: …наблюдатель без ввода даёт reasonWithoutInput; наблюдатель пишет строку только при изменении…» |
| specs/player/debug-journal.md:124 | «- Наблюдатели (Watch, регистрируются один раз; имена и источники фиксированы):» |
| specs/player/debug-journal.md:126-139 | таблица наблюдателей: имена stage, screen, ui, gestures, duo, ritual, scene-setup, scene-check, paused, final, people (128-138) и hover: «регистрирует GestureController (T110ai1)» (139) |

### 3.2. Пункты про такт sensor (heartbeat) и опрос сенсора

| file:line | Первые слова |
| --- | --- |
| specs/player/debug-journal.md:22 | «S5. Данные сенсора пишутся сжато, раз в секунду…Такт дополняется (T110ai1): курсор…; голова…» |
| specs/player/debug-journal.md:74 | «public bool Heartbeat(string details); // true: строка sensor написана…» |
| specs/player/debug-journal.md:104 | «- Heartbeat(details): пишет sensor только если от прошлой строки sensor прошло не меньше 1,0 секунды…» |
| specs/player/debug-journal.md:108 | «…Heartbeat пишет не чаще раза в секунду (время задаётся тестом)…» |
| specs/player/debug-journal.md:149 | «- Сенсор (S5): каждый тик Heartbeat: окно собирает вступление «кадров/с N, людей K»… владелец курсора (GestureController.WriteSensorLine) добавляет часть курсора и часть головы…» |
| specs/player/debug-journal.md:45 | «- Положение курсора каждым тиком без события: тридцать строк в секунду (T110ai1).» (не-цель) |
| specs/player/debug-journal.md:154 | «…такт sensor с «курсор», «цель Старт»…; строка state имени hover со значением «Старт»» (шаг 3b регрессии) |

Слово «пульс» в файле не встречается; слово «опрос» в файле не встречается (проверено чтением файла целиком).

### 3.3. Пункты про строки переходов автомата (flow)

| file:line | Первые слова |
| --- | --- |
| specs/player/debug-journal.md:8 | «Редакция 3…: …строка наведения hover, такт sensor…Редакция 2…: строки flow приведены к изменению автомата состояний…» |
| specs/player/debug-journal.md:100 | «- Строка flow (переход по строке таблицы игры…): координатор команд пишет её через Note("flow", …) после того, как действие строки исполнено…» |
| specs/player/debug-journal.md:101 | «- Строка отказа: у команды на шаге есть строки таблицы, но условие каждой из них ложно…» |
| specs/player/debug-journal.md:102 | «- Причина смен по строке: перед сменой шага координатор ставит в журнал причину действия…» |
| specs/player/debug-journal.md:103 | «- Программный переход, которого в таблице нет (возврат в начало по новичку…), пишется той же строкой через NoteProgram…» |
| specs/player/debug-journal.md:146 | «- попытка: StartAttempt: «попытка: <запись>, игроки <профили>»; FinishPlayback: «попытка окончена»; пауза и возобновление не от ввода: причины «поза остановки танца», «конец трека», «часы: отсчёт»;» |

## 4. Итоговые числа

- Наблюдателей журнала (вызовов Watch): 12: 11 в MainWindow.Journal.cs:43-63 (stage, screen, ui, gestures, duo, ritual, scene-setup, scene-check, paused, final, people) + 1 hover в GestureController.cs:295. Совпадает с таблицей контракта (specs/player/debug-journal.md:126-139).
- Методы с именем Watch, не являющиеся наблюдателями журнала: 2 (AttemptSessionWatchdog.cs:53; SensorSessionController.cs:88).
- Авторов строк журнала (мест вызова записи вне SessionJournal.cs и Flow/): 50 мест записи + 1 вызов NoteProgram (строку пишет FlowCoordinator) + 1 комментарий без вызова.
- Строк «не подтвердил» в таблице наблюдателей (колонка «Итог»): 5: stage и screen (полнота покрытия прямыми записями), duo, ritual, people; частичные «не подтвердил» внутри строк 7 (scene-setup) и 12 (hover) учтены в тексте строк.


## Разбор ведущего (23:40 мск)

Факты приняты. Решение по задаче T111f6:

- Наблюдатели `paused` и `final` полностью дублируют строки автомата (первый вычисляется из шага `PlaySteps.CarrierHalted`, второй равен шагу `Final`): снимаются отдельной задачей вместе с правкой таблицы наблюдателей спеки журнала.
- Наблюдатели `stage`, `screen`, `scene-setup` и `scene-check` оставляются: они дублируют строки автомата только для переходов через координатор, а смены экранов в обход таблицы (переход `Jump` без строки, `FlowCoordinator.cs:104-118`) прослеживаются только ими. Снимаются, когда все смены экранов пойдут строками таблицы.
- Наблюдатели `ui`, `gestures`, `duo`, `ritual`, `people` и `hover` относятся к фактам вне автомата и остаются.
- По авторам строк: 50 мест записи, из них 22 у фич (владельцы занятий), 9 у источников ввода, 7 у стартовой обвязки, 3 у проверок и 9 у частей окна. Занятие «возврат в начало» пишет часть окна (`MainWindow.Login.cs:120-128`), а не фича; это совпадает с находкой 12 финального аудита архитектуры (мосты спеки) и разбирается вместе с ней.

Сверка с прежней оценкой ведущего (13 наблюдателей): факт 12, расхождение было в списке ведущего.

Расход: один разведчик, 57 вызовов, около 2,40 миллиона токенов (дорого для разведки: таблица авторов строк из 50 мест собиралась по файлам).
