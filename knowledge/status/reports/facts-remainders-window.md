# Разведка ex10: остатки длинных файлов окна и снимков

Дата: 2026-12-25. Только чтение. Числа строк кода: node .pm/locfile.cjs. Ссылки по файлам: grep -c по tools/player_trial и tests (View.Tests, Core.Tests).

## 1. tools/player_trial/PreGameChrome.cs

792 строк кода (locfile), файл 1408 строк. Частия того же класса: PreGameChrome.Camera, .Card, .Header, .Login, .Menu, .Navigation, .Profiles, .Scene, .SceneCheck, .SceneParams, .SceneSetup, .Settings, .Styles, .Tutorial.

### Секции (номера строк файла)

| Строки | Члены (п=поле, св=свойство, м=метод, с=событие, к=константа, вт=вложенный тип) |
|---|---|
| 1-58 | шапка комментария T68-T109t4, док класса |
| 65-90 | root п, contentPanel п, band п, bandPanel св, bandFrame св, header п, statusHint п |
| 94-106, 214-217 | sceneCheckView п, sceneCheckFrame п, sceneCheckPoint п, sceneCheckRingTrack п, sceneCheckHintPx п, sceneCheckInfoPx п |
| 118-198 | DiagonalSteps п(массив), sceneSetupScreen п, sceneSetupView п, sceneSetupFrame п, sceneSetupTexts п, sceneSetupPointsLayer п, sceneSetupDots п, sceneSetupRingTrack п, sceneSetupRing п, SceneSetupTargetFractions п, sceneSetupPlacePanel п, sceneSetupPlaceTitle п, sceneSetupPlaceRemaining п, sceneSetupLowInstructions п, sceneSetupLowInstructionLines п |
| 207-210 | scene3dCanvas п, scene3dCaption п |
| 220-228 | sceneParamsEmptyPx п, sceneParamsEmptyText п, stubTitle п |
| 231-264 | backButton п, breadcrumbs п, profileButton п, headerRightPanel п, headerGearButton п, RecordSpeedSteps п(массив) |
| 273-276 | CurrentScreen св (public), editorName п |
| 279-346 | вход: loginDigit, loginDigitCaption, loginDuoSceneFrame, loginLeaderFrame, loginUserFrame, loginLeaderPanel, loginUserPanel, loginLeaderLabel, loginUserLabel, loginState, loginDuoLeft, loginDuoCenter, loginDuoRight, loginDuoPanel, duoLeftBar, duoRightBar, duoPlayButton, duoLeftSoloButton, duoRightSoloButton, duoLeftRow, duoRightRow, duoLeftExtra, duoRightExtra, duoConfirmButton, duoDeclineButton, loginDuoCreateMode (все п) |
| 352-377 | recordSpeedButtons п, shownViewCount п, contentRowLabel св, cardsRowElements св, remeasureName п, ProfilePalette п(массив), RecordCard вт |
| 387-429 | 12 событий: LibraryRequested, ProfileOpened, ProfileClosed, LoginAccepted, ProfileCreated, ProfileEdited, ProfileDeleted, DebugRequested, RecommendSectionShown, ScreenShown, DuoConfirmRequested, DuoDeclineRequested |
| 434-485 | обучение: tutorialMentorPanel, tutorialStageScale, tutorialCursorLayer, tutorialCursorRing, tutorialCursorLine, tutorialCaption, tutorialDotsPanel, tutorialStepsLeft (п), TutorialColumnGapFrac к, tutorialHoldText п, tutorialSoundButton п, tutorialSkipButton п |
| 488-520 | голос: voiceButton, voiceText, voiceLevelTrack, voiceLevelFill, voiceBox (п), VoiceToggled с |
| 524-536 | события: SceneCheckSkipped, SceneSetupRequested, TutorialSpeakerToggled |
| 539-554 | GestureRoot св, HeadAnswer св, HasHeadAnswer св, SceneCheckHoldHint к, SceneParamsEmptyHint к |
| 558-565 | FindBandButton м, StatusLineText св |
| 567-1141 | конструктор PreGameChrome(), один метод около 570 строк файла |
| 1142-1167 | свойства: Root, IsBandFrame, BandTitles, BandCount, PageIndicatorVisible, PageRingForwardElement, PageRingBackwardElement, ContentPanel |
| 1175-1408 | методы каркаса: UseBandFrame, ApplyBandFrameMetrics, SetBand, SetBandButtons, PlaceCardsRow, SetContentRow, PlaceContentRowItems, SetPageIndicator, RefreshBandFrame, FrameAreaSize, UpdateGridMetrics, ApplyTableFonts, SetStatusLine, ContentFieldTop |

### Читатели членов вне файла (grep -w; SELF = сам файл; числа = вхождения)

Шум: слова root, band, header, Root, bandFrame совпадают с посторонними идентификаторами, для них числа завышены; учтены только частия класса, MainWindow.*, хелперы раскладки и tests (View.Tests=VT, Core.Tests=CT).

