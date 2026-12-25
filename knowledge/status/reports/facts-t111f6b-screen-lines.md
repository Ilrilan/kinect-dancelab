
## 2. Классификация вызовов из таблиц 1б и 1д первой разведки

Регистрации действий строк: окно Startup/WindowFlowActions.cs (:29 HeaderBack, :34 ShowMenu, :35 ShowStyles, :36 ShowRecords, :37 ShowCamera, :38 CardBack, :39 ProfileBack, :40 ShowProfileEdit, :76 PreviewEnd, :97 PreviewEndByCarrier, :98 PreviewEndByPose, плюс все действия ступени Play :47-105); семейство Profiles MainWindow.Flow.Profiles.cs:99-117 (:101 ProfileOpen, :102 ProfileClose, :104 ProfileSelectPrefix, :109-112 ProfileHistory/NextUp/Measures/Colours, :113 ProfileNew); Login MainWindow.Flow.Login.cs (:194 DuoPlay, :195 DuoSoloPrefix, :198 DuoSlotNewProfilePrefix); Misc MainWindow.Flow.Misc.cs (:124 TutorialStep, :125 TutorialFinish); Scene MainWindow.Flow.Scene.cs (:196 SceneSetupRequested, :197 Scene3dOpen, :157 FinishSceneSetup). Единственный вход исполнения: FlowActions.Execute (Flow/FlowActions.cs:46-54), зовётся координатором в Transition (FlowCoordinator.cs:153).

Таблица 1б, построчно:

| вызов | внутри действия строки координатора? |
|---|---|
| ProfilesFeature.cs:103 OpenProfiles, Show(Profiles) | ОБА пути: действие Targets.ProfileOpen (MainWindow.Flow.Profiles.cs:101); вне действия: LoginDuoAnswers.cs:214 (ответ входа) и демо LoginFeature.cs:116 |
| ProfilesFeature.cs:127 CreateProfile, Show(Login) | подписка ProfileCreated (MainWindow.Flow.Profiles.cs:65), подъём из вида RaiseProfileCreated (PreGameChrome.Profiles.cs:255, колбэки ProfileScreens.cs:117). Синхронность внутри действия ProfileSave не проверена (тело SaveEditorFromBand не читано) |
| ProfilesFeature.cs:168 SelectProfile, Show(Login) | внутри действия Targets.ProfileSelectPrefix (MainWindow.Flow.Profiles.cs:104); внешних вызывающих не найдено |
| ProfilesFeature.cs:228 ApplyProfiles, Show(Menu) | вне действия: путь входа LoginFeature.cs:321,335 и возврат в начало MainWindow.Login.cs:126; читатели поверхности IProfilesActions не собраны |
| ProfilesFeature.cs:287 CloseProfiles | ОБА пути: действие Targets.ProfileClose (MainWindow.Flow.Profiles.cs:102) и событие ProfileClosed (подписка :50, подъём из GoBack, BackRoutes.cs:52); через GoBack из HeaderBack (:29) синхронно внутри действия, при голосовом «назад» (WindowVoiceRoute.cs:92) вне действия |
| LoginFeature.cs:116,118 (демо: OpenProfiles, OpenSceneCheckAfterLogin) | вне действия: FillDemoPlayer, программный путь демо |
| LoginFeature.cs:260 StartDuoDemo, Show(Menu) | вне действия: StartupRecordShots.cs:46,83,100 (старт снимков) |
| LoginFeature.cs:338 FinishRemeasure, Show(Profile) | вне действия: внутренний путь фичи входа (внешних вызывающих не найдено) |
| LoginEntryStep.cs:115 ShowLogin | вне действия: LoginFeature.cs:131, MainWindow.Login.cs:127 (ReturnToStart), MainWindow.Flow.Login.cs:156 (RemeasureMeasures), StartupDuoShots.cs:19 |
| LoginDuoAnswers.cs:186 EnterSolo, Show(Menu) | внутри действия Targets.DuoSoloPrefix (MainWindow.Flow.Login.cs:195) |
| LoginDuoAnswers.cs:224 OpenDuoSlotNewProfile | внутри действия Targets.DuoSlotNewProfilePrefix (MainWindow.Flow.Login.cs:198) |
| DuoEntryOps.cs:160,161 EnterDuo, Show(Menu)+ShowPreGame(true) | внутри действия Targets.DuoPlay (MainWindow.Flow.Login.cs:194) |
| TutorialFeature.cs:238,239 StartTutorialStep | ОБА пути: действие Targets.TutorialStep (MainWindow.Flow.Misc.cs:124) и внутренний вызов фичи TutorialFeature.cs:217 (вне действия) |
| TutorialFeature.cs:343 FinishTutorial, Show(Menu) | внутри действия Targets.TutorialFinish «Пропустить» (MainWindow.Flow.Misc.cs:125); других вызывающих не найдено |
| SceneSetupStartSteps.cs:71,79 StartSceneSetup, OpenScene3d | внутри действий Targets.SceneSetupRequested (MainWindow.Flow.Scene.cs:196) и Targets.Scene3dOpen (:197) |
| SceneSetupFinishExit.cs:37 FinishSceneSetup, Show(Menu) | MainWindow.Flow.Scene.cs:157 (в теле регистраций Scene) и пересылка окна MainWindow.SceneSetup.cs:85; точная строка регистрации на :157 не вскрыта |
| PreviewFlow.cs:100 EndPreview, ShowPreviewDoneScreen через MainWindow.Media.cs:50 | ОБА пути: прямой вызов вне действия Attempt/AttemptFinalizer.cs:88 (тик финализатора, конец носителя); поверхности AttemptOpsHost.cs:116,146 и AttemptOwnerHost.cs:99; вызов из строк показа PreviewEnd/PreviewEndByCarrier/PreviewEndByPose (WindowFlowActions.cs:76,97,98) возможен, цепочка StopPreviewByButton не прослежена |

