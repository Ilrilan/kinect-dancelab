# T111f4, разведка: строки-мосты, их условия и внутренние шаги экранов (24.12.2026)

Назначение: факты для контракта T111f4 «внутренние шаги: последние мосты сняты» (`specs/player/trial-architecture.md`). Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026 на основной ветке после слияния задачи T111f5d2a4; ведущий принял отчёт как собрание фактов, сверка формулировок с кодом делается при написании контракта. Итог разведчика: 28 строк-мостов, все безусловные (условия в строках не заданы, путь решает код действия окна): 14 новых на 12 целей (Profile.Close повторён на трёх экранах) и 14 старых на 6 имён действий (LegacyHeadYes, LegacyHeadNo, LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor, LegacyTutorialShake). Реестр условий строк: 12 имён (AngleAvailable читает экран ракурсов, остальные относятся к ступени Play и оформлению окна). Внутренние шаги экранов в коде без строк у автомата: настройка сцены (7 стадий), быстрая проверка (3 точки), вход вдвоём (слоты, флаги, ответы), обучение (7 шагов), настройки (2 страницы). Не собрано разведчиком: писатели полей ProfileReturnScreen, editBack, editBackCloses, startGateSessionDemo, startGateDemoFrame; тела условий CountdownNotLastTick и SceneSetupAccuracyLowNodAllowed; показы экранов внутри тел действий экранов-вопросов. Ниже отчёт разведчика.

## Подтверждено

### A. Строки-мосты

Механика: `Bridge`, свойство `FlowEdge` (src/DanceLab.Core/Flow/FlowModel.cs:100-105); новые мосты строит `BridgeCell` (src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs:145-152), старые, `Row` с `Bridge = true` по приставке `Legacy` (src/DanceLab.Core/Flow/PlayerFlow.cs:58-61). Все 28 строк безусловные (guard = null); путь решает код действия.

14 новых мостов (BridgeCell):

| # | Цель (значение Targets) | Экран строки | Действие (регистрация) | Тело; возможные показы после |
|---|---|---|---|---|
| 1 | `Login.ThisIsMe` | Login | `EnterAsCurrentProfile`, MainWindow.Flow.Login.cs:108, тело 61-72 | ritualMatch.Profile != null → `EnterAs` (63-66) → ApplyProfiles(openLibrary:true) (Features/LoginFeature.cs:745) → TutorialDue → OpenTutorial, иначе Show(Menu) (Features/ProfilesFeature.cs:264-269) → OpenSceneCheckAfterLogin (LoginFeature.cs:746): Show(SceneCheck) при session!=null и экране Menu (Features/SceneCheckFeature.cs:370-377, 393); иначе remeasureProfileId=null, Show(Menu) (MainWindow.Flow.Login.cs:69-70) |
| 2 | `Duo.Play` | Login | `EnterDuo`, MainWindow.Flow.Login.cs:111, тело MainWindow.Duo.cs:471-521 | duoSlotProfiles[0]!=null → EnterAs(left) (MainWindow.Duo.cs:516) → как п.1; иначе Show(Menu)+ShowPreGame(true) (MainWindow.Duo.cs:519-521) |
| 3 | `Duo.Solo:<side>` | Login | `EnterSolo(side)`, MainWindow.Flow.Login.cs:112, тело Features/LoginFeature.cs:607-625 | profile!=null → EnterAs (LoginFeature.cs:615); иначе Show(Menu)+ShowPreGame(true) (LoginFeature.cs:620-623) |
| 4 | `Profile.Close` | Login | `CloseProfiles`, MainWindow.Flow.Profiles.cs:59, тело Features/ProfilesFeature.cs:295-303 | Show(Profile) при remeasureProfileId!=null, иначе Show(ProfileReturnScreen) (ProfilesFeature.cs:300-302) |
| 5 | `Profile.Close` | Profiles | то же (MainWindow.Flow.Profiles.cs:59) | то же (ProfilesFeature.cs:300-302) |
| 6 | `Profile.Select:<id>` | Profile | `SelectProfile`, MainWindow.Flow.Profiles.cs:61, тело ProfilesFeature.cs:197-234 | duoSlotChoosing is int → Show(Login) (ProfilesFeature.cs:203-215); иначе ApplyProfiles(openLibrary:true) (233) → Tutorial/Menu (264-269) |
| 7 | `Profile.Close` | ProfileEdit | то же (MainWindow.Flow.Profiles.cs:59) | ProfilesFeature.cs:300-302 |
| 8 | `Profile.Save` | ProfileEdit | `SaveProfile` → preGame.SaveEditorFromBand, MainWindow.Flow.Profiles.cs:78 → события ProfileCreated/ProfileEdited (40-41) → CreateProfile ProfilesFeature.cs:155-181 (duoSlotCreating → Show(Login) :170, иначе ApplyProfiles(true) :180); EditProfile 185-190 (ApplyProfiles(false)) |  |
| 9 | `Record.Start` | Record | `StartFromCard`, MainWindow.Flow.Record.cs:93, тело Features/RecordCardFeature.cs:364-389 | cardSeq пусто, ничего (365); PreviewOfferWanted → Show(PreviewOffer) (379); иначе ShowPreGame(false)+StartAttempt (385-386) → NoteProgram(WaitStartPose/Countdown) (Features/AttemptFeature.cs:681-691) |
| 10 | `Preview.Dance` | PreviewOffer | `DancePreview`, MainWindow.Flow.Record.cs:96, тело 77-81: ShowPreGame(false); StartAttempt() | те же NoteProgram (AttemptFeature.cs:683/688) |
| 11 | `PreviewDone.Dance` | PreviewDone | то же, MainWindow.Flow.Record.cs:97 | то же |
| 12 | `Tutorial.Skip` | Tutorial | `FinishTutorial`, MainWindow.Flow.Misc.cs:93, тело Features/TutorialFeature.cs:410-425 | Show(Menu) (TutorialFeature.cs:423), затем OpenSceneCheckAfterLogin (424) → Show(SceneCheck) (SceneCheckFeature.cs:370-377, 393) |
| 13 | `SceneCheck.Skipped` | SceneCheck | `SkipSceneCheck`, MainWindow.Flow.Scene.cs:96, тело SceneCheckFeature.cs:508-516 | Show(Menu) только при CurrentScreen==SceneCheck (513-515) |
| 14 | `SceneSetup.Finish` | SceneSetup | `FinishSceneSetupAtDone`, MainWindow.Flow.Scene.cs:108, тело 82-88 | только при sceneSetupActive && sceneSetupStage==Done (84) → FinishSceneSetup: Show(Menu) при CurrentScreen==SceneSetup (Features/SceneSetupFeature.cs:643-652) |