| Член | Читатели вне файла (файл:число) |
|---|---|
| root | Card:2, Camera:1, Header:2, SceneParams:3, SceneSetup:4, Login:2, SceneCheck:1, Tutorial:1, MW.Input:2 (шум) |
| contentPanel | Card:5, Profiles:12, SceneSetup:4, Tutorial:4, SceneCheck:3, SceneParams:3, Scene:3, Settings:3, Camera:2, Styles:2, Menu:1, ScreenPanelsVisibility:4, VT LayoutFitsScreen:3 |
| band | SELF:26, Profiles:4 (сильный шум, слово band) |
| bandPanel | Camera:1 |
| bandFrame | Settings:1, Navigation:1 (шум) |
| header | Navigation:1, Header:1 (сильный шум) |
| statusHint | Card:2, Navigation:1, Settings:1, ScreenPanelsVisibility:4 |
| sceneCheck* (6 полей) | только SceneCheck:1-2 |
| DiagonalSteps | SceneParams:3, SceneSetup:1, VT SceneParamsBandItemsTests:5, VT SceneParamStepMathTests:5 |
| sceneSetup* (остальные 13) | SceneSetup:1-5; sceneSetupScreen также Navigation:1, MW.Input:3, ScreenPanelsVisibility:4; SceneSetupTargetFractions также SceneSetupPointSelection:1 |
| scene3dCanvas/Caption | Scene:2+2 |
| sceneParamsEmptyPx/Text | SceneParams:1+2 |
| stubTitle | Navigation:1 |
| backButton | Navigation:3, Header:4 (HeaderPlateOffsets/NoButtonPlacement - хелперы, возможен шум) |
| breadcrumbs | Navigation:2, Header:2 |
| profileButton | Header:5 |
| headerRightPanel / headerGearButton | Header:1 / Header:4 |
| RecordSpeedSteps | Card:4 |
| CurrentScreen | Navigation:17, Login:11, Card:11, MW.Input:13, Profiles:7, Styles:3, SceneSetup:3, Scene:2, Settings:2, SceneCheck:2, Camera:1, Header:1, Tutorial:1, MW.cs:2, MW.Journal:1 + 21 файл тестов |
| editorName | Profiles:2 |
| login*/duo* (25 полей входа) | Login:1-5 каждый; loginDuoCreateMode также Profiles:2 |
| recordSpeedButtons | Card:3 |
| shownViewCount | Card:3, Camera:3 |
| contentRowLabel | Profiles:8, Card:3, Camera:1, Styles:1, Tutorial:1 |
| cardsRowElements | Card:2, Tutorial:1, Profiles:1 |
| remeasureName | Login:1, Navigation:1 |
| ProfilePalette | Profiles:7 |
| RecordCard (вт) | Styles:4, MW.Card:1 |
| события LibraryRequested/ProfileClosed/ScreenShown | поднимают Navigation, Login, Profiles, Card; подписка MW.Flow.Record:1, MW.Flow.Profiles:1-2, MW.Flow.Login:2 |
| LoginAccepted | MW.Flow.Login:3, VT LoginDuoAnswerTests:3, VT MWFlowWiringTests.VoiceYes:2 |
| ProfileCreated/Edited/Deleted | MW.Flow.Profiles:1, поднимает Profiles:1-2 |
| DuoConfirmRequested/DuoDeclineRequested | MW.Flow.Login:3, поднимает Login:1 |
| DebugRequested / VoiceToggled | MW.cs:1 |
| RecommendSectionShown | MW.Flow.Profiles:1, Profiles:1 |
| tutorial* (12) | Tutorial:1-4; tutorialMentorPanel также Navigation:1 и ScreenPanelsVisibility:4; tutorialSoundButton также Navigation:1; TutorialColumnGapFrac - VT TutorialColumnPlacerTests:1 |
| voiceButton/Text/Fill | Header:4/1/1; voiceBox Navigation:1 |
| SceneCheckSkipped | MW.Flow.Scene:2, SceneCheck:3, VT FlowSceneButtonsTests:3, VT FlowPreGameActionsTests.Scene:2, CT PlayerFlowPreGameSceneCheckStepRows:6 |
| SceneSetupRequested | MW.Flow.Scene:3, SceneCheck:2, SceneParams:2, Menu:1, CT PlayerFlowPreGameScene*Tests:2-7, VT:5 файлов |
| TutorialSpeakerToggled | MW.Flow.Misc:1 |
| GestureRoot | MW.Input:2, Shots/GameShots:1, VT 13 файлов (GestureTargetsTree:3) |
| HeadAnswer | Login:11, SceneSetup:3, SceneCheck:2, SceneParams:2, Navigation:2, MW.Input:2, MW.Flow.Scene:2, VT 9 файлов (GestureHeadTests.HeadAnswer:10, LoginDuoAnswerTests:9) |
| HasHeadAnswer | MW.Input:2, VT GestureHeadTests.HeadAnswer:12, VT MWFlowWiringTests.VoiceYes:2 |
| SceneCheckHoldHint / SceneParamsEmptyHint | SceneCheck:1 / Navigation:1 + SceneParams:1 |
| StatusLineText | только VT (LayoutBandSceneTests.SceneSetup*:2+3, SettingsSwitchesScreenTests.Hints:6) |
| Root (св) | MW.cs:3, MW.Input:1 (шум), VT LayoutBandFixTests.MainMenu:13 и др. |

Поля и события, которые читает больше одного файла: contentPanel, statusHint, DiagonalSteps, sceneSetupScreen, SceneSetupTargetFractions, stubTitle, backButton, breadcrumbs, CurrentScreen, loginDuoCreateMode, shownViewCount, contentRowLabel, cardsRowElements, remeasureName, ProfilePalette, RecordCard, большинство событий, tutorialMentorPanel, tutorialSoundButton, voiceButton, voiceText, voiceLevelFill, voiceBox, SceneCheckSkipped, SceneSetupRequested, TutorialSpeakerToggled, GestureRoot, HeadAnswer, Ha
HasHeadAnswer, SceneCheckHoldHint, SceneParamsEmptyHint, Root.

### Блок перенесённых полей T111f8pg

В PreGameChrome.cs метки T111f8pg нет (grep 0). Метка лежит в 13 частиях: Header.cs:163, Scene.cs:104, SceneCheck.cs:205, Camera.cs:191, Navigation.cs:345, Card.cs:328, Login.cs:894, Profiles.cs:744, SceneSetup.cs:370, SceneParams.cs:375, Styles.cs:279, Settings.cs:291, Tutorial.cs:216 (в PreGameChrome.Menu.cs метки нет). Таблица читателей выше покрывает поля остатка PreGameChrome.cs.

### Предложение разреза (по 100-200 строк кода)

Поля уходят в существующие частия того же класса; private внутри partial виден всем частиям, доступ не меняется.

