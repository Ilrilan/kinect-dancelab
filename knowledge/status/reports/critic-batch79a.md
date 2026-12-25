# Второй контур, партия 79a

Проверка по брифу .pm/briefs/crit-79a.md, копия c79a, HEAD 17aa083. Только чтение, доказательства: файл и строка либо независимый прогон.

## Семейство 1: быстрая проверка (b83d697)

- a: подтверждено: все 14 строк таблицы (контракт 110-124) в коде: NoScreen Confirm/Cancel/Press Requested (PlayerFlow.PreGame.Scene.cs:64-66), Point1/Point2 (68,70), Point3 два варианта с SceneCheckPassed (73-74), Failed Confirm/Cancel/Press (76-78), Done Elapsed (80), строка экрана Press SceneCheck.Skipped (54), Back (PlayerFlow.Screens.cs:58). Обратно: лишних строк на SceneCheck нет; Confirm и Cancel на Point1-3 и Done отсутствуют, как требует контракт 126.
- b: подтверждено: SceneCheckPassed (PreGameGuards.Scene.cs:49) стоит в строке Point3 (PlayerFlow.PreGame.Scene.cs:73).
- c: подтверждено: SceneSetup.Requested (MainWindow.Flow.Scene.cs:193), SceneCheck.Skipped (181), SceneCheck.PointTaken (182), SceneCheck.Passed (183), SceneCheck.Failed (184), HeaderBack (MainWindow.Input.cs:523); читатель шага stepReaders.Register(SceneCheck) MainWindow.Flow.Scene.cs:106.
- d: подтверждено: клеток Legacy в файлах семейства (PlayerFlow.PreGame.Scene.cs, PreGameGuards.Scene.cs) нет; снятые LegacyHeadYes/LegacyHeadNo только в комментариях (Scene.cs:21,52).
- e: подтверждено: PlayerFlowPreGameSceneCheckStepRowsTests: 7 Fact, 0 Theory; PlayerFlowPreGameSceneRowsTests: 6 Fact. Зелёные в прогоне (пункт 7).

## Семейство 2: карточка профиля (612d5d8)

- a: подтверждено: Profile.Plain Select два варианта TutorialDue/иначе (PlayerFlow.PreGame.Profiles.cs:118-121 = контракт 205-206), Profile.DuoSlot Select на Login.Duo (122-124 = контракт 207), Cancel/Back строки экрана Profile (PlayerFlow.Screens.cs:71-73 = контракт 208-209, ProfileBack/HeaderBack). Цель «Profiles (шаг по данным читателя)» в коде без шага: правило 3 механизма (контракт 18).
- b: подтверждено: TutorialDue (PreGameGuards.Profiles.cs:63) в строках выбора (Profiles.cs:120).
- c: подтверждено: Profile.Select:<id> (MainWindow.Flow.Profiles.cs:101), читатели шагов Profiles и Profile (50,52); ProfileBack/ShowProfileEdit/HeaderBack зарегистрированы в MainWindow.Input.cs (523,532,533), как предписано контрактом (требования п.5).
- d: подтверждено: клеток Legacy в файлах семейства нет.
- e: подтверждено: PlayerFlowPreGameProfileCardStepRowsTests: 3 Fact. Зелёные в прогоне.

## Семейство 3: редактор профиля (59c9f3b)

- a: подтверждено со сноской: все 16 строк редактора контракта (210-224) в коде: New Save два варианта и три выхода EditCancel (PlayerFlow.PreGame.Profiles.cs:136-142), DuoNew (143-148), NewFromList (149-155), Edit (156-161); клетки «все шаги» на строке экрана ProfileEdit: Profile.Open (47), Ritual.RemeasureMeasures на Login.Remeasure (54), Profile.Colours (55); ProfileColours Press Profile.Colour:<n> (59) и Cancel/Back (Screens.cs:76-78 = контракт 222). Сноска: в тех же файлах стоят клетки прежнего контракта архитектуры (T111f5d2a2 и z1, specs/player/trial-architecture.md:340,347): ProfileOpen на двадцати экранах (28-75), кнопки карточки Delete/Edit/History/NextUp/Measures на строке Profile (41-45), строки ProfileDelete (60-63); в таблице этого контракта их нет, они старше партии и задачей семейства не трогались.
- b: подтверждено: TutorialDue (PreGameGuards.Profiles.cs:63) в строках 138,151; ProfilesReturn<Экран>: 15 констант (PreGameGuards.Profiles.cs:15-57) связываются со строкой Plain через ProfilesReturn(screen) (PlayerFlow.PreGame.Profiles.cs:174, отображение 72-89), цикл предписан контрактом (требования п.7, условия 321); прямого вхождения каждого из 15 имён в файл строк нет по построению.
- c: подтверждено: Profile.Save (MainWindow.Flow.Profiles.cs:100), Profile.EditCancel (113), Profile.Colours (109), Profile.Colour:<n> (112), Profile.Open (98), Ritual.RemeasureMeasures (MainWindow.Flow.Login.cs:153), читатель ProfileEdit (61).
- d: подтверждено: клеток Legacy в файлах семейства нет (мосты LegacyCloseProfiles и LegacyCancelEditor сняты; их регистрации-наследники MainWindow.Input.cs:515-516 вне файлов строк семейства).
- e: подтверждено: PlayerFlowPreGameProfileEditorStepRowsTests: 5 Fact; PlayerFlowPreGameProfilesStepRowsTests: 6 Fact; PlayerFlowPreGameProfilesRowsTests: 6 Fact. Зелёные в прогоне.

