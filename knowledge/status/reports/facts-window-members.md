# Разведка ex18: члены окна, которые читают и пишут методы-остатки

Только факты из чтения кода. Пути относительно tools/player_trial/ и Features/ и т.п. Номера строк фактические (файлы длиннее, чем в брифе). Формат: имя члена (файл:строка объявления). "не подтвердил" значит зависимости по чтению кода нет.

## MainWindow.Solver.cs (285 строк)

### D1. Решатель настройки сцены

Члены: SolveSceneSetup (Solver.cs:61), SnapshotCapturePlane (Solver.cs:176), sceneSetupAims (Solver.cs:271), sceneSetupPassAims (Solver.cs:273), sceneSetupRound (Solver.cs:275), sceneSetupActing (Solver.cs:277), sceneSetupLastDeviationM (Solver.cs:40).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| SolveSceneSetup | Solver.cs:61-171 | sceneSetupDiagonal (MainWindow.cs:506), sceneSetupAims (Solver.cs:271), sceneSetupActing (Solver.cs:277), sceneSetupPlace (MainWindow.cs:510), sceneSetupRound (Solver.cs:275), sceneSetupPassAims (Solver.cs:273), sceneSetupCenterSamples (MainWindow.cs:531), journal (MainWindow.cs:746, только Note), SceneCheckTolM (MainWindow.cs:446, static), SetupMaxRounds (MainWindow.cs:486, const) | sceneSetupLastDeviationM (Solver.cs:40), sceneSetupSolved (MainWindow.cs:518), sceneSetupLastMeanM (MainWindow.cs:519), sceneSetupActing (Solver.cs:277), sceneSetupCenterX (MainWindow.cs:524), sceneSetupCenterZ (MainWindow.cs:527), sceneSetupCenterSamples.Clear, sceneSetupPassAims.Clear, sceneSetupAims.RemoveRange, scene (MainWindow.Startup.cs:1012) | ScreenSolver (static), SceneSetupPlaceName (метод окна), journal.Note, SayDebug (MainWindow.Journal.cs:194), preGameFlow.Emit (Solver.cs:278; PreGameFlow: Flow/PreGameFlow.cs:22), SceneSetupFeature (константы исходов, Features/SceneSetupFeature.cs), SceneSetupPlayerPosition (MainWindow.SceneSetup.cs:78), SaveScene (MainWindow.SceneCheck.cs:26 -> sceneCheckFeature) |
| SnapshotCapturePlane | Solver.cs:176-186 | opts.Regress (MainWindow.Startup.cs:991), shell.ActualWidth/ActualHeight (MainWindow.Input.cs:1028) | capturePlane (Solver.cs:281), captureWidth (Solver.cs:282), captureHeight (Solver.cs:283) | GestureScreenPlane (MainWindow.Input.cs:864) |

Примечание: preGameFlow (Solver.cs:278) реально используется только SolveSceneSetup (D1); из D2-методов его никто не зовёт.

### D2. Захват протокола capture

Члены: TrackCaptureGestures (Solver.cs:193), CoverageOk (Solver.cs:44), PoseScore01 (Solver.cs:49), captureEvents (Solver.cs:279), captureCursorLastSec (Solver.cs:280), capturePlane/captureWidth/captureHeight (Solver.cs:281-283).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| CoverageOk | Solver.cs:44 | trialParams (MainWindow.cs:673) | нет | TrialParams.CoverageOk (ядро) |
| PoseScore01 | Solver.cs:49 | trialParams (MainWindow.cs:673) | нет | TrialParams.PoseScore01 (ядро) |
| TrackCaptureGestures | Solver.cs:193-267 | ReplaySec() (MainWindow.Capture.cs:342), capturePlane/captureWidth/captureHeight (Solver.cs:281-283), captureCursorLastSec (Solver.cs:280), captureSync (MainWindow.cs:1429, lock) | captureLastFrameTicks (MainWindow.cs:1434), captureCursorLastSec (Solver.cs:280), captureEvents (Solver.cs:279), captureNodSecs (MainWindow.cs:1432), captureShakeSecs (MainWindow.cs:1433), captureCursorBuffer (MainWindow.cs:1430), captureCursorFrames (MainWindow.cs:1431) | NearestPoseForGestures (MainWindow.Input.cs:327), captureGestures.Update (GestureTracker, MainWindow.cs:1428), GestureMath.ToScreen (static), CaptureCursorSample/CursorFrameSample (типы) |

Чистые шаги D1/D2: CoverageOk, PoseScore01, SnapshotCapturePlane (после передачи opts.Regress и снимка плоскости параметрами), ядро SolveSceneSetup без journal/SayDebug/preGameFlow/SaveScene (сбор списка показов и расчёт среднего уже чистые: ScreenSolver.ResidualM по данным).

## MainWindow.Capture.cs (552 строки)

### B1. Выбор игрока

Члены: playerPicker (Capture.cs:61), UpdatePlayerPicker (Capture.cs:79), CollectPeople (Capture.cs:135), ApplyKnownBuilds (Capture.cs:141), KnownBuilds (Capture.cs:150), NearestUserId (Capture.cs:56), IndexOfTracker (Capture.cs:154); смежные поля playerPickerFeed (Capture.cs:65), returningToStart (Capture.cs:69).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| NearestUserId | Capture.cs:56 | нет (static) | нет | CapturePeople.NearestUserId (CapturePeople.cs) |
| UpdatePlayerPicker | Capture.cs:79-128 | session (Capture.cs:530, тоже пишет s.FaceBodyId), playerPickerFeed (Capture.cs:65), ritualDemo (MainWindow.Startup.cs:996), floorYm (MainWindow.cs:706 через sceneFeature), returningToStart (Capture.cs:69) | playerPicker.Update (вход), gesturePersonId (MainWindow.cs:558), session.FaceBodyId (через session), returningToStart | CollectPeople, ReturnToStart (MainWindow.Login.cs:115) |
| CollectPeople | Capture.cs:135 | нет (static) | нет | CapturePeople.CollectPeople (CapturePeople.cs) |
| ApplyKnownBuilds | Capture.cs:141-144 | duoSlotProfiles (MainWindow.Duo.cs:591 -> Profiles.duoSlotProfiles), profiles (MainWindow.Startup.cs:1016 -> Profiles.profiles) | playerPicker (SetKnownBuilds) | KnownBuilds |
| KnownBuilds | Capture.cs:150 | нет (static) | нет | PlayerKnownBuilds.Collect (PlayerKnownBuilds.cs) |
| IndexOfTracker | Capture.cs:154 | нет (static) | нет | TrackerKeys.IndexOf (TrackerKeys.cs) |