1. PreGameChrome.cs (каркас, около 180 строк кода): строки 65-90, 558-565, 1142-1408. Зависимости групп: SetStatusLine, SetBand/SetBandButtons, CurrentScreen, stubTitle.
2. SceneCheck.cs += 94-106, 214-217, SceneCheckSkipped, SceneCheckHoldHint (около 60).
3. SceneSetup.cs += 118-198 и SceneSetupTargetFractions (около 80); SceneParams.cs += sceneSetupScreen, DiagonalSteps, sceneParamsEmptyPx/Text, SceneParamsEmptyHint, SceneSetupRequested (около 40); Scene.cs += 207-210.
4. Header.cs += 231-264, 488-520 (около 90); RecordSpeedSteps читает Card (4), решение за ведущим.
5. Login.cs += 279-346 (около 70).
6. Card.cs += 352-377 и RecordCard (около 40).
7. Profiles.cs += editorName, ProfilePalette.
8. Tutorial.cs += 434-485, TutorialSpeakerToggled (около 60).
9. Navigation.cs += CurrentScreen, события 387-429 (около 50).

Мешает: конструктор 567-1141 один метод на все экраны, первый шаг его разбить на BuildXxx по экранам в те же частия; общие поля каркаса root/contentPanel/statusHint/CurrentScreen читают почти все группы; события поднимают Login/Profiles/Card, подписка в MainWindow.Flow.*.

## 2. tools/player_trial/MainWindow.Startup.cs

754 строк кода, файл 1026 строк.

| Строки | Члены |
|---|---|
| 1-37 | шапка: назначение файла, механический перенос T111f5a1 |
| 39-753 | ApplyStartup м, один метод около 715 строк файла (аргументы, демо-хранилища, состояния снимков, старт ритуала и pregame) |
| 755-767 | OnTick м (internal: Regression/PreGameLoginRegression) |
| 769-855 | TickCore м |
| 857-879 | LoadCamRoot м |
| 881-891 | SceneDt м |
| 893-912 | RestartDiag м |
| 914-951 | ClockSeconds м (internal: Regression/MusicPlaybackRegression) |
| 953-988 | GuardRestartClock м |
| 990-1026 | блок T111f8mw (перенесённые поля): opts п, restartClockStartUtc св, preGame п, lastRitualState п, ritualDemo п, ritualFrozen п, ritualDemoStand п, RitualDemoLimitSec св, duo п, duoLoginDemo п, scene п, gesturesFrozen п, sceneLastTickUtc п, profiles св, catalog п, history св, tick п, lastVideoSeconds п |

Читатели вне файла (grep -w): OnTick - MW.cs:1, VT SessionJournalTests.Error:2; ClockSeconds - MW.cs:3, MW.Capture:1, MW.Media:1, MW.Card:1, MW.Play:1 + тесты; opts - MW.Advisor:2 и ещё 10+ файлов MW.* и тестов; preGame - MW.cs:9, MW.Flow.Login:9, MW.Duo:4 и др. MW.*; profiles - MW.Duo:4, MW.Profiles:1 и др.; catalog - MW.Card:1, MW.Media:1, MW.Views:1; LoadCamRoot - MW.Card:1 (другие вхождения с тем же именем в Features - шум, однозначно не подтвердил); history - шум (слово history), св в строке 1022 ведёт historyFeature.history; SceneDt - вне файла не подтвердил.

### Предложение разреза

1. MainWindow.Startup.cs (старт, около 380 строк кода): ApplyStartup, разбитый на шаги ApplyShotStateXxx / ApplyDemoStore / ApplyPreGameStart внутри того же файла или MW.Startup.Start.cs.
2. MainWindow.Clock.cs (около 150 строк кода): OnTick, TickCore, SceneDt, ClockSeconds, GuardRestartClock, LoadCamRoot, restartClockStartUtc, sceneLastTickUtc. Зависимости: ClockSeconds зовут MW.Capture/MW.Media/MW.Card/MW.Play; LoadCamRoot зовёт MW.Card (шум, не подтвердил однозначно).
3. Поля блока 990-1026: preGame, opts, profiles, catalog, history, stage-смежные остаются в файле полей или уходят по месту использования (preGame - в MW.cs рядом с game).

Мешает: ApplyStartup один метод на все стартовые состояния; поля internal из-за Regression.

## 3. tools/player_trial/MainWindow.Input.cs

702 строк кода, файл 1029 строк.

| Строки | Члены |
|---|---|
| 1-40 | шапка: ввод, жесты, голос, мосты Legacy и RegisterFlowActions, SetUiMode, CancelRow |
| 42-173 | UpdateGestures м (internal: Regression/PreGameSceneDemos) |
| 175-223 | UpdateEdgePager м |
| 225-278 | UpdatePauseEdgePager м |
| 280-322 | CollectPauseGestureTargets м (internal: Regression/UiStartRegression, UiGameScreensRegression) |
| 324-375 | NearestPoseForGestures м |
| 377-390 | GestureDuoSlotViews м |
| 392-397, 399-433 | CollectGestureTargets м x2 (internal) |
| 435-454 | AnswerHead м |
| 456-471 | OnGestureShake м (internal: Regression/CatalogBrowseRegression) |
| 473-490 | ReadFlowState м |
| 492-603 | RegisterFlowActions м (около 110 строк файла) |
| 605-622 | RegisterFlowGuards м |
| 624-638 | CancelRow м |
| 640-653 | ResumeRow м |
| 655-674 | OnGestureActivated м |
| 676-701 | UpdateVoice м |
| 703-710 | OnVoiceStatusChanged м |
| 712-725 | ToggleVoice м |
| 727-740 | OnVoiceCommand м (internal: Regression/PreGameVoiceRegression) |
| 742-822 | LegacyVoiceCommand м (около 80 строк файла) |
| 824-859 | StepSpeedVoice м |
| 861-907 | GestureScreenPlane м (internal: Regression/PreGameSceneRegression) |
| 909-983 | SetUiMode м |
| 984-1029 | блок T111f8mw (перенесённые поля): status, game, duoSlotChoosing, duoSlotCreating, gestureMenuSec, gestures, edgePager, _pauseCameraList, gestureOverlay, GestureSceneMissingText, gesturePlaneFromScene, gestureDemoPose, gestureScreen, gestureFitsNote, tutorialOn, tutorialStep, voice, stage, shell, speedFactor, gestureInput |

