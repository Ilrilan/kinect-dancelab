# Разведка ex13: остаток T111f4k
Файлы: src/DanceLab.Core/Flow, tools/player_trial, tests. Спека: specs/player/trial-pregame-states.md, строки задачи 403 (T111f4h) и 406 (T111f4k).

## 1. Пары ответов вида (HeadAnswer)
Объявление: tools/player_trial/PreGameChrome.cs:544 (Action? Yes, Action? No); HasHeadAnswer: PreGameChrome.cs:547.
Единственный исполнитель пары: окно, AnswerHead (MainWindow.Input.cs:438-454). Прочие читатели: HasHeadAnswer (вид и тесты), регрессии (п.7).

| где | файл:строка | метод | экран, шаг или условие | Yes зовёт | No зовёт | строки Confirm/Cancel таблицы на том же месте |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | PreGameChrome.Login.cs:764 | RebuildLoginButtons | Login, вопрос «Играем вдвоём?» (LoginDuoConfirmOffer, шаги Counting и Question) | DuoConfirmRequested (окно: EnterDuoMode, MainWindow.Flow.Login.cs:124,153) | DuoDeclineRequested (DeclineDuoConfirm, MainWindow.Flow.Login.cs:125,159) | у шагов Counting и Question клеток Confirm/Cancel нет; строка экрана Login: Confirm LegacyHeadYes, Cancel LegacyHeadNo (PlayerFlow.Screens.cs:23-24), копируется в шаги |
| 2 | PreGameChrome.Login.cs:787 | RebuildLoginButtons | Login, шаг Done.Known | LoginAccepted (EnterAsCurrentProfile, MainWindow.Flow.Login.cs:86) | null | PlayerFlow.PreGame.Login.cs:88-91: Confirm Login.ThisIsMe (node.EnterAsCurrentProfile, MainWindow.Flow.Login.cs:181) и Press та же цель; клетки Cancel нет, мост LegacyHeadNo наследуется (No пуст, ничего не делает) |
| 3 | PreGameChrome.Login.cs:792 | RebuildLoginButtons | Login, шаг Done.Suggest | LoginAccepted (EnterAsCurrentProfile) | ProfileOpened (OpenProfiles, MainWindow.Flow.Profiles.cs:46) | PlayerFlow.PreGame.Login.cs:95-100: Confirm Login.ThisIsMe, Cancel Login.PickProfile (OpenProfilesFromLogin, MainWindow.Flow.Login.cs:192), Press обе кнопки |
| 4 | PreGameChrome.Login.cs:801 | RebuildLoginButtons | Login, шаг Done.None | OpenNewProfileScreen (локальная функция ряда) | ProfileOpened (OpenProfiles) | PlayerFlow.PreGame.Login.cs:104-108: Confirm Login.NewProfile (OpenNewProfileScreen, MainWindow.Flow.Login.cs:182), Cancel Login.PickProfile, Press обе |
| 5 | PreGameChrome.Login.cs:813 | RebuildLoginButtons | Login, шаги TimedOut.Known и TimedOut.Suggest (No: PickProfile только при suggest) | LoginAccepted | PickProfile или null | PlayerFlow.PreGame.Login.cs:113-122: TimedOut.Known Confirm без Cancel; TimedOut.Suggest Confirm и Cancel |
| 6 | PreGameChrome.Login.cs:819 | RebuildLoginButtons | Login, шаг TimedOut.None | PickProfile (OpenProfiles) | PickProfile | PlayerFlow.PreGame.Login.cs:123-127: Confirm и Cancel обе Login.PickProfile |
| 7 | PreGameChrome.SceneCheck.cs:196 | RebuildSceneCheck | SceneCheck, шаги NoScreen и Failed (sceneCheckNoScreen, sceneCheckOverTolerance) | SceneSetupRequested (StartSceneSetup, MainWindow.Flow.Scene.cs:119; строкой: node.StartSceneSetup, MainWindow.Flow.Scene.cs:193) | SceneCheckSkipped (SkipSceneCheck, MainWindow.Flow.Scene.cs:103; строкой: MainWindow.Flow.Scene.cs:181) | PlayerFlow.PreGame.Scene.cs:63-66 и 75-78: Confirm SceneSetup.Requested (на шаг Diagonal) и Cancel в Menu на обоих шагах |
| 8 | PreGameChrome.SceneParams.cs:124 | RebuildSceneParams | SceneParams, шаг NoScene (!SceneKnown) | SceneSetupRequested (StartSceneSetup) | null | PlayerFlow.PreGame.Scene.cs:123-125: Confirm SceneSetup.Requested; Cancel и Back из строки экрана (PlayerFlow.Screens.cs:63-64) |
Сбросы (null, null): PreGameChrome.Login.cs:393 (уход с входа вдвоём), 748 (начало RebuildLoginButtons); PreGameChrome.SceneCheck.cs:122; PreGameChrome.SceneParams.cs:76; PreGameChrome.Navigation.cs:166 (Show, единый вход смены экрана); PreGameChrome.SceneSetup.cs:224, 263, 296 (пары шагов настройки сняты, T111f4d, кивок и покачивание идут Confirm и Cancel таблицы).
Итог: пары мест 2-8 дублируют строки таблицы (за действиями строк те же методы фич). Единственный путь пара остаётся на шагах Counting и Question (вопрос «Играем вдвоём?», место 1): клеток Confirm/Cancel у шагов нет, мосты LegacyHeadYes/LegacyHeadNo зовут AnswerHead, он исполняет пару. На шаге Remeasure мосты экрана наследуются (тест PlayerFlowPreGameLoginStepRowsTests.cs:184-187), своей пары вид там не ставит. На шаге Duo клетки Confirm/Cancel есть (PlayerFlow.PreGame.Login.cs:175-176, Duo.VoiceYes/VoiceNo, MainWindow.Flow.Login.cs:201-202); чем ставится пара, которую требует регрессия DuoRegression.cs:551, поиском не подтвердил (все присваивания пары перечислены выше; противоречие с тестом вида LoginDuoAnswerTests.cs:60 DuoLogin_HeadAnswerPair_NotSet не разрешал).
Вызовы AnswerHead: только MainWindow.Input.cs:507 (мост LegacyHeadYes), 509 (мост LegacyHeadNo), 631 (CancelRow), 645 (ResumeRow).