14 старых мостов (Legacy, PlayerFlow.Screens.cs):

| # | Команда | Экран | Строка | Действие | Возможные показы |
|---|---|---|---|---|---|
| 1-2 | Confirm / Cancel | Login | Screens.cs:21-22 | `LegacyHeadYes` / `LegacyHeadNo`, MainWindow.Input.cs:492-503; Yes: гейт кивка AccuracyLow (494-499), затем AnswerHead(true/false) → пара preGame.HeadAnswer (442-449) | решает пара HeadAnswer экрана: Login (PreGameChrome.Login.cs:536, 755, 778, 783, 792, 804, 810), SceneCheck (PreGameChrome.SceneCheck.cs:280: OpenSetup/Skip), SceneSetup (PreGameChrome.SceneSetup.cs:308, 320, 332, 351, 364), SceneParams (PreGameChrome.SceneParams.cs:141), Settings (PreGameChrome.Settings.cs:164: GoToMenu) |
| 3-4 | Confirm / Cancel | SceneCheck | Screens.cs:39-40 | те же LegacyHeadYes/No | то же |
| 5 | Confirm | SceneParams | Screens.cs:43 | LegacyHeadYes | то же |
| 6-7 | Confirm / Cancel | SceneSetup | Screens.cs:86-87 | те же | то же |
| 8-9 | Cancel / Back | Camera | Screens.cs:33-34 | `LegacyCameraRowBack`, MainWindow.Input.cs:511 → preGame.CameraRowBack (PreGameChrome.Camera.cs:46-58) | secondRowOpen → ряд меняется, экран тот же; иначе Show(Record) (PreGameChrome.Camera.cs:56) |
| 10-11 | Cancel / Back | Profiles | Screens.cs:53-54 | `LegacyCloseProfiles`, MainWindow.Input.cs:512 → preGame.GoBack() → case Profiles → ProfileClosed (PreGameChrome.Navigation.cs:294) → CloseProfiles (MainWindow.Flow.Profiles.cs:35) | Show(Profile) при remeasureProfileId, иначе Show(ProfileReturnScreen) (ProfilesFeature.cs:300-302) |
| 12-13 | Cancel / Back | ProfileEdit | Screens.cs:59-60 | `LegacyCancelEditor`, MainWindow.Input.cs:513 → GoBack() → case ProfileEdit → CancelEditor (PreGameChrome.Navigation.cs:300; тело PreGameChrome.Profiles.cs:954-964) | editBackCloses \|\| loginDuoCreateMode → ProfileClosed (956-960); иначе Show(editBack) (962-963) |
| 14 | Cancel | Tutorial | Screens.cs:83 | `LegacyTutorialShake`, MainWindow.Input.cs:504-510 | при tutorialOn && tutorialStep==Shake → NextTutorialStep() (шаг обучения, Show нет) |

