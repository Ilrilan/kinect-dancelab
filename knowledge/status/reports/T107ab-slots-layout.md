# T107ab — PlayerSlots (ядро) + DuoLayout/ZoneProjection (слой вида)

Статус: сделано (17.12.2026, 22:44-22:55 МСК). Первый контур: T107b принят; по T107a найден дефект (пустое правое место берёт тело с наименьшим X, а по контракту зеркально левому — с наибольшим; в коде ниже это `PickForRight`, где условие `IsBefore` выбирает меньший X), исправление — T107a2. Сборка 0/0, тесты Core 213, View 76, Capture 45, Voice 7 — подтверждено ведущим проекта.

## План

1. Базовые числа: build + test до изменений.
2. T107a: src/DanceLab.Core/Play/PlayerSlots.cs + tests/DanceLab.Core.Tests/PlayerSlotsTests.cs.
3. T107b: src/DanceLab.View/DuoLayout.cs, ZoneProjection.cs + tests.
4. Сборка и тесты после обеих частей.
5. git status --short — только 6 новых файлов + этот файл.

## Итог

Сделано (только шесть новых файлов, ничего больше не тронуто):

- T107a: `src/DanceLab.Core/Play/PlayerSlots.cs` — `PlayerSide`, `BodySpot`, `SlotView`
  (включая хелпер `IsOccupied`), `PlayerSlots` c `Update` и `Slots`; правила 1-4 контракта.
- T107a-тесты: `tests/DanceLab.Core.Tests/PlayerSlotsTests.cs` — 10 [Fact], ожидания буквальные.
- T107b: `src/DanceLab.View/DuoLayout.cs` — `DuoRect`, `DuoRects` (Left/Center/Right +
  LeftDividerX/RightDividerX), `DuoLayout.Layout`; `src/DanceLab.View/ZoneProjection.cs` —
  `ZoneFrame`, `ZoneProjection` c вложенным `struct ZonePoint` и `Project`.
- T107b-тесты: `tests/DanceLab.View.Tests/DuoLayoutTests.cs` (теория по ширинам 1920/1280/1265/1000
  + высоты, нули, разделители), `tests/DanceLab.View.Tests/ZoneProjectionTests.cs` (4 теста).

Числа:

- До: build 0 предупреждений / 0 ошибок; тесты Core 203, View 56, Capture 45, Voice 7 — все пройдены.
- После: `dotnet build DanceLab.sln` 0 предупреждений / 0 ошибок; `dotnet test DanceLab.sln`:
  Core 213 (0 сбоев, +10), View 76 (0 сбоев, +20), Capture 45 (0 сбоев), Voice 7 (0 сбоев).
- `git status --short`: только 6 новых файлов (в Core — одна новая папка Play с одним файлом)
  и этот файл статуса.

Решения на своё усмотрение:

- «Два ближайших по Z» (правило 3) понято как два тела с наименьшими Z (ближайшие к сенсору),
  порядок сортировки (Z по возрастанию, при равенстве меньший Id); левым становится тело
  с меньшим X (при равенстве — меньший Id, как в правиле 2).
- Правило 2 при двух пустых местах и одном теле: левое место разбирает свободное тело первым.
- Зеркальность для правого места: наибольший X; тай-брейк «при равном X меньший Id» применён
  к обеим сторонам (в контракте сформулирован один раз).
- EmptySinceSec держит время первого кадра потери и не сдвигается в последующих пустых кадрах.
- Тип `DuoRect` (readonly struct) заведён как тип полей Left/Center/Right в `DuoRects`.
- В нулевой/отрицательной ширине разделители тоже нулевые (LeftDividerX = RightDividerX = 0).

Не подтвердил / проблемы:

- Нет. Проверки из брифа выполнены; окно и подключение не трогались (T107c-T107f), `player_trial.exe` не запускался.

