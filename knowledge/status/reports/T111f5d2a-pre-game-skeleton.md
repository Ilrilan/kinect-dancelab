# T111f5d2a: каркас в ядре для команд кнопок до игры

Дата: 24.12.2026
Статус: готово

## Сделано

- 1. `src/DanceLab.Core/Flow/Targets.cs`: класс Targets объявлен `partial`, тело и члены без изменений.
- 2. Созданы `src/DanceLab.Core/Flow/Targets.PreGame.Record.cs`, `.Login.cs`, `.Profiles.cs`, `.Scene.cs`, `.Misc.cs`: части класса Targets, только заголовочный комментарий с правилом имени (цель вида `<Область>.<Кнопка>`; цель с аргументом строится функцией, ключ строки для неё заканчивается двоеточием, аргумент не содержит двоеточия, по образцу PauseCameraPrefix и PauseCamera), без констант.
- 3. Созданы `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs`, `.Login.cs`, `.Profiles.cs`, `.Scene.cs`, `.Misc.cs`: в каждом одна внутренняя статическая функция, возвращающая набор Press-строк семейства (пока пустой словарь «экран → (ключ → варианты)»): `PreGameRecordRows()`, `PreGameLoginRows()`, `PreGameProfilesRows()`, `PreGameSceneRows()`, `PreGameMiscRows()`.
- 4. Создан `src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs`:
  - `internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> MergePreGameFamilies(params (string Family, IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Rows)[] families)` сливает наборы семейств; при повторе ключа на одном экране бросает InvalidOperationException с именем экрана, ключа и обоих семейств;
  - `internal static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> MergeScreenRow(FlowState screen, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> existing, string existingFamily, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> added, string addedFamily)` вливает добавляемые ключи в строку экрана (Confirm, Cancel, Back из PlayerFlow.Screens.cs); повтор ключа даёт ту же ошибку;
  - обе функции принимают наборы параметрами, входные словари не меняют.
- 5. `src/DanceLab.Core/Flow/PlayerFlow.cs`: в статическом конструкторе после ScreensRows результат сборщика вливается в таблицу: у экрана без строк строка создаётся, у остальных ключи добавляются через MergeScreenRow (существующее семейство «Screens», добавляемое «PreGame»). Внешняя поверхность PlayerFlow (Table, Actions, Guards, States) и RowlessStates не менялись.
- 6. В `PlayerFlow.PreGame.cs`: `internal static KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>> PressCell(string target, FlowState to, string action, string? guard = null)` строит клетку (Press, цель) с одним вариантом FlowEdge; имя действия передаётся явно. Его будут звать задачи семейств.
- 7. Создан `tests/DanceLab.Core.Tests/PlayerFlowPreGameTests.cs`, без окна, 7 фактов: слияние двух наборов без правки входов; повтор ключа даёт ошибку с именами семейств; добавление ключа Press к строке с Confirm и Cancel без их правки; создание строки для экрана без строк (Menu); повтор ключа с существующим видом (Back) даёт ошибку; PressCell строит строку с именем действия и пустым условием; PressCell с условием называет его.

Проверка: `bash /c/work/dancelab/.pm/copy_check.sh s42-targets f5d2a`: сборка без ошибок и предупреждений (build exit 0, 0 Error(s), 0 Warning(s)); тесты: Core 931 всего, Passed 929, Failed 0, Skipped 2 (существовавшие пропуски; 924 прежних плюс 7 новых фактов), Capture 93 Passed, Voice 23 Passed (1 Skipped), View 1133 Passed, test exit 0. Дополнительно отфильтрованный прогон нового класса: 7 Passed, 0 Failed.

Правка по ходу: первая сборка упала на 2 ошибки CS1503 в PlayerFlow.PreGame.cs: конструктор копии Dictionary в net48 принимает IDictionary, а не IReadOnlyDictionary. Добавлен частный помощник `CopyRow(IReadOnlyDictionary<...>)` (построчное копирование), оба места переписаны на него.

## Неверно или неточно

- Заметка, не ошибка брифа: в брифе «Core 924 плюс новые факты» соответствует Total 931 (924 прежних + 7 новых; среди прежних 2 пропущенных факта, оба не из этой задачи). Поведение игры не менялось: с пустыми наборами семейств таблица собиралась прежним кодом, существующие тесты таблицы прошли без правок.

## Пропущено

- Ничего из пунктов 1-7 не пропущено. Настоящие имена целей и строки Press не заводились намеренно: это задачи семейств (d…h), каждая наполняет только свои файлы.
