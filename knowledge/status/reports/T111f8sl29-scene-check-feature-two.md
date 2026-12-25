# T111f8sl29: разбор SceneCheckFeature.cs на сущности (часть 2)

Статус: завершена 25.12.2026.

## Ход работы

- 25.12.2026. Исходник прочитан целиком; LOC 272 (счётчик проекта). Внешние читатели членов
  фичи собраны grep-ом: MainWindow.cs (одноимённые пересылки sceneCheckActive/Index/Errors,
  статические SceneCheckPoints/SceneCheckTolM), MainWindow.SceneCheck.cs и MainWindow.Flow.Scene.cs
  (вызовы методов), Regression (через окно), тесты DanceLab.View.Tests (поля и методы напрямую,
  в т.ч. запись feature.sceneCheckDoneUntil/sceneCheckFailed/sceneCheckIndex/sceneCheckErrors).
  Вывод: все одноимённые члены остаются на фиче, тела уезжают, члены становятся пересылками.

## Разбор остатка после T111f8sl20

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Зависимости | Новый файл, тип |
|---|---|---|---|---|---|
| Состояние проверки | константы точек, допуска и срока итога; поля активности, номера точки, ошибок, часов, срока итога, признака «выше допуска» | константы и поля 66-100 (SceneCheckPoints, SceneCheckTolM, SceneCheckDoneSec, sceneCheckActive, sceneCheckIndex, sceneCheckErrors, sceneCheckClock, sceneCheckDoneUntil, sceneCheckFailed) | ~30 | нет (только данные) | Features/SceneCheckState.cs, internal sealed class SceneCheckState |
| Запуск и тик проверки | открытие после входа, старт, тик (трекер, приём, прицел, событие точки), шаг линзы, пропуск, приём точки, показ точки | OpenSceneCheckAfterLogin 213-229, StartSceneCheck 233-247, StepSceneCheck 260-316, Step 323-346, PointTaken 357-361, SkipSceneCheck 412-421, UpdateSceneCheckUi 424-429, поле sceneCheckTracker 98-100 | ~118 | state, host, preGame, accept, flow, journal | Features/SceneCheckRunner.cs, internal sealed class SceneCheckRunner |
| Итог проверки | условие пройдена, итог с записью в сцену и сроком, обёртки Passed/Failed | SceneCheckPassed 350-353, FinishSceneCheck 369-392, FinishPassed 396-400, FinishFailed 404-408 | ~34 | state, host (Scene get/set), actions (SaveScene), preGame, journal | Features/SceneCheckFinish.cs, internal sealed class SceneCheckFinish |
| Запись сцены | сохранение файла сцены этого запуска, журнал, показ вида | SaveScene 153-173 | ~21 | host (Scene, ScenePath, SayDebug), preGame, journal, SceneStore | Features/SceneCheckSceneStore.cs, internal sealed class SceneCheckSceneStore |
| Остаток в исходном файле | координация, обёртки поверхностей, параметры сцены | шапка, using, пересылки членов окна, конструктор (сборка сущностей), переходники ISceneCheckActions 118-126, CalibrateSceneFromRitual 134-149, ApplySceneParamsSave 180-196, DemoSceneParams 201, одноимённые пересылки состояния и методов | ~70 | host, preGame | остаётся |

Решения: (1) одноимённые internal члены фичи остаются пересылками (окно и тесты читают и пишут
их напрямую, синтаксис доступа прежний: поле заменяется свойством с теми же именем и
доступностью); (2) сущности получают данные через уже объявленные поверхности ISceneCheckHost,
ISceneCheckView, ISceneCheckActions, SceneCheckState передаётся экземпляром; новых интерфейсов
не заводится; (3) UpdateSceneCheckUi живёт в SceneCheckRunner (PointTaken зовёт её там);
(4) SceneCheckDoneSec уезжает в state (конец проверки), наружу из фичи его никто не читал.

- 25.12.2026. Файлы созданы одним Write каждый: SceneCheckState.cs, SceneCheckRunner.cs,
  SceneCheckFinish.cs, SceneCheckSceneStore.cs; SceneCheckFeature.cs переписан (координация и
  пересылки). dead_fwd2: unused forwarders 0. Промежуточная сборка PlayerTrial.csproj с
  -p:NuitrackNet (путь из copy_check.sh): без ошибок и предупреждений. Написаны тесты:
  SceneCheckStateTests (6 фактов), SceneCheckRunnerTests (8), SceneCheckFinishTests (6),
  SceneCheckSceneStoreTests (3), всего 23. Запущена полная проверка copy_check.sh.

## Сделано

Вынесены четыре сущности из tools/player_trial/Features/SceneCheckFeature.cs:

| Новый файл | Тип | Строк кода | Обязанность |
|---|---|---|---|
| Features/SceneCheckState.cs | internal sealed class SceneCheckState | 15 | константы точек, допуска и срока итога; поля активности, номера точки, ошибок, часов, срока итога, признака «выше допуска» |
| Features/SceneCheckRunner.cs | internal sealed class SceneCheckRunner | 151 | открытие после входа, старт, тик приёма точек, шаг линзы таблицы, приём точки, пропуск |
| Features/SceneCheckFinish.cs | internal sealed class SceneCheckFinish | 59 | условие пройдена, итог с записью проверки в сцену и сроком автоухода, обёртки Passed/Failed |
| Features/SceneCheckSceneStore.cs | internal sealed class SceneCheckSceneStore | 42 | запись сцены в файл этого запуска, журнал, показ вида |

