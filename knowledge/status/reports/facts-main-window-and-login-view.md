# Факты: MainWindow.cs и PreGameChrome.Login.cs (ex23)

Дата: 25.12.2026. Разведка только по чтению кода, без правок. Цель: таблицы для брифов выноса сущностей, каждый файл не больше 200 строк кода. Ограничение спеки T111f8sa: новые partial-файлы запрещены, вынос только новыми типами верхнего уровня.

## 0. Счётчики и окружение

- `tools/player_trial/MainWindow.cs`: **689 LOC** (1245 строк с пустыми и комментариями), `locfile.cjs`.
- `tools/player_trial/PreGameChrome.Login.cs`: **661 LOC** (911 строк).
- Класс `MainWindow`: partial, 27 других частей `MainWindow.*.cs`; класс `PreGameChrome`: partial, 14 других частей `PreGameChrome.*.cs`. Уже сделанные выносы: `Features/` (AttemptFeature, ViewsFeature, CarrierEvents, CarrierState, LoginFeature, LoginSoloStep, SceneSetupFeature...), `Login/` (ILoginView, ILoginHost, ILoginActions, LoginRitual, DuoLogin, DuoLoginText), `Flow/`, `Input/`, `Attempt/`, `Shots/`.
- `PreGameChrome` уже реализует `ILoginView` (интерфейс `Login/ILoginView.cs`: SetRitual, SetRitualScene, SetRitualSceneDuo, SetRitualDuo, SetLoginDuo, SetDuoJoinOffer, SetDuoConfirmOffer, SetPlayersSwitch, SetSensor, SetLoginDuoCreateMode, LoginDuoMode): фичи зовут вид через интерфейс, это готовый образец поверхности.

---

## 1. MainWindow.cs

### 1.1 Секции (LOC = строки без пустых и чисто комментных)

| Строки файла | Что | LOC |
|---|---|---|
| 1-42 | usings (28) + док-комментарий класса + объявление `partial class MainWindow : Window, ICarrierEventsHost` | 30 |
| 43-755 | блок объявлений: статические члены, поля, свойства-переходники, ForChecks-адаптеры, вложенные enum | 320 |
| 756-758 | второй конструктор `MainWindow(Options, string seq)`: только делегирование | 3 |
| 760-1137 | главный конструктор `MainWindow(Options)` | 272 |
| 1139-1186 | явная реализация `ICarrierEventsHost` (45 членов) | 45 |
| 1188-1241 | `LoginDemoPeople`, константы подсказок настройки сцены, `RestartDiagActive`, 6 capture-переходников => `tracker` | 17 |

Важно: **обычных методов в файле нет вообще**: только 2 конструктора, явные реализации интерфейса, поля/свойства, 2 вложенных enum и лямбды-подписки внутри конструктора.

### 1.2 Состав блока объявлений (43-755)

Статические: `TourExitCode` (46, public, пишет Program.Main/TourRunner), `TourTsvColumns` (49, читают Shots/TourRunner, TourBitmapChecks), кисти Panel/Text/RingIdle/RingActive/RingActiveText (64-72), `RingArrowToolTip` (106), `RitualTimeoutLimitSec` (284), `DuoDemoLeftId`/`DuoDemoRightId`/`DuoDemoReturnId` (289/291/397), `DuoDemoLagSec`/`DuoLostHintSec` (384/388), `SceneCheckPoints`/`SceneCheckTolM` (436/439, => SceneCheckFeature), `SceneSetupTargets` (463), `SetupMaxRounds` (479), пороги SceneSetupHoldDriftDeg/SetupPlaceSettleSec/AccuracyLowNodDelaySec/SceneSetupPauseSec/SceneSetupDoneSec (472-490), `NoGestureTargets` (555), SceneSetupHintDiagonal/Ready/Retry (1196-1201), SceneSetupPlaceTitleLeft/Right/Center и SceneSetupZoneReturnLeft (1205-1211, => SceneSetupTexts), `clickHandlerRegistered` (753).

Вложенные типы: `enum DuoDemoMatchKind` (329-336, internal, читают DuoLoginHeadAnswers/DuoLoginProfilesRegression), `enum AppMode` (723-727, private, используется полем mode 685).

Поля-держатели (создаются в конструкторе): debugPanel (78), sensorPanel (86), cameraRing (115), final (140), carrierState (178), carrierEvents (181), restartState (198), duoScreen (352), hudShell (584), soloBody (663).

