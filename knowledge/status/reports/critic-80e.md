# Second circuit, batch 80e
Дата: 25.12.2026. Копия: C:/work/dancelab-wt/c80e, HEAD 6104e53b. Граничные коммиты
партии 007b345c и 8f00e5a7 лежат в предках HEAD (git merge-base --is-ancestor: оба OK),
поэтому проверки текущего состояния файлов применимы к результату цепочки.

Метод: для каждого из семи коммитов node C:/work/dancelab/.pm/commit_check.cjs, отчёты
в .pm/cc_<коммит>.txt и cc_<коммит>_split.txt; классификация MISSING по split-файлам;
выборочные проверки git show и git grep по коммитам; размеры спорных blob-ов пересчитаны
locfile; независимый прогон в конце.

Примечание к классификации MISSING: в задачах 1, 5, 6 заметная часть строк MISSING это
закрытые переходники вида "private X имя => host.Имя;", оставшиеся в исходном файле без
изменений. Скрипт сверки снимает префиксы host./chrome./window. на стороне новых строк,
поэтому такие строки попадают и в MISSING (старый текст с host.), и в surplus
(нормализованная копия). Проверка по коду коммита: в AttemptFeature.cs на 007b345c строка 59
"private UiMode uiMode => host.UiMode;" присутствует, всего 23 строки с "=> host."; в
LoginFeature.cs на 78c29a1e 38 строк с "host.". Такие строки отнесены к классу (б).

## Задача 1: 007b345c, T111f8af3 (AttemptLiveRun, AttemptHudOps)

1: подтверждено. Новых файлов со звёздочкой нет (122, 144, 77, 113). AttemptFeature.cs 445 со
звёздочкой; текущее состояние locfile 176 строк кода, цепочка довела до нормы.
2: подтверждено. Таблица отчёта (514->445, 113, 77, 144, 122) совпадает с таблицей скрипта
(cc строки 7-11); новых фактов 8 = test facts delta 8; итог ведущего (514->445, минус 69,
113, 77) совпадает; View 2282->2290 согласовано с инкрементом.
3: подтверждено. cc строка 15: "pairs 180, same 4, wsonly 0, differs 11, unpaired 165".
4: подтверждено. MISSING 28: (а) 3, (б) 21, (в) 4, (г) 0, детали в секции классификации.
5: подтверждено. cc: AttemptHudOps: unique, AttemptLiveRun: unique.
6: подтверждено. Снятые мёртвые члены фичи отсутствуют в AttemptFeature на 007b345c: grep по
файлу на private TrialScorer, TrialScore? lastScore, userHeading, lastUserSeen, livePose01,
livePoseValid, ISceneActions Scene даёт 0. userHeading после снятия живёт только в других
типах (UserBodyDisplay.cs:43, MainWindow.cs:683, упоминание DuoAttemptRunner.cs:167);
private void UpdateLiveDuo остался только в AttemptLiveRun.cs:80 и MainWindow.Duo.cs:73;
private double PoseScore01 в AttemptLiveRun.cs:82 и MainWindow.Solver.cs:37; private double
ProfileLegM только в AttemptLiveRun.cs:83. Семь входов-переходников с прежними именами
(UpdateLive, StepUserBody, ResetUserDisplay, ResetBodyCalibration, UpdateHud, UpdateGameChrome,
LegHudLine) видны в surplus split. FollowSoloCalibration уехал без переходника: в фиче имени
нет, остался private-метод AttemptLiveRun.cs:178 и свой член UserBodyDisplay.cs:50 (его зовут
тесты UserBodyDisplayTests.cs:53,66). Записанная ведущим неточность брифа (вышло 445 вместо
ожидания 400-430) соответствует cc.
7: подтверждено. AttemptLiveRunTests.cs 144 строк кода, 4 факта; AttemptHudOpsTests.cs 122
строки кода, 4 факта (оба в пределах 200 и 3-8); каждый файл создаёт свой тип
(grep "new AttemptLiveRun(" = 1, "new AttemptHudOps(" = 1).

## Задача 2: afd2fe7a, T111f8pgs1 (SensorHeightEditor)

