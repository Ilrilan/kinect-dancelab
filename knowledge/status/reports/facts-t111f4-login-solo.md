# Экран входа без вдвоём: факты для задачи i


## 1. Таблица сегодня

### 1a. src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs

| файл:строка | факт |
|---|---|
| PlayerFlow.PreGame.Login.cs:21-33 | Строка S(PreGameScreen.Login), 12 клеток |
| :22 | BridgeCell(LoginThisIsMe -> Login, ключ LoginThisIsMe): мост |
| :23 | BridgeCell(DuoPlay -> Login, ключ DuoPlay): мост |
| :24 | BridgeCell(DuoSoloPrefix -> Login, ключ DuoSoloPrefix): мост |
| :25 | PressCell(DuoSlotAcceptPrefix -> Login, ключ DuoSlotAcceptPrefix) |
| :26 | PressCell(DuoSlotProfilePrefix -> Profiles, ключ DuoSlotProfilePrefix) |
| :27 | PressCell(DuoSlotNewProfilePrefix -> ProfileEdit, ключ DuoSlotNewProfilePrefix) |
| :28 | PressCell(DuoJoin -> Login, ключ DuoJoin) |
| :29 | PressCell(DuoConfirm -> Login, ключ DuoConfirm) |
| :30 | PressCell(DuoDecline -> Login, ключ DuoDecline) |
| :31 | PressCell(PlayersCountPrefix -> Login, ключ PlayersCountPrefix) |
| :32 | PressCell(LoginNewProfile -> ProfileEdit, ключ LoginNewProfile) |
| :33 | PressCell(LoginPickProfile -> Profiles, ключ LoginPickProfile) |
| :34-35 | Строка S(PreGameScreen.ProfileEdit): PressCell(RemeasureMeasures -> Login, ключ RemeasureMeasures) |
| :36-37 | Строка S(PreGameScreen.Record): PressCell(PlayersCountPrefix -> Record, ключ PlayersCountPrefix) |
| :43-53 | LoginRow(params KeyValuePair[]) собирает словарь строки |

### 1b. src/DanceLab.Core/Flow/PlayerFlow.Screens.cs

| файл:строка | факт |
|---|---|
| PlayerFlow.Screens.cs:22-24 | [S(PreGameScreen.Login)] = Row((Confirm, S(Login), "LegacyHeadYes"), (Cancel, S(Login), "LegacyHeadNo")) |

### 1c. src/DanceLab.Core/Flow/Targets.PreGame.Login.cs (константы: имя = значение)

| файл:строка | факт |
|---|---|
| :20 | LoginThisIsMe = "Login.ThisIsMe" |
| :23 | LoginNewProfile = "Login.NewProfile" |
| :26 | LoginPickProfile = "Login.PickProfile" |
| :29 | RemeasureMeasures = "Ritual.RemeasureMeasures" |
| :32 | DuoPlay = "Duo.Play" |
| :35 | DuoJoin = "Duo.Join" |
| :38 | DuoConfirm = "Duo.Confirm" |
| :41 | DuoDecline = "Duo.Decline" |
| :44 | DuoSoloPrefix = "Duo.Solo:" |
| :47 | DuoSlotAcceptPrefix = "Duo.SlotAccept:" |
| :50 | DuoSlotProfilePrefix = "Duo.SlotProfile:" |
| :53 | DuoSlotNewProfilePrefix = "Duo.SlotNewProfile:" |
| :56 | PlayersCountPrefix = "Players.Count:" |
| :59-62 | DuoSolo(side) -> Checked(DuoSoloPrefix, side) |
| :65-68 | DuoSlotAccept(side) |
| :71-74 | DuoSlotProfile(side) |
| :77-80 | DuoSlotNewProfile(side) |
| :83-86 | PlayersCount(int) инвариантной культурой |
| :90-98 | Checked(prefix, argument): аргумент непустой и без двоеточий, иначе ArgumentException |

### 1d. src/DanceLab.Core/Flow/PreGameSteps.Login.cs