Чистые: KnownBuilds, CollectPeople, NearestUserId, IndexOfTracker (уже вынесены в CapturePeople.cs / PlayerKnownBuilds.cs / TrackerKeys.cs). UpdatePlayerPicker чист по данным (время + люди), если убрать запись gesturePersonId, s.FaceBodyId и вызов ReturnToStart.

### B2. Воспроизведение записи

Члены: TrackReplayFrame (Capture.cs:321), ReplaySec (Capture.cs:342), UpdateReplayDebug (Capture.cs:357), replayClockSync (Capture.cs:547), replayFirstUs (Capture.cs:548), replayLastUs (Capture.cs:549), lastReplayDebugTicks (Capture.cs:550).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| TrackReplayFrame | Capture.cs:321-337 | opts.Regress (MainWindow.Startup.cs:991), replayFirstUs/replayLastUs (Capture.cs:548-549, под replayClockSync) | replayFirstUs/replayLastUs (Capture.cs:548-549) | TrackCaptureGestures (MainWindow.Solver.cs:193, D2) |
| ReplaySec | Capture.cs:342-350 | replayFirstUs/replayLastUs (Capture.cs:548-549, под replayClockSync) | нет | нет |
| UpdateReplayDebug | Capture.cs:357-372 | session (Capture.cs:530), opts.Replay (MainWindow.Startup.cs:991), lastReplayDebugTicks (Capture.cs:550), session.Source (ReplayPoseSource.DurationSec) | lastReplayDebugTicks (Capture.cs:550) | ReplaySec, SetStatus (MainWindow.Card.cs:32 -> recordCard), ReplayDebugText (static) |

Чистые: ReplaySec (функция двух полей), TrackReplayFrame минус TrackCaptureGestures (только накапливает первый/последний DeviceTimeUs). UpdateReplayDebug зависит от session, opts, SetStatus.

### B3. Сеанс сенсора и запись

Члены: OnModeChanged (Capture.cs:39), OnTrackerChanged (Capture.cs:157), OnSensorButton (Capture.cs:173), ToggleRecord (Capture.cs:198), StopRecorder (Capture.cs:221), WatchTrialSession (Capture.cs:246), RestartTrialSessionAsync (Capture.cs:279), StartAsync (Capture.cs:375), StopAsync (Capture.cs:452), StopNow (Capture.cs:492); поля sensorButton (Capture.cs:528), recorder (Capture.cs:529), session (Capture.cs:530), busy/wantRunning (Capture.cs:531-532), сторож: TrialDeadFps/TrialDeadSeconds/TrialStartupGraceSec/TrialRestartLimit (консты, Capture.cs:535-538), trialDeadSince/trialRestarts/trialRestarting/trialRestartLimitHit (Capture.cs:539-542), SelectedKey (Capture.cs:543, свойство от trackerBox).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| OnModeChanged | Capture.cs:39-53 | modeBox.SelectedIndex (MainWindow.cs:80), mode (MainWindow.cs:698) | mode (MainWindow.cs:698), views.Visibility (MainWindow.Duo.cs:595), sceneView.Visibility (MainWindow.cs:84) | SetStatus (MainWindow.Card.cs:32) |
| OnTrackerChanged | Capture.cs:157-170 | busy (Capture.cs:531), wantRunning (Capture.cs:532) | trialRestarts (Capture.cs:540), trialRestartLimitHit (Capture.cs:542), trialDeadSince (Capture.cs:539) | StopAsync, ResetBodyCalibration (MainWindow.Play.cs:173), StartAsync |
| OnSensorButton | Capture.cs:173-194 | busy (Capture.cs:531), wantRunning (Capture.cs:532) | trialRestarts/trialRestartLimitHit/trialDeadSince (Capture.cs:539-542), wantRunning (Capture.cs:532) | StopAsync, StartAsync |
| ToggleRecord | Capture.cs:198-218 | recorder (Capture.cs:529), session (Capture.cs:530), opts.Seq (MainWindow.Startup.cs:991) | recorder (Capture.cs:529), recordButton.Content (MainWindow.cs:76) | StopRecorder, SetStatus, RepoRoot (MainWindow.Other.cs:38), LiveRecorder.Start (DanceLab.Capture) |
| StopRecorder | Capture.cs:221-234 | recorder (Capture.cs:529) | recorder (Capture.cs:529), recordButton.Content (MainWindow.cs:76) | LiveRecorder.Stop |
| WatchTrialSession | Capture.cs:246-273 | trialRestarting/trialRestartLimitHit/busy/wantRunning/session/opts.Replay/SelectedKey (Capture.cs:539-543), session.SkeletonFps/Elapsed | trialDeadSince (Capture.cs:539), trialRestarting (Capture.cs:541), trialRestarts (Capture.cs:540) | RestartTrialSessionAsync |
| RestartTrialSessionAsync | Capture.cs:279-318 | busy/wantRunning (Capture.cs:531-532), attempt (параметр), TrialRestartLimit (Capture.cs:538), session (Capture.cs:530) | trialRestartLimitHit (Capture.cs:542), wantRunning (Capture.cs:532), trialRestarting (Capture.cs:541) | StopAsync, StartAsync, SetStatus, Task.Delay |
| StartAsync | Capture.cs:375-449 | busy/wantRunning (Capture.cs:531-532), opts (Replay/ReplaySpeed/ReplayLoop/NoSensor/Seq, MainWindow.Startup.cs:991), mode (MainWindow.cs:698), journal (MainWindow.cs:746) | busy (Capture.cs:531), session (Capture.cs:530), wantRunning (Capture.cs:532), trackerBox.IsEnabled (MainWindow.cs:75), sensorButton.IsEnabled/Content (Capture.cs:528), replayFirstUs/replayLastUs (Capture.cs:548-549), sessionRecorder (MainWindow.Journal.cs:217), lastSensorFrameUtc (MainWindow.Journal.cs:218, лямбда) | PlayerSession.Create/CreateReplay/Start (PlayerSession.cs), LiveRecorder.Start, StopSessionRecorder (MainWindow.Journal.cs:172), SetStatus, TrackFloorY (MainWindow.Scene3d.cs:25), TrackReplayFrame (B2), preGame.SetSensor (MainWindow.Startup.cs:994) |
| StopAsync | Capture.cs:452-489 | busy/wantRunning (Capture.cs:531-532), session (Capture.cs:530) | busy, session=null, wantRunning, trackerBox.IsEnabled (MainWindow.cs:75), sensorButton.Content (Capture.cs:528) | StopRecorder, sceneFeature.ClearRawFloor (MainWindow.Scene3d.cs:21), ghost.SetUser (MainWindow.Duo.cs:568), preGame.SetSensor (MainWindow.Startup.cs:994), SetStatus |
| StopNow | Capture.cs:492-525 | ClockSeconds() (MainWindow.Startup.cs:914), session (Capture.cs:530), journal (MainWindow.cs:746), advisor (MainWindow.cs:691), sessionSkeletonFrames (MainWindow.cs:762) | session=null, recorder (через StopRecorder), timer.Stop (MainWindow.cs:639), countdownTimer.Stop (MainWindow.cs:146), media2.Close (MainWindow.cs:253) | AppendAttemptsForAll (MainWindow.Journal.cs:210), RemoveSpeedSound (MainWindow.Media.cs:36), StopRecorder, advisor.StopNow/Dispose, sceneFeature.ClearRawFloor, StopSessionRecorder (MainWindow.Journal.cs:172), journal.Note/Dispose, preGame.SetSensor |

