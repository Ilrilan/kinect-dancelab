# T111f4, разведка 3: механизм автомата состояний (24.12.2026)

Назначение: факты для подпунктов контракта T111f4 «внутренние шаги экранов как шаги состояний» (`specs/player/trial-architecture.md`) по устройству самого автомата в окне игры: координатор, машина, журнал, реестры действий и условий, чтение состояния окна и таблица строк до игры. Дополняет общий список `facts-t111f4-bridges.md` и разведки по областям (`facts-t111f4-scene.md`, `facts-t111f4-tutorial-settings.md`, `facts-t111f4-login-profiles.md`). Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026 в основной папке; файлы автомата и таблица строк до игры с 14:51 24.12.2026 не менялись. Итог разведчика: восемь пронумерованных разделов. Главные для контракта факты: у координатора и у машины нет события или подписки «состояние изменилось»; вне ступени игры автомат следует за окном (перед каждой командой машина читает состояние окна и переходит на него); окно следует за автоматом только через тела действий строк; строка журнала flow пишется только координатором в трёх местах; сверка «окно осталось» есть только у строк без свойства моста, приставка Legacy в имени кодом не проверяется. Не найдено: цепочка внутри фичи попытки от открытия экранов паузы до элементов экрана; кто ставит первый шаг при входе в попытку. Ведущий принял отчёт как собрание фактов; сверка формулировок с кодом делается при написании подпунктов. Ниже отчёт разведчика.

# T111f4 разведка 3: механизм автомата состояний в окне игры (24.12.2026)


## 1. Координатор (tools/player_trial/Flow/FlowCoordinator.cs, 168 строк, прочитан целиком)

- Класс internal sealed FlowCoordinator, назначение «раковина UserInput: проводит команду через автомат, действие и журнал» (32-33).
- Поля: machine, actions, guards, journal (SessionJournal?), readState (Func<FlowState>), pending (Queue<FlowCommand>), inTransition (bool) (35-41).
- Конструктор FlowCoordinator(FlowMachine machine, FlowActions actions, FlowGuards guards, SessionJournal? journal, Func<FlowState> readState) (43-55).
- NoteProgram(FlowState from, FlowState to, string reason) (57-66): machine.Jump(to) и journal?.Note("flow", from.Name + " → " + to.Name + "; Program; " + reason); таблицу не спрашивает; окончания «окно осталось» нет, показ экрана окно проверяет само.
- Handle(FlowCommand command) (68-93): единственный подписчик раковины UserInput; если inTransition, команда ставится в pending; иначе Transition(command) и разбор очереди в порядке подачи; finally: inTransition=false, pending.Clear() (после исключения оставшиеся команды не исполняются).
- Transition(FlowCommand command), private (95-154), фазы:
  - lens = readState() (102); если machine.State.Stage != Stage.Play или lens.Stage != Stage.Play, machine.Jump(lens) (103-106): вне ступени Play автомат следует за окном;
  - from = machine.State (108);
  - machine.Find(command, e => ...): условие e.Guard == null или guards.Pass(new FlowStep(from, command, e.To, e.Action, e.Guard)); имена непрошедших условий собираются в denied (110-119);
  - edge == null и denied пуст: тихий выход, строка нет, команда ничего не делает (121-126); edge == null и denied не пуст: journal «<head>; отказано: <имена через запятую>», состояние и действие не меняются (128-130);
  - reason = actions.ReasonOf(edge.Action); если не null, journal?.Reason(reason) до Jump (132-136): причина журнала ставится до смены шага, тела действий причин не пишут;
  - machine.Jump(edge.To) (138): единственная запись состояния по строке;
  - actions.Execute(step) (141), исключения из действия не глотаются;
  - если !edge.Bridge: windowState = readState(), при несовпадении с step.To дописывается «; окно осталось: <имя>» (143-151); у строк-мостов сверки нет (Bridge - свойство строки, приставка Legacy не проверяется);
  - journal?.Note("flow", details) (153).