Читатели вне файла: UpdateGestures - MW.Startup:1; CollectPauseGestureTargets - VT NoButtonTests.NoButtonPlay:1; CollectGestureTargets - 4+ файлов VT (GestureTargetsHaveCommands:1, LayoutBand*.Helpers:1...); OnVoiceCommand - VT MWFlowWiringTests.VoiceYes:2; GestureScreenPlane - MW.SceneCheck:1, MW.Solver:2, VT SceneCheckFeatureTests.Helpers:1; SetUiMode - MW.cs:4, MW.Duo:1, MW.Startup:2, GameShots:1, 5+ файлов VT; поля: status - MW.cs:2, MW.Card:1, PGC.Header:3; game - MW.cs:27, MW.Duo:7, MW.Startup:14 и др.; gestures - MW.cs:9, MW.Journal:2 и др.; edgePager - MW.cs:1, MW.Settings:1, VT SettingsFeatureTests:5; gestureOverlay - MW.cs:1; voice - MW.cs:4, MW.Startup:3, PGC.cs:2, PGC.Header:1; stage - MW.cs:14, MW.Play:2, MW.Login:3 и др.; shell - MW.cs:7, MW.Solver:4, MW.Startup:7 и др.; speedFactor - MW.cs:4, MW.Media:1, MW.Card:1, MW.Advisor:1; gestureInput - MW.cs:2, VT MWFlowWiringTests.BackButton:1; gestureDemoPose - MW.cs:1, MW.SceneCheck:1, MW.SceneSetup:1, VT SceneSetupDriverTests:3; gestureScreen, gestureFitsNote - только свой файл.

### Предложение разреза

1. MainWindow.Input.GestureTargets.cs (около 190 строк кода): UpdateGestures, CollectPauseGestureTargets, CollectGestureTargets x2, NearestPoseForGestures, GestureDuoSlotViews, GestureScreenPlane, OnGestureShake, AnswerHead. Зависимости: gestures, gestureOverlay, gestureDemoPose, gestureScreen, game, stage, shell, preGame.
2. MainWindow.Input.EdgePager.cs (около 90 строк кода): UpdateEdgePager, UpdatePauseEdgePager, edgePager, _pauseCameraList. Зависимости: preGame.TurnPage, game.SetPausePageIndicator, gestureInput.TurnPage.
3. MainWindow.Input.FlowActions.cs (около 180 строк кода): ReadFlowState, RegisterFlowActions, RegisterFlowGuards, CancelRow, ResumeRow, OnGestureActivated.
4. MainWindow.Input.Voice.cs (около 165 строк кода): UpdateVoice, OnVoiceStatusChanged, ToggleVoice, OnVoiceCommand, LegacyVoiceCommand, StepSpeedVoice, voice. Зависимости: PGC.Header (voiceButton), MW.Settings.
5. MainWindow.Input.cs (остаток, около 90 строк кода): SetUiMode + блок полей 984-1029.

Мешает: все группы читают общие поля блока 984-1029 (gestures, game, stage, shell, voice, gestureInput); поля internal из-за Regression; RegisterFlowActions и LegacyVoiceCommand крупные методы со свитчами по командам.


## 4. tools/player_trial/MainWindow.Duo.cs

428 строк кода, файл 599 строк.

| Строки | Члены |
|---|---|
| 39-54 | тонкие обёртки-делегаты к login: duoRitualMeasures св, ApplyDuoAnswer, StepDuoHead, CollectBodySpots, EnterSolo, AcceptDuoSlot, OpenDuoSlotProfiles, OpenDuoSlotNewProfile, SetPlayersCount, StartDuoDemo, SetDuoDemoRightBody, DuoDemoProfiles, EnterAs, AttemptBodySpots (все м/св) |
| 59-71 | PlayerBySide м |
| 73-80 | DuoAttemptOn м |
| 82-90 | DemoFrameOnFloor м |
| 92-109 | FindPlayerByBody м |
| 111-121 | OtherPlayer м |
| 123-170 | StartDuoAttempt м |
| 172-248 | UpdateLiveDuo м (около 76 строк файла) |
| 250-335 | UpdateDuoLayout м (около 85 строк файла) |
| 337-366 | UpdateZones м |
| 368-432 | UpdateZoneSide м |
| 434-468 | DemoDuoMatch м |
| 470-524 | EnterDuo м |
| 526-542 | DuoHeaderText м |
| 544-565 | FillDemoPlayer м |
| 567-597 | блок полей T111f8mw (маркер на соседней строке 566 не найден, блок с 567): videoPanel п (internal), ghost п (internal), ghostPanel п (internal), secondViewPanel п (internal), playersCount п, duoPlayers п, attemptSlots п, duoSlotProfiles св, duoCenter п, views п, track п, ghostLen св |

Читатели вне файла (grep -w): videoPanel - MW.cs:5, GameShots:4, MW.Play:1, MW.Media:1, MW.Input:1; secondViewPanel - MW.cs:3, MW.Media:1, MW.Views:1; playersCount - MW.Login:1, PGC.Login:2, VT LoginFeatureTests.Helpers:2; duoPlayers - MW.Card:3, MW.Play:4, MW.Media:1; attemptSlots - MW.cs:1, MW.Input:3; duoCenter - MW.cs:2, MW.Views:1; duoSlotProfiles - MW.Capture:2, MW.Login:1, MW.Journal:1, VT ProfilesFeatureTests.CreateProfile:3; ghostLen - MW.Card:1; StartDuoAttempt - MW.Play:1, VT (RestartOwnerStub, RestartMediaTests, StubAttemptHost...); EnterDuo - MW.Flow.Login:3, MW.Login:1, VT 2 файла; UpdateLiveDuo - MW.Input:2, MW.Play:1, VT (AttemptFeatureTests.Helpers, StubAttemptHost); UpdateDuoLayout - MW.Startup:1; UpdateZones - MW.Startup:1; DuoHeaderText - MW.Login:1, VT LoginFeatureTests.Helpers:1; PlayerBySide - только свой файл; обёртки 39-54 зовут login.* (LoginFeature).

