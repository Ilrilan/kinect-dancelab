# Разведка ex21: состав AttemptFeature.cs и таблицы зависимостей

Файл tools/player_trial/Features/AttemptFeature.cs: 1024 строки файла, 577 строк кода.
Смежные сущности уже вынесены: Attempt/AttemptPlayback.cs, Attempt/AttemptRestart.cs,
Features/VideoFrameStep.cs, Features/UserBodyDisplay.cs, Features/PauseScreensOps.cs,
Features/FinalOverlay.cs, Attempt/StopPoseWatcher.cs, Attempt/StartGateWatcher.cs,
Attempt/AttemptFlags.cs, Attempt/UserBodyStep.cs, Attempt/HudTexts.cs.

## 1. Секции файла

Строки файла | Секция | Строк кода (оценка) | Члены
1-19 | шапка: док-комментарий класса, 12 using | 12 | нет
30-55 | поля-зависимости | 26 | 24 поля (host, game, flow, journal, restartState, carrierState, media, media2, speedMedia, follower, playerPicker, soloBody, duoPlayers, stopPoseTrackers, stopPoseParams, stopPose, startGateWatcher, countdownTimer, 6 фабрик чужих фич)
57-101 | переадресации к хосту и держателям (заголовок "члены окна вне области") | 43 | 27 свойств + 16 методов-переадресаций
103-106 | личное состояние соло (soloBody) | 3 | 3 свойства (scorer, lastScore, userHeading)
108-115 | состояние области | 5 | 1 поле state (PlayState) + 4 переадресации (lastUserSeen, livePose01, livePoseValid, ghostLen)
117-127 | переэкспорт флагов хода (AttemptFlags, AttemptState) | 9 | 9 внутренних свойств (Paused, PreviewMode, CountdownRemaining, ResumeCountdown, StopPoseRollback, StartGate, FinalShown, PauseMenuOpen, StopPoseStartClock)
129-142 | поля уже вынесенных сущностей | 8 | 7 полей (playback, flags, restart, videoFrame, userDisplay, pauseScreens, finalOverlay)
144-200 | конструктор | 55 | 1 конструктор, 23 параметра, сборка 8 сущностей
202-209 | ленивые поверхности чужих фич | 6 | 6 свойств (Card, Media, History, Login, Views, Scene)
211-218 | шаг кадра видео | 2 | 2 метода (StepVideoFrame, UpdateVideoFrame)
220-323 | живой пользователь | 47 | 5 методов (UpdateLive 63 файла, StepUserBody 7, FollowSoloCalibration 1, ResetUserDisplay 1, ResetBodyCalibration 1)
326-364 | HUD и игровой экран | 9 | 3 метода (UpdateHud 7, UpdateGameChrome 21, LegHudLine 2)
367-428 | экраны паузы: пересылки к pauseScreens | 13 | 13 методов, все однострочники
430-463 | StagePlay (постановка данных носителя по шагу) | 23 | 1 метод
466-566 | плей, пауза, конец носителя | 40 | 23 метода: 20 однострочников к playback, RestartFromEnd 4 строки, PauseByStopPose 8 строк
570-603 | старт попытки и отсчёт: входы | 21 | 7 методов: StartAttempt 12 строк, 6 однострочников к restart
606-668 | финал и рестарт: входы | 14 | 11 методов, все однострочники (к finalOverlay и restart)
670-747 | поза остановки | 57 | 6 методов: UpdateStopPoseTick 35, PreviewEndByPose 4, ResetStopPoseTrackers 6, RecomputeStopPoseIntervals 4, InReferenceStopPose 1, + doc
750-777 | условия-гарды строк автомата | 8 | 8 методов, все однострочники
780-851 | ожидание начальной позы | 50 | 3 метода: ResetStartGateHold 4, UpdateStartGateTick 44, CountdownRestart 1
853-949 | явные реализации IAttemptActions | 71 | 20 членов, из них 9 однострочников-повторов
951-975 | явные реализации IPlaybackOwner (для AttemptPlayback) | 23 | 23 члена, все однострочники
977-1022 | явные реализации IRestartOwner (для AttemptRestart) | 41 | 41 член, все однострочники

Сумма по секциям около 577, расхождение от округления.