Группы полей состояния (строки): UI: angleRing 108, ringButtons 109, countdownTimer 136, viewCamera 122, uiMode 594, normalMaxWidth/Height 600-601, hudPlate 616, timer 626, fallbackClock 627, follower 656, mode 685, cardSeq 579, voiceFrozen 568, saySink 413, sessionSkeletonFrames 749. Носители: media 165, speedMedia 174, videoZoom/videoPan 163-164, speedSoundFailedFile/Step 185-186, speedSoundRetries 192, SpeedSoundOpenTimeoutSec/Retries 193-194, musicEndSeconds 705, musicTailClock 706, pendingRestore/pendingResume/switchingCamera 709-711, measuredFloorHeightM 696, mediaEndedCount 707. Второй вид: secondViewCorrections 241, currentVideoFile2 242, media2 246, secondGhost 250, secondViewBorder 253, secondViewLabel 262. Ритуал/вход: ritual 274, ritualT 275, leaderT 276, ritualMatch 277, ritualMeasures 278, ritualFinished 279, ritualLastTickUtc 281, duoConfirmDeclined 296, loginSlots 299, duoRitual 303, duoRitualState 305, duoRitualMatch 311, duoRitualFinished 318, duoDemoMatchKind 338, duoDemoRightBodyId 393, gestureMenuSlots 406, ritualFacingRad 427, ritualRootPos 430, ritualLeader 236 (тип RitualLeader: гомоним с ritualLeader в PreGameChrome.Login.cs, там CanonicalFrame!). Настройка сцены: sceneCheckAccept 456, sceneSetupActive 493, sceneSetupStage 496, sceneSetupDiagonal 499, sceneSetupPlace 503, sceneSetupPoint 506, sceneSetupSolved 509, sceneSetupLastMeanM 512, sceneSetupCenterX/Z 517/520, sceneSetupCenterSamples 524, sceneSetupZoneAsked 528, sceneSetupAccuracyLowOpenedAt 533, sceneSetupPauseUntil 537, sceneSetupClock 540, sceneSetupAccept 544, scenePath 423, gestureSceneSuppressed 547, gesturePersonId 551. Попытка/гейт: stopPoseTrackers 714, stopPoseDemoFrame 715, startGateDemoFrame 720, startGateSessionDemo 721, trialParams 660. Настройки/пути: appearancePath 217, tuning 223, tuningPath 227, stopPoseParams 232, profilesPath 571 (public), appliedProfileId 574, remeasureProfileId 280 (=> Profiles). Общий вход: inputOptions 739, userInput 740, machine 741, actions 742, guards 743, stepReaders 744, coordinator 745, pointerInput 746, voiceInput 747, keyboardInput 748, journal 733, advisor 678, currentVideoFile 699, LoginDemoPeople 1191 (public).

### 1.3 Свойства-переходники (X => XHolder.X; имена прежние)

| Держатель (файл объявления) | Переходники (число) |
|---|---|
| debugPanel (DebugPanelView) | 17: trackerBox, recordButton, modeBox, playButton, restartButton, attemptButton, countdownBox, speedSlider, speedValue, soundValue, zoomSlider, zoomValue, countdownText, uiButton, controls, bars, hud |
| sensorPanel (SensorPanelView) | 5: sceneView, sceneFront, sceneTop, sceneStats, sceneNoSensor |
| final (FinalScreenView) | 13: finalCard, finalTitle, finalTotal, finalStats, finalRetryButton, finalCloseButton, finalSoloStack, finalDuoGrid, finalDuoNames, finalDuoTitles, finalDuoBigs, finalDuoStats, finalDuoDuration |
| duoScreen (DuoScreenView) | 10: duoViews, duoLeftZone, duoRightZone, zoneGhostLeft, zoneGhostRight, duoDividerLayer, duoLeftDivider, duoRightDivider, DuoZoneGhostLeft, DuoZoneGhostRight |
| hudShell (HudShellView) | 3: playArea, playAreaHost, playRoot |
| viewsFeature (MainWindow.Views.cs:43) | 3: currentCamera, viewCount, secondViewCamera |
| carrierState (Features/CarrierState) | 11: speedSoundFile, speedSoundStep, speedSoundOpened, speedSoundAppliedUtc, speedSoundPendingSource, media2Ok, mediaOk, videoOk, currentMusicFile, musicEnded, mediaGeneration |
| restartState (Features/RestartState) | 5: restartDiagClock, restartDiagLines, restartDiagRun, restartClockGuardUtc, restartClockFixes |
| attemptFeature (MainWindow.Play.cs:54) | 1: stopPoseStartClock |
| sceneCheckFeature (MainWindow.SceneCheck.cs:21) | 5: SceneCheckPoints, SceneCheckTolM, sceneCheckActive, sceneCheckIndex, sceneCheckErrors |
| tutorial (MainWindow.Tutorial.cs:22) | 2: tutorialFrozen, tutorialDemoFrame |
| Profiles-держатель | 4: remeasureProfileId, duoSoloAsked, profilesPath, appliedProfileId |
| historyFeature (MainWindow.Advisor.cs:20) | 2: historyOwner, demoHistory |
| sceneFeature (MainWindow.Scene3d.cs:21) | 1: floorYm |
| soloBody (UserBody) | 3: coverageSum, coverageCount, userHeading |
| cameraRing | 1: ringArrow |
| tracker (MainWindow.Solver.cs:25) | 6: captureSync, captureCursorBuffer, captureCursorFrames, captureNodSecs, captureShakeSecs, captureLastFrameTicks |
| SceneSetupTexts | 4 const: SceneSetupPlaceTitleLeft/Right/Center, SceneSetupZoneReturnLeft |

ForChecks-адаптеров (только для Regression/К16-регрессий, имена `*ForChecks`, `OptsForChecks`, `RingArrowElement`, `GameGhost`, `SecondGameGhost`): **39** (кластер 576-651 плюс разбросанные). Прочие однострочные: RingArrowToolTip-константа и т.п.

### 1.4 Явные реализации интерфейсов

