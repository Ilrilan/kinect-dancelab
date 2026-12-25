# facts-t111f6-observers

Разведка ex12: наблюдатели состояний автомата (остаток T111f6) и владельцы строк журнала.
Дата: 2026-12-25. Только чтение. Папки: tools/player_trial, src/DanceLab.Core/Flow, specs/player/trial-debug-journal.md (журнал по факту: tools/player_trial/SessionJournal.cs, MainWindow.Journal.cs).

## 1. Наблюдатели состояний, вошедших в автомат

Типов Observed<, IObservable, Subscribe(, OnChanged, PropertyChanged в tools/player_trial нет (единственный Subscribe - VoiceController.cs:210, слушатель голоса, не состояние). Наблюдатели - поля, свойства-пересылки и журнальные Watch.

### 1.1 Признаки хода попытки (ступень Play)

Зеркал-полей нет: семь признаков выведены из шага автомата (Attempt/AttemptFlags.cs:28-56, C1c-1/C1c-2), свойства окна только читают.

| Член (объявление) | Тип | Пишет | Читает (рабочий код) | Состояние автомата | Статус |
|---|---|---|---|---|---|
| paused, MainWindow.Play.cs:59 | bool, get-only | нет | Regression (internal), PauseScreensOps.cs:49, ViewsFeature.cs:138, SecondViewController.cs:58, Input.cs:60,693, PlayEntries.cs:75 | Play.Paused/.PauseMenu/.PauseCamera/.PauseViews(.Stop) или CarrierState.Halted | зеркало снято, источник - автомат (AttemptFlow.Step, Flow/AttemptFlow.cs:47) |
| previewMode, MainWindow.Play.cs:60 | bool, get-only | нет | MediaFeature и др. через AttemptFeature.cs:125 | Play.Preview | снят (PlaySteps.IsPreview) |
| finalShown, MainWindow.Play.cs:62 | bool, get-only | нет | Regression (internal), AttemptFeature.cs:130 | Play.Final | снят (PlaySteps.IsFinal) |
| pauseMenuOpen, MainWindow.Play.cs:63 | bool, get-only | нет | Regression (internal), AttemptFeature.cs:131 | Play.PauseMenu/.PauseCamera/.PauseViews(.Stop) | снят (PlaySteps.IsMenuLayer) |
| startGate, MainWindow.Play.cs:64 | bool, get-only | нет | AttemptFeature.cs:129 | Play.WaitStartPose | снят (PlaySteps.IsWaitingStartPose) |
| resumeCountdown, MainWindow.Play.cs:65 | bool, get-only | нет | AttemptFeature.cs:127 | Play.Prepare | снят (PlaySteps.IsPrepare) |
| stopPoseRollback, MainWindow.Play.cs:66 | bool, get-only | нет | AttemptFeature.cs:128 | суффикс .Stop у шага паузы | снят (PlaySteps.HasStopSuffix) |
| countdownRemaining, MainWindow.Play.cs:61 -> AttemptFeature.cs:126 -> PlayState.CountdownRemaining (Attempt/PlayState.cs:16) | int, хранится | AttemptRestart.cs:61,105,116,129,276; PrepareCountdown.cs:66,81 | PlayEntries.cs:75; Input.cs:60,693; guard CountdownNotLastTick (AttemptFeature.cs:770) | шаг Play.Countdown/.Prepare ведёт автомат, остаток - данные попытки | оставить: данные (остаток секунд), не признак; автомат их не хранит |
| startGateSessionDemo, MainWindow.cs:808 | bool, хранится | Startup (демо-сессия) | StartGateWanted (AttemptFeature.cs:762) | не состояние автомата | оставить: суррогат сессии, данные |

### 1.2 Ступень и экраны до игры (источник - окно, автомат следует за окном)

| Поле/свойство (объявление) | Тип | Кто пишет (рабочий код) | Кто читает (рабочий код) | Состояние автомата | Статус |
|---|---|---|---|---|---|
| stage, MainWindow.Input.cs:1024 | Stage | один: LoginFeature.cs:132 через ILoginHost.Stage (мост MainWindow.Login.cs:45) | ReadFlowState (Input.cs:477), IAttemptHost (Play.cs:230), ITutorialHost (Tutorial.cs:42), ISceneSetupHost (SceneSetup.cs:32), StageForChecks (MainWindow.cs:653), AttemptFeature.cs:63, LoginFeature.cs:77, PauseScreensOps.cs:49, SceneSetupFeature.cs:99, TutorialFeature.cs:122 | FlowState.Stage (вне Play автомат следует за окном, FlowCoordinator.cs:105-119) | источник истины вне ступени Play; линза ReadFlowState - временная, снимается в T111f5d |
| preGame.CurrentScreen, PreGameChrome.cs:273 | PreGameScreen | один: PreGameChrome.Navigation.cs:114 (тело Show) | рабочий код: 92 места в 25 файлах (Navigation 16, MainWindow.Input 13, Login 11, Card 11, Profiles 7, PreGameChrome 6, Styles 3, SceneSetup 3, SceneCheck 2, Settings 2, Scene 2, MainWindow 2, LoginFeature 2, SceneSetupFeature 3, SceneCheckRunner 3, TutorialFeature, TutorialStepTicker, Header, Camera, Tutorial, Advisor, HistoryFeature.cs:302, NextUpAdvisor.cs:87, Journal 1, 3 view-интерфейса) | FlowState.Screen (PreGame.<Экран>) | источник истины; автомат зеркалит по линзе, сверка исхода FlowCoordinator.cs:157-171 |
| preGame.ProfileReturnScreen, PreGameChrome.Navigation.cs:347 | PreGameScreen | Navigation.cs:109 (Show) | Profiles reader (MainWindow.Flow.Profiles.cs:50), BackRoutes, BackButtonLabels | шаг Profiles.FromLogin/Plain | источник данных шага |
| sceneSetupStage, MainWindow.cs:573 | SceneSetupStage | SceneSetupFeature.cs:147,192,223,336; SceneSetupPlaceStep.cs:42; SceneSetupRoundSteps.cs:59,94,139 (через ISceneSetupHost, мост MainWindow.SceneSetup.cs:39) | читатель шага MainWindow.Flow.Scene.cs:137; журнал MainWindow.Journal.cs:51 | шаг PreGame.SceneSetup.<Стадия> | источник истины шага |
| tutorialStep, в TutorialFeature (пересылка MainWindow.Input.cs:1020) | TutorialStep | TutorialFeature (шаги обучения) | читатель MainWindow.Flow.Misc.cs:55; Input.cs:512,668; PreGameChrome.Tutorial.cs:52,96,109 | шаг PreGame.Tutorial.<Шаг> | источник истины шага |
| sceneCheckActive, sceneCheckIndex, в SceneCheckState фичи (мосты MainWindow.cs:456,459) | bool, int | SceneCheckRunner.cs:90-91,204,212 | SceneCheckRunner.cs:130,160-161,182,187,192; читатель шага MainWindow.Flow.Scene.cs:106; журнал MainWindow.Journal.cs:58 | шаг PreGame.SceneCheck.Point1-3/.Failed/.Done/.NoScreen | источник истины шага |
| preGame.HasScene, preGame.HeightBandOpen (PreGameChrome.SceneParams.cs) | bool | вид | читатель шага MainWindow.Flow.Scene.cs:122-123 | шаг PreGame.SceneParams.NoScene/.Height/.Diagonal | источник: шаг выводится из данных вида, своего поля нет |
| settingsPage, PreGameChrome.Settings.cs:101 (SettingsPage) | int | PreGameChrome.Settings (листание) | читатель MainWindow.Flow.Misc.cs:67 | шаг PreGame.Settings.Hold/.Methods | источник истины шага |
| remeasureProfileId, duoSlotChoosing, ProfilesFeature.cs (ListStep :253, CardStep :271) | string?, PreGameScreen? | LoginFeature, Duo (выбор места) | читатели MainWindow.Flow.Profiles.cs:50,52 | шаги PreGame.Profiles/.Profile (Remeasure, DuoSlot, FromLogin, Plain) | источник истины шага |
| loginDuoCreateMode, editingProfileId, editBackCloses, editBack (PreGameChrome.Profiles.cs:199-210, :765) | bool, string?, PreGameScreen | LoginFeature, редактор профиля | читатель MainWindow.Flow.Profiles.cs:61 | шаги PreGame.ProfileEdit (DuoNew, Edit, New, NewFromList) | источник истины шага |
| secondRowOpen, PreGameChrome.Camera.cs:46 (SecondRowOpen) | bool | PreGameChrome.Camera (открытие второго ряда) | читатель MainWindow.Flow.Record.cs:93 | шаг PreGame.Camera.Main/.Second | источник истины шага |
| remeasureMode, LoginDuoConfirmOffer, LoginDuoMode, ritualState, ritualMatch (PreGameChrome.Login.cs:847-870, LoginStep) | bool, RitualState, match | LoginFeature (ритуал) | читатель MainWindow.Flow.Login.cs:71 | шаги PreGame.Login (Remeasure, Question, Duo, Done.*, TimedOut.*, NoSensor, Counting) | источник истины шага |
| выбор профиля (выбранный игрок) | - | ProfilesFeature | AttemptFeature, карточки | в FlowState выбора профиля нет (только экран и шаг) | зеркала нет: не подтверждено состояние автомата для выбранного профиля |

### 1.3 Журнальные наблюдатели (Watch, RegisterJournalWatchers, MainWindow.Journal.cs:37-63)

| Watch (имя, строка) | Читает | Состояние автомата | Статус |
|---|---|---|---|
| paused (:61) | свойство paused -> шаг автомата | Play-пауза/отсчёт/итог (CarrierHalted) или CarrierState.Halted | наблюдатель состояния автомата: кандидат на снятие |
| final (:62) | свойство finalShown | Play.Final | наблюдатель состояния автомата: кандидат на снятие |
| stage (:43) | поле stage окна | FlowState.Stage | источник - окно; state дублирует строку flow перехода |
| screen (:44) | preGame.CurrentScreen | FlowState.Screen | источник - окно; state дублирует flow |
| scene-setup (:51-56) | sceneSetupActive, sceneSetupStage, круг, место, точка | шаг SceneSetup - часть строки | смешанный: шаг = состояние автомата, круг/место/точка - данные фичи |
| scene-check (:58-60) | sceneCheckActive, sceneCheckIndex | шаг SceneCheck (Point1-3) - часть строки | смешанный: то же |
| ui (:45), gestures (:46), duo (:47), ritual (:48-50), people (:63), hover (GestureController.cs:294) | окна/фичи/сенсор | нет | не состояния автомата: оставить |

## 2. Водители проверок IGameChecks (tools/player_trial/Regression/GameChecks.cs:16-32)

| Член | Реализация (рабочий код) | Вызовы из рабочего кода (вне Regression/, Shots/) |
|---|---|---|
| StagePlay(string step) | MainWindow.Play.cs:248 -> attemptFeature.StagePlay (AttemptFeature.cs:449), флаги ведёт AttemptFlags, шаг окну пишет FlowMachine.Jump | не найдено |
| SetMediaOk(bool) | MainWindow.Media.cs:91 -> mediaOk (CarrierState.MediaOk, MainWindow.cs:708) | не найдено |
| SetMusicEnded(bool) | MainWindow.Media.cs:92 -> musicEnded (CarrierState.MusicEnded, MainWindow.cs:726) | не найдено |
| SetGesturesFrozen(bool) | MainWindow.Input.cs:982 -> gesturesFrozen (MainWindow.Startup.cs:1013) | не найдено |

Все вызовы - Regression/ (DuoRegression.cs:736,967,1014,1198; MusicShortWavRegression.cs:75-78; PreGameRegression.cs:168-362) и Shots/GameShots.cs (55-370): рабочее состояние через интерфейс проверок не пишет никто.

## 3. Строки журнала сеанса (SessionJournal, tools/player_trial/SessionJournal.cs)

API по факту: Start :59, Watch :87, BeginTick :98, EndTick :114, Input :141, Reason :154, Note :166, Heartbeat :190, Error :209, Dispose :233. Методов Transition, Line, Say нет (Say - только RegressionLog.cs:47; SayDebug окна пишет Note("debug"), MainWindow.Journal.cs:198). Методы Transition и Line - не подтвердил.

| Занятие | Владелец | Места (файл:строка, число) |
|---|---|---|
| Переходы автомата (flow, отказ, догон, причина) | координатор | FlowCoordinator.cs:65,117,141,173 (Note), :148 (Reason) |
| Пауза | автомат (flow шагов) + журнал окна (state) + Regression | watcher paused MainWindow.Journal.cs:61; Regression/PreGameRegression.cs:168,199 (Reason "регрессия"); SetPauseMenuCore журнал не пишет |
| Отсчёт | координатор (flow) + фича попытки | AttemptRestart.cs:77 (Note "попытка:"); отдельной строки отсчёта нет, тики ведут flow |
| Итог | фича попытки + журнал окна + координатор | AttemptFinalizer.cs:50 (Note), :97 (Reason "конец трека", прямой вход вне таблицы); watcher final :62 |
| Показ | координатор (flow шаг Preview) | отдельных строк не найдено |
| Ожидание начальной позы | координатор (flow шаг WaitStartPose) | отдельных строк не найдено |
| Шаги экранов до игры | координатор (flow, догон :117) + журнал окна | watchers stage/screen/scene-setup/scene-check, MainWindow.Journal.cs:43-60 |
| Носители | фича попытки + окно | AttemptFeature.cs:908,919 (Reason "смена ракурса", "носитель открыт"); MainWindow.cs:1080 (Note "видео не открылось") |
| Ритуал и вход | LoginFeature | :207 (Reason "счёт ритуала"), :393,:537 (Note узнавание), :601 (Input nod/shake), :399 (Reason "часы: приветствие"); MainWindow.Login.cs:120,124 (Reason "возврат в начало") |
| Настройка сцены | фичи настройки + окно | SceneSetupFeature.cs:376 (Reason), SceneSetupPointsStep.cs:116 (Note), SceneSetupPlaceStep.cs:78 (Note), MainWindow.Solver.cs:66 (Note), watcher :51 |
| Быстрая проверка сцены | SceneCheckRunner/Finish/SceneStore | SceneCheckRunner.cs:122,135 (Reason), SceneCheckFinish.cs:55 (Note), SceneCheckSceneStore.cs:49 (Note), watcher :58 |
| Обучение | TutorialStepTicker | TutorialStepTicker.cs:115 (Reason "обучение пройдено") |
| Профили | ProfilesFeature | ProfilesFeature.cs:239 (Note "профили сохранены") |
| Настройки удержания | SettingsFeature | SettingsFeature.cs:226 (Note) |
| Ввод | переходники и окно | MainWindow.cs:836 (click), :1413 (key); MainWindow.Input.cs:660 (activate), :724 (voice-toggle); Input/GestureInput.cs:46,59; Input/KeyboardInput.cs:34,45; Input/VoiceInput.cs:57; GesturePresses.cs:152,180; GestureController.cs:281 (hold); LoginFeature.cs:601 |
| Сенсор и тик | окно и GestureJournalState | MainWindow.Journal.cs:112 (gap), GestureJournalState.cs:134 (Heartbeat), MainWindow.Startup.cs:50 (сцена при старте), :757 (BeginTick), :764 (EndTick) |
| Старт/закрытие/ошибки | окно | MainWindow.cs:801 (Start), :811-817 (Error x3), MainWindow.Capture.cs:522 (Note), :524 (Dispose) |
| Отладка окна | окно | MainWindow.Journal.cs:198 (SayDebug -> Note debug) |

Занятия с двумя и более владельцами строки:
- пауза: flow пишет координатор, state "paused" - журнал окна (MainWindow.Journal.cs:61), Regression - Checks.StagePlay + Reason "регрессия" (PreGameRegression.cs:168-199);
- итог: flow - координатор, Reason "конец трека" - AttemptFinalizer.cs:97 (прямой вход вне таблицы), state "final" - журнал окна (:62);
- настройка сцены: state watcher - окно (:51), event - фичи (PointsStep, PlaceStep, Solver);
- носители: Reason - AttemptFeature (:908,:919), event - окно (MainWindow.cs:1080), state "paused" - журнал окна.

Занятие автомата, где строку пишет не владелец состояния:
- state "paused" и "final" (MainWindow.Journal.cs:61-62): владелец состояния - автомат (шаг), строку пишет журнал окна по свойству-производному;
- Regression (не рабочий код): Checks.StagePlay ставит шаг автомата (не владелец), journal?.Reason("регрессия") рядом (PreGameRegression.cs:168,199).

## 4. Вывод

- Снять (наблюдатели состояний автомата; читатели могут читать machine.State.Step через AttemptFlow.Step (Flow/AttemptFlow.cs:47) и предикаты PlaySteps):
  - watcher "paused" (MainWindow.Journal.cs:61): значение = paused (MainWindow.Play.cs:59) = AttemptFlags.Paused (AttemptFlags.cs:49-56), переходы паузы уже пишутся строкой flow (FlowCoordinator.cs:173);
  - watcher "final" (MainWindow.Journal.cs:62): значение = FinalShown = PlaySteps.IsFinal(flow.Step), вход в Final пишется flow;
  - watcher "stage" (:43) и "screen" (:44) - условно: состояния Stage и Screen есть в FlowState и дублируются строками flow, но источник - окно (автомат следует за окном), снятие линзы - задача T111f5d; без неё снимать рано.
- Смешанные watchers "scene-setup" и "scene-check" (:51-60) целиком не снимаются: кроме шага (он в flow) несут данные фичи (круг, место, точка, ошибки), которых в автомате нет.
- Оставить (причины):
  - countdownRemaining (PlayState.cs:16) - данные попытки (остаток секунд), автомат их не хранит; читают guard CountdownNotLastTick и вход (Input.cs:60,693);
  - stage, CurrentScreen и поля шагов экранов (таблица 1.2) - источники истины: автомат следует за окном вне ступени Play (FlowCoordinator.cs:105-119), их читает код вне автомата (виды, фичи, линза);
  - mediaOk, musicEnded (CarrierState) и gesturesFrozen (Startup.cs:1013) - данные носителя и флаг часов жестов, не состояния автомата;
  - watchers ui, gestures, duo, ritual, people, hover - не состояния автомата.
- Журнал не владельцем: state "paused"/"final" - журнал окна пишет состояние, владелец которого автомат; Reason "конец трека" (AttemptFinalizer.cs:97) - фича пишет причину при прямом входе вне таблицы (законно по C1b, отмечено в коде); рабочие вызовы IGameChecks отсутствуют, писатели через проверки - только Regression/ и Shots/.
