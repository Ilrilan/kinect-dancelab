# T111f4f (часть a): обучение, читатель шага и строки команд

Первый приём (T111f4fa): пункты 1-4 брифа полностью, из пункта 5 только каталог теста обхода
дерева и заглушка узла; существующие тесты с перечнями и числами не обновлялись, новые тесты
не писались (второй приём). Проверка быстрая, полный прогон не запускался. Работа в копии
C:/work/dancelab-wt/m1, git не трогался.

## Сделано

1. Читатель шага (tools/player_trial/MainWindow.Flow.Misc.cs, SubscribeMiscTutorialFlow):
   stepReaders.Register(PreGameScreen.Tutorial, () => tutorialStep.ToString());
   tutorialStep здесь — пересылка окна на TutorialFeature.tutorialStep (MainWindow.cs:757).
2. Строки шагов (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Misc.cs): семь AddStepRow на
   PreGameSteps.State(PreGameScreen.Tutorial, шаг) в порядке Point, Nod, SideArm, Foot, Hold,
   Shake, Stop; на каждом клетка Press Tutorial.Skip с четырьмя вариантами в порядке таблицы
   (TutorialDue -> Tutorial.Point; SceneCheckNoScreen -> SceneCheck.NoScreen;
   SceneCheckWanted -> SceneCheck.Point1; без условия -> Menu; действие всех вариантов
   Tutorial.Finish); на Shake ещё клетка Cancel (ключ Cancel, null) -> Tutorial.Stop с
   действием Tutorial.Step. Клетка Menu Tutorial.Open целятся в состояние шага
   PreGameSteps.State(PreGameScreen.Tutorial, "Point").
3. src/DanceLab.Core/Flow/PlayerFlow.Screens.cs: из строки экрана Tutorial снята клетка Cancel
   (мост LegacyTutorialShake); мост TutorialSkip ушёл из строки экрана (строка-мост убрана из
   PlayerFlow.PreGame.Misc.cs); Back (Menu, HeaderBack) остался в строке экрана и действует
   на всех шагах через ExpandStepRows.
4. Новый файл src/DanceLab.Core/Flow/PreGameGuards.Misc.cs: константы TutorialDue,
   SceneCheckNoScreen, SceneCheckWanted (public static partial class PreGameGuards).
5. Окно (MainWindow.Flow.Misc.cs): RegisterMiscFlowGuards регистрирует guards.Register(
   PreGameGuards.TutorialDue, step => node.TutorialDue()), guards.Register(
   PreGameGuards.SceneCheckNoScreen, step => node.SceneCheckNoScreen()), guards.Register(
   PreGameGuards.SceneCheckWanted, step => node.SceneCheckWanted()) — единственная
   регистрация этих общих условий. RegisterMiscFlowActions: действие Targets.TutorialStep
   ("Tutorial.Step", step => node.StartTutorialStep(step.To.Step)) и Targets.TutorialFinish
   ("Tutorial.Finish", step => node.FinishTutorial(), тело прежнее); регистрация по цели
   Targets.TutorialSkip снята. Константы TutorialStep и TutorialFinish добавлены в
   Targets.PreGame.Misc.cs. Явные реализации IMiscFlowNode: bool TutorialDue() => TutorialDue();
   bool SceneCheckNoScreen() => session != null && preGame.CurrentScreen == PreGameScreen.Menu
   && scene.Screen == null; bool SceneCheckWanted() => то же с scene.Screen != null;
   void StartTutorialStep(string step) => tutorial.StartTutorialStep((TutorialStep)Enum.Parse(
   typeof(TutorialStep), step)). Тела только читают, состояние автомата не читают.
6. tools/player_trial/Features/TutorialFeature.cs: StartTutorialStep поднят с private до
   internal, тело не менялось (окно зовёт фичу через поле tutorial, другого пути нет;
   факты facts-t111f4-tutorial-settings.md раздел 1). net48: Enum.Parse<T> отсутствует,
   разбор через Enum.Parse(typeof, string).
7. tests/DanceLab.View.Tests/GestureTargetsTree.Misc.cs: семь состояний шагов обучения
   (подача: c.Show(PreGameScreen.Tutorial) и c.ShowTutorial(шаг, GestureLeader.PoseAt(шаг, 0),
   null, 0, 0, 0)); состояния настроек не менялись.
8. tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Misc.cs: новые члены заглушки
   bool TutorialDue(), bool SceneCheckNoScreen(), bool SceneCheckWanted() (пишут вызов,
   возвращают true) и void StartTutorialStep(string step).

