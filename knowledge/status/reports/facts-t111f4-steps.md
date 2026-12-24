# Факты для задачи T111f4: внутренние шаги экранов до игры и мосты Legacy

Дата: 24.12.2026. Разведка по брифу `.pm/briefs/task-facts-t111f4.md`. Только факты с файл:строка, без предложений по переделке.

## 1. Мосты Legacy

Таблица переходов: `src/DanceLab.Core/Flow/PlayerFlow.Screens.cs`. Все строки с действием на `Legacy`: цель равна состоянию строки (мост в то же состояние), условие у всех нет. Всего 14 строк, 6 разных действий.

| файл:строка | откуда | команда (вид) | действие | куда | условие |
|---|---|---|---|---|---|
| PlayerFlow.Screens.cs:21 | PreGame(Login) | Confirm | LegacyHeadYes | PreGame(Login) | нет |
| PlayerFlow.Screens.cs:22 | PreGame(Login) | Cancel | LegacyHeadNo | PreGame(Login) | нет |
| PlayerFlow.Screens.cs:33 | PreGame(Camera) | Cancel | LegacyCameraRowBack | PreGame(Camera) | нет |
| PlayerFlow.Screens.cs:34 | PreGame(Camera) | Back | LegacyCameraRowBack | PreGame(Camera) | нет |
| PlayerFlow.Screens.cs:39 | PreGame(SceneCheck) | Confirm | LegacyHeadYes | PreGame(SceneCheck) | нет |
| PlayerFlow.Screens.cs:40 | PreGame(SceneCheck) | Cancel | LegacyHeadNo | PreGame(SceneCheck) | нет |
| PlayerFlow.Screens.cs:43 | PreGame(SceneParams) | Confirm | LegacyHeadYes | PreGame(SceneParams) | нет |
| PlayerFlow.Screens.cs:53 | PreGame(Profiles) | Cancel | LegacyCloseProfiles | PreGame(Profiles) | нет |
| PlayerFlow.Screens.cs:54 | PreGame(Profiles) | Back | LegacyCloseProfiles | PreGame(Profiles) | нет |
| PlayerFlow.Screens.cs:59 | PreGame(ProfileEdit) | Cancel | LegacyCancelEditor | PreGame(ProfileEdit) | нет |
| PlayerFlow.Screens.cs:60 | PreGame(ProfileEdit) | Back | LegacyCancelEditor | PreGame(ProfileEdit) | нет |
| PlayerFlow.Screens.cs:83 | PreGame(Tutorial) | Cancel | LegacyTutorialShake | PreGame(Tutorial) | нет |
| PlayerFlow.Screens.cs:86 | PreGame(SceneSetup) | Confirm | LegacyHeadYes | PreGame(SceneSetup) | нет |
| PlayerFlow.Screens.cs:87 | PreGame(SceneSetup) | Cancel | LegacyHeadNo | PreGame(SceneSetup) | нет |

Опознание моста координатором: `tools/player_trial/Flow/FlowCoordinator.cs:143`, `isBridge = step.Action.StartsWith("Legacy", StringComparison.Ordinal)`.

Обработчики. `tools/player_trial/Flow/FlowActions.cs:15-63` это только реестр (Register, ReasonOf, Execute, IsRegistered), имён Legacy в нём нет. Регистрации в `tools/player_trial/MainWindow.Input.cs`, метод RegisterFlowActions (строка 489):

- LegacyHeadYes, MainWindow.Input.cs:492-502: если источник команды Gesture и sceneSetupActive и sceneSetupStage == SceneSetupStage.AccuracyLow и не SceneSetupAccuracyLowNodAllowed(), обработчик выходит; иначе AnswerHead(true). Члены окна: поле sceneSetupActive, поле sceneSetupStage, метод SceneSetupAccuracyLowNodAllowed(), метод AnswerHead.
- LegacyHeadNo, MainWindow.Input.cs:503: AnswerHead(false).
- LegacyTutorialShake, MainWindow.Input.cs:504-510: если tutorialOn и tutorialStep == TutorialStep.Shake, вызов NextTutorialStep(). Члены окна: tutorialOn, tutorialStep, NextTutorialStep().
- LegacyCameraRowBack, MainWindow.Input.cs:511: preGame.CameraRowBack().
- LegacyCloseProfiles, MainWindow.Input.cs:512: регистрация через CancelRow, тело preGame.GoBack(); комментарий строки: путь ведёт по ProfileReturnScreen и remeasureProfileId, мост до внутренних шагов (T111f4).
- LegacyCancelEditor, MainWindow.Input.cs:513: регистрация через CancelRow, тело preGame.GoBack(); комментарий: путь ведёт по editBack и editBackCloses, мост до внутренних шагов (T111f4).

