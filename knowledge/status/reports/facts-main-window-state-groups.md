# Факты: группы объявлений главного файла окна (T111f8)

## Метод и определения

- MainWindow.cs прочитан целиком (855 строк). Строка кода = непустая и не чисто-comment: всего 399 (совпало с брифом). Конструкторы (716-718 и 720-797) = 54 кодовые строки. Объявления членов = 312 кодовые строки (awk); сумма по группам 311, расхождение ручной разметки 1 строка. Остальные ~33: using, namespace, шапка класса.
- Читатели искались grep -P по границе слова. Однофамильцы отфильтрованы контекстом: во внешних файлах требуется приёмник window./host./MainWindow.; в частях окна (MainWindow*.cs) считается голое имя (это использование внутри класса). bin/obj исключены. Точечные проверки редких приёмников: TrackClock.cs:87 host.RestartDiagActive; CameraRingView.cs:23 MainWindow.RingArrowElement; PreGameTargetTables.cs:22 MainWindow.SceneSetupTargets.
- Категории: (а) части класса окна tools/player_trial/MainWindow*.cs; (б) прочие типы tools/player_trial кроме MainWindow*.cs и Regression; (в) tools/player_trial/Regression; (г) tests/DanceLab.View.Tests; (д) имя строки: литерал "имя" в tools+tests; отдельно помечены отражения GetField/GetProperty/SetField("имя") - они и ломают вынос.
- a_hits = вхождения имён группы в MainWindow*.cs (декларации + использование в конструкторе и частях); это число замен при переписывании на держатель.

## Таблица групп (п.4)

Формат: группа | членов | строк | (а) файлы/вхождений | (б) файлы/вхождений | (в) файлы/вхождений | (г) файлы/вхождений | (д)

| Группа | Чл | LOC | а | б | в | г | д |
|---|---|---|---|---|---|---|---|
| A элементы и подвиды (элементы, контролы носителей, таймер тика) | 43 | 67 | 14/171 | 10/101 | 25/234 | 0 | нет |
| B носители и музыка | 31 | 31 | 8/135 | 8/83 | 17/84 | 0 | нет |
| C рестарт и запасные часы | 8 | 9 | 5/34 | 1/1 | 3/13 | 1/1 | нет |
| D таймер отсчёта попытки | 1 | 1 | 3/3 | 1/1 | 0 | 0 | нет |
| E настройка и параметры запуска, тур | 13 | 25 | 17/59 | 12/53 | 7/50 | 1/1 | нет |
| F профили и вход вдвоём | 21 | 36 | 7/61 | 10/22 | 10/45 | 2/7 | нет (литералы посторонние) |
| G ритуал до трека | 12 | 12 | 9/51 | 3/7 | 6/13 | 0 | GetField("ritualMatch"), 1 тест-файл |
| H история и советчик | 3 | 3 | 4/9 | 2/2 | 4/12 | 0 | нет |
| I настройка и проверка сцены, пол | 41 | 45 | 12/124 | 13/45 | 8/59 | 7/9 | GetField("sceneSetup*"), 4 тест-файла |
| K журнал, capture-протокол, голос-снимок | 9 | 9 | 13/45 | 9/20 | 3/16 | 0 | GetField("journal"), 5 тест-файлов |
| L танцевальный поток: остановка позы, старт-гейт, обучение, покрытие | 11 | 11 | 5/46 | 3/4 | 11/60 | 0 | нет |
| M ракурсы и виды эталона | 6 | 6 | 6/23 | 7/13 | 11/45 | 0 | нет |
| N гейты проверок (ForChecks, GameGhost, RingArrowElement) | 42 | 42 | 1/43 | 1/1 | 28/413 | 3/9 | нет |
| O общий вход команд (machine, actions, guards и др.) | 10 | 10 | 10/170 | 6/95 | 4/6 | 17/61 | GetField("guards"), 11 тест-файлов |
| P статические кисти | 5 | 5 | 4/15 | 4/12 | 0 | 0 | нет |