- `ICarrierEventsHost`: **45 членов** (1142-1186): media, media2, speedMedia, secondGhost, mediaOk, media2Ok, videoOk, speedFactor, uiMode, currentVideoFile, currentVideoFile2, pendingRestore, pendingResume, switchingCamera, stage, CurrentScreen, paused, viewCount, journal, PauseCameraOpen, PauseViewsOpen, mediaEndedCount, musicEndSeconds, musicTailClock, musicEnded, speedSoundOpened, speedSoundRetries, speedMediaOpenedCount, speedMediaFailedCount, speedSoundFailMessage, speedSoundFailedFile, speedSoundFailedStep, speedSoundFile, speedSoundStep, SetStatus, RestartDiag, UpdatePlayButton, ClockSeconds, ClosePauseCameraScreens, PauseScreensClosedByWindow, FinishPlayback, ApplySpeedSound, ApplyStepToCarrier, ResumeOrHold, HoldAtZero. Тела обработчиков носителей живут в Features/CarrierEvents.cs (T111f8ce1): этот блок в окне не сжимается, он и есть переходник.

### 1.5 Конструктор (760-1137): куски

| Строки | Кусок | LOC~ |
|---|---|---|
| 762-799 | журнал сеанса: корень data/sessions vs data/preview/sessions, SessionJournal.Start, 3 глобальных обработчика ошибок, gestures.AttachJournal, RegisterJournalWatchers | 33 |
| 801-817 | общий class-handler кликов ButtonBase, один на процесс (clickHandlerRegistered) | 12 |
| 818-839 | tuning.json + создание объектов с удержанием: stopPoseParams, gestures.HoldSec/Methods, preGame.SetTuning/SetConfirmMethods/SetTutorialHoldText, sceneSetupAccept/sceneCheckAccept, ritual, duoRitual, tutorialStopTracker, stopPoseTrackers, edgePager, ritualLeader | 19 |
| 840-858 | appearance.json + перекрытия --views/--camera2 | 14 |
| 860-871 | размер окна, WorkArea, границы полного экрана, фон | 10 |
| 873-898 | debugPanel + 6 подписок отладочной панели + стартовые OnZoomChanged/OnSpeedChanged | 22 |
| 900-903 | cameraRing | 2 |
| 906-915 | carrierEvents + 7 подписок media/media2/speedMedia | 8 |
| 917-943 | сборка: трансформы видео, speedMedia, ghost, host второго вида, hudPlate, countdownText | 20 |
| 945-967 | final, sensorPanel, duoScreen, mainArea, hudShell, Content | 18 |
| 969-1004 | общий вход команд: inputOptions, machine, actions, guards, stepReaders, coordinator, userInput, attemptFlow, preGameFlow, RegisterFlowActions/Guards, 5 Register*FlowGuards, gestureInput, pointerInput, keyboardInput | 26 |
| 1006-1038 | Register*FlowActions (5), 8 Subscribe*Flow, voice/voiceInput, profilesPath, advisor | 24 |
| 1040-1067 | подписки игрового экрана и финала (10), --mode scene, SetStatus | 18 |
| 1068-1132 | PreviewKeyDown: фокус-гард, журнал клавиш, Space/R/F4/F11/G/V | 52 |
| 1133-1136 | timer.Tick/Start, Closing→StopNow, Loaded→ApplyStartup | 4 |

Обработчики, чьи тела НЕ в этом файле (файл только подписывает): OnTrackerChanged, OnSensorButton, ToggleRecord, OnModeChanged, OnSpeedChanged, OnZoomChanged, CountdownTick, SetUiMode, PlayOrResume, RestartFromZero, StartAttempt, HideFinalOverlay, BackToLibrary, ToggleVoice, ApplyStartup, StopNow, OnTick, OnGestureActivated, OnVoiceStatusChanged, ApplyPlayArea, ApplyFullScreen, RegisterJournalWatchers, ReadFlowState (объявлены в других `MainWindow.*.cs`).

### 1.6 Кто читает internal-члены вне файла (grep -rlw по tools/player_trial+tests, минус MainWindow.cs; суммарно по группам)

