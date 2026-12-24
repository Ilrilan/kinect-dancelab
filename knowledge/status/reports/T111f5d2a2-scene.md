# T111f5d2a2, часть scene: имена целей и строки Press семейства Scene

Статус: готово
Копия: C:/work/dancelab-wt/s46-scene (ветка s46-scene)

## Подтверждено

- Файлы: src/DanceLab.Core/Flow/Targets.PreGame.Scene.cs (39 строк кода),
  src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs (44), новый
  tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs (101).
- Целей 14: 12 констант и 2 строителя (SceneParamsDiagonalStep,
  SceneSetupDiagonalStep, приставки с двоеточием, аргумент без двоеточий,
  ArgumentException на пустой и с двоеточием). Клеток 16: Menu 3, SceneCheck 2,
  SceneParams 4, SceneSetup 7; SceneSetup.Requested повторён на трёх экранах.
  Разделения файлов не потребовалось, PlayerFlow.PreGame.cs не менялся.
- Все 11 событий из списка брифа поднимаются кнопками (у части из них есть
  дополнительный кивок или покачивание), в список вошли все; исключать нечего.
- Экран после действия указан у 5 клеток: SceneParams.Open (лямбда подписки
  прямо зовёт Show(SceneParams)), SceneSetup.Requested на Menu, SceneCheck и
  SceneParams (SceneSetupFeature.StartSceneSetup:168, один безусловный
  Show(SceneSetup)), Scene3d.Open (SceneSetupFeature.OpenScene3d:176).
  Остальные 11 клеток: мосты (таблица ниже).
- Итог проверки копии (bash /c/work/dancelab/.pm/copy_check.sh s46-scene
  a2scene): сборка 0 ошибок; Core 956 фактов (950 прежних плюс 6 новых):
  951 прошло, 3 упали (старые счётчики, см. ниже), 2 пропущены (владельческие
  фикстуры, были и до задачи); View 1203: 1202 прошло, 1 упал (см. ниже);
  Capture 93 из 93; Voice 22 и один пропущенный (как ждал бриф).

Мосты (тот же экран, путь решает действие):

| Цель | Экран | Почему мост |
|---|---|---|
| SceneCheck.Skipped | SceneCheck | SceneCheckFeature.SkipSceneCheck:517: Show(Menu) под условием CurrentScreen == SceneCheck |
| SceneParams.Save | SceneParams | SceneCheckFeature.ApplySceneParamsSave: без Show, экран не меняется |
| SceneParams.DiagonalStep | SceneParams | локальный выбор ступени диагонали (PreGameChrome.SceneParams.cs:255), без события |
| SceneParams.Height | SceneParams | локальная полоса высоты (PreGameChrome.SceneParams.cs:264), без события |
| SceneSetup.DiagonalStep | SceneSetup | локальный выбор ступени диагонали (PreGameChrome.SceneSetup.cs:296), без события |
| SceneSetup.Next | SceneSetup | SceneSetupFeature.GoSceneSetupNext: без Show, шаг меняется внутри экрана |
| SceneSetup.Ready | SceneSetup | SceneSetupFeature.GoSceneSetupReady: без Show |
| SceneSetup.Retry | SceneSetup | SceneSetupFeature.RestartSceneSetupShow: без Show |
| SceneSetup.Restart | SceneSetup | SceneSetupFeature.RestartSceneSetup: без Show |
| SceneSetup.Keep | SceneSetup | SceneSetupFeature.KeepSceneSetupAsIs: без Show, шаг итога на том же экране |
| SceneSetup.Finish | SceneSetup | SceneSetupFeature.FinishSceneSetup:646-649: Show(Menu) под условием CurrentScreen == SceneSetup |

## Неверно или неточно

- Ожидание брифа «отказов 0» не сошлось: 4 падения, все старые тесты, все из-за
  роста таблицы, не правлены:
  1) FlowTests.Counts_And_ColumnsMatchSpec (FlowTests.cs:251): ждал 37 ключей
  таблицы, стало 38: у Menu раньше не было строки, семейство её создало;
  2) PlayTableTests.Counts_38States_37TableKeys_14StepsPresent
  (PlayTableTests.cs:62): та же причина, 37 стало 38;
  3) FlowMachineRowsFindTests.StageB_RealTable_VariantAndGuardCounts
  (FlowMachineRowsFindTests.cs:215): ждал 288 вариантов строк, стало 304:
  ровно 16 новых клеток по одному варианту;
  4) View MainWindowFlowWiringTests.Window_Created_AllGuardsAndRestartFamily
  ActionsRegistered (MainWindowFlowWiringTests.cs:145): «действие не
  зарегистрировано: PreGame.SceneCheck, Press, SceneCheck.Skipped»: тест требует
  регистрацию действия у каждой цели таблицы, регистрации семейства Scene
  приходят задачей T111f5d2d (g). Не kernel-тест, но из того же промежуточного
  состояния a2 (строки есть, регистраций ещё нет).
- Первая попытка copy_check падала сборкой: string.Contains(char) нет на net48
  (Targets.PreGame.Scene.cs:78), заменено на IndexOf(':') >= 0.

## Пропущено

Нет.
