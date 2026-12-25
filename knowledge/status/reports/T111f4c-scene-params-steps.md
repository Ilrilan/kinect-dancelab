# T111f4c (полоса параметров сцены): шаги и строки экрана SceneParams

Статус: код написан, остановка по бюджету (точка остановки после кода). Сборка и тесты не запускались, тесты не переведены.

## Код готов

Сборка не прогонялась: остановка по указанию ведущего на 52-м вызове. Список упавших тестов не известен; предсказуемые отказы (тесты ещё на старых строках):

- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs: перечень 20 клеток и числа (SceneParams 8, всего 20) на старых строках экрана SceneParams; не переведён.
- tests/DanceLab.View.Tests/PreGameStepRowsCoverageTests.cs: все три теста регистрируют свой читатель SceneParams поверх читателя окна, а реестр бросает InvalidOperationException на повторной регистрации; не переведён.
- tests/DanceLab.View.Tests/GestureTargetsTree.Scene.cs: SceneVariants без состояний SceneParams не падает, но факт из брифа (три состояния) не добавлен.

Сделано (код и снимок):

- src/DanceLab.Core/Flow/PreGameGuards.Scene.cs: константы SceneParamsNoScene и SceneParamsHeightBand, значения равны именам.
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs: клетки Press строки экрана SceneParams сняты; строки шагов NoScene (Confirm и Press SceneSetup.Requested на SceneSetup.Diagonal, действие SceneSetupRequested), Diagonal (Height, DiagonalStepPrefix, Save; цели в свои шаги), Height (DiagonalMode на Diagonal, HeightDown/HeightUp/HeightBySensor/Save на Height); помощники SceneParamsStep и SceneParamsEntry; клетка входа Menu SceneParams.Open стала двухвариантной (SceneParamsNoScene на NoScene, без условия на Diagonal), обновлены шапка и резюме класса.
- src/DanceLab.Core/Flow/PlayerFlow.Screens.cs: мост Confirm LegacyHeadYes у SceneParams снят; Cancel и Back остались в строке экрана (копируются сборщиком в шаги).
- tools/player_trial/PreGameChrome.SceneParams.cs: два свойства HasScene (SceneKnown) и HeightBandOpen (sceneParamsHeightBand) с комментариями; больше в виде ничего.
- tools/player_trial/MainWindow.Flow.Scene.cs: в SubscribeSceneParamsFlow читатель шага (NoScene/Diagonal/Height по формуле брифа) и два условия лямбдами на данных вида; регистрации действий не тронуты, ISceneFlowNode не расширялся.
- tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs: Menu 7/0 на 8/1, SceneParams 48/0 на 22/0 (расчёт: строка экрана 3, шаги 5+6+8), строка LegacyBridges «Confirm:LegacyHeadYes» для SceneParams снята.
- tests/DanceLab.Core.Tests/FlowTests.Columns.cs: столбец SceneParams Confirm,Cancel,Back на Cancel,Back.

Замечание по факту кода: строка ProfileOpen на экране SceneParams (PlayerFlow.PreGame.Profiles.cs:65) ведёт на экран Profiles, а не на SceneParams, поэтому шага не требует и не правилась (в фактах строка выглядела целью SceneParams). Голос (MainWindow.VoiceAnswers.cs:27-28) уже ждёт шаг NoScene у SceneParams, читатель из брифа с ним согласован.

## Прогон

- Сборка: не запускалась (остановка по бюджету).
- Быстрые прогоны sp1/sp2/sp3: не запускались.
- Полная copy_check: не запускалась.
- Числа снимка: старые Menu 7/0, SceneParams 48/0; новые (расчёт, не проверены прогоном) Menu 8/1, SceneParams 22/0.

## Пропущено

- Тесты ядра: PlayerFlowPreGameSceneRowsTests.cs не переведён на новые строки; новый файл PlayerFlowPreGameSceneParamsStepRowsTests.cs (построчно таблица, клетка входа в порядке, нет SceneSetup.Requested на Diagonal и Height) не создан.
- Тесты вида: GestureTargetsTree.Scene.cs три состояния SceneParams (NoScene, Diagonal, Height) не добавлены; новый SceneParamsStepRowsCoverageTests.cs (Check на трёх шагах, факты читателя и регистрации условий) не создан; PreGameStepRowsCoverageTests.cs не переведён (падение предсказуемо: повторная регистрация читателя).
- Сборка, быстрые прогоны и полная проверка не выполнены: билд не подтверждён, все числа прогонов «не подтверждены».