| файл:строка | факт |
|---|---|
| :12-25 | LoginSteps: Counting, Question, NoSensor, Done.Known, Done.Suggest, Done.None, TimedOut.Known, TimedOut.Suggest, TimedOut.None, Remeasure, Duo |
| PlayerFlow.PreGame.cs:132-140 | PressCell(target, to, action, guard=null): ключ (Press, target), один вариант FlowEdge(guard, to, action) |
| PlayerFlow.PreGame.cs:145-152 | BridgeCell(target, screen, action): тот же ключ Press, FlowEdge(null, S(screen), action) с Bridge = true |

## 2. Вид: ряд кнопок входа

| файл:строка | факт |
|---|---|
| PreGameChrome.cs:651 | Поле private string? loginButtonsKey |
| PreGameChrome.cs:741 | Поле private bool duoJoinOffer; пишется в PreGameChrome.Login.cs:443 (SetDuoJoinOffer, `duoJoinOffer = on`) |
| PreGameChrome.cs:865 | Поле ritualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false) |
| PreGameChrome.cs:868 | Поле ritualMatch = new ProfileMatch(null, 0.0) |
| PreGameChrome.cs:880 | Поле private bool remeasureMode |
| PreGameChrome.cs:546 | Поле private bool sensorRunning |
| PreGameChrome.cs:1095 | Свойство (Action? Yes, Action? No) HeadAnswer { get; private set; } |
| PreGameChrome.cs:1098 | Свойство HasHeadAnswer => Yes != null || No != null |
| PreGameChrome.Login.cs:77 | Свойство LoginDuoConfirmOffer => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode |
| PreGameChrome.Login.cs:746-851 | Функция-ключ ряда: private void RebuildLoginButtons(bool known, bool suggest) |
| PreGameChrome.Login.cs:750 | Ключ = $"{ritualState.Phase}|{known}|{suggest}|{sensorRunning}|{duoJoinOffer}|{LoginDuoConfirmOffer}|{remeasureMode}" |
| PreGameChrome.Login.cs:751-754 | Ключ тот же: выход без перестройки ряда и без сброса HeadAnswer |
| PreGameChrome.Login.cs:756-758 | Иначе: loginButtonsKey = key; ряд очищается; HeadAnswer = (null, null) |
| PreGameChrome.Login.cs:762-780 | Ветка LoginDuoConfirmOffer: кнопки duoConfirmButton, duoDeclineButton (видны, добавляются в ряд), HeadAnswer = (Confirm, Decline); Confirm вызывает DuoConfirmRequested, Decline вызывает DuoDeclineRequested; return |
| PreGameChrome.Login.cs:782-790 | Локальные Accept -> LoginAccepted, PickProfile -> ProfileOpened |
| PreGameChrome.Login.cs:793-799 | Ветка phase == Done, known: HeadAnswer = (Accept, null); кнопка MakeCommandButton("Это я", 180, primary: true, Targets.LoginThisIsMe) |
| PreGameChrome.Login.cs:800-806 | Done, suggest: HeadAnswer = (Accept, PickProfile); кнопки "Это я" (Targets.LoginThisIsMe), AddCommandLoginButton("Выбрать профиль", Targets.LoginPickProfile), MakeCommandButton("Новый профиль", 200, false, Targets.LoginNewProfile) |
| PreGameChrome.Login.cs:807-814 | Done, ни known ни suggest: HeadAnswer = (OpenNewProfileScreen, PickProfile); кнопки "Новый профиль" (Targets.LoginNewProfile), "Выбрать профиль" (Targets.LoginPickProfile) |
| PreGameChrome.Login.cs:816-833 | Ветка phase == TimedOut: при known||suggest HeadAnswer = (Accept, suggest ? PickProfile : null), кнопка "Это я" (Targets.LoginThisIsMe); иначе HeadAnswer = (PickProfile, PickProfile), кнопок нет; в обоих случаях AddCommandLoginButton("Выбрать профиль", Targets.LoginPickProfile) |
| PreGameChrome.Login.cs:834-837 | Ветка !sensorRunning (иная фаза): AddCommandLoginButton("Выбрать профиль", Targets.LoginPickProfile); HeadAnswer не ставится (остался (null, null)) |
| PreGameChrome.Login.cs:842-845 | Если duoJoinOffer && !remeasureMode: MakeCommandButton("Войти вдвоём", 200, false, Targets.DuoJoin) добавляется после веток |
| PreGameChrome.Login.cs:847-850 | Если remeasureMode: AddLoginButton("Отмена", 180, onClick -> ProfileClosed?.Invoke()) |
| PreGameChrome.Login.cs:853-858 | AddLoginButton(Button, Action): Margin 12, button.Click += onClick, в ряд |
| PreGameChrome.Login.cs:581-588 | MakeCommandButton: FlowDecl.SetKind(Press), FlowDecl.SetTarget(target), без обработчика Click |
| PreGameChrome.Login.cs:592-598 | AddCommandLoginButton: то же + добавление в ряд; мышь и жест ведёт таблица |
| PreGameChrome.Login.cs:393 | Уход с входа вдвоём: HeadAnswer = (null, null) |
| PreGameChrome.Login.cs:534-543 | Вход вдвоём, вопрос с местами: VoiceYes -> DuoAnswerRequested?.Invoke(true), VoiceNo -> DuoAnswerRequested?.Invoke(false); HeadAnswer = (VoiceYes, VoiceNo) |

