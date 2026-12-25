# T111f8sl7: разбор tools/player_trial/PreGameChrome.SceneSetup.cs

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sl7-scenesetupview.

## Разбор исходного файла

Исходник: tools/player_trial/PreGameChrome.SceneSetup.cs, 364 строк кода (locfile).
Это partial-класс PreGameChrome : ISceneSetupView. Все его поля объявлены в PreGameChrome.cs
(править нельзя), поэтому состояние остаётся в PreGameChrome, новые типы получают зависимости
параметрами (статические помощники).

| Сущность | Члены (строки) | Строк кода | Зависимости | Новое место |
|---|---|---|---|---|
| Показ точек (кружки, подсвеченная точка, кольцо удержания) | ApplySceneSetupDots 419-437, ApplySceneSetupPoint 440-452, ApplySceneSetupRing 455-494 | ~58 | dots[], fractions, ringTrack, ring, pointsLayer, areaW/H, pointU/V/index, progress, GameStyle | tools/player_trial/SceneSetupPointMarkers.cs, тип SceneSetupPointMarkers |
| Размеры и шрифты от игровой площади | UpdateSceneSetupMetrics 368-416 | ~40 | view, frame, texts, 6 TextBlock, lowInstructionLines, topStrip, root | tools/player_trial/SceneSetupMetrics.cs, тип SceneSetupMetrics |
| Прямоугольники макета и колонки в координатах корня | SceneSetupMockRect 165-176, SceneSetupTextRect 179-190 | ~18 | sceneSetupView, sceneSetupTexts, root | tools/player_trial/SceneSetupRects.cs, тип SceneSetupRects |
| Видимость панелей по шагу | ApplySceneSetupStepVisuals 107-123 | ~14 | pair, placePanel, lowInstructions, frame, step | tools/player_trial/SceneSetupStepPanels.cs, тип SceneSetupStepPanels |

Остаётся в исходном файле (не выносится): публичная поверхность ISceneSetupView и проверки
регрессии (8 свойств, Set-методы, 30-47, 125-162, 192-242), оркестрация SetSceneSetupStep
(52-99) и RebuildSceneSetup (252-340), подсветка ступеней (344-360). Причина: их тела зовут
закрытые помощники PreGameChrome из других partial-файлов (MoveTo, SetStatusLine, SetBand,
bandButtons, contentPanel, HeadAnswer, FindBandButton, StepOfDiagonal, sceneData,
UpdateHeaderTargetTags), а состояние лежит в полях PreGameChrome.cs; вынос потребовал бы
поверхности из ~15 параметров и не был бы узким.

Ограничение: 4 новых типа на задачу. Кандидаты за пределами четырёх (полоса кнопок по стадиям
RebuildSceneSetup, тексты Set-методов, итог): в таблице «Пропущено» ниже.

## Сделано

Вынесены 4 типа (все internal static, состояние осталось в PreGameChrome, зависимости
параметрами; тела перенесены слово в слово, менялись только имена членов на параметры):

- SceneSetupPointMarkers.cs: ApplyDots, ApplyPoint, ApplyRing (показ точек шага показов).
  Nuance: вызов ApplySceneSetupRing() из конца ApplyPoint остался в обёртке PreGameChrome;
  при нулевой площади обёртка вызывает ApplyRing зря, но его внутренний предохранитель
  делает это пустым действием, видимое поведение то же.
- SceneSetupMetrics.cs: Apply (размеры и шрифты от игровой площади).
- SceneSetupRects.cs: Of (общее тело MockRect/TextRect).
- SceneSetupStepPanels.cs: Apply (видимость пары, панели места, инструкции по шагу).

Новые тесты (tests/DanceLab.View.Tests, без окна, WPF через StaRunner):
SceneSetupPointMarkersTests.cs (6 фактов), SceneSetupRectsTests.cs (3),
SceneSetupMetricsTests.cs (6), SceneSetupStepPanelsTests.cs (5). Всего 20 новых фактов.

Размеры (locfile, строк кода), до и после:

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/PreGameChrome.SceneSetup.cs | 364 | 263 |
| tools/player_trial/SceneSetupPointMarkers.cs | 0 | 81 |
| tools/player_trial/SceneSetupRects.cs | 0 | 20 |
| tools/player_trial/SceneSetupMetrics.cs | 0 | 40 |
| tools/player_trial/SceneSetupStepPanels.cs | 0 | 25 |
| tests/DanceLab.View.Tests/SceneSetupPointMarkersTests.cs | 0 | 100 |
| tests/DanceLab.View.Tests/SceneSetupRectsTests.cs | 0 | 64 |
| tests/DanceLab.View.Tests/SceneSetupMetricsTests.cs | 0 | 114 |
| tests/DanceLab.View.Tests/SceneSetupStepPanelsTests.cs | 0 | 86 |