- Head(from, to, command), private static (156-166): «<from.Name> → <to.Name>; <command.Kind>», для Press добавляется « [<TargetId>]», затем «; <command.Source>».
- События или колбэка «состояние изменилось» у координатора НЕТ: в файле нет ни event, ни наружных Action-членов; окно узнаёт о смене через readState при следующей команде и через тела действий. Кто в окне слушает координатора: см. раздел 3.

## 2. Машина и журнал

FlowMachine (src/DanceLab.Core/Flow/FlowMachine.cs, 117 строк):
- «чистый - без событий, ввода-вывода и времени; состояние игры меняет только он» (комментарий 1-3).
- State { get; private set; } (36-37), писатель только машина.
- Конструктор FlowMachine(IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table, FlowState start) (28-34); на каждый ключ таблицы упорядоченный список вариантов строк, применяемая строка идёт первой (4-7, 15-19).
- Rows(FlowCommand) (46-64): ключ FlowKey(Kind, TargetId для Press, иначе null); точного ключа нет и вид Press с двоеточием в цели - список ключа-префикса «часть цели до последнего двоеточия включительно» (RowsByPrefix 92-109); строк нет - пустой список.
- Find(FlowCommand, Func<FlowEdge, bool> pass) (72-83): первый вариант с истинным pass, иначе null; состояние не меняет.
- Jump(FlowState state) (111-115): State = state, «программная смена состояния без действия (старт, снимок, проверка)»; события и журнала нет.

Другие прямые Jump и NoteProgram в окне (grep по MainWindow*.cs):
- MainWindow.cs:1019 internal readonly FlowCoordinator coordinator; MainWindow.cs:1623 coordinator = new FlowCoordinator(machine, actions, guards, journal, ReadFlowState).
- MainWindow.Play.cs:255 machine.Jump(FlowState.Play(step)).
- MainWindow.Login.cs:113-128: from = ReadFlowState() до любого изменения, затем coordinator.NoteProgram(from, ReadFlowState(), reason) - программный переход логина.

## 2 (продолжение). AttemptFlow и журнал

AttemptFlow (tools/player_trial/Flow/AttemptFlow.cs, 52 строки): internal sealed AttemptFlow : IAttemptFlow, «раковина событий попытки» (16-19).
- Конструктор (UserInput input, FlowMachine machine, FlowCoordinator coordinator) (27-32); «фича попытки переходников ввода не знает, окно отдаёт ей эту поверхность в конструкторе» (комментарий 8-9).
- Emit(CommandKind kind, string? targetId) (34-39): input.Submit(new FlowCommand(kind, targetId, FlowSource.Program)) - фича сообщает шаги через общий вход с источником Program.
- Step (41-43): machine.State.Stage == Stage.Play ? machine.State.Step : string.Empty; имя без Play., суффикс .Stop сохраняется; вне ступени пустая строка.
- NoteProgram(string step, string reason) (45-50): coordinator.NoteProgram(machine.State, FlowState.Play(step), reason).

Кто пишет строки журнала flow: только координатор, journal?.Note("flow", ...) в трёх местах: FlowCoordinator.cs:65 (NoteProgram), :128 (отказано), :153 (после действия). Поля строки из кода: «<from.Name> → <to.Name>; <command.Kind>» + для Press « [<TargetId>]» + «; <command.Source>» (Head, FlowCoordinator.cs:156-166); суффиксы: «; Program; <причина>» (65), «; отказано: <имена условий>» (128), «; окно осталось: <имя>» (143-151).

Строки причины journal.Reason: координатор ставит до Jump (FlowCoordinator.cs:132-136); вне переходов пишут окно и фичи (grep): MainWindow.Login.cs:120 и 124, Attempt/AttemptPlayback.cs:435, Features/LoginFeature.cs:204 и 394, Features/AttemptFeature.cs:1060 и 1071, Features/TutorialFeature.cs:362, Features/SceneSetupFeature.cs:514.

## 3. Окно и состояние (tools/player_trial/MainWindow.Input.cs)

