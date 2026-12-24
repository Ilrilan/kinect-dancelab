# T111f4a: ядро, шаги экранов до игры

Дата: 2026-12-25. Статус: выполнено, полный прогон зелёный.

## Сделал

1. Виды-события: `src/DanceLab.Core/Flow/FlowModel.cs`: в `CommandKind` после
   `PauseScreensClosed` добавлены `Elapsed`, `SceneSolved`, `SceneCheckPoint`,
   `TutorialStepDone`, `LoginOutcome`; комментарий над перечислением дополнен фразой
   про события до игры (T111f4) с единственным источником Program.
2. Имена шагов: новые файлы в `src/DanceLab.Core/Flow/`: `PreGameSteps.cs`
   (поверхность: All, Of, Has, Screens, State; сборка в статическом конструкторе,
   потому что поле-инициализатор в частичном классе выполняется раньше массивов
   частей) и пять частей: `PreGameSteps.Record.cs` (Camera: Main, Second),
   `PreGameSteps.Login.cs` (Login: 11 шагов), `PreGameSteps.Profiles.cs`
   (Profiles 4, Profile 2, ProfileEdit 4), `PreGameSteps.Scene.cs`
   (SceneSetup 7, SceneCheck 6, SceneParams 3), `PreGameSteps.Misc.cs`
   (Tutorial 7, Settings 2). Итого 48 шагов на 10 экранах (см. «Неверно или неточно»).
3. Копирование клеток: `src/DanceLab.Core/Flow/PlayerFlow.PreGameSteps.cs`: 
   `internal static ExpandStepRows(table)`: проверка известных шагов, копия строки
   экрана в каждый шаг, поверх клетки шага из таблицы (тот же FlowKey заменяется,
   новый добавляется), ошибки сборки с именем состояния. В `PlayerFlow.cs`:
   вызов в статическом конструкторе после слияния семейств и перед PlayRows;
   `CollectStates` собирает состояния по ключам TableData; шапка дополнена тремя
   строками о шагах; комментарий свойства States обновлён.
4. Источник событий: `tools/player_trial/Input/UserInput.cs`: `IsAttemptEvent`
   переименован в `IsProgramEvent` и дополнен пятью видами; текст исключения
   «событие подаётся только с источником Program: »; комментарии Submit и
   IsProgramEvent дополнены про события до игры (T111f4). Другие файлы окна не тронуты.
5. Тесты: новые `tests/DanceLab.Core.Tests/PreGameStepsTests.cs` (6 фактов) и
   `PreGameStepRowsTests.cs` (5 фактов, в том числе разлив на синтетической таблице).
   Правки существующих (числа по факту и фильтр «состояния с пустым шагом», на шагах
   копии тех же строк):
   - `FlowTests.cs`: факт 8 Counts_And_ColumnsMatchSpec (38 → 86, правило столбцов
     расширено обходом по PreGameSteps.All), факт 9 (подсчёт Legacy только на пустом
     шаге), факт 14 BackRows (тот же фильтр), факт 15 OldBackActionNames (тот же фильтр);
   - `PlayTableTests.cs`: факт б, числа 38/38 → 86/86 (метод переименован
     Counts_86States_86TableKeys_14StepsPresent);
   - `FlowMachineRowsFindTests.cs`: факт StageB_RealTable_VariantAndGuardCounts,
     вариантов 390 → 841 (мультивариантные ключи 58 не изменились);
   - `PlayerFlowPreGameBridgeTests.cs`: факты 4, 5, 6: подсчёт только на состояниях
     с пустым шагом, числа не изменились (29, 14);
   - `tests/DanceLab.View.Tests/UserInputTests.cs`: новый факт
     Submit_PreGameEvents_ProgramReachesSink_InputSourcesThrow (пять видов от Program
     доходят, от источников ввода ArgumentException).

## Прогнал

- `bash /c/work/dancelab/.pm/copy_test.sh f4a t111f4a core PreGameStep`: 11 из 11.
- `bash /c/work/dancelab/.pm/copy_check.sh f4a t111f4a` (итоговый): сборка 0 ошибок
  и 0 предупреждений; отказов 0.

| Прогон | Было | Стало |
|---|---|---|
| Core Tests (всего) | 985 | 996 (+11 новых) |
| View Tests (всего) | 1364 | 1365 (+1 новый) |
| Capture Tests | 93 | 93 |
| Voice Tests | 23 | 23 |
| States / Table | 38 / 38 | 86 / 86 |
| Варианты строк (факт 7) | 390 | 841 (+451 копий) |
| Мультивариантные ключи | 58 | 58 |
| Помеченные мосты | 29 | 29 (на пустом шаге) |
| Legacy-строки | 14 | 14 (на пустом шаге) |
| Back-строки | 22 / 3 моста | 22 / 3 (на пустом шаге) |

## Неверно или неточно

- Бриф: «всего 49 шагов у 11 экранов; остальные 13 экранов шагов не имеют» и
  «38 состояний и 38 ключей станут 87 и 87 (плюс 49 шагов)». Перечень шагов самого
  пункта 2 брифа (он совпадает с таблицей спеки
  `specs/player/trial-pregame-states.md`) даёт 48 шагов на 10 экранах и 14 экранов
  без шагов, то есть 86 состояний и ключей. Реализовано и проверено по перечню:
  48 шагов, 10 экранов, 86 состояний, 86 ключей, вариантов 841 = 390 + 451.
- Ожидание брифа «Core 985 плюс новые факты» подтвердилось (985 + 11 = 996).

## Пропущено

- Нет. Поверхность окна (задача следующая) и строки шагов у семейств не делались
  по брифу; git не тронут, коммитов нет.
