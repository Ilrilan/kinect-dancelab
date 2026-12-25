# T111f8pgs2: вынос «настройка сцены», шаг 1 (метки точек и тексты шагов)

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/pgs2-setup. Часть: tools/player_trial/PreGameChrome.SceneSetup.cs.

## План и ход

Прочитаны брифы, часть PreGameChrome.SceneSetup.cs (435 строк файла, 279 код-строк),
разведка facts-pregame-logic-parts.md раздел 5, помощники SceneSetupPointSelection /
SceneSetupPointMarkers / SceneSetupMetrics / SceneSetupCounterFormat / SceneSetupStatusRoute.

### Таблица членов

| Член или поле | Где объявлен | Кто читает и пишет вне группы | Уехал в тип | Переходник в классе |
|---|---|---|---|---|
| sceneSetupPointIndex | SceneSetup.cs:378 | нет | SceneSetupMarks поле | нет (нет внешних читателей) |
| sceneSetupPointU, sceneSetupPointV | SceneSetup.cs:381-382 | нет | SceneSetupMarks поля | нет |
| sceneSetupRingProgress | SceneSetup.cs:411 | нет | SceneSetupMarks поле | нет |
| sceneSetupAreaWidth, sceneSetupAreaHeight | SceneSetup.cs:414-415 | нет | SceneSetupMarks поля | нет |
| ApplySceneSetupDots/Point/Ring | SceneSetup.cs:347-368 | внутри класса: SetSceneSetupStep; внутри группы | SceneSetupMarks методы | private, 1 строка каждый |
| SetSceneSetupHold | SceneSetup.cs:132 | Features/*Start/Points/Place/RoundSteps, ISceneSetupView | SceneSetupMarks метод | public, 1 строка |
| SetSceneSetupPoint | SceneSetup.cs:139 | Features/SceneSetupPointsStep, ISceneSetupView | SceneSetupMarks метод | public, 1 строка |
| UpdateSceneSetupMetrics | SceneSetup.cs:327 | PreGameChrome.cs:1042 (UpdateGridMetrics) | SceneSetupMarks метод | private, 1 строка |
| sceneSetupHintText, CounterText, PassLineText, ResultText | SceneSetup.cs:426-429 | нет | SceneSetupStepTexts поля | через свойства SceneSetupHintText и т.д. |
| sceneSetupPointLineText | SceneSetup.cs:400 | SetSceneSetupStep (строка 77, остаётся) | SceneSetupStepTexts поле | private get-свойство sceneSetupPointLineText |
| sceneSetupPlaceTitleText, PlaceRemainingText | SceneSetup.cs:431-432 | нет | SceneSetupStepTexts поля | через свойства SceneSetupPlaceTitleText и т.д. |
| SetSceneSetupHint/Counter/PassLine | SceneSetup.cs:112-129 | Features/*, тесты, ISceneSetupView | SceneSetupStepTexts методы | public, 1 строка каждый |
| SetSceneSetupResult | SceneSetup.cs:161 | Features/*, ISceneSetupView | SceneSetupStepTexts метод | public, 1 строка |
| SetSceneSetupPlaceHint | SceneSetup.cs:171 | Features/SceneSetupPlaceStep, ISceneSetupView | SceneSetupStepTexts метод | public, 1 строка |
| SetSceneSetupStatus | SceneSetup.cs:188 | Features/*, ISceneSetupView | SceneSetupStepTexts метод | public, 1 строка |
| sceneSetupHint/Counter/PassLine/PointLine/Result/PlaceTitle/PlaceRemaining | PreGameChrome.cs:171-181 и SceneSetup.cs:383-399 | построение SceneSetupView, SetSceneSetupStep, Navigation, ScreenPanelsVisibility | остались в классе | приходят типам параметрами конструктора |
| sceneSetupDots/RingTrack/Ring/PointsLayer | PreGameChrome.cs:144-154 | Navigation.cs:44, ScreenPanelsVisibility | остались в классе | приходят SceneSetupMarks параметрами |
| SceneSetupTargetFractions | PreGameChrome.cs:159 (static readonly) | группа | остался в классе | приходит SceneSetupMarks параметром |
| root, CurrentScreen, sceneSetupStep, SetStatusLine | PreGameChrome.cs:65,257,417,1099 | многие | остаются в классе | root и элементы параметрами; CurrentScreen и sceneSetupStep читаются делегатами Func; SetStatusLine идёт делегатом Action |

Рефлексия по полю: grep GetField("sceneSetup...") по tests и tools не находит ни одного
имени из перенесённых полей (находит только чужие поля MainWindow): правки поиска по
полю не нужны.

Способ подключения SceneSetupStepTexts: три делегата (Func<PreGameScreen>,
Func<PreGameChrome.SceneSetupStep>, Action<string>) вместо интерфейса-поверхности:
класс в любом случае пишет лямбды в ленивом свойстве (одна строка на делегат), а
явная реализация интерфейса добавила бы классу строку в объявлении и около 10 строк
реализаций. Группа состояние класса не пишет напрямую, только зовёт SetStatusLine,
поэтому интерфейс-поверхность (правило для записи состояния) не требовался.

### Код-строки

PreGameChrome.SceneSetup.cs: до 279, после 199 (locfile.cjs), цель 200 выполнена, третий
тип (выбор диагонали по разведке) не нужен.
Новые файлы: SceneSetupMarks.cs: 109 код-строк, SceneSetupStepTexts.cs: 92 код-строки.
Новые тесты: SceneSetupMarksTests.cs: 5 фактов, SceneSetupStepTextsTests.cs: 6 фактов
(всего 11 новых фактов).

dead_fwd2 по tools/player_trial: в PreGameChrome и новых типах отметок unused нет;
сканер назвал 3 чужие строки до задачи (Features/LoginFeature.cs:123 EnterDuo,
MainWindow.Duo.cs:71 FindPlayerByBody, :74 OtherPlayer): их не трогал по брифу.

## Сделано

- Тип SceneSetupMarks (internal sealed, tools/player_trial/SceneSetupMarks.cs, 109 код-строк):
  уехали поля sceneSetupPointIndex/U/V, sceneSetupRingProgress, sceneSetupAreaWidth/Height
  и методы ApplySceneSetupDots/ApplySceneSetupPoint/ApplySceneSetupRing, SetSceneSetupHold,
  SetSceneSetupPoint, UpdateSceneSetupMetrics (тела слово в слово, док-комментарии с ними);
  элементы класса (sceneSetupDots, sceneSetupRingTrack, sceneSetupRing, sceneSetupPointsLayer,
  sceneSetupView, sceneSetupFrame, sceneSetupTexts, семь TextBlock'ов текстов,
  sceneSetupLowInstructionLines, sceneSetupTopStrip), root и SceneSetupTargetFractions
  приходят параметрами конструктора.
- Тип SceneSetupStepTexts (internal sealed, tools/player_trial/SceneSetupStepTexts.cs,
  92 код-строки): уехали 7 текстовых полей и методы SetSceneSetupHint/SetSceneSetupCounter/
  SetSceneSetupPassLine/SetSceneSetupResult/SetSceneSetupPlaceHint/SetSceneSetupStatus;
  семь TextBlock'ов приходят параметрами, CurrentScreen и sceneSetupStep читаются делегатами
  Func, SetStatusLine идёт делегатом Action<string>.
- PreGameChrome.SceneSetup.cs: 279 → 199 код-строк. Переходники с прежними именами,
  сигнатурами и доступностью: 8 публичных методов (1 строка каждый), 4 приватных метода,
  7 публичных свойств текстов (тела переведены на тип), 2 приватных get-свойства
  sceneSetupPassLineText и sceneSetupPointLineText для SetSceneSetupStep. Ленивые поля
  sceneSetupMarksField/sceneSetupStepTextsField со свойствами `??= new ...(…)` на месте
  прежних полей группы. SetSceneSetupStep, ApplySceneSetupStepVisuals, RebuildSceneSetup,
  сброс диагонали и прямоугольники остались; строка HeadAnswer = (null, null) в
  RebuildSceneSetup не тронута.
- Тесты: tests/DanceLab.View.Tests/SceneSetupMarksTests.cs (5 фактов), SceneSetupStepTextsTests.cs
  (6 фактов), все в StaRunner без окна, состояние меток читается рефлексией по полю.
- Проверка copy_check pgs2-setup pgs2: build exit 0, 0 ошибок, 0 предупреждений;
  Passed! по всем четырём: Core 1088 (Skipped 2), Capture 93 (0), Voice 22 (Skipped 1),
  View 2301 (0 fail, 0 skip). Число тестов View: 2301 после, добавлено 11 фактов,
  все зелёные (2301 − 11 = 2290 до; отдельный прогон до правок не делался, число до
  вычислено из инкремента).
- dead_fwd2: в части и новых типах unused нет; 3 отметки сканера (Features/LoginFeature.cs:123,
  MainWindow.Duo.cs:71,74) существовали до задачи и не мои: не тронуты.
- Рефлексия по полю (пункт 6 общего брифа): grep GetField("sceneSetup…") по tests/tools не
  находит ни одного имени перенесённых полей: правок поиска по полю не требовалось.
- Способ подключения: делегаты вместо интерфейса-поверхности: класс пишет три лямбды в
  ленивом свойстве, явная реализация интерфейса добавила бы классу больше строк; группу,
  пишущую состояние класса, тип не содержит.

## Неверно или неточно

- Первая сборка упала (4 ошибки CS0246 PreGameScreen): в SceneSetupStepTexts.cs и тесте не
  хватало using DanceLab.Core.Flow (тип живёт в src/DanceLab.Core/Flow/Screens.cs).
  Исправлено, повторный прогон полный и зелёный.
- Применённые доступности в типах: ApplySceneSetupDots/Point/Ring были private в классе,
  в SceneSetupMarks стали public (их зовёт держатель), UpdateSceneSetupMetrics тоже public;
  имена, параметры и поведение прежние.

## Пропущено

- нет (третий тип по выбору диагонали не делался по брифу; часть 199 код-строк, в пределах 200).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pgs2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2301 (2290 и 11 новых фактов), отказов 0.
- `SceneSetupMarks.cs` и `SceneSetupStepTexts.cs` прочитаны целиком, добавленные строки диффа `PreGameChrome.SceneSetup.cs` прочитаны: тела групп перенесены слово в слово; блоки текста остались полями класса (их читает построение подвида `SceneSetupView`) и приходят типам конструктором; класс держит ленивые экземпляры и переходники с прежними именами, типами и доступностью.
- Замечание ведущего на будущее: конструктор `SceneSetupMarks` принимает 18 аргументов, потому что пересчёт метрик раскладывает и блоки текстов; при следующем касании этой части метрики стоит отделить от меток.
- Строки `HeadAnswer = (null, null);` в `RebuildSceneSetup` не тронуты, как требовал бриф: их снимает задача T111f4k3a.
- Размеры: `PreGameChrome.SceneSetup.cs` 279 → 199 (минус 80), `SceneSetupMarks.cs` 109, `SceneSetupStepTexts.cs` 92. Часть в норме.
- Расход: 54 вызова, около 2,15 миллиона токенов (первый прогон падал на отсутствующей директиве using, второй зелёный).