Что мешает B3: async Start/Stop/Restart; сессия и источник подписываются на окно-делегаты (TrackFloorY, TrackReplayFrame, лямбда lastSensorFrameUtc); пишет в три вида элементов (trackerBox, sensorButton, recordButton) и preGame.SetSensor; StopNow трогает носители (media2, таймеры) и журнал, то есть это метод закрытия окна, а не сенсора.

## MainWindow.Duo.cs (599 строк)

### C1. Места входа вдвоём

Члены: обёртки (Duo.cs:42-54, форвард к login), EnterDuo (Duo.cs:470), DuoHeaderText (Duo.cs:526), FillDemoPlayer (Duo.cs:544), DemoDuoMatch (Duo.cs:434); поле duoRitualMeasures (Duo.cs:39 -> login.DuoRitualMeasures).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| обёртки 42-54 | Duo.cs:42-54 | duoRitualMeasures (Duo.cs:39) | нет | login.* (LoginFeature, MainWindow.Login.cs:42), LoginFeature.CollectBodySpots, LoginFeature.DuoDemoProfiles (static) |
| EnterDuo | Duo.cs:470-523 | duoSlotProfiles (Duo.cs:591), duoRitualMeasures (Duo.cs:39), loginSlots (MainWindow.cs:306), track (Duo.cs:596, LegLengthM) | duo (MainWindow.Startup.cs:1008), playersCount (Duo.cs:582), duoPlayers[i].Side/ProfileId/Name/BodyId/Measures/LegM/Scorer/LastScore/CoverageSum/CoverageCount/LostSinceSec (Duo.cs:584), profiles (MainWindow.Startup.cs:1016), remeasureProfileId (MainWindow.cs:287) | SaveProfiles (MainWindow.Profiles.cs:37 -> Profiles static), preGame.SetDuoHeader/SetProfiles/SetPlayersSwitch/Show (MainWindow.Startup.cs:994), ResetDuoLogin (MainWindow.Login.cs:97), DuoHeaderText, EnterAs (обёртка -> login.EnterAs), ShowPreGame (MainWindow.Login.cs:94) |
| DuoHeaderText | Duo.cs:526-541 | duoPlayers[0].Name, duoPlayers[1].Name (Duo.cs:584) | нет | нет |
| FillDemoPlayer | Duo.cs:544-562 | track.LegLengthM (Duo.cs:596), profile (параметр) | duoPlayers[index] (все поля, Duo.cs:584) | нет |
| DemoDuoMatch | Duo.cs:434-463 | profiles.Profiles (MainWindow.Startup.cs:1016), duoDemoMatchKind (MainWindow.cs:345) | нет | ProfileMatcher (static), ProfileMatch (тип) |

Чистые: DuoHeaderText, FillDemoPlayer, DemoDuoMatch (входы: список профилей + kind), PlayerKnownBuilds-стиль. EnterDuo упирается в хранилище профилей (чтение+запись profiles, SaveProfiles) и preGame.

### C2. Попытка вдвоём

