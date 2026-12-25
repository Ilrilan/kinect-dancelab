# T111f4d (часть b1): настройка сцены, часы подают события

## Шаг 1, код

Правки внесены (все из брифа):
- `src/DanceLab.Core/Flow/PreGameGuards.Scene.cs`: константа `SceneSetupPauseOver`.
- `src/DanceLab.Core/Flow/Targets.PreGame.Scene.cs`: цель `SceneSetup.SecondRound`.
- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs`: строки Elapsed Place→Points,
  Points (условие SceneSetupPauseOver)→Place с действием SceneSetup.SecondRound,
  Done→Menu (SceneSetup.Finish); обновлены комментарии и счётчики в док-комментарии
  (16 вариантов на семи шагах, целей 18).
- `tools/player_trial/Features/SceneSetupFeature.cs`: конструктор получает `IPreGameFlow flow`
  (null-проверка, readonly-поле); StepSceneSetupPlace подаёт Elapsed вместо BeginSceneSetupPoints
  (заметка журнала осталась); тик Done подаёт Elapsed вместо FinishSceneSetup (причина журнала
  осталась); конец паузы круга подаёт Elapsed, во время паузы тик ничего не подаёт; новые
  `SceneSetupPauseOver()` и `StartSecondRound()` с повторной проверкой.
- `tools/player_trial/MainWindow.SceneSetup.cs`: свойство sceneSetupFeature передаёт preGameFlow.
- `tools/player_trial/MainWindow.Flow.Scene.cs`: регистрация условия, действие SecondRound,
  третья ветвь SceneSetup.Points (прежний шаг Place → BeginSceneSetupPoints), три новых члена
  ISceneFlowNode с явными реализациями через методы фичи.
- Тесты: заглушка NodeStub получила три члена; новый RecordingPreGameFlow (список пар вид-цель);
  SceneSetupFeatureTests передаёт RecordingPreGameFlow в конструктор фичи. Другие тесты не правил.

## Проверка (copy_test.sh s1b1 b1_code)

- core SceneSetupStep: сборка 0 ошибок, 0 предупреждений; тесты 1 упал, 6 прошло.
  Упал: PlayerFlowPreGameSceneSetupStepRowsTests.PlaceAndPoints_OnlyScreenRowCopy —
  ожидаемо: тест части a требует, чтобы у Place и Points строк шага не было.
- view SceneSetupFeature: сборка 0 ошибок, 0 предупреждений; тесты 2 упало, 23 прошло.
  Упали: StepSceneSetup_PauseEndsIntoSecondRoundPlaceCenter (тик сам переводил на второй
  круг), StepSceneSetup_DoneStandsSceneSetupDoneSecThenMenuSelf (тик сам звал FinishSceneSetup) —
  оба ожидаемо, приведёт в порядок следующий шаг.
- По ходу был один цикл правки: в RecordingPreGameFlow не хватало using DanceLab.Core.Flow
  (первая сборка view дала 6 ошибок CS0246/CS0535), добавлено, сборка зелёная.

Полная проверка не запускалась (делает следующий шаг).

## Итог

- Подтверждено: все семь пунктов брифа; оба прогона собираются без ошибок и предупреждений;
  упавшие тесты только те, что бриф предсказал (строки и тик).
- Неверно или неточно: отклонений от брифа нет, формулировки совпали с кодом.
- Пропущено: существующие падающие тесты не правились (по брифу); решатель (часть b2) не тронут.

## Шаг 2, тесты

(начат 2026-12-25, исполнитель шага 2; заполняется по ходу)

Правки внесены:
- `tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs`: в конструкторе фичиRecordingPreGameFlow
  вынесен в поле preGameFlow; два факта переведены на новую схему
  (StepSceneSetup_PauseEndsIntoSecondRoundPlaceCenter: тик подаёт Elapsed и оставляет шаг
  прежним, затем тест зовёт StartSecondRound, проверки вида сохранены все;
  StepSceneSetup_DoneStandsSceneSetupDoneSecThenMenuSelf: тик подаёт Elapsed, Active остаётся,
  затем тест зовёт FinishSceneSetup, меню и закрытие проверяются как прежде).
- `tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupStepRowsTests.cs`: факт 6
  PlaceAndPoints_OnlyScreenRowCopy переименован в PlaceAndPoints_KeepScreenRowCopy, смысл
  сохранён (копия строки экрана на месте), ровно 3 клетки: Back, Profile.Open, Elapsed;
  построчная проверка строк Elapsed вынесена из него, чтобы не раздувать файл.
- Новый `tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupEventRowsTests.cs`: 2 факта
  (построчно три строки Elapsed: вид, условие, цель-состояние, действие; у клетки Elapsed
  шага Points ровно один вариант с условием SceneSetupPauseOver, условие зарегистрировано).
- Новый `tests/DanceLab.View.Tests/FlowSceneSetupClockTests.cs` (частей a-файл превысил бы
  220 строк): 6 фактов — Coverage.Check с видом Elapsed на Place и Points; предикат
  SceneSetupPauseOver зарегистрирован, ложен без паузы и во время, истинен после конца;
  три сквозных факта Place→Points, Points→Place (круг 2), Done→Menu через
  window.preGameFlow.Emit(CommandKind.Elapsed, null) с подставным журналом и проверкой
  отсутствия «окно осталось»; StartSecondRound при непрошедшей паузе ничего не меняет.

Быстрые прогоны (copy_test.sh): core SceneSetupStep 7/7, core SceneSetupEvent 2/2,
view SceneSetupFeature 25/25, view SceneSetupClock 6/6, сборка без ошибок и предупреждений.
По ходу один цикл правки: в FlowSceneSetupClockTests не хватало using PlayerTrial (первые
24 ошибки CS0246 ломали сборку всего проекта View.Tests, из-за чего прогон фичи шёл по
старым бинарникам и показывал старые отказы), добавлено, сборка зелёная.

Полная проверка, прогон 1 (b1_full, 2026-12-25): сборка DanceLab.Core.Tests упала на двух
ошибках анализатора xUnit2013 в PlayerFlowPreGameSceneRowsTests.cs, строки 117-118
(Assert.Equal(1, ...Count) на строках часов Elapsed шагов Place и Points). Из-за упавшей
сборки dotnet test --no-build гонял старый DLL (собран 08:03, исходники 08:08), поэтому
четыре отказа прогона это артефакт устаревшей сборки, а не таблицы:
StageB_RealTable_VariantAndGuardCounts, Guards_NamedByStageB, SceneRows_CellCounts_PerScreen,
Counts_And_ColumnsMatchSpec.

Правка по факту (единственная, файл теста):
- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs, строки 117-118:
  старое Assert.Equal(1, rows[SetupStep("Place"|"Points")].Count), новое
  Assert.Single(rows[SetupStep(...)]); причина xUnit2013, ошибка компиляции;
  проверяемые числа не менялись.

Подтверждено:
- Числа и перечни общих тестов уже соответствовали факту, обновлять их не пришлось:
  FlowMachineRowsFindTests: 775 вариантов (841 минус 8 минус 2 минус 59 плюс 3 строки
  Elapsed), 58 ключей с несколькими вариантами; guardNames уже содержал
  PreGameGuards.SceneSetupPauseOver (добавлять не пришлось). Перечень условий в
  PlayTableTests.Guards_NamedByStageB уже с AccuracyLowNodAllowed и SceneSetupPauseOver.
  PlayerFlowPreGameBridgeTests и PreGameStepRowsTests отказов не дали и не менялись.
- Полная проверка, прогон 2 (b1_full2): сборка 0 ошибок и 0 предупреждений, отказов 0.
  Числа из строк Passed!: Core 1017 (всего 1019, пропущено 2), View 1413,
  Capture 93 (совпало с ожиданием), Voice 23 (22 прошло, 1 пропущено).

| прогон | Core.Tests | Capture | Voice | View | сборка |
| --- | --- | --- | --- | --- | --- |
| b1_full | 4 отказа, 1013 прошло | 93 | 23 | 1413 | упала: 2 ошибки xUnit2013 |
| b1_full2 | 0 отказов, 1017 прошло | 93 | 23 | 1413 | 0 ошибок, 0 предупреждений |

Неверно или неточно (против брифа):
- Бриф предполагал обновить число вариантов и guardNames в общих тестах: они уже были
  обновлены предыдущим исполнителем. Настоящая причина отказов первого прогона: ошибки
  компиляции xUnit2013 в PlayerFlowPreGameSceneRowsTests.cs и устаревший DLL при --no-build.

Пропущено:
- Нет. Код в tools/player_trial и src не менялся, за пределы брифа не выходили.