## 2. Мосты Legacy
Строки таблицы с Legacy: одна, экран Login (PlayerFlow.Screens.cs:22-24): Confirm LegacyHeadYes, Cancel LegacyHeadNo. Снимок тестов: tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs:83.
Регистрации в окне (MainWindow.Input.cs, RegisterFlowActions):

| имя | строка | тело | строки таблицы с этим действием |
| --- | --- | --- | --- |
| LegacyHeadYes | 498-508 | задержка кивка на AccuracyLow (sceneSetupActive, SceneSetupAccuracyLowNodAllowed), затем AnswerHead(true) | Login Confirm (Screens.cs:23); проверка AccuracyLow на этом пути недостижима: шаг AccuracyLow имеет свою клетку Confirm с условием AccuracyLowNodAllowed (PlayerFlow.PreGame.Scene.cs:108) |
| LegacyHeadNo | 509 | AnswerHead(false) | Login Cancel (Screens.cs:24) |
| LegacyTutorialShake | 510-516 | покачивание на шаге Shake: NextTutorialStep | нет (клетка Cancel снята T111f4f, PlayerFlow.Screens.cs:98; ведёт строка шага Shake) |
| LegacyCameraRowBack | 517 | preGame.CameraRowBack() | нет (сняты T111f4c; Back и Cancel шагов Camera ведут CameraRowBack: PlayerFlow.PreGame.Record.cs:127,130, MainWindow.Flow.Record.cs:158) |
| LegacyCloseProfiles | 518 (через CancelRow) | preGame.GoBack() | нет (шаги Profiles ведут ProfileClose, PlayerFlow.PreGame.Profiles.cs:90-108) |
| LegacyCancelEditor | 519 (через CancelRow) | preGame.GoBack() | нет (шаги ProfileEdit ведут ProfileEditCancel, PlayerFlow.PreGame.Profiles.cs:140-159) |
Итого: четыре регистрации без строк таблицы (LegacyTutorialShake, LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor) сегодня недостижимы из таблицы.
Тело AnswerHead (MainWindow.Input.cs:438-454): если uiMode не Game, stage не PreGame или жесты выключены, false; берёт preGame.HeadAnswer, выбирает Yes/No по аргументу; null: false; иначе исполняет действие и возвращает true. Зовут: мосты LegacyHeadYes/LegacyHeadNo и обёртки CancelRow/ResumeRow (п.1, п.3).