Члены: PlayerBySide (Duo.cs:59), DuoAttemptOn (Duo.cs:73), FindPlayerByBody (Duo.cs:92), OtherPlayer (Duo.cs:111), StartDuoAttempt (Duo.cs:123), UpdateLiveDuo (Duo.cs:172).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| PlayerBySide | Duo.cs:59-70 | duoPlayers (Duo.cs:584) | нет | нет |
| DuoAttemptOn | Duo.cs:73 | duo (MainWindow.Startup.cs:1008), playersCount (Duo.cs:582) | нет | нет |
| FindPlayerByBody | Duo.cs:92-108 | duoPlayers (Duo.cs:584) | нет | нет |
| OtherPlayer | Duo.cs:111 | duoPlayers (Duo.cs:584) | нет | нет |
| StartDuoAttempt | Duo.cs:123-162 | attemptSlots (Duo.cs:587), duoPlayers (Duo.cs:584), track (Duo.cs:596), trialParams (MainWindow.cs:673) | duoPlayers[*].Side/BodyId/Scorer/LastScore/LastScoredT/CoverageSum/CoverageCount/AttemptOpen/LostSinceSec/LastFrame/LastComparison/Heading | AttemptBodySpots (обёртка Duo.cs:54 -> login), ClockSeconds (MainWindow.Startup.cs:914), FindPlayerByBody, OtherPlayer, TrialScorer (тип) |
| UpdateLiveDuo | Duo.cs:172-240 | session (MainWindow.Capture.cs:530), opts.NoSensor (MainWindow.Startup.cs:991), attemptSlots (Duo.cs:587), duoPlayers (Duo.cs:584), track (Duo.cs:596), previewMode (MainWindow.Play.cs:60), referenceGroundShift (MainWindow.cs:409), DuoDemoLagSec (MainWindow.cs:391, const), session.TryGetUser | duoPlayers[run].LastFrame/LastComparison/LostSinceSec/Heading (Duo.cs:584) | AttemptBodySpots, CollectBodySpots (Duo.cs:44 -> LoginFeature static), PlayerBySide, DemoFrameOnFloor, StepUserBody (MainWindow.Play.cs:167), track.Sample |

Чистые: PlayerBySide, FindPlayerByBody, OtherPlayer, DuoAttemptOn (входы: массив + два флага), DemoFrameOnFloor (static, уже чистый). UpdateLiveDuo чист по данным, если подать: сессию/кадр или демо-кадры, t, previewMode, referenceGroundShift; мешают Session.TryGetUser и вызов StepUserBody (код игрока окна).

### C3. Раскладка и зоны

Члены: UpdateDuoLayout (Duo.cs:250), UpdateZones (Duo.cs:337), UpdateZoneSide (Duo.cs:368), DemoFrameOnFloor (Duo.cs:82).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| UpdateDuoLayout | Duo.cs:250-324 | DuoAttemptOn, uiMode (MainWindow.cs:601), videoPanel (Duo.cs:567), ghostPanel (Duo.cs:570), secondViewPanel (Duo.cs:573), duoCenter (Duo.cs:594), views (Duo.cs:595), duoViews (MainWindow.cs:361), videoOk (MainWindow.cs:701), hudPlate (MainWindow.cs:629), duoDividerLayer (MainWindow.cs:371), duoLeftDivider (MainWindow.cs:373), duoRightDivider (MainWindow.cs:375) | videoPanel/ghostPanel/secondViewPanel (родитель, Margin, Visibility), views.Visibility, duoViews.Visibility, duoLeftDivider/duoRightDivider (Canvas.SetLeft, Height) | game.SetDuoScreen/SetZoneScore (MainWindow.Input.cs:990), ApplyVideoLayout (MainWindow.Media.cs:32), zoneGhostLeft/Right.SetUser (MainWindow.cs:367/369), DuoLayout (static) |
| UpdateZones | Duo.cs:337-359 | DuoAttemptOn, track (Duo.cs:596), zoneGhostLeft/Right (MainWindow.cs:367/369), ghost.ScalePxPerM/FloorScreenY (Duo.cs:568), ghostLen (Duo.cs:597) | zoneGhostLeft/Right.SetLengths/SetReference | track.Sample, GhostCanvas.RootOf (static), UpdateZoneSide, CoverageOk (MainWindow.Solver.cs:44) |
| UpdateZoneSide | Duo.cs:368-428 | zoneGhost (параметр), mainArea (MainWindow.cs:355), ghost (Duo.cs:568), PlayerBySide, run.LastFrame/LastComparison/LastScore/Name/LostSinceSec (Duo.cs:584), CoverageOk (Solver.cs:44) | zoneGhost.SetUser/SetStaticView | ZoneProjection.ZoneScale/AxisCenterX (static), ZoneFrame (тип), game.SetZoneLost/SetZoneScore (MainWindow.Input.cs:990) |
| DemoFrameOnFloor | Duo.cs:82-88 | нет (static) | нет | конструктор CanonicalFrame |

Чистые: DemoFrameOnFloor; ядро UpdateZoneSide чисто при подаче (масштаб центра, пол, refRoot, ширина зоны, run-снимок) без WPF TranslatePoint (замена на предвычисленный сдвиг). UpdateDuoLayout почти целиком WPF-перекладка: чистого ядра нет, кроме вычисления по DuoLayout.Layout.

## MainWindow.Startup.cs (1026 строк)

### ApplyStartup: разбиение по шагам (строки 39-752)

