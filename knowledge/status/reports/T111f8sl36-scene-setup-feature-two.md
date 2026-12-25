# T111f8sl36: SceneSetupFeature.cs, шаг второй

Дата: 2026-12-25. Копия: `C:/work/dancelab-wt/sl36-scenesetup` (ветка sl36-scenesetup).

## Разбор остатка (307 строк кода после шага T111f8sl18, счётчик locfile.cjs)

| сущность | члены (строки текущего файла) | строк кода | кто читает | план |
| --- | --- | --- | --- | --- |
| запуск и перезапуск шагов | StartSceneSetup (146-172), OpenScene3d (175-179), GoSceneSetupNext (183-198), GoSceneSetupReady (207-217), BeginSceneSetupPoints (221-236), RestartSceneSetupShow (260-270), RestartSceneSetup (322-344) | ~89 | окно (MainWindow.SceneSetup.cs, Flow, PreGameChrome), регрессии | Features/SceneSetupStartSteps.cs, internal sealed SceneSetupStartSteps |
| тик-диспетчер | StepSceneSetup (358-407) | ~39 | ISceneSetupDriverHost.Step (SceneSetupDriver, T111f8aj), часы окна | Features/SceneSetupTickRouter.cs, internal sealed SceneSetupTickRouter |
| конец и выход | FinishSceneSetup (459-468), AbandonSceneSetup (474-480) | ~14 | окно, ISceneSetupActions.AbandonSceneSetup (чужие фичи), SceneCheck | Features/SceneSetupFinishExit.cs, internal sealed SceneSetupFinishExit |
| живой кадр 3D-сцены | UpdateScene3d (484-507) | ~19 | окно на каждом кадре экрана Scene3d | Features/Scene3dUserFeed.cs, internal sealed Scene3dUserFeed |
| остаётся в файле | шапка и usings; поля-части и конструктор; явные реализации ISceneSetupActions/ISceneSetupDriverHost (81-96); переходники к хозяину и константам (99-137); тонкие делегаты к хелперам T111f8aj/T111f8sl2 (202, 274-314); обёртки к вынесенным типам sl18 и sl36 | ~150 после выноса | окно, фичи, регрессии, тесты: внутренняя поверхность прежняя | - |

Четыре новых типа — в лимите задачи (не больше четырёх). Имена типов и файлов тестов проверены
поиском до создания: в проекте не встречались (grep 25.12.2026). Первый шаг цепочки
(T111f8sl18) клал вынесенные типы в ту же папку Features/ — повторяю.

## Сделано

Вынесены четыре сущности (тела слово в слово; внутренняя поверхность фичи прежняя: методы ведут
к вынесенным типам однострочными обёртками; все типы internal sealed в Features/):

| новый файл (tools/player_trial/Features/) | тип | обязанность | строк кода | фактов теста |
| --- | --- | --- | --- | --- |
| SceneSetupStartSteps.cs | SceneSetupStartSteps | запуск и перезапуск шагов: StartSceneSetup, OpenScene3d, GoSceneSetupNext, GoSceneSetupReady, BeginSceneSetupPoints, RestartSceneSetupShow, RestartSceneSetup | 132 | 8 |
| SceneSetupTickRouter.cs | SceneSetupTickRouter | тик полной настройки StepSceneSetup: гашение «Принято», автоуход итога, ветки места, паузы и показов, подача Elapsed | 66 | 7 |
| SceneSetupFinishExit.cs | SceneSetupFinishExit | конец и выход: FinishSceneSetup, AbandonSceneSetup | 36 | 3 |
| Scene3dUserFeed.cs | Scene3dUserFeed | живой кадр 3D-сцены: UpdateScene3d | 39 | 4 |

Новые тесты (tests/DanceLab.View.Tests/, xunit, без окна; Scene3dUserFeed — STA через StaRunner,
создаёт SceneCanvas и PlayerSession; остальные части без WPF-объектов):
SceneSetupStartStepsTests.cs (8), SceneSetupTickRouterTests.cs (7), SceneSetupFinishExitTests.cs (3),
Scene3dUserFeedTests.cs (4). Число тестов DanceLab.View.Tests: после 2141, новых фактов ровно 22,
то есть до было 2119 (прямого прогона до правок нет, см. «Неверно или неточно»). Прежние тесты
не менялись, рост ровно на число новых фактов.