## Сверка тел: Tutorial.Step против сегодняшнего перехода с Shake

Сегодня (MainWindow.Input.cs:507-512, не трогал): при tutorialOn && tutorialStep == Shake
зовёт NextTutorialStep(); тот ищет текущий шаг в tutorialPlan и зовёт StartTutorialStep(next),
на последнем шаге плана журнал и FinishTutorial. Новое действие зовёт StartTutorialStep("Stop")
прямо по цели строки. На строке Shake результат совпадает (Shake предпоследний в плане,
next = Stop); различия: новое тело не проверяет tutorialOn и не ветвится на последний шаг.

## Проверка (быстрая)

copy_test.sh (core TutorialStep, view TutorialStep, view GestureTargetsHaveCommands): строк
': error' и ': warning' в журналах нет, сборка без ошибок и предупреждений. Полный прогон
copy_check.sh не запускался (по заданию).

## Падающие тесты (строки Failed из журналов; второй приём обновит по факту)

Core, фильтр Flow (Failed! - Failed: 9, Passed: 74):
- DanceLab.Core.Tests.FlowMachineRowsFindTests.StageB_RealTable_VariantAndGuardCounts
- DanceLab.Core.Tests.FlowTests.Bridges_NamedLegacy_LeadToSameState
- DanceLab.Core.Tests.PlayerFlowPreGameMiscRowsTests.TutorialSkip_IsBridgeOnTutorialScreen
- DanceLab.Core.Tests.PlayerFlowPreGameBridgeTests.LegacyRows_CarryBridge
- DanceLab.Core.Tests.PlayerFlowScreenHasCancelTests.ScreenHasCancel_MatchesScreenRowRule_ForEveryScreen
- DanceLab.Core.Tests.PlayerFlowPreGameBridgeTests.OtherSameScreenCells_NotMarked
- DanceLab.Core.Tests.PlayerFlowPreGameMiscRowsTests.MenuButtons_OpenTutorialAndSettings
- DanceLab.Core.Tests.PlayerFlowPreGameBridgeTests.WholeTable_MarkedRows_Are29
- DanceLab.Core.Tests.PlayerFlowPreGameBridgeTests.PathBridges_MarkedOneUnconditionalVariantToSameScreen
View, фильтр GestureTargetsHaveCommands (Failed! - Failed: 1, Passed: 2):
- DanceLab.View.Tests.GestureTargetsHaveCommandsTests.VariantStates_EveryTargetHasCommand:
  на шагах кивка, второй руки, ноги и удержания видна учебная кнопка «Нажмите жестом» без
  команды таблицы (жестовая цель); нужен пункт в перечне исключений дерева или команда.
View, фильтр Flow (Failed! - Failed: 1, Passed: 174):
- DanceLab.View.Tests.FlowPreGameActionsTests.RegisterMisc_RegistersAllSevenTargets
  (перечень целей Misc: регистрации TutorialSkip нет, есть TutorialStep и TutorialFinish).
Прошли: view TutorialStep 2 из 2, view TutorialFeature 20 из 20.

## Числа для второго приёма (старое -> новое)

- мосты пути 15 -> 14 (снят мост TutorialSkip); старых мостов 14 -> 13 (снят
  LegacyTutorialShake); помеченных строк 29 -> 27 (обе строки экрана Tutorial).
- перечни: PlayerFlowPreGameMiscRowsTests (мост Skip, клетка Menu Tutorial.Open),
  FlowTests (строка Tutorial Cancel), FlowMachineRowsFindTests (число вариантов),
  FlowPreGameActionsTests (цели Misc), PlayerFlowScreenHasCancelTests (правило Cancel),
  PlayerFlowPreGameBridgeTests (числа мостов).

## Снятые имена: где встречаются

- tools/player_trial/MainWindow.Input.cs:507: регистрация "LegacyTutorialShake" (общие
  действия, не трогал; снимает вторая часть).
- tools/player_trial/PreGameChrome.cs:1659: FlowDecl.SetTarget(skip, Targets.TutorialSkip)
  (цель команды кнопки, остаётся).
- tools/player_trial/MainWindow.Flow.Misc.cs (была строка 103): регистрация действия
  Targets.TutorialSkip, снята этой задачей.
- src/DanceLab.Core/Flow/PlayerFlow.cs:20: комментарий, не трогал.
- Регрессии tools/player_trial/Regression/: ASCII-шаблоны LegacyTutorialShake и TutorialSkip
  не встречаются; PreGameTutorialStepsRegression.cs использует TutorialStep.Shake,
  gestures.Methods.Shake и preGame.CurrentTutorialStep (строки 55-56, 75-76, 172) — имена не
  снимались, регрессии не правились.