## 2. Группы методов: что читает, что пишет, что зовёт

Метка "хост" означает одноимённый член окна через IAttemptHost или его пересылку из строк 57-101.

### Г1. Старт попытки и рестарт (входы)

Метод | Строки | Читает | Пишет | Зовёт
StartAttempt | 575-586 | StartGateWanted | нет | flow.NoteProgram (IAttemptFlow, чужой тип), StartHeld, Start
Start | 589 | нет | нет | restart.Start (сущность AttemptRestart)
StartHeld | 593 | нет | нет | restart.StartHeld
RestartFromZero | 653 | нет | нет | restart.RestartFromZero
Restart | 656 | нет | нет | restart.Restart
RestartHeld | 659 | нет | нет | restart.RestartHeld
RestartCountdown | 662 | нет | нет | restart.RestartCountdown
RestartFromZeroCore (private) | 668 | нет | нет | restart.RestartFromZeroCore
RestartFromEnd | 520-524 | нет | нет | playback.ResumePrep, restart.Restart
PreviewCountdownEnd | 597 | нет | нет | restart.PreviewCountdownEnd

### Г2. Отсчёт

Метод | Строки | Читает | Пишет | Зовёт
CountdownTickStep | 600 | нет | нет | restart.CountdownTickStep
CountdownEnd | 603 | нет | нет | restart.CountdownEnd
CountdownRestart | 851 | нет | нет | restart.CountdownRestart
CountdownRunning | 758 | countdownTimer.IsEnabled (поле) | нет | нет
CountdownNotLastTick | 762 | countdownRemaining (state) | нет | нет

### Г3. Ожидание начальной позы

Метод | Строки | Читает | Пишет | Зовёт
StartGateWanted | 754 | session (хост), demoInput.StartGateSessionDemo (хост), demoInput.StartGateDemoFrame (хост) | нет | нет
ResetStartGateHold | 781-784 | нет | нет | startGateWatcher.Reset (сущность StartGateWatcher)
UpdateStartGateTick | 799-842 | flags.StartGate, track (хост), demoInput.StartGateDemoFrame (хост), DuoAttemptOn (хост), duoPlayers[i].LastFrame и .Name, soloBody.LastFrame, trialParams.DeadZone (хост), tuning.HoldSec (хост) | startGateWatcher.TickFrames, TickNames | startGateWatcher.Update, game.SetStartGateHint, game.ShowStartGate, game.SetStartGateProgress (вид IAttemptView), flow.Emit(StartPoseHeld)

### Г4. Живой тик и тело игрока

Метод | Строки | Читает | Пишет | Зовёт
UpdateLive | 225-287 | DuoAttemptOn (хост), session (хост), opts.NoSensor (хост), track (хост), scorer (soloBody), flags.PreviewMode, playerPicker.PlayerId (поле), s.Latest, s.TryGetUser | livePose01, livePoseValid, lastUserSeen (state) | UpdateLiveDuo (хост), ResetUserDisplay, StepUserBody, game.SetGhostUser (вид), CoverageOk (хост), PoseScore01 (хост), ProfileLegM (хост через Login)
StepUserBody | 301-307 | track (хост), flags.Paused, soloBody | нет | UserBodyStep.Step (чужой тип), CollectFloorSample (Scene), Scene.FloorYm, FollowSoloCalibration
FollowSoloCalibration (private) | 312 | нет | нет | userDisplay.FollowSoloCalibration
ResetUserDisplay | 318 | нет | нет | userDisplay.ResetUserDisplay
ResetBodyCalibration | 323 | нет | нет | userDisplay.ResetBodyCalibration
StepVideoFrame | 214 | нет | нет | videoFrame.Step (сущность VideoFrameStep)
UpdateVideoFrame | 218 | нет | нет | StepVideoFrame

### Г5. HUD и игровой экран

