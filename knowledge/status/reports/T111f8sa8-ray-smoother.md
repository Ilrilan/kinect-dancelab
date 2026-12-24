# T111f8sa8: дробление src/DanceLab.Core/Gestures/RaySmoother.cs

Дата: 24.12.2026. Исполнитель: implementer. Копия: C:/work/dancelab-wt/s8-raysmoother.

## Разбор исходного файла

Исходник: src/DanceLab.Core/Gestures/RaySmoother.cs, 354 строк кода. В файле уже 8 изолированных
типов (один файл держит их вместе); дробление = каждому типу свой файл, код переносится слово в слово,
пространство имён DanceLab.Core.Gestures сохраняется, публичная поверхность не меняется.

| Тип (строки исходника) | Обязанность | Члены | Зависимости | Файл после дробления |
|---|---|---|---|---|
| OneEuroFilter (7-72) | Одномерный фильтр One Euro | ctor, Started, Reset, Filter (43-64), Alpha (66-71) | System (Math) | Gestures/OneEuroFilter.cs |
| RaySample (74-96) | Отфильтрованные значения луча на кадре | ctor, AzimuthDeg, ElevationDeg, Origin, LengthM | Vec3 (DanceLab.Core.Scene) | Gestures/RaySample.cs |
| RaySmoother (98-172) | One Euro по азимуту (с разворотом скачков 180), углу, началу и длине луча | 6 фильтров и _azimuthUnwrapped (106-112), Started, Reset, Filter (142-171) | OneEuroFilter, RaySample, Vec3 | остаётся Gestures/RaySmoother.cs |
| FrozenRay (174-192) | Выданное заморозкой направление на кадре | ctor, AzimuthDeg, ElevationDeg, Origin | Vec3 | Gestures/FrozenRay.cs |
| CursorFreeze (194-285) | Заморозка выданного направления с полосой; в покое подтягивание со шагом | поля (203-208), ctor, Reset, Feed 4-арг (226-229), Feed 6-арг (238-284) | FrozenRay, Vec3, System | Gestures/CursorFreeze.cs |
| CursorCalm (287-378) | Покой курсора: вход по скорости, выход по выдержке или отставанию | поля (299-307), ctor, Calm, Reset, Feed (337-377) | System (Math) | Gestures/CursorCalm.cs |
| StillDetection (380-407) | Признак остановки и точка остановки на кадре | ctor, Still, 4 свойства точки | Vec3 | Gestures/StillDetection.cs |
| StillPointDetector (409-520) | Остановка луча, среднее направления по окну остановки | поля (424-431), ctor, Reset, Feed (453-503), HistPoint (505-519) | StillDetection, Vec3, System, Collections.Generic | Gestures/StillPointDetector.cs |

В исходном файле остаётся: только класс RaySmoother (заморозка, покой и точка остановки уже
самостоятельные типы со своим состоянием, их держать вместе причин нет).

Пользователи типов: src/DanceLab.Core/Gestures/GestureTracker.cs, тесты GestureCalmTests.cs;
namespace прежний, поэтому правки за пределами этих файлов не нужны. Тесты этих типов сегодня
живут в GestureCalmTests.cs через GestureTracker и напрямую; прежние тесты не трогаются.

## Ход работы

- 24.12.2026: разбор выполнен, сущности вынесены (8 файлов в src/DanceLab.Core/Gestures/, код
  перенесён слово в слово, менялись только usings, шапка файла и объявление типа).
- 24.12.2026: добавлены тесты OneEuroFilterTests (6 фактов), CursorFreezeTests (7), CursorCalmTests (6),
  StillPointDetectorTests (5), всего 24 факта. Прежние тесты не менялись.
- 24.12.2026: запуск проверки copy_check.sh s8-raysmoother sa8.

## Размеры (счётчик locfile.cjs, код без комментариев)

| Файл | До | После |
|---|---|---|
| Gestures/RaySmoother.cs | 354 | 60 |
| Gestures/OneEuroFilter.cs (новый) | - | 51 |
| Gestures/RaySample.cs (новый) | - | 18 |
| Gestures/FrozenRay.cs (новый) | - | 16 |
| Gestures/CursorFreeze.cs (новый) | - | 68 |
| Gestures/CursorCalm.cs (новый) | - | 69 |
| Gestures/StillDetection.cs (новый) | - | 21 |
| Gestures/StillPointDetector.cs (новый) | - | 80 |
| Tests/OneEuroFilterTests.cs (новый) | - | 74 |
| Tests/CursorFreezeTests.cs (новый) | - | 83 |
| Tests/CursorCalmTests.cs (новый) | - | 67 |
| Tests/StillPointDetectorTests.cs (новый) | - | 96 |

Базовое число тестов DanceLab.Core.Tests до задачи: 567 фактов + 28 InlineData = 595 тестов.
Ожидается после задачи: 595 + 24 = 619.

## Итог проверки

`bash /c/work/dancelab/.pm/copy_check.sh s8-raysmoother sa8`, второй прогон:

- сборка решения: build exit 0 (предупреждения считаются ошибками, значит их нет);
- DanceLab.Core.Tests: `Passed!  - Failed:     0, Passed:   618, Skipped:     2, Total:   620`
- DanceLab.Capture.Tests: `Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57`
- DanceLab.Voice.Tests: `Passed!  - Failed:     0, Passed:     9, Skipped:     1, Total:    10`
- DanceLab.View.Tests: `Passed!  - Failed:     0, Passed:   901, Skipped:     0, Total:   901`
- test exit 0.

Числа тестов DanceLab.Core.Tests: до 597 (567 фактов + 2 факта с Skip + 28 InlineData), после
620: рост ровно на 23 новых факта (6 + 7 + 5 + 5). Первый прогон: 1 упавший факт
CursorFreezeTests.Feed_Calm_PullLimitedByStep из-за арифметической ошибки в ожидании теста
(шаг подтягивания ограничен pullStepDeg: 0 -> 2 -> 4, а не 3,6); ожидание исправлено, продуктивный
код не менялся, второй прогон зелёный.

## Итог (три секции)

Сделано:
- 8 типов из RaySmoother.cs разнесены по своим файлам (таблица и путь выше), код слово в слово,
  публичная поверхность и namespace прежние, другие файлы не правились (GestureTracker и прежние
  тесты собрались без правок).
- Новые тесты: OneEuroFilterTests 6 фактов, CursorFreezeTests 7, CursorCalmTests 5,
  StillPointDetectorTests 5 (итого 23), все детерминированные, расчёт порогов по формуле фильтра.
- Проверка: сборка без ошибок и предупреждений, все тесты зелёные, рост тестов ровно на новые факты.
- Исходный файл после дробления 60 строк кода, лимит 200 соблюдён везде (16-96).

Неверно или неточно:
- Первый факт прогона был красным из-за моего неверного ожидания в тесте (не продуктивного кода),
  исправлено и перепрогнано; деталей упавшего теста в коротком выводе copy_check нет, имя найдено
  в /c/work/dancelab/.pm/out/sa8_test.out.

Пропущено: нет.
