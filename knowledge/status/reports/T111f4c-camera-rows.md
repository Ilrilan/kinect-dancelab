# T111f4c (ряд ракурса): экран Camera по шагам в таблице переходов

Статус: начата 2026-12-25. Читаю бриф и спеку.

Пройдено к 10-й минуте:
- Бриф, спека (механизм 12-24, шаги 46-47, ряд ракурса 155-169, требования 290-299) прочитаны.
- Код прочитан: PlayerFlow.PreGame.Record.cs, PlayerFlow.Screens.cs, PlayerFlow.PreGameSteps.cs,
  PreGameSteps.Record.cs (шаги Main/Second уже объявлены), PlayerFlow.cs (сборка таблицы),
  MainWindow.Flow.Record.cs, PreGameChrome.Camera.cs, PreGameChrome.Navigation.cs (GoBack,
  видимость «Нет»), PreGameChrome.Header.cs (NoButtonShown читает строку экрана),
  MainWindow.Input.cs (линза, Legacy-регистрации), FlowCoordinator.cs (сверка исхода).
- Найдено и учтено: кнопка «Основной ›» с командой Camera.Main существует
  (PreGameChrome.Camera.cs:134), поэтому строка спеки 166 покрывается клеткой строки
  экрана, цель которой исправляется на шаг Camera.Main; клетки Camera.Second: и Camera.Main
  остаются в строке экрана с исправленными целями-шагами (без исправления сверка исхода
  даёт «окно осталось»; строка «Press Camera.MainRow» шага не заводится, как требует бриф).
- Пары HeadAnswer на Views и Camera отсутствуют (ставятся только в PreGameChrome.Login.cs) —
  пункт 4 брифа пустой.
- Затронутые тесты, не названные в брифе: PreGameStepRowsTests (1) (строка шага больше не
  точная копия), NoButtonTests (а) (видимость «Нет» решает строка экрана; шаговые строки
  сравниваются по строке экрана), FlowTests (14) (число строк Back).

Делаю: ядро (Targets.CameraRowBack, Screens без Camera-строки, шаговые строки Camera),
затем окно (читатель шага, Camera.RowBack), затем тесты.

Правки сделаны (к 20-й минуте). Ядро: Targets.PreGame.Record.cs (+CameraRowBack),
PlayerFlow.Screens.cs (строка экрана Camera снята целиком, комментарий), 
PlayerFlow.PreGame.Record.cs (цели Camera.Second: и Camera.Main переведены на шаги,
Views.Camera.SecondRow целятся в Camera.Second, шаговые строки Back/Cancel через
StepCell+AddStepRow). Окно: PreGameChrome.Camera.cs (+SecondRowOpen), 
MainWindow.Flow.Record.cs (читатель шага в SubscribeRecordPreviewFlow, член узла
CameraRowBack(FlowStep), регистрация CameraRowBack, явная реализация с ветвлением по
step.To). Тесты: новые PlayerFlowPreGameCameraStepRowsTests (6 фактов),
FlowCameraStepsTests (4 факта), каталог GestureTargetsTree.Record (Main/Second),
заглушка NodeStub (+CameraRowBack); обновлены PlayerFlowPreGameRecordRowsTests
(перечень на FlowState, цели шагов), PlayerFlowPreGameBridgeTests (14→12, 29→27),
FlowTests (мосты 14→12, Back-строки 22→21, legacy 3→2), FlowMachineRowsFindTests
(841→839), PreGameStepRowsTests (1) (без сравнения числа ключей), NoButtonTests (а)
(видимость «Нет» по строке экрана), FlowPreGameActionsTests (21 регистрация),
MainWindowFlowWiringTests (ж) (комментарий: мост снят, поведение то же).

Быстрая проверка: core CameraStep 6/6, view FlowCameraSteps 4/4, view
GestureTargetsHaveCommands 3/3, сборка 0 ошибок. Запущен полный прогон
copy_check.sh r1 t111f4c_camera.

Первый полный прогон: сборка 0 ошибок 0 предупреждений; 6 отказов, все ожидаемые по
снятой строке экрана Camera и шаговым строкам семейства:
- Core PlayerFlowPreGameRecordRowsTests (2, 3, 6): в наборе семейства появились строки
  шагов Camera (Back/Cancel без цели Press) — фильтры по шагам и виду Press;