Метод | Строки | Читает | Пишет | Зовёт
UpdateHud | 326-332 | lastUserSeen, opts.NoSensor (хост), session (хост), FloorHudLine (Scene), lastScore (soloBody), flags.Paused, livePoseValid, livePose01 | нет | HudTexts.ShowHud (чужой тип), LegHudLine
UpdateGameChrome | 340-360 | uiMode (хост), mediaOk (carrierState), media.NaturalDuration (поле), track (хост), lastScore (soloBody), opts.NoSensor (хост), session (хост), flags.Paused, speedFactor (carrierState) | нет | HudTexts.ShowChrome (чужой тип)
LegHudLine | 363-364 | opts.NoSensor (хост), session (хост), soloBody.Calibration | нет | HudTexts.LegLine (чужой тип)

### Г6. Пауза и воспроизведение

Метод | Строки | Читает | Пишет | Зовёт
PlayOrResume | 472 | нет | нет | playback.PlayOrResume
SetPauseMenu | 479 | нет | нет | playback.SetPauseMenu
SetPauseMenuCore | 484 | нет | нет | playback.SetPauseMenuCore
ResumeFromPause | 496 | нет | нет | playback.ResumeFromPause
TogglePlay | 502 | нет | нет | playback.TogglePlay
Pause, Resume, ResumeTail, ResumeWithRollback | 506-515 | нет | нет | playback (те же методы)
PrepareEnd, PrepareEndTail, PrepareEndRestart, PrepareEndHalted | 527-536 | нет | нет | playback (те же методы)
UpdatePlayButton | 553 | нет | нет | playback.UpdatePlayButton
FinishPlayback | 564 | нет | нет | playback.FinishPlayback
AttemptFinish | 565 | нет | нет | playback.AttemptFinish
PreviewEndByCarrier | 566 | нет | нет | playback.PreviewEndByCarrier
PauseByStopPose | 541-548 | stopPose.HoldStartTrackSec (сущность), ClockSeconds (хост), Pos (Media) | state.StopPoseStartClock | ResetStopPoseTrackers, RestartDiag (хост), playback.PauseFromStopPose
StagePlay | 441-463 | step, stage (хост) | carrierState.Halted, countdownRemaining (state) | PlaySteps.CarrierHalted (чужой тип)

### Г7. Экраны паузы (все однострочники к сущности pauseScreens)

Метод | Строки | Читает | Пишет | Зовёт
RefreshPauseCameraScreens | 369 | нет | нет | pauseScreens.RefreshPauseCameraScreens
ClosePauseCameraScreens | 377 | нет | нет | pauseScreens.ClosePauseCameraScreens
ClosePauseCameraScreensCore (private) | 382 | нет | нет | pauseScreens.ClosePauseCameraScreensCore
PauseCameraOpen | 389 | нет | нет | pauseScreens.PauseCameraOpen
PauseAndOpenPauseCamera | 393 | нет | нет | pauseScreens.PauseAndOpenPauseCamera
PauseCameraClose | 397 | нет | нет | pauseScreens.PauseCameraClose
GameUi | 400 | нет | нет | pauseScreens.GameUi
CameraScreensOnPlay | 402 | нет | нет | pauseScreens.CameraScreensOnPlay
OpenPauseViewsScreen | 411 | нет | нет | pauseScreens.OpenPauseViewsScreen
ClosePauseViewsToCamera | 416 | нет | нет | pauseScreens.ClosePauseViewsToCamera
OpenPauseSecondRow | 420 | нет | нет | pauseScreens.OpenPauseSecondRow
OpenPauseMainRow | 424 | нет | нет | pauseScreens.OpenPauseMainRow
TurnPauseCameraPage | 428 | нет | нет | pauseScreens.TurnPauseCameraPage

### Г8. Итог и финальная карточка (все однострочники к сущности finalOverlay)

Метод | Строки | Читает | Пишет | Зовёт
ShowFinalOverlay | 617 | нет | нет | finalOverlay.ShowFinalOverlayByMode
ShowFinalOverlayByMode (private) | 622 | нет | нет | finalOverlay.ShowFinalOverlayByMode
FinalToTracks | 632 | нет | нет | finalOverlay.FinalToTracks
HideFinalOverlay | 639 | нет | нет | finalOverlay.HideFinalOverlayCore
HideFinalOverlayCore (private) | 643 | нет | нет | finalOverlay.HideFinalOverlayCore

### Г9. Поза остановки