1: подтверждено. Новых файлов 98 и 99 без звёздочек; PreGameChrome.SceneParams.cs 189 без
звёздочки.
2: подтверждено. 247->189, 99, 98 совпадают с cc; факты 6 = delta 6; View 2290->2296
согласовано с инкрементом; итог ведущего (247->189, минус 58, 99) совпадает.
3: подтверждено. cc: "pairs 105, same 9, wsonly 0, differs 23, unpaired 73".
4: подтверждено. MISSING 21: (а) 9, (б) 10, (в) 2, (г) 0.
5: подтверждено. SensorHeightEditor: unique.
6: подтверждено. Строка HeadAnswer = (null, null); осталась в PreGameChrome.SceneParams.cs на
afd2fe7a (grep = 1). Обёртка PointM снята: git grep -w PointM на afd2fe7a по tools tests даёт
только SceneParamRowTexts.cs (объявление и строки словаря) и её тест SceneParamRowTextsTests
строка 64, то есть однофамильцев в другом типе. Доступности переходников в surplus split
соответствуют старым (public, internal, private).
7: подтверждено. SensorHeightEditorTests.cs 98 строк кода, 6 фактов, "new SensorHeightEditor("
= 1.

## Задача 3: cebf5fd7, T111f8pgs2 (SceneSetupMarks, SceneSetupStepTexts)

1: подтверждено. Новых файлов 98, 121, 109, 93 без звёздочек; PreGameChrome.SceneSetup.cs 199
без звёздочки.
2: неверно или неточно (одно число). 279->199 и 109 совпадают с cc; факты 11 = delta 11;
View 2290->2301 согласовано с инкрементом. Но SceneSetupStepTexts в отчёте и у ведущего 92,
в таблице скрипта 93; locfile blob коммита даёт 93.
3: подтверждено. cc: "pairs 163, same 0, wsonly 0, differs 27, unpaired 136".
4: подтверждено. MISSING 8: (а) 4, (б) 4, (г) 0.
5: подтверждено. SceneSetupMarks: unique, SceneSetupStepTexts: unique.
6: подтверждено. HeadAnswer = (null, null); осталась в PreGameChrome.SceneSetup.cs на
cebf5fd7 (grep = 1). Замечание ведущего про 18 аргументов конструктора SceneSetupMarks
подтверждается перечнем в surplus split (18 аргументов). Отклонение по доступностям
(UpdateSceneSetupMetrics, ApplySceneSetupDots, ApplySceneSetupPoint, ApplySceneSetupRing
стали public в типе) записано в отчёте и видно в split.
7: подтверждено. SceneSetupMarksTests.cs 98 строк кода, 5 фактов; SceneSetupStepTextsTests.cs
121 строка кода, 6 фактов; каждый файл создаёт свой тип (по одному "new <Тип>(").

## Задача 4: 919d7919, T111f8pgy1 (RecordsLibrary)

1: подтверждено. Новых файлов 123 и 97 без звёздочек; PreGameChrome.Styles.cs 164 без
звёздочки.
2: неверно или неточно (одно число). 213->164 и факты 7 = delta 7 совпадают; View 2286->2293
согласовано с инкрементом. Но RecordsLibrary в отчёте и у ведущего 96, в таблице скрипта 97;
locfile blob коммита даёт 97.
3: подтверждено. cc: "pairs 96, same 12, wsonly 0, differs 15, unpaired 69".
4: подтверждено. MISSING 9: (а) 1, (б) 8, (г) 0.
5: подтверждено. RecordsLibrary: unique.
6: подтверждено. BuildCards осталась в PreGameChrome.Styles.cs на 919d7919 (7 вхождений);
счётчик карточек пришёл делегатом buildCardsCount (split). Замечание ведущего про обёртки
MakeStars (PreGameChrome.Card.cs:324) и FormatDuration (:326), оставшиеся без читателей:
в tools и tests имена встречаются только в этих объявлениях, в типе RecordCardStars
(однофамильцы), в фабрике RecordsCardFactory и тестах RecordCardStarsTests, то есть зовущих
обёрток класса нет. Поверхность IRecordsLibraryHost из 5 членов видна в split.
7: подтверждено. RecordsLibraryTests.cs 123 строки кода, 7 фактов, "new RecordsLibrary(" = 1.