События 1д:

- LibraryRequested (объявление PreGameChrome.cs:194, подъём PreGameChrome.Navigation.cs:173, делегат зовётся только с экрана Record: BackRoutes.cs:39): подписка MainWindow.Flow.Record.cs:75 `() => preGame.Show(PreGameScreen.Records)`. При GoBack из действий строк HeaderBack/CardBack (:29,:38) Show(Records) синхронно ВНУТРИ действия; при голосовом «назад» (WindowVoiceRoute.cs:92) и в регрессиях вне действия.
- ProfileClosed (объявление PreGameChrome.cs:197; подъёмы Navigation.cs:174 через BackRoutes.cs:52 с экрана Profiles и RaiseProfileClosed PreGameChrome.Profiles.cs:259 из колбэков ProfileScreens.cs:119): подписка MainWindow.Flow.Profiles.cs:50, CloseProfiles. Через GoBack из действий строк внутри действия; колбэки ProfileScreens это кнопки вида без объявленной команды, вне координатора.

Все вызывающие preGame.GoBack(): регистрации WindowFlowActions.cs:29 (HeaderBack), :38 (CardBack), :39 (ProfileBack), :40 (ShowProfileEdit); WindowVoiceRoute.cs:92 (голос «назад», вне координатора); регрессии: PreGameMenuRegression.cs:131 («выход из настройки кнопкой шапки: без сохранения») и :196, PreGameSceneCheckRegression.cs:174, PreGameSceneParamsEmptyRegression.cs:61, PreGameSceneSetupAnswersRegression.cs:147,197,212,241, PreGameSceneSetupExitRegression.cs:61,90,143. Таблица маршрутов GoBack: BackRoutes.cs:24-73 (Styles/SceneCheck/SceneParams/Settings/SceneSetup/Scene3d/Stub ведут сами: show(Menu) :33; Records: show(Styles) :36; Record: libraryRequested :39; Camera: cameraRowBack :42; Views: show(Camera) :46; Tutorial: show(Menu) :49; Profiles: profileClosed :52; Profile: show(Profiles) :55; ProfileEdit: cancelEditor :58; ProfileColours: show(ProfileEdit) :61; ProfileDelete/History/NextUp/Measures: show(Profile) :67; PreviewOffer/Done: show(Record) :71).

## 3. Вход координатора