- View LayoutFitsCameraTests (три факта, TotalCount 8→7): кнопка «Нет» шапки на
  «Ракурсе» скрыта (NoButtonShown читает строку экрана, где Cancel больше нет);
  покачивание и «‹ Назад» работают строками шагов. Правки внесены, факты зелёные
  локально (core PreGameRecordRows 6/6, view LayoutFitsCamera 3/3).

Замечание для ПМ (поведение): видимость кнопки «Нет» решает строка экрана
(PreGameChrome.Navigation.cs:441, NoButtonShown в PreGameChrome.Header.cs). После
переноса Cancel на шаги «Ракурса» плашка «Нет» на «Ракурсе» не показывается, хотя
покачивание работает. Шагово-осведомлённая видимость требует правки
PreGameChrome.Navigation.cs / Header.cs (вне области задачи).

Запущен повторный полный прогон.

Итог (повторный полный прогон, copy_check.sh r1 t111f4c_camera): сборка решения
0 ошибок, 0 предупреждений; Core 1004 (1002 прошло, 2 пропущено, 0 отказов; на старте
998, плюс 6 новых фактов); View 1380 (0 отказов; на старте 1376, плюс 4 новых факта);
Capture 93; Voice 23; отказов 0.

Числа тестов (старое → новое):
- PlayerFlowPreGameBridgeTests: Legacy-строк 14 → 12; помеченных строк 29 → 27.
- FlowTests: перечень мостов 14 → 12 (минус две строки Camera); строк Back 22 → 21,
  Legacy-строк Back 3 → 2 (факт 14).
- FlowMachineRowsFindTests: строк-вариантов 841 → 839 (минус два моста Camera).
- PlayerFlowPreGameRecordRowsTests: перечень клеток переведён на состояния (FlowState),
  цели Camera.Second:, Camera.Main, Camera.SecondRow на шаговые состояния; факты 2, 3, 6
  фильтруют строки шагов семейства.
- PreGameStepRowsTests (1): снято сравнение числа ключей строка экрана/шаг (строка шага
  теперь копия плюс клетки шага).
- FlowPreGameActionsTests: 20 → 21 регистрация семейства Record (факт переименован в
  RegisterRecord_RegistersAllTwentyOneTargets).
- NoButtonTests (а): сравнение по строке экрана (шаговые состояния по своей строке экрана).
- LayoutFitsCameraTests: TotalCount 8 → 7 в трёх фактах (кнопка «Нет» на «Ракурсе» скрыта).
- MainWindowFlowWiringTests (ж): только комментарий (поведение и факт без изменений).
- Новые: PlayerFlowPreGameCameraStepRowsTests (6 фактов), FlowCameraStepsTests (4 факта),
  GestureTargetsTree.Record (+2 состояния Main/Second), NodeStub (+CameraRowBack).

Задача завершена 2026-12-25. Коммит не делался (по брифу).

## Доводка после общей поправки

В копию r1 влит коммит T111f4b3: кнопка «Нет» шапки видна, если клетка Cancel есть в
строке экрана или в любой строке его шага (NoButtonShown через PlayerFlow.ScreenHasCancel).
Возвращено подогнанное под пропавшую кнопку:

- LayoutFitsCameraTests, три факта: TotalCount 7 -> 8 (кнопка «Нет» на «Ракурсе» снова
  в числе целей жеста), комментарий обновлён на правило T111f4b3.
- NoButtonTests факт (а) NoButtonShown_MatchesCancelRow_ForEveryState: сравнение снова
  по таблице (строка экрана или любая строка шага экрана), без промежуточного
  «только строка экрана», которое я вводил, пока кнопка была скрыта.
- PlayerFlowScreenHasCancelTests факт (1) из влитого коммита: сверял ScreenHasCancel
  со старым правилом «Cancel только в строке экрана», которое моя задача законно
  изменила для Camera; факт переименован в ScreenHasCancel_MatchesTableRule_ForEveryScreen
  и сверяет с правилом его же шапки (строка экрана или любой шаг).

Прогоны: bash .pm/copy_test.sh r1 fixnb view LayoutFitsCamera: сборка 0 ошибок,
Passed! 3/3. Полный прогон bash .pm/copy_check.sh r1 t111f4c_camera_fix: первый заход
дал 1 отказ (PlayerFlowScreenHasCancelTests, устаревшее правило), после правки повторный
заход: сборка 0 ошибок 0 предупреждений; Core Passed! 1004, Skipped 2, Total 1006,
отказов 0; Capture Passed! 93; Voice Passed! 22, Skipped 1, Total 23; View Passed! 1400,
Total 1400, отказов 0; test exit 0.