- ReadFlowState(), private, строки 462-481 (комментарий 462-469): «временная линза состояния окна для координатора», снимается в T111f5d. Тело:
  - stage != Stage.Play: FlowState.PreGame(preGame.CurrentScreen) (472-475);
  - на ступени Play: step = attemptFlow.Step (шаг автомата); step.Length > 0: FlowState.Play(step); иначе (окно на игровой ступени без попытки) FlowState.Play(carrierState.Halted ? PlaySteps.Paused : PlaySteps.Playing) (477-480).
- Кто зовёт: координатор - readState в конструкторе (MainWindow.cs:1623), Transition вызывает её на входе и для сверки исхода (FlowCoordinator.cs:102, 146); прямой вызов ReadFlowState в окне ещё в MainWindow.Login.cs:117, 128.
- Обработчика «автомат перешёл в состояние» в окне НЕТ: grep FlowCoordinator, StateChanged, Jump по MainWindow*.cs даёт только чтение линзы и связку в конструкторе; события StateChanged нет ни в FlowMachine (36-37, State get/private set), ни в координаторе. Автомат следует за окном (Jump по чтению окна, FlowCoordinator.cs:103-106), окно следует за автоматом через действия строк (реестр FlowActions, раздел 5).

## 4. Ступень Play: как вид и фича узнают о смене шага

- Шаг ступени Play пишет только автомат: по строке таблицы (координатор, Jump), программным переходам (NoteProgram), границе ступени и водителям проверок/снимков (комментарий AttemptFlow.cs:3-5). Водитель IGameChecks.StagePlay(string step) (MainWindow.Play.cs:245-257): attemptFeature.StagePlay(step) и, если stage == Stage.Play, machine.Jump(FlowState.Play(step)) - прямой Jump в окно, без координатора и без строки flow.
- Фича читает шаг через IAttemptFlow.Step: AttemptFlags (Attempt/AttemptFlags.cs:18, 21) вычисляет признаки хода из flow.Step: PreviewMode (28), FinalShown (31), StartGate (34), ResumeCountdown (37), StopPoseRollback (40), PauseMenuOpen (44); потребители: Attempt/AttemptPlayback.cs:59 (Paused и не FinalShown), :105 (StartGate), :109, :114, :326, :331, :343, :436.
- Вид (экраны паузы): «тонкие методы экранов паузы (T111f3b3): вид поднимает событие, окно подаёт команду Press, экран меняет действие таблицы» (MainWindow.Input.cs:590-595): PauseViewsOpen (592) → attemptFeature.OpenPauseViewsScreen(); PauseSecondRowOpen (593) → OpenPauseSecondRow(); PauseMainRow (594) → OpenPauseMainRow(); PauseCameraPage (595) → TurnPauseCameraPage(+1/-1 по PageNext/PagePrev).
- Обновление экранов при действии: PauseSecondView (577-581): PickSecondView(...) затем RefreshPauseCameraScreens(); PauseViewsCount (582-586): SetViewsCount(...) затем RefreshPauseCameraScreens().
- События окна/медиа → Emit: FinishPlayback (MainWindow.Play.cs:197) → PlaybackEnded; PauseScreensClosedByWindow (202) → PauseScreensClosed; CountdownTick (208) → CountdownTick; сама фича: Features/AttemptFeature.cs:868 → flow.Emit(StopPoseFired, ...). Дальше действие таблицы зовёт метод фичи: CountdownEnd → attemptFeature.CountdownEnd(step.From.Name) (MainWindow.Input.cs:569), AttemptFinish → AttemptFinish (565), PauseCameraClose (541), PauseViewsClose (542) - комментарии «действие по эффекту (B5): шаг пишет автомат».
- UserInput (Input/UserInput.cs:13-16): единственный вход команд, второй подписчик раковины отсутствует по построению; события попытки (CountdownTick, StartPoseHeld, PlaybackEnded, StopPoseFired, PauseScreensClosed, строки 78-85) подаются только с источником Program, иначе ArgumentException (64-71); каждый вызов маршалера в поток интерфейса ровно один (73-75); раковина - coordinator.Handle (MainWindow.cs:1624-1625, маршалер Dispatcher.BeginInvoke 1626-1636).
- События «шаг сменился» для вида нет: вид и фича не подписываются на смену шага; вид двигают действия реестра, фича - чтением Step/AttemptFlags.