### Предложение разреза

1. MainWindow.Duo.Slots.cs (около 110 строк кода): обёртки 39-54, EnterDuo, DuoHeaderText, FillDemoPlayer, DemoDuoMatch. Зависимости: login (LoginFeature), Profiles.duoSlotProfiles.
2. MainWindow.Duo.Attempt.cs (около 160 строк кода): PlayerBySide, DuoAttemptOn, FindPlayerByBody, OtherPlayer, StartDuoAttempt, UpdateLiveDuo. Зависимости: duoPlayers, attemptSlots, track, game.
3. MainWindow.Duo.Layout.cs (около 150 строк кода): UpdateDuoLayout, UpdateZones, UpdateZoneSide, DemoFrameOnFloor. Зависимости: videoPanel, ghostPanel, secondViewPanel, duoCenter, views, ghost.
4. Поля 567-597 остаются в MainWindow.Duo.cs (около 30 строк) или уходят с своими группами.

Мешает: поля internal (videoPanel, ghost, ghostPanel, secondViewPanel) читают MainWindow, GameShots и Regression; UpdateZones/UpdateZoneSide делят локальное состояние зон (не проверял подробно, помечено).

## 5. tools/player_trial/MainWindow.Capture.cs

420 строк кода, файл 552 строки.

| Строки | Члены |
|---|---|
| 39-54 | OnModeChanged м |
| 56-59 | NearestUserId м (делегат в CapturePeople) |
| 61-77 | playerPicker п, playerPickerFeed п, returningToStart п |
| 79-133 | UpdatePlayerPicker м |
| 135-139 | CollectPeople м (internal static) |
| 141-148 | ApplyKnownBuilds м |
| 150-152 | KnownBuilds м (internal static) |
| 154-155 | IndexOfTracker м |
| 157-171 | OnTrackerChanged м |
| 173-196 | OnSensorButton м |
| 198-219 | ToggleRecord м |
| 221-244 | StopRecorder м |
| 246-277 | WatchTrialSession м |
| 279-319 | RestartTrialSessionAsync м |
| 321-340 | TrackReplayFrame м |
| 342-355 | ReplaySec м (internal: Regression/CaptureRunRegression) |
| 357-373 | UpdateReplayDebug м |
| 375-450 | StartAsync м (около 76 строк файла) |
| 452-490 | StopAsync м |
| 492-525 | StopNow м |
| 527-552 | блок T111f8mw (маркер на строке 527): sensorButton п, recorder п, session п, busy п, wantRunning п, TrialDeadFps к, TrialDeadSeconds к, TrialStartupGraceSec к, TrialRestartLimit к, trialDeadSince п, trialRestarts п, trialRestarting п, trialRestartLimitHit п, SelectedKey св, replayClockSync п, replayFirstUs п, replayLastUs п, lastReplayDebugTicks п |

Читатели вне файла: CollectPeople - VT CapturePeopleTests:3, VT PlayerPickerWiringTests:4; KnownBuilds - VT PlayerPickerWiringTests:5, VT PlayerKnownBuildsTests:1; ReplaySec - MW.Solver:1; playerPicker - MW.Login:1, MW.Play:1, MW.Journal:4; sensorButton - MW.cs:2; ToggleRecord - MW.cs:1; WatchTrialSession - MW.Startup:1; duoSlotProfiles (свойство другого частия) - MW.Capture:2; TrackReplayFrame - только свой файл; replayFirstUs - только свой файл.

### Предложение разреза

1. MainWindow.Capture.Picker.cs (около 130 строк кода): playerPicker, playerPickerFeed, returningToStart, UpdatePlayerPicker, CollectPeople, ApplyKnownBuilds, KnownBuilds, NearestUserId, IndexOfTracker. Зависимости: duoSlotProfiles (поле MW.Duo), профили.
2. MainWindow.Capture.Replay.cs (около 110 строк кода): TrackReplayFrame, ReplaySec, UpdateReplayDebug, replayClockSync, replayFirstUs, replayLastUs, lastReplayDebugTicks. Зависимость: MW.Solver.ReplaySec.
3. MainWindow.Capture.Session.cs (около 160 строк кода): OnModeChanged, OnTrackerChanged, OnSensorButton, ToggleRecord, StopRecorder, WatchTrialSession, RestartTrialSessionAsync, StartAsync, StopAsync, StopNow, sensorButton, recorder, session, busy, wantRunning, Trial*-константы и поля.

Мешает: session/recorder читают и запись, и воспроизведение; StartAsync и StopAsync длинные методы с ветками трекеров; session - слово-шум при поиске.


## 6. tools/player_trial/MainWindow.Solver.cs

209 строк кода, файл 285 строк.

| Строки | Члены |
|---|---|
| 40-42 | sceneSetupLastDeviationM п |
| 44-47 | CoverageOk м (делегат trialParams) |
| 49-59 | PoseScore01 м (делегат trialParams) |
| 61-174 | SolveSceneSetup м (около 113 строк файла) |
| 176-191 | SnapshotCapturePlane м |
| 193-267 | TrackCaptureGestures м |
| 269-285 | блок T111f8mw (маркер на строке 269): sceneSetupAims п (internal), sceneSetupPassAims п (internal), sceneSetupRound п, sceneSetupActing п, preGameFlow п (internal), captureEvents п (internal), captureCursorLastSec п, capturePlane п, captureWidth п, captureHeight п |

