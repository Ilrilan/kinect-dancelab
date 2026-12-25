# T111f8sl20: дробление tools/player_trial/Features/SceneCheckFeature.cs

Дата: 25.12.2026

## Разбор исходного файла

Было: tools/player_trial/Features/SceneCheckFeature.cs, 370 строк кода (606 строк с комментариями).

| Сущность | Обязанность | Члены (диапазоны строк) | Строк кода | Зависимости | Новый файл, новый тип |
|---|---|---|---|---|---|
| ISceneCheckView | поверхность показа проверки | 15 членов (35-77) | ~17 | PreGameScreen, SceneSettings, Rect | Features/ISceneCheckView.cs, internal interface (перемещение) |
| ISceneCheckHost | поверхность окна вне области | 16 членов (79-122) | ~19 | SceneSettings, Vec3, PlayerSession, ReconstructedPose, ScreenPlane | Features/ISceneCheckHost.cs, internal interface (перемещение) |
| ISceneCheckActions | поверхность фичи для чужих фич | 6 членов (124-148) | ~8 | SceneInfo | Features/ISceneCheckActions.cs, internal interface (перемещение) |
| Калибровка сцены по кадру | чистый расчёт: сцена из стойки ритуала и плоскости пола кадра | CalibrateSceneFromRitual (245-279) | ~24 | scene, ritualFacingRad, ritualRootPos, FloorGeometry, SceneInfo | Features/SceneRitualCalibration.cs, internal static class SceneRitualCalibration |
| Параметры сцены: демо и применение ступеней | чистый расчёт: демо-образец сцены; применение выбранных диагонали и высоты сенсора | DemoSceneParams (348-356), ApplySceneParamsSave (309-343) | ~33 | SceneSettings, FloorInfo, FloorGeometry, GestureDemo | Features/SceneParamsCalc.cs, internal static class SceneParamsCalc |
| Метрика точки проверки | чистый расчёт: прицел по макету, остаток по экрану, средняя ошибка | часть StepSceneCheck (460-472), SceneCheckPassed (512-522), средняя в FinishSceneCheck (540-546) | ~20 | Rect, PointingState, ScreenPlane, ScreenSolver | Features/SceneCheckAimError.cs, internal static class SceneCheckAimError |
| Остаток в исходном файле | состояние и шаг проверки | поля (155-212), конструктор (216-224), переходники (230-238), SaveScene, OpenSceneCheckAfterLogin, StartSceneCheck, StepSceneCheck, Step, PointTaken, FinishSceneCheck, FinishPassed/FinishFailed, SkipSceneCheck, UpdateSceneCheckUi | ~215 | host, preGame, journal, accept, flow | остаётся |

Примечание к решению: три интерфейса считаю перемещениями объявлений (частный бриф называет их
отдельными шагами дробления), новые логические типы: 3 из максимума 4. Кандидат «шаг быстрой
проверки (часы, точки, средняя ошибка)» покрыт частично: точки и средняя ошибка вынесены в
SceneCheckAimError, часы с автоуходом (sceneCheckClock, sceneCheckDoneUntil) остаются: поле
sceneCheckDoneUntil внутреннее, его читают и пишут окно (MainWindow.cs 513-529) и тесты напрямую,
поле нельзя делегировать. То же связывает StartSceneCheck, Step, PointTaken, FinishSceneCheck,
FinishPassed/FinishFailed, SkipSceneCheck, UpdateSceneCheckUi с полями
sceneCheckActive/Index/Errors/Failed: перенос потребовал бы передачи всего this, что дроблением
не считается по общему брифу. Число записей host.Scene закреплено тестами (факты 9 и 10:
«две записи, как в коде»), поэтому расчёт SceneParamsCalc.Apply пишет сцену пошагово через
обратный вызов Action&lt;SceneSettings&gt;, а CalibrateSceneFromRitual сохраняет одну запись.

## Сделано

Вынесены слово в слово (публичная и внутренняя поверхность SceneCheckFeature и трёх интерфейсов
не менялась; переходники ISceneCheckActions 230-238 не тронуты):

