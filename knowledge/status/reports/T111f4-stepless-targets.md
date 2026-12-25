# T111f4 (механизм): цель без шага на экране с шагами

- Статус: код готов, быстрые прогоны зелёные; полный прогон передан следующему исполнителю
- Контракт: specs/player/trial-pregame-states.md (правило 3 механизма, «Интеграция», «Настройки, ряд ракурса» Views)

## Подтверждено

- tools/player_trial/Flow/FlowCoordinator.cs: сверка исхода в Transition заменена правилом 3 контракта, условие в одной локальной переменной mismatch с комментарием: расхождение только когда не совпали ступень или экран, либо когда оба назвали разные шаги; цель без шага и окно без шага расхождением не считаются. Догон шага пишется только при непустом прежнем шаге автомата (before.Step.Length > 0), комментарий и doc-строка обновлены.
- src/DanceLab.Core/Flow/PlayerFlow.Screens.cs: клетка Cancel строки Views стала двухвариантной, объявлена словарём как клетки строк шагов: условие PreGameGuards.CameraSecondRowOpen ведёт на Camera.Second, безусловный на Camera.Main, действие ShowCamera у обоих; клетка Back осталась на Camera.Main (HeaderBack); шапка файла обновлена.
- tests/DanceLab.Core.Tests/PlayerFlowSteppedTargetsTests.cs: общий факт ослаблен до правила контракта и переименован (NonBridgeEdges_NamedTargetStep_IsDeclared: названный шаг цели объявлен, пустой шаг цели пропускается); факт четырёх клеток: Cancel Views двумя вариантами в порядке с ShowCamera у обоих, Back Views на Camera.Main с HeaderBack.
- tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs: строка группы Views обновлена по факту: было 5 вариантов и 0 многовариантных ключей, стало 6 и 1 (плюс один вариант и плюс один ключ с несколькими вариантами, как в брифе).
- tests/DanceLab.View.Tests/FlowCoordinatorSteplessTargetTests.cs: новый файл, 6 фактов по настоящей таблице PlayerFlow.Table: (a) цель без шага, окно называет шаг того же экрана: без «окно осталось»; (b) цель называет шаг, окно с пустым шагом: без «окно осталось»; (c) разные шаги одного экрана: «окно осталось» есть; (d) разные экраны: «окно осталось» есть (через новую клетку Cancel Views, условие CameraSecondRowOpen ложно); (e) автомат на шаге, окно на другом шаге: строка «шаг догнан» пишется; (f) пустой шаг автомата: строки «шаг догнан» нет.

## Прогнал

- sl1 view FlowCoordinator: сборка без ошибок, Passed 82, Failed 0, включая новый FlowCoordinatorSteplessTargetTests.
- sl2 core SteppedTargets: Passed 2, Failed 0.
- sl3 core Bridge: Passed 11, Failed 0.
- Полный прогон copy_check.sh m3 T111f4stepless не сделан: исчерпан лимит вызовов (38 из 40). Снапшот-тест группы Views этими фильтрами не берётся, обновление проверено расчётом, а не прогоном. Ожидание полного прогона: сборка без ошибок и предупреждений, отказов 0, Core 1040 всего, View 1505, Capture 93, Voice 22 или 23.

## Неверно или неточно

- tests/DanceLab.Core.Tests/FlowTests.Back.cs (факт BackRows) падал и до правок этой задачи: тест ждал для Views.Back экран без шага, а строка уже вела на Camera.Main по контракту (поправка 25.12.2026, от прежней подзадачи T111f4). Переведён по факту: BackTargets переведён на FlowState, для Views ожидание PreGameSteps.State(Camera, "Main"), сравнение цели без пересчёта экрана.
- Других тестов, утверждавших «Отмену» Views одним вариантом, поиском ShowCamera в tests/DanceLab.Core.Tests и tests/DanceLab.View.Tests не найдено: FlowCameraStepsTests и FlowRecord*Tests проверяют поведение вида, а не клетку таблицы.

## Пропущено

- Полный прогон copy_check.sh m3 T111f4stepless и проверка снапшот-теста группы Views прогоном: следующий исполнитель.

Дополнение ведущего (25.12.2026, 08:08): полный прогон в копии выполнен ведущим после отчёта: сборка без ошибок и предупреждений; Core 1038 (2 пропуска, всего 1040), View 1511, Capture 93, Voice 22 (1 пропуск), отказов 0. Первый контур: замечаний нет.