Читатели вне файла: SolveSceneSetup - MW.SceneSetup:1, MW.Flow.Scene? (не подтвердил), VT LayoutBandSceneTests.SceneSetupAccuracyPoints:1, VT SceneSetupPointsStepTests:1+; SnapshotCapturePlane - MW.cs:1, MW.Startup:1; TrackCaptureGestures - MW.Capture:1; sceneSetupAims - MW.SceneSetup:1; sceneSetupPassAims - MW.SceneSetup:1; preGameFlow - MW.cs:1, MW.SceneSetup:1, MW.Tutorial:1, MW.SceneCheck:1, MW.Login:1; captureEvents - только свой файл (4); CoverageOk - MW.Duo:1, MW.Play:1, Attempt/IAttemptHost:1, Attempt/StartGate (шум имени); PoseScore01 - MW.Play:1, Attempt/IAttemptHost:1, Features/AttemptFeature:2; capturePlane - только свой файл.

### Предложение разреза

209 строк кода - в лимите 100-200, резать необязательно. При желании: MainWindow.Solver.SceneSetup.cs (SolveSceneSetup, SnapshotCapturePlane, поля sceneSetup*, около 140 строк кода) и MainWindow.Solver.Capture.cs (TrackCaptureGestures, CoverageOk, PoseScore01, capture*, около 70). Мешает: SolveSceneSetup один большой метод; поля internal из-за Regression.

## 7. tools/player_trial/Shots/GameShots.cs

416 строк кода, файл 555 строк. Частия класса MainWindow (снимки экранов для отчётов).

| Строки | Члены |
|---|---|
| 34-40 | объявление частия MainWindow |
| 42-63 | ApplyGestureShot м |
| 65-84 | ApplyTutorialShot м |
| 86-103 | ShotIfRequested м |
| 105-247 | ApplyGameStateForShot м (около 140 строк файла) |
| 249-468 | RunTourAsync м (около 220 строк файла, тур снимков) |
| 470-497 | SeekTourMomentAsync м |
| 499-555 | TourZoomStepAsync м |

Читатели вне файла: ApplyGestureShot - MW.Startup:2; ApplyTutorialShot - MW.Startup:1, PGC.Tutorial:1; ShotIfRequested - MW.Startup:3; ApplyGameStateForShot - MW.Startup:1; RunTourAsync - MW.Startup:1; SeekTourMomentAsync и TourZoomStepAsync - только свой файл.

### Предложение разреза

1. Shots/GameShots.Apply.cs (около 180 строк кода): ApplyGestureShot, ApplyTutorialShot, ShotIfRequested, ApplyGameStateForShot. Зависимости: ApplyStartup (состояния --shot в MW.Startup), CurrentScreen, game.
2. Shots/GameShots.Tour.cs (около 240 строк кода): RunTourAsync, SeekTourMomentAsync, TourZoomStepAsync. RunTourAsync длинный, разбить на шаг тура (SetupTourStates) при переносе.

Мешает: ApplyGameStateForShot и RunTourAsync большие методы со свитчами по именам состояний снимков; список состояний общий с Program.cs Options.PreGameShotStates (упомянуто в шапке Startup).


## 8. tools/player_trial/GameChrome.cs

356 строк кода, файл 738 строк. Частия: GameChrome.Attempt, .Media, .NoButton, .RecordCard, .Views (5 подвидов).

| Строки | Члены |
|---|---|
| 32-36 | SpeedSteps св static (тексты скоростей) |
| 40 | CountdownFillColor к |
| 44-127 | поля подвидов: topBand, bottomBand, progressTrack, zoomControl, _countdown, _finalCard, finalCard, finalBand, pauseMenu, startGate, pausePill, countdown, previewPill, stopPose, _finalShown, _zoneScores, _zoneHints, _pausePaused, _voicePill, _voicePillText, _windowWidth, _windowHeight, screens (PauseCameraScreens), _pauseMenuRequested |
| 129-208 | свойства: Top, Bottom, Overlay, PauseCameraRoot, PauseViewsRoot, PauseCameraOpen, PauseViewsOpen, PauseCameraCornerButton, PausePageIndicatorVisible, PausePageRingForwardElement, PausePageRingBackwardElement? (строки 160-171), PauseMenuRoot, FinalBandRoot, FinalShown, CameraButtonElement, PrepareTextElement, StopPoseHoldVisible, StopPoseHoldSeconds, StopPoseHoldRoot, CameraTextElement, TrackTextElement |
| 210-212 | события: DebugClick, PauseScreensCloseClick/PauseViewsCloseClick, SpeedSelected/ZoomSelected |
| 214-280 | конструктор GameChrome() (около 66 строк файла) |
| 282-359 | MakeZoneHint м, BuildOverlay м (сборка наложений, около 65 строк) |
| 361-452 | сеттеры шапки: SetTrack, SetCamera, SetTime, SetScore, SetZoneScore, ZoneScoreLine, ZoneScoreElement, SetDuoScreen, SetPreview, ScorePlateElement, SetZoneLost, ZoneHintElement, SetPlaying, SetSpeed, SetZoom, SetPaused |
| 454-527 | пауза: UpdatePausePill, SetPauseMenu, UpdateBottomVisibility, SetPauseMenuHint, ShowPrepare, ShowStartGate, SetStartGateHint, SetStartGateProgress, StartGate* свойства |
| 529-551 | PreviewRoot, PreviewStopButtonElement |
| 553-571 | SetWindowSize м, ShowVoicePhrase м (плашка голосовой фразы) |
| 573-617 | StopPoseSecondsLeft м static, SetStopPoseHold м, ShowCountdown м, ShowFinal м, SetFinalBandVisible м |
| 627-662 | DuoFinalColumn вт, DuoColumnName, DuoColumnBig, ShowFinalDuo |
| 664-725 | экраны паузы: SetPauseCameraScreens, OpenPauseCamera, ClosePauseCameraScreens, ClosePauseViewsToCamera, PauseCameraPagesCount, PauseCameraPage, SetPausePageIndicator, OpenPauseViews, OpenPauseSecondRow, OpenPauseMainRow |
| 725-738 | HideAllOverlays м |

