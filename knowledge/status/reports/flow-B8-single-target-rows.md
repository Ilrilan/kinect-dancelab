# B8: одна цель на строку таблицы автомата

Статус: завершена

## Подтверждено

Рабочая папка C:/work/dancelab-wt/b8 (состояние main 387be89). Правки выполнялись только утилитой node .pm/tools/rep_many.cjs .pm/b8/pairs.json, руками код не менялся.

- Утилита замен: последняя строка "files 21, replaced 21"; перед ней "FlowGuardsTests.cs: 1 pairs, eol CRLF". Совпало с ожиданием брифа.
- Проверка концов строк (eol_crlf по всем изменённым файлам): 21 раз "fixed 0 line(s)". Совпало.
- git status --short: 21 строка "^ M". Совпало.
- git diff --numstat полностью совпал с брифом: 8 24;17 56;1 1;23 24;5 5;9 9;3 3;2 1;12 87;8 4;2 2;1 1;5 3;1 1;2 2;4 4;3 37;3 3;1 1;1 1;5 5;
- git diff --stat: " 21 files changed, 116 insertions(+), 274 deletions(-)". Совпало.
- grep "AlsoTo" по src/tools/tests (*.cs): 0 вхождений. Совпало.
- grep '"=same"' по src/tools/tests (*.cs): 0 вхождений. Совпало.
- grep -c "[Fact]" tests/DanceLab.Core.Tests/FlowEdgeTests.cs: 3. Совпало.
- Сборка: dotnet build DanceLab.sln -p:NuitrackNet=... : Build succeeded, 0 Warning(s), 0 Error(s). Совпало.
- Тесты: dotnet test DanceLab.sln --no-build -p:NuitrackNet=..., все четыре сборки Passed!, Failed 0:
  - DanceLab.Core.Tests: Total 614, Passed 612, Skipped 2. Совпало.
  - DanceLab.View.Tests: 876, Skipped 0. Совпало.
  - DanceLab.Capture.Tests: 57, Skipped 0. Совпало.
  - DanceLab.Voice.Tests: Total 10, Passed 9, Skipped 1. Совпало.

Все ожидания брифа подтвердились, расхождений нет.

## Неверно или неточно

Не найдено: каждое число и текст ожиданий из брифа совпали с фактическим результатом.

## Пропущено

- Прогон с окном игры не выполнялся: по брифу его делает ведущий после слияния.
- Коммит не делался: по брифу git не трогается (кроме чтения status и diff).