## Задача 5: 78c29a1e, T111f8lf2 (LoginDuoStep)

1: подтверждено. Новых файлов 197 и 139 без звёздочек; LoginSoloStep.cs 177 без звёздочки;
LoginFeature.cs 437 со звёздочкой, текущее состояние locfile 193 строки кода: цепочка довела
до нормы.
2: неверно или неточно (одно число). 533->437, 139, 196->196 и факты 4 = delta 4 совпадают;
View 2282->2286 согласовано с инкрементом. Но LoginSoloStep в отчёте и у ведущего 190->177,
в таблице скрипта 181->177; locfile blob-ов (до 919d7919, после 78c29a1e) даёт 181 и 177.
3: подтверждено. cc: "pairs 136, same 5, wsonly 0, differs 6, unpaired 125".
4: подтверждено. MISSING 48: (а) 2, (б) 40, (в) 6, (г) 0. Шесть снятых членов: DemoDuoMatch,
EnterDuo, floorYm, ritualDemoStand, DuoDemoRightId, saySink. В LoginFeature.cs на 78c29a1e
единственное вхождение этих имён это строка 45, док-комментарий; объявлений нет. Имена живут
дальше как члены других типов: свои пересылки в LoginDuoStep и LoginSoloStep, свои члены
DuoEntryOps, член поверхности ILoginHost и его реализации в MainWindow.Login и
MainWindow.Duo, члены окна, Regression.
5: подтверждено. LoginDuoStep: unique.
6: подтверждено. Отклонение по именованным аргументам видно в split (старые
ApplyDuoAnswer(i, yes: true/false), новые applyDuoAnswer(i, true/false)); ведущий принял.
Проверка DemoDuoMatch: в MainWindow.Duo.cs на 78c29a1e ровно одна строка с этим именем,
объявление члена окна (строка 113), вызовов в файле нет; это подтверждает вывод исполнителя
"StartDuoDemo его не зовёт" (чтение шло только из переезжающего StepRitualDuo, член снят).
Два переходника фичи (StepRitualDuo, UpdateDuoLoginPanel) видны в surplus.
7: подтверждено. LoginDuoStepTests.cs 197 строк кода (в пределах 200), 4 факта,
"new LoginDuoStep(" = 1.

## Задача 6: cea59db5, T111f8af4 (AttemptFlowCommands)

