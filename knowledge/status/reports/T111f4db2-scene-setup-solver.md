# T111f4d (часть b2): настройка сцены, решатель подаёт событие

Статус: начата 2026-12-25. Читаю спеку и файлы.

## Ход работы

- Спека прочитана: таблица «Настройка сцены» (5 строк SceneSolved), разделы «Условия» и «Действия», отчёт b1 (раздел «Подтверждено»).
- Файлы прочитаны: PreGameGuards.Scene.cs, Targets.PreGame.Scene.cs, PlayerFlow.PreGame.Scene.cs, SceneSetupFeature.cs, MainWindow.Solver.cs, MainWindow.Flow.Scene.cs, SceneSetup/ISceneSetupHost.cs, FlowPreGameActionsStubNode.Scene.cs.
- Число клеток шага Points до правок: 2 клетки (Confirm? нет: 1 клетка Elapsed с условием SceneSetupPauseOver, 1 вариант). Вариантов на строке шага Points: 1.
- Замечание по брифу: поле окна sceneSetupLastDeviationM бриф велит положить рядом с sceneSetupLastMeanM (MainWindow.cs:697), но MainWindow.cs в запретах. Решение: поле объявлю в разрешённом MainWindow.Solver.cs (тот же partial-класс, пишет его решатель), член ISceneSetupHost добавлю в SceneSetup/ISceneSetupHost.cs (файл семьи, не в запретах), явную реализацию рядом с остальными в MainWindow.SceneSetup.cs (тоже файл семьи, не в запретах).

## Код готов

(2026-12-25, после сборки и двух быстрых прогонов)