SceneCheckFeature.cs переписан: 83 строк кода. Остались: шапка, конструктор (сборка сущностей),
переходники ISceneCheckActions, CalibrateSceneFromRitual, ApplySceneParamsSave, DemoSceneParams,
одноимённые пересылки состояния и методов. Тела перенесены слово в слово; доступ к данным через
объявленные поверхности ISceneCheckHost, ISceneCheckView, ISceneCheckActions, состояние
передаётся экземпляром SceneCheckState; новых интерфейсов не заводилось. Публичная и внутренняя
поверхность фичи прежняя; код за пределами затронутых файлов не правился.

Размеры до и после (счётчик проекта, строки кода):

| Файл | До | После |
|---|---|---|
| Features/SceneCheckFeature.cs | 272 | 83 |
| Features/SceneCheckState.cs | новый | 15 |
| Features/SceneCheckRunner.cs | новый | 151 |
| Features/SceneCheckFinish.cs | новый | 59 |
| Features/SceneCheckSceneStore.cs | новый | 42 |
| tests/SceneCheckStateTests.cs | новый | 52 |
| tests/SceneCheckRunnerTests.cs | новый | 196 |
| tests/SceneCheckFinishTests.cs | новый | 114 |
| tests/SceneCheckSceneStoreTests.cs | новый | 70 |

Новые тесты (tests/DanceLab.View.Tests): SceneCheckStateTests 6 фактов, SceneCheckRunnerTests 8,
SceneCheckFinishTests 6, SceneCheckSceneStoreTests 3, всего 23. Прежние тесты не менялись.
Число тестов DanceLab.View.Tests: было 2000, стало 2023, рост ровно на 23 новых факта (база
2000 восстановлена подсчётом: в проекте 1943 факта и 15 теорий, мои файлы добавляют ровно
23 факта и 0 теорий).

Проверка копии (bash /c/work/dancelab/.pm/copy_check.sh sl29-scenecheckfeature T111f8sl29):
build exit 0, ошибок 0; строки Passed:
DanceLab.View.Tests Passed! (2023), DanceLab.Core.Tests Passed! (1075), DanceLab.Capture.Tests
Passed! (93), DanceLab.Voice.Tests Passed! (22).

dead_fwd2 по всем файлам tools/player_trial: unused forwarders 0, снимаемых строк нет.
Ответ на вопрос «необходимо ли?»: исходный файл после выноса 83 строк кода, лимит 200 не
превышен, дожимать нечего.

## Неверно или неточно

- Одноимённые члены фичи sceneCheckActive, sceneCheckIndex, sceneCheckErrors, sceneCheckDoneUntil,
  sceneCheckFailed стали свойствами-пересылками к SceneCheckState (errors как get-only свойство
  вместо readonly поля): имя и доступность прежние, синтаксис чтения и записи у окна, регрессий и
  тестов не изменился. Это выход за список «меняются только» общего брифа, но иначе вынос
  состояния невозможен: ограничение частного брифа требует сохранить имена и читателей полей.
- Две итерации по тестам после первой полной проверки: CS0029/CS8619 в хелпере MakeRunner
  (типизация параметра по умолчанию) и xUnit2013 на Assert.Equal по подсчёту версий файла сцены;
  факт переписан на содержимое. До лимита строк ужат файл SceneCheckRunnerTests (202 → 196,
  компактные пустые тела фейкового источника).
- Семантика файла сцены, закреплённая фактом: первая запись на свежем пути уже кладёт одну
  версию в историю (прежний Current из SceneStoreState.Empty), после двух записей в истории
  2 версии; это поведение исходного тела SaveScene, не новая логика.

## Пропущено

- нет

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 380 непустых строк старого файла не найдено дословно 59, все объяснены: обращения к состоянию проверки идут через общий объект состояния (поля часов, номера точки, ошибок, срока итога и признаков стали его полями с теми именами), константы точек и допуска читаются из объекта состояния; остальные строки этого списка это подключения пространств имён, комментарии и снятые объявления полей, переехавшие в новый файл состояния. Тела запуска, тика, шага линзы, приёма точки и пропуска прочитаны целиком: совпадают с прежними слово в слово, кроме обращений к состоянию. Пять одноимённых членов фичи (признак идущей проверки, номер точки, ошибки, срок итога, признак «выше допуска») стали свойствами-пересылками: имена и доступность прежние, читатели в окне, регрессиях и тестах не менялись. Поверхности те же, новых интерфейсов нет. Числа тестов в копии: Core 1075 (2 пропуска), View 2023 (рост на 23: 6, 8, 6 и 3 факта), Capture 93, Voice 22 (1 пропуск), отказов 0. Пустых пересылок нет. Остаток 83 строки кода.

Расход: один исполнитель, 55 вызовов, около 3,93 миллиона токенов, 36 минут.