### B. Поля/свойства за условиями пункта A

| Условие / поле | Тип, объявление | Кто пишет | Категория |
|---|---|---|---|
| ritualMatch.Profile | ProfileMatch, MainWindow.cs:375 (фича: LoginFeature.cs:90) | LoginFeature.cs:388 (ритуал), сброс 155, 294, 403 | выбор игрока |
| remeasureProfileId | string?, MainWindow.cs:381 (поле в ProfilesFeature) | MainWindow.Flow.Login.cs:78; сброс LoginFeature.cs:740, ProfilesFeature.cs:296 | выбор игрока (перезапись мерок) |
| duoSlotChoosing / duoSlotCreating | int?, MainWindow.Login.cs:75-76 | LoginFeature.cs:652 / 661; сброс LoginFeature.cs:185-186, ProfilesFeature.cs:158, 297-298 | вход вдвоём (слоты) |
| duoSlotProfiles | UserProfile?[], MainWindow.Login.cs:73 | ProfilesFeature.cs:209, 167; LoginFeature AcceptDuoSlot :633+ | вход вдвоём (места) |
| duoConfirmDeclined | bool, MainWindow.Login.cs:77 | MainWindow.Flow.Login.cs:92; сброс LoginFeature.cs:190, 280, 301 | вход вдвоём (ответ) |
| ProfileReturnScreen | PreGameScreen, PreGameChrome.cs:513 (= Records) | писателя не собрал | состояние экранов профилей |
| editBack / editBackCloses | PreGameScreen / bool, PreGameChrome.cs:550 / 554 | писателя не собрал; читает CancelEditor (PreGameChrome.Profiles.cs:956-963) | состояние редактора профиля |
| previewOfferShownSeq | string?, RecordCardFeature.cs:232 | RecordCardFeature.cs:377; читает 395 (PreviewOfferWanted) | результат попытки (первое прохождение) |
| StartGateWanted | method, AttemptFeature.cs:914: session!=null \|\| startGateSessionDemo \|\| startGateDemoFrame!=null; session, PlayerSession?, AttemptFeature.cs:64 |, | сенсор/сессия |
| CountdownRunning | countdownTimer.IsEnabled, AttemptFeature.cs:918 | таймер отсчёта | таймер |
| CarrierOpen / CarrierClosed | mediaOk => carrierState.MediaOk, AttemptFeature.cs:68; !mediaOk :928 | MainWindow.cs:1253; IGameChecks.SetMediaOk, MainWindow.Media.cs:91 | сессия/носитель |
| CarrierAtEnd | MediaQuirks.IsAtEnd(...), AttemptFeature.cs:931 | позиция носителя | носитель |
| CarrierMoving | !flags.Paused, AttemptFeature.cs:937 | флаги хода | носитель |
| musicEnded | bool, AttemptFeature.cs:934 | конец музыки | носитель |
| GameUi / CameraScreensOnPlay | uiMode==UiMode.Game, AttemptFeature.cs:498; + stage==Stage.Play && mediaOk :500 | режим окна | оформление/сессия |
| Rollback | суффикс .Stop прежнего шага автомата, MainWindow.Input.cs:612 | автомат | состояние автомата |
| sceneSetupActive / sceneSetupStage | bool / SceneSetupStage, MainWindow.cs:669 | SceneSetupFeature.cs:137, 190, 239, 260, 449, 483; MainWindow.Solver.cs:92, 179 | настройка сцены |
| tutorialOn / tutorialStep | bool / TutorialStep, TutorialFeature.cs:129 | TutorialFeature.cs:205, 191 | обучение |
| session!=null && CurrentScreen==Menu && scene.Screen==null | SceneCheckFeature.cs:370, 374 | сенсор-сессия и сцена | сенсор/сцена |
| HasSceneParamsChoice | PreGameChrome.SceneParams, читает MainWindow.Flow.Scene.cs:118 | выбор ступени диагонали | настройка |
| HeadAnswer / HasHeadAnswer | (Action?, Action?) / bool, PreGameChrome.cs:1156-1159 | пары по экранам (строки в п.A) | экран-вопрос |
| carrierState.Halted | CarrierState (tools/player_trial/Features/CarrierState.cs), читает ReadFlowState, MainWindow.Input.cs:480 | носитель | носитель |
| stage | Stage, MainWindow.cs:786 | граница Play | ступень игры |