Полный набор ключей ряда (по веткам): (1) вопрос вдвоём: две кнопки Да,вдвоём / Нет,один; (2) Done+known: Это я; (3) Done+suggest: Это я, Выбрать профиль, Новый профиль; (4) Done без совпадения: Новый профиль, Выбрать профиль; (5) TimedOut с known/suggest: Это я, Выбрать профиль; (6) TimedOut без: Выбрать профиль; (7) фаза не финальная, без сенсора: Выбрать профиль; (8) duoJoinOffer добавляет Войти вдвоём; (9) remeasureMode добавляет Отмена.

События вида, поднимаемые кнопками ряда: LoginAccepted (PreGameChrome.cs:912), ProfileOpened (PreGameChrome.cs:906), DuoConfirmRequested (PreGameChrome.cs:941), DuoDeclineRequested (PreGameChrome.cs:945), ProfileClosed (PreGameChrome.cs:909). Кнопки DuoJoin, LoginPickProfile, LoginNewProfile, LoginThisIsMe через FlowDecl обработчика не имеют: их ведёт таблица.

## 3. Фича: tools/player_trial/Features/LoginFeature.cs

### 3a. Состояние ритуала входа (поля фичи и кто пишет)

| файл:строка | факт |
|---|---|
| LoginFeature.cs:50 | ritualCount = new LoginRitual() (счёт «три счёта»); Reset в ShowLogin:159 и SwitchLoginMode:297 |
| LoginFeature.cs:51 | duoLogin = new DuoLogin() (места, счёт, ответы); Reset в ResetDuoLogin:179 |
| LoginFeature.cs:74-97 | Состояние окна через ILoginHost: stage, lastRitualState, session, uiMode, opts, profiles, track, duo, playersCount, loginSlots, ritual, ritualT, leaderT, ritualFinished, ritualFrozen, ritualLastTickUtc, ritualMatch, ritualMeasures, remeasureProfileId, floorYm, ritualFacingRad, ritualRootPos |
| LoginFeature.cs:98-114 | Вдвоём: duoRitual, duoRitualState, duoRitualMatch, duoRitualFinished, duoSlotProfiles, duoSoloAsked, duoSlotChoosing, duoSlotCreating, duoConfirmDeclined, duoLoginDemo, duoDemoRightBodyId |
| LoginFeature.cs:157 | ShowLogin пишет lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false) |
| LoginFeature.cs:361-362 | StepRitual пишет lastRitualState = step.State; leaderT = step.LeaderT |
| LoginFeature.cs:373-374 | Окончание счёта: ritualFinished = true; ritualMeasures = step.State.Measures |
| LoginFeature.cs:388 | ritualMatch = step.Match (при Finished) |
| LoginFeature.cs:398-407 | RestartDue: ritual.Reset, ritualFinished=false, ritualMeasures=null, ritualMatch новый пустой, leaderT=0, lastRitualState Waiting |
| LoginFeature.cs:462-474 | StepRitualDuo: duoRitualState[i] = tick.States[i]; при JustFinished duoRitualFinished[i]=true, duoRitualMatch[i]=tick.Matches[i], Pin[i] в duoSlotProfiles[i] |

### 3b. Методы, меняющие фазу или исход (построчно)

