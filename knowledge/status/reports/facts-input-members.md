# facts-input-members: зависимости методов ввода окна

Файл: tools/player_trial/MainWindow.Input.cs. Проверено чтением кода, ветка main.

## Декларации членов окна (для ссылок в таблицах)

| Член | Объявлен |
|---|---|
| status | MainWindow.Input.cs:988 |
| game | MainWindow.Input.cs:990 |
| duoSlotChoosing | MainWindow.Input.cs:992, мост к ProfilesFeature.cs:47 |
| duoSlotCreating | MainWindow.Input.cs:994, мост к ProfilesFeature.cs:49 |
| gestureMenuSec | MainWindow.Input.cs:996 |
| gestures | MainWindow.Input.cs:999 |
| edgePager | MainWindow.Input.cs:1003 |
| _pauseCameraList | MainWindow.Input.cs:1006 |
| gestureOverlay | MainWindow.Input.cs:1008 |
| GestureSceneMissingText | MainWindow.Input.cs:1010 |
| gesturePlaneFromScene | MainWindow.Input.cs:1014 |
| gestureDemoPose | MainWindow.Input.cs:1015 |
| gestureScreen | MainWindow.Input.cs:1016 |
| gestureFitsNote | MainWindow.Input.cs:1017 |
| tutorialOn, tutorialStep | MainWindow.Input.cs:1019-1020, мосты к tutorial (MainWindow.Tutorial.cs:22) |
| voice | MainWindow.Input.cs:1022 |
| stage | MainWindow.Input.cs:1024 |
| shell | MainWindow.Input.cs:1028 |
| speedFactor | MainWindow.Input.cs:1029, мост к carrierState (MainWindow.cs:189) |
| gestureInput | MainWindow.Input.cs:1030, создаётся MainWindow.cs:1227 |
| session | MainWindow.Capture.cs:530 |
| attemptSlots, ghost, ghostPanel, views, videoPanel | MainWindow.Duo.cs:587,568,570,595,567 |
| attemptFeature, attemptFlow, paused, countdownRemaining, pauseMenuOpen | MainWindow.Play.cs:54,46,59,61,63 |
| tutorial | MainWindow.Tutorial.cs:22 |
| modeBox, ringButtons, currentCamera, speedSlider, zoomSlider | MainWindow.cs:80,107,115,122,133 |
| loginSlots, duoViews, gestureMenuSlots | MainWindow.cs:307,362,414 |
| sceneSetupActive, sceneSetupStage, sceneSetupSolved | MainWindow.cs:501,504,517 |
| gesturePersonId | MainWindow.cs:559 |
| NoGestureTargets | MainWindow.cs:563 (static) |
| gestureSceneSuppressed | MainWindow.cs:544 |
| voiceFrozen | MainWindow.cs:576 |
| playRoot, uiMode, bars, hudPlate, follower, mode | MainWindow.cs:597,602,618,630,670,699 |
| journal, inputOptions, actions, guards, stepReaders, voiceInput | MainWindow.cs:747,753,756,757,758,761 |
| opts, preGame, duo, scene | MainWindow.Startup.cs:991,994,1008,1012 |
| SetStatus, OpenRecord, StartFromCard, BackToLibrary, TitleEntry, GameTrackTitle | MainWindow.Card.cs:32,33,36,37,39,41 |
| StopPreviewByButton | MainWindow.Media.cs:34 |
| ApplyStage | MainWindow.Login.cs:95 |
| OpenProfiles | MainWindow.Profiles.cs:25 |
| NearestUserId | MainWindow.Capture.cs:56 (static) |
| CollectBodySpots | MainWindow.Duo.cs:44 (static) |
| VoiceQuestionStep | MainWindow.VoiceAnswers.cs:23 (static) |
| SceneSetupAccuracyLowNodAllowed | MainWindow.SceneSetup.cs:79 |
| SetViewsCount, PickSecondView, SwitchAngle, UpdateCardViewCamera, AngleButtonLabel, VoiceViewAngle | MainWindow.Views.cs:50-58 |
| RefreshPauseCameraScreens, ClosePauseCameraScreens, UpdatePlayButton, PauseScreensClosedByWindow, FinalToTracks | MainWindow.Play.cs:179,181,190,200,211 |
| NextTutorialStep | MainWindow.Tutorial.cs:36 |