## 5. Реестры действий и условий

FlowActions (tools/player_trial/Flow/FlowActions.cs, 63 строки):
- Dictionary<string, (Action<FlowStep> Handler, string? Reason)> с StringComparer.Ordinal (17-18).
- Register(string action, Action<FlowStep> handler, string? reason = null) (23-36): пустое имя - ArgumentException; повтор имени - InvalidOperationException «действие уже зарегистрировано»; reason - необязательная причина журнала для смен не от ввода (часы, поза остановки, конец носителя), её ставит координатор до смены шага.
- ReasonOf(string) (40-43): причина по имени, имени нет или причины нет - null.
- Execute(FlowStep) (46-54): имя не зарегистрировано - InvalidOperationException «действие не зарегистрировано»; иначе Handler(step).
- IsRegistered(string) (58-61): поверхность проверки подключения окна.

FlowGuards (tools/player_trial/Flow/FlowGuards.cs, 61 строка):
- Dictionary<string, Func<FlowStep, bool>>, StringComparer.Ordinal (17-18).
- Register(string guard, Func<FlowStep, bool> condition) (22-35): пустое имя - ArgumentException; повтор - InvalidOperationException «условие уже зарегистрировано».
- Pass(FlowStep) (39-52): Guard пуст - истина; имя не зарегистрировано - InvalidOperationException «условие не зарегистрировано»; условие читает данные и прежний шаг, ничего не меняет.
- IsRegistered(string) (56-59).

Помощники окна (tools/player_trial/MainWindow.Input.cs):
- RegisterFlowActions() (489-596) и RegisterFlowGuards() (602-616).
- CancelRow(string action, Action<FlowStep> code) (621-632): регистрирует действие-обёртку: сначала AnswerHead(false) («нет» экрана-вопроса, S121); оно сработало - return, иначе code(step).
- ResumeRow(FlowStep, Action) (637-...): для команды Cancel сначала «нет» экрана-вопроса, как у настоящих строк «нет».
- Зарегистрированные действия из брифа (файл:строка):
  - LegacyHeadYes (492-502): задержка кивка в AccuracyLow (S130), затем AnswerHead(true);
  - LegacyHeadNo (503): AnswerHead(false);
  - LegacyTutorialShake (504-510): на шаге Shake обучения NextTutorialStep();
  - LegacyCameraRowBack (511): preGame.CameraRowBack();
  - LegacyCloseProfiles (512): CancelRow, preGame.GoBack() - путь ведёт по ProfileReturnScreen/remeasureProfileId, мост до внутренних шагов (T111f4);
  - LegacyCancelEditor (513): CancelRow, preGame.GoBack() - путь ведут editBack/editBackCloses, мост до внутренних шагов (T111f4);
  - HeaderBack (520): preGame.GoBack() - «назад» шапки ведёт через таблицу в тот же GoBack();
  - ShowMenu (524): CancelRow, preGame.Show(PreGameScreen.Menu); рядом ShowStyles (525), ShowRecords (526), ShowCamera (527), CardBack (528), ProfileBack (529), ShowProfileEdit (530).
- Действия ступени Play (552-595): Start, StartHeld, Restart, RestartHeld, RestartCountdown, Pause, PauseByStopPose (причина «поза остановки танца»), PrepareEnd*, PauseCameraOpen, PauseAndOpenPauseCamera, AttemptFinish (причина «конец трека»), PreviewEnd, PreviewCountdownEnd, CountdownTickStep, CountdownEnd (причина «часы: отсчёт»), CountdownRestart, LeaveAttempt, LeaveFinal, SwitchAngle, PauseSecondView, PauseViewsCount, PreviewEndByCarrier, PreviewEndByPose, PauseViewsOpen, PauseSecondRowOpen, PauseMainRow, PauseCameraPage; Resume/ResumeTail/ResumeWithRollback/RestartFromEnd через ResumeRow (537-540); PauseCameraClose (541), PauseViewsClose (542) через CancelRow.
- Условия (604-615): PlayGuards.GateWanted, CountdownRunning, CountdownNotLastTick, CarrierOpen, CarrierClosed, CarrierAtEnd, MusicEnded, CarrierMoving, Rollback (PlaySteps.HasStopSuffix(step.From.Step)), GameUi, CameraScreensOnPlay, AngleAvailable.

