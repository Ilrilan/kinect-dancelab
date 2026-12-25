# T111f8sl2: SceneSetupFeature.cs, дробление на сущности

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Исходный файл: tools/player_trial/Features/SceneSetupFeature.cs

## Перечень сущностей

Исходный файл: 568 строк кода (locfile). Группы по обязанностям из брифа проверены по коду:
«стадии настройки», «показы точек», «приём показа», «решатель и сохранение», «часы»: это
UI-поток: каждый метод трогает многие host-члены (ISceneSetupHost, около 20 свойств состояния)
и поля области, связанные цепочкой (zoneSince, doneUntil, acceptedUntil, tracker пишутся
стадиями и читаются тиком и ISceneSetupDriverHost). Широкая поверхность, изолированной частью
не являются. Узкие поверхности (тексты, правило зоны, приём показа, driver) уже вынесены
ранее (T111f8aj): SceneSetupTexts, SceneSetupZoneRule, SceneSetupShowAccept, SceneSetupDriver.
Остались изолируемые чистые части:

| Сущность | Обязанность | Члены и строки | LOC | Зависимости | Файл и тип |
|---|---|---|---|---|---|
| Геометрия положения игрока | позиция по плечам кадра и смещение от центра настройки | SceneSetupPlayerPosition 372-392, SceneSetupPlayerOffset 397-411 | 33 | ReconstructedPose, JointOrigin | Features/SceneSetupPoseMath.cs, internal static SceneSetupPoseMath |
| Ступень диагонали | ступень, совпадающая с внесённой диагональю сцены | StepOfCurrentSceneDiagonal 213-224 | 12 | SceneSettings.DefaultDiagonalIn | Features/SceneSetupDiagonal.cs, internal static SceneSetupDiagonal |
| Подсказка шага места | заголовок и вторая строка шага места по смещению | UpdateSceneSetupPlaceHint 321-328 | 8 | SceneSetupTexts, SceneSetupZoneRule, SceneSetupPlace | Features/SceneSetupPlaceHint.cs, internal static SceneSetupPlaceHint |
| Отчёт по принятой точке | азимут и возвышение луча, строки отладки и журнала | блок StepSceneSetupPoints 712-727 | 16 | Vec3, SceneSetupTexts.PlaceName, CultureInfo | Features/SceneSetupPointReport.cs, internal static SceneSetupPointReport |

Отдельной строкой, что остаётся в исходном файле: явные поверхности ISceneSetupActions и
ISceneSetupDriverHost, пересылки к ISceneSetupHost (свойства состояния, константы), стадии
настройки (Start, Go, Restart, Begin*, Show, Keep, Finish, Abandon), тики (StepSceneSetup,
StepSceneSetupPlace, StepSceneSetupPoints без блока отчёта), часы и паузы, 3D сцена
(OpenScene3d, UpdateScene3d), константы исходов решателя Solved*.

## Ход работы

1. Файл отчёта создан, исходник прочитан, размеры замерены (568 LOC).
2. Инфраструктура проверена: csproj без Compile Include (SDK-глоббинг, новые файлы подхватятся),
   InternalsVisibleTo("DanceLab.View.Tests") есть в tools/player_trial, API ReconstructedPose,
   Vec3, SceneSetupTexts, SceneSetupZoneRule подтверждены, примеры тестов без окна найдены
   (DemoPoseTests).
3. Четыре новых типа созданы, тела переехали слово в слово; в SceneSetupFeature на их месте
   пересылки с прежними именами и сигнатурами (StepOfCurrentSceneDiagonal,
   UpdateSceneSetupPlaceHint, SceneSetupPlayerPosition, SceneSetupPlayerOffset; в
   StepSceneSetupPoints блок строк отладки и журнала заменён вызовом SceneSetupPointReport).
4. Прогон «до» (sl2before): сборка exit 0, все тесты зелёные, DanceLab.View.Tests 1511.
5. Тесты написаны: SceneSetupPoseMathTests (8), SceneSetupDiagonalTests (8: теория 4 ступени
   плюс 4 факта), SceneSetupPlaceHintTests (6), SceneSetupPointReportTests (6); всего 28 кейсов,
   ожидаемое число View.Tests после: 1539.
6. Прогон sl2after: build exit 1 (в тестах не хватало using PlayerTrial), тесты по старым
   бинарям (1511). Прогон sl2after2: build exit 1 (CS8629 в тесте знака смещения). Исправлено.
7. Прогон sl2after3: build exit 0 без предупреждений, все тесты зелёные, View.Tests 1539.
   Рост ровно 28.
8. Размеры всех файлов замерены счётчиком locfile.