## G1 цели жеста

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| UpdateGestures | 42-163 | gesturesFrozen:1016, stage:1024, preGame (Startup.cs:994), gestureScreen:1016, gestures:999, edgePager:1003, paused (Play.cs:59), countdownRemaining (Play.cs:61), uiMode:602, shell:1028, gestureDemoPose:1015, sceneSetupStage:504, sceneSetupSolved:517, status:988, opts (Startup.cs:991), gestureFitsNote:1017 | gestureScreen, gestureFitsNote | gestures.Reset/Step, edgePager.Reset, VoiceQuestionStep (VoiceAnswers.cs:23), stepReaders.Read:758, NearestPoseForGestures, CollectGestureTargets, CollectPauseGestureTargets, GestureScreenPlane, gestureOverlay.Clear/SetCursor/ShowHalos/SetHold:1008, UpdateEdgePager, SetStatus (Card.cs:32), ScreenFit.Fits, NoGestureTargets:563 |
| CollectPauseGestureTargets | 283-308 | game (FinalShown, FinalBandRoot, PauseViewsOpen/Root, PauseCameraOpen/Root, PauseMenuRoot, NoButton), pauseMenuOpen (Play.cs:63), shell:1028 | нет | CollectGestureTargets |
| CollectGestureTargets(root) | 395-400 | нет | нет | CollectGestureTargets(node,list) |
| CollectGestureTargets(node,list) | 402-432 | shell:1028 | нет (наполняет list-параметр) | VisualTreeHelper, Gesture.GetAction, FlowDecl.GetKind |
| NearestPoseForGestures | 327-374 | session (Capture.cs:530), preGame (CurrentScreen, LoginDuoConfirmOffer, LoginDuoMode), duoSlotChoosing:992, duoSlotCreating:994, loginSlots:307, duo:1008, gesturePersonId:559 | нет | NearestUserId (Capture.cs:56), PlayerSession.TryGetUser, DuoGestureBody.IdFor (объявление типа в tools/player_trial не найдено), GestureDuoSlotViews |
| GestureDuoSlotViews | 380-391 | stage:1024, attemptSlots:587, session:530, gestureMenuSlots:414 | gestureMenuSec:996 | CollectBodySpots (Duo.cs:44), gestureMenuSlots.Update |
| GestureScreenPlane | 864-900 | gestureSceneSuppressed:544, gesturePlaneFromScene:1014, opts (NoSensor, Regress, GameState), scene:1012 | нет | GestureDemo.Scene, scene.AssumedScreen() |
| OnGestureShake | 459-462 | нет | нет | gestureInput.Shake():1030 |

### UpdateGestures по шагам

| Шаг | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| A заморозка и смена экрана | 44-55 | gesturesFrozen:1016, stage:1024, preGame.CurrentScreen, gestureScreen:1016 | gestureScreen:1016 | gestures.Reset, edgePager.Reset:1003 |
| B разрешение слоя, вопрос входа | 57-82 | stage, preGame.GestureRoot/CurrentScreen, paused, countdownRemaining, gestures.Enabled, uiMode:602, gestureDemoPose:1015, shell:1028 | нет | VoiceQuestionStep:23, stepReaders.Read:758, NearestPoseForGestures, gestures.Step/Reset, gestureOverlay.Clear:1008 |
| C цели и плоскость | 84-108 | preGame.GestureRoot, stage, paused, countdownRemaining, preGame.CurrentScreen, sceneSetupStage:504, sceneSetupSolved:517, gestureDemoPose:1015, status:988, shell:1028 | нет (локальный targets) | CollectGestureTargets, CollectPauseGestureTargets, GestureScreenPlane, gestures.Step, gestureOverlay.Clear, SetStatus:32, GestureSceneMissingText:1010 |
| D курсор, ореолы, удержание | 111-136 | gestureDemoPose:1015, shell:1028, gestures (CursorVisible, CursorX/Y, ActiveElement, HoldTarget, HoldProgress) | нет | gestures.Step, gestureOverlay.SetCursor/ShowHalos/SetHold/Clear:1008 |
| E листание | 138 | нет | нет | UpdateEdgePager(screen) |
| F заметка о зонах (регрессия) | 143-162 | opts.Regress:991, gestures.HaloBounds, shell.ActualHeight, gestureFitsNote:1017 | gestureFitsNote:1017 | ScreenFit.Fits, SetStatus:32 |