| Шаг (строки) | Смысл | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| 41-52. Сцена комнаты | загрузка сцены при старте | opts.Regress/GameState (MainWindow.Startup.cs:991) | scenePath (MainWindow.cs:430), scene (MainWindow.Startup.cs:1012) | RepoRoot (MainWindow.Other.cs:38), SceneStore.Load (тип), journal.Note (MainWindow.cs:746), preGame.SetScene (MainWindow.Startup.cs:994) |
| 54-64. preGameState и playDirectly | разбор аргументов в локали | opts.GameState/Tour/Regress (Startup.cs:991), Options.PreGameShotStates (static) | локали preGameState (string?), playDirectly (bool) | нет |
| 65-68. Вход в ветку игры | гейт по opts.Ui/Regress | opts.Ui/Regress/GameState, playDirectly (локаль) | ritualDemo (MainWindow.Startup.cs:996) | SetUiMode (MainWindow.Input.cs:912) |
| 69-82. Каталог | загрузка каталога записей | opts.Regress/Seq | catalog (MainWindow.Startup.cs:1018) | RecordCatalog.Load/LoadGame/EnsureStats, StatsTable.Load (типы), RepoRoot |
| 83-112. Демо-хранилища | выбор хранилища профилей и история | preGameState/opts (Regress/Players/Seq), profilesPath (MainWindow.cs:578) | demoHistory (MainWindow.cs:685), profiles (MainWindow.Startup.cs:1016), appliedProfileId (MainWindow.cs:581) | DemoProfiles.Build (тип), ProfileStore.Load, DuoDemoProfiles (обёртка Duo.cs:52 -> LoginFeature static), preGame.SetProfiles/SetRecords (Startup.cs:994) |
| 113-139. Стартовые развилки | catalog-регрессия, duo-регрессия, players 2, ShowLogin | opts.Regress/Players, preGameState, entry (локаль), catalog | ritualDemo (Startup.cs:996), duoLoginDemo (MainWindow.Startup.cs:1010) | ShowLogin (MainWindow.Login.cs:96), StartDuoDemo (обёртка Duo.cs:50 -> login) |
| 140-186. Снимки ритуала | прогон демо-ритуала циклами | preGameState, profiles (Startup.cs:1016), RitualTimeoutLimitSec (MainWindow.cs:291), ritualLeader (MainWindow.cs:243), ritualDemoStand (Startup.cs:998), lastRitualState (Startup.cs:995) | ritualDemo/ritualDemoStand/ritualFrozen (Startup.cs:996-997), remeasureProfileId (MainWindow.cs:287) | ShowLogin, StepRitual (MainWindow.Ritual.cs:39 -> login) |
| 187-262. Снимки сцены и карточек | scene-check, login-suggest, record/camera | scene (Startup.cs:1012), profiles, RitualDemoLimitSec (Startup.cs:1004), viewCount (MainWindow.cs:219), secondViewCamera (MainWindow.cs:245) | scene (Startup.cs:1012), ritualDemo/ritualFrozen (Startup.cs:996-997), ritualMatch (MainWindow.cs:284), sceneCheckActive и пр. через StartSceneCheck | StartSceneCheck (MainWindow.SceneCheck.cs:30), preGame.SetScene/Show/SetSceneCheckNoScreen/SetRitual/Show(TurnPage), OpenRecord (MainWindow.Card.cs:33), StepRitual |
| 246-313. Снимки duo | record-card-duo, game-duo*, login-duo* | entry, preGameState, duoRitualState (MainWindow.cs:312), duoRitualFinished (MainWindow.cs:325), mediaOk (MainWindow.cs:699), ritualLeader (MainWindow.cs:243) | duoLoginDemo (Startup.cs:1010), duoDemoMatchKind (MainWindow.cs:345), LoginDemoPeople (MainWindow.cs:1386), ritualFrozen (Startup.cs:997) | StartDuoDemo, OpenRecord, LoadRecord (MainWindow.Card.cs:38), ShowPreGame (MainWindow.Login.cs:94), WaitFor (Regression/Drivers.cs:120), SendKey (Regression/Drivers.cs:124), SetDuoDemoRightBody (Duo.cs:51), SetViewCount (MainWindow.Views.cs:49), StepRitualDuo (MainWindow.Ritual.cs:40), UpdateLoginMode (MainWindow.Login.cs:100) |
| 367-418. Снимки обучения и профилей | tutorial-*, measures, profile/history | preGameState | нет полей окна | preGame.Show/OpenProfileEdit/OpenProfileColours/OpenProfileDelete (Startup.cs:994), EnsureHistory (MainWindow.Journal.cs:205), preGame.TurnPage |
| 419-568. Сетка экранов (switch) | library*, main-menu, settings, scene-*, styles* и др. | preGameState, scene (Startup.cs:1012), SceneSetupTargets (MainWindow.cs:470) | scene (Startup.cs:1012), sceneSetupCenterX/Z (MainWindow.cs:524/527) | preGame.SetClass/ShowLastPage/Show/TurnPage/TurnStylesPage/SetScene/OpenSecondRow/SetViewsState, StartSceneSetup/GoSceneSetupNext/GoSceneSetupReady/BeginSceneSetupPlace/UpdateSceneSetupPlaceHint/ShowSceneSetupDone (MainWindow.SceneSetup.cs:69-84), DriveSceneSetupLowShot (SceneSetup.cs:81), DemoSceneParams (MainWindow.SceneCheck.cs:28), UpdateRitual (MainWindow.Login.cs:98), StepRitual/StepRitualDuo |
| 570-655. Показ экранов и демо-лучи | ShowPreGame, подведение руки, заморозки часов | preGameState, shell (MainWindow.Input.cs:1028), preGame.SceneCheckViewRect (Startup.cs:994), SceneCheckPoints (MainWindow.cs:443), SceneSetupTargets (MainWindow.cs:470) | gesturesFrozen (MainWindow.Startup.cs:1013), voiceFrozen (MainWindow.cs:575) | ShowPreGame, ApplyGestureShot/ApplyTutorialShot (Shots/GameShots.cs:31/40), DriveGestures/GesturePointAt (Regression/Drivers.cs), preGame.SetPageIndicator/SetVoice, shell.UpdateLayout |
| 657-687. Регрессии и сенсор | pregame/catalog/duo/capture регрессии, старт сенсора | opts.Regress/NoSensor | wantRunning (MainWindow.Capture.cs:532) | RunPreGameRegression (Regression/PreGameRegression.cs:41), RunCatalogRegression (Regression/CatalogRegression.cs:38), RunDuoRegression (Regression/DuoRegression.cs:46), StartAsync (MainWindow.Capture.cs:375), RunCaptureRegression (Regression/CaptureRegression.cs:68) |
| 689-698. Полный экран и снимок | финал ветки игры | preGameState/opts.Regress/opts.ShotPath/opts.FullScreen | нет | ApplyFullScreen (MainWindow.Settings.cs:33), ShotIfRequested (Shots/GameScreenShots.cs:31 через GameShots.cs:44) |
| 701-751. Прямой старт игры | ступень Play без экранов до игры | opts.Ui/GameState/Seq/NoSensor/Regress/Tour/FullScreen, mode (MainWindow.cs:698), videoOk (MainWindow.cs:701) | stopPoseDemoFrame (MainWindow.cs:728), wantRunning (MainWindow.Capture.cs:532) | SetUiMode (Input.cs:912), LoadRecord (Card.cs:38), StopPoseDemo.Pose (тип), StartAsync (Capture.cs:375), SetStatus, RunMediaRegression (Regression/MediaRegression.cs:50), RunUiRegression (Regression/UiRegression.cs:69), RunMusicRegression (Regression/MusicRegression.cs:53), RunTourAsync (Shots/TourRunner.cs:48), ApplyFullScreen, ShotIfRequested |