| Файл (новый) | Тип | Строк кода |
|---|---|---|
| Features/ISceneCheckView.cs | internal interface (перемещение) | 22 |
| Features/ISceneCheckHost.cs | internal interface (перемещение) | 22 |
| Features/ISceneCheckActions.cs | internal interface (перемещение) | 12 |
| Features/SceneRitualCalibration.cs | internal static class, Apply | 36 |
| Features/SceneParamsCalc.cs | internal static class, Demo + Apply | 48 |
| Features/SceneCheckAimError.cs | internal static class, Residual + Mean | 32 |

Калибровка: SceneCheckFeature.CalibrateSceneFromRitual остался с прежней сигнатурой, расчёт уехал
в SceneRitualCalibration.Apply, фича делает показ вида и запись в файл. Запись host.Scene осталась
одной (факт 13). Параметры сцены: ApplySceneParamsSave звает SceneParamsCalc.Apply, сцена пишется
пошагово через обратный вызов, число записей прежнее (факты 9 и 10); DemoSceneParams остался
статическим методом-обёрткой над SceneParamsCalc.Demo. Метрика точки: StepSceneCheck зовёт
SceneCheckAimError.Residual, SceneCheckPassed и FinishSceneCheck зовут Mean.

| Файл | До, строк кода | После, строк кода |
|---|---|---|
| Features/SceneCheckFeature.cs | 370 | 272 |

Новые тесты (tests/DanceLab.View.Tests): SceneRitualCalibrationTests.cs 4 факта,
SceneParamsCalcTests.cs 5 фактов, SceneCheckAimErrorTests.cs 4 факта; всего 13 новых фактов,
каждый файл меньше 200 строк кода. Прежние тесты не менялись.

Число тестов DanceLab.View.Tests: было 1787, стало 1800, рост ровно на 13. Проверка копии
(bash /c/work/dancelab/.pm/copy_check.sh sl20-scenecheck T111f8sl20): build exit 0, test exit 0,
строки Passed: DanceLab.View.Tests Passed! (1800), DanceLab.Core.Tests Passed! (1065),
DanceLab.Capture.Tests Passed! (93), DanceLab.Voice.Tests Passed! (22).

Ответ на вопрос «необходимо ли?» для остатка в 272 строк кода: да, пока окно и тесты читают
поля фичи напрямую. Остались: поля состояния sceneCheckActive, sceneCheckIndex, sceneCheckErrors,
sceneCheckDoneUntil, sceneCheckFailed (их читают и пишут MainWindow.cs 513-529, MainWindow.Journal,
MainWindow.Solver, MainWindow.Startup и тесты SceneCheckFeatureTests как поля, не свойства),
13 однострочных обращений к членам окна, конструктор, пять переходников ISceneCheckActions,
SaveScene (I/O хранилища с журналом) и методы шага проверки, привязанные к этим полям
(StartSceneCheck, StepSceneCheck, Step, PointTaken, FinishSceneCheck, FinishPassed,
FinishFailed, SkipSceneCheck, UpdateSceneCheckUi, часы автоухода). Перенос шага возможен только
вместе с полями или передачей всего this целиком: первое меняет внутреннюю поверхность,
запрещено ограничением брифа; второе дроблением не считается по общему брифу.

## Неверно или неточно

- Порядок одного вызова изменился: в ApplySceneParamsSave показ SetMeasuredSensorHeight шёл до
  записей сцены, теперь после расчёта и до SaveScene. Тесты порядок этой пары не закрепляют,
  наблюдаемое поведение то же; зафиксировано здесь.
- Первая сборка упала (CS0246 PreGameScreen в ISceneCheckView.cs): поверхность показа зависит
  от DanceLab.Core.Flow, а не от DanceLab.View; using исправлен, проверка пройдена.
- Трактовка лимита «не больше четырёх новых типов»: три интерфейса посчитал перемещениями
  объявлений (частный бриф называет их шагами дробления), новых логических типов три. Если
  ведущий считает интерфейсы типами, лимит превышен (6 вместо 4) и об этом решает он.

## Пропущено

- Кандидат «шаг быстрой проверки (часы, точки, средняя ошибка)» покрыт частично: вынесены точки
  и средняя ошибка (SceneCheckAimError), часы и автоуход итога остались в фиче: поле
  sceneCheckDoneUntil внутреннее и делегированию не подлежит (см. ответ «необходимо ли?»).
  Следующий шаг цепочки по этому файлу возможен только после отказа окна и тестов от прямого
  чтения полей фичи, это за границами задачи.