- Тесты: PlayerFlowPreGameBridgeTests.cs:33; FlowTests.cs:59;
  PlayerFlowPreGameMiscRowsTests.cs:49,51,53,85; FlowLoginButtonsTests.cs:136,143 (про кнопку
  вида, тест проходит); FlowPreGameActionsTests.cs:105.

## Не подтвердил / пропущено

- Пункт 5 брифа (новые тесты и обновление существующих перечней) не делался: второй приём.
- Полный прогон copy_check.sh и числа Capture/Voice не снимались: по заданию.
- Возвраты true у трёх условий заглушки выбраны условно; второй приём поправит по нужде тестов.

## Шаг 2a, существующие тесты

- старт: бриф прочитан, отчёт о коде читаю (строки 65-116), дальше четыре фильтрованных прогона.
- прогресс: четыре прогона сняты (core Flow 8 отказов, core PlayTable 1, view Flow 1, view GestureTargets 1); читаю перечни тестов, правки дальше.
- правки: мосты 13 (снят Tutorial.Skip), Legacy 9 (снят LegacyTutorialShake), помеченные 22; guards + TutorialDue/SceneCheckNoScreen/SceneCheckWanted; RegisterMisc 8 целей; Tutorial.Open ведёт в Tutorial.Point; исключение учебной кнопки в GestureTargetsTree; familySteps + Tutorial. Перезапуск четырёх прогонов.
- быстрые прогоны зелёные: core Flow 96, core PlayTable 16, view Flow 183, view GestureTargets 3, отказов 0. Вариантов фактически 785 (+13 от шагов обучения). Запуск полной проверки copy_check.sh.
- полная проверка copy_check.sh t111f4fa_a2a: сборка без ошибок и предупреждений, отказов 0; Capture 93 из 93; Voice 22 из 23 (1 пропуск, всего 23); Core 1015 из 1017 (2 пропуска); View 1407 из 1407.

## Итог шага 2a

Подтверждено:
- четыре быстрых прогона (core Flow, core PlayTable, view Flow, view GestureTargetsHaveCommands) и полная copy_check.sh зелёные, отказов 0.
- правки только в тестах: перечни и числа по факту; src/ и tools/player_trial/ не тронуты, новых файлов не заведено.
- файлы: tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs, PlayerFlowPreGameBridgeTests.cs, FlowTests.cs, PlayerFlowPreGameMiscRowsTests.cs, PreGameStepRowsTests.cs, PlayTableTests.cs; tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs, GestureTargetsHaveCommandsTests.cs, GestureTargetsTree.cs.

Таблица чисел (старое -> новое):
- мосты пути, перечень PathBridges: 14 -> 13
- старые мосты Legacy, факт 4: 10 -> 9
- помеченные строки, факт 6: 24 -> 22
- варианты, StageB: 772 -> 785 (шаги обучения +13)
- ключи с несколькими вариантами, StageB: 58 -> 65
- Guard-имена (StageB и Guards_NamedByStageB): 13 -> 16 (+TutorialDue, SceneCheckNoScreen, SceneCheckWanted)
- цели регистрации Misc: 7 -> 8 (TutorialSkip ушел, пришли TutorialStep и TutorialFinish)

Неверно или неточно:
- бриф называл 772 варианта "сейчас в копии"; факт прогона 785, число поставлено по факту (бриф разрешал "варианты по факту прогона").
- бриф называл 10 старых мостов Legacy "сейчас"; факт 9 (строка LegacyTutorialShake уже снята кодом); ожидание брифа 9 совпало.
- имена двух тестов приведены к числам фактов: WholeTable_MarkedRows_Are29 -> WholeTable_MarkedRows_Are22, RegisterMisc_RegistersAllSevenTargets -> RegisterMisc_RegistersAllEightTargets.
- тест TutorialSkip_IsBridgeOnTutorialScreen переписан в TutorialSkip_MovedToStepRows: клетка ушла со строки экрана, проверка сохранена в инверсном виде по образцу факта 3 того же файла.
- тестов, ждущих прежнего поведения кнопки «Нет» или голоса, среди упавших не было: подгонять нечего.

Пропущено:
- PlayerFlowScreenHasCancelTests и FlowLoginButtonsTests не падали, оставлены без правок ("по факту" потребовали бы правок только при отказе).
