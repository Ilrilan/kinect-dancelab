# T111f8sl18: дробление tools/player_trial/Features/SceneSetupFeature.cs

Дата: 25.12.2026
Исполнитель: implementer
Копия: C:\work\dancelab-wt\sl18-scenesetup (ветка sl18-scenesetup, от main)
Статус: в работе

## Разбор исходного файла (до правок: 738 строк всего, 518 строк кода)

Бриф ведущего «интерфейсы вверху файла (строки 1-69)»: не подтвердил: интерфейсы фичи
(ISceneSetupHost, ISceneSetupView, ISceneSetupActions, ISceneSetupDriverHost) уже лежат
своими файлами в tools/player_trial/SceneSetup/ прежнего шага цепочки (T111f8aj), в исходном
файле интерфейсов нет. Переходники к хозяину на месте (строки 100-141): по брифу не тронуты.
Имена новых типов проверены поиском до создания: в проекте не встречались (grep 25.12.2026).

Перечень сущностей:

| сущность | члены (строки исходника) | строк кода | зависит от | новый файл и тип |
| --- | --- | --- | --- | --- |
| состояние хода раунда | поля sceneSetupZoneSince (45), sceneSetupPlayerOffsetM (49), sceneSetupDoneUntil (53), sceneSetupAcceptedUntil (59); общий сброс трёх блоков запуска; SceneSetupPauseOver (519-522); SceneSetupAccuracyLowNodAllowed (388-392) | ~20 | ISceneSetupHost | Features/SceneSetupRoundState.cs, internal sealed SceneSetupRoundState |
| шаг места | BeginSceneSetupPlace (261-278), StepSceneSetupPlace (284-306), UpdateSceneSetupPlaceHint (312-316) | ~45 | host, view, журнал, flow, приём показа, состояние хода, SceneSetupTexts/ZoneRule/PoseMath/PlaceHint | Features/SceneSetupPlaceStep.cs, internal sealed SceneSetupPlaceStep |
| шаг точек | StepSceneSetupPoints (614-684), UpdateSceneSetupUi (319-326) | ~72 | host, view, журнал, приём показа, трекер луча, состояние хода, SceneSetupZoneRule/Texts/PoseMath/PointReport/ScreenSolver | Features/SceneSetupPointsStep.cs, internal sealed SceneSetupPointsStep |
| раунды и исходы решателя | StartSecondRound (527-537), BeginSceneSetupRetry (546-557), BeginNextSceneSetupPlace (561-566), ShowSceneSetupSolved (570-575), StartRoundPause (579-585), BeginSceneSetupAccuracyLow (590-601), ShowSceneSetupDone (450-461), KeepSceneSetupAsIs (430-444) | ~70 | host, view, состояние хода, шаг места, ISceneCheckActions | Features/SceneSetupRoundSteps.cs, internal sealed SceneSetupRoundSteps |

Остаётся в исходном файле: заголовок и usings; поля/конструктор и новые поля-части; явные
реализации ISceneSetupActions и ISceneSetupDriverHost (83-98); переходники к хозяину (100-141,
не тронуты по брифу); запуск и показ (StartSceneSetup, OpenScene3d, GoSceneSetupNext,
StepOfCurrentSceneDiagonal, GoSceneSetupReady, BeginSceneSetupPoints, RestartSceneSetup);
диспетчер тика StepSceneSetup (465-514); конец и выход (FinishSceneSetup, AbandonSceneSetup,
UpdateScene3d); тонкие делегаты к уже вынесенным хелперам (344-392); обёртки к новым типам
(по одной строке, внутренние имена и сигнатуры прежние).

Способ переноса: тела методов слово в слово; вместо приватных свойств-переходников фичи новые
типы зовут ISceneSetupHost напрямую, четыре ранее локальных поля фичи стали внутренними
свойствами SceneSetupRoundState; приём показа и трекер луча переданы конструктором (тот же
экземпляр, что у фичи: их сброс ведёт фича в StartSceneSetup, шагах и выходах).

## Сделано

Вынесены 4 сущности (кандидаты ведущего: состояние раунда, шаг точек; интерфейсы уже были
вынесены прежним шагом цепочки, см. «Разбор»):

| новый файл (tools/player_trial/Features/) | тип | строк кода | факты теста |
| --- | --- | --- | --- |
| SceneSetupRoundState.cs | internal sealed SceneSetupRoundState: поля хода (круг через host, пауза, срок итога, «Принято», выдержка зоны, смещение игрока), ResetProgress, предикаты SceneSetupPauseOver и SceneSetupAccuracyLowNodAllowed | 36 | 6 |
| SceneSetupPlaceStep.cs | internal sealed SceneSetupPlaceStep: BeginSceneSetupPlace, StepSceneSetupPlace, UpdateSceneSetupPlaceHint | 77 | 4 |
| SceneSetupPointsStep.cs | internal sealed SceneSetupPointsStep: StepSceneSetupPoints, UpdateSceneSetupUi | 105 | 4 |
| SceneSetupRoundSteps.cs | internal sealed SceneSetupRoundSteps: KeepSceneSetupAsIs, ShowSceneSetupDone, StartSecondRound, BeginSceneSetupRetry, BeginNextSceneSetupPlace, ShowSceneSetupSolved, StartRoundPause, BeginSceneSetupAccuracyLow | 102 | 8 |