- Вызовы FlowCoordinator.Handle: единственная раковина в окне Startup/WindowCommandInput.cs:51 (window.coordinator.Handle передаётся при создании, MakeCoordinator :43-45; AttemptFlow строится с тем же userInput :68). Тесты зовут напрямую: tests/DanceLab.View.Tests/FlowCameraStepsTests.cs:93,102,122; FlowCoordinatorBoundaryTests.cs:84,105,126,149,174,186; FlowCoordinatorDenyTests.cs:99,123,146,171,199; FlowCoordinatorOutcomeTests.cs:90.
- Тело FlowActions.Execute: Flow/FlowActions.cs:46-54: вызов обработчика из словаря, незарегистрированное имя даёт InvalidOperationException; Register :23-36 (повтор имени исключение), ReasonOf :40-43, IsRegistered :58-61.
- Способ узнать извне, что переход идёт: НЕТ. Поле закрытое FlowCoordinator.cs:40 `private bool inTransition;`; публичного/внутреннего свойства или события о начале и конце перехода нет; публичная поверхность координатора только Handle (:70) и NoteProgram (:61-65, Jump + Note «flow …; Program; …»).

## 1. Событие ScreenShown и записи CurrentScreen (часть восстановлена после сбоя записи; логически стоит перед разделом 2)

- Объявление: tools/player/PreGameChrome.cs:217 `public event Action<PreGameScreen>? ScreenShown;` (аргумент PreGameScreen).
- Подъём единственный: tools/player/PreGameChrome.Navigation.cs:167 `ScreenShown?.Invoke(screen);` в конце метода Show(PreGameScreen, string?), ПОСЛЕ записи CurrentScreen (:114). Подъём безусловный: тело Show (строки 100-168, читано) без раннего выхода, значит поднимается на каждый показ, включая повтор того же экрана и экран Login.
- Присваивание CurrentScreen в tools/player одно: PreGameChrome.Navigation.cs:114 `CurrentScreen = screen;` (прочие вхождения по grep: сравнения и пересылки свойств: CarrierWindowHost.cs:41, InputWindowHost.cs:70,88, PreGameChrome.Card.cs:234, PreGameChrome.Login.cs:88 и др.).
- ShowLogin ведёт через тот же Show: окно MainWindow.Login.cs:96 (пересылка), LoginFeature.cs:131, LoginEntryStep.cs:100-115, Show(PreGameScreen.Login, remeasureProfileId) :115, значит ScreenShown поднимается и на каждый ShowLogin и на первое показание.
- Подписка окна: tools/player/MainWindow.Flow.Profiles.cs:73 `preGame.ScreenShown += OnPreGameScreenShown;`.
- Обработчик окна: tools/player/MainWindow.Advisor.cs:29 `private void OnPreGameScreenShown(PreGameScreen screen) => historyFeature.OnPreGameScreenShown(screen);`, далее Features/HistoryFeature.cs:302-321: уход с полной настройки зовёт sceneSetup.AbandonSceneSetup() (:304-307), уход шапкой с быстрой проверки гасит SceneCheckActive и ошибку (:309-313) и отменяет автоуход от итога (:315-318), затем advisorFlow.OnPreGameScreen(screen) (:320), дальше советчик.

## 4. Читатели строк наблюдателей stage и screen

- Формат строки: SessionJournal.Watch (tools/player/SessionJournal.cs:87-95) регистрирует (имя, функция, reasonWithoutInput="auto"); наблюдение идёт в BeginTick (:98-108), EndTick (:114-135) и Input (:141-149); изменившим наблюдателям пишется WriteLine("state", what=имя, details=значение) (:280-283); первое значение пишется молча (спека debug-journal.md:95). Причина строки: причина ввода после прошлого BeginTick, иначе reasonWithoutInput (у stage и screen это "auto").
- Парсер: tools/player/JournalLine.cs:12-27, поля Seq, T, Kind, What, From, To, Reason, Details, Truncated; Parse :27.
- Читатели state-строк:
  - tools/player/JournalPrinter.cs:60: фильтр `line.Kind == "state" && line.Reason == "auto"`: печатает смены состояния без ввода, куда попадают stage и screen.
  - tools/player/Regression/PreGameNewcomerJournalRegression.cs:119: `hasScreen |= parsed.Kind == "state" && parsed.What == "screen"`: проверяет наличие строки screen в журнале новичка; :120 проверяет hover.
  - tools/player/Regression/PreGameRecordCardGesturesRegression.cs:95: hover-строка (не stage/screen).
  - tests/DanceLab.View.Tests/AttemptCarrierOpenReasonTests.cs:66-67, AttemptFlowCommandsTests.cs:85-86, ConfirmMethodsMaskTests.Helpers.cs:172-173: парсят state-строки, но проверяют причины попытки, не stage/screen.
  - Читателей state-строк с What == "stage" не найдено (поиск по tests/ и tools/).
  - Проверки строк flow (другой вид строки): UiRegression.cs:238-260, PreGameRegression.cs:218-243, DuoRegression.cs:123, FlowCoordinatorBoundaryTests.cs:50-51, FlowCoordinatorDenyTests.cs:53-54.