## 3. Обёртки CancelRow и ResumeRow
CancelRow (MainWindow.Input.cs:627-638): регистрирует действие, которое сначала зовёт AnswerHead(false); если «нет» экрана-вопроса исполнено, действие строки не выполняется, иначе исполняется переданный код.
ResumeRow (MainWindow.Input.cs:643-651): для команды Cancel сначала AnswerHead(false); было: return; иначе code().
Регистрации через CancelRow:

| строка | имя действия | код | строки таблицы |
| --- | --- | --- | --- |
| 518 | LegacyCloseProfiles | preGame.GoBack() | нет |
| 519 | LegacyCancelEditor | preGame.GoBack() | нет |
| 530 | ShowMenu | preGame.Show(Menu) | Cancel экрана Styles (Screens.cs:26) |
| 531 | ShowStyles | preGame.Show(Styles) | Cancel экрана Records (Screens.cs:29) |
| 532 | ShowRecords | preGame.Show(Records) | Cancel экрана Record (Screens.cs:32) |
| 533 | ShowCamera | preGame.Show(Camera) | Cancel экрана Views, оба варианта (Screens.cs:45-46) |
| 534 | CardBack | preGame.GoBack() | Cancel экранов PreviewOffer и PreviewDone (Screens.cs:92,95) |
| 535 | ProfileBack | preGame.GoBack() | Cancel экранов Profile, ProfileDelete, History, NextUp, Measures (Screens.cs:72,80,83,86,89) |
| 536 | ShowProfileEdit | preGame.GoBack() | Cancel экрана ProfileColours (Screens.cs:77) |
| 547 | PauseCameraClose | attemptFeature.PauseCameraClose() | Play: PlayerFlow.PlayScreens.cs:25,26,36 |
| 548 | PauseViewsClose | attemptFeature.ClosePauseViewsToCamera() | Play: PlayerFlow.PlayScreens.cs:42,50 |
Регистрации через ResumeRow: 543 Resume (attemptFeature.Resume), 544 ResumeTail (ResumeTail), 545 ResumeWithRollback (ResumeWithRollback), 546 RestartFromEnd (RestartFromEnd(step.From.Name)). Строки: ResumeCell на шагах паузы, виды Cancel, Press PlayPause и Resume (PlayerFlow.PlayPause.cs:23-25,34-36; PlayerFlow.PlayScreens.cs:27-28,44-45), варианты ResumeWithRollback/ResumeTail/RestartFromEnd/Resume (PlayerFlow.Play.cs:140-145); RestartFromEnd ещё на Final Press PlayPause (PlayerFlow.Play.cs:130-134, строка Final: PlayerFlow.PlayStart.cs:57).
Шесть регистраций ступени Play через обёртки (цель T111f4k): Resume 543, ResumeTail 544, ResumeWithRollback 545, RestartFromEnd 546, PauseCameraClose 547, PauseViewsClose 548.
Что потеряется при прямой регистрации: на ступени Play ничего (AnswerHead всегда false: stage не PreGame, MainWindow.Input.cs:440); на экранах до игры (ShowMenu, ShowStyles, ShowRecords, ShowCamera, CardBack, ProfileBack, ShowProfileEdit) потеряется порядок «сначала нет экрана-вопроса» для команды Cancel: у SceneCheck и SceneParams покачивание сейчас перехватывается парой вида до действия экрана.

## 4. BridgeCell и свойство Bridge
Объявления: свойство FlowEdge.Bridge: src/DanceLab.Core/Flow/FlowModel.cs:110 (bool, init). Метод BridgeCell: src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs:145-152 (Press-клетка, один безусловный вариант на тот же экран, Bridge = true).
Присвоение Bridge в помощнике Row: PlayerFlow.cs:61-64 (true по приставке Legacy).
Строки, построенные через BridgeCell: PlayerFlow.PreGame.Login.cs:58-59, строка экрана Login, Press DuoPlay и Press DuoSoloPrefix (оба ведут на Login). Других вызовов BridgeCell нет. Снимок: PlayerFlowTableSnapshot.cs:74-78 (PathBridges: Login/DuoPlay, Login/DuoSoloPrefix). На шаге Duo клетка Press DuoSoloPrefix заменяется строкой шага с вариантами (PlayerFlow.PreGame.Login.cs:160-166).
Комментарий-упоминание: PlayerFlow.PreGame.Record.cs:6 (историческое, строки давно заменены).
Читает FlowCoordinator: tools/player_trial/Flow/FlowCoordinator.cs:157, edge.Bridge: у моста сверка исхода не делается (без «окно осталось»; комментарий в 12).
Замечание: комментарий PlayerFlow.PreGame.Login.cs:8-9 «мосты держатся до задачи входа вдвоём» устарел: у шага Duo клетки Confirm/Cancel уже есть (175-176).