Локальные переменные, переживающие границу шагов: screen (PreGameScreen?, A-E), preGameRoot (FrameworkElement?, B-C), targets (List<GestureTarget>, C-F), screenPlane (ScreenPlane?, C-D).

### Предложение выноса G1

Три типа вместо одного:
1. GestureTargetScanner, файл Features/GestureTargetScanner.cs: CollectGestureTargets (оба обхода) и CollectPauseGestureTargets. Поверхность IGestureTargetScanView { FinalShown, FinalBandRoot, PauseViewsOpen/Root, PauseCameraOpen/Root, PauseMenuRoot, NoButton } и параметр surface (shell). Чистые: оба CollectGestureTargets (обход дерева + геометрия), тестируются без окна на фиктивном дереве. CollectPauseGestureTargets почти чистая при виде-параметре. Оценка: уедет около 60 строк.
2. GesturePosePicker, файл Features/GesturePosePicker.cs: NearestPoseForGestures и GestureDuoSlotViews. Поверхность IGesturePoseHost { Session, LoginDuoConfirmOffer, LoginDuoMode, DuoSlotChoosing, DuoSlotCreating, LoginSlots, AttemptSlots, Duo, GesturePersonId }. Чистая часть: ветка выбора слота и duo-ветка (работают по данным); вход через session. Мешает: gestureMenuSec (счётчик часов, уезжает с типом), DuoGestureBody.IdFor (объявление типа не найдено в tools/player_trial). Оценка: около 65 строк.
3. GesturePlaneResolver, файл Features/GesturePlaneResolver.cs: GestureScreenPlane. Входы: scene.Screen, scene.AssumedScreen(), opts.NoSensor/Regress/GameState, флаги suppressed и planeFromScene. Чи
UpdateGestures остаётся как склейка шагов в окне (около 120 строк) или переезжает вторым ходом в GestureLayerRunner с host-поверхностью; шаги B, C, D чистые, кроме вызовов gestureOverlay и SetStatus. Мешает: internal-поля для регрессий (gestures, gestureOverlay, gestureDemoPose, GestureSceneMissingText читают Regression), статика окна VoiceQuestionStep и NoGestureTargets.

## G2 листание

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| UpdateEdgePager | 178-220 | stage:1024, gestures (CursorVisible, LastPointing, StepCount, CursorX):999, shell:1028, edgePager:1003, preGame (CanTurnForward, CanTurnBackward) | нет | UpdatePauseEdgePager, edgePager.Feed, preGame.TurnPage/SetPageIndicator, Pointing/PointingHand |
| UpdatePauseEdgePager | 228-271 | game (PauseCameraOpen, PauseViewsOpen, PauseCameraPage, PauseCameraPagesCount):990, _pauseCameraList:1006, gestures:999, shell:1028, edgePager:1003 | _pauseCameraList:1006 | edgePager.Reset/Feed, game.SetPausePageIndicator, gestureInput.TurnPage:1030 |

### Предложение выноса G2

Тип EdgePagerDriver, файл Features/EdgePagerDriver.cs. Поверхность: IEdgePagerSource { CursorVisible, LastPointing, StepCount, CursorX } (курсор жестов), IEdgePagerTarget { CanTurnForward, CanTurnBackward, TurnPage, SetPageIndicator } (экраны до игры, preGame), для паузы IEdgePagerPauseTarget { PauseCameraOpen, PauseViewsOpen, PauseCameraPage, PauseCameraPagesCount, SetPausePageIndicator, TurnPage } (game и gestureInput). Оба метода чистые по данным: решение в EdgePager.Feed, тестируются подачей тиков без окна. Мешает: поле _pauseCameraList (гистерезис экрана, уезжает с типом), два адресата команд (preGame и gestureInput). Оценка: уедет около 93 строк (178-271). Независим от остальных групп.