### C. Реестр условий строк

Имена объявлены в src/DanceLab.Core/Flow/PlayGuards.cs: GateWanted:18, CountdownRunning:21, CountdownNotLastTick:24, CarrierOpen:27, CarrierClosed:31, CarrierAtEnd:34, MusicEnded:37, CarrierMoving:41, Rollback:45, GameUi:48, CameraScreensOnPlay:51, AngleAvailable:54. Реестр окна, tools/player_trial/Flow/FlowGuards.cs (Register:22-35, Pass:39-52, null=true, незарегистрированное имя, исключение; IsRegistered:56).

| Условие | Регистрация | Проверка (суть) |
|---|---|---|
| GateWanted | MainWindow.Input.cs:604 | сессия или её суррогат (AttemptFeature.cs:914) |
| CountdownRunning | :605 | таймер отсчёта идёт (AttemptFeature.cs:918) |
| CountdownNotLastTick | :606 | остаток тиков > 1 (тело не собрал) |
| CarrierOpen | :607 | носитель открыт, mediaOk (AttemptFeature.cs:925) |
| CarrierClosed | :608 | носитель закрыт (AttemptFeature.cs:928) |
| CarrierAtEnd | :609 | носитель на конце файла (AttemptFeature.cs:931) |
| MusicEnded | :610 | музыка кончилась, идёт хвост (AttemptFeature.cs:934) |
| CarrierMoving | :611 | носитель идёт, не на паузе (AttemptFeature.cs:937) |
| Rollback | :612 | прежний шаг несёт суффикс .Stop |
| GameUi | :613 | окно в игровом оформлении (AttemptFeature.cs:498) |
| CameraScreensOnPlay | :614 | Game UI и Play и mediaOk (AttemptFeature.cs:500) |
| AngleAvailable | :615 | ViewsFeature.cs:546-560: цель пуста false; видео нет true; файла нет false |

### D. Внутренние шаги автомата

Имена: 24 экрана PreGame + 14 шагов Play (src/DanceLab.Core/Flow/PlayerFlow.cs:119-125); шаги Play, PlaySteps.cs: WaitStartPose:17, Countdown:20, Prepare:23, Playing:26, Paused:29, PauseMenu:32, PauseCamera:35, PauseViews:38, Final:41, Preview:44, +4 с суффиксом .Stop (:62-65). Строки шагов: PlayerFlow.PlayStart.cs:23-68, PlayerFlow.PlayPause.cs:22-43, PlayerFlow.PlayScreens.cs:24-52, клетки-выбор, PlayerFlow.Play.cs:108-175.

Писатели шага (State пишет только FlowMachine.Jump, FlowMachine.cs:112-115):
- FlowCoordinator.Transition: Jump(lens) на границе ступени, FlowCoordinator.cs:105; Jump(edge.To) по строке, :138
- FlowCoordinator.NoteProgram → Jump(to), FlowCoordinator.cs:64
- AttemptFlow.NoteProgram → coordinator.NoteProgram, tools/player_trial/Flow/AttemptFlow.cs:47-49; Emit → команда Program, :36-39
- Программные переходы: AttemptFeature.cs:683 (WaitStartPose), :688 (Countdown), :1037 (Preview); MainWindow.Login.cs:128 (ReturnToStart, выход из Play)
- Вход на ступень без попытки: ReadFlowState → Play(Paused/Playing) по carrierState.Halted, MainWindow.Input.cs:477-480
- Водители проверок: IGameChecks.StagePlay → attemptFeature.StagePlay(step), MainWindow.Play.cs:250-252, AttemptFeature.cs:545