Читатели вне файла: finalCard - GameChrome.Attempt:2, MW.cs:4, MW.Play:1, VT PausePillViewTests:2; pauseMenu - VT GameChromeCommandsTests:11, VT FlowCoordinatorReasonTests:2 и др.; startGate - MW.Play:1, MW.Startup:1, VT PausePillViewTests:2; stopPose - CT PlayTableTests.PauseResume:5; screens - VT PauseCameraScreensTests:35, VT FlowCoordinatorPauseScreensFamilyTests:1; ShowVoicePhrase - MW.Input:1; SetStopPoseHold - VT AttemptFeatureTests:3 файла; ShowFinal - GameChrome.Attempt:1, VT AttemptFeatureTests:2 файла; ShowFinalDuo - VT AttemptFinalModeTests:3, VT StubAttemptView:2; SetPauseCameraScreens - Features/PauseScreensOps:2, Attempt/IAttemptView:1, VT AttemptPauseScreensTests:2 и др.; SetPausePageIndicator - MW.Input:3, VT LayoutBandFixTests.PauseCameraScreen:1; HideAllOverlays - MW.Input:1, Features/IRecordCardGameView:1, Features/MediaView:1, Features/PreviewFlow:1; UpdateBottomVisibility - MW.Input:1, Regression/UiRegression:1, BottomBand:5 (внутренний), VT BottomBandTests:6; SpeedSteps - MW.Input:2, PGC.cs:1, VT BottomBandTests:3 и др.

### Предложение разреза

1. GameChrome.Bands.cs (около 120 строк кода): поля topBand/bottomBand/progressTrack/zoomControl, свойства Top/Bottom/Overlay, сеттеры шапки 361-452. Зависимости: подвиды TopBand/BottomBand, MW.Input (SetPausePageIndicator? нет, это пауза).
2. GameChrome.Overlays.cs (около 130 строк кода): _countdown, _finalCard, countdown, finalCard, finalBand, stopPose, ShowCountdown, ShowFinal, ShowFinalDuo, DuoFinalColumn, SetStopPoseHold, ShowVoicePhrase, MakeZoneHint, BuildOverlay, _zoneScores/_zoneHints, SetZoneScore/SetZoneLost/ZoneScoreLine. Зависимости: подвиды FinalCard/FinalBand/CountdownView/StopPoseHoldView, MW.Card.
3. GameChrome.Pause.cs (около 120 строк кода): pauseMenu, pausePill, previewPill, startGate, screens, _pauseMenuRequested, UpdatePausePill, SetPauseMenu, ShowPrepare, ShowStartGate, SetStartGateHint, SetStartGateProgress, StartGate*/Preview* свойства, блок 664-725 (экраны паузы), SetPausePageIndicator, HideAllOverlays. Зависимости: PauseMenuBand/StartGate/PreviewPillView/PauseCameraScreens, MW.Input зовёт SetPausePageIndicator и HideAllOverlays.
4. Поля общего каркаса (_windowWidth/_windowHeight, SetWindowSize) остаются в GameChrome.cs вместе с конструктором (около 90 строк кода).

Мешает: конструктор строит все подвиды сразу; свойства-делегаты (PauseCameraRoot => screens.*) разнесены по двум группам; _finalShown/_pausePaused читают подвиды Attempt/Media (не проверено счётчиком, помечено).

## 9. tools/player_trial/Features/SceneSetupFeature.cs

307 строк кода, файл 510 строк. Один класс SceneSetupFeature : ISceneSetupActions, ISceneSetupDriverHost. Помощники уже вынесены: SceneSetupPlaceStep, SceneSetupPointsStep, SceneSetupRoundSteps, SceneSetupRoundState (в Features/).

| Строки | Члены |
|---|---|
| 34-53 | host, preGame, journal, sceneSetupAccept, sceneCheck, flow (п), sceneSetupTracker п, roundState, placeStep, pointsStep, roundSteps (п-помощники) |
| 58-62 | константы Solved* (Retry, Place, Saved, SecondRound, AccuracyLow) |
| 64-97 | конструктор (около 33 строк файла) |
| 99-137 | переадресация на host: stage, session, gesturesFrozen, scene, shell, gestureDemoPose, SayDebug, NearestPoseForGestures, sceneSetupActive...sceneSetupClock (около 30 свойств-переадресаций), SceneSetupTargets, SetupPlaceSettleSec, SetupMaxRounds, AccuracyLowNodDelaySec, SceneSetupDoneSec, SceneSetupPauseSec, SceneSetupHint* |
| 144-173 | StartSceneSetup м |
| 175-181 | OpenScene3d м |
| 183-200 | GoSceneSetupNext м |
| 202-205 | StepOfCurrentSceneDiagonal м |
| 207-219 | GoSceneSetupReady м |
| 221-239 | BeginSceneSetupPoints м |
| 241-259 | делегаты к placeStep/pointsStep: BeginSceneSetupPlace, StepSceneSetupPlace, UpdateSceneSetupPlaceHint, UpdateSceneSetupUi |
| 260-272 | RestartSceneSetupShow м |
| 274-316 | тексты и правила: SceneSetupPassLine, SceneSetupPlaceName, SceneSetupPlaceTitle, SceneSetupZoneReturnText, SceneSetupPlayerOffset, SceneSetupZoneEnter, SceneSetupZoneAccept, SceneSetupPlaceRemainingM/Text (делегаты к SceneSetupTexts/SceneSetupZoneRule) |
| 318-320 | SceneSetupAccuracyLowNodAllowed м (roundState) |
| 322-352 | RestartSceneSetup м |
| 354-356 | ShowSceneSetupDone м (roundSteps) |
| 358-410 | StepSceneSetup м (около 52 строк файла) |
| 412-456 | делегаты к roundSteps/pointsStep: SceneSetupPauseOver, BeginNextSceneSetupPlace, ShowSceneSetupSolved, StartRoundPause, BeginSceneSetupAccuracyLow, StepSceneSetupPoints |
| 459-483 | FinishSceneSetup м, AbandonSceneSetup м |
| 484-510 | UpdateScene3d м |