| Член(ы) | Читатели вне файла (файлы) |
|---|---|
| mediaOk, videoOk, media2Ok | ~35 файлов: Features (CarrierEvents, AttemptFeature, RecordCard*, SecondViewController, VideoFrameStep, PauseScreensOps), Attempt/*, MainWindow.Card/Media/Startup/Views/Duo, Shots (TourSteps, TourTsvRow, TourRunner, GameScreenShots), Regression ~15, tests CarrierEventsTests/RecordCardFeatureTests.Start/CameraCodesTests/DuoLayoutViewTests/MediaFeatureTests.VideoLayout/RestartMediaTests (последние: свои фейки, «имена»), DuoLayoutView.cs (своё поле, «имена») |
| media2, secondGhost, speedMedia, currentVideoFile, currentVideoFile2 | Features (CarrierEvents, AttemptFeature, RecordCardLoader/Start/Feature/Speed, SecondViewController, CameraCodes, ViewsFeature), Attempt/* (CarrierOps, AttemptPlayback, RestartMedia, AttemptFinalizer, AttemptRestart, PrepareCountdown), MainWindow.Card/Media/Play/Views/Startup/Capture, Regression (Media, MusicStageHalf, MusicSpeedGuard, DuoNoVideo, UiStart, UiPauseVoiceViews, UiCountdownRestart, MediaPlayback, UiPauseContinue, DuoPlayStart, PreGameVoiceSpeedAngle), tests (CarrierEventsTests, CarrierOpsTests, AttemptPlaybackTests.Helpers, AttemptFinalizerTests, PlayEntriesTests, PrepareCountdownTests, RestartMediaTests: на фейках, «имена») |
| uiMode | ~30 файлов по всему дереву (Features, MainWindow.*.cs, Regression UiRegression/UiGameScreensRegression/PreGamePlayback, Shots/TourRunner, tests DuoLayoutViewTests/FinalOverlayTests/PauseScreensOpsTests/CarrierEventsTests: у фейков своё, «имена») |
| cardSeq, CardSeqForChecks | MainWindow.Card/Views, Features (CardViewController, RecordCardFeature, RecordCardStart, ViewsFeature), Regression (PreGame*, Catalog*, ~10 файлов), tests RecordCardFeatureTests.Start (фейк, «имена») |
| stopPoseTrackers, stopPoseDemoFrame, startGateDemoFrame, startGateSessionDemo, stopPoseParams | MainWindow.Play/Settings/Startup, Features (AttemptFeature, AttemptStopPoseOps, AttemptStartGateOps, SettingsFeature), Attempt (StopPoseWatcher, StartGateWatcher), Shots/GameScreenShots, Regression (CaptureRun, UiStopPosePause, UiStartGate, UiPauseContinue, UiCountdownRestart, DuoNoVideo, UiPauseVoiceViews, UiPreviewStop, UiRegression), tests SettingsFeatureTests.* («имена», свои параметры) |
| angleRing, ringButtons, RingArrowToolTip | MainWindow.Views/Input, Features/AngleRing, Features/ViewsFeature, CameraRingView, DebugPanelView, Regression (UiGameScreens, UiRegression, CatalogBrowse, CatalogRingCards), tests CameraRingViewTests/DebugPanelViewTests («имена»: свои канвасы) |
| tuningPath, appearancePath | MainWindow.Settings/Views, Features (SettingsFeature, CardViewController), Regression (UiSettings, UiPauseVoiceViews) |
| coverageSum, coverageCount | MainWindow.Card/Advisor, Features (FinalOverlay, RecordCardLoader), Attempt/FinalCardTexts, Regression (PreGameHistoryAttempts, PreGameDemoHistory, UiCountdownRestart), tests FinalCardTextsTests («имена») |
| speedSoundFile, speedSoundFailMessage, speedMediaOpenedCount, speedMediaFailedCount | MainWindow.Media/Card, Features (CarrierEvents, AttemptFeature, RecordCardFeature/Start), Shots/TourRunner, Regression (Media, MusicStageHalf, MusicSpeedGuard), tests CarrierEventsTests (фейк, «имена») |
| restartDiagClock, restartDiagLines, restartClockFixes | MainWindow.Startup, Regression (MusicStageHalf, MusicSpeedGuard) |
| profilesPath, appliedProfileId | MainWindow.Startup/Advisor, Startup/StartupProfiles, Features/ProfilesFeature, Regression ~8, tests ProfilesFeatureTests.* (свои, «имена») |
| historyOwner, demoHistory | MainWindow.Media/Startup, Startup/StartupPlan, Features (HistoryFeature, NextUpAdvisor), Regression (PreGameDemoHistory, PreGameHistoryTail, UiPreviewOffer, UiPreviewStop), tests HistoryFeatureTests.* (свои, «имена») |
| duoRitualMatch, duoRitualFinished, duoDemoMatchKind, DuoDemoLeftId/RightId/ReturnId, referenceGroundShift | MainWindow.Duo/Login/Startup/Card, Features (LoginFeature, DuoEntryOps, RecordCardLoader), Login/DuoLogin, Login/ILoginHost, Regression (DuoLoginHeadAnswers, DuoLoginProfiles, DuoPlayStart, DuoPlayerLoss), tests LoginFeatureTests.Helpers/LoginSoloStepTests (через ILoginHost) |
| journal | MainWindow.* (многие), GestureInput, tests GetField (см. 1.7) |
| TourExitCode, TourTsvColumns | Program, Shots/TourRunner, TourBitmapChecks, ShotDrivers |
| SceneSetupTargets, SetupMaxRounds, SceneSetupHintDiagonal/Ready, SceneCheckPoints, SceneCheckTolM, sceneCheckActive, sceneCheckErrors | MainWindow.SceneSetup/Solver, Features (SceneSetup*, SceneCheck*), PreGameChrome.cs, SceneSetup/ISceneSetupHost, Shots/ShotBeams, Regression (PreGameSceneDemos, PreGameSceneCheck, PreGameSceneSetup*, SceneSetupDriver, PreGameMenu), tests SceneSetup*/SceneCheck*/Scene3dUserFeedTests: у фич свои статические копии-источники, часть «имена» |
| sceneSetupActive/Stage/Clock/LastMeanM/Solved/AccuracyLowOpenedAt | Regression GetField (см. 1.7); прямых чтений вне окна почти нет |
| voiceFrozen | MainWindow.Input, Shots/ShotBeams |
| fallbackClock, hudPlate | MainWindow.Card/Play/Startup/Input/Duo, Features/AttemptFeature, RecordCardLoader, Attempt/IAttemptClock, Regression (MusicShortWav, UiRegression, UiGameScreens), DuoLayoutView («имена») |
| currentCamera, viewCamera | GameChrome, MainWindow.Input/Card/Views, PauseCameraScreens, Features (AttemptFeature, AngleRing, RecordCardLoader, ViewsFeature, VideoFrameStep, PauseScreensOps), Regression (UiGameScreens, PreGameVoiceSpeedAngle), Shots/TourRunner, tests StubAttemptView («имена») |

Вывод: почти каждый internal-член файла читают 3-35 файлов; комментарии `// internal: Regression/...` в коде соответствуют действительности.

