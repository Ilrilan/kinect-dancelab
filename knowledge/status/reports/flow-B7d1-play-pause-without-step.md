# B7d-1: плей, пауза и продолжение без записи шага

Статус: выполнено

## Подтверждено

- Утилита `node .pm/tools/rep_many.cjs .pm/b7d1/pairs.json` отработала без ошибок, все шесть строк вывода совпали с брифом: AttemptPlayback.cs 9 pairs, AttemptFeature.cs 3 pairs, AttemptStepTests.cs 4 pairs, AttemptFinalModeTests.cs 3 pairs, AttemptPlaybackTests.cs 4 pairs, files 5, replaced 23. Все пять файлов eol CRLF.
- git status --short: ровно 5 строк ` M` (AttemptPlayback.cs и AttemptFeature.cs в tools/player_trial, AttemptStepTests.cs, AttemptPlaybackTests.cs, AttemptFinalModeTests.cs в tests/DanceLab.View.Tests) плюс неотслежимый файл отчёта. Других изменений нет.
- git diff --numstat: `1 3`, `9 7`, `17 17`, `17 52`, `3 5`, ровно как в брифе.
- grep в AttemptPlayback.cs: `owner.StepTo(` и `owner.StepByFlags()` встречаются 0 раз; маркеры `ResumeWithRollback(); //` и `owner.RestartFromZeroCore(); //` на строках 114 и 350, как в брифе.
- grep в AttemptFinalModeTests.cs: `flow.Jumps` встречается 0 раз.
- eol_crlf: у всех пяти файлов `fixed 0 line(s)`; у файла отчёта `fixed 6 line(s)`, что бриф считает нормальным.
- Сборка: `dotnet build DanceLab.sln` с -p:NuitrackNet: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: `dotnet test DanceLab.sln --no-build`: Core Total 616 (Passed 614, Skipped 2), View 878 (Passed 878), Capture 57 (Passed 57), Voice Total 10 (Passed 9, Skipped 1), везде Failed 0.

## Неверно или неточно

Не найдено: все ожидания брифа (вывод утилиты, status, numstat, три grep-проверки, eol, сборка, четыре свода тестов) совпали с фактическими.

## Пропущено

- Ничего из перечисленного в брифе не пропущено. Прогон с окном игры не выполнялся: бриф относит его к ведущему после слияния.

