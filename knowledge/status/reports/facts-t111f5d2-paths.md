# Разведка T111f5d2: путь жеста к кнопке, отказ автомата, регистрации действий
Дата: 24.12.2026

## 1. Путь жеста к кнопке до игры

Читатели Gesture.GetAction (поиск по всем *.cs в tools, src, tests):
- tools/player_trial/Gesture.cs:15: объявление public static Action? GetAction(DependencyObject), читает attached property Gesture.Action.
- tools/player_trial/GestureController.cs:769: в Activate для элемента без FlowDecl.Kind вызывает Gesture.GetAction(element)?.Invoke() (временный мост).
- tools/player_trial/MainWindow.Input.cs:408: фильтр целей наведения: элемент годится, если это включённая Button или у него Gesture.GetAction не null.
- tools/player_trial/Regression/PreGameStylesRecordsRegression.cs:166: (Gesture.GetAction(comboCard!) as Action)?.Invoke(), коммент «тот же путь, что клик мышью и жест».
- tools/player_trial/Regression/PreGameStylesRecordsRegression.cs:236: то же для anyaCard.
- tests/DanceLab.View.Tests/LayoutFitsTargets.cs:168: тот же фильтр целей, что MainWindow.Input.cs:408.

Файлы tools/player_trial/Input/:
- GestureInput.cs:30-40: подписки на события GestureController: Shake, FreeNod, Activated, SideArm, Foot.
- GestureInput.cs:44-53 Shake: journal.Input("shake", ...); вне режима Game выход; иначе input.Cancel(FlowSource.Gesture).
- GestureInput.cs:57-66 Nod (кивок без выбранного элемента): journal.Input("nod", ...); вне Game выход; иначе input.Confirm(FlowSource.Gesture).
- GestureInput.cs:73-94 Activated (кивок на наведённом элементе): вне Game выход; нет FlowDecl.GetKind - выход; Press - input.Press(FlowDecl.GetTarget(element), Gesture); другой вид - input.Submit(new FlowCommand(kind, null, Gesture)).
- GestureInput.cs:98-106 SideArm (вторая рука): вне Game выход; иначе input.Confirm(FlowSource.Gesture).
- GestureInput.cs:111-131 Foot: правая нога - input.Confirm(Gesture), левая - input.Cancel(Gesture), None и не Game - ничего.
- GestureInput.cs:136-144 TurnPage: input.Submit(PageNext при delta>0 иначе PagePrev, источник Gesture).
- PointerInput.cs:35-52 OnClick: если OriginalSource Button и FlowDecl.GetKind есть - Press даёт input.Press(FlowDecl.GetTarget(button), Pointer), другой вид - input.Submit(команда вида, Pointer).
- UserInput.cs:30-45: Confirm/Cancel/Back строят FlowCommand и зовут Submit.
- UserInput.cs:49-57 Press(targetId, source): пустая цель - ArgumentException, в раковину не уходит; иначе Submit(Press, targetId, source).
- UserInput.cs:64-75 Submit: события попытки (CountdownTick, StartPoseHeld, PlaybackEnded, StopPoseFired, PauseScreensClosed) только с источником Program, иначе ArgumentException; команда уходит в раковину через marshalToUi.

Мост без команды:
- GestureController.cs:755-771 Activate: всегда поднимает Activated; если FlowDecl.GetKind(element) не null - return (команду подаёт GestureInput); иначе у Button RaiseEvent(Button.ClickEvent), у прочих Gesture.GetAction(element)?.Invoke().

Ответ на отдельный вопрос: при объявленной FlowDecl.Kind команда попадает в UserInput (Press или Submit) и далее в раковину автомата; при необъявленной Gesture.Action вызывается сразу (GestureController.cs:769), минуя автомат состояний.

## 2. Клик без объявленной команды и отказ автомата