### 1.7 Сверка GetField (все тесты+tools, `grep -rn 'GetField("' tests tools`)

Имена из GetField, совпавшие с объявлениями ЭТОГО файла: `guards` (743; 9 тестовых файлов Flow*Tests + MainWindowFlowWiringTests.RegistrationActions), `journal` (733; 6 файлов), `ritualMatch` (277; MainWindowFlowWiringTests.VoiceYes), `sceneSetupActive` (493), `sceneSetupStage` (496), `sceneSetupClock` (540), `sceneSetupLastMeanM` (512), `sceneSetupSolved` (509), `sceneSetupAccuracyLowOpenedAt` (533): последние шесть в FlowSceneSetupStepsTests, FlowSceneSetupClockTests, FlowSceneSetupSolverTests, MainWindowFlowWiringTests.SceneSetupNod. Остальные GetField-имена (`preGame`, `stage`, `game`, `shell`, `scene`, `cursorVisible`, `overlay`, `session`, `root`, `tutorial*`, `AccuracyLow`, `Ready`): поля других partial-файлов окна или чужих классов; к этому файлу не относятся (цель GetField построчно не сверялась: пометка «не подтвердил» для preGame/stage/game/shell/scene).

### 1.8 Тесты (tests/), читающие члены файла

Прямо (internal без GetField): почти нет: tests работают через фейки-хосты; совпадения имён в CarrierEventsTests, DuoLayoutViewTests, FinalCardTextsTests, HistoryFeatureTests, ProfilesFeatureTests, SettingsFeatureTests, CameraCodesTests, CameraRingViewTests, DebugPanelViewTests, PausePillViewTests, StubAttemptHost: «имена» (свои одноимённые члены фейков/фич). Через GetField у окна: FlowSceneSetup*Tests, MainWindowFlowWiringTests.*, MainWindowPlayWiringTests (stage/game: другие partial), FlowLoginSoloStepsTests (guards), FlowSceneCheckStepsTests (scene: другой partial), FlowTutorial*Tests (tutorial*: другой partial). Основной проверочный контур: не tests/, а Regression-файлы внутри tools/player_trial (см. 1.6).

### 1.9 Предложение выноса (4 сущности; T111f8sa: новые типы верхнего уровня, без partial)

1. **JournalBootstrap** (static-тип): куски конструктора 762-817 (журнал + class-handler кликов), ~50 LOC. Поверхность: `static SessionJournal? Start(Options, gestures)` + `static void RegisterClickHandler()`. Зовущих нет (вызывается один раз из конструктора). Уедет ~50, останется вызов 2 строки.
2. **SceneSetupUiState** (состояние полной/быстрой настройки): 15 полей sceneSetup*/sceneCheckAccept/gesturePersonId + константы SceneSetupTargets/SetupMaxRounds/подсказки/пороги + enum-часть, ~100 LOC деклараций. Поверхность: данные; потребители MainWindow.SceneSetup.cs и Features/SceneSetupFeature* получают держатель (фича уже существует: рядом). Остаются в окне: GetField-имена для 4 тестовых файлов (свойства с теми же именами, ~12 LOC) + 7 ForChecks (~7 LOC). Уедет ~100, добавится ~20 переходников.
3. **DuoLoginState** (вход и демо-вход вдвоём): duoRitual, duoRitualState, duoRitualMatch, duoRitualFinished, duoDemoMatchKind (+enum), duoDemoRightBodyId, duoConfirmDeclined, loginSlots, gestureMenuSlots, referenceGroundShift + consts DuoDemo*, ~65 LOC. Поверхность: данные + существующий ILoginHost (уже отдаёт DuoDemoLeftId/RightId). Читатели: MainWindow.Duo/Login/Startup/Card, LoginFeature, Login/DuoLogin, Regression 4 файла (~15 мест) и tests через ILoginHost. Переходники-имена ~10 LOC; либо перевод 4 Regression-файлов (~15 мест, механический).
4. **SecondViewUi** (второй вид эталона): media2, secondGhost, secondViewBorder, secondViewLabel, currentVideoFile2, secondViewCorrections, media2Ok + сборка host (937-943), ~55 LOC. Поверхность: элементы и флаги; подписки событий конструктора остаются в окне через существующий CarrierEvents (интерфейс ICarrierEventsHost уже отдаёт media2/secondGhost/media2Ok/currentVideoFile2). Окно держит переходники-имена (~10 LOC). Читателей ~25 файлов: переводить их нельзя дёшево, только переходники.

Итог по 4 сущностям: уедет ~270, вернётся переходников ~42 → остаток **~460 LOC. Цель ≤200 для MainWindow.cs четырьмя сущностями недостижима.** Резервы сверх четырёх: PreviewKeyDown в KeyboardShortcuts с узким хостом (uiMode/stage/journal/keyboardInput + 4 делегата), ~52 LOC; сборка вида 917-967 в FactoryView, ~55; flow-сборка 969-1038, ~50; подписки игрового экрана 1040-1067, ~18. Даже всё вместе даёт остаток ~300-330. Дальнейшее уменьшение упирается в: 39 ForChecks-адаптеров и ~25 internal-полей с пометками «internal: Regression/...» (читают ~40 файлов Regression: перевод = сотни мест, нецелесообразно), 45 LOC ICarrierEventsHost (должны остаться в окне: образец CarrierEvents), ~50 LOC переходников к подвидам ради «имён прежних». Мешает чистому разрезу: перекрёстное использование состояния носителей тиком, фичами и CarrierEvents; журнал пишут 12 partial-файлов; «имена прежние» фиксирует десятки Regression-читателей.

