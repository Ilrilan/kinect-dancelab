# df1: снять 36 неиспользуемых закрытых пересылок

Дата: 25.12.2026
Статус: завершено (частично по брифу, причина ниже)

## Сделано

Из 36 строк таблицы брифа удалены 12; компилятор подтвердил, что во всём решении нет ни одного обращения к ним:

- Features/AttemptFeature.cs: 5 строк (lastScoredT, coverageSum, coverageCount, finalDurationSec с хвостовым комментарием, OpenPauseCameraCore);
- Features/SceneSetupFeature.cs: 2 строки (SolveSceneSetup, SaveScene с хвостовым комментарием);
- MainWindow.Journal.cs: 1 строка (DeleteHistoryFile);
- MainWindow.Play.cs: 2 строки (ResetUserDisplay, ResumeFromPause);
- MainWindow.SceneSetup.cs: 1 строка (SceneSetupPlaceRemainingText);
- MainWindow.cs: 1 строка (sceneCheckDoneUntil).

Итоговые изменения только в этих 6 файлах; строки удалялись целиком, соседние строки и комментарии не тронуты. Advisor.cs, Duo.cs, Media.cs, RecordCardFeature.cs, PlayGate.cs, Ritual.cs, SceneCheck.cs без итоговых изменений (удалённые строки восстановлены или не трогались).

Шаг 4 (сканер): напечатал "groups 226" и список unused из 24 строк, а не ожидаемое "только groups 218" (разбор ниже). Сканер при этом подтверждает: 12 строк, оставленные мной удалёнными, в его списке отсутствуют, то есть мертвы и по инструменту.

copy_check df1 tdf1 (финальный прогон): build exit 0, "0 Warning(s)", test exit 0. Строки Passed!:
- Passed! - Failed: 0, Passed: 1075, Skipped: 2, Total: 1077 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 1963, Skipped: 0, Total: 1963 - DanceLab.View.Tests.dll
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll

Числа совпали с ожиданием брифа (Core 1077 всего, 2 пропуска; View 1963; Capture 93; Voice 23 всего, 1 пропуск; отказов 0).

## Неверно или неточно

