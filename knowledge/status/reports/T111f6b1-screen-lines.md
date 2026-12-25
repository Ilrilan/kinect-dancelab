# T111f6b-1: строка перехода в момент смены экрана; возврат в начало во фичу входа

Дата: 2026-12-26
Статус: в работе

## План

1. Отчёт-файл создан.
2. Прочитать исходники по брифу.
3. FlowCoordinator: поле programDepth, константа WindowMovedReason, методы WindowMoved и Program.
4. MainWindow.Advisor: OnPreGameScreenShown с вызовом WindowMoved.
5. MainWindow.Login: ShowPreGame с WindowMoved; ReturnToStart как пересылка на LoginReturn.
6. Новый Features/LoginReturn.cs.
7. Тесты FlowCoordinatorWindowMovedTests.cs, LoginReturnTests.cs.
8. Полная проверка copy_check.sh f6b1 f6b1 (фон), чтение журналов.

## Ход работы

- 2026-12-26: прочитаны FlowCoordinator.cs, MainWindow.Login.cs, MainWindow.Advisor.cs,
  образцы тестов (FlowCoordinatorQueueTests, FlowCoordinatorDenyTests, PlayerReturnTests,
  LoginEntryStepTests/StubHost), определения ILoginHost, IProfilesActions, ProfileStoreState,
  FlowState (PreGame(screen, step)), члены окна Profiles (ProfilesFeature : IProfilesActions),
  journal, coordinator, BackToLibrary.
- Правки внесены: FlowCoordinator.cs (поле programDepth, константа WindowMovedReason,
  методы WindowMoved и Program после NoteProgram), MainWindow.Advisor.cs (OnPreGameScreenShown
  из двух строк с coordinator.WindowMoved()), MainWindow.Login.cs (ShowPreGame из двух строк;
  ReturnToStart заменён пересылкой с ленивым _loginReturn, док-комментарий переехал в фичу),
  новый tools/player/Features/LoginReturn.cs.
- Новые тесты: tests/DanceLab.View.Tests/FlowCoordinatorWindowMovedTests.cs (5 фактов),
  tests/DanceLab.View.Tests/LoginReturnTests.cs (2 факта, заглушка StubHost скопирована,
  IProfilesActions-заглушка со счётом ApplyProfiles).
- Дальше: предварительная сборка, затем полная проверка copy_check.sh фоном.
- Предварительная сборка `dotnet build DanceLab.sln` без `-p:NuitrackNet` падает в
  DanceLab.Capture.Nuitrack (нет типов nuitrack.net): это способ скрипта, не дефект правок;
  скрипт проверки передаёт путь к nuitrack.net.dll.
- Расхождение с брифом: команда названа как `copy_check.sh f6b1 f6b1`, но копии
  `/c/work/dancelab-wt/f6b1` нет (есть только f6bx, имя копии в брифе), скрипт с таким
  аргументом сразу выходит. Запущено `copy_check.sh f6bx f6bx`: копия f6bx, журналы
  ровно те, что названы в брифе: .pm/out/f6bx_build.out и f6bx_test.out.
- Проверка запущена фоном, ожидаю завершения.
- Первый прогон: сборка упала на двух ошибках в моих новых тестах
  (CS1503: Parts принимала Dictionary, а PlayerFlow.Table возвращает IReadOnlyDictionary;
  xUnit2004: Assert.Equal для bool запрещён, заменён на Assert.False по подсказке анализатора).
  Обе исправлены, проверка повторена.
- Итог: сборка 0 ошибок, 0 предупреждений, exit 0. Четыре строки Passed!, Failed: 0 у всех:
  Core 1085 (2 пропуска), Voice 22 (1 пропуск), Capture 93, View 2497 (0 пропусков).
  Новых фактов 7 (5 WindowMoved + 2 LoginReturn). Ожидание брифа было 2480+7=2487, факт 2497:
  база на ветке на 10 фактов больше названной в брифе, мои добавки ровно 7.
- Бюджет: 37 вызовов инструментов против 36 по брифу (перерасход 1 вызов).

## Итог

