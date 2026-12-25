# T111f8sl30: разбор tools/player_trial/PreGameChrome.SceneSetup.cs на сущности

Дата: 25.12.2026. Исполнитель: implementer (GLM-5.3-Flash).

Ход работы: разбор файла, вынос сущностей, тесты, проверка.

## Разбор исходного файла

Исходник: tools/player_trial/PreGameChrome.SceneSetup.cs, 291 строк кода (locfile).
Partial-класс PreGameChrome : ISceneSetupView. После T111f8sl7 в файле остались: публичная
поверхность ISceneSetupView, оркестрация шага, полоса кнопок по стадиям и тонкие пересылки
к помощникам sl7; в конце файла блок перенесённых полей с пометкой T111f8pg (строки 383-446,
не трогается по брифу). Поля состояния теперь объявлены в этом файле, но тело класса держится
на закрытых членах других partial-файлов (MoveTo, SetStatusLine, SetBand, bandButtons,
contentPanel, HeadAnswer, FindBandButton, StepOfDiagonal, sceneData, CurrentScreen,
UpdateHeaderTargetTags).

| Сущность (порядок файла) | Члены (строки) | Строк кода | Зависимости | Новое место и имя типа |
|---|---|---|---|---|
| Формат счётчика точек «N из M» | SetSceneSetupCounter 119-126 (тело 121-124) | ~4 | нет (чистая функция, инвариантная культура) | tools/player_trial/SceneSetupCounterText.cs, тип SceneSetupCounterText |
| Границы значений шага показов | SetSceneSetupHold 136-140 (тело 138), SetSceneSetupPoint 143-150 (тела 145-147) | ~5 | SceneSetupTargetFractions (параметр), Math | tools/player_trial/SceneSetupPointSelection.cs, тип SceneSetupPointSelection |
| Маршрут строки состояния | SetSceneSetupStatus 191-204 (условие 193) | ~1 | SceneSetupStep | tools/player_trial/SceneSetupStatusRoute.cs, тип SceneSetupStatusRoute |
| Полоса ступеней диагонали | RebuildSceneSetup, ветка Diagonal 255-273 (пункты 255-264, подсветка 269-273), ApplySetupDiagonalHighlight 316-323 | ~14 | BandItem, CommandKind, Targets, DiagonalSteps, setupDiagonalSteps (параметры), CultureInfo | tools/player_trial/SceneSetupDiagonalBand.cs, тип SceneSetupDiagonalBand |

Остаётся в исходном файле: публичная поверхность ISceneSetupView (8 свойств регрессии 34-51,
181-186, Set-методы), оркестрация SetSceneSetupStep 52-103 (MoveTo, SetStatusLine,
UpdateHeaderTargetTags, CurrentScreen, RebuildSceneSetup из других частей partial), тонкие
пересылки к помощникам sl7 (ApplySceneSetupStepVisuals 107-111, SceneSetupMockRect 151-156,
SceneSetupTextRect 157-162, UpdateSceneSetupMetrics 340-357, ApplySceneSetupDots 360-364,
ApplySceneSetupPoint 367-372, ApplySceneSetupRing 375-381), WPF-часть RebuildSceneSetup
224-312 (contentPanel, HeadAnswer, SetBand, FindBandButton, bandButtons, StepOfDiagonal,
sceneData), ResetSetupDiagonal 207-214, SelectSetupDiagonalStep 328-332 и блок полей
T111f8pg 383-446.

## Сделано

Вынесены 4 типа (все internal static, состояние осталось в PreGameChrome, зависимости
параметрами; тела перенесены слово в слово, менялись только обращения к членам на параметры):

- SceneSetupCounterFormat.cs: Of (текст счётчика точек «N из M»). Имя типа не
  SceneSetupCounterText: в PreGameChrome есть свойство регрессии с этим именем, имя члена
  частичного класса затеняет имя типа (на прогоне 2 CS1061 string.Of).
- SceneSetupPointSelection.cs: Select (номер точки 0..count-1 и доли U/V по порядку долей),
  ClampProgress (доля удержания 0..1).
- SceneSetupStatusRoute.cs: ToPointLine (маршрут строки состояния: подпись шага показов или
  строка подсказки). SceneSetupStep: вложенный enum PreGameChrome, в новом типе имя
  квалифицированное.
- SceneSetupDiagonalBand.cs: Items (кнопки ступеней с целями SceneSetup.DiagonalStep:шаг,
  затем «Дальше ›», запоминание ступеней в порядке кнопок), IsSelected (подсветка по
  запомненным значениям). Дублировавшееся сравнение ступеней из RebuildSceneSetup и
  ApplySetupDiagonalHighlight сведено к одному методу.

Новые тесты (tests/DanceLab.View.Tests, без окна, чистые функции): SceneSetupCounterFormatTests.cs
(3 факта), SceneSetupPointSelectionTests.cs (6), SceneSetupStatusRouteTests.cs (3),
SceneSetupDiagonalBandTests.cs (6). Всего 18 новых фактов.

Проверка copy_check (прогон 3, метка t111f8sl30c): сборка без ошибок и предупреждений
(build exit 0, 0 Warning(s), 0 Error(s)), строки проверки:

- Passed!  - Failed: 0, Passed: 1075, Skipped: 2 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 93, Skipped: 0 - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 22, Skipped: 1 - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 2040, Skipped: 0 - DanceLab.View.Tests.dll (net48)