1. Посылка брифа "больше никем не читаются" подтвердилась не для всех строк. 11 строк из 36 используются кодом, который сканер шага 4 не видит: tools/player_trial/Regression/*.cs (это частичные классы MainWindow: Drivers, MediaRegression, MusicRegression, PreGameRegression, UiRegression) и tools/player_trial/Shots/GameShots.cs. Команда шага 4 сканирует только Features/*.cs и *.cs верхнего уровня, поэтому сканер считает эти строки мёртвыми. Первая copy_check упала: 41 ошибка CS0103 по именам AdvisorOpenAndAsk, AdvisorFailNote, FindDanceRef, advisorLast, StepDuoHead, TrackDurationSec, FindVideo, Dur, SetPauseMenu, ShowFinalOverlay, tutorialFrozen и каскад CS1503 в GameShots.cs. Эти 11 строк восстановлены точно на исходные позиции (включая tutorialFrozen с хвостовым комментарием: пометка "ставят снимки" оказалась верной). Финальная проверка зелёная.

2. Правило шага 2 (поиск имени в кавычках) сработало не на отражение, а на заглушки тестов: найденные строки это логи самих фейков (Calls.Add("Имя"), Assert.Contains("Имя", ...)) в tests/DanceLab.View.Tests; к продакшн-пересылкам они не относятся. По букве брифа 13 соответствующих строк не удалял. Имена и места: RecomputeStopPoseIntervals (RecordCardLoaderTests.cs:76; RecordCardFeatureTests.Navigation.cs:58; RecordCardSpeedTests.cs:117; RecordCardFeatureTests.Stubs.cs:83; RecordCardStartTests.Fakes.cs:154; RecordCardSpeedTests.Fakes.cs:70; MediaFeatureTests.Helpers.cs:160), ApplySpeedSound (RecordCardFeatureTests.Navigation.cs:59; RecordCardLoaderTests.cs:80; RecordCardSpeedTests.cs:118; RecordCardFeatureTests.Stubs.cs:100; RecordCardLoaderTests.Fakes.cs:24; RecordCardSpeedTests.Fakes.cs:86), CardViewCameras (AttemptFeatureTests.PauseScreens.cs:35; AttemptActionsStubs.cs:65; RecordCardFeatureTests.Stubs.cs:135; RecordCardLoaderTests.Fakes.cs:35), CameraNumber (AttemptFeatureTests.PauseScreens.cs:36), LoginMeasures (RecordCardFeatureTests.Stubs.cs:151), Pos (AttemptFeatureTests.StopPose.cs:68; AttemptActionsStubs.cs:25; RecordCardSpeedTests.Fakes.cs:82; RecordCardFeatureTests.Stubs.cs:96), TogglePlay (RestartOwnerStub.cs:47), ResetStopPoseTrackers (RestartOwnerStub.cs:49), ResetStartGateHold (AttemptRestartTests.cs:132; RestartOwnerStub.cs:50), UpdateDuoLoginPanel (RecordCardFeatureTests.Stubs.cs:150; RecordCardStartTests.Fakes.cs:178), CalibrateSceneFromRitual (LoginFeatureTests.Helpers.cs:238), AbandonSceneSetup (HistoryFeatureTests.Helpers.cs:120; HistoryFeatureTests.Advisor.cs:38). Заблокированные строки: RecordCardFeature.cs:129,130; AttemptFeature.cs:98,99; Duo.cs:54; Media.cs:39; Play.cs:190; PlayGate.cs:52,54,58; Ritual.cs:41; SceneCheck.cs:26; SceneSetup.cs:87.

3. "groups 218" не подтвердилось: фактическое "groups 226". Число групп у сканера зависит только от набора переданных файлов (ключ группы это имя файла; файлы MainWindow сливаются в одну группу), от удаления строк не зависит. Расхождение не следствие моих правок.

## Пропущено

Нет: сборка без ошибок и предупреждений, все четыре тест-проекта зелёные с ожидаемыми числами. Не удалёнными остались 24 из 36 строк брифа: 13 по кавычковому правилу шага 2 (сканер показывает их неиспользуемыми, но правило брифа запрещает удалять при попадании имени в кавычки; судя по местам, это ложные срабатывания на тестовые заглушки) и 11 реально используемых из Regression и Shots. Их судьба требует решения ведущего.

## Итог ведущего: дочистка df2

Дата: 25.12.2026. Удаление выполнено утилитой ведущего cut_lines_df2.cjs, ручных правок не было.

Команда 1 (cut_lines_df2.cjs): последняя строка "deleted 10 lines in 7 files". Бриф ожидал "deleted 10 lines in 6 files": число строк совпало (10), расхождение только в числе файлов; FAIL не печатался, поэтому команды 2 и 3 выполнялись. Удалено в 7 файлах:
- tools/player_trial/Features/AttemptFeature.cs: 2;
- tools/player_trial/Features/RecordCardFeature.cs: 2;
- tools/player_trial/MainWindow.Duo.cs: 1;
- tools/player_trial/MainWindow.PlayGate.cs: 1;
- tools/player_trial/MainWindow.SceneCheck.cs: 1;
- tools/player_trial/MainWindow.SceneSetup.cs: 1;
- tools/player_trial/Regression/PreGameSceneSetupPointsRegression.cs: 2.

Команда 2 (сканер dead_fwd2.cjs по всем .cs в tools/player_trial): последняя строка "classes 270; unused forwarders 0". Строк с пометкой unused не напечатано.

Команда 3 (copy_check.sh df1 tdf2): build exit 0, test exit 0, отказов нет. Строки Passed!:
- Passed! - Failed: 0, Passed: 1075, Skipped: 2, Total: 1077 - DanceLab.Core.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 1963, Skipped: 0, Total: 1963 - DanceLab.View.Tests.dll (net48)

Совпало с ожиданием брифа: Core 1077 всего (2 пропуска), View 1963, Capture 93, Voice 23 всего (1 пропуск). Первая строка лога прогона "0", строк с предупреждениями или ошибками в логе нет.

## Итог ведущего

Перечень брифа составил сканер, который считал обращения внутри одного файла и не видел частей класса окна в папках Regression и Shots. Из 36 строк перечня 11 оказались в употреблении (исполнитель вернул их по ошибкам сборки), 13 были задержаны правилом поиска имени в кавычках (ложные срабатывания на заглушки тестов). После исправления сканера (части одного класса считаются вместе) оставшиеся десять строк сняты утилитой ведущего в задаче df2 (12 вызовов, около 0,19 миллиона токенов): сканер по всем файлам окна и фич даёт ноль неиспользуемых пересылок. Итого снято 22 строки. Урок: перечень для чистки считается по всем частям класса, решает сборка и тесты; правило внесено в общий бриф разборок.