### E. Внутренние шаги экранов, которых у автомата нет

| Область | Поле | Тип, объявление | Значений | Кто меняет |
|---|---|---|---|---|
| Настройка сцены | sceneSetupStage | SceneSetupStage, MainWindow.cs:669 | 7: Diagonal, Ready, Place, Points, Retry, AccuracyLow, Done (tools/player_trial/SceneSetup/SceneSetupStage.cs:10-25) | SceneSetupFeature.cs:137, 190, 239, 260, 449, 483; MainWindow.Solver.cs:92, 179 |
| Быстрая проверка (точки) | sceneCheckActive / sceneCheckIndex / sceneCheckClock / sceneCheckErrors | bool / int / double / массив, блок состояния SceneCheckFeature.cs:176-179 | 3 точки: (0.25,0.75), (0.75,0.25), (0.5,0.5), SceneCheckFeature.cs:179 | StartSceneCheck, SceneCheckFeature.cs:384-392 (index=0, Show(SceneCheck) :393); тик/UpdateSceneCheckUi :522-529 |
| Вход и вдвоём (места, слоты, ответы) | duoSlotChoosing / duoSlotCreating | int?, MainWindow.Login.cs:75-76 | null / 0 / 1 | LoginFeature.cs:652 / 661; сбросы :185-186, ProfilesFeature.cs:158, 297-298 |
| | duoSlotProfiles | UserProfile?[], MainWindow.Login.cs:73 | 2 слота | ProfilesFeature.cs:209, 167; LoginFeature AcceptDuoSlot :633+ |
| | duoSoloAsked | bool[], LoginFeature.cs:103 | 2 | SelectProfile/CreateProfile/AcceptDuoSlot; сброс ResetDuoLogin :190 |
| | duoConfirmDeclined | bool, MainWindow.Login.cs:77 | true/false | MainWindow.Flow.Login.cs:92; сброс LoginFeature.cs:190, 280, 301 |
| | duo / playersCount | bool / int, LoginFeature.cs:81 (через host) | 2 | EnterSolo, LoginFeature.cs:610-611; EnterDuo, MainWindow.Duo.cs:478-479 |
| Обучение (этапы) | tutorialStep | TutorialStep, TutorialFeature.cs:129 | 7: Point, Nod, SideArm, Foot, Hold, Shake, Stop (src/DanceLab.Core/Gestures/GestureLeader.cs:9-32) | TutorialFeature.cs:205 (StartTutorialStep), :191 (Point); читает MainWindow.Input.cs:506, 662; план tutorialPlan, TutorialFeature.cs:130, пересборка :190 |
| Настройки (страницы) | ShowMethodsPage / ShowHoldPage | методы вида, без Show | 2 страницы | MainWindow.Flow.Misc.cs:105-106 |

## Неверно или неточно

- «14 старых», это 14 строк таблицы, но всего 6 уникальных имён действий: LegacyHeadYes, LegacyHeadNo, LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor, LegacyTutorialShake (src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:21-87).
- «14 новых», 14 строк BridgeCell, но 12 уникальных целей: Profile.Close повторён на трёх экранах (PlayerFlow.PreGame.Profiles.cs:25, 34, 45).
- Реестр условий, 12 имён (PlayGuards), не «14»: 14, это число шагов ступени Play (PlaySteps.cs:50-66).
- Все строки-мосты безусловные (Guard = null): условия в самих строках не заданы ни у новых (BridgeCell, PlayerFlow.PreGame.cs:145-152), ни у старых (Row, PlayerFlow.cs:58-61); условия решает код действия окна.

## Пропущено

- Тела условий CountdownNotLastTick (AttemptFeature.cs:~921) и SceneSetupAccuracyLowNodAllowed (MainWindow.Input.cs:496), не читал (бюджет).
- Писатели ProfileReturnScreen, editBack, editBackCloses, startGateSessionDemo, startGateDemoFrame, media2Ok (MainWindow.cs:1348/1366 найдено, полный список нет), не собраны.
- Тела HeadAnswer-действий пар (Confirm, Decline, Accept, PickProfile, OpenNewProfileScreen, OpenSetup, GoNext/GoReady/GoRetry/GoRestart/GoKeep/GoDone, GoToMenu), точки пар собраны, показы экранов внутри тел не раскрывались.
- specs/ и knowledge/status/ не читал (по условию задачи).