Число тестов DanceLab.View.Tests: до задачи в копии 2022 (2040 после минус 18 новых фактов;
существующие тесты не менялись), стало 2040, выросло ровно на 18 новых фактов. Остальные
проекты не изменились.

dead_fwd2 по исходному файлу после выноса: unused forwarders 0, строки пересылок не удалялись.

Размеры (locfile, строк кода), до и после:

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/PreGameChrome.SceneSetup.cs | 291 | 279 |
| tools/player_trial/SceneSetupCounterFormat.cs | 0 | 13 |
| tools/player_trial/SceneSetupPointSelection.cs | 0 | 16 |
| tools/player_trial/SceneSetupStatusRoute.cs | 0 | 10 |
| tools/player_trial/SceneSetupDiagonalBand.cs | 0 | 26 |
| tests/DanceLab.View.Tests/SceneSetupCounterFormatTests.cs | 0 | 23 |
| tests/DanceLab.View.Tests/SceneSetupPointSelectionTests.cs | 0 | 48 |
| tests/DanceLab.View.Tests/SceneSetupStatusRouteTests.cs | 0 | 23 |
| tests/DanceLab.View.Tests/SceneSetupDiagonalBandTests.cs | 0 | 61 |

### Ответ на вопрос «необходимо ли?» для остатка 279 строк

Остаток: публичная поверхность ISceneSetupView (свойства регрессии 34-51 и 181-186,
Set-методы), оркестрация SetSceneSetupStep (52-103: MoveTo, SetStatusLine,
UpdateHeaderTargetTags, CurrentScreen, RebuildSceneSetup: закрытые члены других частей
partial-класса), WPF-часть RebuildSceneSetup (224-312: contentPanel, HeadAnswer, SetBand,
FindBandButton, bandButtons, StepOfDiagonal, sceneData), ResetSetupDiagonal,
SelectSetupDiagonalStep, тонкие пересылки к помощникам sl7 (StepPanels, Rects, Metrics,
PointMarkers, вместе около 45 строк) и блок перенесённых полей T111f8pg (около 50 строк,
по брифу не трогается). Всё перечисленное держится на закрытых членах PreGameChrome из
других partial-файлов; вынос потребовал бы поверхности из ~15 параметров или правки чужих
файлов, то есть не был бы «изолированной частью с узкой поверхностью». Оставшиеся 279 строк:
необходимо.

### Для следующего шага цепочки

Ограничение 4 типа на задачу исчерпано. Кандидаты остатка (строки по текущему файлу):

| Сущность | Члены (строки) | Строк кода | Почему осталась |
|---|---|---|---|
| Оркестрация шага | SetSceneSetupStep 52-103 | ~40 | MoveTo, SetStatusLine, UpdateHeaderTargetTags, CurrentScreen, RebuildSceneSetup: закрытые члены других partial |
| Ветки полосы Ready/Retry/AccuracyLow/Done | RebuildSceneSetup, ветки 280-305 | ~15 | SetBand и FindBandButton: члены окна; ветки по 3-5 строк, отдельной сущности не образуют |
| Тексты Set-методов | SetSceneSetupHint 113-117, SetSceneSetupPassLine 127-133, SetSceneSetupResult 163-169, SetSceneSetupPlaceHint 174-180 | ~25 | пишут поля регрессии и TextBlock окна; шаблон «поле + TextBlock + видимость», вынос был бы механическим |

## Неверно или неточно

- Прогон 1 (t111f8sl30): 2 ошибки сборки: в SceneSetupStatusRoute имя SceneSetupStep без
  квалификатора (вложенный enum PreGameChrome, CS0246). Исправлено квалификатором
  PreGameChrome.SceneSetupStep.
- Прогон 2 (t111f8sl30b): 5 ошибок: в SceneSetupDiagonalBand не хватало using
  DanceLab.Core.Flow (CS0103 CommandKind и Targets); имя SceneSetupCounterText затенено
  свойством регрессии PreGameChrome.SceneSetupCounterText (CS1061 string.Of). Исправлено:
  using добавлен, тип и файлы теста переименованы в SceneSetupCounterFormat (имя проверено
  grep по tools, src, tests до создания).
- Внешнего базового числа тестов View.Tests для этой копии нет (соседние прогоны цепочки в
  .pm/out без строки View.Tests), поэтому «до задачи 2022» выведено арифметически: 2040
  после минус 18 новых фактов, существующие тесты не менялись.

## Пропущено

Нет: четыре сущности по порядку файла вынесены, тесты зелёные, проверка пройдена с третьего
прогона, dead_fwd2 чистый.

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 429 непустых строк старого файла не найдено дословно 14, все объяснены заменой на четыре новых помощника (текст счётчика, границы номера точки и доли удержания, маршрут строки состояния, пункты полосы ступеней и подсветка). Подсветка полосы передаёт значение выбранной ступени аргументом: перед построением полосы выбор ступени всегда заполнен (пустому присваивается ступень по умолчанию несколькими строками выше), поэтому поведение то же. Поверхность класса прежняя. Числа тестов в копии: Core 1075 (2 пропуска), View 2040 (рост на 18), Capture 93, Voice 22 (1 пропуск), отказов 0. Пустых пересылок нет. Разбор слабый: остаток 279 строк кода, вынесено 12; остаток держится на закрытых членах соседних частей, добирается видами-частями (экран своим классом вместе с полями).

Расход: один исполнитель, 59 вызовов, около 1,68 миллиона токенов, 22 минуты.
