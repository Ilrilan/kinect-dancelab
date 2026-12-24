# T111f5d2zA2: клетка пятна палитры переносится в строку экрана ProfileColours

Статус: выполнено

## Подтверждено

- Контракт подтверждён: `specs/player/trial-architecture.md:345`, цель `Profile.Colour:<номер>` описана как пятно палитры экрана цветов, ведёт на «Изменить».
- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:50` прежняя клетка снята со строки ProfileEdit; строка ProfileColours (с 50-й) получила её второй клеткой: `PressCell(Targets.ProfileColourPrefix, S(PreGameScreen.ProfileEdit), Targets.ProfileColourPrefix)`, теперь в строке две клетки (ProfileOpen и ProfileColourPrefix); добавлен короткий комментарий. Суммарные числа таблицы не менялись.
- `tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs:44` ожидаемая клетка заменена на `(Targets.ProfileColourPrefix, PreGameScreen.ProfileColours, PreGameScreen.ProfileEdit)`; других счётчиков по экранам в файле нет, остальные числа не тронуты.
- Новый факт: 1, метод `ProfileColourPress_FindsRowOnColoursScreen_LeadsToEdit` в том же файле (строк кода в файле осталось меньше 200): Press `Profile.Colour:1` через `FlowMachine.Rows` в состоянии ProfileColours находит одну строку без guard, ведущую на ProfileEdit, в состоянии ProfileEdit строк не находит.
- `bash /c/work/dancelab/.pm/copy_check.sh s52-za2 f5d2za2`: build exit 0, test exit 0. Core total 985 (Failed 0, Passed 983, Skipped 2), Capture 93, Voice 23 (Passed 22, Skipped 1), View 1341, отказов 0. Новый факт отдельным прогоном: passed 1, failed 0.

## Неверно или неточно

- Бриф даёт Core без упоминания пропущенных: «984 плюс возможный новый факт» совпадает по общим числам (985 = 984 + 1 факт), 2 skipped существовали в наборе раньше (Voice в брифе тоже посчитан по общему числу, 23 при 1 skipped).

## Пропущено

- Ничего.