| файл:строка | факт |
|---|---|
| :148-165 | ShowLogin: Reset ритуала, обнуление ritualT/leaderT/ritualFinished/ritualFrozen/ritualMatch/ritualMeasures/lastRitualState/ritualLastTickUtc, ritualCount.Reset, ResetDuoLogin, SetRitualScene, SetRitual, Show(Login, remeasureProfileId), SetSensor |
| :170-193 | ResetDuoLogin: слоты, парные счёты, finished, профили мест, duoSlotChoosing/Creating, duoSoloAsked, duoConfirmDeclined, SetLoginDuoCreateMode(false), SetDuoConfirmOffer(false), SetLoginDuo(false), host.ApplyKnownBuilds |
| :197-217 | UpdateRitual: guard (ritualFrozen, uiMode != Game, stage != PreGame, CurrentScreen != Login), dt не больше 0.1, ветка DuoLoginEngaged -> StepRitualDuo(dt), иначе UpdateLoginMode(dt) + StepRitual(dt) |
| :243-257 | UpdateLoginMode(dt): в демо по зацепке LoginDemoPeople, иначе ApplyLoginPeople(session?.Latest?.Users.Count ?? 0) |
| :264-285 | ApplyLoginPeople(people): при LoginDuoMode выход; offer = DuoLoginText.DuoOfferFor(people, soloDone, duoConfirmDeclined, remeasureProfileId == null); offer == null -> выход; people < 2 -> duoConfirmDeclined = false; SetDuoJoinOffer(offer.JoinOffer), SetDuoConfirmOffer(offer.ConfirmOffer) |
| :290-308 | SwitchLoginMode(toDuo): сброс одиночного счёта и парных, duoConfirmDeclined = false, SetDuoConfirmOffer(false), SetLoginDuo(toDuo), при !toDuo SetDuoJoinOffer(false) |
| :313-411 | StepRitual(dt): шаг ritualCount.Step, ветки исходов RemeasureFinished/Finished (371-391), GreetReady (392-397: EnterAs), RestartDue (398-408); SetRitual в конце |
| :371-380 | Окончание: ritualFinished = true, ritualMeasures = Measures; RemeasureFinished -> CalibrateSceneFromRitual + FinishRemeasure + return |
| :392-397 | GreetReady -> journal.Reason("часы: приветствие"), EnterAs(ritualMatch.Profile!, ritualMeasures) |
| :418-512 | StepRitualDuo(dt): SetLoginDuo(true), сбор spots/poses, duoLogin.Step, SwitchLoginMode(false) при SwitchedSolo, записи мест, ответы головой мест через ApplyDuoAnswer, SetRitualSceneDuo, duoLogin.Remember, UpdateDuoLoginPanel |
| :518-532 | UpdateDuoLoginPanel: SetRitualDuo по DuoLoginText (заголовок, пояснение, строки мест, кнопки, playVisible) |
| :538-579 | ApplyDuoAnswer(place, yes): журнал, места DuoPlaceState, duoLogin.Answer, switch по DuoLoginActionKind: PlayDuo -> EnterDuo, EnterSolo -> EnterSolo(place), AskSolo -> duoSoloAsked=true, AcceptSuggested -> AcceptDuoSlot, ChooseProfile -> OpenDuoSlotProfiles, NewProfile -> OpenDuoSlotNewProfile, None -> снятие duoSoloAsked |
| :583-595 | StepDuoHead(side, dtSec, pose): nod -> ApplyDuoAnswer(side, true), shake -> ApplyDuoAnswer(side, false) |
| :607-628 | EnterSolo(side): duo = false, playersCount = 1, ResetDuoLogin, SetDuoHeader(false), SetPlayersSwitch(false, 1); с профилем EnterAs(profile, measures), без remeasureProfileId = null, Show(Menu), ShowPreGame(true) |
| :633-645 | AcceptDuoSlot(side): duoLogin.AcceptDuoSlot, duoSlotProfiles[i] = profile, duoSoloAsked[i] = false, UpdateDuoLoginPanel |
| :650-654 | OpenDuoSlotProfiles(side): duoSlotChoosing = 0/1, OpenProfiles() |
| :659-664 | OpenDuoSlotNewProfile(side): duoSlotCreating = 0/1, SetLoginDuoCreateMode(true), OpenNewProfileScreen() |
| :668-672 | SetPlayersCount(count): playersCount = 2 или 1, SetPlayersSwitch(duo, playersCount) |
| :734-747 | EnterAs(profile, measures): WithLastUsed, при валидных мерках WithVersion, profiles = новый ProfileStoreState, remeasureProfileId = null, ApplyProfiles(openLibrary: true), OpenSceneCheckAfterLogin() |
| :750-763 | FinishRemeasure(): remeasureProfileId = null, при валидных мерках WithVersion и ApplyProfiles(false), Show(PreGameScreen.Profile) |
| :773-778 | LoginMeasures(): мерки только при ProfileReturnScreen == Login && ritualFinished && валидные |