## 6. Строки таблицы до игры (src/DanceLab.Core/Flow/PlayerFlow.Screens.cs, 94 строки)

Комментарий 1-7: мосты - LegacyCameraRowBack (возврат по ряду камеры), LegacyCloseProfiles (закрытие по ProfileReturnScreen), LegacyCancelEditor (editBack и editBackCloses); 23 экрана, у Menu строк нет.

| Экран (состояние) | Вид команды | Цель (куда) | Действие | строка |
| Login | Confirm | Login (то же) | LegacyHeadYes | 21 |
| Login | Cancel | Login (то же) | LegacyHeadNo | 22 |
| Styles | Cancel | Menu | ShowMenu | 24 |
| Styles | Back | Menu | HeaderBack | 25 |
| Records | Cancel | Styles | ShowStyles | 27 |
| Records | Back | Styles | HeaderBack | 28 |
| Record | Cancel | Records | ShowRecords | 30 |
| Record | Back | Records | HeaderBack | 31 |
| Camera | Cancel | Camera (то же) | LegacyCameraRowBack | 33 |
| Camera | Back | Camera (то же) | LegacyCameraRowBack | 34 |
| Views | Cancel | Camera | ShowCamera | 36 |
| Views | Back | Camera | HeaderBack | 37 |
| SceneCheck | Confirm | SceneCheck (то же) | LegacyHeadYes | 39 |
| SceneCheck | Cancel | SceneCheck (то же) | LegacyHeadNo | 40 |
| SceneCheck | Back | Menu | HeaderBack | 41 |
| SceneParams | Confirm | SceneParams (то же) | LegacyHeadYes | 43 |
| SceneParams | Cancel | Menu | ShowMenu | 44 |
| SceneParams | Back | Menu | HeaderBack | 45 |
| Scene3d | Cancel | Menu | ShowMenu | 47 |
| Scene3d | Back | Menu | HeaderBack | 48 |
| Settings | Cancel | Menu | ShowMenu | 50 |
| Settings | Back | Menu | HeaderBack | 51 |
| Profiles | Cancel | Profiles (то же) | LegacyCloseProfiles | 53 |
| Profiles | Back | Profiles (то же) | LegacyCloseProfiles | 54 |
| Profile | Cancel | Profiles | ProfileBack | 56 |
| Profile | Back | Profiles | HeaderBack | 57 |
| ProfileEdit | Cancel | ProfileEdit (то же) | LegacyCancelEditor | 59 |
| ProfileEdit | Back | ProfileEdit (то же) | LegacyCancelEditor | 60 |
| ProfileColours | Cancel | ProfileEdit | ShowProfileEdit | 62 |
| ProfileColours | Back | ProfileEdit | HeaderBack | 63 |
| ProfileDelete | Cancel | Profile | ProfileBack | 65 |
| ProfileDelete | Back | Profile | HeaderBack | 66 |
| History | Cancel | Profile | ProfileBack | 68 |
| History | Back | Profile | HeaderBack | 69 |
| NextUp | Cancel | Profile | ProfileBack | 71 |
| NextUp | Back | Profile | HeaderBack | 72 |
| Measures | Cancel | Profile | ProfileBack | 74 |
| Measures | Back | Profile | HeaderBack | 75 |
| PreviewOffer | Cancel | Record | CardBack | 77 |
| PreviewOffer | Back | Record | HeaderBack | 78 |
| PreviewDone | Cancel | Record | CardBack | 80 |
| PreviewDone | Back | Record | HeaderBack | 81 |
| Tutorial | Cancel | Tutorial (то же) | LegacyTutorialShake | 83 |
| Tutorial | Back | Menu | HeaderBack | 84 |
| SceneSetup | Confirm | SceneSetup (то же) | LegacyHeadYes | 86 |
| SceneSetup | Cancel | SceneSetup (то же) | LegacyHeadNo | 87 |
| SceneSetup | Back | Menu | HeaderBack | 88 |
| Stub | Cancel | Menu | ShowMenu | 90 |
| Stub | Back | Menu | HeaderBack | 91 |

