# B7e: причины пауз при открытии носителя

Статус: завершена

Задача: правки автомата пауз подготовлены ведущим как пары точных замен (.pm/b7e/pairs.json) и готовый файл теста. Исполнение по брифу .pm/briefs/task-flow-b7e.md, рабочая копия C:/work/dancelab-wt/b7e на состоянии main 0c14151. Код руками не правился, правки внесены только утилитами и копированием заготовки.

## Подтверждено

- Утилита точных замен `node .pm/tools/rep_many.cjs .pm/b7e/pairs.json` отработала без ошибок, вывод совпал с брифом построчно: AttemptFeature.cs 1 pairs (eol CRLF), IAttemptActions.cs 1 pairs (eol CRLF), PreGameRegression.cs 2 pairs (eol CRLF), UiRegression.cs 4 pairs (eol CRLF), итог `files 4, replaced 8`.
- Файл теста положен копированием: .pm/b7e/AttemptCarrierOpenReasonTests.cs в tests/DanceLab.View.Tests/AttemptCarrierOpenReasonTests.cs.
- Нормализация концов строк (eol_crlf.cjs по списку git status): у четырёх правленых файлов `fixed 0 line(s)`; тест приведён к CRLF, итог `lines 139`.
- git status: 4 изменённых файла плюс два неотслеживаемых (тест и этот отчёт).
- git diff --numstat: `4 2;15 1;2 0;14 0;`, совпало с брифом.
- git diff --stat: `4 files changed, 35 insertions(+), 3 deletions(-)`, совпало с брифом.
- В новом тесте 2 атрибута [Fact].
- Сборка: `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll` даст Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: `dotnet test DanceLab.sln --no-build` (тот же NuitrackNet) даст Core Total 616 (Passed 614, Skipped 2), View Total 877 (было 875, плюс 2 новых факта), Capture Total 57, Voice Total 10 (Passed 9, Skipped 1); Failed 0 во всех четырёх проектах. Все числа совпали с ожиданиями брифа.

## Неверно или неточно

- Бриф ожидал у теста `fixed 138 line(s)` при `lines 139`; фактически `fixed 126 line(s)`, `lines 139` совпало. Конечное состояние то же (файл в CRLF, сборка и тесты проходят), расхождение только в счётчике исправленных строк: часть строк заготовки, видимо, уже лежала с CRLF.
- Прогон eol_crlf по списку git status захватил также этот файл отчёта (`fixed 5 line(s), lines 10`); в ожиданиях брифа этой строки нет. Это следствие порядка брифа (отчёт заводится первым шагом), на результат задачи не влияет.

## Пропущено

- Прогон с окном игры не выполнял: по брифу его делает ведущий после слияния.
- Коммиты не делал: запрещены брифом; изменения оставлены в рабочей копии.