Метод | Строки | Читает | Пишет | Зовёт
UpdateStopPoseTick | 679-713 | DuoAttemptOn (хост), duoPlayers[i].LastFrame, soloBody.LastFrame, track (хост), flags.Paused, flags.FinalShown, countdownRemaining (state), demoInput.StopPoseDemoFrame (хост), stopPose.TickFrames | stopPose.TickFrames | stopPose.Update (сущность StopPoseWatcher), flow.Emit(StopPoseFired), game.SetStopPoseHold (вид), GameChrome.StopPoseSecondsLeft (чужой тип), ResetStopPoseTrackers
PreviewEndByPose | 719-722 | нет | нет | EndPreview (Media), ClockSeconds (хост)
ResetStopPoseTrackers | 729-734 | нет | нет | stopPose.Reset, game.SetStopPoseHold (вид)
RecomputeStopPoseIntervals | 740-743 | track (хост), speedFactor (carrierState) | нет | stopPose.RecomputeIntervals
InReferenceStopPose | 747 | нет | нет | stopPose.InReferenceStopPose
StopPoseIntervals / SetStopPoseIntervals | 937-943 | нет | нет | stopPose.Intervals / stopPose.SetIntervals

### Г10. Условия-гарды строк автомата

Метод | Строки | Читает | Пишет | Зовёт
CarrierOpen | 765 | mediaOk (carrierState) | нет | нет
CarrierClosed | 768 | mediaOk (carrierState) | нет | нет
CarrierAtEnd | 771 | media.Position, media.NaturalDuration (поля) | нет | MediaQuirks.IsAtEnd (чужой тип)
MusicEnded | 774 | musicEnded (carrierState) | нет | нет
CarrierMoving | 777 | flags.Paused | нет | нет

### Г11. Показ и команды IAttemptActions (явные реализации, 853-949)

Метод | Строки | Читает | Пишет | Зовёт
IAttemptActions.CarrierHalted | 857 | carrierState.Halted | нет | нет
IAttemptActions.Hold | 858 | нет | carrierState.Halted | нет
ResetForNewRecord | 859-865 | нет | carrierState.Halted | SetPauseMenuCore, countdownTimer.Stop, ResetStopPoseTrackers
LeaveToPreGame | 867-874 | нет | нет | ResetStartGateHold, game.SetPreview (вид), SetPauseMenuCore, ClosePauseCameraScreensCore, countdownTimer.Stop
BeginPreview | 876-889 | нет | countdownRemaining (state) | flow.NoteProgram, HideFinalOverlayCore, SetPauseMenuCore, countdownTimer.Stop, game.SetCountdownOverlay, game.ShowCountdown, game.ShowPrepare, game.SetPreview (вид), ResetStopPoseTrackers, RestartFromZeroCore
PreviewEnded | 891-894 | нет | нет | game.SetPreview (вид)
ResumeOrHold | 896-905 | carrierState.Halted | carrierState.Halted | journal.Reason (поле journal)
HoldAtZero | 907-916 | flags.StartGate, carrierState.Halted | carrierState.Halted | journal.Reason
ApplyStepToCarrier | 918-923 | flags.Paused | carrierState.Halted | нет
Повторы входов: UpdatePlayButton, StartAttempt, HideFinalOverlay, RecomputeStopPoseIntervals, RestartFromZero, ClosePauseCameraScreens, ResetBodyCalibration | 927-949 | нет | нет | одноимённые внутренние методы

Голосовая фраза: отдельной группы в файле нет, не подтвердил. Комментарии (строки 629-632, 646): голосовые команды зовут FinalToTracks и RestartFromZero, отдельного кода голоса в файле нет.

## 3. Объём свойств-переадресаций

Блок | Строки файла | Строк кода | Адресат
Переадресации к хосту и держателям | 57-101 | 43 | host (20 членов), carrierState (12), state (4), Views (3), Scene (2), Login, Media, History, Card (по 1-2)
Личное состояние соло | 103-106 | 3 | soloBody
Состояние области | 112-115 | 4 | state, userDisplay
Переэкспорт флагов | 119-127 | 9 | flags, state
Ленивые поверхности чужих фич | 204-209 | 6 | cardFactory и другие фабрики
Явные IPlaybackOwner | 951-975 | 23 | attemptPlayback: читают mediaOk, media2Ok, videoOk, musicEnded, speedFactor, viewCount, uiMode, musicTailClock, хост.MenuHintText
Явные IRestartOwner | 977-1022 | 41 | attemptRestart: читают те же данные носителя плюс opts.Seq, opts.Regress, trialParams, countdownIndex, track, fallbackClock, restartState