## Семейство 4: решатель полной настройки (3232f01)

- a: подтверждено: все 21 строка таблицы (контракт 78-98) в коде: Diagonal Confirm/Press Next/полоса ступеней (PlayerFlow.PreGame.Scene.cs:87-90), Ready (91-93), Place Elapsed (94-95), пять вариантов SceneSolved на Points (98-103), Elapsed с SceneSetupPauseOver на Place второго круга (97), Retry (104-106), AccuracyLow четыре строки (107-111), Done три строки (112-115), Back (Screens.cs:101-102). Обратно: на строках SceneSetup лишних клеток нет; клетки тех же файлов других семейств (Menu 43-46, строки SceneParams 123-135, вход SceneParams.Open 165-174) относятся к T111f4c, не к этой партии.
- b: подтверждено: все девять констант PreGameGuards.Scene.cs названы строками: AccuracyLowNodAllowed (108), SceneSetupPauseOver (97), SceneSolvedRetry/Place/Saved/SecondRound/AccuracyLow (99-103), SceneCheckPassed (73), SceneParamsNoScene (171 = контракт 143,319).
- c: подтверждено: SceneSetup.Next (MainWindow.Flow.Scene.cs:200), SceneSetup.Points (201; тело ветвит по From.Step Ready/Place/Retry), SceneSetup.Restart (216), SceneSetup.Keep (217), SceneSetup.Finish (218), SceneSetup.SecondRound (219), SceneSetup.Retry (220), SceneSetup.Place (221), SceneSetup.Done (222), SceneSetup.RoundPause (223), SceneSetup.AccuracyLow (224), SceneSetup.DiagonalStep:<ступень> (225), SceneSetup.Requested (193); читатель SceneSetup (137). Имя SceneSetup.Ready регистрации не требует: в строках это только ключ Press-клетки (PlayerFlow.PreGame.Scene.cs:93), действие клетки SceneSetup.Points.
- d: подтверждено: клеток Legacy в файлах семейства нет.
- e: подтверждено: PlayerFlowPreGameSceneSetupStepRowsTests: 7 Fact; PlayerFlowPreGameSceneSetupEventRowsTests: 2 Fact; PlayerFlowPreGameSceneSetupSolvedRowsTests: 3 Fact. Зелёные в прогоне.

## Семейство 5: вход соло (2e54a9c, 6544788, f0b3d53; контракт 4b52ca0, 26b50f8)

- a: подтверждено со сноской: строки соло контракта (262-286) в коде: RitualRestart на Counting и трёх TimedOut (PlayerFlow.PreGame.Login.cs:76,116,122,127), на Question (78), на Remeasure (139); RitualDone и RitualTimedOut шесть результатов на Counting и NoSensor (33-41,76,83); на Question (78); псевдоцель «Вход» четырьмя вариантами на Counting, Question, Done.Known (42,76,78,91; AfterLogin 152-161: Tutorial.Point, SceneCheck.NoScreen, SceneCheck.Point1, Menu); ThisIsMe на Done.Known, Done.Suggest, TimedOut.Known, TimedOut.Suggest (88-90,95-98,113-115,117-120); PickProfile на NoSensor (84), Done.Suggest (97,99), Done.None (106,108), TimedOut.Suggest (119,121), TimedOut.None (124-126); NewProfile на Done.Suggest (100) и Done.None (105,107); Remeasure: RemeasureDone (138), PickProfile на Profiles.Remeasure (141), Profile.Close на Profile.Plain (142). Сноска: клетки вдвоём строки экрана (58-66) стоят в прежней мостовой форме и переводятся задачей T111f4j (комментарий 54-56; контракт 299); строки 260-261, 269, 281, 287-295 ещё не разложены по шагам; вне этой партии.
- b: подтверждено: все восемь констант PreGameGuards.Login.cs названы строками: RitualRestart (45,49,139), RitualRemeasured (138), RitualDoneKnown/Suggest/None (35-37), RitualTimedOutKnown/Suggest/None (38-40,140).
- c: подтверждено: Login.ThisIsMe (MainWindow.Flow.Login.cs:151), Login.NewProfile (152), Ritual.RemeasureMeasures (153), Login.PickProfile (163), Login.RitualRestart (164), Login.RitualResult (165), Login.Enter (166), Login.RemeasureDone (167); читатель Login (71).
- d: подтверждено: PreGameGuards.RitualGreet отсутствует: grep RitualGreet по src, tools, tests даёт только RitualOutcomes.cs:25 (значение исхода для TargetId, названное контрактом 299) и комментарий PlayerFlow.PreGame.Login.cs:87; в окне вхождений нет. Login.RitualRestart стоит на TimedOut.Known/Suggest/None, Question, Remeasure (116,122,127,78,139) плюс Counting по строке 262 (76). Login.RitualResult стоит на Counting и NoSensor (76,83) и на Remeasure только с исходом RitualTimedOutNone (140).
- e: подтверждено: PlayerFlowPreGameLoginRowsTests: 5 Fact; PlayerFlowPreGameLoginStepRowsTests: 10 Fact. Зелёные в прогоне.