## G3 автомат и голова

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| AnswerHead | 438-454 | uiMode:602, stage:1024, gestures.Enabled:999, preGame.HeadAnswer | нет | делегат действия из preGame |
| ReadFlowState | 476-487 | stage:1024, preGame.CurrentScreen, attemptFlow.Step (Play.cs:46), carrierState.Halted (MainWindow.cs:189) | нет | stepReaders.Read:758, FlowState.PreGame/Play, PlaySteps.Paused/Playing |
| OnGestureActivated | 658-672 | journal:747, gestures (JournalCursor, JournalHead, LastConfirmSource):999, tutorialOn:1019, tutorialStep:1020, preGame.TutorialPracticeButton | нет | journal.Input, ElementLabels.Label, ConfirmSources.Suffix, NextTutorialStep (Tutorial.cs:36) |
| RegisterFlowActions | 495-602 | sceneSetupActive (MainWindow.cs:501), sceneSetupStage:504, tutorialOn:1019, tutorialStep:1020, preGame (CameraRowBack, GoBack, Show) | нет | actions.Register:756, CancelRow, ResumeRow, AnswerHead, SceneSetupAccuracyLowNodAllowed (SceneSetup.cs:79), NextTutorialStep:36, attemptFeature (Resume, ResumeTail, ResumeWithRollback, RestartFromEnd, PauseCameraClose, ClosePauseViewsToCamera, Start, StartHeld, Restart, RestartHeld, RestartCountdown, Pause, PauseByStopPose, PrepareEnd, PrepareEndTail, PrepareEndRestart, PrepareEndHalted, PauseCameraOpen, PauseAndOpenPauseCamera, AttemptFinish, PreviewCountdownEnd, CountdownTickStep, CountdownEnd, CountdownRestart, PreviewEndByCarrier, PreviewEndByPose, OpenPauseViewsScreen, OpenPauseSecondRow, OpenPauseMainRow, TurnPauseCameraPage), StopPreviewByButton (Media.cs:34), BackToLibrary (Card.cs:37), FinalToTracks (Play.cs:211), SwitchAngle, PickSecondView, SetViewsCount (Views.cs:52,51,50), RefreshPauseCameraScreens (Play.cs:179), Targets.Number/AfterColon, PlaySteps.HasStopSuffix |
| RegisterFlowGuards | 608-622 | полей окна не читает (условия через attemptFeature) | нет | guards.Register (MainWindow.cs:757), attemptFeature (StartGateWanted, CountdownRunning, CountdownNotLastTick, CarrierOpen, CarrierClosed, CarrierAtEnd, MusicEnded, CarrierMoving, GameUi, CameraScreensOnPlay), AngleAvailable, PlaySteps.HasStopSuffix |
| CancelRow | 627-638 | нет | нет | actions.Register:756, AnswerHead |
| ResumeRow | 643-651 | step.Command.Kind | нет | AnswerHead |

### Предложение выноса G3

Тип FlowWiring, файл Features/FlowWiring.cs: RegisterFlowActions и RegisterFlowGuards, строится на настоящих строках ступени Play (тела зовут attemptFeature) и на guards; мосты Legacy*, CancelRow, ResumeRow, AnswerHead в поверхность не включаются (уйдут или изменятся в T111f4k). Поверхность IFlowWiringHost: Attempt (поведение попытки), BackToLibrary, FinalToTracks, StopPreviewByButton, SwitchAngle, PickSecondView, SetViewsCount, RefreshPauseCameraScreens, PlaySteps-проверки. Чистых шагов нет: тела делегатов зовут фичу; тестируется подменой реестров actions/guards (internal для тестов уже есть через InternalsVisibleTo). Мешает: ленивое attemptFeature (Play.cs:54), журнал причин (третий аргумент Register) остаётся в вызовах. Оценка: уедет около 145 строк (495-602 и 608-622). ReadFlowState (12 строк, линза состояния) и OnGestureActivated (15 строк, журнал и обучение) остаются окну. Остаток файла после выноса около 890 строк.

