# B7c: экраны ракурсов паузы и финал

Статус: готово

Задача: B7c по брифу .pm/briefs/task-flow-b7c.md, рабочая копия C:/work/dancelab-wt/b7c (main 3532adc).
План: утилита rep_many.cjs по .pm/b7c/pairs.json (20 файлов, 43 замены), проверки git/grep/eol, сборка DanceLab.sln, тесты, отчёт.

## Ход работы

- Старт: отчёт создан, запускаю утилиту точных замен.
- Утилита rep_many.cjs: 21 строка вывода, построчно совпала с брифом (20 файлов, последняя строка files 20, replaced 43).
- git status: ровно 20 изменённых файлов (2 в src/DanceLab.Core/Flow, 9 в tools/player_trial, 9 в tests) плюс неотслежимый отчёт.
- git diff --shortstat: 20 files changed, 120 insertions(+), 81 deletions(-), совпало.
- grep PauseScreensClosed в src/DanceLab.Core/Flow и tools/player_trial: 11, совпало.
- grep OpenPauseCameraScreens (файлы с вхождениями): 0, совпало.
- Строки шага в AttemptFeature.cs: 558 568 1191 1192 1236 1237, совпало.
- eol_crlf: у всех 20 файлов fixed 0 line(s); отчёт fixed 6 (норма по брифу).
- Запускаю сборку DanceLab.sln.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s), совпало.
- Запускаю тесты DanceLab.sln.
- Тесты: Voice Total 10 (Passed 9, Skipped 1), Core Total 616 (Passed 614, Skipped 2), Capture 57, View 878, Failed 0 везде, совпало с брифом.

## Подтверждено

- Утилита node .pm/tools/rep_many.cjs .pm/b7c/pairs.json отработала без ошибок: 21 строка вывода совпала с брифом, включая счётчики пар по всем 20 файлам (FlowModel.cs 1, PlayerFlow.PlayScreens.cs 4, UserInput.cs 1, AttemptFeature.cs 7, IAttemptActions.cs 1, MainWindow.Play.cs 2, MainWindow.cs 1, MainWindow.Input.cs 1, UiRegression.cs 3, MusicRegression.cs 1, GameShots.cs 1, PlayTableContract.cs 5, FlowMachineRowsFindTests.cs 2, MainWindowPlayWiringTests.cs 1, MainWindowFlowWiringTests.cs 2, UserInputTests.cs 3, AttemptFeatureTests.cs 4, AttemptStepTests.cs 1, AttemptStageTests.cs 1, FlowCoordinatorPauseScreensFamilyTests.cs 1) и итог files 20, replaced 43.
- git status --short: ровно 20 строк с " M" (2 файла в src/DanceLab.Core/Flow, 9 в tools/player_trial, 9 в tests) плюс неотслежимый файл отчёта, других изменений нет.
- git diff --shortstat: 20 files changed, 120 insertions(+), 81 deletions(-), совпало точно.
- grep PauseScreensClosed в src/DanceLab.Core/Flow и tools/player_trial: 11 вхождений, совпало.
- grep OpenPauseCameraScreens: 0 файлов с вхождениями в src и tools/player_trial, совместимый вход снят, совпало.
- Строки шага в tools/player_trial/Features/AttemptFeature.cs: 558 568 1191 1192 1236 1237, совпало (объявление StepTo, вызов в StepByFlags и четыре пересылки интерфейсов).
- eol_crlf: у всех 20 изменённых файлов fixed 0 line(s), eol CRLF; файл отчёта fixed 6, норма по брифу.
- Сборка DanceLab.sln: Build succeeded, 0 Warning(s), 0 Error(s), совпало.
- Тесты DanceLab.sln: Voice Total 10 (Passed 9, Skipped 1), Core Total 616 (Passed 614, Skipped 2), Capture 57 (Passed 57, Skipped 0), View 878 (Passed 878, Skipped 0, было 876, плюс два факта), Failed 0 во всех, совпало.

## Неверно или неточно

- Не найдено: все числа брифа (замены, diff, grep, строки шага, сборка, тесты) сошлись с фактическим выводом команд.

## Пропущено

- Прогон с окном игры не выполнялся: по брифу его делает ведущий после слияния; в сценарии вида окна ожидается одна добавленная строка хода (открытие экрана командой).
- Коммит не делался: по брифу git не трогать (только status и diff).