---

## 2. PreGameChrome.Login.cs

### 2.1 Секции

| Строки файла | Что | LOC |
|---|---|---|
| 1-31 | шапка (история T111f5d1), usings, док класса `partial PreGameChrome : ILoginView` | 18 |
| 32-45 | вложенный `public enum DuoSlotButtons` (None/Solo/Confirm/Choose; в MainWindow.cs алиас `using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons`, строка 28) | 9 |
| 46-198 | поверхность проверок: 30 свойств Login*/Players* + SetLoginDuoCreateMode, LoginDuoSideButton, FindDuoButton, LoginButtonByText, LoginElementBounds, SetPlayersSwitch | 97 |
| 199-237 | SetSensor, MakeLoginSceneCanvas | 33 |
| 240-326 | BuildLoginUserSceneHost, MakeLoginScenePanel, UpdateLoginPanelSizes, ApplyLoginSceneView | 70 |
| 327-482 | SetRitualScene, SetRitual, SetLoginDuo, SetRitualSceneDuo, SetRitualDuo, SetDuoJoinOffer, SetDuoConfirmOffer, SetDuoSilhouette | 125 |
| 483-612 | UpdateLogin, UpdateLoginDuo, BuildDuoSideRow, RebuildDuoExtraRow, MakeCommandButton, AddCommandLoginButton, MakeDuoBar | 106 |
| 613-816 | UpdateLoginState, RebuildLoginButtons | 146 |
| 817-851 | LoginStep | 25 |
| 852-909 | блок 30 полей | 30 |

### 2.2 Методы (читает/пишет: поля этого файла, если не оговорено)

| Метод (строки) | Читает | Пишет | Зовёт | Зовут вне файла |
|---|---|---|---|---|
| SetPlayersSwitch (190-198) | CurrentScreen, bandButtons, editingProfileId (чужие поля partial) | duoCardOn, playersCountShown | RebuildRecord | LoginFeature, DuoEntryOps, ~10 tests |
| SetSensor (200-215) | CurrentScreen, bandButtons, editingProfileId | sensorRunning | UpdateLogin | SensorSessionController, LoginFeature, MainWindow.Capture, 3 Regression, ~10 tests |
| MakeLoginSceneCanvas (219-237) |: | новый GhostCanvas |: | PreGameChrome.cs (построение экрана) |
| BuildLoginUserSceneHost (240-253) | loginUserScene | loginStandText |: | PreGameChrome.cs |
| MakeLoginScenePanel (257-270) |: | label (out) |: | PreGameChrome.cs |
| UpdateLoginPanelSizes (277-311) | loginScreen, loginLeaderScene/UserScene, loginLeaderLabel/loginUserLabel, ritualLeader | Width/Height холстов | ApplyLoginSceneView | PreGameChrome.cs |
| ApplyLoginSceneView (315-326) | loginLeaderScene, loginUserScene | SetStaticView |: | PreGameChrome.cs, PreGameChrome.Profiles.cs |
| SetRitualScene (336-351) | CurrentScreen | leaderCount, leaderCaption, ritualLeader, loginStandText | ApplyLoginSceneView, UpdateLogin | LoginFeature, LoginSoloStep, Login/LoginRitual, ILoginView, PreGameChrome.cs, ~8 tests |
| SetRitual (353-362) | CurrentScreen | ritualState, ritualMatch, ritualHint | UpdateLogin | MainWindow.Startup, LoginFeature, LoginSoloStep, Login/LoginRitual, ILoginView, 2 Regression, ~10 tests |
| SetLoginDuo (366-399) | CurrentScreen, duoLoginOn | duoLoginOn, loginDuoSceneFrame/LeaderPanel/UserPanel видимость, duoLeftLine/RightLine, duoPlayVisible, duoLeft/RightButtons, duoHeading, duoNote, HeadAnswer (чужое) | UpdateLoginDuo, UpdateLoginState | LoginFeature, LoginSoloStep, ILoginView, 3 Regression, ~10 tests |
| SetRitualSceneDuo (402-413) | CurrentScreen | leaderCount, leaderCaption, холсты duo | SetDuoSilhouette, UpdateLogin | DuoLogin, LoginFeature, ILoginView, PreGameChrome.cs, ~5 tests |
| SetRitualDuo (417-434) | CurrentScreen | duoHeading/Note, duoLeft/RightLineText, duoLeft/RightProgress01, duoLeft/RightButtons, duoPlayVisible | UpdateLoginDuo | LoginFeature, LoginSoloStep, ILoginView, 2 Regression, ~5 tests |
| SetDuoJoinOffer (437-449) | CurrentScreen, duoLoginOn | duoJoinOffer | UpdateLoginState | LoginFeature, ILoginView, ~5 tests |
| SetDuoConfirmOffer (453-465) | CurrentScreen, duoLoginOn | loginDuoConfirmOffer | UpdateLoginState | MainWindow.Flow.Login, LoginFeature, ILoginView, 3 Regression, ~10 tests |
| SetDuoSilhouette (468-482) |: | Visibility, SetReference, SetStaticView canvas |: | только внутри файла |
| UpdateLogin (484-494) | duoLoginOn |: | UpdateLoginDuo/UpdateLoginState | PreGameChrome.cs, PreGameChrome.Navigation.cs, LoginFeature.cs:341 (через ILoginView), MainWindow.Login/Startup/MainWindow.cs (совпадение имени: там UpdateLoginMode и вызовы view.UpdateLogin через chrome; часть «имена») |
| UpdateLoginDuo (498-536) | loginHeading/Note/Digit/DigitCaption (чужие), loginDuoPanel, duoLeft/RightBar, duoLeft/RightSoloButton, duoLeft/RightExtra, duoPlayButton, leaderCount/Caption | тексты и видимость | RebuildDuoExtraRow | PreGameChrome.cs |
| BuildDuoSideRow (539-548) |: | row |: | PreGameChrome.cs |
| RebuildDuoExtraRow (553-569) |: | row | MakeCommandButton, Targets.* | только внутри (UpdateLoginDuo) |
| MakeCommandButton (573-580) |: | button | FlowDecl.SetKind/SetTarget | PreGameChrome.cs |
| AddCommandLoginButton (584-590) | loginButtons | button | FlowDecl.SetKind/SetTarget | только внутри |
| MakeDuoBar (592-612) |: | Border |: | PreGameChrome.cs |
| UpdateLoginState (615-733) | LoginDuoConfirmOffer, loginDuoPanel/Progress/Buttons/Digit/DigitCaption, ritualState, ritualMatch, remeasureMode, remeasureName (чужое), sensorRunning, ritualHint, leaderCount/Caption, duoJoinOffer | тексты, ширину fill, ключ ряда | LoginFeature.LoginMatch (Features/LoginFeature.cs:166: «имена»: это метод фичи, не поле), RebuildLoginButtons | PreGameChrome.cs, LoginSoloStep.cs (свой одноимённый: «имена»), DuoLoginConfirmRegression (вызов view.UpdateLogin? «имена») |
| RebuildLoginButtons (737-816) | ritualState, sensorRunning, duoJoinOffer, LoginDuoConfirmOffer, remeasureMode, loginButtons, duoConfirmButton/duoDeclineButton (чужие) | loginButtonsKey, HeadAnswer (чужое), ряд | MakeCommandButton, AddCommandLoginButton, Targets.* | PreGameChrome.cs |
| LoginStep (822-851) | remeasureMode, LoginDuoConfirmOffer, LoginDuoMode, ritualState, ritualMatch, sensorRunning |: | LoginFeature.LoginMatch | MainWindow.Flow.Login, 2 Regression (DuoLoginHeadAnswers, PreGameRitualProfiles), tests FlowLogin* (там «имена» PlayerFlow-строк шагов: Core-тесты) |
| Свойства проверок (46-187) | loginNote, duoLeftLine/RightLine, duoPlayButton, duoConfirmButton/duoDeclineButton, loginHeading, duoLeft/RightSoloButton, duoLoginOn, loginDuoConfirmOffer, remeasureMode, loginDuoCreateMode, editingProfileId, loginDuoSceneFrame, root, loginScreen, loginState, loginDuoPanel, loginLeader*/User*, loginStandText, playersOneButton/playersTwoButton (чужие поля partial) |: | FindDuoButton, LoginElementBounds | Regression: PreGameLogin, PreGameRitualProfiles, DuoLoginEntrance, DuoLoginHeadAnswers, DuoLoginProfiles, DuoLoginConfirm; tests: LoginRowStabilityTests, LoginDuoConfirmTests, MainWindowFlowWiringTests.VoiceYes, DuoEntryOpsTests, FlowLoginButtonsTests, LoginFeatureTests.* |

