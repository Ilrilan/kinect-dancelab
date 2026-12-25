# Второй контур, партия 78a

Проверка по брифу crit-78a, копия c78a (056cfb9). Все 8 коммитов из брифа найдены в истории (3232f01, 4cc9bd6, 4e85049, 98334fd, 93cb8ec, 50923fb, ba7eeff, 327800f).

## Пункты

1: подтверждено — tools/player_trial/MainWindow.Solver.cs: метод SolveSceneSetup (61-171) подаёт preGameFlow.Emit(CommandKind.SceneSolved, ...) с исходом в TargetId на всех пяти ветках: 99 SolvedRetry, 148 SolvedPlace, 160 SolvedSaved, 166 SolvedSecondRound, 170 SolvedAccuracyLow; после каждой подачи немедленный return (100, 149, 161, 167; 170 конец метода), шаги не начинает и экранов не показывает; данные (RemoveRange 95, SaveScene 159) пишутся до подачи.

2: подтверждено — src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs:61-66: клетка CommandKind.SceneSolved на шаге Points, пять вариантов в порядке таблицы контракта (specs/player/trial-pregame-states.md:83-87): SceneSolvedRetry -> Retry/SceneSetup.Retry, SceneSolvedPlace -> Place/SceneSetup.Place, SceneSolvedSaved -> Done/SceneSetup.Done, SceneSolvedSecondRound -> Points/SceneSetup.RoundPause, SceneSolvedAccuracyLow -> AccuracyLow/SceneSetup.AccuracyLow; имена действий в Targets.PreGame.Scene.cs:58,66,70,74,78; условия читают TargetId: MainWindow.Flow.Scene.cs:137-141 сравнивают с SceneSetupFeature.Solved* (SceneSetupFeature.cs:64-68, значения Retry/Place/Saved/SecondRound/AccuracyLow).

3: подтверждено — copy_test.sh a1 core SceneSetup: Passed 12, Failed 0; a2 view SceneSetup: Passed 78, Failed 0.

4: подтверждено — tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs: Variants по одной строке на группу (32-69, 38 групп), PathBridges (74-82, 9 строк), LegacyBridges (87-91, 5 строк); прогоны: a3 core Snapshot Passed 2 Failed 0, a4 core Bridge Passed 11 Failed 0.

5: подтверждено — по git show 4cc9bd6 (4e85049 ядро не правил, только View): FlowMachineRowsFindTests: сняты буквы 797, 69 (варианты) и 86/86 (States/Table), заменены сверкой со снимком (PlayerFlowTableSnapshotTests) и правилом Table.Count == States.Count; PlayerFlowPreGameBridgeTests: сняты перечень мостов и числа 9 и PathBridges.Length+9, заменены снимком PathBridges/LegacyBridges и LegacyBridges.Count; PreGameStepRowsTests: рукописный набор экранов заменён правилом PreGameSteps.HasDeclaredStepRows, playStates 14 заменён PlaySteps.All.Count (число 14 у stepless осталось с комментарием раскладки). Back: старый тест со списком имён (OldBackActionNames_GoneFromTable, имена CameraRowBack и прочие) снят в 4cc9bd6; сейчас FlowTests.Back.cs:46-99 проверяет Back по переключателю GoBack() шапки (BackTargets 13-37, транскрипция переключателя) и равенством условных выходов с Back-строками снимка (78-89, PlayerFlowTableSnapshot.LegacyRows).

6: подтверждено, с оговоркой о прогоне — GuardNames.cs:19-34 собирает имена отражением по открытым строковым константам PlayGuards и PreGameGuards (22-28); AddStepRow зовёт DeclareStepRows (src/DanceLab.Core/Flow/PlayerFlow.PreGameSteps.cs:109), HasDeclaredStepRows читает DeclaredScreens, копии ExpandStepRows признак не ставят (PlayerFlow.PreGameSteps.cs:139-166). Прогон из брифа «a5 core GuardNames» пустой: фильтр GuardNames не входит ни в одно FullyQualifiedName теста (вывод скрипта: build exit 0, test exit 0, строки Passed! нет, 0 тестов); проверил содержательно другими фильтрами: «Guards» Passed 3 Failed 0 (включая Guards_NamedByStageB, зовёт GuardNames.All(), PlayTableTests.Guards.cs:31), «StageB» Passed 2 Failed 0 (включая StageB_RealTable_VariantAndGuardCounts, зовёт GuardNames.All(), FlowMachineRowsFindTests.cs:177).

7: подтверждено — тест разбит на основной файл с помощниками (FlowPreGameActionsTests.cs: RegisterAll 20-30, AssertRegistered 46-52) и пять семейных частей Login/Misc/Profiles/Record/Scene; у каждой семьи факт Register<Семья>_RegistersFamilyActions сравнивает зарегистрированные цели с перечнем семьи из констант Targets (Scene.cs:15-21, Record.cs:19-25), имена фактов без чисел; прогон a6 view FlowPreGameActions: Passed 10, Failed 0.

