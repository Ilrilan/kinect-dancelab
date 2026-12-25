# Факты T111f4e и T111f4c (полоса): строки таблицы, регистрации и вид быстрой проверки и параметров сцены



## 1. Строки таблицы сегодня

Экран SceneCheck, строка экрана:
- src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:40-43: Confirm -> LegacyHeadYes (цель SceneCheck, тот же экран), Cancel -> LegacyHeadNo (цель SceneCheck), Back -> Menu, HeaderBack.
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs:30-32: Press SceneCheck.Skipped объявлен BridgeCell(SceneCheckSkipped, SceneCheck, SceneCheckSkipped); Press SceneSetup.Requested целяется в шаг SceneSetup.Diagonal, действие SceneSetup.Requested. Помощник BridgeCell: src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs:145.

Экран SceneParams, строка экрана:
- PlayerFlow.Screens.cs:44-47: Confirm -> LegacyHeadYes (тот же экран), Cancel -> Menu, ShowMenu, Back -> Menu, HeaderBack.
- PlayerFlow.PreGame.Scene.cs:33-41: 8 Press-клеток, все целятся в сам экран SceneParams: DiagonalStepPrefix (34), Height (35), Save (36), SceneSetupRequested -> шаг SceneSetup.Diagonal (37), HeightDown (38), HeightUp (39), HeightBySensor (40), DiagonalMode (41).

Строки шагов: у SceneCheck и SceneParams шаговых строк нет (AddStepRow только для пяти шагов SceneSetup, PlayerFlow.PreGame.Scene.cs:46-63). Шаги объявлены: PreGameSteps.Scene.cs:22-30 (SceneCheckSteps: NoScreen, Point1, Point2, Point3, Failed, Done), :33 (SceneParamsSteps: Diagonal, Height, NoScene); сборка в src/DanceLab.Core/Flow/PreGameSteps.cs:44-46.

Мосты Legacy на этих экранах (регистрации MainWindow.Input.cs):
- LegacyHeadYes: tools/player_trial/MainWindow.Input.cs:495-505: если источник Gesture и sceneSetupActive и stage == AccuracyLow и не SceneSetupAccuracyLowNodAllowed(), ничего; иначе AnswerHead(true).
- LegacyHeadNo: MainWindow.Input.cs:506: AnswerHead(false).

## 2. Регистрации

По имени действия (команды Confirm, Cancel, Back строк экранов), MainWindow.Input.cs, RegisterFlowActions (:492): LegacyHeadYes :495, LegacyHeadNo :506, HeaderBack :523 (preGame.GoBack), ShowMenu :527 (preGame.Show(Menu)).

По цели кнопки (Press), MainWindow.Flow.Scene.cs:120-155, RegisterSceneFlowActions; имя регистрации = константа Targets; член узла ISceneFlowNode (:30-60), явные реализации :158-200:
- SceneCheckSkipped :122 -> SkipSceneCheck -> MainWindow.SceneCheck.cs:33 -> Features/SceneCheckFeature.cs:513 SkipSceneCheck (комментарий: мост, Show(Menu) под условием SceneCheckFeature.cs:517).
- SceneParamsOpen :123 -> OpenSceneParams (MainWindow.Flow.Scene.cs:90-94: preGame.SetScene(scene) и Show(SceneParams)).
- SceneParamsSave :124 -> ApplySceneParamsSave (MainWindow.Flow.Scene.cs:161-169: гард HasSceneParamsChoice, дальше окно MainWindow.SceneCheck.cs:28 -> SceneCheckFeature.cs:303).
- SceneParamsHeight :125 -> ShowSceneParamsHeight -> preGame.OpenHeightBand (MainWindow.Flow.Scene.cs:178; PreGameChrome.SceneParams.cs:389-393).
- SceneParamsHeightDown :126 -> StepSensorHeightDown (PreGameChrome.SceneParams.cs:396-399); HeightUp :127 -> :402-405; HeightBySensor :128 -> SelectHeightBySensor :408-414; DiagonalMode :129 -> ShowDiagonalBand :417-421.
- SceneParamsDiagonalStepPrefix :130 -> SelectSceneParamsDiagonal (MainWindow.Flow.Scene.cs:184-190) -> preGame.SelectDiagonalStep (PreGameChrome.SceneParams.cs:381-385).
- SceneSetupRequested :131 -> StartSceneSetup (MainWindow.SceneSetup.cs:66 -> Features/SceneSetupFeature.cs:134); Scene3dOpen :132 -> OpenScene3d (MainWindow.SceneSetup.cs:67 -> SceneSetupFeature.cs:173).