Локали ApplyStartup, переживающие границу шагов: preGameState (string?, шаг 54, читается в шагах 65-698), playDirectly (bool, шаг 61-64, читается в шаге 65), entry (RecordEntry?, шаг 111, читается в шагах 113-313 и ветке record*), catalog и profiles здесь поля, не локали. sceneAtStart (шаг 48) за границу шага 1 не выходит.

### A1. Старт из аргументов

Состав: шаги 41-52 (сцена), 54-64 (локали), 701-751 (прямой старт), 657-687 частично (регрессии). Полная таблица выше. Ключевые члены: opts (Startup.cs:991), scene (Startup.cs:1012), scenePath (MainWindow.cs:430), mode (MainWindow.cs:698), stopPoseDemoFrame (MainWindow.cs:728), wantRunning (Capture.cs:532), journal (MainWindow.cs:746), preGame (Startup.cs:994), catalog (Startup.cs:1018).

### A2. Демо-хранилища и состояния снимков

Состав: шаги 69-112 (каталог, demoHistory, profiles) и 113-568 (лестница preGameState). Ключевые члены: catalog (Startup.cs:1018), demoHistory (MainWindow.cs:685), profiles (Startup.cs:1016), appliedProfileId (MainWindow.cs:581), profilesPath (MainWindow.cs:578), ritualDemo/ritualDemoStand/ritualFrozen (Startup.cs:996-998), duoLoginDemo (Startup.cs:1010), duoDemoMatchKind (MainWindow.cs:345), LoginDemoPeople (MainWindow.cs:1386), ritualMatch (MainWindow.cs:284), remeasureProfileId (MainWindow.cs:287), lastRitualState (Startup.cs:995), duoRitualState (MainWindow.cs:312), duoRitualFinished (MainWindow.cs:325), ritualLeader (MainWindow.cs:243), sceneSetupCenterX/Z (MainWindow.cs:524/527), gesturesFrozen (Startup.cs:1013), voiceFrozen (MainWindow.cs:575), viewCount (MainWindow.cs:219), secondViewCamera (MainWindow.cs:245), mediaOk (MainWindow.cs:699), shell (MainWindow.Input.cs:1028).

### A3. Старт ритуала и экранов до игры

Это подмножество A2: шаги 140-186 (прогоны ритуала), 202-225, 314-366, 570-655 (показ экранов, демо-лучи, заморозки), 657-673 (регрессии pregame, catalog, duo), 675-698 (сенсор, capture, полный экран, снимок). Отдельных членов сверх перечисленных в A2 не имеет.

### A4. Часы и тик

Члены: OnTick (Startup.cs:755), TickCore (Startup.cs:769), SceneDt (Startup.cs:881), ClockSeconds (Startup.cs:914), GuardRestartClock (Startup.cs:953), LoadCamRoot (Startup.cs:857), RestartDiag (Startup.cs:893); поля tick (Startup.cs:1023), sceneLastTickUtc (Startup.cs:1014), lastVideoSeconds (Startup.cs:1024), restartClockStartUtc (Startup.cs:992).

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| OnTick | Startup.cs:755-766 | journal (MainWindow.cs:746) | нет | TickCore |
| SceneDt | Startup.cs:881-887 | sceneLastTickUtc (Startup.cs:1014) | sceneLastTickUtc (Startup.cs:1014) | нет |
| ClockSeconds | Startup.cs:914-941 | startGate (MainWindow.Play.cs:64), mediaOk (MainWindow.cs:699), fallbackClock (MainWindow.cs:640), switchingCamera (MainWindow.cs:724), musicEnded (MainWindow.cs:717), musicEndSeconds (MainWindow.cs:718), musicTailClock (MainWindow.cs:719), media.Position (MainWindow.cs:175) | lastVideoSeconds (Startup.cs:1024) | нет |
| GuardRestartClock | Startup.cs:953-988 | mediaOk/videoOk (MainWindow.cs:699/701), switchingCamera (MainWindow.cs:724), musicEnded (MainWindow.cs:717), restartClockGuardUtc (MainWindow.cs:209), restartClockStartUtc (Startup.cs:992), speedFactor (MainWindow.Input.cs:1029), media.Position (MainWindow.cs:175) | media.Position (MainWindow.cs:175), restartClockStartUtc (Startup.cs:992), restartClockFixes (MainWindow.cs:210) | RestartDiag (Startup.cs:893) |
| LoadCamRoot | Startup.cs:857-874 | нет | нет | TrialData.LoadCameras (тип), SetStatus (MainWindow.Card.cs:32) |
| RestartDiag | Startup.cs:893-904 | RestartDiagActive (MainWindow.cs:1410), restartDiagLines (MainWindow.cs:207), restartDiagRun (MainWindow.cs:208), restartDiagClock (MainWindow.cs:206) | restartDiagLines.Add (MainWindow.cs:207) | нет |