Проверка copy_check (прогон 1, метка t111f8sl7): сборка упала, 2 ошибки, обе в новых тестах:
- SceneSetupMetricsTests.cs: пропущен using PlayerTrial; (CS0103): добавлен;
- SceneSetupPointMarkersTests.cs: xUnit2013, Assert.Equal(1, Segments.Count) заменён на
  Assert.Single (анализатор xunit считает это ошибкой).
Прогон 2 (метка t111f8sl7b): сборка без ошибок (build exit 0), но в DanceLab.View.Tests
1 упавший тест из 1587: мой SceneSetupStepPanelsTests.Apply_AccuracyLow_ShowsLowInstructionsOnly.
Причина: неверное ожидание в новом тесте, не код. По исходному телу ApplySceneSetupStepVisuals
пара «макет + колонка» скрыта только на Points и Place, на AccuracyLow она видна (без рамки
макета). Ожидание теста исправлено на код оригинала (пар Visible).
Прогон 3 (метка t111f8sl7c): сборка без ошибок и предупреждений (build exit 0, error: 0),
строки проверки:

- Passed! - Failed: 0, Passed: 1050, Skipped: 2 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 93, Skipped: 0 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 22, Skipped: 1 - DanceLab.Voice.Tests.dll
- Passed! - Failed: 0, Passed: 1587, Skipped: 0 - DanceLab.View.Tests.dll

Число тестов DanceLab.View.Tests: было 1567, стало 1587, выросло ровно на 20 новых фактов.
Остальные проекты не изменились.

### Ответ на вопрос «необходимо ли?» для остатка 263 строк

Остаток: публичная поверхность ISceneSetupView (8 свойств и 12 Set-методов с телами),
оркестрация SetSceneSetupStep (перенос текстов MoveTo, SetStatusLine, перестроение полосы),
RebuildSceneSetup (полоса кнопок по стадиям: Couple со SetBand, bandButtons, FindBandButton,
Targets, BandItem, DiagonalSteps, StepOfDiagonal, sceneData, contentPanel, HeadAnswer),
подсветка ступеней и 8 строк свойств регрессии. Всё это держится на закрытых членах
PreGameChrome из других partial-файлов, а состояние (шаг, выбранная ступень, тексты
регрессии) лежит в полях PreGameChrome.cs, которые нельзя оставить неиспользуемыми
(предупреждения считаются ошибками). Вынос потребовал бы поверхность из ~15 параметров или
правки чужих файлов, то есть не был бы «изолированной частью с узкой поверхностью». Дробить
дальше механически, по порядку файла, противоречит правилу владельца.

## Неверно или неточно

(заполняется)

## Пропущено

Ограничение 4 типа на задачу исчерпано. Остальные сущности исходника, для следующего шага
цепочки (номера строк по исходной версии файла):

| Сущность | Члены (строки) | Строк кода | Почему осталась |
|---|---|---|---|
| Полоса кнопок по стадиям | RebuildSceneSetup 252-340, ApplySetupDiagonalHighlight 344-351, SelectSetupDiagonalStep 356-360 | ~85 | ~11 зависимостей от закрытых членов PreGameChrome из других partial (SetBand, bandButtons, FindBandButton, Targets, BandItem, DiagonalSteps, StepOfDiagonal, sceneData, contentPanel, HeadAnswer, selectedSetupDiagonal): поверхность не узкая |
| Тексты стадий | SetSceneSetupHint 125-129, SetSceneSetupCounter 131-138, SetSceneSetupPassLine 140-145, SetSceneSetupResult 192-197, SetSceneSetupPlaceHint 202-208, SetSceneSetupStatus 219-232 | ~35 | тела пишут и поля регрессии PreGameChrome, их нельзя бросить неиспользуемыми; имя SceneSetupTexts уже занято типом tools/player_trial/SceneSetup/SceneSetupTexts.cs |
| Оркестрация шага | SetSceneSetupStep 52-99 | ~40 | зовёт MoveTo, SetStatusLine, UpdateHeaderTargetTags, CurrentScreen, RebuildSceneSetup из других частей partial-класса |
| Итог (шаг Done) | ветка Done в RebuildSceneSetup, поле sceneSetupDoneButton | ~5 | поле читается в PreGameChrome.Navigation.cs:162, кусок мелкий для отдельного типа |

Больше пропущенного нет: проверка пройдена с третьего прогона, исходный файл 263 строк
кода (см. обоснование «необходимо ли?» выше).