Проверка: `bash /c/work/dancelab/.pm/copy_check.sh sl36-scenesetup T111f8sl36`:
build exit 0, 0 строк error; test exit 0. Passed!: DanceLab.View.Tests 2141/0,
DanceLab.Core.Tests 1075/0, DanceLab.Capture.Tests 93/0, DanceLab.Voice.Tests 22/0.

Сняты мёртвые однострочные пересылки исходного файла: 10 строк (8 по пометке dead_fwd2:
SayDebug, sceneSetupDiagonal, sceneSetupActing, sceneSetupSolved, sceneSetupLastMeanM,
sceneSetupZoneAsked, sceneSetupAccuracyLowOpenedAt, sceneSetupClock; ещё 2, session и
gesturesFrozen, скрипт не пометил, но grep показывает ссылки только в объявлении). Повторный
прогон dead_fwd2 после удаления: 0 unused. Также убраны пять полей фичи с их присвоениями
(preGame, journal, sceneSetupAccept, sceneCheck, flow): конструктор передаёт их новым типам
прямо из параметров; сигнатура конструктора не менялась.

Таблица размеров (счётчик locfile.cjs, до и после):

| файл | до | после |
| --- | --- | --- |
| tools/player_trial/Features/SceneSetupFeature.cs | 307 | 123 |
| tools/player_trial/Features/SceneSetupStartSteps.cs | - | 132 |
| tools/player_trial/Features/SceneSetupTickRouter.cs | - | 66 |
| tools/player_trial/Features/SceneSetupFinishExit.cs | - | 36 |
| tools/player_trial/Features/Scene3dUserFeed.cs | - | 39 |
| tests/DanceLab.View.Tests/SceneSetupStartStepsTests.cs | - | 173 |
| tests/DanceLab.View.Tests/SceneSetupTickRouterTests.cs | - | 135 |
| tests/DanceLab.View.Tests/SceneSetupFinishExitTests.cs | - | 73 |
| tests/DanceLab.View.Tests/Scene3dUserFeedTests.cs | - | 158 |

Все затронутые файлы ниже 200 строк кода; фича уложилась в бар владельца 150-200
(123 строки кода).

## Неверно или неточно

1. Прямой прогон тестов до правок (база для числа DanceLab.View.Tests) упал на сборке
   DanceLab.Capture.Nuitrack: я звал `dotnet test` без свойства MSBuild `-p:NuitrackNet`
   (путь к nuitrack.net.dll, его подставляет copy_check.sh). Базовое число вычислено:
   2141 после минус ровно 22 новых факта = 2119; новые тестовые файлы чисто аддитивные,
   прежние файлы тестов не менялись.
2. Факт GoSceneSetupReady в тесте сначала звал Assert.NotNull действующего экрана: на пустой
   заглушке SceneSettings.Empty у сцены нет ни экрана, ни предположения, значение корректно
   null; поправил на Assert.Null. Код фичи при этом не менялся.
3. Четыре неудачных прогона copy_check до зелёного, все на моих новых файлах: не хватало
   `using DanceLab.Core.Flow` (там живёт PreGameScreen) в двух новых исходниках и трёх
   тестах; свойство только для чтения в заглушке вида; xUnit2013 против Assert.Equal по
   размеру коллекции. Всё исправлено, финальный прогон зелёный.

## Пропущено

Нет. После этого шага фича (123 строки кода) в баре владельца; на следующий шаг цепочки
в файле ничего не осталось: остаток — фиксированная поверхность (явные реализации
ISceneSetupActions/ISceneSetupDriverHost, переходники к хозяину, тонкие делегаты к хелперам
T111f8aj/T111f8sl2) и обёртки к восьми вынесенным типам.