## 5. Записи поля stage

- Объявление: tools/player/MainWindow.Input.cs:262 `internal Stage stage = Stage.Play;` (internal для регрессий).
- Присваивание `stage =` вне объявления одно: Features/LoginEntryStep.cs:81 `stage = on ? Stage.PreGame : Stage.Play;` в теле ShowPreGame(on); путь записи: закрытое свойство LoginEntryStep.cs:49 `private Stage stage { get => host.Stage; set => host.Stage = value; }` и поверхность ILoginHost.Stage (MainWindow.Login.cs:45). Других присваиваний в tools/player не найдено.
- Путь ShowPreGame программный (окно MainWindow.Login.cs:94, internal для Regression/UiStartGateRegression и DuoPlayStartRegression; DuoEntryOps.cs:161 внутри действия строки DuoPlay); NoteProgram при нём не пишется. Все вызовы NoteProgram: MainWindow.Login.cs:128, Flow/AttemptFlow.cs:47-49, Features/AttemptFlowCommands.cs:94, Features/AttemptStageOps.cs:110,115.
- Возврат в начало MainWindow.Login.cs:115-129 ReturnToStart: stage не пишет; ShowLogin (:127) плюс NoteProgram (:128) строку flow пишет.
- Контекст MainWindow.Play.cs:249-256: IGameChecks.StagePlay(step) зовут водители проверок; на ступени Play окно пишет автомату тем же Jump: `machine.Jump(FlowState.Play(step))` (:254), строку flow не пишет; stage в этот момент уже Play (переход на ступень делает ShowPreGame(false), LoginEntryStep.cs:81).

## 6. Тесты наблюдателей stage и screen

- tests/DanceLab.View.Tests/SessionJournalTests.Reason.cs: Watch("screen", ...) :20, :40, :54, :86, :100 и проверка lines[2].What == "screen" :28: механика причин строк наблюдателя.
- tests/DanceLab.View.Tests/SessionJournalTests.Unexplained.cs:21: Watch("screen", ...): строка без ввода получает причину auto.
- Тестов с Watch("stage") или чтением state-строки What == "stage" не найдено; строка "stage" в tests/ одна: MainWindowPlayWiringTests.cs:73, отражение поля stage окна (SetValue Stage.Play), к журналу не относится.
- RegisterJournalWatchers зовёт единственный Startup/WindowJournal.cs:51; определение MainWindow.Journal.cs:40 (internal с T111f8mw1).

## 7. Спека журнала

- specs/player/debug-journal.md:124-139, таблица наблюдателей слово в слово (столбцы Имя, Значение, Причина без ввода):
  | `stage` | ступень окна | `auto` |
  | `screen` | экран до игры | `auto` |
  | `ui` | режим оформления | `auto` |
  | `gestures` | жесты включены или нет | `auto` |
  | `duo` | вход вдвоём или нет | `auto` |
  | `ritual` | фазы ритуала: одиночного или обоих мест, как их читает окно | `счёт ритуала телом игрока` |
  | `scene-setup` | настройка сцены: шаг, круг, место и точка («Points, круг 1, место лево, точка 3»; на шагах диагонали и готовности места в строке нет) — или «нет» | `часы: настройка сцены` |
  | `scene-check` | быстрая проверка: точка — или «нет» | `часы: быстрая проверка` |
  | `people` | номера людей в кадре, ближайший, человек жестов (список номеров собирается так же, как в `NearestPoseForGestures`); кадров нет — «нет кадров» | `сенсор` |
  | `hover` | цель под курсором жеста: подпись выбранной цели или «нет»; регистрирует `GestureController` (T110ai1) | `курсор жеста` |
