# B7b: отладочные кнопки через команды на ступени Play

Статус: готово

## Подтверждено

- Утилита `node .pm/tools/rep_many.cjs .pm/b7b/pairs.json` вывела `MainWindow.cs: 4 pairs, eol CRLF` и `files 1, replaced 4`, совпадает с брифом.
- `tools/player_trial/MainWindow.cs`: пять подписок кнопок отладочной панели поставлены рядом с подписками игрового оформления, grep нашёл пять строк 1742, 1743, 1744, 1745, 1746 в порядке playButton, restartButton, attemptButton, finalRetryButton, finalCloseButton; на ступени Play каждая подаёт команду userInput (Press PlayPause, Restart, Start, Retry, ToTracks, источник Pointer), иначе прежний вызов метода окна.
- git status --short: ` M tools/player_trial/MainWindow.cs` и новый файл отчёта `??`, других изменений нет.
- git diff --numstat: 11 добавлено, 7 удалено, совпадает с ожиданием.
- `node .pm/tools/eol_crlf.cjs tools/player_trial/MainWindow.cs`: `crlf ... fixed 0 line(s), lines 1925`, совпадает с ожиданием.
- Сборка `dotnet build DanceLab.sln`: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты `dotnet test DanceLab.sln --no-build`: Core 616 (Passed 614, Skipped 2), View 876, Capture 57, Voice 10 (Passed 9, Skipped 1), Failed 0, совпадает с ожиданием брифа.

## Неверно или неточно

- Расхождений брифа с кодом не найдено: вывод утилиты, git-числа, номера строк, сборка и тесты совпали с ожиданиями брифа.

## Пропущено

- Ничего из объёма брифа. Прогон с окном не выполнял: по брифу его делает ведущий после слияния.
