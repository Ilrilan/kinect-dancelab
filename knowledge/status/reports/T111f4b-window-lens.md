# T111f4b: окно, линза с шагом и реестр читателей

Статус: в работе.

План:
1. Прочитать спеку (разделы «Механизм», «Окно», «Интеграция», пункт 5).
2. Реестр читателей шага `Flow/PreGameStepReaders.cs`.
3. Линза с шагом: `MainWindow.cs`, `MainWindow.Input.cs`.
4. Поверхность событий `Flow/PreGameFlow.cs` + поля окна.
5. Крюки условий семейств в пяти `MainWindow.Flow.*.cs`.
6. Детектор отставания шага в `FlowCoordinator.Transition`.
7. Комментарий в `src/DanceLab.Core/Flow/PreGameSteps.cs`.
8. Тесты: `PreGameStepReadersTests.cs`, `PreGameFlowTests.cs`, два факта в `FlowCoordinatorBoundaryTests.cs`.
9. Быстрая проверка (copy_test.sh), затем полный прогон (copy_check.sh).

Лог:
- [старт] бриф прочитан, файл статуса создан.
- Спека прочитана (механизм, п.5, окно, интеграция). Ядро сверено: FlowState (Stage, Screen, Step, Name), FlowMachine.Jump, PreGameSteps (Of/Has/All), CommandKind уже содержит виды-события до игры. LoginSteps: Counting, Question, NoSensor, ...
- Пишу новые файлы: PreGameStepReaders.cs, PreGameFlow.cs.
- Код готов: линза с шагом (MainWindow.cs, MainWindow.Input.cs), поверхность PreGameFlow, пять крюков Register*FlowGuards, детектор догона шага в FlowCoordinator.Transition, комментарий PreGameSteps (T111f4c-j).
- Тесты написаны: PreGameStepReadersTests (5 фактов), PreGameFlowTests (1 факт), два факта в FlowCoordinatorBoundaryTests. Запускаю быструю проверку.
- Быстрая проверка: первый прогон поймал CS0246 (PreGameFlow без using DanceLab.Core.Flow): исправлено. Повтор: сборка 0 ошибок; StepReaders 5/5, PreGameFlow 1/1, FlowCoordinatorBoundary 5/5.
- Запускаю полный прогон copy_check.sh.

Итог:

## Сделал

- `tools/player_trial/Flow/PreGameStepReaders.cs` (новый): реестр читателей шага: Register (экран без шагов ArgumentException, повтор InvalidOperationException с именем экрана), Read (нет читателя: пустая строка; чужой шаг InvalidOperationException с именами экрана и шага), Screens.
- `tools/player_trial/Flow/PreGameFlow.cs` (новый): IPreGameFlow и PreGameFlow(UserInput), Emit подаёт FlowCommand с источником Program; комментарий про события до игры.
- `tools/player_trial/MainWindow.cs`: поля stepReaders и preGameFlow рядом с guards; создание stepReaders перед FlowCoordinator, preGameFlow после attemptFlow; пять вызовов Register<семейство>FlowGuards(guards, this) после RegisterFlowGuards() в порядке вызовов действий (Misc, Scene, Record, Profiles, Login).
- `tools/player_trial/MainWindow.Input.cs`: ReadFlowState вне ступени Play возвращает FlowState.PreGame(экран, stepReaders.Read(экран)); комментарий дополнен двумя фразами (реестр читателей, временная линза до T111f5d).
- Пять файлов MainWindow.Flow.{Misc,Scene,Record,Profiles,Login}.cs: пустые Register<семейство>FlowGuards(FlowGuards, I<семейство>FlowNode) с комментарием про T111f4c-j.
- `tools/player_trial/Flow/FlowCoordinator.cs`: Transition перед machine.Jump(lens) запоминает состояние; оба PreGame, экран тот же, шаг различается: строка журнала `<прежнее> → <новое>; Program; шаг догнан` сразу после прыжка; комментарий метода дополнен фразой про догон шага.
- `src/DanceLab.Core/Flow/PreGameSteps.cs`: комментарий «(T111f4b и далее)» заменён на «(T111f4c-j)» (единственная правка в src).
- Тесты: `tests/DanceLab.View.Tests/PreGameStepReadersTests.cs` (5 фактов), `PreGameFlowTests.cs` (1 факт), два факта в `FlowCoordinatorBoundaryTests.cs` (догон шага; нет догона при разных экранах и на Play).

## Прогнал

- Быстрая проверка (copy_test.sh): StepReaders 5/5, PreGameFlow 1/1, FlowCoordinatorBoundary 5/5 (3 старых + 2 новых); сборка 0 ошибок.
- Полный прогон (copy_check.sh t111f4b): сборка 0 ошибок и 0 предупреждений; Core 996 (994 passed, 2 skipped); View 1373 (1365 старых + 8 новых, 0 failed); Capture 93 (0 failed); Voice 23 (22 passed, 1 skipped); отказов 0.

## Не подтвердил / проблемы

- Отклонений от брифа нет. Первая сборка упала на CS0246 в PreGameFlow.cs (не хватало using DanceLab.Core.Flow): исправлено в ходе работы.
- Поведение игры не менялось: реестр читателей пуст, события до игры никто не подаёт, крюки условий пусты.