TickCore (Startup.cs:769-847) зовёт, по порядку кода: GuardRestartClock, WatchTrialSession (Capture.cs:246), UpdateReplayDebug (Capture.cs:357), SnapshotCapturePlane (Solver.cs:176), UpdateFloor (Scene3d.cs:26), RecalcFloor (Scene3d.cs:24, каждый 30-й тик), UpdatePlayerPicker (Capture.cs:79), JournalSensor (Journal.cs:102), TrackSpeedSound (Media.cs:37), UpdateSecondView (Views.cs:48), UpdateScene (Scene3d.cs:27), UpdateRitual (Login.cs:98), UpdateGestures (Input.cs:42), SceneDt, StepSceneCheck (SceneCheck.cs:31), StepSceneSetup (SceneSetup.cs:84), UpdateScene3d (SceneSetup.cs:86), StepTutorial (Tutorial.cs:32), TutorialDt (Tutorial.cs:29), UpdateVoice (Input.cs:679), UpdateDuoLayout (Duo.cs:250), UpdateVideoFrame (Play.cs:163), FinishPlayback (Play.cs:195), ghost.SetReference (Duo.cs:568), secondGhost.SetReference/SetFrame (MainWindow.cs:257), UpdateLive (Play.cs:165), UpdateStopPoseTick (PlayGate.cs:41), UpdateStartGateTick (PlayGate.cs:59), UpdateZones (Duo.cs:337), UpdateHud/UpdateGameChrome (Play.cs:175/177, каждый 6-й тик). Читает поля: tick (Startup.cs:1023, инкремент), mode (MainWindow.cs:698), track (Duo.cs:596), mediaOk/videoOk (MainWindow.cs:699/701), paused (Play.cs:59), finalShown (Play.cs:62), previewMode (Play.cs:60), secondGhost.Visibility (MainWindow.cs:257).

Ветки TickCore (по факту кода):
1. Безусловное начало (771-786): сторожа, отладка, снимок плоскости, пол, пикер, журнал, звук, второй вид.
2. Ветка mode == AppMode.Scene (788-792): UpdateScene, return. Ветвления по полю stage (MainWindow.Input.cs:1024) в TickCore нет, не подтвердил.
3. Экраны до игры (794-802): ритуал, жесты, SceneDt, проверки и настройка сцены, 3D, обучение, голос, раскладка duo.
4. Ветка track == null (803-807): UpdateVideoFrame(ClockSeconds()), return.
5. Ветка трека (809-846): FinishPlayback при mediaOk && !videoOk && !paused && !finalShown и конце трека; UpdateVideoFrame, ghost.SetReference, secondGhost (если видим), UpdateLive, UpdateStopPoseTick, UpdateStartGateTick, UpdateZones (если !previewMode), UpdateHud/UpdateGameChrome.

### Локали ApplyStartup, переживающие границу шагов

| Локаль | Тип | Объявлена | Читается |
|---|---|---|---|
| preGameState | string? | Startup.cs:57-60 (шаг 54-64) | шаги 65-698: гейт ветки, все лестницы состояний, ShowPreGame, заморозки |
| playDirectly | bool | Startup.cs:61-64 | Startup.cs:65 (гейт ветки игры) |
| entry | RecordEntry? | Startup.cs:111 (шаг 83-112) | шаги 113-313: ветки record*, camera-view*, preview*, game-duo*, record-duo |
| mediaReady | bool | Startup.cs:302 (ветка game-duo) | там же (WaitFor), за ветку не выходит |

## Предложения выноса

### D1. SceneSetupSolver (Tools/PlayerTrial/Solver/SceneSetupSolver.cs или Features/SceneSetupSolver.cs)
Поверхность: ISceneSetupSolverHost { sceneSetupDiagonal, sceneSetupPlace, sceneSetupRound, sceneSetupPassAims, sceneSetupCenterSamples, sceneSetupSolved, sceneSetupLastMeanM, sceneSetupActing, sceneSetupCenterX, sceneSetupCenterZ, journal, SceneCheckTolM } и ISceneSetupSolverOutput { EmitSceneSolved(outcome) } вместо preGameFlow, SaveScene вместо прямого вызова. Чистое ядро уже есть: сбор и среднее по показам (ScreenSolver), SolveByTargets. Мешает: journal?.Note и SayDebug внутри, scene.WithDiagonal().WithScreen().WithCheck() запись в поле scene, константы SceneSetupFeature.
Чистые шаги D1/D2: CoverageOk, PoseScore01, SnapshotCapturePlane (входы параметрами), среднее отклонения. TrackCaptureGestures чист при подаче (sec, pose, plane, w, h, lastSec) и возврате списка строк/сэмплов; мешает captureSync/lock и NearestPoseForGestures.

### B1. PlayerSelection (DanceLab.Core/Play уже содержит PlayerPicker, CapturePeople, PlayerKnownBuilds)
Остаток в окне: UpdatePlayerPicker. Поверхность: IPlayerPickerHost { session (Latest, TryGetUser, TrackerId, Elapsed), playerPickerFeed, ritualDemo, floorYm } и выходы: PlayerId -> gesturePersonId, session.FaceBodyId, NewcomerId -> ReturnToStart. Чистые: KnownBuilds, CollectPeople, NearestUserId, IndexOfTracker (уже вынесены). Мешает: запись gesturePersonId и s.FaceBodyId, вызов ReturnToStart внутри тика.

### B2. ReplayClock (класс с replayFirstUs/replayLastUs/replayClockSync/lastReplayDebugTicks)
Поверхность: AcceptFrame(deviceTimeUs), Reset(), Sec. UpdateReplayDebug требует session, opts.Replay и SetStatus: оставить в окне либо подать делегат status. Чистые: ReplaySec, TrackReplayFrame.

### B3. SensorSessionController (Features/SensorSessionController.cs)
Поверхность: ISensorHost { session, busy, wantRunning, recorder, trackerBox, sensorButton, recordButton, preGame.SetSensor, SelectedKey, opts, journal } и IFeedback { SetStatus }. Мешает: async, подписки Source.FrameReceived на окно-делегаты (TrackFloorY, TrackReplayFrame, lastSensorFrameUtc), StopNow (это закрытие окна: таймеры, media2, журнал, advisor) не переносить.

### C1. DuoLoginEntry (частично уже в LoginFeature)
Остаток: EnterDuo, DuoHeaderText, FillDemoPlayer, DemoDuoMatch и данные duoPlayers. Поверхность: IDuoEntryHost { duoSlotProfiles, duoRitualMeasures, loginSlots, track, profiles (чтение/запись + SaveProfiles), remeasureProfileId, playersCount, duo } и IDuoEntryView { preGame (SetDuoHeader, SetProfiles, SetPlayersSwitch, Show) }. Чистые: DuoHeaderText, FillDemoPlayer, DemoDuoMatch (входы: список профилей, kind), DuoDemoProfiles уже в LoginFeature. Мешает: EnterDuo пишет profiles и зовёт SaveProfiles + preGame + EnterAs/ResetDuoLogin (login).