- PointerInput.cs:32-34 (коммент) и 37-51 (код): у кнопки без FlowDecl.GetKind PointerInput ничего не делает, её собственные обработчики Click действуют как раньше (временный мост, «Нажатие цели - один путь»).
- FlowMachine.cs:46-64 Rows: точного ключа нет и префиксного тоже - возвращается пустой список NoRows, состояние не меняет.
- FlowMachine.cs:72-83 Find: первый вариант с истинным условием; ни один не прошёл - null, состояние не меняет.
- FlowCoordinator.cs:120-124: edge == null и denied пуст - return; коммент «строки нет - команда ничего не делает (принцип 9)». Ни строки журнала, ни текста отказа, ни смены состояния.
- FlowCoordinator.cs:127-128: отказ есть только когда строки найдены, но все условия (Guard) ложны: journal.Note("flow", Head(...) + "; отказано: " + имена Guard), состояние и действие не меняются.
- FlowCoordinator.cs:137-153: при найденной строке - journal.Reason(причина), machine.Jump(edge.To), actions.Execute(step), затем строка flow и при расхождении «; окно осталось: <имя>»; для строк-мостов (Action с префикса Legacy) сверка не делается.
- FlowCoordinator.cs:157-166 Head: формат начала строки flow: «откуда.Name → куда.Name; Kind; [цель для Press]; Source».
- FlowCoordinator.cs:42-54: FlowCoordinator - раковина UserInput (машина, действия, условия, журнал, readState).

## 3. Регистрации действий: MainWindow.Input.cs, RegisterFlowActions (строки 489-596)

Мосты (Action начинается с Legacy, координатор для них не делает сверку окна):
- LegacyHeadYes (492-502): AnswerHead(true), «да» кивком; при источнике Gesture на шаге AccuracyLow в первые AccuracyLowNodDelaySec ничего не делает (S130).
- LegacyHeadNo (503): AnswerHead(false), «нет» покачиванием.
- LegacyTutorialShake (504-510): на шаге обучения Shake зовёт NextTutorialStep(), обучение пройдено.
- LegacyCameraRowBack (511): preGame.CameraRowBack(), возврат по ряду камеры.
- LegacyCloseProfiles (512): preGame.GoBack(), путь по ProfileReturnScreen/remeasureProfileId.
- LegacyCancelEditor (513): preGame.GoBack(), путь по editBack/editBackCloses.
- HeaderBack (520): preGame.GoBack(), «назад» шапки.

Настоящие строки «нет» (через CancelRow, 621-632: сначала AnswerHead(false), сработало - действие не исполняется):
- ShowMenu (524): preGame.Show(Menu), в главное меню.
- ShowStyles (525): Show(Styles), к стилям.
- ShowRecords (526): Show(Records), к записям.
- ShowCamera (527): Show(Camera), к камере.
- CardBack (528): preGame.GoBack(), закрытие карточки.
- ProfileBack (529): preGame.GoBack(), из профиля назад.
- ShowProfileEdit (530): preGame.GoBack(), из цветов профиля в редактор.