Итого чистые переадресации: около 130 строк кода (130 однострочных членов).
С телами IAttemptActions (853-949, 71 строка) на пересылки и повторные входы уходит около 200 строк кода, примерно треть файла.

Кто из фичи читает переадресации к хосту (по телам методов):
session: UpdateLive, UpdateHud, UpdateGameChrome, LegHudLine, StartGateWanted
opts: UpdateLive, UpdateHud, UpdateGameChrome, LegHudLine, IRestartOwner.Seq и .Regress
track: UpdateLive, StepUserBody, UpdateStopPoseTick, UpdateStartGateTick, RecomputeStopPoseIntervals, UpdateGameChrome, IRestartOwner.Track
uiMode: UpdateGameChrome, IPlaybackOwner.UiMode, IRestartOwner.UiMode
DuoAttemptOn: UpdateLive, UpdateStopPoseTick, UpdateStartGateTick, IRestartOwner.DuoAttemptOn
CoverageOk: UpdateLive, конструктор (передаётся в StartGateWatcher)
PoseScore01: UpdateLive
ClockSeconds: PauseByStopPose, PreviewEndByPose, IPlaybackOwner, IRestartOwner
RestartDiag: PauseByStopPose, IPlaybackOwner, IRestartOwner
mediaOk: UpdateGameChrome, IPlaybackOwner, IRestartOwner
mediaOk/media2Ok/videoOk/musicEnded/speedFactor: IPlaybackOwner и IRestartOwner
demoInput: StartGateWanted, UpdateStopPoseTick, UpdateStartGateTick
trialParams: UpdateStartGateTick, IRestartOwner.TrialParams
tuning: UpdateStartGateTick
stage: StagePlay, конструктор (передаётся в PauseScreensOps)
currentCamera/viewCount/secondViewCamera (Views): videoFrame, IPlaybackOwner.ViewCount, IRestartOwner.ViewCount
ProfileLegM: UpdateLive
Pos/EndPreview: PauseByStopPose, PreviewEndByPose, IPlaybackOwner
AppendAttemptsForAll: IPlaybackOwner, IRestartOwner
AttemptPlayersText: IRestartOwner
BackToLibrary/SetStatus: конструктор (FinalOverlay), IRestartOwner.SetStatus
StartDuoAttempt/UpdateLiveDuo: UpdateLive, IRestartOwner
countdownIndex: IRestartOwner
musicTailClock/fallbackClock: IPlaybackOwner, IRestartOwner

## 4. Предложения выноса

Оценка остатка: сейчас 577 строк кода, цель не больше 200. Перенос одних тел даёт минус 250-300; чтобы уложиться, зовущих (окно, регрессии, чужие фичи) нужно перевести на новые сущности, тогда однострочные входы и часть переадресаций удаляются.

