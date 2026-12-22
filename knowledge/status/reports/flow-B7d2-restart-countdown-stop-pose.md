# B7d-2: рестарт, отсчёт и поза остановки без записи шага

Статус: завершена

- Бриф: .pm/briefs/task-flow-b7d2.md
- Рабочая папка: C:/work/dancelab-wt/b7d2 (main 29abf71)

## Подтверждено

- Утилита точных замен: `node .pm/tools/rep_many.cjs .pm/b7d2/pairs.json`, 17 строк вывода, 16 файлов, `files 16, replaced 47`. Совпало с брифом (16 файлов, 47 замен).
- `git status --short | grep -c "^ M"`: 16 изменённых файлов плюс неотслеживаемый файл отчёта.
- `git diff --numstat`: `1 1;24 22;1 1;1 1;28 59;9 24;0 1;6 6;28 65;1 1;1 1;21 58;2 3;0 1;1 0;3 3;` совпало с брифом символ в символ.
- `git diff --stat | tail -1`: ` 16 files changed, 127 insertions(+), 247 deletions(-)` совпало.
- Проверка снятых символов (`owner.StepTo(`, `FireStopPose(`, `FinalRetry()`, `CountdownTick()`, `RestartAttemptCountdown()`) в AttemptRestart.cs, AttemptPlayback.cs, AttemptFeature.cs: у всех трёх 0.
- EOL: у всех 16 файлов `fixed 0 line(s)`; файл отчёта eol-утилита перевела на CRLF (fixed 5), что брифом оговорено как норма.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: Core Total 616 (Passed 614, Skipped 2), View 875 (было 878, стало 875 как ожидалось), Capture 57, Voice Total 10 (Passed 9, Skipped 1), Failed 0.
- Код руками не правился, все правки выполнены утилитой; git кроме status/diff не трогался, коммитов нет.

## Неверно или неточно

- Не обнаружено: все числа и строки брифа совпали с фактическими.

## Пропущено

- Прогон с окном игры не выполнялся (запрет брифа): журнал с семью строками без окончания о расхождении флагов проверит ведущий после слияния.