Гомонимы («имена»): `ritualLeader`: в MainWindow.cs это RitualLeader, здесь CanonicalFrame; `ritualMatch`: internal у окна, private здесь; `remeasureMode`/`ritualHint`/`sensorRunning`/`UpdateLoginState`: свои одноимённые у Features/LoginSoloStep и ProfileEditorView; `EditingProfileId`: также свойство ProfileEditorView; `LoginStep`: строки шагов PlayerFlow в Core-тестах.

### 2.3 Поля (852-909): кто читает/пишет вне файла

Все 30 полей private. Вне Login-файла их трогает только тот же класс в других partial-файлах:
- PreGameChrome.cs (построение экрана входа): loginLeaderScene, loginUserScene, loginHeading, loginNote, loginButtons, loginProgress + вызовы MakeLoginSceneCanvas/BuildLoginUserSceneHost/MakeLoginScenePanel/UpdateLoginPanelSizes/UpdateLoginDuo/RebuildLoginButtons/BuildDuoSideRow/MakeDuoBar/MakeCommandButton.
- PreGameChrome.Navigation.cs: loginButtonsKey (сброс при показе экрана), remeasureMode (сброс), UpdateLogin.
- PreGameChrome.Profiles.cs: sensorRunning.
GetField по этим полям: нет ни одного (grep GetField не находит login*-полей). Рефлексивных читателей нет.

### 2.4 Тесты (tests/), читающие члены файла