Ступень Play:
- Resume (537): ResumeRow + attemptFeature.Resume(); ResumeRow (637-645) на Cancel сначала «нет» экрана-вопроса.
- ResumeTail (538): attemptFeature.ResumeTail().
- ResumeWithRollback (539): attemptFeature.ResumeWithRollback().
- RestartFromEnd (540): attemptFeature.RestartFromEnd(step.From.Name).
- PauseCameraClose (541): attemptFeature.PauseCameraClose().
- PauseViewsClose (542): attemptFeature.ClosePauseViewsToCamera().
- Start (552): attemptFeature.Start().
- StartHeld (553): attemptFeature.StartHeld(step.From.Name).
- Restart (554): attemptFeature.Restart(step.From.Name).
- RestartHeld (555): attemptFeature.RestartHeld(step.From.Name).
- RestartCountdown (556): attemptFeature.RestartCountdown(step.From.Name).
- Pause (557): attemptFeature.Pause().
- PauseByStopPose (558): attemptFeature.PauseByStopPose(Targets.Number(step)), причина «поза остановки танца».
- PrepareEnd (559), PrepareEndTail (560), PrepareEndRestart (561), PrepareEndHalted (562): методы attemptFeature, причина «часы: отсчёт».
- PauseCameraOpen (563): attemptFeature.PauseCameraOpen().
- PauseAndOpenPauseCamera (564): attemptFeature.PauseAndOpenPauseCamera().
- AttemptFinish (565): attemptFeature.AttemptFinish(), причина «конец трека».
- PreviewEnd (566): StopPreviewByButton(), метод окна.
- PreviewCountdownEnd (567): attemptFeature.PreviewCountdownEnd().
- CountdownTickStep (568): attemptFeature.CountdownTickStep().
- CountdownEnd (569): attemptFeature.CountdownEnd(step.From.Name).
- CountdownRestart (570): attemptFeature.CountdownRestart().
- LeaveAttempt (571): BackToLibrary(), метод окна.
- LeaveFinal (572): FinalToTracks(), метод окна.
- SwitchAngle (576): SwitchAngle(Targets.AfterColon(step)), аргумент составной цели.
- PauseSecondView (577-581): PickSecondView(Targets.Number(step)) + RefreshPauseCameraScreens().
- PauseViewsCount (582-586): SetViewsCount(Targets.Number(step)) + RefreshPauseCameraScreens().
- PreviewEndByCarrier (587): attemptFeature.PreviewEndByCarrier(), причина «конец трека».
- PreviewEndByPose (588): attemptFeature.PreviewEndByPose(), причина «поза остановки танца».
- PauseViewsOpen (592): attemptFeature.OpenPauseViewsScreen().
- PauseSecondRowOpen (593): attemptFeature.OpenPauseSecondRow().
- PauseMainRow (594): attemptFeature.OpenPauseMainRow().
- PauseCameraPage (595): attemptFeature.TurnPauseCameraPage(+1 при PageNext, иначе -1).

Условия строк (отдельный реестр, RegisterFlowGuards 602-616): GateWanted, CountdownRunning, CountdownNotLastTick, CarrierOpen, CarrierClosed, CarrierAtEnd, MusicEnded, CarrierMoving, Rollback, GameUi, CameraScreensOnPlay, AngleAvailable.

## 4. Таблица экранов до игры: src/DanceLab.Core/Flow/PlayerFlow.Screens.cs

Формат строки: (вид команды, цель, действие). Условий (Guard) в файле нет ни у одной строки; заголовок 13: 23 экрана, у Menu строк нет.

- Login (20-22): Confirm, цель Login, действие LegacyHeadYes; Cancel, цель Login, LegacyHeadNo.
- Styles (23-25): Cancel, Menu, ShowMenu; Back, Menu, HeaderBack.
- Records (26-28): Cancel, Styles, ShowStyles; Back, Styles, HeaderBack.
- Record (29-31): Cancel, Records, ShowRecords; Back, Records, HeaderBack.
- Camera (32-34): Cancel, Camera, LegacyCameraRowBack; Back, Camera, LegacyCameraRowBack.
- Views (35-37): Cancel, Camera, ShowCamera; Back, Camera, HeaderBack.
- SceneCheck (38-41): Confirm, SceneCheck, LegacyHeadYes; Cancel, SceneCheck, LegacyHeadNo; Back, Menu, HeaderBack.
- SceneParams (42-45): Confirm, SceneParams, LegacyHeadYes; Cancel, Menu, ShowMenu; Back, Menu, HeaderBack.
- Scene3d (46-48): Cancel, Menu, ShowMenu; Back, Menu, HeaderBack.
- Settings (49-51): Cancel, Menu, ShowMenu; Back, Menu, HeaderBack.
- Profiles (52-54): Cancel, Profiles, LegacyCloseProfiles; Back, Profiles, LegacyCloseProfiles.
- Profile (55-57): Cancel, Profiles, ProfileBack; Back, Profiles, HeaderBack.
- ProfileEdit (58-60): Cancel, ProfileEdit, LegacyCancelEditor; Back, ProfileEdit, LegacyCancelEditor.
- ProfileColours (61-63): Cancel, ProfileEdit, ShowProfileEdit; Back, ProfileEdit, HeaderBack.
- ProfileDelete (64-66): Cancel, Profile, ProfileBack; Back, Profile, HeaderBack.
- History (67-69): Cancel, Profile, ProfileBack; Back, Profile, HeaderBack.
- NextUp (70-72): Cancel, Profile, ProfileBack; Back, Profile, HeaderBack.
- Measures (73-75): Cancel, Profile, ProfileBack; Back, Profile, HeaderBack.
- PreviewOffer (76-78): Cancel, Record, CardBack; Back, Record, HeaderBack.
- PreviewDone (79-81): Cancel, Record, CardBack; Back, Record, HeaderBack.
- Tutorial (82-84): Cancel, Tutorial, LegacyTutorialShake; Back, Menu, HeaderBack.
- SceneSetup (85-88): Confirm, SceneSetup, LegacyHeadYes; Cancel, SceneSetup, LegacyHeadNo; Back, Menu, HeaderBack.
- Stub (89-91): Cancel, Menu, ShowMenu; Back, Menu, HeaderBack.