Тесты «мост зовёт прежний код» (grep Legacy по tests/):

- tests/DanceLab.Core.Tests/FlowTests.cs:272, метод Bridges_NamedLegacy_LeadToSameState: каждая строка-мост из списка есть в таблице, имя начинается с Legacy, цель равна состоянию строки, других Legacy-строк нет; данные списка FlowTests.cs:57-70 (14 пар состояние+команда+имя).
- tests/DanceLab.Core.Tests/FlowTests.cs:382, метод BackRows_UnconditionalHeaderBackByGoBack_ConditionalAreLegacyBridges: безусловный Back идёт через GoBack, условные строки трёх экранов (Camera, Profiles, ProfileEdit) являются мостами Legacy.
- tests/DanceLab.Core.Tests/PlayTableTests.cs:92, метод PlayStage_NoLegacyActions_RootKeyAbsent: на ступени Play нет действий с именем на Legacy и корневого ключа (мост снят T111f3b0).
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs:215, метод Bridge_LegacyHeadYes_VoiceConfirms_GestureWithinDelayBlocked: мост LegacyHeadYes, голосовое «да» подтверждает, жест в пределах задержки блокируется.
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs:345, метод HeaderBackButton_OnCamera_LeadsWhereGoBackLeads: про мост LegacyCameraRowBack (упоминание в summary строки 343).
- tests/DanceLab.View.Tests/FlowCoordinatorTests.cs:141, метод Handle_Bridge_NoWindowRemainedText: мост LegacyHeadYes (регистрация в теле :147), в строке журнала flow нет «окно осталось».
- tests/DanceLab.View.Tests/FlowCoordinatorOutcomeTests.cs:143, метод Handle_Bridge_WindowStateDiffersFromTo_NoCheck: мост (регистрация LegacyHeadYes в теле :149), сверка состояния окна с целью строки не делается.

## 2. Состояния ступени до игры

Список состояний: enum PreGameScreen, `src/DanceLab.Core/Flow/Screens.cs:18-81`, 24 значения:
Login, Menu, Styles, Records, Record, Camera, Views, Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures, PreviewOffer, PreviewDone, Tutorial, SceneCheck, SceneParams, SceneSetup, Scene3d, Settings, Stub.

Обёртка состояния автомата: FlowState.PreGame(экран), хелпер S в `src/DanceLab.Core/Flow/PlayerFlow.cs:40-43`; отдельного второго перечня PreGame-имён внутри PlayerFlow.cs нет.

## 3. Внутренний шаг экранов до игры

Вход (LoginFeature.cs, файл не разделён, tools/player_trial/Features/LoginFeature.cs):

- Поля и типы шага: ritualCount, тип LoginRitual (LoginFeature.cs:50; класс tools/player_trial/Login/LoginRitual.cs:70); duoLogin, тип DuoLogin (LoginFeature.cs:51; класс tools/player_trial/Login/DuoLogin.cs:57); фаза ритуала лежит в окне: lastRitualState, тип RitualState (через host, LoginFeature.cs:75; поле окна MainWindow.cs:377), фаза внутри типа enum RitualPhase (src/DanceLab.Core/Profiles/RitualTracker.cs:9); признаки шага в окне: ritualFinished (через host, LoginFeature.cs:87), ritualMeasures (LoginFeature.cs:91), ritualT (LoginFeature.cs:85), leaderT (LoginFeature.cs:86); память входа вдвоём: duoSlotChoosing, тип int? (LoginFeature.cs:104), duoSlotCreating, тип int? (LoginFeature.cs:105), duoSoloAsked (LoginFeature.cs:103), duoConfirmDeclined (LoginFeature.cs:106).
- Методы, которые пишут: ShowLogin (LoginFeature.cs:148, сброс шага), ResetDuoLogin (LoginFeature.cs:170), UpdateRitual (LoginFeature.cs:197), ApplyLoginPeople (LoginFeature.cs:264), SwitchLoginMode (LoginFeature.cs:290), StepRitual (LoginFeature.cs:313, счёт через ritualCount.Step в строке 359), StepRitualDuo (LoginFeature.cs:418), ApplyDuoAnswer (LoginFeature.cs:538), OpenDuoSlotProfiles пишет duoSlotChoosing (LoginFeature.cs:652), OpenDuoSlotNewProfile пишет duoSlotCreating (LoginFeature.cs:661), EnterAs (LoginFeature.cs:734), FinishRemeasure (LoginFeature.cs:750).

