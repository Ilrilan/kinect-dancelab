# K16-r9: обучение жестам по шагам

Статус: выполнено

## Ход работы

- Шаги 1-6 (утилиты нарезки) выполнены, вывод совпал с ожиданиями:
  `cut 211 lines`, 20 строк замен (первая 34 `checks.Assert(`),
  `assembled ... 256 lines, body 211 lines at 43`,
  `spliced ... (211 lines) -> 2 line(s)`,
  `applied 3 pair(s) to MainWindow.cs`, `applied 2 pair(s) to MainWindow.Tutorial.cs`,
  `ALL COUNTS OK`.
- Проверки 1-4:
  - moved_check: `old non-empty 198; new non-empty 239`, `missing: 0`, surplus 41 (только оболочка класса: шапка, using, namespace, поля, конструктор, сигнатура Run, скобки).
  - names_ms: `before 211 (171/11/29), after 211 (171/11/29), only before 0, only after 0`.
  - code_lines: корень 1011 code, новый файл 197 code.
  - eol_crlf: `fixed 0 line(s)` у всех четырёх файлов.
- Дальше: сборка и тесты.

## Итог

Статус: выполнена

### Подтверждено

- Все шесть команд нарезки выполнены утилитами из `.pm/`, вывод совпал с ожиданиями:
  `cut 211 lines -> .pm/out/body_r9.cs`; 20 строк счёта замен, каждая больше 0, первая `34 checks.Assert(`;
  `cut 211 lines -> .pm/old_r9.cs`; `assembled tools/player_trial/Regression/PreGameTutorialStepsRegression.cs: 256 lines, body 211 lines at 43`;
  `spliced tools/player_trial/Regression/PreGameRegression.cs: lines 143-353 (211 lines) -> 2 line(s)`;
  `applied 3 pair(s) to MainWindow.cs`, `applied 2 pair(s) to MainWindow.Tutorial.cs`, `ALL COUNTS OK`.
- moved_check: `old non-empty 198; new non-empty 239`, `missing: 0`; surplus 41 строка, все только оболочка класса (шапка-комментарии, using, namespace, поля, конструктор, сигнатура Run, скобки).
- names_ms: `before 211 (171/11/29), after 211 (171/11/29), only before 0, only after 0`.
- code_lines: `tools/player_trial/Regression/PreGameRegression.cs` 1011 code (до нарезки 1177 code по брифу), новый `tools/player_trial/Regression/PreGameTutorialStepsRegression.cs` 197 code.
- eol_crlf: `fixed 0 line(s)` у всех четырёх файлов (PreGameTutorialStepsRegression.cs, PreGameRegression.cs, MainWindow.cs, MainWindow.Tutorial.cs).
- Сборка: `Build succeeded`, `0 Warning(s)`, `0 Error(s)`.
- Тесты: Core Total 616 (Passed 614, Skipped 2), View 877 (Passed 877, Skipped 0), Capture 57 (Passed 57), Voice Total 10 (Passed 9, Skipped 1), Failed 0. Совпадает с числами до задачи.

### Неверно или неточно

- Расхождений с брифом не найдено. Все ожидаемые числа совпали.

### Пропущено

- Ничего из брифа не пропущено. Прогон с окном игры, коммит и слияние остаются за ведущим по брифу.