### 3c. Члены ILoginView (tools/player_trial/Login/ILoginView.cs:13-35)

| файл:строка | факт |
|---|---|
| ILoginView.cs:15-34 | Root; RefreshBandFrame; SetRitualScene; SetRitual; Show(screen, remeasureProfileId = null); SetSensor; SetLoginDuoCreateMode; SetDuoConfirmOffer; SetLoginDuo; SetDuoJoinOffer; CurrentScreen; LoginDuoMode; SetRitualSceneDuo; SetRitualDuo(9 параметров); SetDuoHeader; SetPlayersSwitch; OpenNewProfileScreen; ProfileReturnScreen |

### 3d. Члены ILoginHost (tools/player_trial/Login/ILoginHost.cs:15-64)

| файл:строка | факт |
|---|---|
| ILoginHost.cs:17-57 | Свойства: Stage, LastRitualState, Opts, Session, UiMode, Profiles, Track, Duo, PlayersCount, LoginSlots, Ritual, RitualT, LeaderT, RitualFinished, RitualFrozen, RitualLastTickUtc, RitualMatch, RitualMeasures, RitualDemo, RitualDemoStand, RemeasureProfileId, FloorYm, RitualFacingRad, RitualRootPos, DuoRitual, DuoRitualState, DuoRitualMatch, DuoRitualFinished, DuoSlotProfiles, DuoSoloAsked, DuoSlotChoosing, DuoSlotCreating, DuoConfirmDeclined, DuoLoginDemo, DuoDemoRightBodyId, SaySink, LoginDemoPeople, PlayRoot, RitualLeader, DuoDemoLeftId, DuoDemoRightId, PlayerId |
| ILoginHost.cs:58-63 | Методы: DemoDuoMatch(side), EnterDuo(), DuoHeaderText(), FillDemoPlayer(index, side, profile), ApplyKnownBuilds() |

### 3e. Вызовы OpenSceneCheckAfterLogin

| файл:строка | факт |
|---|---|
| LoginFeature.cs:123 | private void OpenSceneCheckAfterLogin() => sceneCheck.OpenSceneCheckAfterLogin() |
| LoginFeature.cs:746 | Вызов в EnterAs (быстрая проверка сцены после входа, S114, T109s) |
| MainWindow.SceneCheck.cs:30 | internal void OpenSceneCheckAfterLogin() => sceneCheckFeature.OpenSceneCheckAfterLogin() |

## 4. Окно

### 4a. tools/player_trial/MainWindow.Flow.Login.cs