Быстрая проверка и параметры сцены (SceneCheckFeature.cs, файл не разделён):

- Поля шага: sceneCheckActive, internal bool (SceneCheckFeature.cs:189); sceneCheckIndex, internal int, 0..2 (SceneCheckFeature.cs:191); sceneCheckErrors, double[] (SceneCheckFeature.cs:195); sceneCheckClock (SceneCheckFeature.cs:199); sceneCheckDoneUntil (SceneCheckFeature.cs:203); sceneCheckTracker (SceneCheckFeature.cs:207); приём показа sceneCheckAccept (SceneCheckFeature.cs:158). Варианты экрана без отдельного поля: флаги вида SetSceneCheckNoScreen (объявление SceneCheckFeature.cs:46, вызовы :373, :384) и SetSceneCheckOverTolerance (объявление :49, вызовы :385, :507, :516).
- Методы, которые пишут: OpenSceneCheckAfterLogin (SceneCheckFeature.cs:362), StartSceneCheck (SceneCheckFeature.cs:382), StepSceneCheck (SceneCheckFeature.cs:408, автоуход итога :410-423), FinishSceneCheck (SceneCheckFeature.cs:480), SkipSceneCheck (SceneCheckFeature.cs:513), UpdateSceneCheckUi (SceneCheckFeature.cs:524).
- Наружу выставлены через ISceneCheckActions: SceneCheckActive (SceneCheckFeature.cs:135, реализация :226) и SceneCheckDoneUntil (:139, реализация :228); по комментарию :133-139 их читает и пишет фича истории.

Полная настройка сцены (SceneSetupFeature.cs, файл не разделён):

- Перечисления шага: enum SceneSetupStage (tools/player_trial/SceneSetup/SceneSetupStage.cs:10); enum SceneSetupPlace (tools/player_trial/SceneSetup/SceneSetupPlace.cs:9); отдельная копия шага для вида: PreGameChrome.SceneSetupStep, передаётся вызовами SetSceneSetupStep (SceneSetupFeature.cs:162, 191, 244, 265, 450, 484).
- Хранение в окне через ISceneSetupHost: sceneSetupActive (SceneSetupFeature.cs:101), sceneSetupStage (:102), sceneSetupDiagonal (:103), sceneSetupRound (:106), sceneSetupPlace (:107), sceneSetupPoint (:108), sceneSetupActing (:109), sceneSetupSolved (:110), sceneSetupLastMeanM (:111), sceneSetupCenterX (:112), sceneSetupCenterZ (:113), sceneSetupCenterSamples (:114), sceneSetupZoneAsked (:115), sceneSetupAccuracyLowOpenedAt (:116), sceneSetupPauseUntil (:117), sceneSetupClock (:118). У фичи свои поля: sceneSetupZoneSince (:44), sceneSetupPlayerOffsetM (:48), sceneSetupDoneUntil (:52), sceneSetupTracker (:55), sceneSetupAcceptedUntil (:58).
- Методы, которые пишут: StartSceneSetup (SceneSetupFeature.cs:134), GoSceneSetupNext (:181, шаг Ready в строке 190), GoSceneSetupReady (:215), BeginSceneSetupPoints (:237, шаг Points в строке 239), BeginSceneSetupPlace (:257, шаг Place в строке 260), StepSceneSetupPlace (:280), RestartSceneSetupShow (:328), RestartSceneSetup (:427), KeepSceneSetupAsIs (:461), ShowSceneSetupDone (:481, шаг Done в строке 483), StepSceneSetup (:496), StepSceneSetupPoints (:558), FinishSceneSetup (:641), AbandonSceneSetup (:656). Шаг Retry пишет окно: MainWindow.Solver.cs:92 и MainWindow.Solver.cs:179 (AccuracyLow).

