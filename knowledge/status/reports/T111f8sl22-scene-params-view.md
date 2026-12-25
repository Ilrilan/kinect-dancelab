# T111f8sl22: tools/player_trial/PreGameChrome.SceneParams.cs

Дата: 25.12.2026
Статус: в работе

## Перечень сущностей

Исходник: tools/player_trial/PreGameChrome.SceneParams.cs, 487 строк кода (до правки).
Блок перенесённых полей после разделителя T111f8pg (643-662) не трогается по брифу.

| N | Часть (строки файла) | Обязанность | LOC | Зависимости | Решение |
|---|---|---|---|---|---|
| 1 | ApplySceneFieldColumns (58-84) | колонки поля сцены в рамке | ~20 | StripMath, root, LayoutHeight | остаётся: зовут RebuildSceneCheck и UpdateGridMetrics из других файлов; кандидат следующих шагов |
| 2 | RebuildSceneParams (91-167) | сборка экрана параметров | ~65 | поля окна, HeadAnswer, SetBand, SetStatusLine, SceneSetupRequested | остаётся: оркестратор над многими членами окна; кандидат следующих шагов |
| 3 | Консты границ (169-171), StepSensorHeight (279-303), StepOfDiagonal (365-376) | чистый расчёт ступени высоты сенсора и ступени диагонали | ~30 | ничего (чистые функции) | ВЫНЕСЕНО: SceneParamStepMath |
| 4 | BuildSceneParamsBand (212-275) | список кнопок полосы + обвязка состояния и подсветка | ~55 | SetBand, FindBandButton, поля | список кнопок ВЫНЕСЕН: SceneParamsBandItems; обвязка состояния и подсветка осталась |
| 5 | SetMeasuredSensorHeight (307-310), ApplyHeightHighlight (313-321), RenderSensorHeightRow (325-352) | измеренная высота, подсветка «по сенсору», тексты строки высоты | ~40 | WPF TextBlock, поля | остаётся: состояние и WPF; кандидат следующих шагов |
| 6 | SceneKnown (355-363) | есть ли данные сцены | ~9 | sceneData | остаётся |
| 7 | SelectDiagonalStep, OpenHeightBand, StepSensorHeightDown/Up, SelectHeightBySensor, ShowDiagonalBand, HasSceneParamsChoice (390-435) | internal-команды таблицы переходов | ~35 | поля | остаётся: сигнатуры не менять по брифу |
| 8 | SceneParamRows (438-530) + PointM (532-538) | тексты строк таблицы, формат точки | ~90 | SceneSettings, FloorInfo, ScreenPlane, Vec3 | ВЫНЕСЕНО: SceneParamRowTexts |
| 9 | BuildSceneParamsBlock (544-589) | WPF-блок таблицы | ~40 | GameStyle, WPF Grid | остаётся: WPF-постройка с членами окна; кандидат следующих шагов |
| 10 | SceneParamsBlockWidth (593-604) + FitSceneParamsFonts (610-640) | ширина блока и подбор шрифта | ~35 | StripMath, root, ApplyTableFonts | ВЫНЕСЕНО: SceneParamsFontFit |
| 11 | Поля после T111f8pg (643-662) | состояние экрана | ~15 | - | не трогается по брифу |

Первые четыре сущности (по кандидатам брифа): SceneParamStepMath, SceneParamRowTexts,
SceneParamsFontFit, SceneParamsBandItems. Остальные части (1, 2, 5, 6, 7, 9, 11) остаются
в исходном файле, описаны выше для следующих шагов цепочки.

## Сделано

Вынесены первые четыре сущности (по кандидатам брифа), код перенесён слово в слово,
публичные и внутренние имена и сигнатуры PreGameChrome не менялись, обвязка состояния
осталась в исходном файле тонкими обёртками:

| Новый файл | Тип | Обязанность | Методы |
|---|---|---|---|
| tools/player_trial/SceneParamStepMath.cs | internal static class SceneParamStepMath | чистый расчёт ступени высоты сенсора (границы 0,80-2,00 м, шаг 1 см) и ступени диагонали | NextSensorHeight, DiagonalStepOf |
| tools/player_trial/SceneParamRowTexts.cs | internal static class SceneParamRowTexts | тексты строк таблицы параметров (имя/значение/пометка) и формат точки | Build, PointM |
| tools/player_trial/SceneParamsFontFit.cs | internal static class SceneParamsFontFit | ширина блока таблицы по слотам StripMath и подбор шрифта блоков по ширине | BlockWidth, Fit |
| tools/player_trial/SceneParamsBandItems.cs | internal static class SceneParamsBandItems | список кнопок полосы по режиму (диагональ/высота) с целями таблицы переходов | Build |

Обёртки в исходнике сохраняют прежние имена и сигнатуры: StepSensorHeight, StepOfDiagonal
(зовут её ещё PreGameChrome.cs:1347), SceneParamRows, PointM, SceneParamsBlockWidth,
FitSceneParamsFonts, BuildSceneParamsBand. Консты SensorHeightMinM/MaxM переехали в
SceneParamStepMath (использовались только в StepSensorHeight), SensorHeightRowName осталась
в исходнике (нужна BuildSceneParamsBlock) и передаётся в Build параметром. Имена типов и
файлов проверены поиском перед созданием: заняты не были.

Таблица размеров (строк кода, счётчиком проекта):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.SceneParams.cs | 487 | 338 |
| tools/player_trial/SceneParamStepMath.cs | - | 43 |
| tools/player_trial/SceneParamRowTexts.cs | - | 99 |
| tools/player_trial/SceneParamsFontFit.cs | - | 41 |
| tools/player_trial/SceneParamsBandItems.cs | - | 35 |
| tests/DanceLab.View.Tests/SceneParamStepMathTests.cs | - | 36 |
| tests/DanceLab.View.Tests/SceneParamRowTextsTests.cs | - | 58 |
| tests/DanceLab.View.Tests/SceneParamsFontFitTests.cs | - | 71 |
| tests/DanceLab.View.Tests/SceneParamsBandItemsTests.cs | - | 47 |

Новые тесты (xunit, без окна; WPF-часть через StaRunner): 4 + 5 + 4 + 4 = 17 фактов.
Прежние тесты не менялись. Проверка copy_check (второй прогон, после исправления ниже):

- build exit 0, test exit 0
- `Passed!  - Failed:     0, Passed:  1804, Skipped:     0, Total:  1804 - DanceLab.View.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:  1065, Skipped:     2, Total:  1067 - DanceLab.Core.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)`

Число тестов DanceLab.View.Tests: было 1787, стало 1804, дельта ровно 17 новых фактов;
в остальных проектах дельта 0.

Исходный файл остался 338 строк кода (выше 200). Ответ на «необходимо ли?»: остаток: 
обвязка состояния окна и WPF-постройка, которые не переносятся чистым переносом: RebuildSceneParams
(~65) трогает HeadAnswer/SetBand/SetStatusLine/SceneSetupRequested/contentPanel; BuildSceneParamsBlock
(~40) красит поля sensorHeightValueText/MarkText через GameStyle; BuildSceneParamsBand-обвязка
(~40) зовёт SetBand и FindBandButton; RenderSensorHeightRow/ApplyHeightHighlight (~35): WPF
TextBlock; регрессионная поверхность свойств и internal-команд (~60) и блок полей после
T111f8pg (~20) закреплены брифом. Их вынос требует отдельного решения о типе-держателе
состояния: это следующие шаги цепочки, список в таблице сущностей выше.

## Неверно или неточно

Первый прогон copy_check: сборка упала с CS1503 в SceneParamStepMathTests.cs(39-40):
DiagonalStepOf возвращает double?, и Assert.Equal(значение, double?, 12) выбрал перегрузку
с компаратором Func вместо перегрузки с точностью. Исправлено: сравнение через
GetValueOrDefault() (случаи промаха и так покрыты Assert.Null). Повторный прогон прошёл
полностью зелёным, см. «Сделано».

## Пропущено

Нет: четыре сущности вынесены, тесты написаны, сборка и все тесты зелёные. Остаток исходного
файла (338 строк кода) и следующие кандидаты описаны в таблице сущностей для продолжения
цепочки. Статус файла: задача выполнена 25.12.2026.