Вынос | Новый тип и файл | Поверхность | Чистые шаги | Что мешает | Строк кода уедет
1 | AttemptConditions, Features/AttemptConditions.cs | IAttemptConditionsHost: session, flags, carrierState-чтения, countdownTimer.IsEnabled, media | все 8 гардов кроме CarrierAtEnd (нужен MediaElement) | media (UI-тип) в CarrierAtEnd, можно передавать Position и Duration значениями | 10 тел + около 15 переадресаций
2 | AttemptLiveRun, Features/AttemptLiveRun.cs | IAttemptLiveHost: session, opts, track, DuoAttemptOn, UpdateLiveDuo, CoverageOk, PoseScore01, ProfileLegM; IAttemptView уже есть; PlayState и soloBody передать полями | StepUserBody уже чистый (UserBodyStep.Step); UpdateLive почти чистый, пишет только PlayState | флаги PreviewMode/Paused (AttemptFlags можно передать), захват лямбд () => track и () => sceneFactory() в конструкторе | около 70
3 | AttemptHudOps, Features/AttemptHudOps.cs | IAttemptHudHost: uiMode, mediaOk, media duration, track duration, lastScore, flags.Paused, speedFactor, state-чтения | LegHudLine чистая; UpdateHud и UpdateGameChrome считаются по данным | journal не нужен; game передаётся параметром в HudTexts уже | около 12
4 | AttemptStopPoseOps, Features/AttemptStopPoseOps.cs | IAttemptStopPoseHost: track, speedFactor, demoInput, duoPlayers, soloBody, flags, countdownRemaining; game; событие вместо flow.Emit(StopPoseFired) | InReferenceStopPose, RecomputeStopPoseIntervals чистые (StopPoseWatcher уже сущность) | flow.Emit внутри UpdateStopPoseTick: нужен делегат или интерфейс события; game.SetStopPoseHold | около 60 тел + около 20 переадресаций регрессий
5 | AttemptStartGateOps, Features/AttemptStartGateOps.cs | IAttemptStartGateHost: flags, track, demoInput, DuoAttemptOn, trialParams, tuning; game; событие вместо flow.Emit(StartPoseHeld) | стартовый кадр и подсказки считаются в StartGateWatcher, тик фичи только решает | flow.Emit, game-вызовы (3 метода вида), чтение duoPlayers/soloBody | около 55
6 | AttemptFlowCommands, Features/AttemptFlowCommands.cs | IAttemptCommandsHost: flow, carrierState, flags, countdownTimer, state; game; делегаты чужих ядер (RestartFromZeroCore, SetPauseMenuCore, HideFinalOverlayCore, ResetStopPoseTrackers, ClosePauseCameraScreensCore) | ResumeOrHold, HoldAtZero, ApplyStepToCarrier чистые по carrierState и flags | цепочка вызовов чужих ядер в BeginPreview (7 зовов), порядок операций значим | около 55
7 | Входы плей/рестарт/финал/экраны (47 однострочников) не выносить, а удалить: окно и тесты зовут playback, restart, finalOverlay, pauseScreens напрямую | не нужна | все тела уже в сущностях | ломает вызовы окна и регрессий, нужен отдельный шаг правки зовущих | около 60

Расчёт остатка после 1-6: 577 - (25 + 70 + 12 + 80 + 55 + 55) = около 280. После шага 7 (перевод зовущих): минус ещё около 60 однострочников и часть переадресаций к хосту, остаток около 180-200. Без шага 7 цель 200 не достигается.

## 5. Порядок выносов

Независимые: 1, 2, 3, 4, 5 можно делать в любом порядке, общих полей между ними нет (каждый берёт свои данные хоста и свою сущность).
Зависимые: 6 зовёт ядра 4 и 5 (ResetStopPoseTrackers, ResetStartGateHold) и ядра паузы (SetPauseMenuCore), поэтому после 4 и 5. Шаг 7 строго последним: перевод зовущих после того, как все сущности на месте.
Первый: 4 (AttemptStopPoseOps). Причина: наибольший выигрыш (около 80 строк с переадресациями), сущность StopPoseWatcher уже есть, тесты StopPose зовут 4 метода фичи, их входы сохраняются как пересылки или переводятся на сущность тем же шагом.
Запасной первый: 1 (AttemptConditions), если нужен быстрый малорисковый шаг без правки тестов.

## 6. Существующие тесты

