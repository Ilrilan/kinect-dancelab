# K16-r10: голос, скорость голосом и ракурс

Статус: завершена

Ход работы:
- Прочитал задание. Прогнал шесть команд нарезки по порядку, затем шесть проверок.
- Все выводы совпали с ожиданиями из задания.

Подтверждено:
- Шесть команд нарезки дали ожидаемый вывод:
  1) подготовка и копия: без вывода;
  2) cut_out: `cut 212 lines -> .pm/out/body_r10.cs`, 24 строки счёта замен, все больше 0, первая `24 checks.Assert(`;
  3) cut_ranges: `cut 212 lines -> .pm/old_r10.cs`;
  4) assemble: `assembled tools/player_trial/Regression/PreGameVoiceSpeedAngleRegression.cs: 256 lines, body 212 lines at 42`;
  5) splice: `spliced tools/player_trial/Regression/PreGameRegression.cs: lines 146-357 (212 lines) -> 2 line(s)`;
  6) apply: `applied 4 pair(s) to MainWindow.cs`, `applied 1 pair(s) to MainWindow.Card.cs`, `ALL COUNTS OK`.
- moved_check: `old non-empty 196; new non-empty 236`, `missing: 0`, `surplus: 40`; все 40 строк surplus это оболочка нового класса (комментарии шапки, using, namespace, фигурные скобки, summary, поля, конструктор, сигнатура Run).
- names_ms: `before 173 (137/9/27), after 173 (137/9/27), only before 0, only after 0`.
- code_lines: корень `tools/player_trial/Regression/PreGameRegression.cs` 839 строк кода (до задачи 1011, проверено по копии `.pm/PreGameRegression.before.cs`), новый файл `tools/player_trial/Regression/PreGameVoiceSpeedAngleRegression.cs` 203 строки кода.
- eol_crlf: `fixed 0 line(s)` у всех четырёх файлов (PreGameVoiceSpeedAngleRegression.cs 257 строк, PreGameRegression.cs 1057, MainWindow.cs 1921, MainWindow.Card.cs 157).
- Сборка: `Build succeeded`, 0 Warning(s), 0 Error(s).
- Тесты: Core Total 616 (Passed 614, Skipped 2), View 877 (Passed 877, Skipped 0), Capture 57 (Passed 57, Skipped 0), Voice Total 10 (Passed 9, Skipped 1), Failed 0 везде. Числа совпали с ожидаемыми.

Неверно или неточно:
- Не обнаружено: все ожидания задания совпали с фактическим выводом утилит, сборки и тестов.

Пропущено:
- Ничего из шести команд и шести проверок не пропущено. Прогон с окном игры не делал по запрету задания (его выполняет ведущий после слияния).
