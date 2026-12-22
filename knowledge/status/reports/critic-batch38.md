# Критик, партия 38: нарезка К16, задача R5, обе части (c8ed092, c9709ed)

Проверка чек-листа ведущего по нарезке К16, задаче R5 (обе части слиты в основную ветку: c8ed092 и c9709ed): группа «Полная настройка» (548 строк кода) вынесена из метода RunPreGameRegression в четыре файла-сценария (PreGameSceneSetupEntryRegression, PreGameSceneSetupPointsRegression, PreGameSceneSetupAccuracyRegression, PreGameSceneSetupAnswersRegression), помощник ZoneAim переехал в PreGameUiChecks. Копия критика C:\work\dancelab-wt\crit38, HEAD b60e90d. Бриф: .pm/briefs/task-crit38.md (19 пунктов, готовые команды и ожидания ведущего). Расход критика: 3,38 млн токенов, 41 вызов инструмента, 5 минут.

Прогоны с окном у ведущего (основная папка): 101 (после части 1, c8ed092) и 102 (после части 2, c9709ed): сценарий pregame 724 проверки, отказов 0, записи flow 49, сверка с базелью 91 без расхождений; тесты View 808, Core 602, Capture 57, Voice 10; сборка без предупреждений.

Разбор замечаний ведущим (22.12.2026, 15:36 мск). Замечаний к коду нет: все 19 пунктов подтверждены, пропущенных нет. Два неточных места, оба не код: (1) в отчёте части 2 (K16-r5b-scene-setup-accuracy-answers.md) на строках 93 и 95 после правки ведущего остались два длинных тире (неточность чек-листа и правки ведущего; исправлены при приёмке); (2) в PreGameSceneSetupAccuracyRegression.cs расхожие кавычки „Точность низка« стоят в двух строках (2 и 21), а не в одной, как знал ведущий; правка комментария внесена в следующую задачу цепочки. К пункту 15: строка тестов Core читается как Passed 600, Skipped 2, Total 602, итог 602 верен (неточность формулировки ожидания).

## Отчёт критика, партия 38: копия C:\work\dancelab-wt\crit38

### Подтверждено

1: numstat c8ed092 точно по брифу: шесть файлов, все числа добавлений и удалений совпали.
2: numstat c9709ed точно по брифу: девять файлов, все числа совпали.
3: moved_check: missing ровно 4, и это ровно три строки комментария ZoneAim и `void SetupReachAccuracyLow() => SetupReachAccuracyLow(setupShiftPx);`.
4: 418 (354/25/39) = 418 (354/25/39), only 0/0; без UiChecks 407 (348/23/36) против 406 (348/23/35), only before 1.
5: корень 283/19/31; Entry 17/2/0; Points 16/0/0; Accuracy 15/1/1; Answers 17/1/3.
6: 2357 / 1810 / 105 / 171 / 191 / 191 / 154; все файлы-сценарии не выше 200.
7: PreGameRegression.cs:93-103: четыре создания и вызова подряд сразу после menu.Run() (строка 94); ZoneAim пересылка на строке 66; SetupDrivePass, SetupPlaceWait, SetupEnterPoints и var demoCenter в корне 0.
8: diff c8ed092^ c9709ed: ShowSceneSetupDone, ReadJournalLines, шесть констант (включая SceneSetupPlaceTitleCenter), четыре свойства только для чтения; других изменений в трёх файлах нет, у каждой открытой строки комментарий // internal.
9: в Points ровно три private void Setup…; grep -rn "internal: Regression/PreGameRegression " даёт 0.
10: шапки, строка 2: файл 1–4 из 4 группы «Полная настройка» в Entry, Points, Accuracy, Answers.
11: await = 3; public async Task Run() (Answers); public void Run() (Accuracy); private async Task RunPreGameRegression() (корень).
12: Answers.cs:49: `0.20 / GestureDemo.Scene.WidthM * window.shell.ActualWidth`; старый корень, строки 401 и 584: выражение то же.
13: во всех четырёх классах поля private readonly (window, checks, ui, inv; demos у Points, Accuracy, Answers); копий tuning, scene, scenePath, gestureDemoPose и sceneSetup* нет (grep 0).
14: путей под tests/ в обоих numstat нет.
15: build 0 ошибок, 0 предупреждений; тесты: Core 602 (строка: Passed 600, Skipped 2, Total 602), View 808, Capture 57, Voice 10; Failed 0; всего 1477.
16: девять затронутых файлов кода: CRLF, UTF-8 без BOM, конец файла 0d 0a.
18: строка 2 PreGameSceneSetupAccuracyRegression.cs с расхожими кавычками „Точность низка« подтверждена, но «знак „ встречается только в этой строке» неверно: в этом файле знак „ на строках 2 и 21 (тот же паттерн „Точность низка« в summary) и 176 („да“ и „нет“); в остальных трёх файлах группы 0.
19: прогон ведущего, вне проверки.

### Неверно или неточно

17: неверно или неточно (частично): числа отчётов сходятся с измерениями (2143 по c8ed092; 105; 171; 1810; 191; 191; 154; «снято 333 … не найдено 0»; жирного 0/0), но «без длинного тире» не выполняется: knowledge/status/reports/K16-r5b-scene-setup-accuracy-answers.md:93 и :95 содержат U+2014 (два тире).

### Пропущено

Нет: все пункты проверены.
