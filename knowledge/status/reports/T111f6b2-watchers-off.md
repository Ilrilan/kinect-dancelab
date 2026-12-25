# T111f6b-2: снятие наблюдателей stage и screen журнала

Дата: 2026-12-26

## План

1. Снять регистрации `stage` и `screen` в `tools/player/MainWindow.Journal.cs` (RegisterJournalWatchers, строки 43-44), обновить док-комментарий.
2. Перевести последний шаг регрессии `tools/player/Regression/PreGameNewcomerJournalRegression.cs` со строки наблюдателя на строку flow (строки 107, 119, 137).
3. Проверки: `git diff --stat` (ровно два файла), полный прогон `copy_check.sh f6by f6by`.

## Ход работы

- Правки MainWindow.Journal.cs внесены: регистрации stage и screen сняты, док-комментарий заменён по брифу.
- Правки PreGameNewcomerJournalRegression.cs внесены: три замены (hasScreen -> hasProgramFlow) по брифу; проверка строки возврата (строки 76-83) не тронута.

## Проверки

- `git diff --stat`: ровно два файла (tools/player/MainWindow.Journal.cs 6 строк, tools/player/Regression/PreGameNewcomerJournalRegression.cs 8 строк; 2 files changed, 8 insertions, 6 deletions). Плюс новый файл отчёта как untracked.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s), build exit 0.
- Тесты (copy_check.sh f6by f6by, полный прогон):
  - `Passed! - Failed: 0, Passed: 1085, Skipped: 2, Total: 1087 - DanceLab.Core.Tests.dll` (2 пропуска);
  - `Passed! - Failed: 0, Passed: 93, Skipped: 0 - DanceLab.Capture.Tests.dll`;
  - `Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll` (1 пропуск);
  - `Passed! - Failed: 0, Passed: 2497, Skipped: 0 - DanceLab.View.Tests.dll`.
  - Отказов 0, четыре строки `Passed!`.

## Итог

- Сделано: две регистрации наблюдателей сняты, три замены в регрессии, полный прогон зелёный.
- Неверно или неточно: ничего.
- Пропущено: прогон регрессии с окном в копии не запускался (идёт только в основной папке, ведущий сделает его после слияния). Шаг регрессии проверен только сборкой.


## Первый контур (ведущий, 01:45 мск)

- Сверка с брифом и спекой журнала (редакция 6, `specs/player/debug-journal.md`): в `tools/player/MainWindow.Journal.cs` сняты две регистрации наблюдателей `stage` и `screen`, остальные семь не тронуты, док-комментарий метода объясняет снятие. Механизм наблюдателей журнала (`SessionJournal.Watch`, `ValueWatchers`) не менялся: им пользуются другие наблюдатели окна и проверки журнала.
- `tools/player/Regression/PreGameNewcomerJournalRegression.cs`: последний шаг прогона до игры с `--journal` вместо строки наблюдателя `state screen` ищет строку перехода `flow` с источником `Program` вне возврата в начало; проверка строки возврата (строки 76-83) не тронута. Изменение затрагивает только прогон с окном.
- Читатели строк наблюдателей (по разведке facts-t111f6b-screen-lines.md): печать журнала и этот шаг регрессии; других читателей строк `stage` и `screen` в коде нет, проверки журнала регистрируют своих наблюдателей в собственных журналах.
- Проверки в копии: сборка без ошибок и предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2497, отказов 0. Шаг регрессии в копии не прогоняется (нужно окно игры): его проверит прогон с окном в основной папке после слияния.
- Расход: один исполнитель, 24 вызова, около 0,38 миллиона токенов.