| файл:строка | факт |
|---|---|
| :23-46 | Interface ILoginFlowNode: ShowScreen(screen), EnterAsCurrentProfile(), RemeasureMeasures(), EnterDuo(), EnterSolo(side), AcceptDuoSlot(side), OpenDuoSlotProfiles(side), OpenDuoSlotNewProfile(side), EnterDuoMode(), DeclineDuoConfirm(), SetPlayersCount(count), OpenNewProfileScreen(), OpenProfilesFromLogin() |
| :50-53 | SubscribeLoginFlow: preGame.LoginAccepted += EnterAsCurrentProfile |
| :55-64 | SubscribeLoginDuoFlow: DuoAnswerRequested += yes => ApplyDuoAnswer(null, yes); DuoConfirmRequested += EnterDuoMode; DuoDeclineRequested += DeclineDuoConfirm; подписки DuoPlayRequested, DuoSoloRequested, DuoSlotAccepted, DuoSlotProfile, DuoSlotNewProfile, DuoJoinRequested, PlayersCountSelected, RitualRequested сняты (T111f5d2e, z1, z) |
| :68-79 | EnterAsCurrentProfile: ritualMatch.Profile != null -> EnterAs(profile, ritualMeasures); иначе remeasureProfileId = null, Show(Menu) |
| :84-88 | RemeasureMeasures(string? id): remeasureProfileId = id, ShowLogin() |
| :91-94 | EnterDuoMode: SwitchLoginMode(toDuo: true) |
| :98-102 | DeclineDuoConfirm: duoConfirmDeclined = true, SetDuoConfirmOffer(false) |
| :105-108 | SideOf(side): (PlayerSide)Enum.Parse |
| :111-113 | RegisterLoginFlowGuards(FlowGuards, ILoginFlowNode): тело пустое, условий нет |
| :119-134 | RegisterLoginFlowActions: 13 регистраций (см. ниже) |
| :121 | Register(LoginThisIsMe, step => node.EnterAsCurrentProfile()) |
| :122 | Register(LoginNewProfile, step => node.OpenNewProfileScreen()) |
| :123 | Register(RemeasureMeasures, step => node.RemeasureMeasures()) (мост: ShowLogin, id ведёт вид) |
| :124 | Register(DuoPlay, step => node.EnterDuo()) |
| :125 | Register(DuoSoloPrefix, step => node.EnterSolo(SideOf(Targets.AfterColon(step)))) |
| :126 | Register(DuoSlotAcceptPrefix, step => node.AcceptDuoSlot(SideOf(...))) |
| :127 | Register(DuoSlotProfilePrefix, step => node.OpenDuoSlotProfiles(SideOf(...))) |
| :128 | Register(DuoSlotNewProfilePrefix, step => node.OpenDuoSlotNewProfile(SideOf(...))) |
| :129 | Register(DuoJoin, step => node.EnterDuoMode()) |
| :130 | Register(DuoConfirm, step => node.EnterDuoMode()) |
| :131 | Register(DuoDecline, step => node.DeclineDuoConfirm()) |
| :132 | Register(PlayersCountPrefix, step => node.SetPlayersCount(Targets.Number(step))) |
| :133 | Register(LoginPickProfile, step => node.OpenProfilesFromLogin()) |
| :137-149 | Явные реализации ILoginFlowNode; RemeasureMeasures берёт preGame.EditingProfileId (:139) |

### 4b. tools/player_trial/MainWindow.Input.cs: LegacyHeadYes / LegacyHeadNo

| файл:строка | факт |
|---|---|
| MainWindow.Input.cs:495-505 | actions.Register("LegacyHeadYes", step => { if (step.Command.Source == Gesture && sceneSetupActive && sceneSetupStage == AccuracyLow && !SceneSetupAccuracyLowNodAllowed()) return; AnswerHead(true); }) |
| MainWindow.Input.cs:506 | actions.Register("LegacyHeadNo", step => AnswerHead(false)) |
| :435-451 | AnswerHead(bool yes): guard uiMode != Game || stage != PreGame || !gestures.Enabled -> false; action = yes ? HeadAnswer.Yes : HeadAnswer.No; action() |
| :63-77 | Жесты на Login с HasHeadAnswer: gestures.Step(1/30, loginPose, NoGestureTargets, ...) без курсора и целей |
| VoiceInput.cs:63-66 | Голос «да»: command.Action == Yes -> input.Confirm(FlowSource.Voice) |
| VoiceInput.cs:69-72 | Голос «нет»: VoiceAction.No -> input.Cancel(FlowSource.Voice) |
| PlayerFlow.Screens.cs:22-24 | На экране Login Confirm -> действие LegacyHeadYes, Cancel -> LegacyHeadNo |
| GestureInput.cs:105, 125, 129 | Кивок и покачивание идут в таблицу как Confirm(FlowSource.Gesture) и Cancel(FlowSource.Gesture) |
| MainWindow.Input.cs:473-484 | ReadFlowState: на ступени PreGame FlowState.PreGame(preGame.CurrentScreen, stepReaders.Read(CurrentScreen)) |

Путь голосового «да»/«нет» на входе: VoiceInput Confirm/Cancel(Voice) -> строка экрана Login (Confirm -> LegacyHeadYes, Cancel -> LegacyHeadNo) -> AnswerHead -> пара HeadAnswer из вида. Имя "LegacyHeadYes"/"LegacyHeadNo" в других файлах tools/player_trial не встречается (только регистрация).