- Сделано: FlowCoordinator (tools/player/Flow/FlowCoordinator.cs): закрытое поле programDepth,
  константа WindowMovedReason, внутренние методы WindowMoved и Program (после NoteProgram,
  перед Handle, док-комментарии из брифа слово в слово). Окно: MainWindow.Advisor.cs: 
  OnPreGameScreenShown стал методом из двух строк с coordinator.WindowMoved();
  MainWindow.Login.cs: ShowPreGame стал методом из двух строк с coordinator.WindowMoved(),
  ReturnToStart заменён пересылкой с ленивым _loginReturn (док-комментарий переехал в фичу).
  Новые файлы: tools/player/Features/LoginReturn.cs (43 строки кода, usings: System,
  DanceLab.Core.Flow, DanceLab.Core.Profiles), tests/DanceLab.View.Tests/FlowCoordinatorWindowMovedTests.cs
  (5 фактов), tests/DanceLab.View.Tests/LoginReturnTests.cs (2 факта). Прежние тесты не менялись.
- Прогон: bash copy_check.sh (f6bx f6bx): build exit 0, 0 Warning(s), 0 Error(s);
  Passed! Core 1085 (Skipped 2), Voice 22 (Skipped 1), Capture 93, View 2497, Failed: 0, exit 0.
- Не подтвердил / расхождения: (1) команда брифа copy_check.sh f6b1 f6b1 невыполнима: 
  копии f6b1 нет, запущено с f6bx f6bx, журналы те же, что названы в брифе;
  (2) ожидание View 2487 против факта 2497: базовое число из брифа устарело относительно ветки;
  (3) Assert.Equal(false, …) заменён на Assert.False: запрет xUnit2004, замена из той же
  разрешённой семьи утверждений.


## Первый контур (ведущий, 01:36 мск)

- Сверка с брифом и спекой (редакция 6, `specs/player/debug-journal.md`): в `tools/player/Flow/FlowCoordinator.cs` добавлены закрытое поле `programDepth`, константа `WindowMovedReason` («экран сменился вне строки таблицы») и два внутренних метода. `WindowMoved`: вне действия строки и вне программного перехода читает окно, при смене экрана или ступени ведёт автомат тем же `Jump` и пишет одну строку `flow`; тот же экран и ступень строкой не пишется. `Program(reason, тело)`: показы экранов внутри тела молчат, после тела одна строка `flow` с названной причиной. Код совпадает с образцом брифа, отличия только в расстановке фигурных скобок по стилю файла.
- Окно: `MainWindow.Advisor.cs`, `OnPreGameScreenShown` зовёт `coordinator.WindowMoved()` перед наблюдателем истории; `MainWindow.Login.cs`, `ShowPreGame` после показа до игры зовёт `coordinator.WindowMoved()`. Обе точки поднимаются в конце каждого показа экрана, значит строка перехода пишется в момент смены.
- Возврат в начало вынесен из `MainWindow.Login.cs` в новую часть фичи входа `tools/player/Features/LoginReturn.cs` (43 строки кода): тело прежнего метода слово в слово, строку перехода вместо `NoteProgram` ведёт `coordinator.Program` с причиной «возврат в начало: …»; в окне осталась пересылка с ленивым созданием части.
- Новые проверки: `tests/DanceLab.View.Tests/FlowCoordinatorWindowMovedTests.cs` (5 фактов: смена экрана вне действия пишет строку и ведёт автомат; смена только шага молчит; внутри действия строки пишет только действие; `Program` пишет одну строку, показы внутри тела молчат; журнала нет, исключений нет) и `LoginReturnTests.cs` (2 факта: из ступени Play сбрасывает попытку и снимает текущего игрока, из ступени до игры «К трекам» не зовёт).
- Замечание для второго контура: заглушка `StubHost` в `LoginReturnTests` повторяет заглушку из `LoginEntryStepTests` целиком, вместе с частью `IPreGameFlow`, которая возврату в начало не нужна.
- Проверки в копии: сборка без ошибок и предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2497 (было 2490, плюс 7 новых), отказов 0.
- Неточности брифа: одна команда проверки названа со старым именем копии (`f6b1`, копия называется `f6bx`); ожидание числа проверок вида записано как 2480 плюс 7 (верно 2490 плюс 7).
- Расход: один исполнитель, 40 вызовов, около 1,34 миллиона токенов.

## Поправка числа (ведущий, 26.12.2026, по второму контуру партии 80t)

Файл `tools/player/Features/LoginReturn.cs` на коммите acbef4e9: 40 строк кода по счётчику проекта (выше написано 43: число посчитано другим способом). Причина найдена вторым контуром, на код не влияет. Проверки класса `LoginReturnTests`: два факта на коммите, норма для нового типа от трёх до восьми; два факта добавлены задачей T111f6b-3.