## Шаг второй (исполнитель 2, 2026-12-25)

Статус: запущена сборка решения и быстрый прогон ядра (sb0, фильтр PlayerFlowPreGameScene). Дальше по плану: правка тестов ядра, быстрые прогоны sb1-sb3, точка остановки по бюджету.

### Код собран

Сборка решения без ошибок (скрипт дошёл до тестов). Журнал `.pm/out/sb0_one.out` в копии не появился (путь из брифа не подтвердил), факты взяты из вывода прогона.

sb0 (ядро, фильтр PlayerFlowPreGameScene): Failed 3, Passed 15, Total 18. Упавшие тесты, фактический список:

- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs: SceneRows_HasCellOnExpectedScreen_ForEveryTarget (перечень на старых строках SceneParams), SceneRows_CellCounts_PerScreen (числа Menu/SceneParams).
- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupStepRowsTests.cs: SceneSetupRequestedCells_LeadToDiagonalStep (не из отчёта первого исполнителя; видимо, клетка SceneSetup.Requested на экране SceneParams ушла на шаг NoScene).

Тест SceneRows_UniqueTargets_CountedByNames (18 имён) и Table_MergesSceneRows_WithoutDuplicateKeys прошли без правки. Дальше: правка этих тестов, новый файл шаговых строк, прогоны sb1-sb3.

### Правки по дополнению ведущего (контура кода)

- src/DanceLab.Core/Flow/PreGameGuards.Scene.cs: константа SceneParamsHeightBand удалена (не названа ни одной строкой таблицы).
- tools/player_trial/MainWindow.Flow.Scene.cs: регистрация SceneParamsHeightBand снята, комментарий над registering поправлен («условие входа», без полосы высоты). Свойство вида HeightBandOpen осталось, его читает читатель шага.
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs: шапка, неверная фраза «клетки входа (Menu, общий Profile.Open) двухвариантные» заменена на «клетка входа Menu (SceneParams.Open) двухвариантная».
- Остаток: комментарий в tools/player_trial/PreGameChrome.SceneParams.cs (около строки 191) ещё упоминает PreGameGuards.SceneParamsHeightBand; вид вне двух свойств править запрещено брифом, не правил.

### Тесты ядра (сделано)

- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs: перечень переведён на шаги (9 клеток «Параметров сцены» на NoScene, Diagonal, Height), клетка входа Menu выведена из перечня (двухвариантная, проверяется новым файлом), счётчики: Menu 3, SceneCheck 2, строки экранов SceneParams и SceneSetup отсутствуют, NoScene 2, Diagonal 3, Height 5, длина перечня 20; комментарий «18 имён» уточнён (SceneParams.Save на двух шагах).
- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupStepRowsTests.cs: тест SceneSetupRequestedCells_LeadToDiagonalStep переведён: вместо экрана SceneParams клетка проверяется на шаге NoScene.
- Новый tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneParamsStepRowsTests.cs (130 строк, 6 тестов): пункты 1-6 брифа (NoScene, Diagonal, Height, нет Confirm и Requested на Diagonal и Height, вход двухвариантный по порядку, Cancel и Back строки экрана на Menu с ShowMenu и HeaderBack, Confirm в строке экрана нет).
- Сверка правок первого исполнителя по факту: FlowTests.Columns.cs — столбец SceneParams Cancel,Back (подтверждено чтением); PlayerFlowTableSnapshot.cs — Menu 8/1, SceneParams 22/0 (подтверждено прогоном sb3, отказов 0).

### Прогон (шаг второй)

- sb0 (сборка решения и ядро, фильтр PlayerFlowPreGameScene): Failed 3, Passed 15, Total 18, до правок тестов; ошибок и предупреждений сборки нет.
- sb1 (ядро, PlayerFlowPreGameScene): Failed 0, Passed 24, Total 24.
- sb2 (ядро, Bridge): Failed 0, Passed 11, Total 11.
- sb3 (ядро, Snapshot): Failed 0, Passed 2, Total 2.
- Журнал .pm/out/sb0_one.out внутри копии не создался (путь из брифа не подтвердил), факты сняты из вывода скрипта.