## G4 голос

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| UpdateVoice | 679-702 | voiceFrozen (MainWindow.cs:576), uiMode:602, stage:1024, preGame.CurrentScreen, paused:59, countdownRemaining:61, voice (Status, Level01, LastPhrase):1022 | нет | voice.SetAllowed, PreGameChrome.IsProfileScreen, VoiceQuestionStep:23, stepReaders.Read:758, preGame.SetVoice, game.ShowVoicePhrase:990 |
| OnVoiceStatusChanged | 706-710 | voice.Level01, voice.LastPhrase:1022, journal:747 | нет | journal.Note, preGame.SetVoice |
| ToggleVoice | 715-725 | voice.VoiceAllowed, voice.Enabled:1022 | voice.Enabled (переключение), inputOptions.Microphone (MainWindow.cs:753) | journal.Input |
| OnVoiceCommand | 730-733 | нет | нет | voiceInput.Command (MainWindow.cs:761) |
| LegacyVoiceCommand | 745-820 | stage:1024, preGame (CurrentScreen, HasPages, SetGenre, SetClass, RecordOfType, Show, GoBack, TurnPage), speedSlider (MainWindow.cs:122), speedFactor:1029 | speedSlider.Value | OpenRecord (Card.cs:33), OpenProfiles (Profiles.cs:25), StartFromCard (Card.cs:36), StepSpeedVoice, VoiceViewAngle (Views.cs:58), SetViewsCount (Views.cs:50), PreGameChrome.IsProfileScreen |
| StepSpeedVoice | 827-852 | speedFactor:1029, GameChrome.SpeedSteps (static) | speedSlider.Value | нет |

### Предложение выноса G4

Тип VoiceGate, файл Features/VoiceGate.cs: UpdateVoice, OnVoiceStatusChanged, ToggleVoice, OnVoiceCommand. Поверхность IVoiceGateHost { UiMode, Stage, CurrentScreen, IsPaused, CountdownRemaining, VoiceFrozen, Microphone (inputOptions), Journal } и IVoiceGateView { SetVoice, ShowVoicePhrase }. LegacyVoiceCommand и StepSpeedVoice не включать: маршрутизация уходит в таблицу (VoiceInput, PlayCommandOf), StepSpeedVoice это тонкий мост к speedSlider. Чистые шаги: расчёт allowed в UpdateVoice (таблица экранов), проверяется без окна. Мешает: voiceFrozen (снимки), journal (строки ввода), inputOptions.Microphone (общий вход). Оценка: уедет около 45 строк (679-733); LegacyVoiceCommand (76 строк) и StepSpeedVoice (26 строк) остаются до T111f4k и переезда скорости в фичу карточки. Остаток файла: вынос только четырёх методов G4 (45 строк) оставляет около 987 строк; полный вынос всех шести методов G4 (147 строк) оставляет около 885 строк.

## G5 режим экрана

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| SetUiMode | 912-980 | uiMode:602 (и пишет), mode:699, currentCamera:115, ringButtons:107 (и пишет Content/Tag), speedFactor:1029, zoomSlider.Value:133, opts.Seq:991, game (PauseCameraOpen, PauseViewsOpen):990, follower:670, ghost:568 | uiMode:602, inputOptions.Mode:753, preGame.Root.Visibility, playRoot.Visibility:597, modeBox.SelectedIndex:80, bars.Visibility:618, game.Top/Overlay.Visibility, hudPlate.Visibility:630, ghost.ShowLabels:568, views.Margin:595, duoViews.Margin:362, videoPanel.Margin:567, ghostPanel.Margin:570, Background окна, ringButtons[i].Content | ApplyStage (Login.cs:95), ClosePauseCameraScreens (Play.cs:181), PauseScreensClosedByWindow (Play.cs:200), game.UpdateBottomVisibility/HideAllOverlays/SetTrack/SetCamera/SetSpeed/SetZoom, GameTrackTitle (Card.cs:41), TitleEntry (Card.cs:39), AngleButtonLabel (Views.cs:57), UpdateCardViewCamera (Views.cs:56), UpdatePlayButton (Play.cs:190), follower.Reset, ghost.ResetFrame, SetStatus (Card.cs:32) |

### Предложение выноса G5

Тип UiModeSwitcher, файл Features/UiModeSwitcher.cs. Поверхность IUiModeView { Bars, HudPlate, PlayRoot, PreGameRoot, Chrome (game), Views, DuoViews, VideoPanel, GhostPanel, Ghost, RingButtons, ZoomValue, ModeBox } и IUiModeHost { InputOptions, Opts, CurrentCamera, SpeedFactor, TrackTitle(seq), AngleLabel(cam), UpdateCardViewCamera, UpdatePlayButton, ApplyStage, SetStatus, ClosePauseScreens, PauseScreensClosed, FollowerReset, GhostResetFrame }. Чистых шагов нет: метод целиком про вид и побочные эффекты. Мешает: запись Background самого окна (остаётся окну одной строкой), ApplyStage из фичи входа, кольцо камер ringButtons (общий с ViewsFeature). Оценка: уедет около 65 строк (912-980), остаток файла около 970 строк.