Обучение (TutorialFeature.cs, файл не разделён):

- Перечисление шага: enum TutorialStep (src/DanceLab.Core/Gestures/GestureLeader.cs:9). Поля: tutorialOn, internal bool (TutorialFeature.cs:128); tutorialStep, тип TutorialStep (TutorialFeature.cs:129); tutorialPlan, тип IReadOnlyList TutorialStep (TutorialFeature.cs:130, строится в OpenTutorial в строке 190); tutorialT (:131); tutorialPointSec (:132); tutorialFrozen (:133); tutorialStopWallSec (:136); tutorialDemoFrame (:137).
- Методы, которые пишут: OpenTutorial (TutorialFeature.cs:182), StartTutorialStep (:203, запись шага в строке 205), StepTutorial (:294), NextTutorialStep (:343, следующий по плану в строке 367), OnTutorialMethodActivated (:377), FinishTutorial (:403).

Чтение полей шагов вне фич (grep шаблона `sceneSetupActive|sceneSetupStage|sceneCheckActive|sceneCheckIndex|sceneCheckDoneUntil|tutorialOn|tutorialStep|tutorialFrozen|tutorialPlan|lastRitualState|ritualFinished|ritualMeasures|duoSlotChoosing|duoSlotCreating` по MainWindow*.cs, PreGameChrome*.cs, Regression/*.cs, Shots/*.cs). Число обращений по файлам и до трёх примеров:

- MainWindow.cs: 19. Примеры: объявления полей окна ritualMeasures и lastRitualState (MainWindow.cs:376-377); пересылки duoSlotChoosing и duoSlotCreating из ProfilesFeature (MainWindow.cs:454, 457); пересылка sceneCheckActive с пометкой «регрессии читают и пишут» (MainWindow.cs:614); поле окна sceneSetupStage с началом Diagonal (MainWindow.cs:669); чтение для регрессий SceneSetupStageForChecks (MainWindow.cs:873); пересылка tutorialStep из фичи (MainWindow.cs:757); ветка шага Done в окне (MainWindow.cs:1726).
- MainWindow.Input.cs: 8. Примеры: :84 (шаг Points на экране настройки), :344 и :351-353 (duoSlotChoosing и duoSlotCreating), :495 (мост LegacyHeadYes), :506 (мост LegacyTutorialShake), :657 и :662 (зачёт кива обучения окном).
- MainWindow.Journal.cs: 6. Примеры: :50 (фаза ритуала в журнал), :51-53 (шаг настройки в journal.Watch), :58-59 (шаг проверки в journal.Watch).
- MainWindow.Login.cs: 5. Примеры: :46, :58, :62, :75, :76 (пересылки ILoginHost).
- MainWindow.Startup.cs: 4. Примеры: :174, :179, :212, :223 (фазы ритуала в демо-входе).
- MainWindow.Solver.cs: 2. Примеры: :92 и :179 (запись шага Retry и AccuracyLow).
- MainWindow.SceneSetup.cs: 2. Примеры: :38-39 (пересылки ISceneSetupHost).
- PreGameChrome.Tutorial.cs: 15. Примеры: :50 (CurrentTutorialStep из копии вида), :98-100 (запись копии шага в виде).
- PreGameChrome.cs: 5. Примеры: :1052 (поле-копия шага обучения в виде, тип TutorialStep?), :1079.
- PreGameChrome.Login.cs: 1. Пример: :78 (комментарий про duoSlotCreating).
- Regression/PreGameSceneCheckRegression.cs: 18. Примеры: :47, :50, :56 (чтение sceneCheckActive и sceneCheckIndex).
- Regression/DuoRegression.cs: 6; Regression/PreGameRegression.cs: 2; Regression/CaptureRegression.cs: 2; Regression/PreGameSceneDemos.cs: 1; Shots/GameShots.cs: 1 (примеры не выписывал, в лимит примеров не уложились).

## 4. Возвраты, зависящие от того, откуда пришли

- ProfileReturnScreen, тип PreGameScreen, свойство вида: PreGameChrome.cs:513, начальное значение PreGameScreen.Records. Пишет: PreGameChrome.Navigation.cs:92 (`ProfileReturnScreen = CurrentScreen;`). Читают: PreGameChrome.Navigation.cs:562-565 (текст кнопки возврата по месту открытия), LoginFeature.cs:775 (LoginMeasures). Упомянут в комментарии моста LegacyCloseProfiles (MainWindow.Input.cs:512).
- editBack, тип PreGameScreen: PreGameChrome.cs:550, по умолчанию PreGameScreen.Profile; editBackCloses, тип bool: PreGameChrome.cs:554. Пишет: PreGameChrome.Profiles.cs:182-183 (`editBack = back; editBackCloses = closes;`). Читают: PreGameChrome.Profiles.cs:944 и :951 (Show(editBack)), PreGameChrome.Navigation.cs:569 и :574 (текст кнопки). Упомянуты в комментарии моста LegacyCancelEditor (MainWindow.Input.cs:513).
- duoSlotChoosing, тип int?: MainWindow.cs:454, хранится в ProfilesFeature (`Profiles.duoSlotChoosing`); duoSlotCreating, тип int?: MainWindow.cs:457. Пишут: LoginFeature.cs:652 (OpenDuoSlotProfiles), LoginFeature.cs:661 (OpenDuoSlotNewProfile); сброс LoginFeature.cs:185-186 (ResetDuoLogin). Читают: MainWindow.Input.cs:344 и :351-353 (ветка возврата ответа места при Confirm). Пересылки ILoginHost: MainWindow.Login.cs:75-76.
- remeasureProfileId, тип string?: фича входа читает и пишет через host (LoginFeature.cs:94); участвует в пути моста LegacyCloseProfiles по комментарию MainWindow.Input.cs:512. Полный список писавших не собирал.
- Полей с именами вида returnScreen, previousScreen, Caller, Origin в значении «прежний экран» не нашёл (grep по шаблонам в tools/player_trial). Совпадения по backTo/BackTo это методы действий, а не поля памяти: BackToLibrary (объявление RecordCardFeature.cs:68, вызовы MainWindow.Card.cs:37, MainWindow.cs:1666, MainWindow.cs:1762, MainWindow.Input.cs:571), BackToDiagonal (PreGameChrome.SceneParams.cs:231, :240), BackToCameraMainRow (PreGameChrome.Camera.cs:130, :168), параметр backToMain (CameraRowsBuilder.cs:39, :82).

## 5. Что непонятно

1. Шаг полной настройки живёт в двух перечислениях: SceneSetupStage у фичи и окна (SceneSetupStage.cs:10, поле MainWindow.cs:669) и PreGameChrome.SceneSetupStep у вида (передаётся SetSceneSetupStep, SceneSetupFeature.cs:162 и далее). По коду фичи нельзя однозначно сказать, гарантируется ли равенство значений двух перечислений при каждом показе.
2. Внутренний шаг входа размазан между фазой в RitualState (lastRitualState.Phase), счётчиками LoginRitual и DuoLogin (LoginFeature.cs:50-51) и признаками окна ritualFinished и ritualMeasures: какая из этих сущностей является «шагом экрана входа», из кода однозначно не видно.
3. У быстрой проверки единого поля шага нет: есть sceneCheckIndex (SceneCheckFeature.cs:191) и два булевых варианта экрана, которые держит вид через SetSceneCheckNoScreen и SetSceneCheckOverTolerance (SceneCheckFeature.cs:46, :49). Из кода не видно, где истина о варианте экрана: фича только вызывает показ, состояние держит вид.
4. У обучения позиция шага хранится значением tutorialStep, а порядок задаёт tutorialPlan (TutorialFeature.cs:129-130); индекс в плане не хранится, NextTutorialStep ищет его перебором (TutorialFeature.cs:350-358). У вида есть своя копия шага (PreGameChrome.cs:1052), синхронизируемая записью (PreGameChrome.Tutorial.cs:98-100); гарантии равенства копий в коде нет.
5. ProfileReturnScreen лежит в виде с начальным значением Records (PreGameChrome.cs:513), писатель один (PreGameChrome.Navigation.cs:92); из просмотренных файлов нельзя однозначно сказать, куда реально ведёт мост LegacyCloseProfiles, когда ProfileReturnScreen остался от предыдущего захода: сам метод GoBack() окна в перечень файлов брифа не входил и не смотрелся.
