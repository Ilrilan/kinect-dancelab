# K16-r8: жесты на экране стиля: без сцены, луч руки, вне ореолов

Статус: выполнено

## Ход работы

- Бриф прочитан. Старт: нарезка строк 140-315 метода RunPreGameRegression (PreGameRegression.cs) в новый класс Regression/PreGameStyleGesturesRegression.cs утилитами .pm/tools, затем сборка и тесты.
- Шесть команд пройдены по порядку, все выводы совпали с брифом: cut 176 строк (17 строк счёта замен, первая 17 checks.Assert), cut_ranges 176 строк, assembled 222 строки body 176 at 44, spliced 176 -> 2 строки, apply: 7 пар MainWindow.cs + 2 пары PreGameStylesRecordsRegression.cs, ALL COUNTS OK.
- Проверки: moved_check missing 0, surplus 42 (только оболочка класса); names_ms before 228 (188/11/29) = after, only 0/0; code_lines 1177 / 176 / 200; eol_crlf fixed 0 у всех четырёх файлов.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: Voice 10 (9 passed, 1 skipped), Core 613 (611 passed, 2 skipped), Capture 57 (57 passed), View 850 (850 passed), Failed 0.

## Подтверждено

- Все шесть команд утилит выполнены по порядку, вывод каждой совпал с брифом посимвольно: cut 176 lines, 17 строк счёта замен (первая 17 checks.Assert), assembled 222 lines / body 176 at 44, spliced 176 -> 2 lines, applied 7 + 2 pairs, ALL COUNTS OK.
- moved_check: missing 0; surplus 42 строки, все из оболочки класса (шапка-комментарий, using, namespace, класс, summary, поля, конструктор, сигнатура Run, фигурные скобки).
- names_ms: before 228 (188/11/29), after 228 (188/11/29), only before 0, only after 0.
- code_lines: PreGameRegression.cs 1177 (было 1323 по брифу), новый PreGameStyleGesturesRegression.cs 176, PreGameStylesRecordsRegression.cs 200.
- eol_crlf: fixed 0 line(s) у всех четырёх файлов.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: Core Total 613 (Passed 611, Skipped 2), View 850 (Passed 850), Capture 57 (Passed 57), Voice Total 10 (Passed 9, Skipped 1), Failed 0. Числа совпали с ожиданием брифа.
- git diff --stat: PreGameRegression.cs -176/+2, MainWindow.cs 5 членов стали internal, PreGameStylesRecordsRegression.cs 4 замены PagerState; новые файлы: PreGameStyleGesturesRegression.cs, этот отчёт.

## Неверно или неточно

- Не найдено: все ожидания брифа совпали с фактическим выводом утилит, сборки и тестов.

## Пропущено

- Ничего из объёма брифа не пропущено. Прогон с окном игры не выполнялся (по брифу его делает ведущий после слияния); коммит не делался (запрещён брифом).