Читатели вне файла: StartSceneSetup - MW.Flow.Scene:4, MW.Startup:4, MW.SceneSetup:1, VT (FlowPreGameActions*, SceneSetupFeatureTests); OpenScene3d - MW.Flow.Scene:3, MW.SceneSetup:1; GoSceneSetupNext - MW.Flow.Scene:3, MW.Startup:4, MW.SceneSetup:1; GoSceneSetupReady - MW.Flow.Scene:3, MW.Startup:4; BeginSceneSetupPoints - MW.Flow.Scene:3; RestartSceneSetupShow - MW.Flow.Scene:3; RestartSceneSetup - MW.Flow.Scene:3, MW.SceneSetup:1, Features/SceneSetupRoundSteps? (шум имени); KeepSceneSetupAsIs - MW.Flow.Scene:3, MW.SceneSetup:1; ShowSceneSetupDone - MW.SceneSetup:1, MW.Startup:1; StepSceneSetup - MW.SceneSetup:1, MW.Startup:2, Regression/PreGameSceneSetup*:1; FinishSceneSetup - MW.Flow.Scene:1, MW.SceneSetup:1, VT SceneSetupFeatureTests.Finish:1; AbandonSceneSetup - Features/HistoryFeature:1, SceneSetup/ISceneSetupActions:1, VT HistoryFeatureTests:1; UpdateScene3d - MW.Startup:1, MW.SceneSetup:1, VT SceneSetupFeatureTests.Start:1; sceneSetupAccept - MW.cs:2, MW.Settings:1, MW.SceneSetu
OpenScene3d - MW.Flow.Scene:3, MW.SceneSetup:1; GoSceneSetupNext - MW.Flow.Scene:3, MW.Startup:4, MW.SceneSetup:1; GoSceneSetupReady - MW.Flow.Scene:3, MW.Startup:4; BeginSceneSetupPoints - MW.Flow.Scene:3; RestartSceneSetupShow - MW.Flow.Scene:3; RestartSceneSetup - MW.Flow.Scene:3, MW.SceneSetup:1; KeepSceneSetupAsIs - MW.Flow.Scene:3, MW.SceneSetup:1; ShowSceneSetupDone - MW.SceneSetup:1, MW.Startup:1; StepSceneSetup - MW.SceneSetup:1, MW.Startup:2, Regression/PreGameSceneSetup*:1; FinishSceneSetup - MW.Flow.Scene:1, MW.SceneSetup:1, VT SceneSetupFeatureTests.Finish:1; AbandonSceneSetup - Features/HistoryFeature:1, SceneSetup/ISceneSetupActions:1; UpdateScene3d - MW.Startup:1, MW.SceneSetup:1; sceneSetupAccept - MW.cs:2, MW.Settings:1, MW.SceneSetup:1 (10 в Features); placeStep - Features/SceneSetupRoundSteps:5, VT SceneSetupRoundStepsTests:3; pointsStep - MW.Input:2; roundState - Features (PlaceStep:8, PointsStep:5); roundSteps - только свой файл.

### Предложение разреза

1. Features/SceneSetupFeature.cs (ядро, около 160 строк кода): конструктор, поля, константы Solved*, StartSceneSetup, GoSceneSetupNext, GoSceneSetupReady, BeginSceneSetupPoints, RestartSceneSetup, FinishSceneSetup, AbandonSceneSetup, StepSceneSetup.
2. Features/SceneSetupFeature.Host.cs (около 60 строк кода): блок переадресаций на host 99-137 (механика, можно оставить как есть).
3. Features/SceneSetupFeature.Texts.cs (около 60 строк кода): тексты и правила 274-316, делегаты к placeStep/pointsStep/roundSteps 241-259 и 412-456.

Мешает: около 30 свойств-переадресаций на ISceneSetupHost связывают все группы; StepSceneSetup большой метод; внутренние шаги уже вынесены, остаток в основном переадресация.

## 10. Порядок задач

Независимые разрезы (разные файлы, можно идти параллельно): PreGameChrome.cs (п.1), MainWindow.Input.cs (п.3), MainWindow.Duo.cs (п.4), MainWindow.Capture.cs (п.5), MainWindow.Solver.cs (п.6, необязателен), GameShots.cs (п.7), GameChrome.cs (п.8), SceneSetupFeature.cs (п.9). Разрезы Startup (п.2), Input (п.3), Duo (п.4), Capture (п.5), Solver (п.6) - частия одного класса MainWindow: файлы независимы, но если делать одновременно, поля блока T111f8mw в каждом частии могут переезжать дважды; лучше фиксировать порядок по полям, не по файлам.

Внутри PreGameChrome: первый шаг всегда разбиение конструктора 567-1141 на BuildXxx (без него перенос полей ломает сборку экранов), затем перенос полей по частиям из п.1 разреза.

Внутри GameChrome: сначала разнести поля подвидов (44-127) вместе с их сеттерами, конструктор 214-280 строит все подвиды и правится в последнюю очередь.

Зависимость через тесты: LayoutBand*/Flow* тесты читают CurrentScreen, SetUiMode, SetPausePageIndicator, HideAllOverlays - подпись этих членов не менять при разрезе.

## Не подтвердил / расхождения с брифом

1. Бриф: блок перенесённых полей T111f8pg в PreGameChrome.cs около 169 строк. Факт: метки T111f8pg нет в PreGameChrome.cs, она в 13 частиях (см. п.1).
2. LoadCamRoot: вызов вне MW.Startup только MW.Card:1, остальные совпадения имени в Features/TrialData - другие методы; однозначно не подтвердил.
3. SceneDt, captureEvents, PlayerBySide, gestureScreen, gestureFitsNote, roundSteps - читателей вне своего файла не нашёл (0 или только собственный файл).
4. Числа для root, band, header, history, session, views, track завышены: совпадения слов с посторонними идентификаторами (grep -w не различает поля и локальные переменные).
5. Строки кода секций посчитаны по разнице номеров строк файла, не утилитой (утилита даёт только весь файл).