## Размеры до и после

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/SceneSetupFeature.cs | 568 | 518 |
| tools/player_trial/Features/SceneSetupPoseMath.cs | новый | 39 |
| tools/player_trial/Features/SceneSetupDiagonal.cs | новый | 19 |
| tools/player_trial/Features/SceneSetupPlaceHint.cs | новый | 13 |
| tools/player_trial/Features/SceneSetupPointReport.cs | новый | 28 |
| tests/DanceLab.View.Tests/SceneSetupPoseMathTests.cs | новый | 75 |
| tests/DanceLab.View.Tests/SceneSetupDiagonalTests.cs | новый | 40 |
| tests/DanceLab.View.Tests/SceneSetupPlaceHintTests.cs | новый | 51 |
| tests/DanceLab.View.Tests/SceneSetupPointReportTests.cs | новый | 51 |

## Исходный файл остался 518 LOC: ответ на вопрос «необходимо ли?»

Да, в рамках ограничений задачи дальнейшее дробление не выполняется сознательно. Оставшееся
делится на три группы, каждая не выносится по своей причине:

1. Явные поверхности и пересылки: ISceneSetupActions, ISceneSetupDriverHost, forwards к
   ISceneSetupHost (около 20 свойств состояния и констант) и к ISceneSetupView. Их имена и
   сигнатуры читают другие файлы (driver, guards, строки шагов), переносить запрещено брифом.
2. Стадии настройки и тики (Start, Go, Restart, Begin*, Show, Keep, StepSceneSetup,
   StepSceneSetupPlace, StepSceneSetupPoints, Finish, Abandon, OpenScene3d, UpdateScene3d):
   каждый метод трогает многие host-члены и поля области, связанные цепочкой (zoneSince,
   doneUntil, acceptedUntil, tracker, pauseUntil, clock пишутся стадиями и читаются тиком и
   поверхностью driver). Вынос потребовал бы поверхность в десятки членов через конструктор
   или параметры: это не узкая поверхность, а разрез класса по порядку файла, брифом
   запрещён. Поведение при этом не изолируется.
3. Узкие части уже вынесены: раньше в цепочке (SceneSetupTexts, SceneSetupZoneRule,
   SceneSetupShowAccept, SceneSetupDriver, T111f8aj), в этой задаче ещё четыре типа выше.

## Проверка

- Прогон «до» (sl2before): build exit 0; строки Passed!:
  DanceLab.Core.Tests 1038 (Skipped 2), DanceLab.Capture.Tests 93, DanceLab.Voice.Tests 22
  (Skipped 1), DanceLab.View.Tests 1511. test exit 0.
- Прогон «после» (sl2after3): build exit 0 без предупреждений; строки Passed!:
  DanceLab.Core.Tests 1038 (Skipped 2), DanceLab.Capture.Tests 93, DanceLab.Voice.Tests 22
  (Skipped 1), DanceLab.View.Tests 1539. test exit 0.
- Число тестов View.Tests: до 1511, после 1539, рост ровно 28 новых кейсов. Остальные проекты
  без изменений. Промежуточные прогоны sl2after и sl2after2 падали на сборке, см. «Неверно».

## Сделано

- Четыре новых internal-типа в tools/player_trial/Features/, тела переехали слово в слово:
  SceneSetupPoseMath (позиция по плечам и смещение от центра), SceneSetupDiagonal (ступень
  по диагонали), SceneSetupPlaceHint (подсказка шага места), SceneSetupPointReport (направления
  луча и строки отладки и журнала принятой точки). Перечень сущностей и то, что осталось,
  в таблице выше.
- В SceneSetupFeature на месте тел оставлены пересылки с прежними именами и сигнатурами;
  публичная и внутренняя поверхность не изменилась, другие файлы не правились.
- Новые тесты: 4 файла, 28 кейсов (8, 8, 6, 6). Прежние тесты не менялись.
- Файлы отчёта: этот файл. Все правки только в копии sl2-scenesetupfeature.

## Неверно или неточно

- Два промежуточных прогона упали на сборке: sl2after (в новых тестах отсутствовал using
  PlayerTrial: CS0103), sl2after2 (CS8629 в тесте знака смещения, nullable Value без
  проверки). В обоих прогонах тесты шли по старым бинарям и показывали 1511. Исправлено,
  итоговый прогон sl2after3 зелёный.
- Исходный файл 518 LOC больше 200: причина и разбор в разделе выше, это не механический
  перенос, а граница изолируемого при фиксированной поверхности.
- При переносе блока отчёта в StepSceneSetupPoints вычисление offsetM сместилось на одну
  строку раньше SayDebug (ScreenSolver.ResidualM чистая функция, порядок вывода отладки и
  журнала не изменился).

## Пропущено

Нет.