### Пропущено (шаг второй, для следующего исполнителя)

- Тесты окна не тронуты: остановка по бюджету брифа после тестов ядра (35 вызовов, порог 28). Остались: tests/DanceLab.View.Tests/PreGameStepRowsCoverageTests.cs (снять регистрацию своего читателя шага, шаг из данных окна), tests/DanceLab.View.Tests/GestureTargetsTree.Scene.cs (три состояния NoScene, Diagonal, Height), новый tests/DanceLab.View.Tests/SceneParamsStepRowsCoverageTests.cs (до 120 строк, образец FlowCameraStepsTests.cs и FlowRecordStartStepsTests.cs), прочие упавшие по поиску SceneParamsSave, SceneParamsHeight, LegacyHeadYes.
- Прогон sb4 (view SceneParams) и полная copy_check s3 T111f4cparams не запускались; числа Core, View, Capture, Voice не сняты.

## Шаг третий (исполнитель 3, 2026-12-25)

Статус: правки сделаны, быстрый прогон запущен. План: правки тестов окна, быстрый прогон view SceneParams, полная проверка.

### Сделано (шаг третий)

- tools/player_trial/PreGameChrome.SceneParams.cs: комментарий HeightBandOpen переведён («данные читателя шага "Параметров сцены" (Height против Diagonal)»), упоминание PreGameGuards.SceneParamsHeightBand снято. Больше в виде ничего.
- tests/DanceLab.View.Tests/PreGameStepRowsCoverageTests.cs: своя регистрация читателя снята во всех трёх тестах; (1) Check на «Diagonal» через данные окна (SetScene), (2) бывший факт «чужой шаг» заменён на «повторная регистрация читателя — InvalidOperationException» (чужой шаг через данные окна недостижим: читатель даёт только шаги экрана), (3) вид без строки на «Старт» без изменений, без регистрации.
- tests/DanceLab.View.Tests/GestureTargetsTree.Scene.cs: три состояния SceneParams добавлены (NoScene: профили и показ без сцены; Diagonal: со сценой; Height: со сценой плюс interact OpenHeightBand, как у «полосы высоты» каталога zD); помощник SceneParamsInto; usings дополнены CatalogData.
- Новый tests/DanceLab.View.Tests/SceneParamsStepRowsCoverageTests.cs (3 теста): читатель даёт NoScene/Diagonal/Height по данным окна; условие SceneParamsNoScene зарегистрировано в guards окна; Check (Cancel, Back) проходит на трёх шагах.

### Прогон (шаг третий)

- sc4 (view, фильтр SceneParams): Failed 0, Passed 25, Total 25; ошибок и предупреждений сборки нет.
- Полная copy_check s3 T111f4cparams: отказов 0 во всех четырёх сборках тестов; ошибок и предупреждений сборки нет. Числа: Core 1044 passed, 2 skipped (1046 всего; база 1040 плюс 6 фактов ядра, совпало), View 1514 (база 1511 плюс 3 новых теста, совпало), Capture 93, Voice 22 passed, 1 skipped (23 всего). Другие тесты окна с SceneParamsSave, SceneParamsHeight, LegacyHeadYes в правке не понадобились: их факты (регистрации действий, собственные автоматы координатора) задачей не задеты, прогон это подтвердил.

### Не подтвердил / отклонения (шаг третий)

- Факт «читатель даёт шаг, которого у экрана нет» из старого PreGameStepRowsCoverageTests переведён быть не может: через данные окна читатель даёт только шаги экрана; вместо него факт «повторная регистрация — InvalidOperationException» (формулировка брифа «повторная регистрация бросает исключение»).
- Факт «оба условия зарегистрированы» из брифа тестов сокращён до одного: константа SceneParamsHeightBand удалена вторым исполнителем, проверять нечего; зарегистрирована только SceneParamsNoScene (бриф шага третьего это и предписывал).

### Пропущено (шаг третий)

- Ничего: точка остановки (25 вызовов) не достигнута, полная проверка запущена и зелёная.