8: подтверждено — факт VoiceYes_OnLoginProfileMatch_RowLegacyHeadYes_EntersAsCurrentProfile возвращён (tests/DanceLab.View.Tests/MainWindowFlowWiringTests.VoiceYes.cs:39-76: Confirm с источником Voice на экране Login через строку (Login, Confirm, LegacyHeadYes) зовёт LoginAccepted и вход текущим профилем); прогон a7 view Voice: Passed 42, Failed 0.

9: подтверждено — tools/player_trial/Features/TutorialFeature.cs: таймер точки подаёт Elapsed (329); строка журнала «обучение пройдено» пишется до события: 340 journal?.Reason("обучение пройдено"), 341 flow.Emit(CommandKind.StopPoseFired); жест шага: StepDone() подаёт только TutorialStepDone (372-375); в трёх местах фича шаг не меняет сама (только Emit), NextPlannedTutorialStep (350-365) читает план, не пишет.

10: подтверждено — src/DanceLab.Core/Flow/PlayerFlow.PreGame.Misc.cs: общий tutorialSkip (три варианта в порядке: SceneCheckNoScreen -> SceneCheck.NoScreen, SceneCheckWanted -> SceneCheck.Point1, безусловный -> Menu; действие одно Targets.TutorialFinish) приложен ко всем семи шагам Point, Nod, SideArm, Foot, Hold, Shake, Stop; варианта TutorialDue нет: имя осталось только в комментариях (PreGameGuards.Misc.cs:5-6, PlayerFlow.PreGame.Misc.cs:46), константы и строки с ним нет; тела условий MainWindow.Flow.Misc.cs:140-141 (session != null && scene.Screen == null / != null) равны условиям SceneCheckFeature.OpenSceneCheckAfterLogin (SceneCheckFeature.cs:362-380) без требования меню; зарегистрированы один раз (MainWindow.Flow.Misc.cs:113-114, других регистраций grep не нашёл); прогон a8 core TutorialStepRows: Passed 4, Failed 0.

11: подтверждено — «Настройки» меню -> Settings.Hold (PlayerFlow.PreGame.Misc.cs:37-38); «Ракурс ›» карточки: два варианта (CameraSecondRowOpen -> Camera.Second, безусловный -> Camera.Main, PlayerFlow.PreGame.Record.cs:67-70); «Отмена» Views: два варианта с действием ShowCamera (PlayerFlow.Screens.cs:43-47), «Назад» Views -> Camera.Main (PlayerFlow.Screens.cs:48-50); CameraSecondRowOpen зарегистрирован рядом с читателем шага Camera и читает тот же признак preGame.SecondRowOpen (MainWindow.Flow.Record.cs:96-99, читатель строкой выше).

12: подтверждено — tools/player_trial/Flow/FlowCoordinator.cs, Transition: сверка исхода 163-166 сравнивает ступень и экран всегда, шаг только когда его назвали и строка (step.To.Step.Length > 0), и окно (windowState.Step.Length > 0); догон шага пишется только при непустом прежнем шаге автомата (109-118, условие before.Step.Length > 0); на ступени Play линза пустой шаг не даёт: MainWindow.Input.cs, ReadFlowState (473-483), при пустом attemptFlow.Step подставляет Paused/Playing по носителю, поэтому сравнение шагов на Play строгое; прогон a9 view FlowCoordinator: Passed 82, Failed 0; FlowCoordinatorSteplessTargetTests содержит 6 фактов (65, 87, 108, 129, 152, 177).

13: подтверждено — tests/DanceLab.Core.Tests/PlayerFlowSteppedTargetsTests.cs: факт NonBridgeEdges_NamedTargetStep_IsDeclared проходит всю таблицу (циклы по Table, проверка PreGameSteps.HasDeclaredStepRows и Has для каждого не-мостового варианта с названным шагом цели); прогон a10 core SteppedTargets: Passed 2, Failed 0.

14: подтверждено — copy_check.sh c78a t78a: build exit 0, строк с error или warning нет; Core Passed 1038 + Skipped 2 = 1040, View 1511, Capture 93, Voice Passed 22 + Skipped 1 = 23, Failed 0 во всех четырёх.

## Числа независимого прогона

- Core: Passed 1038, Skipped 2, Total 1040, Failed 0
- View: Passed 1511, Total 1511, Failed 0
- Capture: Passed 93, Total 93, Failed 0
- Voice: Passed 22, Skipped 1, Total 23, Failed 0
- Сборка: build exit 0, предупреждений нет

## Сторонние находки

- Стоит поправить команду в следующих брифах.
- Других сторонних находок нет.

## Секции

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14.

Неверно или неточно: только команда прогона в пункте 6 (см. сторонние находки); по существу кода неверного нет.

Пропущено: нет.