Фича ведёт к ним обёртками (внутренние имена и сигнатуры прежние), поля-части создаются в её
конструкторе; переходники к хозяину (строки 100-141 исходника) не тронуты.

Новые тесты (tests/DanceLab.View.Tests/, xunit, без окна): SceneSetupRoundStateTests.cs (6),
SceneSetupPlaceStepTests.cs (4), SceneSetupPointsStepTests.cs (4), SceneSetupRoundStepsTests.cs (8).
Число тестов DanceLab.View.Tests: 1787 до, 1809 после, ровно +22 новых факта; прежние тесты
не менялись.

Проверка: `bash /c/work/dancelab/.pm/copy_check.sh sl18-scenesetup T111f8sl18`: build exit 0,
0 строк error (предупреждения считаются ошибками), test exit 0. Passed!: DanceLab.View.Tests
1809/0, DanceLab.Core.Tests 1065/0, DanceLab.Capture.Tests 93/0, DanceLab.Voice.Tests 22/0.

Таблица размеров (счётчик locfile.cjs, до и после):

| файл | до | после |
| --- | --- | --- |
| tools/player_trial/Features/SceneSetupFeature.cs | 518 | 309 |
| tools/player_trial/Features/SceneSetupRoundState.cs | - | 36 |
| tools/player_trial/Features/SceneSetupPlaceStep.cs | - | 77 |
| tools/player_trial/Features/SceneSetupPointsStep.cs | - | 105 |
| tools/player_trial/Features/SceneSetupRoundSteps.cs | - | 102 |
| tests/DanceLab.View.Tests/SceneSetupRoundStateTests.cs | - | 131 |
| tests/DanceLab.View.Tests/SceneSetupPlaceStepTests.cs | - | 147 |
| tests/DanceLab.View.Tests/SceneSetupPointsStepTests.cs | - | 145 |
| tests/DanceLab.View.Tests/SceneSetupRoundStepsTests.cs | - | 199 |

Все новые файлы в границах 200; четыре тестовых файла 131-199.

## Неверно или неточно

1. Бриф ведущего «интерфейсы фичи вверху файла (строки 1-69)»: не подтвердил: интерфейсы
   (ISceneSetupHost, ISceneSetupView, ISceneSetupActions, ISceneSetupDriverHost) уже лежат
   своими файлами в tools/player_trial/SceneSetup/ (шаг T111f8aj), в исходном файле их нет.
   Кандидат «интерфейсы в свои файлы» к этому файлу неприменим.
2. Способ переноса: новые типы зовут ISceneSetupHost напрямую вместо копирования приватных
   свойств-переходников фичи (переходники по брифу не тронуты, дублировать их в каждом новом
   типе не стал). Поведение то же: это чистые passthrough.
3. Общий ResetProgress вставлен и в GoSceneSetupReady, чей исходный блок не трогал
   AccuracyLowOpenedAt, solved, lastMeanM и pauseUntil. Допись этих полей в этой точке
   недостижима для наблюдателя: в Ready ведут только StartSceneSetup и RestartSceneSetup
   (оба сами их сбрасывают), а читают их только шаги, идущие после нового решения решателя
   или BeginSceneSetupPoints (пауза и там ставится заново). Поведение не меняется.
4. Исходный файл остался 309 строк кода, больше 200. Ответ на «необходимо ли?»: полный
   увод ниже 200 требует пятого и более типов (запуск и показ, тик-диспетчер, конец и выход),
   а задача ограничена четырьмя типами. Остаток перечислен ниже в «Пропущено» как шаги цепочки;
   резать фичу по порядку файла без границ сущностей не стал (это по правилу владельца не
   считается дроблением).
5. Сборка падала дважды, обе ошибки в моих новых тестах, обе исправлены: SceneInfo оказался
   в DanceLab.Capture (не в Core.Scene); тестовый проект net48 без System.Index (оператор [^1])
   и с ошибками-предупреждениями (CS0649 на поле заглушки, которое не пишется). Финальный
   прогон зелёный.

## Пропущено

Кандидаты следующего шага цепочки (сейчас не выносились: лимит четыре типа на задачу):

| остаток фичи | методы | строки кода примерно |
| --- | --- | --- |
| запуск и показ | StartSceneSetup, OpenScene3d, GoSceneSetupNext, StepOfCurrentSceneDiagonal, GoSceneSetupReady, BeginSceneSetupPoints, RestartSceneSetup | ~80 |
| тик-диспетчер | StepSceneSetup (ветвления: «Принято», итог, место, пауза) | ~35 |
| конец и выход | FinishSceneSetup, AbandonSceneSetup, UpdateScene3d | ~35 |
| фиксированная поверхность | явные реализации ISceneSetupActions/ISceneSetupDriverHost, переходники к хозяину (не трогать), тонкие делегаты к хелперам T111f8aj/T111f8sl2, обёртки к четырём новым типам | ~120 |

После выноса «запуска и показа» и «конца и выхода» фича уйдёт ниже 200.