1: подтверждено. Новых файлов 159 и 89 без звёздочек; AttemptFeature.cs 409 со звёздочкой;
текущее состояние locfile 176 строк кода: цепочка довела до нормы.
2: подтверждено (с оговоркой). 445->409, 89, 159 и факты 7 = delta 7 совпадают; View
2334->2341 согласовано с инкрементом. Оговорка: в теме коммита "поверхность
IAttemptCommandsHost из 14 членов", фактически членов 13 (sed-подсчёт по файлу коммита) и
явных реализаций 13; в отчёте исполнителя указано 13, то есть отчёт верен, тема коммита нет.
3: подтверждено. cc: "pairs 83, same 4, wsonly 0, differs 8, unpaired 71".
4: подтверждено. MISSING 46: (а) 8, (б) 38, (в) 0, (г) 0.
5: подтверждено. AttemptFlowCommands: unique.
6: подтверждено. Семь явных реализаций IAttemptActions стали однострочными переходниками:
grep "IAttemptActions.*=> commands." по файлу коммита даёт 7. Отклонение по члену Paused
записано в отчёте, ведущий принял, Paused виден в split среди членов поверхности. Порядок
вызовов ядер в BeginPreview прежний (NoteProgram, потом CountdownTimer.Stop, потом
CountdownRemaining: старые строки 28-30 и новые 131-133 split).
7: подтверждено. AttemptFlowCommandsTests.cs 159 строк кода, 7 фактов, "new
AttemptFlowCommands(" = 1.

## Задача 7: 8f00e5a7, T111f8tf1 (перенос факта в новый файл)

1: подтверждено. Новый файл 30 без звёздочки; исходный 190 без звёздочки (норма достигнута
самой задачей).
2: подтверждено. 207->190 и 30 совпадают; факты 11->10 и 0->1, test facts delta 0.
3: подтверждено. cc: "pairs 23, same 0, wsonly 0, differs 0, unpaired 23".
4: не применимо. Скрипт сверку слово в слово не запускал (новых типов нет, "source -");
содержательная проверка переноса сделана в пункте 6.
5: не применимо. Новых типов нет ("new types 0").
6: подтверждено. Тело факта CountingAndQuestion_HeadRows_DuoConfirmOfferBeforeOutcome и его
док-блок совпадают слово в слово: md5 извлечённого тела в старом файле (ce a59db5,
PlayerFlowPreGameLoginStepRowsTests.cs) и новом (8f00e5a7,
PlayerFlowPreGameLoginConfirmRowsTests.cs) равны (ad77bf3d5cfdd4cfbd8f5a88b9be3a89),
md5 док-блока равны (5ae68e7e5d8c3351cc0704ad5b15ff90). Из исходного файла факт удалён
(0 вхождений на 8f00e5a7). Помощник Step продублирован закрытой копией (grep "private .* Step("
в новом файле = 1).
7: не применимо. Новый тип не заводился; новый файл несёт один перенесённый факт, диапазон
3-8 фактов новых типов к нему не применяется.

## Классификация MISSING (итог по задачам)

Задача 1 (28 строк): (а) 3, (б) 21, (в) 4, (г) 0.
(а): заголовок класса AttemptFeature (список поверхностей расширен IAttemptLiveHost и
IAttemptHudHost); scorer и lastScore (объявления с сеттерами заменены getter-only пересылками
в новых типах, AttemptLiveRun.cs:75 и AttemptHudOps.cs:70).
(в): UpdateLiveDuo, PoseScore01, ProfileLegM, userHeading (см. пункт 6 задачи 1).
(б): 10 свойств-переходников => host.X (uiMode, stage, session, opts, track, musicTailClock,
fallbackClock, countdownIndex, trialParams, demoInput), 6 методов-переходников => host.X(...)
(DuoAttemptOn, CoverageOk, RestartDiag, ClockSeconds, AttemptPlayersText, StartDuoAttempt),
3 строки конструктора с () => host.Track / host.UiMode / host.DuoAttemptOn (в новом файле
строка 181 и дальше), 2 явные реализации (IAttemptStartGateHost.Tuning,
IPlaybackOwner.MenuHintText) с host.X; все присутствуют в новом файле без изменений.

Задача 2 (21 строка): (а) 9, (б) 10, (в) 2, (г) 0.
(а): 7 объявлений полей (private -> internal в типе: selectedSensorHeight,
selectedHeightBySensor, sceneParamsHeightBand, measuredSensorHeightM, heightButtonTitles,
sensorHeightValueText, sensorHeightMarkText), SetMeasuredSensorHeight (public -> internal),
ApplyHeightHighlight (private -> internal).
(в): обёртка PointM и строка её тела return SceneParamRowTexts.PointM(point).
(б): 3 публичных свойства стали пересылками sensorHeight.X (SelectedSensorHeightStep,
SelectedSensorHeightBySensor, HeightButtonTitles); строки чтения sceneData -> sceneData()
(2 строки), FindBandButton -> findBandButton, BuildSceneParamsBand -> buildSceneParamsBand
(2 строки), selectedDiagonal -> selectedDiagonal(), плюс HasSceneParamsChoice.

Задача 3 (8 строк): (а) 4, (б) 4, (г) 0.
(а): UpdateSceneSetupMetrics, ApplySceneSetupDots, ApplySceneSetupPoint, ApplySceneSetupRing
(private -> public в типе).
(б): SceneSetupTargetFractions -> targetFractions (2 строки), CurrentScreen ->
currentScreen() и sceneSetupStep -> step(), SetStatusLine -> setStatusLine.

Задача 4 (9 строк): (а) 1, (б) 8, (г) 0.
(а): заголовок partial-класса PreGameChrome (добавлен IRecordsLibraryHost).
(б): инициализаторы recordCards и recordsCard (CompareTakes -> PreGameChrome.CompareTakes,
FormatDuration и MakeStars -> RecordCardStars.*), 3 записи recordsPage = 0 -> RecordsPage = 0,
3 вызова BuildCards(...).Count -> buildCardsCount(...).

Задача 5 (48 строк): (а) 2, (б) 40, (в) 6, (г) 0.
(а): строка создания LoginSoloStep (снят параметр profiles), объявление StepRitualDuo (тело
стало переходником, в типе добавлен параметр-делегат applyDuoAnswer).
(в): DemoDuoMatch, EnterDuo, floorYm, ritualDemoStand, DuoDemoRightId, saySink.
(б): остальные переходники => host.X (свойства с get/set и без), строка
host.ApplyKnownBuilds(), два вызова ApplyDuoAnswer с именованным аргументом.

Задача 6 (46 строк): (а) 8, (б) 38, (г) 0.
(а): заголовок класса (добавлен IAttemptCommandsHost) и семь явных реализаций IAttemptActions
(стали однострочными переходниками commands.X).
(б): чтения carrierState.Halted (4 строки), countdownTimer.Stop (3), countdownRemaining,
flow.NoteProgram, journal?.Reason (2), flags.StartGate, flags.Paused, заменённые членами
поверхности (CarrierHalted, CountdownTimer, CountdownRemaining, NoteProgram, Journal,
StartGate, Paused); переходники => host.X (16 свойств и методов); 3 строки конструктора с
host.X; 4 явные реализации (Tuning, UpdateLiveDuo, PoseScore01, MenuHintText) с host.X.

Задача 7: сверка слово в слово скриптом не запускалась (нет нового типа).

Класс (г): пусто во всех семи задачах.

## Сторонние находки (вне чек-листа)

- Числа View до/после не сшиваются между задачами цепочки: af3 2282->2290, pgs1 2290->2296,
pgs2 2290->2301, pgy1 2286->2293, lf2 2282->2286, af4 2334->2341. Внутри каждой задачи
прирост совпадает с её delta, но база задачи не равна результату предыдущей: задачи писались
в параллельных копиях на разных базах. Истину даёт независимый прогон ниже.
- Тема коммита cea59db5 называет 14 членов поверхности IAttemptCommandsHost, фактически 13
(отчёт исполнителя говорит 13 и перечисляет 13, код даёт 13).
- Три числа отчётов расходятся с таблицей скрипта: SceneSetupStepTexts 92 против 93,
RecordsLibrary 96 против 97, LoginSoloStep до 190 против 181 (отмечены в пунктах 2 задач
3, 4, 5).

## Независимый прогон

bash /c/work/dancelab/.pm/copy_check.sh c80e t80e: build exit 0, ошибок сборки 0 (grep -c error = 0), test exit 0, четыре строки Passed!, отказов 0:
- DanceLab.Core.Tests: Passed 1085, Skipped 2 (совпало с ожиданием);
- DanceLab.Capture.Tests: Passed 93 (совпало);
- DanceLab.Voice.Tests: Passed 22, Skipped 1 (совпало);
- DanceLab.View.Tests: Passed 2475 (совпало).
Все числа совпали с ожиданием брифа; число пунктов итога не меняется.

## Итог

Из 42 пунктов: подтверждено 36, неверно или неточно 3 (пункты 2 задач 3, 4, 5), не применимо 3
(пункты 4, 5, 7 задачи 7), не подтвердил 0, пропущено 0. Класс (г) классификации MISSING пуст.


## Разбор ведущего (20:23 мск)

Отчёт критика прочитан целиком. Независимый прогон в копии партии зелёный: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475, отказов 0. Дефектов кода не найдено, класс «требует объяснения» пуст во всех семи задачах. По пунктам:

- Пункт 2 задач 3, 4, 5 (SceneSetupStepTexts 92 против 93, RecordsLibrary 96 против 97, LoginSoloStep «до» 190 против 181): неточности чисел в старых отчётах, записаны в список неточностей итогового отчёта. После-числа и числа фактов совпадают.
- Сторонние находки: числа тестов вида у задач с параллельных копий не сшиваются между собой (верно, итог даёт независимый прогон); тема коммита T111f8af4 называет 14 членов поверхности, в коде 13 (неточность темы, отчёт верен).
- Обёртки MakeStars и FormatDuration в PreGameChrome.Card.cs без читателей: сняты задачей зачистки T111f8cl2 (идёт).

Вывод: партия 80e принята, исправлений кода не требуется.
