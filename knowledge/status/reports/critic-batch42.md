# Критик, партия 42: задача B4 «показ и конец носителя»

Проверка чек-листа ведущего по изменению автомата, этап B, задача B4 «показ и конец носителя» (specs/player/trial-architecture-change.md; слита 3e208ba). Копия критика C:\work\dancelab-wt\crit42, HEAD 31fa9a6 (проверяемый коммит 3e208ba; следующий за ним 31fa9a6 только записи). Бриф: .pm/briefs/task-crit42.md (16 пунктов, готовые команды и ожидания ведущего: состав коммита, строки таблицы ступени Play после задачи, перенос слово в слово утилитой moved_check, пересылки и действия, регистрации и условия в окне, новые факты тестов, сборка и тесты в копии, концы строк пятнадцати файлов кода, оформление отчёта исполнителя). Расход критика: 0,29 млн токенов, 28 вызовов инструмента, 3,0 минуты, уровень high.

Прогоны с окном у ведущего (основная папка): 109 после задачи B4 (все шесть сценариев с окном: 724, 40, 189, 124, 19 и 30 проверок, отказов 0, строк отказа 0, окончаний «окно осталось» 0; тесты Core 616, View 877, Capture 57, Voice 10). Строки переходов совпадают с прогонами 104 и 108 (49, 2, 73, 21, 8, 14). Отличия журналов от прогона 108 разобраны ведущим: в 108 отличались одна-две записи о паузе в трёх сценариях (причина записи и число пауз в каталоге зависят от времени между кликом сценария и следующим шагом), прогон 109 по числу пауз и их причинам совпадает с прогонами 100, 103 и 104. Прогоны ведущего, критиком не повторялись.

Разбор замечаний ведущим (22.12.2026, 17:54–17:57 мск). Замечаний к коду нет: 15 проверяемых пунктов подтверждены, пропущенных нет; пункт 16 (прогоны ведущего с окном) вне проверки. Независимый прогон в копии критика: сборка без ошибок и предупреждений, Core 616 (614 пройдено, 2 пропущено), View 877, Capture 57, Voice 10, провалов нет.

## Отчёт критика, партия 42: копия .pm/critic42_answer.md

### Подтверждено

1: подтверждено. git show --numstat 3e208ba: 16 файлов; все числа numstat совпадают (PlayerFlow.PlayStart.cs 11 и 8, AttemptPlayback.cs 40 и 15, AttemptRestart.cs 13 и 1, AttemptFeature.cs 17 и 4, MainWindow.Input.cs 4 и 3; тесты: 5 и 5, 11 и 10, 57 и 2, 1 и 1, 31 и 0, 15 и 0, 26 и 0, 300 и 0, 1 и 1, 1 и 1; отчёт 29 и 0).
2: подтверждено. grep даёт 37, 43, 51, 57, 59, 60, 68; Read 53-69: у шага Final клетки PlaybackEnded нет (строка 57, комментарий о снятой строке); у Preview восемь клеток по порядку: PlaybackEnded 59, StopPoseFired 60, Press StopPreview 61, ToTracks 62, выбор Start 63-65 (GateWanted: StartHeld и Start, обе PlaySteps.Preview), выбор CountdownTick 66-68 (CountdownNotLastTick: CountdownTickStep и PreviewCountdownEnd, обе PlaySteps.Preview).
3: подтверждено. grep -o SameStep: PlayerFlow.Play.cs 21 и 287; в PlayerFlow.PlayStart.cs слова нет.
4: подтверждено. строк 235; "Final | PlaybackEnded" 0; шесть строк 258-265: PlaybackEnded и StopPoseFired с исходом PreGame.PreviewDone, Start с [GateWanted] StartHeld и Start, CountdownTick с [CountdownNotLastTick] CountdownTickStep и PreviewCountdownEnd, все с исходом Preview.
5: подтверждено. FlowMachineRowsFindTests.cs строки 215 (284) и 216 (58); MainWindowPlayWiringTests.cs строка 117 (235).
6: подтверждено. grep даёт 415, 449, 458, 467, 476; ShowFinalCore начинается с причины "конец трека" (417) и записи event (419), тела без записи шага, конец на ShowFinalOverlayByMode (444); AttemptFinish 449: ShowFinalCore и UpdatePlayButton; PreviewEndByCarrier 458: причина и EndPreview(done: true, sec: owner.ClockSeconds()); FinishPlayback 467: ветка PreviewMode зовёт PreviewEndByCarrier, затем ShowFinalCore, StepTo(PlaySteps.Final) (476), UpdatePlayButton.
7: подтверждено. old non-empty 403; new non-empty 424; missing 10, ровно описанные десять строк (строка с "позой", восемь строк прежнего summary FinishPlayback, строка owner.EndPreview), других кодовых строк среди missing нет.
8: подтверждено. grep даёт 734, 735, 765 (пересылки) и 961 (PreviewEndByPose, тело 963-964: причина "поза остановки танца" и EndPreview(done: false, sec: ClockSeconds())); удалённых строк в diff 4.
9: подтверждено. grep даёт 173, 186, 202 (186 между ними); тело 188-192 из пяти строк, без StepTo, StepByFlags и RestartFromZero; удалённых строк в diff 1.
10: подтверждено. регистрации 571, 572, 573, 593, 594 в указанном порядке; "CountdownTick" и "StopPosePause" 0; guards.Register(PlayGuards. 12.
11: подтверждено. 11 факта в FlowCoordinatorPreviewCarrierFamilyTests.cs; по 1 вхождению имён в PlayTableTests.cs, AttemptPlaybackTests.cs, AttemptStepTests.cs, AttemptRestartTests.cs.
12: подтверждено. во всех трёх файлах twelve-stem 1, eleven-stem 0.
13: подтверждено. сборка: 0 Warning(s), 0 Error(s); тесты: Voice Total 10 (Passed 9, Skipped 1), Core Total 616 (Passed 614, Skipped 2), Capture 57, View 877, строк Failed нет.
14: подтверждено. eolchk: files 15, problems 0 (CRLF, utf8 без BOM).
15: подтверждено. "**" 0; em-dash count 0 (скрипт .pm/dash.cjs).
16: прогон ведущего, вне проверки.

### Неверно или неточно


### Пропущено

Нет: все пункты проверены.

Критик партии 42
Подтверждено
Неверно или неточно
(пусто)
Пропущено
(пусто)
Полный прогон: dotnet build и dotnet test в C:/work/dancelab-wt/crit42/DanceLab.sln: сборка 0 Warning(s), 0 Error(s); тесты Voice 10, Core 616, Capture 57, View 877, отказов 0.