## 7. Тесты (tests/DanceLab.View.Tests)

- FlowCoordinatorOutcomeTests.cs:80 Handle_WindowStateEqualsTo_NoWindowRemainedText; :101 Handle_WindowStateOutsideOutcomes_FlowLineEndsWithWindowRemained; :121 Handle_GateWantedTrue_RestartHeld_WaitsStartPose; :144 Handle_Bridge_WindowStateDiffersFromTo_NoCheck.
- FlowCoordinatorDenyTests.cs:86 Handle_AllVariantsDenied_NoStateChange_OneDenyLine; :111 Handle_AllVariantsDenied_PressWithTarget_BracketsInLine; :134 Handle_AllVariantsDenied_PressWithoutTarget_EmptyBrackets; :157 Handle_FirstVariantDenied_SecondPasses_SecondExecuted; :186 Handle_GuardNotRegistered_Throws_StateKept.
- FlowCoordinatorQueueTests.cs:102 Action_SubmitsCommand_SecondRunsAfterFirst_SeesPostSubmitValue; :131 Chain_OfThreeCommands_RunsInSubmissionOrder; :165 QueuedCommand_WithoutRow_DoesNothing; :182 SecondActionThrows_Propagates_QueueCleared_NextRunsNormally; :216 QueuedCommand_DeniedByGuards_OnlyDenyLine.
- AttemptFlowTests.cs:46 Emit_SubmitsSameKindAndTarget_FromProgram_OneMarshalPerCommand; :73 Step_OnPlayStage_NameWithoutPrefix_OutsideStage_Empty.
- AttemptProgramStepTests.cs:68 BeginPreview_OnPlayStage_NotesProgramTransitionToPreview; :83 BeginPreview_FromLibrary_NotesProgramTransitionToPreview; :125 StartAttempt_WithoutGate_NotesProgramTransitionToCountdown; :141 StartAttempt_WithGate_NotesProgramTransitionToWaitStartPose; :40, :54, :97, :112, :157 - случаи «NoStep» (шаг не ставится вне переходов).
- Есть ещё (имена из каталога, содержимое не читалось): FlowCoordinatorTests.cs, FlowCoordinatorBoundaryTests.cs, FlowCoordinatorBridgeTests.cs, FlowCoordinatorReasonTests.cs, FlowCoordinatorRestartFamilyTests.cs, FlowCoordinatorPlayPauseFamilyTests.cs, FlowCoordinatorPauseScreensFamilyTests.cs, FlowCoordinatorPreviewCarrierFamilyTests.cs, MainWindowFlowWiringTests.cs, FlowActionsTests.cs, FlowGuardsTests.cs, StubAttemptFlow.cs.

## 8. Что непонятно

1. Цепочка внутри AttemptFeature от вызова OpenPauseViewsScreen / RefreshPauseCameraScreens до конкретного элемента экрана паузы не прослежена (Features/AttemptFeature.cs читался только grep-ом).
2. Кто ставит первый шаг при входе в попытку: строка Start через координатор или правило границы в Transition (путь attemptFeature.Start не читался).
3. Формат и семантика строки причины journal.Reason относительно строки flow - спека specs/player/trial-debug-journal.md («Строка flow») не читалась, вне перечня файлов брифа.
4. Нет ли у координатора ещё одного потребителя, кроме UserInput (метод Handle передан как раковина, MainWindow.cs:1625), - полный grep по слову coordinator делался по ограниченному набору шаблонов.
5. IGameChecks.StagePlay (MainWindow.Play.cs:250-257) пишет шаг в автомат прямым Jump, из кода строка flow при этом не пишется; подтверждающего места в спеке не проверено.