## 5. Тесты, проверяющие строки входа

### 5a. tests/DanceLab.Core.Tests

| файл | Assert | HeadAnswer | факт |
|---|---|---|---|
| PlayerFlowPreGameLoginRowsTests.cs | 23 | нет | строки Login-семейства: RemeasureMeasures, PreGameScreen.Login |
| FlowTests.FlowState.cs | 17 | нет | PreGameScreen.Login |
| FlowTests.Columns.cs | 3 | нет | PreGameScreen.Login |
| FlowTests.Machine.cs | 12 | нет | PreGameScreen.Login |
| PlayerFlowTableSnapshot.cs | 0 (снапшот-данные) | нет | LoginThisIsMe, PreGameScreen.Login |
| PlayerFlowPreGameProfilesRowsTests.cs | 21 | нет | PreGameScreen.Login |
| PlayerFlowScreenHasCancelTests.cs | 26 | нет | PreGameScreen.Login |
| PreGameStepsTests.cs | 20 | нет | PreGameScreen.Login (шаги LoginSteps) |
| по имени DuoJoin | | | в Core.Tests не нашёл |

### 5b. tests/DanceLab.View.Tests (файлы Login/Duo, без attempt/profiles/media/history/record)

| файл | Assert | строки HeadAnswer |
|---|---|---|
| FlowLoginButtonsTests.cs | 27 | нет |
| LoginLayoutTests.cs | 27 | нет |
| DuoLoginTextTests.cs | 37 | нет |
| DuoLayoutTests.cs | 26 | нет |
| LoginPanelFitsTests.SoloLogin.cs | 11 | нет |
| LoginFeatureTests.DuoPlace.cs | 13 | нет |
| LoginRowStabilityTests.cs | 11 | :121 DoneNoMatch_SetsHeadAnswer_AndHintCallsNod; :129-130 chrome.HeadAnswer.Yes/No != null; :140 TimedOutNoMatch_SetsHeadAnswerBothWays |
| LoginFeatureTests.EnterSolo.cs | 12 | нет |
| LoginPanelFitsTests.SuggestLogin.cs | 8 | нет |
| LoginFeatureTests.ApplyLoginPeople.cs | 8 | нет |
| LoginFeatureTests.DuoAnswer.cs | 8 | нет |
| LoginFeatureTests.Reset.cs | 11 | нет |
| LoginDuoConfirmTests.ConfirmOffer.cs | 15 | :65-66 chrome.HeadAnswer.Yes/No != null; :93 ConfirmOfferOff_NoQuestion_NoHeadAnswer |
| FlowCoordinatorTests.cs | 20 | нет |
| LoginDuoAnswerTests.cs | 6 | :15,:58 DuoLogin_HeadAnswerYesNo_RaiseDuoAnswerRequested; :75-76 SetLoginDuo(true), chrome.HeadAnswer.Yes?.Invoke() |
| LayoutFitsLoginTests.cs | 7 | нет |
| LoginFeatureTests.Surface.cs | 6 | нет |
| MainWindowFlowWiringTests.VoiceYes.cs | 7 | :23 VoiceYes_OnLoginWithHeadAnswer_InvokesYesAction_FlowLineW…; :29 SetDuoConfirmOffer(true); :30 Assert.True(preGame.HasHeadAnswer) |
| MainWindowFlowWiringTests.RegistrationActions.cs | 6 | нет |
| PreGameStepReadersTests.cs | 11 | нет |
| LoginPanelFitsTests.DuoLogin.cs | 3 | нет |
| LoginDuoConfirmTests.DuoMode.cs | 4 | нет |
| FlowPreGameActionsTests.Login.cs | 2 | нет |
| Заготовки: FlowPreGameActionsStubNode.Login.cs, GestureTargetsTree.Login.cs, LoginDuoConfirmTests.Helpers.cs, LoginFeatureTests.Helpers.cs, LoginPanelFitsTests.Helpers.cs | 0 | нет |
| GestureHeadTests.HeadAnswer.cs | 23 | нет прямых чтений HeadAnswer; :33 chrome.Show(PreGameScreen.Login), :42 LoginAccepted |

### 5c. Регрессии tools/player_trial/Regression