Имена членов:

- A (43): debugPanel, sensorPanel, final, duoScreen, hudShell, cameraRing, angleRing, ringButtons, trackerBox, recordButton, modeBox, sceneView, playButton, restartButton, attemptButton, countdownBox, countdownText, speedSlider, zoomSlider, finalCard, finalRetryButton, finalCloseButton, media, media2, speedMedia, secondGhost, secondViewBorder, secondViewLabel, mainArea, duoViews, duoLeftZone, duoRightZone, zoneGhostLeft, zoneGhostRight, playAreaHost, playRoot, uiButton, controls, bars, hud, hudPlate, timer, RingArrowToolTip.
- B (31): carrierState, carrierEvents, speedSoundFile, speedSoundStep, speedSoundOpened, speedSoundFailedFile, speedSoundFailedStep, speedSoundFailMessage, speedSoundAppliedUtc, speedSoundPendingSource, speedMediaOpenedCount, speedMediaFailedCount, speedSoundRetries, SpeedSoundOpenTimeoutSec, SpeedSoundOpenRetries, mediaOk, videoOk, currentVideoFile, currentMusicFile, musicEnded, musicEndSeconds, mediaEndedCount, mediaGeneration, pendingRestore, pendingResume, switchingCamera, musicTailClock, media2Ok, secondViewCorrections, currentVideoFile2.
- C (8): restartState, restartDiagClock, restartDiagLines, restartDiagRun, restartClockGuardUtc, restartClockFixes, fallbackClock, RestartDiagActive.
- D (1): countdownTimer.
- E (13): TourExitCode, TourTsvColumns, appearancePath, tuning, tuningPath, stopPoseParams, trialParams, scenePath, mode, AppMode (enum), uiMode, normalMaxWidth, normalMaxHeight.
- F (21): remeasureProfileId, profilesPath, appliedProfileId, DuoDemoLeftId, DuoDemoRightId, duoConfirmDeclined, loginSlots, duoRitual, duoRitualState, duoRitualMatch, duoRitualFinished, duoSoloAsked, DuoDemoMatchKind (enum), duoDemoMatchKind, duoDemoRightBodyId, DuoDemoReturnId, DuoDemoLagSec, DuoLostHintSec, gestureMenuSlots, saySink, LoginDemoPeople.
- G (12): ritualLeader, ritual, ritualT, leaderT, ritualMatch, ritualMeasures, ritualFinished, ritualLastTickUtc, RitualTimeoutLimitSec, ritualFacingRad, ritualRootPos, cardSeq.
- H (3): historyOwner, demoHistory, advisor.
- I (41): SceneCheckPoints, SceneCheckTolM, sceneCheckActive, sceneCheckIndex, sceneCheckErrors, sceneCheckAccept, SceneSetupTargets, SceneSetupHoldDriftDeg, SetupPlaceSettleSec, SetupMaxRounds, AccuracyLowNodDelaySec, SceneSetupPauseSec, SceneSetupDoneSec, sceneSetupActive, sceneSetupStage, sceneSetupDiagonal, sceneSetupPlace, sceneSetupPoint, sceneSetupSolved, sceneSetupLastMeanM, sceneSetupCenterX, sceneSetupCenterZ, sceneSetupCenterSamples, sceneSetupZoneAsked, sceneSetupAccuracyLowOpenedAt, sceneSetupPauseUntil, sceneSetupClock, sceneSetupAccept, SceneSetupHintDiagonal, SceneSetupHintReady, SceneSetupHintRetry, SceneSetupPlaceTitleLeft, SceneSetupPlaceTitleRight, SceneSetupPlaceTitleCenter, SceneSetupZoneReturnLeft, FloorRecalcTicks, floorYm, measuredFloorHeightM, gestureSceneSuppressed, gesturePersonId, NoGestureTargets.
- K (9): journal, sessionSkeletonFrames, captureSync, captureCursorBuffer, captureCursorFrames, captureNodSecs, captureShakeSecs, captureLastFrameTicks, voiceFrozen (voiceFrozen отнесён сюда как «диагностика и снимки»).
- L (11): stopPoseStartClock, coverageSum, coverageCount, stopPoseTrackers, stopPoseDemoFrame, startGateDemoFrame, startGateSessionDemo, tutorialFrozen, tutorialDemoFrame, tutorialStopTracker, soloBody.
- M (6): currentCamera, viewCamera, viewCount, secondViewCamera, follower, referenceGroundShift.
- N (42): OptsForChecks, RingArrowElement, ViewCountForChecks, AppearancePathForChecks, TuningPathForChecks, SecondViewCameraForChecks, StageForChecks, CatalogForChecks, CurrentMusicFileForChecks, MediaOkForChecks, VideoOkForChecks, TrackForChecks, CardSeqForChecks, RitualMatchForChecks, LastRitualStateForChecks, ScenePathForChecks, RitualDemoForChecks, RitualDemoStandForChecks, RitualFinishedForChecks, AppliedProfileIdForChecks, RemeasureProfileIdForChecks, RitualLastTickUtcForChecks, GestureDemoPoseForChecks, RitualTForChecks, LeaderTForChecks, SceneSetupStageForChecks, SceneSetupPointForChecks, SceneSetupRoundForChecks, SceneSetupPlaceForChecks, SceneSetupPauseUntilForChecks, SceneForChecks, GesturePlaneFromSceneForChecks, GestureSceneSuppressedForChecks, TuningForChecks, JournalForChecks, SceneSetupActiveForChecks, SceneSetupLastMeanMForChecks, SceneSetupZoneAskedForChecks, GameGhost, SecondGameGhost, DuoZoneGhostLeft, DuoZoneGhostRight.
- O (10): inputOptions, userInput, machine, actions, guards, stepReaders, coordinator, pointerInput, voiceInput, keyboardInput.
- P (5): Panel, Text, RingIdle, RingActive, RingActiveText.