## G6 блок полей внизу файла (982-1031): использование вне MainWindow.Input.cs

| Поле | Читают вне файла | Пишут вне файла |
|---|---|---|
| status (988) | MainWindow.cs, MainWindow.Card.cs; Regression/PreGameStyleGesturesRegression.cs:57-58 (window.status.Text); tests через reflection: RecordingControllerTests, ReplayControllerTests (одноимённые свои поля, не это) | не подтвердил (текст пишет recordCard.SetStatus, Card.cs:32) |
| game (990) | same class: MainWindow.cs, Advisor.cs, Duo.cs, Card.cs, Media.cs, Play.cs, Views.cs, Startup.cs; Regression: CatalogRingCardsRegression.cs:72-132 и др.; tests: MainWindowPlayWiringTests.cs:74 (reflection), десятки тестов вида | поле readonly; прямую запись не подтвердил; внешние меняют свойства GameChrome |
| duoSlotChoosing (992) | MainWindow.Login.cs; Regression/DuoLoginHeadAnswersRegression.cs; хранилище ProfilesFeature.cs:47, tests: FlowProfileCardStepsTests, FlowProfilesStepsTests, ProfilesFeatureTests.CloseProfiles (через фичу) | MainWindow.Login.cs (мост set), Tests через фичу |
| duoSlotCreating (994) | MainWindow.Login.cs, PreGameChrome.Login.cs, Features/LoginFeature.cs; Regression/DuoLoginHeadAnswersRegression.cs; хранилище ProfilesFeature.cs:49; tests: ProfilesFeatureTests.CreateProfile, CloseProfiles | MainWindow.Login.cs (мост set), фичи |
| gestureMenuSec (996) | не подтвердил | не подтвердил |
| gestures (999) | same class: MainWindow.cs, Journal.cs, Settings.cs, Tutorial.cs; Input/GestureInput.cs (экземпляр из MainWindow.cs:1227); Features: SettingsFeature.cs:128, TutorialFeature.cs, TutorialStepTicker.cs; Regression: DuoLoginConfirmRegression.cs:129, PreGameAssumedSceneCheckRegression.cs:75-84,152 (Reset, StepCount, CursorVisible) и др.; tests: SettingsFeatureTests.ApplyTuning, MethodToggles (через host) | поле readonly; состояние контроллера меняют методы из тех же файлов |
| edgePager (1003) | same class: MainWindow.cs, Settings.cs; Features/SettingsFeature.cs:134; Regression: UiGameScreensRegression.cs:39-41, PreGameUiChecks.cs:165-168; tests: SettingsFeatureTests | поле readonly (создание в конструкторе, T110ae2) |
| _pauseCameraList (1006) | не подтвердил | не подтвердил |
| gestureOverlay (1008) | MainWindow.cs; Regression/PreGameStyleGesturesRegression.cs:65 (Root.Children) | поле readonly |
| GestureSceneMissingText (1010) | Regression/PreGameStyleGesturesRegression.cs | нет (const) |
| gesturePlaneFromScene (1014) | MainWindow.cs:663 (мост GesturePlaneFromSceneForChecks), Regression/PreGameAssumedSceneCheckRegression.cs | MainWindow.cs:663 (сеттер моста) |
| gestureDemoPose (1015) | MainWindow.cs, SceneSetup.cs, SceneCheck.cs; Features: SceneCheckRunner.cs:33, SceneSetupFeature.cs; tests: SceneSetupDriverTests | Regression: PreGameRecordCardGesturesRegression.cs:74,77; PreGameStyleGesturesRegression.cs:99,125; записи внутри других файлов окна построчно не сверял |
| gestureScreen (1016) | не подтвердил | не подтвердил |
| gestureFitsNote (1017) | не подтвердил | не подтвердил |
| tutorialOn (1019), tutorialStep (1020) | использование моста вне файла не подтвердил (private); хранилище в TutorialFeature (MainWindow.Tutorial.cs:22) | не подтвердил |
| voice (1022) | same class: MainWindow.cs, Settings.cs, Startup.cs; Input/VoiceInput.cs (конструктор); Features: SettingsFeature.cs:129, CardViewController.cs; Regression: CatalogVoiceTabsRegression.cs:48-77, PreGamePlaybackRegression.cs:68; tests через host: SettingsFeatureTests | поле readonly; состояние меняют методы voice из тех же файлов |
| stage (1024) | same class: MainWindow.cs, Journal.cs, Login.cs, Play.cs, SceneSetup.cs, Tutorial.cs; Features: AttemptFeature.cs:60, TutorialFeature.cs:122, PauseScreensOps.cs:49, SceneSetupFeature.cs:99, LoginFeature (host.Stage); Regression: CaptureRunRegression.cs:72-122, DuoPlayStartRegression.cs:44, DuoPlayerLossRegression.cs:48, DuoPlayFinalRegression.cs:113-116 и др.; tests: MainWindowPlayWiringTests, FlowSceneSetup* | MainWindow.Login.cs:45 (ILoginHost.Stage.set); инициализатор в объявлении |
| shell (1028) | same class: MainWindow.cs, Startup.cs, Solver.cs, SceneCheck.cs, SceneSetup.cs; PreGameChrome.cs, BandFrame.cs, HudShellView.cs (одноимённые свои члены, не поле окна); Features/SceneSetupFeature.cs:101; Regression: CatalogCameraRegression.cs:51-142 и др. (window.shell.UpdateLayout()); tests: NoButtonWindowTests.cs:42,69 (reflection) | поле readonly |
| speedFactor (1029) | same class: MainWindow.cs, Advisor.cs, Card.cs, Media.cs, Startup.cs; Features: AttemptFeature.cs:70, RecordCardFeature.cs, RecordCardSpeed.cs, Attempt/StopPoseWatcher.cs; Regression: PreGamePlaybackRegression.cs:73-75, UiGameScreensRegression.cs:223-225, UiStartRegression.cs:53-55, PreGameVoiceSpeedAngleRegression.cs:70-87, UiRegression.cs:224-226, UiPauseContinueRegression.cs:136, PreGameHistoryAttemptsRegression.cs:66 | MainWindow.Card.cs:56 (IRecordCardHost.SpeedFactor.set); фичи пишут carrierState.SpeedFactor |
| gestureInput (1030) | MainWindow.cs:1227 (создание и зовут); tests: MainWindowFlowWiringTests.BackButton.cs:76 (window.gestureInput.Activated) | поле readonly (создание) |