### C2. DuoAttemptRunner (Features/DuoAttemptRunner.cs)
Данные: duoPlayers, attemptSlots. Поверхность: IDuoAttemptHost { session, opts.NoSensor, track, previewMode, referenceGroundShift, DuoDemoLagSec, trialParams, ClockSeconds } и IDuoAttemptView { StepUserBody-делегат или IPlayerBodyRunner, AttemptBodySpots-делегат }. Чистые: PlayerBySide, FindPlayerByBody, OtherPlayer, DuoAttemptOn, DemoFrameOnFloor; UpdateLiveDuo сводится к чистому ядру (входы: spots, t, демо-кадры; выход: записи в run), мешают session.TryGetUser и StepUserBody.

### C3. DuoZoneLayout (вид) + чистое ядро зоны
UpdateDuoLayout: I<Имя>View { views, duoViews, duoCenter, videoPanel, ghostPanel, secondViewPanel, hudPlate, duoLeftDivider/duoRightDivider/duoDividerLayer } и I<Имя>Host { uiMode, videoOk, game.SetDuoScreen/SetZoneScore, ApplyVideoLayout, DuoAttemptOn }: это чисто видовая перекладка, кандидат во второй вид-класс по образцу DuoScreenView.cs. UpdateZones/UpdateZoneSide: чистое ядро (масштаб, пол, ось, подсказка, процент) при подаче снимков; мешает TranslatePoint (сдвиг верха холста): передавать числом; CoverageOk тянется из D1 (trialParams).

### A4. TrackClock (ClockSeconds + GuardRestartClock + RestartDiag)
Данные: restartState (MainWindow.cs:205), mediaOk/videoOk/switchingCamera/musicEnded/musicEndSeconds/musicTailClock/speedFactor/lastVideoSeconds/startGate/media. Поверхность: I<Имя>Host { перечисленное } или перенос полей в RestartState/MediaState и передача снимка состояния. Чистые: SceneDt (после выноса sceneLastTickUtc), RestartDiag (входы: active, run, clock), LoadCamRoot (уже чистый, кроме SetStatus). GuardRestartClock мешает media.Position (запись в MediaElement) и RestartDiagActive (opts.Regress).

### A1-A3. ApplyStartup: шаги как типы
По образцу SceneSetupStartSteps.cs: каждый шаг таблицы выше как отдельный тип с узкой поверхностью. Чистые: шаг 54-64 (входы opts, выходы preGameState/playDirectly), шаг 83-112 минус preGame (выбор хранилища: входы preGameState/opts, выходы demoHistory/profiles/appliedProfileId; ProfileStore.Load/DemoProfiles.Build чистые). Шаг 41-52 чист минус journal/preGame.SetScene. Лестница состояний снимков (113-568) и демо-лучи (570-655) зависят от preGame и десятков методов окна: вынос по кускам (например, ScreensForPreGameState -> PreGameScreen), полностью чистым не станет.

## Порядок выносов

1. Независимые, можно в любом порядке: B2 ReplayClock; D2 чистые хелперы (CoverageOk/PoseScore01 уже статические методы поля trialParams); C2 чистые хелперы (PlayerBySide и др.); C1 чистые хелперы (DuoHeaderText/FillDemoPlayer/DemoDuoMatch); A4 SceneDt/RestartDiag/LoadCamRoot.
2. Требуют порядка: B1 UpdatePlayerPicker после B2 (использует ReplaySec? нет, использует session; независим): фактически B1 зависит только от B3 (session), поэтому: сначала B3 SensorSessionController (даёт ISensorHost и session-поверхность), затем B1 и D1/D2 TrackCaptureGestures (нужен ReplaySec из B2 и NearestPoseForGestures из Input).
3. D1 SceneSetupSolver перед A2/A3: лестница состояний снимков зовёт StartSceneSetup/GoSceneSetupNext/... (SceneSetupFeature) и решатель через шаги; вынос решателя не ломает лестницу, но новый StatusHost должен появиться до переноса шагов сцены.
4. C3 UpdateDuoLayout после C2 (читает DuoAttemptOn) и после стабилизации duoPlayers; UpdateZones/UpdateZoneSide после C2 (читают run.LastFrame/LastComparison).
5. A1-A3 ApplyStartup: шаги выносить после смежных фич (B3 для StartAsync-вызовов, C1 для StartDuoDemo/EnterDuo, D1 для шагов сцены), иначе поверхности шагов тащат целиком окно.

## Неверно/неточно в брифе

- Числа строк устарели: MainWindow.Startup.cs 1026 (не 754), MainWindow.Capture.cs 552 (не 420), MainWindow.Duo.cs 599 (не 428), MainWindow.Solver.cs 285 (не 209). Группы по именам методов найдены все.
- "Ветки TickCore по ступеням Stage": ветвление в TickCore по mode == AppMode.Scene и по track == null; поле stage (MainWindow.Input.cs:1024) в TickCore не читается, не подтвердил.
- preGameFlow отнесён в брифе к D2, реально используется только SolveSceneSetup (D1): Solver.cs:99,148,160,166,170.
- ApplyStartup 715 строк в брифе: фактически 39-752 (714 строк), совпадает по порядку.

## Пропущено

- Полный список членов для UpdateGestures, UpdateRitual, StepUserBody, UpdateLive и прочих вызываемых методов вне 12 групп не собирался (вне брифа).
- tests/DanceLab.View.Tests не смотрел: бриф требует таблицы по коду окна, тестовые поверхности уже видны по комментариям internal в членах.
- PreGameFlow (Flow/PreGameFlow.cs:22) не разбирал глубже: достаточно факта, что фича получает события через preGameFlow.Emit.