## 5. Журнал

- Features/SessionJournal.cs не существует: класс SessionJournal лежит в tools/player_trial/SessionJournal.cs (поиск «class SessionJournal»).
- MainWindow.Journal.cs: по шаблонам event/view/hover совпали только строки 129 и 131 (подстрока view внутри preview: data/preview/sessions в PreviewSessionDirCount). Отдельных строк видов event/view/hover про события экранов файл не пишет.
- События экранов до игры сегодня пишутся как строки state через наблюдателей (MainWindow.Journal.cs:40-64 RegisterJournalWatchers): watcher «screen» (строка 44) пишет preGame.CurrentScreen на ступени PreGame; watcher «stage» (43); watcher «ui» (45).
- hover не отдельная строка: GestureController.cs:160 journal?.Watch("hover", HoverWatch, "курсор жеста"), значение 716-721 (подпись выбранной цели или «нет»); строка пишется как state с именем hover.
- Формат строки журнала: SessionJournal.cs:441-468 WriteLine: JSON-объект, ключи всегда в порядке seq, t, kind, what, from, to, reason, details; по строке на событие, сразу на диск (73-77 AutoFlush).
- Виды строк класса: start (108), state (419), input (215-225), Note(kind) произвольный - им пишутся event и flow (240-258), sensor (264-280), slow (197-205), error (283-311), exit (325).
- Примеры Note("event", ...) сегодня: голос MainWindow.Input.cs:700, запись скелета MainWindow.Capture.cs:590, видео не открылось MainWindow.cs:1336, попытка окончена Attempt/AttemptPlayback.cs:388 и другие; про события видов до игры среди них ничего.
- Клики кнопок пишутся: MainWindow.cs:1083-1095, RegisterClassHandler на ButtonBase.ClickEvent один раз на процесс; строка 1092 owner.journal?.Input("click", ElementLabels.Label(button)); имя кнопки - Name, иначе текст Content, иначе тип (коммент 1079-1082).

## 6. Тесты подписок на события видов до игры (tests/DanceLab.View.Tests)

- RecordOpened: не подтвердил, совпадений в tests/DanceLab.View.Tests нет.
- StartRequested: не подтвердил, совпадений нет.
- TutorialRequested: не подтвердил, совпадений нет.
- ProfileOpened: GestureHeadTests.cs:187, тест HeadAnswer_ByScreens_QuestionsGetButtonActions (162): подписка chrome.ProfileOpened; после HeadAnswer.No! на экране входа проверяет, что «нет» делает то же, что кнопка «Выбрать профиль» (193-194).
- SceneSetupNext: GestureHeadTests.cs:240, тот же тест: подписка chrome.SceneSetupNext; после HeadAnswer.Yes! на шаге Diagonal проверяет «диагональ: кивок Дальше» (249-250).
- SceneSetupFeatureTests.cs:106, 117, 130 (GoSceneSetupNext_*): это методы фичи feature.GoSceneSetupNext() (108, 122, 136), не подписки на событие вида; проверяют no-op без активности, no-op не на той ступени, выбор диагонали и экран Ready.