| файл | Assert/Check | строки HeadAnswer |
|---|---|---|
| PreGameLoginRegression.cs (253 строки) | 30 | нет (HeadAnswer не читает) |
| PreGameRitualProfilesRegression.cs (195 строк) | 21 | :102 LastRitualStateForChecks.Phase; :141-143 window.preGame.HeadAnswer.Yes/No != null |
| DuoRegression.cs (1346 строк) | 131 | :156-159 preGame.HeadAnswer.Yes/No != null; :551-553 Assert(preGame.HeadAnswer.Yes != null && ...) |

## 6. Имена контракта против кода (таблица «Вход (экран Login)», specs/player/trial-pregame-states.md:255-293)

Колонка «Команда»:

| контракт:строка | имя | в коде |
|---|---|---|
| :259 | Duo.Confirm | есть: Targets.DuoConfirm (Targets.PreGame.Login.cs:38), регистрация MainWindow.Flow.Login.cs:130 |
| :260 | Duo.Decline | есть: Targets.DuoDecline (:41), регистрация :131 |
| :261-268 | LoginOutcome | как цель не найден; в коде это вид команды CommandKind.LoginOutcome (src/DanceLab.Core/Flow/FlowModel.cs:78), константы Targets и регистрации с таким именем нет |
| :269, :281 | Duo.Join | есть: Targets.DuoJoin (:35), регистрация :129 |
| :270, :273, :276, :279, :280, :282 | Login.PickProfile | есть: Targets.LoginPickProfile (:26), регистрация :133 |
| :271-272, :277-278 | Login.ThisIsMe | есть: Targets.LoginThisIsMe (:20), регистрация :121 |
| :274-275 | Login.NewProfile | есть: Targets.LoginNewProfile (:23), регистрация :122 |
| :283 | Profile.Close | есть: Targets.ProfileClose = "Profile.Close" (Targets.PreGame.Profiles.cs:24), регистрация в семействе Profiles |
| :285-287 | Duo.SlotAccept:<место>, Duo.SlotProfile:<место>, Duo.SlotNewProfile:<место> | есть: префиксы (:47, :50, :53), регистрации :126-128 |
| :288 | Duo.Solo:<место> | есть: DuoSoloPrefix (:44), регистрация :125 |
| :289 | Duo.Play | есть: Targets.DuoPlay (:32), регистрация :124 |
| :290 | Duo.AskSolo:<место> (Program) | не нашёл: константы Targets и регистрации нет (есть только DuoLoginActionKind.AskSolo в src/DanceLab.Core/Play/DuoLoginAnswers.cs, другое) |

Колонка «Действие» (имена действий, не найденные среди регистраций actions.Register; в коде действия зовутся именами целей и мостами Legacy*):

| контракт:строка | имя действия |
|---|---|
| :259 | Login.DuoYes |
| :260 | Login.DuoNo |
| :261, :265 | Login.RitualRestart |
| :262-263, :267-268 | Login.RitualResult |
| :264, :266, :271-272, :277-278, :288-289 | Login.Enter |
| :270, :273, :276, :279-280, :282 | Profiles.Open |
| :274-275 | Profiles.New |
| :283 | Profile.Close |
| :284 | Login.RemeasureDone |
| :285 | Duo.AcceptSuggested |
| :286 | Duo.ChooseProfile |
| :287 | Duo.NewProfile |
| :288 | Duo.EnterSolo |
| :289 | Duo.Enter |
| :290 | Duo.AskSolo |
| :291 | Duo.VoiceYes |
| :292 | Duo.VoiceNo |
| :293 | Login.DuoLost |

Из действий контракта ни одно имя не встречается как строка регистрации actions.Register в tools/player_trial; ближайшие соответствия в коде: Login.Enter -> EnterAs/EnterAsCurrentProfile, Profiles.Open -> OpenProfiles/OpenProfilesFromLogin (:133), Profiles.New -> OpenNewProfileScreen (:122, :148), Profile.Close -> действие LegacyCloseProfiles с preGame.GoBack() (MainWindow.Input.cs:515), Duo.* -> те же методы узла (MainWindow.Flow.Login.cs:124-132), Duo.VoiceYes/VoiceNo -> ApplyDuoAnswer(null, yes) по подписке DuoAnswerRequested (MainWindow.Flow.Login.cs:61).
