# flow-A2-adapter — задача A2 этапа A: переходник на ядро

- Копия репозитория: `C:\work\dancelab-wt\flowa2` (основная ветка)
- HEAD: c01ef66
- Время начала: 2026-12-22, около 12:55 мск (старт задачи)
- Статус: выполнена 22.12.2026, около 13:05 мск; слита в основную ветку (be563e3)

## План
1. `tools/player_trial/Flow/FlowGuards.cs` (новый, по образцу FlowActions.cs)
2. `tools/player_trial/Flow/FlowCoordinator.cs` — фазы, очередь, строка отказа, Head
3. `src/DanceLab.Core/Flow/FlowMachine.cs` — снять Send
4. `tools/player_trial/MainWindow.cs` — поле guards, конструктор, отброс IsRepeat
5. Тесты ядра FlowTests / FlowMachineTargetsTests — помощница Send
6. Тесты вида — третий аргумент new FlowGuards()
7. Новые тесты: FlowGuardsTests, FlowCoordinatorDenyTests, FlowCoordinatorQueueTests
8. Отброс повторов клавиш — теста окна нет, доказывается прогонами ведущего (A3)

## Ход работы
- старт: прочитан бриф, создан отчёт.
- пп.1-6 сделаны: FlowGuards.cs создан; FlowCoordinator.cs — фазы+очередь+строка отказа+Head;
  FlowMachine.cs — Send снят, комментарий класса дополнен; MainWindow.cs — поле guards,
  конструктор с guards, IsRepeat первой строкой PreviewKeyDown; FlowTests.cs и
  FlowMachineTargetsTests.cs — помощница Send(machine, command), вызовы переведены
  (вызовы переведены на помощницу: FlowTests было 4 вызова machine.Send, стало 7 вызовов
  помощницы; FlowMachineTargetsTests 9 и 9; числа сверены вторым контуром, партия 36); 7 файлов
  тестов вида — 27 мест
  конструктора, третий аргумент new FlowGuards() везде (проверено grep: 0 осталось).
- п.7: новые тесты FlowGuardsTests (6 фактов), FlowCoordinatorDenyTests (5),
  FlowCoordinatorQueueTests (5) — итого 16 новых тестов View.
- сверх брифа (требовал компилятор, описано в отчёте): FlowMachineRowsFindTests.cs (тест A1)
  тоже звал machine.Send — факт (6) «шаг Send = Find+Jump» переведён на ту же помощницу
  (факт сохранён), +третья помощница Send в ядро-тестах.
- исправления по первым прогонам: строка для Press без цели — «Press []» (скобки по виду,
  как прежде); в queue-тесте условия регистрировались в другом экземпляре FlowGuards.
- строк кода без комментариев: FlowCoordinator 126, FlowGuards 35, очередь-тесты 198,
  deny-тесты 163 — в пределах 150-200.

## Итог (доказательства)
- git diff --numstat: изменены 13 файлов (список выше), новые 4: FlowGuards.cs,
  FlowGuardsTests.cs, FlowCoordinatorDenyTests.cs, FlowCoordinatorQueueTests.cs +
  отчёт-чекпойнт; коммитов нет.
- Вызовы machine.Send / .Send(new FlowCommand в src/DanceLab.Core, tools/player_trial,
  tests/DanceLab.Core.Tests, tests/DanceLab.View.Tests: 0. Объявления Send в
  src/DanceLab.Core: 0 (упоминание в комментарии PlayerFlow.cs:55 оставлено — бриф
  запрещает трогать PlayerFlow*.cs). Помощниц private static FlowStep? Send в тестах ядра: 3
  (FlowTests, FlowMachineTargetsTests, FlowMachineRowsFindTests).
- new FlowCoordinator(: 34 места (27 старых тестовых + 6 в новых тестах + 1 окно), третий
  аргумент FlowGuards везде (27 инлайн new FlowGuards(), 7 через переменную guards; числа
  сверены вторым контуром, партия 36).
- e.IsRepeat в окне: 1, первая строка тела PreviewKeyDown.
- Сборка: ошибок 0, предупреждений 0. Тесты: Core 602 всего (600 пройдено, 2 пропущено),
  View 808 (792+16 новых, не пройдено 0), Capture 57 (0), Voice 10 (0).
- Тексты строк flow: дифф FlowCoordinatorTests и FlowCoordinatorBoundaryTests — только
  третий аргумент конструктора (проверено git diff), оба проходят.
- Отброс повторов клавиш (п.8): теста окна в DanceLab.View.Tests нет (поиск PreviewKeyDownEvent
  и IsRepeat пуст) — доказывается прогонами с окном ведущего в задаче A3, как в брифе.