Подписки на события вида, ещё живые:
- preGame.SceneCheckSkipped += SkipSceneCheck: MainWindow.Flow.Scene.cs:66; событие объявлено PreGameChrome.cs:1075; подъём PreGameChrome.SceneCheck.cs:209 (локальная Skip, ставится ответом покачивания HeadAnswer = (OpenSetup, Skip), :280).
- preGame.SceneSetupRequested += StartSceneSetup: MainWindow.Flow.Scene.cs:76; объявлено PreGameChrome.cs:1079; подъёмы PreGameChrome.SceneCheck.cs:214 (кивок, :280) и PreGameChrome.SceneParams.cs:134 (ветка без сцены; HeadAnswer = (OpenSetup, null), :139-141).
- Подписка SceneParamsSaveRequested снята, объявление события живёт без подъёмов (комментарий MainWindow.Flow.Scene.cs:9-12 и 73-75).

## 3. Читатель шага и данные режима

- Читатель шага для SceneCheck и SceneParams не зарегистрирован: grep stepReaders.Register по этим экранам даёт 0; зарегистрирован только SceneSetup (MainWindow.Flow.Scene.cs:85).
- Данные проверки (фича): sceneCheckActive :189, sceneCheckIndex :192, sceneCheckErrors :195, sceneCheckClock :199, sceneCheckDoneUntil :203 (SceneCheckFeature.cs); пишут StartSceneCheck :382-395, StepSceneCheck :408-474, FinishSceneCheck :480-509, SkipSceneCheck :513-521. Флаги вида: SetSceneCheckNoScreen (PreGameChrome.SceneCheck.cs:76-89), SetSceneCheckOverTolerance :101-109, SetSceneCheck :63-70, SetSceneCheckHold :92-96, SetSceneCheckPoint :113-118; читает RebuildSceneCheck :204-287.
- Данные полосы параметров (вид, PreGameChrome.SceneParams.cs): selectedSensorHeight :177, selectedHeightBySensor :180, sceneParamsHeightBand :183, measuredSensorHeightM :187 (пишет окно через SetMeasuredSensorHeight :298-301), heightButtonTitles :190, sensorHeightValueText и MarkText :194-196; границы SensorHeightMinM/MaxM :169-171; выбранная диагональ selectedDiagonal видна наружу как SelectedDiagonalStep :40. Сцена пишется SetScene (PreGameChrome.Scene.cs:61-73: sceneData и перестройка RebuildSceneParams на открытом экране); зовут SaveScene (SceneCheckFeature.cs:289) и OpenSceneParams (MainWindow.Flow.Scene.cs:92). Полосу строит BuildSceneParamsBand :203-266: режим высоты, четыре кнопки :216-219; режим диагонали, ступени и «Высота сенсора ›» :224-233; «Сохранить» :236. Фича читает выбор вида через ISceneCheckView: SelectedDiagonalStep :70, SelectedSensorHeightStep :73, SelectedSensorHeightBySensor :76 (SceneCheckFeature.cs). Гард сохранения HasSceneParamsChoice: PreGameChrome.SceneParams.cs:425-426.

## 4. Часы, таймеры, решатель

- Тик проверки зовётся из общего тика окна: MainWindow.Startup.cs:797 (StepSceneCheck(sceneDt)); пересылка MainWindow.SceneCheck.cs:32.
- SceneCheckFeature.StepSceneCheck :408-474: пока sceneCheckDoneUntil > 0, часы идут и по достижении срока окно само делает Show(Menu) :419 (автоуход итога, журнал :417); это сегмент Done -> Menu из таблицы контракта. Приём точки: accepted -> sceneCheckIndex++ :466 и UpdateSceneCheckUi :469, то есть переход Point1 -> Point2 -> Point3 происходит внутри фичи, без команды таблицы. Итог: FinishSceneCheck :480-509: сдал -> SetSceneCheck(0, ...) и sceneCheckDoneUntil = clock + SceneCheckDoneSec :500 (константа 3.0, :186); не сдал -> SetSceneCheckOverTolerance(true) :507.
- SkipSceneCheck: Show(Menu) только если CurrentScreen == SceneCheck (SceneCheckFeature.cs:517-520).
- SceneParams: тиков и таймеров нет; смена режима полосы идёт вызовами OpenHeightBand (:389) и ShowDiagonalBand (:417) из действий таблицы; вариант «Сцена не настроена» считается из SceneKnown (:346-354) в RebuildSceneParams (:117-144).
- Решателя (MainWindow.Solver.cs) для этих двух экранов в прочитанных файлах не видно; комментарий о решателе касается только SceneSetup (PlayerFlow.PreGame.Scene.cs:8-9).

## 5. Тесты

- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs: перечень 20 ожидаемых Press-клеток, в том числе SceneCheck 2 (:40-41) и SceneParams 8 (:42-49); проверки: клетка на ожидаемом экране, цель после действия, действие, гард нет (:63-77); уникальных целей 18 (:83-100); числа клеток Menu 3, SceneCheck 2, SceneParams 8, строки экрана SceneSetup нет, числа клеток шагов настройки (:106-121); слияние с полной таблицей без повтора ключа (:126-138); строители DiagonalStep строят цель из приставки с двоеточием (:142-149) и отвергают пустой аргумент и аргумент с двоеточием (:153-160).
- tests/DanceLab.Core.Tests/PlayerFlowPreGameBridgeTests.cs:35: пара (SceneCheck, SceneCheckSkipped) в перечне мостовых клеток.
- tests/DanceLab.Core.Tests/FlowTests.cs:40-41: ожидаемые виды команд строки экрана Confirm, Cancel, Back для SceneCheck и SceneParams; :76-78: LegacyHeadYes на Confirm обоих экранов, LegacyHeadNo на Cancel SceneCheck; :92-93: цель Back обоих экранов Menu; :462-484: старые имена действий исчезли из таблицы, в списке LeaveSceneCheck.
- tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs:92-102: RegisterScene_RegistersAllThirteenTargets: перечислены зарегистрированные цели SceneCheckSkipped, SceneParamsOpen, SceneParamsSave, SceneParamsHeight, DiagonalStepPrefix, SceneSetupRequested и остальные девять; :152-158: SceneBuilders_CallNodeWithSameArgument: строители DiagonalStep зовут узел с тем же аргументом, константа SceneCheckSkipped исполняется.
- tests/DanceLab.View.Tests/GestureTargetsTree.Scene.cs:16-32: SceneVariants содержит только семь шагов SceneSetup; состояний SceneCheck и SceneParams в каталоге обхода нет.
- tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Scene.cs:12-20: узел-дублёр ISceneFlowNode: SkipSceneCheck, OpenSceneParams, ApplySceneParamsSave, ShowSceneParamsHeight, SelectSceneParamsDiagonal (пометки вызовов).
- Файлов tests/DanceLab.Core.Tests/FlowScene*Tests.cs нет (ls не нашёл); PlayerFlowPreGameRowsTests без имени семьи тоже нет, есть только перечисленные семьи.

## 6. Непонятное и расхождения с таблицами контракта

- Контракт «Быстрая проверка» (specs/player/trial-pregame-states.md:106-124) требует строк по шагам NoScreen, Point1-3, Failed, Done с командами Confirm, Cancel, Press SceneSetup.Requested, Press SceneCheck.Skipped, SceneCheckPoint, Elapsed и действиями SceneSetup.Open, SceneCheck.Skip, PointTaken, Passed, Failed. В коде шаговых строк SceneCheck нет, Confirm и Cancel сидят на строке экрана как мосты LegacyHeadYes/LegacyHeadNo (PlayerFlow.Screens.cs:40-43); команд SceneCheckPoint и Elapsed в таблице нет; действий с именами SceneSetup.Open, SceneCheck.Skip, PointTaken, Passed, Failed не существует (регистрации MainWindow.Flow.Scene.cs:120-155 их не содержат).
- Контракт «Параметры сцены» (:128-140) кладёт клетки на шаги Diagonal, Height, NoScene и цели в шаги (Height -> шаг Height, DiagonalMode -> шаг Diagonal, Save -> тот же шаг). В коде все 8 Press-клеток объявлены на строке экрана и целятся в сам экран без шага (PlayerFlow.PreGame.Scene.cs:33-41), кроме SceneSetupRequested -> шаг SceneSetup.Diagonal (:37). Клетка DiagonalStepPrefix на строке экрана действует на всех шагах, а контракт требует её только на Diagonal (:137).
- Читатель шага обоих экранов не зарегистрирован (MainWindow.Flow.Scene.cs:85 только SceneSetup), тогда как контракта колонка «Откуда линза читает шаг» предполагает флаги проверки (:36-39) и режим полосы (:40-42).
- «Позже»: контракт требует безусловный Show(Menu) с действием SceneCheck.Skip (:111, 113, 123); сегодня тело SkipSceneCheck зовёт Show(Menu) под условием CurrentScreen == SceneCheck (SceneCheckFeature.cs:517-520), комментарий регистрации честно называет это мостом (MainWindow.Flow.Scene.cs:122).
- NoScreen и Failed: контракт требует действие SceneSetup.Open (:110, 118); сегодня Confirm идёт мостом LegacyHeadYes -> AnswerHead(true), а открытие настройки происходит через HeadAnswer вида (кивок вызывает OpenSetup -> событие SceneSetupRequested -> StartSceneSetup, PreGameChrome.SceneCheck.cs:212-215, 280).
- NoScene у SceneParams: контракт требует Confirm и Press SceneSetup.Requested -> SceneSetup.Open (:132-133); сегодня на этом варианте HeadAnswer = (OpenSetup, null) (PreGameChrome.SceneParams.cs:139-141): покачивание («нет») ничего не делает, а как команда Cancel строки экрана (:139 контракта, действие ShowMenu) сюда попадает, в коде не прослежено (вход команд Cancel в координатор не читался).
- Действие HeightBand из строки Diagonal | Press SceneParams.Height (контракт :134) в коде называется SceneParamsHeight и зовёт OpenHeightBand без смены шага (MainWindow.Flow.Scene.cs:125, 178); имени SceneParams.HeightBand в Targets нет (Targets.PreGame.Scene.cs:18-49).
