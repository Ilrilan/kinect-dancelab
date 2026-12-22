# Критик, партия 41: нарезка водителей регрессий, задачи R6, R7 и R8

Проверка чек-листа ведущего по трём задачам нарезки водителей регрессий цепочки К16 (specs/player/trial-architecture.md): R6 «выходы настройки, ритуал входа и профили, редактор профиля» (570be3d), R7 «путь по новому дереву: стиль, записи, карточка записи, кто играет» (ae148f9), R8 «жесты на экране стиля» (0387900). Копия критика C:\work\dancelab-wt\crit41, HEAD 0387900. Бриф: .pm/briefs/task-crit41.md (16 пунктов, готовые команды и ожидания ведущего: состав коммитов, перенос слово в слово утилитой moved_check по каждой задаче, мультимножество проверок по всему файлу до и после нарезки, строки кода, видимость членов окна, сборка и тесты в копии, концы строк, оформление отчётов). Расход критика: 0,23 млн токенов, 15 вызовов инструмента, 2,7 минуты, уровень high.

Прогоны с окном у ведущего (основная папка): 105 и 106 после R6 и R7 (перед игрой: 724 проверки, отказов 0, журналы совпадают с предыдущими); 108 после R8 и задач B5 и B6 (все шесть сценариев с окном). Прогоны ведущего, критиком не повторялись.

Разбор замечаний ведущим (22.12.2026, 17:08–17:11 мск). Замечаний к коду нет: все 16 пунктов подтверждены, пропущенных нет. Подтверждено известное ведущему: при проверке R7 перенос слово в слово даёт одну строку «missing», это метод-пересылка PagerState, который задача R8 заменила прямыми вызовами (в корне метод остался); мультимножество проверок по всему файлу до и после трёх нарезок равно по числу (333 = 333), расходится одна пара ключей Say, где в вычисляемый текст вставлено «window.» перед обращением к окну, состав имён тот же. Независимый прогон в копии критика: сборка без ошибок и предупреждений, Core 615 (613 пройдено, 2 пропущено), View 862, Capture 57, Voice 10, провалов нет.

## Отчёт критика, партия 41: копия .pm/critic41_answer.md

### Подтверждено

1: 10 файлов, числа сходятся: PreGameRegression 6/382, SceneSetupExit 161/0, RitualProfiles 195/0, ProfileEditor 153/0, SceneSetupAccuracy 2/2, MainWindow 6/2, Profiles 3/3, Play 1/1, Drivers 3/3, отчёт 57/0 (git show --numstat 570be3d)
2: 5 файлов: PreGameRegression 2/207, StylesRecords 254/0, Profiles 1/1, Drivers 1/1, отчёт 32/0 (git show --numstat ae148f9)
3: 5 файлов: PreGameRegression 2/176, StyleGestures 222/0, MainWindow 5/5, StylesRecords 4/6, отчёт 31/0 (git show --numstat 0387900)
4: cut 382 lines, old non-empty 358, missing 0 (cut_ranges.cjs 118-499 + moved_check.cjs)
5: cut 207 lines, old non-empty 200, missing 1, единственная строка "- string PagerState() => PagerState();"; в корне grep "string PagerState() => ui.PagerState();" даёт 1
6: cut 176 lines, old non-empty 165, missing 0, surplus 42
7: вызовы в корне на строках 116, 118, 120, 124, 140 именно в этом порядке (grep -n)
8: before 333 (283/19/31), after 333 (283/19/31), only before 1, only after 1; пара Say: в after добавлено "window." перед preGame.RecordStatusText (.pm/out/names.txt строки 2-3)
9: 1810 до нарезки; после: 1177, 130, 151, 124, 200, 176 (code_lines.cjs)
10: Drivers 130, 156, 330, все 3 с комментарием internal: Regression; Profiles 27, 31, 39; Play 59; MainWindow 395, 874, 875, 876, 877, все 5 internal
11: HoldTicks 217; OpenProfiles 25; MainWindow 239, 598, 741, 744, 759, все 5 с комментарием internal: Regression/PreGameStyleGesturesRegression
12: ui.PagerState() = 4, private string PagerState = 0
13: сборка 0 Warning(s), 0 Error(s); тесты: Core Total 615 (Passed 613, Skipped 2), View 862, Capture 57, Voice Total 10 (Passed 9, Skipped 1), строк Failed 0 (dotnet build, dotnet test --no-build)
14: files 11, problems 0 (eolchk.cjs .pm/files.txt: CRLF, LF-only 0, BOM 0)
15: grep -c "\*\*" даёт 0 в каждом из трёх отчётов; node .pm/dash.cjs: символ 8212 равен 0 в каждом
16: прогон ведущего, вне проверки

### Неверно или неточно


### Пропущено

Нет: все пункты проверены.