## 5. Голосовой «старт» и StartFromCard
Голос «старт»: переходник tools/player_trial/Input/VoiceInput.cs:63-81: Yes даёт Confirm(Voice), No даёт Cancel(Voice); на ступени Play PlayCommandOf переводит Start в CommandKind.Start (VoiceInput.cs:101-103); вне Play команда идёт прежнему маршруту окна legacyRouter (VoiceInput.cs:81).
Маршрут окна: MainWindow.Input.cs:781-783, LegacyVoiceCommand, case VoiceAction.Start when record: StartFromCard(); «record» это stage PreGame и экран Record (MainWindow.Input.cs:748).
Цепочка: StartFromCard окна (MainWindow.Card.cs:36) зовёт RecordCardFeature.StartFromCard (Features/RecordCardFeature.cs:174), тот зовёт RecordCardStart.StartFromCard (Features/RecordCardStart.cs:77-86): если PreviewOfferWanted(CardSeq), OfferPreview(), иначе StartRecord(). OfferPreview: 102-111 (LoadCardRecord, пауза носителя, Show(PreviewOffer)); StartRecord: 115-120 (LoadCardRecord, ShowPreGame(false), StartAttempt()).
Других вызывающих оконного StartFromCard нет: только MainWindow.Input.cs:782.
Строки таблицы, покрывающие старт карточки (T111f4h): PlayerFlow.PreGame.Record.cs:63-66, экран Record, Press цели Record:Start, три варианта: условие PreGameGuards.PreviewOfferWanted ведёт на PreviewOffer с действием Record.OfferPreview; условие PlayGuards.GateWanted ведёт на Play.WaitStartPose с Record.Start; без условия на Play.Countdown с Record.Start. Регистрации: MainWindow.Flow.Record.cs:141-142 (Record.OfferPreview зовёт node.OfferPreview, Record.Start зовёт node.StartRecord). Рядом: PreviewOffer Press Preview:Dance, два варианта (78-80); PreviewDone Press Done:Dance, два варианта (86-88); Press Preview:Watch (77).
Отличие голосового пути от строк: команда не подаётся в единый вход и автомат: нет строки flow в журнале, нет условий строк (предикат предложения решается внутри действия по CardSeq после вызова; контракт T111f4h требует вычислять условие до действия), шаги PreviewOffer/WaitStartPose/Countdown ставятся не строками таблицы, а внутри OfferPreview и StartAttempt.
Чтобы голос шёл строками: переводить VoiceAction.Start на экране Record в команду Press цели Record:Start с источником Voice (по образцу PlayCommandOf, VoiceInput.cs:101-103), случай Start убрать из LegacyVoiceCommand (MainWindow.Input.cs:781-783); обёртки MainWindow.Card.cs:36 и путь вне таблицы можно снять (StartFromCard остался только для голоса и старых тестов фичи, комментарий RecordCardStart.cs:70-76).
На ступени Play голос «старт» уже идёт строками: Start (MainWindow.Input.cs:558, attemptFeature.Start).

## 6. EnterDuo в LoginFeature
tools/player_trial/Features/LoginFeature.cs:121: private void EnterDuo() => host.EnterDuo();
Вхождения EnterDuo в LoginFeature.cs: 45 (комментарий), 121 (объявление), 541 и 544 (комментарии). Вызовов нет, читателей нет. Подтверждено.
Живые пути входа вдвоём: окно EnterDuo (MainWindow.Duo.cs:470), ILoginHost.EnterDuo (MainWindow.Login.cs:87), строка Press DuoPlay зовёт node.EnterDuo (MainWindow.Flow.Login.cs:186, 210).

## 7. Тесты и прогоны
tests/DanceLab.Core.Tests:

