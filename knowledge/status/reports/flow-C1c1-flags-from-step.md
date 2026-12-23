# Задача C1c-1: отчёт исполнителя
Статус: готово

Шаг 2 (apply.cjs): совпало с брифом. 4 строки copied; пары: AttemptFeature 17, AttemptPlayback 10, AttemptRestart 6, MediaFeature 1, GameShots 2, StubAttemptFlow 2, AttemptPlaybackTests 20, AttemptRestartTests 10, AttemptStageTests 5, AttemptStepTests 2, AttemptProgramStepTests 2, AttemptFeatureTests 16, AttemptEventTests 5, MediaFeatureTests 2, итог files 14, replaced 100; образцы: AttemptPlayback 1, AttemptRestart 1, GameShots 1, AttemptPlaybackTests 2, AttemptRestartTests 1, AttemptStageTests 1, итог files 6, regexes 7. Ошибок нет.

Шаг 3 (eol_crlf): AttemptFlags.cs fixed 33 line(s), lines 43; PlayState.cs fixed 25 line(s), lines 28; AttemptFlagsTests.cs fixed 109 line(s), lines 118; PlayStateTests.cs fixed 74 line(s), lines 79. Совпало с брифом.

Шаг 4 (git status --short): 16 строк " M " (10 файлов tests/DanceLab.View.Tests, 3 tools/player_trial/Attempt, 2 tools/player_trial/Features, 1 tools/player_trial/Shots/GameShots.cs), 3 строки "??": AttemptFlagsTests.cs, AttemptFlags.cs, файл отчёта. Совпало с брифом.

Шаг 5 (сборка): dotnet build DanceLab.sln, код выхода 0, "Сборка успешно завершена", Предупреждений: 0, Ошибок: 0. Совпало с брифом.

Шаг 6 (тесты): dotnet test --no-build, код выхода 0, не пройдено 0. DanceLab.Core.Tests: пройдено 613, пропущено 2, всего 615; DanceLab.View.Tests: 894; DanceLab.Capture.Tests: 57; DanceLab.Voice.Tests: пройдено 9, пропущено 1, всего 10. Совпало с брифом.

## Подтверждено

Шаг 2, apply.cjs: 4 файла скопированы; пары 14 файлов, replaced 100 (AttemptFeature 17, AttemptPlayback 10, AttemptRestart 6, MediaFeature 1, GameShots 2, StubAttemptFlow 2, AttemptPlaybackTests 20, AttemptRestartTests 10, AttemptStageTests 5, AttemptStepTests 2, AttemptProgramStepTests 2, AttemptFeatureTests 16, AttemptEventTests 5, MediaFeatureTests 2), все eol CRLF; образцы 6 файлов, regexes 7 (AttemptPlayback 1, AttemptRestart 1, GameShots 1, AttemptPlaybackTests 2, AttemptRestartTests 1, AttemptStageTests 1). Ошибок expected matches нет.

Шаг 3, eol_crlf: AttemptFlags.cs fixed 33 line(s), lines 43; PlayState.cs fixed 25 line(s), lines 28; AttemptFlagsTests.cs fixed 109 line(s), lines 118; PlayStateTests.cs fixed 74 line(s), lines 79.

Шаг 4, git status --short: 16 строк " M " и 3 строки "??", состав совпал с брифом; других изменений нет.

Шаг 5, сборка: код выхода 0, Предупреждений: 0, Ошибок: 0.

Шаг 6, тесты: код выхода 0, не пройдено 0. Core.Tests пройдено 613, пропущено 2, всего 615; View.Tests 894; Capture.Tests 57; Voice.Tests пройдено 9, пропущено 1, всего 10.

## Неверно или неточно

Расхождений с брифом нет.

## Пропущено

Нет. Выполнены шаги 2-6; шаг 1 (файл статуса) сделан первым действием. Коммиты не делались, git кроме чтения статуса не трогался.