## Порядок выносов

Итог по строкам: G1 около 165 (сканер 60, пикер 65, решатель 40), G2 около 93, G3 около 145, G4 около 147 (включая Legacy и StepSpeed до T111f4k, сейчас 45), G5 около 65. Сумма около 590-615 из 1032 строк, остаток файла около 420-440 строк при полном выносе.
Независимые выносы: G2 (EdgePagerDriver), G4 (VoiceGate, без Legacy), G5 (UiModeSwitcher), сканер целей и решатель плоскости из G1. Пересечения: UpdateGestures (G1) зовёт UpdateEdgePager (G2), склейка остаётся в окне, порядок не важен; G3 опирается на attemptFeature и на строки, которые меняет T111f4k, поэтому делается последним.
Первый вынос: G2 EdgePagerDriver (меньший объём, нет мостов, чистая логика Feed, снимает 93 строки и поле _pauseCameraList).
Второй ход: G1 тремя типами (сканер, пикер, решатель), затем отдельным шагом склейка UpdateGestures в GestureLayerRunner при желании.
Параллельно: G4 VoiceGate и G5 UiModeSwitcher (не пересекаются по членам, кроме чтения stage/uiMode как данных).
Последним: G3 FlowWiring после T111f4k, когда уйдут мосты Legacy, CancelRow, ResumeRow, AnswerHead.

## Не подтверждено и ограничения
Объявление типа DuoGestureBody (вызов DuoGestureBody.IdFor в NearestPoseForGestures, Input.cs:363) в tools/player_trial не найдено; объявление вне tools/player_trial, поиск за границами брифа не вёл.
Названия тестов в G6 даны по файлам; построчную сверку каждой строки использования не делал (бюджет).
Записи поля gestureDemoPose внутри файлов окна (SceneSetup, SceneCheck) построчно не сверял.
Группа tests/DanceLab.View.Tests просмотрена grep-ом; открывались только отражения в MainWindowPlayWiringTests, NoButtonWindowTests.