Примечание к счёту: в таблице выше K показан как 9 членов и 9 строк (voiceFrozen отнесён в K); сумма групп 311 строк при awk-счёте членов 312 - погрешность ручной разметки 1 строка на границе.

## Ответы п.5 по группам (что стоит вынос в тип-держатель)

Механика для всех групп одна: (1) код окна переписывает голые имена на window.x.<Имя> - a_hits замен в MainWindow.cs плюс 0-16 других частях окна; (2) внешние читатели (б)+(в)+(г) либо переписываются (сумма hits), либо окно держит 1-строчные переадресации с прежними именами (тогда экономия строк почти нулевая); (3) читатели по имени строки (д) при переадресациях не ломаются, без них ломаются.

- A: самый дорогой перевод: 25 файлов Regression (234 вхождения) + 10 внешних файлов (101) + 13 частей окна. По правилу «имена прежние» остаётся в окне; вынос экономит 67 строк только ценой сотен правок.
- B: держатель уже есть (CarrierState, строка 154): mediaOk, videoOk, media2Ok, currentMusicFile, musicEnded, mediaGeneration, speedSoundFile/Step/Opened/AppliedUtc/PendingSource - уже переадресации. Осталось перенести в CarrierState 12 самостоятельных полей (speedSoundFailed*, счётчики speedMediaOpenedCount/FailedCount, speedSoundRetries, константы таймаута, pendingRestore/Resume, switchingCamera, musicTailClock, mediaEndedCount, currentVideoFile, currentVideoFile2, secondViewCorrections) и сохранить переадресации для 17 регрессий.
- C: держатель уже есть (RestartState, строка 174); RestartDiagActive - приватное свойство поверх restartDiagClock (читает TrackClock.cs:87 и 3 музыкальные регрессии). Действия как у B.
- D, H, M: крошечные (1-6 строк), читателей мало; вынос дёшев, но экономия мала; M логично двигать вместе с B (носители второго вида).
- E: 7 регрессий (50 вхождений) + 12 внешних файлов (53); читателей по имени строки нет; выносится чисто.
- F: 10 регрессий (45) + 10 внешних файлов (22) + tests через фейки; отражений нет; выносится чисто.
- G: отражение GetField("ritualMatch") в MainWindowFlowWiringTests.VoiceYes.cs (typeof(MainWindow).GetField, NonPublic) - при выносе нужен переходник-свойство ritualMatch с тем же именем (1 строка) или правка теста. Литерал "ritualMatch" в FlowLoginSoloStepsTests бьёт в поле фичи preGame, не окна - не ломается.
- I: отражения GetField по 6 именам sceneSetup* в 4 тест-файлах (FlowSceneSetupClockTests, FlowSceneSetupStepsTests, FlowSceneSetupSolverTests, MainWindowFlowWiringTests.SceneSetupNod) плюс литералы "sceneSetupPauseUntil" x10 там же (тот же рефлекс-помощник) - обязательны переадресации с теми же именами, порядка 6 свойств.
- K: GetField("journal") в 5 тест-файлах (FlowSceneSetupSolverTests, MainWindowFlowWiringTests.Helpers, MainWindowPlayWiringTests, FlowSceneSetupClockTests, FlowTutorialEventsTests) - обязательна переадресация journal (1 свойство). capture-часть читается напрямую только 3 регрессиями (CaptureRun, PreGameNewcomerJournal, PreGamePlayback).
- L, N, P: читателей по имени строки нет. N - гейты-переадресации к полям других групп: отдельно выносить бессмысленно; при выносе остальных групп переписываются тела гейтов (43 вхождения в MainWindow.cs), либо гейты остаются в окне (+42 строки). O - объекты-сервисы, собранные конструктором (машина, действия, условия, входы): это архитектурная поверхность окна, держателем состояния не является; GetField("guards") в 11 тест-файлах при выносе потребует переходника.

