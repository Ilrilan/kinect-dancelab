# K16-r11: жесты на карточке записи

Статус: выполнено

Задача: из PreGameRegression.cs (строки 155-286, группа «жесты на карточке записи») выделить новый класс Regression/PreGameRecordCardGesturesRegression.cs. Правки делают утилиты из .pm/tools, прогон по порядку.

Ход работы:
- [x] Команда 1: бэкап PreGameRegression.cs, mkdir .pm/out (вывода нет, ок)
- [x] Команда 2: cut_out: cut 132 lines, 28 строк счёта замен, все > 0, первая checks.Assert( 19
- [x] Команда 3: cut_ranges: cut 132 lines -> .pm/old_r11.cs
- [x] Команда 4: assemble: 175 lines, body 132 lines at 41
- [x] Команда 5: splice: lines 155-286 (132 lines) -> 2 line(s)
- [x] Команда 6: apply: 1 pair Drivers.cs, 1 pair PreGameRegression.cs, ALL COUNTS OK (без MISMATCH)
- [x] Проверки: moved_check, names_ms, code_lines, eol_crlf, build, test

## Подтверждено

Шесть команд выполнены по порядку, все совпали с ожиданиями из задания:

- Команда 2 (cut_out): `cut 132 lines -> .pm/out/body_r11.cs`, далее 28 строк счёта замен,
  все числа больше 0, первая `checks.Assert(` 19.
- Команда 3 (cut_ranges): `cut 132 lines -> .pm/old_r11.cs`.
- Команда 4 (assemble): `assembled tools/player_trial/Regression/PreGameRecordCardGesturesRegression.cs: 175 lines, body 132 lines at 41`.
- Команда 5 (splice): `lines 155-286 (132 lines) -> 2 line(s)`.
- Команда 6 (apply): `applied 1 pair(s) to Drivers.cs`, `applied 1 pair(s) to PreGameRegression.cs`, `ALL COUNTS OK`, без MISMATCH.

Проверки:

- moved_check: old non-empty 121; new non-empty 160; missing 0; surplus 39 строк,
  все только оболочка класса (шапка-комментарии, using, namespace, скобки, класс,
  summary, поля, конструктор, сигнатура Run и doc-строки).
- names_ms: `before 141 (113/8/20), after 141 (113/8/20), only before 0, only after 0`.
- code_lines: PreGameRegression.cs 741 кодовых (109 комментариев, 76 пустых);
  PreGameRecordCardGesturesRegression.cs 126 кодовых (34 комментария, 16 пустых).
- eol_crlf: fixed 0 line(s) у всех трёх файлов (новый 176 строк, корень 926, Drivers.cs 382).
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: Voice Total 10 (Passed 9, Skipped 1); Core Total 616 (Passed 614, Skipped 2);
  Capture 57; View 877; Failed 0. Те же числа, что до задачи.

Изменённые файлы:

- `tools/player_trial/Regression/PreGameRegression.cs`: 839 строк кода до, 741 после
  (строки 155-286 заменены на создание `PreGameRecordCardGesturesRegression` и вызов `Run`).
- `tools/player_trial/Regression/PreGameRecordCardGesturesRegression.cs`: новый, 126 строк кода.
- `tools/player_trial/Regression/Drivers.cs`: `SavePng` стал `internal` (1 пара применена).

## Неверно или неточно

Расхождений с брифом не найдено: все выводы утилит, числа проверок, сборки и тестов
совпали с ожиданиями дословно.

## Пропущено

Ничего не пропущено: все шесть команд и шесть проверок выполнены. Коммит не делается
по запрету брифа; прогон с окном игры остаётся за ведущим после слияния.
