# T111f4b4 (часть 1): общие тесты ядра держат только правила

Статус: готово. Пункты 1-8 и прогоны выполнены в копии C:/work/dancelab-wt/t1; основная папка не менялась, git не трогался, тесты окна не тронуты.

## Правила результата

1. Подтверждено: в общих тестах больше нет буквальных чисел и перечней по таблице. Сняты: итоги 797 вариантов и 69 многовариантных ключей (FlowMachineRowsFindTests, факт 7), рукописные 23 имени условий (там же и в PlayTableTests.Guards_NamedByStageB), перечень PathBridges и числа 9, 9, 18 (PlayerFlowPreGameBridgeTests), перечень Bridges из 9 строк Legacy и AllowedStepColumns (FlowTests), числа backRows 21, legacyRows 2, BackTargets.Count 19 (FlowTests, факт 14), числа 86 и 86 (FlowTests факт 8, PlayTableTests факт б), рукописный набор экранов семейств familySteps (PreGameStepRowsTests, факт 1), числа в именах фактов (Are18, 86States, PlayStill14). Перечень снятых старых имён строк Back (gone) удалён, история в git.
2. Подтверждено: каждое снятое число или перечень заменено правилом из таблицы или строкой файла-снимка. Замены перечислены в таблице ниже; отказов в прогонах нет.
3. Подтверждено: числа и перечни таблицы живут в одном файле tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs, по одной строке на элемент (38 строк вариантов по группам, 9 строк мостов пути, 5 строк старых мостов). Правка семейства касается только его строк снимка и его собственных файлов; контроль снимка с таблицей ведёт PlayerFlowTableSnapshotTests в обе стороны.

## Таблица замен: что было, где стало, какую ошибку ловит

- Рукописный набор guardNames (23 имени, FlowMachineRowsFindTests факт 7) -> GuardNames.All(): отражение по открытым строковым константам PlayGuards и PreGameGuards (tests/DanceLab.Core.Tests/GuardNames.cs). Ловит: таблица называет условие, которого нет в константах классов условий.
- Assert.Equal(797, variants) и Assert.Equal(69, multiVariantKeys) (там же) -> числа по группам в PlayerFlowTableSnapshot.Variants, сверка по группам и по сумме в PlayerFlowTableSnapshotTests.Variants_MatchTable_ByGroupsAndSum. Ловит: сборщик копий потерял клетки шагов (сумма вариантов группы экрана просела); семья добавила или убрала строку, не поправив свою строку снимка.
- Перечень PathBridges (9 мостов, PlayerFlowPreGameBridgeTests) -> PlayerFlowTableSnapshot.PathBridges, факты 1 и 2 читают его. Ловит: мост убрали из таблицы, а перечень забыли, или добавили мост без строки снимка.
- Assert.Equal(9, legacyRows) (факт 4) -> сверка с числом строк LegacyRows() снимка. Ловит: строку Legacy убрали или добавили без строки снимка.
- WholeTable_MarkedRows_Are18 -> WholeTable_MarkedRows_AreBridgesPlusLegacy: помеченные строки равны мостам пути плюс старым мостам из снимка. Ловит: помеченная строка добавлена или убрана вне снимка.
- Перечень Bridges (9 строк Legacy, FlowTests факт 9) -> PlayerFlowTableSnapshot.LegacyRows(). Ловит: старый мост убрали, переименовали или добавили вне снимка.
- AllowedStepColumns (7 строк, FlowTests факт 8) -> признак ядра PreGameSteps.HasDeclaredStepRows(screen): экраны с объявленными строками шагов пропускаются (столбцы названы самими строками шагов, их сверяют семейные тесты), на остальных шагах таблица отвечает только столбцом экрана. Ловит: клетка с командой, запрещённой экрану без семейных строк шагов.
- backRows 21, legacyRows 2, BackTargets.Count 19 (FlowTests факт 14) -> правила-множества: экраны условных выходов Back равны строкам «Back:» старых мостов снимка; экраны со строкой Back равны BackTargets плюс условные. Ловит: строка Back добавлена вне раскладки шапки и вне старых мостов.
- Assert.Equal(86, States.Count) и Assert.Equal(86, Table.Count) (FlowTests факт 8, PlayTableTests факт б) -> правило Assert.Equal(Table.Count, States.Count) (лишних состояний нет); итоговые числа по группам в снимке. Ловит: состояние вне таблицы или лишний ключ.
- familySteps (набор экранов Settings, Camera, SceneSetup, Tutorial, PreGameStepRowsTests факт 1) -> PreGameSteps.HasDeclaredStepRows(pair.Key). Ловит: строка шага не содержит ключи строки экрана на новом экране с строками шагов (правило теперь само покрывает новый экран).
- Числа в именах фактов: WholeTable_MarkedRows_Are18 -> AreBridgesPlusLegacy; Counts_86States_86TableKeys_14StepsPresent -> Counts_StatesMatchTableKeys_PlayStepsPresent; RealTable_SteplessScreensHaveNoStepStates_PlayStill14 -> PlayMatchesPlaySteps.
- Ядро (единственная правка кода, src/DanceLab.Core/Flow/PlayerFlow.PreGameSteps.cs): AddStepRow запоминает экран объявленной строки шагов (DeclareStepRows); открытая read-only поверхность PreGameSteps.HasDeclaredStepRows(screen). Строки-копии ExpandStepRows признак не ставят: AddStepRow при разливе не вызывается.