## Пункт 6: снимок таблицы

- подтверждено: снимок это рукописный статический файл tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs (Variants 30-70, PathBridges 72-79, LegacyBridges 81-84); тест PlayerFlowTableSnapshotTests считает варианты прямо по собранной таблице и сверяет в обе стороны (ActualGroups 20-45, Variants_MatchTable_ByGroupsAndSum 55+), мосты по перечню (BridgeCells_MatchSnapshotLists_BothWays 85+), строки Legacy множествами в обе стороны (93-135, SetEquals 135).
- подтверждено: в снимке нет Legacy там, где мост снят контрактом: единственная строка перечня Login «Confirm:LegacyHeadYes; Cancel:LegacyHeadNo» (PlayerFlowTableSnapshot.cs:83); SceneCheck, SceneParams, Tutorial, Camera, Profiles и редактор в перечне отсутствуют.
- остались Legacy: экран Login: Confirm:LegacyHeadYes, Cancel:LegacyHeadNo (снимок 83; код PlayerFlow.Screens.cs:23-24; контракт 299 держит их до задач входа вдвоём T111f4j и итоговой k).

## Независимый прогон (пункт 7)
- подтверждено: bash /c/work/dancelab/.pm/copy_check.sh c79a t79a: сборка exit 0, 0 Warning(s), 0 ошибок; тесты (журнал .pm/out/t79a_test.out): Core Passed! Failed 0, Passed 1075, Skipped 2, Total 1077; Capture Passed! 93; Voice Passed! 22, Skipped 1, Total 23; View Passed! 1963. Ожидания брифа совпали полностью.

## Расхождения строк кода и контракта

1. PlayerFlow.PreGame.Login.cs:57-66: клетки вдвоём строки экрана входа (Duo.Play, Duo.Solo:<место>, Duo.SlotAccept/SlotProfile/SlotNewProfile, Duo.Join, Duo.Confirm, Duo.Decline, Players.Count:<n>) целятся в экран входа без шага, а строки контракта 260-261, 269, 281, 287-295 называют шаги Login.Duo, Login.Counting и псевдоцели задачей j. Ожидаемое промежуточное состояние: комментарий 54-56 и контракт 299 («их переводит задача входа вдвоём»); вне партии 79a.
2. PlayerFlow.PreGame.Profiles.cs:28-75 и 41-45, 60-63: клетки ProfileOpen на двадцати экранах, кнопки карточки (Delete, Edit, History, NextUp, Measures) и строки ProfileDelete не имеют строк в таблице «Профили и редактор» этого контракта; это строки прежнего контракта архитектуры (trial-architecture.md:340, T111f5d2a2 и z1:347), партией не трогались.
3. Замечание о чтении: цель без шага в коде (например, PickProfile на Profiles, 84,97,99,106,108,119,121,125-126; NewFromList строки списка, 93,99,105,111) против шага в клетке контракта (Profiles.FromLogin, ProfileEdit.NewFromList) разрешено правилом 3 механизма (контракт 18): шаг определяет окно по данным читателя; расхождением не считаю.

## Имена Legacy

Остались в таблице: Login: Confirm:LegacyHeadYes, Cancel:LegacyHeadNo (PlayerFlow.Screens.cs:23-24; снимок PlayerFlowTableSnapshot.cs:83; объяснены контрактом 299 как держатели до задач T111f4j и k). В файлах строк и условий всех шести семейств клеток Legacy нет.

## Итоги по статусам

- Подтверждено: 1a,1b,1c,1d,1e, 2a,2b,2c,2d,2e, 3a,3b,3c,3d,3e, 4a,4b,4c,4d,4e, 5a,5b,5c,5d,5e, 6, 7: 28 пунктов.
- Неверно или неточно: нет.
- Пропущено: нет (прогон сделан при 23 вызовах, точка остановки 60 не достигнута).