| файл | тест | что проверяет |
| --- | --- | --- |
| FlowTests.Bridges.cs:34 | Bridges_NamedLegacy_LeadToSameState | мосты из списка Bridges (19, BuildBridges) ведут в то же состояние; строка 67: число Legacy клеток равно списку |
| FlowTests.Back.cs:46 | BackRows_UnconditionalHeaderBackByGoBack_ConditionalAreLegacyBridges | безусловный Back это HeaderBack, условный это Legacy мост |
| FlowTests.Back.cs:107 | OldBackActionNames_GoneFromTable_ProfileBackOnlyOnCancelRows | старые имена Back сняты |
| PlayerFlowPreGameBridgeTests.cs:42 | PathBridges_MarkedOneUnconditionalVariantToSameScreen | клетки PathBridges несут Bridge, один вариант, тот же экран |
| PlayerFlowPreGameBridgeTests.cs:58 | OtherSameScreenCells_NotMarked | остальные клетки того же экрана без Bridge |
| PlayerFlowPreGameBridgeTests.cs:91 | CameraPick_LeadsToRecord_NotBridge | пример не-моста |
| PlayerFlowPreGameBridgeTests.cs:107 | LegacyRows_CarryBridge | строки Legacy несут Bridge |
| PlayerFlowPreGameBridgeTests.cs:140 | OtherPreGameRows_NoBridge | прочие строки PreGame без Bridge |
| PlayerFlowPreGameBridgeTests.cs:175 | WholeTable_MarkedRows_AreBridgesPlusLegacy | помеченные строки = мосты пути плюс Legacy |
| PlayerFlowTableSnapshotTests.cs:85 | BridgeCells_MatchSnapshotLists_BothWays | снимок PathBridges и LegacyRows равен таблице в обе стороны |
| PlayerFlowPreGameRecordStartRowsTests.cs:41 | StartRows_VariantsInOrder_MatchContractTable | три варианта «Старта» по контракту |
| PlayerFlowPreGameRecordStartRowsTests.cs:70 | MenuDanceRow_LeadsToStyles_WithOpenStylesAction | строка меню |
| PlayerFlowPreGameRecordStartRowsTests.cs:84 | StartTargets_NoBridgeCells | на целях старта мостов нет |
| PlayerFlowPreGameLoginStepRowsTests.cs:172 | Remeasure_OutcomeCell_RemeasuredRestartsTimedOut | 184-187: Remeasure наследует LegacyHeadYes и LegacyHeadNo экрана |
tests/DanceLab.View.Tests:

| файл | тест | что проверяет |
| --- | --- | --- |
| FlowCoordinatorBridgeTests.cs:78 | Handle_BridgeRow_WindowMovedElsewhere_NoWindowRemained | Bridge = true: нет «окно осталось» |
| FlowCoordinatorBridgeTests.cs:101 | Handle_LegacyNameWithoutBridge_WindowRemainedPresent | решает свойство Bridge, не приставка имени |
| FlowCoordinatorOutcomeTests.cs:144 | Handle_Bridge_WindowStateDiffersFromTo_NoCheck | мост: сверки нет |
| MainWindowFlowWiringTests.CancelRows.cs:20 | CancelRow_OnStyles_GestureLeadsToMenu | Cancel на Styles ведёт в Menu |
| MainWindowFlowWiringTests.CancelRows.cs:36 | CancelRow_WritesFlowLineToJournal | строка flow в журнале |
| MainWindowFlowWiringTests.VoiceYes.cs:23 | VoiceYes_OnLoginWithHeadAnswer_InvokesYesAction_FlowLineWithVoice | голос «да» на вопросе зовёт пару вида |
| MainWindowFlowWiringTests.VoiceYes.cs:49 | VoiceYes_OnLoginProfileMatch_RowLegacyHeadYes_EntersAsCurrentProfile | голос «да» на шаге Done.Known: строка LegacyHeadYes |
| MainWindowFlowWiringTests.SceneSetupNod.cs:26 | AccuracyLowNodAllowed_GestureWithinDelayDenied_VoiceConfirms | задержка кивка на AccuracyLow |
| GestureHeadTests.HeadAnswer.cs:18 | HeadAnswer_ByScreens_QuestionsGetButtonActions | пары по экранам-вопросам |
| NoButtonTests.NoButtonTableTests.cs:33 | NoButtonShown_MatchesCancelRow_ForEveryState | «Нет» показан тогда же, когда есть строка Cancel |
| LoginRowStabilityTests.cs:121 | DoneNoMatch_SetsHeadAnswer_AndHintCallsNod | пара на Done.None |
| LoginRowStabilityTests.cs:140 | TimedOutNoMatch_SetsHeadAnswerBothWays | пара на TimedOut.None |
| LoginDuoConfirmTests.ConfirmOffer.cs:48 | ConfirmOfferOn_ShowsQuestionButtons_HidesDigitAnswer | вопрос вдвоём ставит пару |
| LoginDuoConfirmTests.ConfirmOffer.cs:93 | ConfirmOfferOff_NoQuestion_NoHeadAnswer | без вопроса пары нет |
| LoginDuoAnswerTests.cs:60 | DuoLogin_HeadAnswerPair_NotSet | на входе вдвоём пары нет |
Файлы с упоминаниями без прямых проверок мостов: FlowCoordinatorTests.cs, FlowCoordinatorSteplessTargetTests.cs, FlowSceneButtonsTests.cs, SettingsScreenTests.cs, GestureHeadTests.Step.cs, PlayerFlowPreGameSceneSetupStepRowsTests.cs (CancelRows_AbsentOnDiagonalReadyRetryDone:68), PlayerFlowPreGameSceneCheckStepRowsTests.cs, PlayerFlowSteppedTargetsTests.cs.
Регрессии tools/player_trial/Regression:

| файл:строка | зависимость |
| --- | --- |
| DuoRegression.cs:156-159 | вопрос «Играем вдвоём?»: HeadAnswer.Yes и No заданы |
| DuoRegression.cs:170 | голос «да» на вопросе через AnswerHead (мост LegacyHeadYes) включает вход вдвоём |
| DuoRegression.cs:551-553 | вход вдвоём: требует HeadAnswer.Yes и No заданными |
| DuoRegression.cs:720 | комментарий: заходит в игру шагами «Старта» карточки (LoadRecord + ShowPreGame), не через StartFromCard |
| PreGameRitualProfilesRegression.cs:141-143 | пары входа после ритуала заданы |
| PreGameSceneCheckRegression.cs:117, 256-258 | пары «Настроить сцену» и «Позже» заданы |
| PreGameSceneCheckRegression.cs:295 | голос «нет» через AnswerHead, тот различает экраны-вопросы |
| PreGameSceneSetupAnswersRegression.cs:79 | комментарий: мост LegacyHeadYes блокирует Confirm(Gesture) в первые 1,5 с AccuracyLow |
| UiRegression.cs:732 | голосовой «старт» на итогах повторяет попытку (строка Final Retry, через таблицу) |
Голосовой «старт» на карточке записи в регрессиях не зовётся (единственное VoiceAction.Start: UiRegression.cs:732, итоги).

## Как резать на задачи
1. Параллельно в разных копиях: (a) голосовой «старт» на строку Press Record:Start: Input/VoiceInput.cs, MainWindow.Input.cs:781-783, MainWindow.Card.cs:36, Features; (b) снятие BridgeCell и Bridge: src/DanceLab.Core/Flow (FlowModel.cs, PlayerFlow.cs, PlayerFlow.PreGame.cs), FlowCoordinator.cs:157, тесты Bridge у Core и View.
2. Пары вида и мосты Login идут вместе и по порядку: сначала строки Confirm и Cancel шагам Counting и Question (PlayerFlow.Screens.cs, PlayerFlow.PreGame.Login.cs), потом снятие пары в RebuildLoginButtons и мостов LegacyHeadYes/LegacyHeadNo, потом тесты: FlowTests.Bridges, PlayerFlowPreGameBridgeTests, PlayerFlowTableSnapshotTests, PlayerFlowPreGameLoginStepRowsTests, вида VoiceYes, LoginRowStability, LoginDuoConfirm, DuoRegression:551.
3. Обёртки CancelRow/ResumeRow и шесть регистраций ступени Play прямыми: после снятия PreGame Cancel пар (иначе потеряется порядок «нет вопроса сначала»); файл MainWindow.Input.cs пересекается с п.1a: делать в одну волну или последовательно.
4. Мёртвые регистрации (LegacyTutorialShake, LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor) и EnterDuo в LoginFeature.cs:121: мелочь, в любой копии, с п.1b файлы не пересекаются.
5. Финал: полный прогон и правка строки T111f4k в спеке.