## П.6, два числа

- Число 1 (вынос всех групп без читателей по имени строки; входят A, B, C, D, E, F, H, L, M, N, P = 236 строк из 399): в MainWindow.cs останется 163 строки кода. Останутся: члены групп G (12), I (45), K (9), O (10), конструктор (54), using/namespace/обвязка (~34). Оговорки: в конструктор добавятся строки создания держателей (+10-15, не считал); если у G/I/K/O оставить по 1-строчному переходнику на держатель и вынести их тоже, вычет 76 строк минус порядка 15-20 строк переходников, остаток около 100-110.
- Число 2 (вынос всех групп, кроме элементов и подвидов и конструктора; уезжают B, C, D, E, F, G, H, I, K, L, M, N, O, P = 244 строки): останется 155 строк кода (A 67 + конструктор 54 + обвязка ~34). Оговорка: если тела 42 гейтов N оставить в окне как переадресации, останется 197; норма владельца (не больше 200) выполняется в обоих вариантах. Отражения в тестах требуют переадресаций для G (1 свойство), I (около 6), K (1), O (1) - всего порядка 9 свойств; их строки уже учтены в остатке.

## Не подтверждено / ограничения

- Внешние читатели считались шаблоном window./host./MainWindow.: возможен недоучёт читателей с иным именем переменной окна; точечные проверки исключений не нашли, полного перебора имён приёмников не делалось.
- Категория (д): литералы вне GetField/GetProperty/SetField проверены вручную для групп A, F, G - все посторонние (режимы регрессии "media", шаги снимков "final", doc-комментарии, Set(preGame, "ritualMatch") в поле фичи). Для остальных групп литералов не нашлось вовсе, кроме I (см. выше).
- a_hits не разбиты по файлам частей окна и включают декларации самой группы.