Правки внесены:
- `src/DanceLab.Core/Flow/PreGameGuards.Scene.cs`: пять констант SceneSolvedRetry/Place/Saved/SecondRound/AccuracyLow.
- `src/DanceLab.Core/Flow/Targets.PreGame.Scene.cs`: четыре действия SceneSetup.Place/Done/RoundPause/AccuracyLow (SceneSetup.Retry был).
- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs`: на шаге Points клетка SceneSolved с пятью вариантами в порядке таблицы; счётчики в комментарии (21 вариант строк шагов, 22 именованные цели).
- `tools/player_trial/SceneSetup/ISceneSetupHost.cs`: члены SceneSetupLastDeviationM (только чтение), SceneSetupHintRetry, SceneSetupPauseSec.
- `tools/player_trial/MainWindow.SceneSetup.cs`: три явные реализации новых членов ISceneSetupHost.
- `tools/player_trial/MainWindow.Solver.cs`: поле sceneSetupLastDeviationM (рядом по смыслу с sceneSetupLastMeanM); SolveSceneSetup считает, пишет данные и подаёт preGameFlow.Emit(SceneSolved, исход) в пяти ветках; шаг и тексты шага больше не пишет; журнал и SayDebug не менялись.
- `tools/player_trial/Features/SceneSetupFeature.cs`: константы SolvedRetry/Place/Saved/SecondRound/AccuracyLow; свойства sceneSetupLastDeviationM, SceneSetupHintRetry, SceneSetupPauseSec через host; пять методов BeginSceneSetupRetry, BeginNextSceneSetupPlace, ShowSceneSetupSolved, StartRoundPause, BeginSceneSetupAccuracyLow с прежними текстами.
- `tools/player_trial/MainWindow.Flow.Scene.cs`: пять членов ISceneFlowNode, пять условий (TargetId равно имени исхода), пять действий, явные реализации.
- `tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Scene.cs`: пять членов заглушки.
- `tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs`: RecordingHost получил три новых члена поверхности (компиляция; см. «Не подтвердил» про 7a).
- `tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs`: вариантов 792 → 797, ключей с несколькими вариантами 68 → 69, в guardNames добавлены пять имён, комментарии обновлены.
- `tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupStepRowsTests.cs`: факт 6, у Points 4 ключа вместо 3 (Back, Profile.Open, Elapsed, SceneSolved).
- Новый `tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupSolvedRowsTests.cs`: 3 факта (пять вариантов в порядке таблицы; клетка только на Points; условия в PlayerFlow.Guards).
- Новый `tests/DanceLab.View.Tests/FlowSceneSetupSolverTests.cs`: 3 факта (пять исходов ведут на шаг-цель, у SecondRound пауза 7+4, «окно осталось» нет; неизвестный исход оставляет Points; пять условий истинны только для своего исхода).

Быстрые прогоны (пункт 8 брифа):
- `copy_test.sh s1b2 b2a core SceneSetupStep`: сборка 0 ошибок, 0 предупреждений; Passed! 0 отказов, 7 прошло.
- `copy_test.sh s1b2 b2b view SceneSetupFeature`: сборка 0 ошибок, 0 предупреждений; Passed! 0 отказов, 25 прошло.

Упавшие тесты: нет (в обоих быстрых прогонах Failed: 0).

Полная проверка `copy_check.sh s1b2 T111f4db2` не запускалась: точка остановки брифа (после сборки и быстрых прогонов сделано больше 55 вызовов инструментов).

## Итог

Подтверждено:
- Таблица «Настройка сцены»: пять строк SceneSolved шага Points перенесены в код дословно (условия, цели, действия, порядок).
- Решатель не переводит шаг сам: считает, пишет данные (показы не сошедшегося места, среднее, центр настройки, запись сцены) и подаёт SceneSolved с исходом; журнал и SayDebug слова в слово.
- Тексты и значения пяти шагов переехали в фичу без изменений; внешнее поведение окна сохранено (по коду; окном не прогонялось).
- Числа по построению: вариантов 792 → 797 (плюс пять), ключей с несколькими вариантами 68 → 69 (пять вариантов в одной клетке), клеток шага Points 1 → 2, именованных целей семьи 18 → 22.

Неверно или неточно:
- Бриф: поле sceneSetupLastDeviationM «рядом с sceneSetupLastMeanM» — то место в MainWindow.cs, который в запретах. Поле объявлено в разрешённом MainWindow.Solver.cs (тот же partial-класс), член поверхности в SceneSetup/ISceneSetupHost.cs и явная реализация в MainWindow.SceneSetup.cs (файлы семьи, в запретах не названы).
- Бриф (7a): тестов, где «решатель сам переводил шаг», в tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs нет: там решатель — записывающая заглушка host, реальный SolveSceneSetup юнит-тестами не покрывается (он в Regression/, их dotnet test не исполняет и править их запрещено). Переводить на новую схему было нечего; RecordingHost дополнен тремя новыми членами поверхности ради компиляции. Смысл пяти исходов покрыт новыми тестами 7b и 7c.

Пропущено:
- Полная проверка copy_check.sh (ожидания Capture 93, Voice 23, числа Core и View) не подтверждена: точка остановки брифом. Прогнать отдельным исполнителем; фильтры quick-прогонов не покрывают FlowMachineRowsFindTests, EventRowsTests, clock- и solver-тесты окна.
- Числа базы «мостов пути 9, старых мостов Legacy 9, помеченных строк 18» не перепроверялись (мосты задача не трогает).

Таблица чисел:

| Число | Было | Стало | Причина |
|---|---|---|---|
| Варианты строк таблицы | 792 | 797 | пять вариантов SceneSolved шага Points |
| Ключи с несколькими вариантами | 68 | 69 | клетка SceneSolved шага Points пятивариантная |
| Клетки строки шага Points | 1 | 2 | плюс клетка SceneSolved (Elapsed была) |
| Варианты на строке шага Points | 1 | 6 | Elapsed + пять исходов |
| Именованные цели семьи Scene | 18 | 22 | плюс Place, Done, RoundPause, AccuracyLow |

Продолжение итога, 2026-12-25 (завершение b2: полные прогоны b2_full, правки общих тестов, b2_full2).

Подтверждено:
- Полная проверка b2_full2: сборка без ошибок и предупреждений; отказов 0; Capture 93 прошло; Voice 23 (22 прошло, 1 пропуск); Core 1027 прошло (2 пропуска); View 1422 прошло.
- В PlayTableTests.Guards_NamedByStageB набор условий рукописный: пять имён SceneSolvedRetry, SceneSolvedPlace, SceneSolvedSaved, SceneSolvedSecondRound, SceneSolvedAccuracyLow добавлены по факту падения (бриффовы «те же пять имён» подтвердились именно там).
- Клетка SceneSolved только на шаге Points: в FlowTests её пропустили в допустимых колонках этого шага, остальные шаги не изменились и зелёные.

Неверно или неточно:
- Бриф: «цели семьи Scene: 22» в tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs не подтвердился. Факт: RegisterScene после b2 регистрирует 18 целей (13 плюс SceneSetupRetry, SceneSetupPlace, SceneSetupDone, SceneSetupRoundPause, SceneSetupAccuracyLow), тест переименован ThirteenTargets в EighteenTargets. Число 22 (именованные цели семьи) в тестах не проверяется, оно живёт в комментарии кода PlayerFlow.PreGame.Scene.cs.
- Число Press-целей по именам в PlayerFlowPreGameSceneRowsTests осталось 18, а не 22: клетки SceneSolved цели в ключе не несут (ключ Kind SceneSolved с пустым TargetId), пять вариантов различаются условиями. Промежуточная правка 18 на 22 дала падение (факт 18), возвращено 18.
- SceneSetupReady остался незарегистрированным (Assert.False в тесте осталась), зарегистрированным стал только SceneSetupRetry.

Пропущено:
- Живой прогон окна player_trial не делался: область задачи была полная проверка и числа общих тестов.

Таблица чисел общих тестов (старое, новое):

| Число | Было | Стало | Причина |
|---|---|---|---|
| FlowTests: допустимые колонки шага Points | Back, Elapsed | плюс SceneSolved | клетка SceneSolved шага Points |
| PlayTableTests Guards_NamedByStageB: имён в наборе | 18 | 23 | пять условий исходов SceneSolved |
| SceneRows: клеток строки шага Points | 1 | 2 | плюс клетка SceneSolved (Elapsed была) |
| SceneRows: Press-целей по именам | 18 | 18 (не изменилось) | клетки SceneSolved цели в ключе не несут |
| FlowPreGameActionsTests RegisterScene: целей | 13 | 18 | Retry вернулся как цель условия, плюс Place, Done, RoundPause, AccuracyLow |

Прогоны:
- b2_full: сборка 0 ошибок, 0 предупреждений; Capture 93 прошло; Voice 22 прошло, 1 пропуск; Core Failed 3 (прошло 1024); View Failed 1 (прошло 1421). Падения: SceneRows_CellCounts_PerScreen, FlowTests.Counts_And_ColumnsMatchSpec, PlayTableTests.Guards_NamedByStageB, FlowPreGameActionsTests.RegisterScene_RegistersAllThirteenTargets.
- Промежуточно после первой правки упал SceneRows_UniqueTargets_CountedByNames (ожидал 22, факт 18): возвращено 18.
- b2_full2 (финальный): сборка 0 ошибок, 0 предупреждений; отказов 0; Capture 93; Voice 23; Core прошло 1027, пропущено 2; View прошло 1422.
