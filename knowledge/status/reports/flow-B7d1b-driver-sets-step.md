# B7d-1b: драйвер ставит шаг после прямых вызовов

Статус: завершена

## Подтверждено

- Утилита замен (node .pm/tools/rep_many.cjs .pm/b7d1b/pairs.json): вывод `PreGameRegression.cs: 2 pairs, eol CRLF`, `files 1, replaced 2`, ошибок нет.
- git status --short: ` M tools/player_trial/Regression/PreGameRegression.cs` и неотслеживаемый файл отчёта `?? knowledge/status/reports/flow-B7d1b-driver-sets-step.md`, других изменений нет.
- git diff --numstat: `2 0` (две добавленные строки, удалённых нет).
- Строки с добавленными вызовами найдены grep на строках `210 328` (Checks.StagePlay(PlaySteps.Playing) и Checks.StagePlay(PlaySteps.Final)).
- Проверка EOL (eol_crlf.cjs): `fixed 0 line(s)`, файл CRLF.
- Сборка DanceLab.sln: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты DanceLab.sln (--no-build): Core Total 616 (Passed 614, Skipped 2), View 878, Capture 57, Voice Total 10 (Passed 9, Skipped 1), Failed 0. Совпадает с брифом.

## Неверно или неточно

- Расхождений брифа с кодом не найдено.

## Пропущено

- Прогон с окном игры не выполнялся: бриф запрещает, его делает ведущий после слияния.
- Коммит не делался: запрещено брифом.