Файл | Фактов | Читает у фичи
tests/DanceLab.View.Tests/AttemptFeatureTests.Actions.cs | 6 | CountdownRemaining, Paused, PreviewMode, ResumeCountdown, SetPauseMenu, StartGate
tests/DanceLab.View.Tests/AttemptFeatureTests.Countdown.cs | 3 | CountdownEnd, CountdownRemaining, FinalShown, Paused, PrepareEnd, RestartCountdown, ResumeCountdown, ShowFinalOverlay
tests/DanceLab.View.Tests/AttemptFeatureTests.DemoInput.cs | 3 | StartGateWanted
tests/DanceLab.View.Tests/AttemptFeatureTests.Final.cs | 3 | FinalShown, FinalToTracks, FinishPlayback, ShowFinalOverlay
tests/DanceLab.View.Tests/AttemptFeatureTests.Hud.cs | 2 | UpdateHud
tests/DanceLab.View.Tests/AttemptFeatureTests.PauseMenu.cs | 2 | ClosePauseCameraScreens, PauseMenuOpen, SetPauseMenu
tests/DanceLab.View.Tests/AttemptFeatureTests.PauseScreens.cs | 2 | CameraScreensOnPlay, PauseCameraOpen
tests/DanceLab.View.Tests/AttemptFeatureTests.PlayButton.cs | 1 | UpdatePlayButton
tests/DanceLab.View.Tests/AttemptFeatureTests.StartGate.cs | 1 | StartGateWanted
tests/DanceLab.View.Tests/AttemptFeatureTests.StopPose.cs | 3 | InReferenceStopPose, PauseByStopPose, RecomputeStopPoseIntervals, ResetStopPoseTrackers
AttemptFeatureTests.Helpers.cs | 0 | конструктор AttemptFeature (23 параметра) и хелпер CreateFeature
tests/DanceLab.View.Tests/AttemptStageTests.cs | 7 | Cou
tests/DanceLab.View.Tests/AttemptStepTests.cs | 7 | ClosePauseViewsToCamera, FinishPlayback, HideFinalOverlay, OpenPauseViewsScreen, PreviewEndByPose, RestartFromZero, ResumeFromPause, TogglePlay
tests/DanceLab.View.Tests/AttemptEventTests.cs | 4 | CountdownRemaining, CountdownRestart, PauseByStopPose, Paused, RestartFromZero, StartGate, StopPoseRollback, UpdateStartGateTick, UpdateStopPoseTick
tests/DanceLab.View.Tests/AttemptCarrierOpenReasonTests.cs | 2 | Paused
tests/DanceLab.View.Tests/AttemptProgramStepTests.cs | 9 | PauseMenuOpen, Paused, PreviewMode, SetPauseMenu, StartAttempt
tests/DanceLab.View.Tests/AttemptFinalModeTests.cs | 1 | FinishPlayback
tests/DanceLab.View.Tests/AttemptPauseScreensTests.cs | 9 | ClosePauseViewsToCamera, OpenPauseMainRow, OpenPauseSecondRow, OpenPauseViewsScreen, PauseAndOpenPauseCamera, PauseCameraClose, PauseCameraOpen, TurnPauseCameraPage
tests/DanceLab.View.Tests/AttemptPlaybackTests.Actions.cs | 8 | сущность AttemptPlayback, фичу не читает
tests/DanceLab.View.Tests/AttemptPlaybackTests.Finish.cs | 4 | сущность AttemptPlayback, фичу не читает
tests/DanceLab.View.Tests/AttemptPlaybackTests.PauseMenu.cs | 2 | сущность AttemptPlayback, фичу не читает
tests/DanceLab.View.Tests/AttemptPlaybackTests.PlayPause.cs | 3 | сущность AttemptPlayback, фичу не читает
tests/DanceLab.View.Tests/AttemptRestartTests.cs | 15 | сущность AttemptRestart, фичу не читает
tests/DanceLab.View.Tests/AttemptFinalizerTests.cs | 4 | сущность AttemptFinalizer, фичу не читает
tests/DanceLab.View.Tests/AttemptFlagsTests.cs | 5 | сущность AttemptFlags, фичу не читает
tests/DanceLab.View.Tests/AttemptFlowTests.cs | 2 | StubAttemptFlow, фичу не читает
Стабы без фактов: AttemptActionsStubs.cs, AttemptBodyStubs.cs, StubAttemptHost.cs, StubAttemptView.cs, StubAttemptFlow.cs, AttemptPlaybackTests.Helpers.cs.

Вывод для выносов: внутренние свойства Paused, PreviewMode, CountdownRemaining, ResumeCountdown, StopPoseRollback, StartGate, FinalShown, PauseMenuOpen, StopPoseStartClock (строки 119-127) читают 8 тестовых файлов, их надо сохранить у фичи или дать тот же переэкспорт сущностям. Входы UpdateHud, StartGateWanted, StagePlay, UpdateStartGateTick, UpdateStopPoseTick, PauseByStopPose и однострочники Г6-Г8 зовут тесты напрямую: при выносе сохранить имена входов у фичи (пересылки) или перевести тесты тем же шагом.
