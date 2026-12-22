# Критик, партия 40: задачи B5 и B6 «экраны паузы, выход из попытки»

Проверка чек-листа ведущего по изменению автомата, этап B, задачи B5 и B6 «экраны паузы, выход из попытки» (83e30ea): у каждой строки таблицы одна цель, выбор ракурса и открытие экранов решают условия строки, действие делает один эффект и шаг не пишет; совместимые входы остались для прямых вызовов до задачи B7. Копия критика C:\work\dancelab-wt\crit40, HEAD 0387900 (проверяемый коммит 83e30ea, следующий за ним коммит нарезки регрессий не проверялся). Бриф: .pm/briefs/task-crit40.md (22 пункта: 20 проверяемых, два по брифу вне проверки: известная неточность слов ведущего и прогон ведущего; на каждый пункт готовая команда и ожидаемые числа). Расход критика: 0,16 млн токенов, 13 вызовов инструмента, 2,5 минуты, уровень high.

Прогоны с окном у ведущего (основная папка): 108 после задач B5 и B6 и нарезки R8 (все шесть сценариев с окном): проверки 724, 40, 189, 124, 19, 30, отказов 0, строк отказа 0, окончаний «окно осталось» 0; сверка журналов 108 с прогоном 104: строки переходов совпадают по всем шести сценариям (49, 2, 73, 21, 8, 14), расхождений 0; окончания «флаги разошлись» как в базели (вид окна 2, вдвоём 1); тесты Core 615, View 862, Capture 57, Voice 10; сборка без предупреждений. Прогон 107 не считается доказательством: остановленный запуск сценария продолжал работать, и два прогона шли параллельно.

Разбор замечаний ведущим (22.12.2026, 17:23–17:26 мск). Замечаний к коду нет: все 20 проверяемых пунктов подтверждены, неверно или неточно: пусто; пункты 18 и 22 по брифу вне проверки (известная неточность слов ведущего и прогон ведущего). Неточность слов, известная ведущему: в трёх summary тестов и в отчёте исполнителя число имён условий названо «одиннадцать», фактически их двенадцать (пункт 2: двенадцать констант, двенадцать регистраций, факт Guards_NamedByStageB держит множество из двенадцати имён); код верный, поправка слов внесена в задачу B4. Известное до задачи B7: действие SwitchAngle через совместимый ClosePauseCameraScreens ещё пишет шаг по полям (снимается в B7). Независимый прогон в копии критика: сборка без ошибок и предупреждений, Core 615 (613 пройдено, 2 пропущено), View 862, Capture 57, Voice 10, провалов нет.

## Отчёт критика, партия 40: копия .pm/critic40_answer.md

### Подтверждено

1: подтверждено. git show --numstat 83e30ea: ровно 21 файл, все пары добавлено/удалено совпадают с перечнем (PlayGuards 9/0, PlayerFlow.Play 13/0, PlayPause 9/6, PlayScreens 11/10, PlayStart 5/4, AttemptFeature 45/9, ViewsFeature 43/0, MainWindow.Input 7/7, MainWindow.Views 1/0, все тесты и отчёт 85/0).
2: подтверждено. PlayGuards.cs: константы на строках 18, 21, 24, 27, 31, 34, 37, 41, 45, 48, 51, 54, порядок GateWanted … AngleAvailable, всего 12.
3: подтверждено. Определения PlayerFlow.Play.cs:173 (PlayingPauseCameraCell) и 179 (PauseAngleCell); вызовы PlayStart.cs:48, PlayScreens.cs:30, 34, 47.
4: подтверждено. PlayerFlow.Play.cs:173-175: Choice(Press, Targets.PauseCameraScreen, When(CameraScreensOnPlay, "PauseAndOpenPauseCamera", PlaySteps.PauseCamera)), один вариант.
5: подтверждено. PlayerFlow.Play.cs:179-182: When(AngleAvailable, "SwitchAngle", PauseMenu + "*") и Plain("SwitchAngle", screenStep + "*").
6: подтверждено. 5 строк: Play.cs 21 и 287, PlayStart.cs 58, 64, 65; в PlayPause.cs и PlayScreens.cs вхождений 0.
7: подтверждено. grep -c даёт 1, единственная строка 4, комментарий формата.
8: подтверждено. 234 строк данных; [GameUi] 4; [CameraScreensOnPlay] 1; [AngleAvailable] SwitchAngle -> PauseMenu 6; SwitchAngle -> PauseCamera 4; SwitchAngle -> PauseViews 2.
9: подтверждено. FlowMachineRowsFindTests.cs:215 Assert.Equal(283, variants); :216 Assert.Equal(56, multiVariantKeys).
10: подтверждено. AttemptFeature.cs: 475, 511, 519, 521, 526, 529, 534, 540, 542, все шесть шаблонов на указанных строках.
11: подтверждено. AttemptFeature.cs:513-514 те же две строки ядра, что в 83e30ea^ на 473-474; PauseCameraOpen зовёт только ядро (521); PauseAndOpenPauseCamera: playback.Pause() 528, затем ядро 529; PauseCameraClose зовёт ClosePauseCameraScreensCore() (536); StepTo/StepByFlags в трёх телах нет; GameUi 540, CameraScreensOnPlay 542.
12: подтверждено. StepTo на 476, StepByFlags на 498; в диапазоне 551-563 записей шага нет (следующее вхождение 602, определение метода); вне определений и интерфейса OpenPauseViewsScreen/ClosePauseViewsToCamera встречаются только в MainWindow.Input.cs:549 и 597.
13: подтверждено. ViewsFeature.cs:546 internal bool AngleAvailable; тело 546-582 повторяет охранные возвраты SwitchAngle (589-651) в том же порядке по тем же данным; ClosePauseCameraScreens в SwitchAngle на 605, 612, 637, 661.
14: подтверждено. MainWindow.Input.cs: 548, 549, 569, 570, 578, 597 с ожидаемым содержимым; guards.Register(PlayGuards.) 12, строки 609-620, последние три GameUi, CameraScreensOnPlay, AngleAvailable; MainWindow.Views.cs AngleAvailable 1.
15: подтверждено. git diff | grep -c "^-[^-]": AttemptFeature 9, ViewsFeature 0, MainWindow.Input 7.
16: подтверждено. AttemptFeature.cs:857-861: HideFinalOverlayCore(); BackToLibrary(); записей шага нет.
17: подтверждено. FlowCoordinatorPauseScreensFamilyTests.cs [Fact] 7; AttemptPauseScreensTests.cs [Fact] 9; MainWindowPlayWiringTests.cs:117 Assert.Equal(234, checkedRows); AttemptStepTests.cs:172 факт PauseScreens_ViewsOpen_And_Close_DontWriteStep.
18: известно, вне проверки (по брифу).
19: подтверждено. dotnet build: 0 Warning(s), 0 Error(s); dotnet test --no-build: Core Total 615 (Passed 613, Skipped 2), View 862, Capture 57, Voice Total 10 (Passed 9, Skipped 1), Failed 0.
20: подтверждено. node .pm/tools/eolchk.cjs .pm/files.txt: files 20, problems 0.
21: подтверждено. grep -c "\*\*" по отчёту даёт 0; node-скрипт .pm/dash.cjs: emdash 0.
22: прогон ведущего, вне проверки (по брифу).

### Неверно или неточно


### Пропущено

Нет: все пункты проверены.