DuoEntryOpsTests, FlowLoginButtonsTests, FlowLoginSoloStepsTests, FlowPreGameActionsTests.Login, FlowProfileEditorStepsTests (SetSensor), FlowRecordExtraButtonsTests, GestureHeadTests.HeadAnswer, GestureTargetsTree*, LayoutBandFixTests.RecordCard, LayoutBandTests.RecordCardScreens, LayoutFitsCatalogData, LayoutFitsLoginTests, LayoutFitsProfilesTests, LayoutFitsRecordCardTests, LayoutFitsScreen, LoginDuoAnswerTests, LoginDuoConfirmTests.ConfirmOffer/DuoMode, LoginFeatureTests.* (Helpers/ApplyLoginPeople/DuoAnswer/EnterSolo/Match/Reset/Surface), LoginLayoutTests, LoginPanelFitsTests.DuoLogin/SoloLogin/SuggestLogin, LoginRowStabilityTests, LoginSoloStepTests, MainWindowFlowWiringTests.VoiceYes. Эти тесты зовут члены через chrome/фейки ILoginView; PlayerFlowPreGameLogin*Tests (Core): «имена» (строки шагов PlayerFlow).

### 2.5 Предложение выноса (3 сущности; цель ≤200 достижима)

1. **LoginBoundsProbe** (геометрия для проверок): LoginDuoSceneFrameBounds, LoginSceneColumnWidth, LoginScreenBounds, LoginStateBounds, LoginDuoRowsBounds, LoginLeaderLabel/FrameBounds, LoginUserLabel/FrameBounds, LoginElementBounds, LoginLeaderScene, LoginUserScene, LoginStandTextVisibility, LoginColumnCount, LoginNoteText, LoginDuoLeftLine/RightLine: ~75 LOC. Поверхность: root + ссылки на элементы (конструктор). Зовущие: только tests (~10 файлов LayoutFits*/LoginPanelFits*/LoginLayout/LoginRowStability) и 2 Regression (PreGameLogin, PreGameRitualProfiles): перевод ~25 мест, механический; либо chrome держит однострочные переходники (без выигрыша).
2. **DuoLoginView** (вход вдвоём: подвид, образец DuoScreenView): enum DuoSlotButtons (осторожно: алиас using в MainWindow.cs:28 и ILoginHost ссылаются на тип), поля duo*, SetLoginDuo, SetRitualSceneDuo, SetRitualDuo, SetDuoJoinOffer, SetDuoSilhouette, UpdateLoginDuo, BuildDuoSideRow, RebuildDuoExtraRow, MakeDuoBar, SetPlayersSwitch + свойства LoginDuo*, ~230 LOC. Поверхность хоста: элементы блока входа (loginHeading/Note/Digit/DigitCaption/DuoPanel, duoLeft/RightBar/Row/Extra/SoloButton, duoPlayButton, duoConfirmButton/duoDeclineButton, loginDuoSceneFrame, loginDuoCenter, duoLeftLine/RightLine), CurrentScreen, HeadAnswer. Мешает: половина элементов объявлена в PreGameChrome.cs и строится там же; LoginFeature зовёт через ILoginView (реализация-переходник остаётся в классе, ~30 LOC).
3. **LoginRitualView** (счёт-ритуал и ряд кнопок): ritualState, ritualMatch, ritualHint, leaderCount, leaderCaption, sensorRunning, loginButtonsKey, MakeLoginSceneCanvas, BuildLoginUserSceneHost, MakeLoginScenePanel, UpdateLoginPanelSizes, ApplyLoginSceneView, SetRitualScene, SetRitual, SetDuoConfirmOffer, UpdateLoginState, RebuildLoginButtons, MakeCommandButton, AddCommandLoginButton, LoginStep, ~250 LOC. Поверхность: те же элементы + LoginFeature.LoginMatch + Targets. Мешает: UpdateLogin ветвит по duoLoginOn между сущностями 2 и 3 (общий диспетчер остаётся в классе); remeasureMode/remeasureName/editingProfileId живут в PreGameChrome.Profiles.cs.

Оценка остатка: 661 − (75+230+250) + адаптеры ILoginView и Regression-переходники ~100 ≈ **~205 LOC: цель ≤200 достижима на грани**; с переводом Regression-читателей (LoginDuoSideButton/LoginButtonByText/LoginStep/LoginDuoConfirmOffer/LoginDuoMode: DuoLoginConfirm, DuoLoginEntrance, DuoLoginHeadAnswers, DuoLoginProfiles, PreGameLogin, PreGameRitualProfiles: суммарно ~25 мест) запас становится устойчивым.

---

## 3. Чего делать нельзя (из кода, не из спеки)

- `MainWindow.cs:28`: using-алиас `DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons`: перемещение типа enum ломает алиас (правится одной строкой, но это правка окна).
- Class-handler кликов регистрируется один раз на процесс (753, 801-817): при выносе журнала сохранить семантику «один на процесс».
- Static-кисти Panel/Text/RingIdle (64-72) заморожены из-за гонки стилей T111f2b2: комментарий в коде запрещает разморозку.
- Имена полей окна фиксируют Regression-файлы и GetField-тесты: любое перемещение состояния без переходника с прежним именем рождает правки в ~40 файлах.

## 4. Не подтверждено / ограничения разведки

- Цель GetField построчно не сверялась: для preGame, stage, game, shell, scene, tutorial* не исключено, что GetField берёт поле другого объекта (но имена совпадают с полями окна в других partial-файлах).
- Часть совпадений grep в tests (фейки-хосты CarrierEventsTests, DuoLayoutViewTests и др.) помечена «имена»: реальные чтения членов окна тестами почти отсутствуют; основной читатель internal-членов окна: Regression-каталог tools/player_trial/Regression.
- Тела методов окна и точные объёмы их использования в этом отчёте не разбирались (файл их не содержит); разбор вызовов между partial-файлами ограничен перечнем подписок конструктора.