- debug-journal.md:139: «Наблюдатели `paused` и `final` сняты 25.12.2026 (T111f6a): пауза вычисляется из шага автомата (`PlaySteps.CarrierHalted`), итоговый экран равен шагу `Final`; их смены пишутся строками `flow`, отдельные строки состояния повторяли их.»
- Прочие места спек:
  - specs/player/debug-journal.md:68 — сигнатура Watch; :95 — правило строки state (первое значение молча, причина ввода или reasonWithoutInput).
  - specs/player/architecture.md:268 — «Наблюдатели `screen`, `scene-setup`, `scene-check`, `paused`, `final` после переноса соответствующих состояний в автомат заменяются строкой `flow`; наблюдатели вне автомата (`people`, `ritual`, `ui`, `gestures`, `duo`) остаются. Код проверок, слушавший эти наблюдатели и писавший флаги напрямую, переводится на `IGameChecks` и `Jump` (К12).»
  - specs/player/architecture.md:352 — статус T111f6: «Снимаются `paused` и `final` (полностью дублируют строки автомата); `stage`, `screen`, `scene-setup`, `scene-check` остаются, пока часть смен экранов идёт в обход таблицы (переход без строки); занятие «возврат в начало» пишет часть окна, а не фича.»
  - specs/player/architecture.md:354 — задача T111f6b: «Все смены экранов строками таблицы (снять переходы без строки), после чего снять наблюдатели `stage` и `screen`; хозяин строк «возврат в начало» — фича, а не часть окна.»

Файл собирался с двумя сбоями записи: разделы 1 и 4 дописаны после разделов 2-3, разделы 5-7 после них; логический порядок разделов задан их номерами в заголовках.

## Разбор ведущего (01:15 мск)

Факты приняты. Чтение ведущего:

- Подтверждено: строку перехода `flow` пишут только действие строки (координатор после действия) и программная запись `NoteProgram`. Смена экрана до игры программным путём строку не пишет: автомат догоняет окно молчаливым `Jump` при следующей команде (условие строки «шаг догнан» требует того же экрана). Вне действия строки экран меняют: вход после применения профилей и завершения перезаписи мерок, ответы входа вдвоём, демо, обучение после внутреннего шага, конец показа по тику финализатора, голосовое «назад» (две ветки в `Startup/WindowVoiceRoute.cs`), закрытие редактора профилей из вида (`ProfileEditorView.cs:221`), регрессии и съёмки. Всё это записывает только наблюдатель `screen`.
- Ступень меняется в одном месте (`LoginEntryStep.cs:81`, тело `ShowPreGame`), вызовы `ShowPreGame` в основном внутри действий строк; программные вызовы регрессий строки не пишут. Запись `machine.Jump(FlowState.Play(step))` в `MainWindow.Play.cs:254` относится к водителям проверок на ступени игры.
- Сигнал для решения уже есть: вид поднимает `ScreenShown` в конце каждого показа после записи экрана, окно подписано. Узнавать о переходе извне нельзя (`inTransition` закрытое), значит координатору нужен один новый вход, который сам знает, идёт ли переход.
- Читатели строк наблюдателей `stage` и `screen`: печать журнала (все строки состояния без ввода) и одна регрессия (`PreGameNewcomerJournalRegression.cs:119` ищет строку `screen` в журнале новичка). Тесты `SessionJournalTests` пользуются именем `screen` только как материалом для механики журнала. В спеке журнала: таблица наблюдателей (`debug-journal.md:124-139`) и три места `architecture.md` (принцип на строке 268, статус и задача T111f6, строки 352 и 354).
- Решение (проект задач T111f6b-1 и T111f6b-2): единый вход координатора «окно сменилось»; смена экрана или ступени вне действия строки пишется программной строкой перехода в момент смены, автомат следует за окном тем же `Jump`; смена только шага на том же экране остаётся детектору «шаг догнан» при следующей команде. Возврат в начало переезжает во фичу входа и задаёт причину программной строки. После этого наблюдатели `stage` и `screen` снимаются, спека журнала получает редакцию 6, регрессия новичка проверяет строку перехода вместо строки наблюдателя. Голосовые ветки и закрытие редактора из вида остаются вне таблицы (решение владельца о голосе от 24.12.2026), но получают строку перехода.
- Неточности разведки: отчёт собран из частей не по порядку (два сбоя записи файла); раздел 1 физически стоит после разделов 2 и 3; «цепочка StopPreviewByButton к EndPreview не прослежена» восполняется при исполнении (конец показа получает строку в любом случае).

Расход: один разведчик, 31 вызов при бюджете 24 (три вызова ушли на восстановление файла после сбоев записи), около 1,72 миллиона токенов; дорого для разведки.
