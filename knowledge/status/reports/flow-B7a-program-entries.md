# B7a: программные входы попытки

Статус: завершена

## Ход работы

- 00:00: задание прочитано, отчёт заведён.
- Утилита 1 (копия теста + eol): `crlf tests/DanceLab.View.Tests/AttemptProgramStepTests.cs: fixed 162 line(s), lines 174`: совпало.
- Утилита 2 (rep_many): все десять строк как в задании, `files 9, replaced 16`: совпало.
- git status: десять ` M` ровно из списка задания, плюс новый файл отчёта (??): совпало.
- grep AttemptRestart.cs: 2: совпало.
- grep AttemptFeature.cs: 755, 760, 1168: совпало.
- eol-проверка: все десять файлов `fixed 0 line(s)`; команда по тексту задания взяла и новый файл отчёта (11-я строка, fixed 4): отклонение только из-за неотслеженного отчёта.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: Voice Total 10 (Passed 9, Skipped 1), Core Total 616 (Passed 614, Skipped 2), Capture 57, View 876, везде Failed 0: совпало с ожиданиями.

## Подтверждено

- Утилита 1: тест скопирован и переведён в CRLF, `fixed 162 line(s), lines 174`: ровно как в задании.
- Утилита 2 (rep_many, pairs.json): все десять строк совпали, `files 9, replaced 16`.
- git status: десять изменённых файлов ровно из списка задания (4 теста, IAttemptFlow, AttemptRestart, IAttemptActions, AttemptFeature, AttemptFlow, MainWindow.Input), других правок нет.
- grep AttemptRestart.cs: 2 (вызовы StepByFlags отсутствуют).
- grep AttemptFeature.cs: `flow.NoteProgram` на строках 755 (WaitStartPose), 760 (Countdown), 1168 (Preview): ровно как ожидалось.
- eol-проверка: все десять файлов уже CRLF, `fixed 0 line(s)`.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты (--no-build): Core 616 (Passed 614, Skipped 2), View 876, Capture 57, Voice 10 (Passed 9, Skipped 1), Failed 0: все числа совпали с заданием.

## Неверно или неточно

- Существенных расхождений брифа с кодом нет. Мелочь: команда eol-проверки из задания (`git status --short | awk ...`) захватывает и неотслеженный файл отчёта, поэтому в выводе 11 строк, а не 10; на результат по десяти целевым файлам это не влияет.

## Пропущено

- Ничего из задания не пропущено; правок руками, коммитов и запуска окна игры не было (по запретам).