## Решения по пункту 7 (PlayTableTests)

- Guards_NamedByStageB: рукописное множество заменено сверкой с GuardNames.All(), смысл сохранён (PlayerFlow.Guards равен всем константам классов условий: таблица называет только константы, каждая константа используется).
- Факт б: числа 86 сняты, заменены правилом States.Count равен Table.Count; имя факта без чисел; проверка «каждый шаг PlaySteps является ключом таблицы и входит в States» осталась.
- Оставлены (осознанное решение): клеточные факты ступени Play (RestartCell_ThreeVariantsByEffect, StartCell_TwoVariantsByEffect, CountdownTick_TwoVariantsByEffect, PreviewRows_OneTargetByCondition, PauseCell_GuardedByCarrierOpen, ResumeCell_FourVariantsInOrder с числом 20 клеток, PrepareTick_FiveVariantsInOrder, FinalPlayPause_ThreeVariants, AngleChoiceCells_TwoVariantsOnBothSuffixRows). Числа там задают форму конкретных клеток ступени Play и построчно продублированы файлом-снимком ступени Play PlayTableContract.cs (факт PlayStepRows_MatchContract сверяет все строки ступени с ним); их правят задачи ступени Play, семейные задачи PreGame их не касаются, к итогам по таблице из правила 1 они не относятся.

## Решения по пункту 8 (FlowTests)

- Bridges заменён чтением старых мостов из снимка (BuildBridges по PlayerFlowTableSnapshot.LegacyRows()).
- AllowedStepColumns удалён, заменён признаком ядра из пункта 1 (см. таблицу).
- Числа backRows, legacyRows, BackTargets.Count заменены правилами-множествами; словарь BackTargets оставлен как раскладка шапки (переключатель GoBack(), arch-facts-press.md, раздел C): это знание окна, не итог по таблице, факт больше не пишет его число.
- Перечень снятых имён (gone) удалён, история живёт в git; факт переименован в смысле комментария, имя без чисел.
- Оставлены (осознанное решение): AllowedColumns (столбцы экранов, раскладка экранов; ловит клетку с чужой командой на строке экрана), клеточные пины ProfileBack и CardBack с числом 5 строк Cancel семьи Profile (клеточное знание семьи Profile, не итог по таблице; правится задачей семьи Profile), Assert.Equal(14, stepless) в PreGameStepRowsTests (число раскладки экранов: 24 экрана, 10 с шагами). Assert.Equal(14, playStates) заменён правилом Assert.Equal(PlaySteps.All.Count, playStates).

## Прогоны

- copy_test t1 b4a core Flow: Passed 110, Failed 0
- copy_test t1 b4b core PlayTable: Passed 16, Failed 0
- copy_test t1 b4c core PlayerFlowPreGame: Passed 71, Failed 0
- copy_test t1 b4d core Snapshot: Passed 2, Failed 0
- copy_check t1 T111f4b4_core: сборка решения без ошибок, строк с error 0, build exit 0; Core: Passed 1029, Skipped 2, Total 1031, Failed 0; Capture: Passed 93; Voice: Passed 22, Skipped 1; View: Passed 1422, Failed 0.
- Число фактов Core: строка Passed! теперь «Passed: 1029, Skipped: 2, Total: 1031». В брифе «было 1029»: это число строки Passed! базового прогона, у него Total 1029 (1027 passed плюс 2 skipped, оба skipped старые owner-фикстуры SceneHeightTests.OwnerFixture_Height_ManualAddsExactly13_3CmOverOldWay и PointingRayOwnerRecordingTests.OwnerRecording_PointingRay_SolverConverges). Изменение добавило 2 факта (тесты снимка) и не убрало ни одного факта, поэтому теперь passed 1029 и total 1031.

## Подтверждено

- Правило 1, правило 2, правило 3: см. разделы выше; быстрые прогоны b4a-b4d и полная проверка copy_check без отказов, сборка без предупреждений.
- Сумма вариантов по строкам снимка равна 797 и числу многовариантных ключей 69: совпало с сегодняшними итогами факта 7 (числа сняты фактическим подсчётом прогона теста снимка до заполнения).
- Поведение игры не менялось: правка ядра только добавляет признак; полная проверка всех проектов зелёная.

## Неверно или неточно

- Трактовка «было 1029» в брифе: строка Passed! раньше показывала Passed 1027, Skipped 2, Total 1029; число 1029 на строке Passed! сегодня это passed, а не total. Отказов это не создаёт, факты не терялись; записал фактические числа обоих прогонов.

## Пропущено

- Ничего из пунктов 1-8. За пределами задачи остались (по брифу их правит другая задача или семейные тесты): тесты окна DanceLab.View.Tests, семейные тесты PreGame (PlayerFlowPreGameSceneRowsTests и другие держат свои числа намеренно), PlayTableContract.cs (снимок ступени Play, существующий), файлы данных владельца не открывались.
