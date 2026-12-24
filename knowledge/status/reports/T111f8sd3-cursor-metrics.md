# T111f8sd3: дробление tools/player_trial/CursorMetrics.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s28-cursormetrics (в частном брифе опечатка s27-cursormetrics, занята задачей s27-visibility; рабочая папка из задания: s28-cursormetrics)

## Разбор исходного файла

tools/player_trial/CursorMetrics.cs, 292 строки кода (счетчик locfile.cjs). Два типа:
CursorFrameSample (структура кадра, строки 15-64) и CursorMetrics (расчет метрик, 81-437).
CursorMetrics: 7 публичных констант, конструктор с пятью блоками (а) разметка покоя/движения,
(б) честные пары, (в) шаги, (г) размах, (д) отставание от сырого луча, 9 свойств-результатов,
LogLine, и приватная статическая математика: геометрия лучей (AzimuthDeg, ElevationDeg,
AngleBetweenDeg, WrapDegrees), скорость среднего азимута (MeanSpeedsDegPerSec,
CenteredMeanAzimuthDeg), CursorInside, Percentile. Публичная поверхность (константы,
конструктор, свойства, LogLine) и имена обоих типов сохраняются без изменений; читатели
вне файла не правятся (InternalsVisibleTo для DanceLab.View.Tests уже открыт).

## Сущности

| Имя (новое) | Файл | Обязанность | Члены (из исходного) | Зависимости |
|---|---|---|---|---|
| CursorFrameSample (сущ., перенос) | tools/player_trial/CursorFrameSample.cs | кадр жестов: секунда, рука, выданный/сырой луч, курсор, Directed | конструктор, 10 свойств, строки 15-64, ~27 строк кода | PointingHand, Vec3 |
| CursorRayGeometry (новый, internal static) | tools/player_trial/CursorRayGeometry.cs | геометрия лучей в градусах | AzimuthDeg (335-341), ElevationDeg (345-351), AngleBetweenDeg (354-365), WrapDegrees (432-436), ~30 строк кода | Vec3 |
| CursorCalmSpeed (новый, internal static) | tools/player_trial/CursorCalmSpeed.cs | скорость центрированного среднего азимута (правило разметки T111c) | MeanSpeedsDegPerSec (370-384), CenteredMeanAzimuthDeg (388-405), ~30 строк кода | CursorFrameSample, CursorMetrics.MeanWindowHalfSec, CursorRayGeometry.WrapDegrees |
| CursorHonestPairs (новый, internal static) | tools/player_trial/CursorHonestPairs.cs | флаги честных пар соседних кадров + курсор внутри экрана | Mark = блок (б) конструктора (139-167), CursorInside (409-412), ~29 строк кода | CursorFrameSample, CursorMetrics.PairMaxGapSec |
| CursorRawLag (новый, internal static) | tools/player_trial/CursorRawLag.cs | отставание выданного луча от сырого, p90 (T110h6) | P90Deg = блок (д) конструктора (246-288), ~36 строк кода | CursorFrameSample, CursorMetrics.PairMaxGapSec, CursorMetrics.RawLagSpeedDegPerSec, CursorRayGeometry, CursorPercentile, PointingHand |
| CursorPercentile (новый, internal static) | tools/player_trial/CursorPercentile.cs | персентиль списка с интерполяцией | Percentile (416-429), 13 строк кода | List<double> |
| CursorMetrics (остаток) | tools/player_trial/CursorMetrics.cs | константы, конструктор-конвейер (а)(в)(г) и вызовы новых типов, свойства, LogLine | константы (84-102), конструктор (105-289 в усеченном виде), свойства (291-315), LogLine (320-331) | все новые типы |

Остается в исходном файле: 7 констант, блоки конструктора (а) разметка CalmCount/MoveCount,
(в) шаги, (г) размах (им нужны общие массивы issuedAz/calm/honest), свойства, LogLine;
публичная поверхность прежняя.

## Сделано

(заполняется)

## Неверно или неточно

(заполняется)

## Пропущено

(заполняется)

## Ход работы

- Базовый прогон чистой копии: сборка без ошибок, все проекты зелёные; DanceLab.View.Tests 919 тестов.
- Вынесены 6 сущностей (6 новых файлов в tools/player_trial), CursorMetrics.cs переписан, код перенесён слово в слово.
- Новые тесты: 6 файлов в tests/DanceLab.View.Tests, 27 фактов суммарно. Ожидаемо 919 + 27 = 946.
- Запущена проверка copy_check.sh (сборка + все тесты).

## Размеры (строки кода, счетчик locfile.cjs)

| Файл | До | После |
|---|---|---|
| tools/player_trial/CursorMetrics.cs | 292 | 132 |
| tools/player_trial/CursorFrameSample.cs | - | 34 |
| tools/player_trial/CursorRayGeometry.cs | - | 38 |
| tools/player_trial/CursorCalmSpeed.cs | - | 38 |
| tools/player_trial/CursorHonestPairs.cs | - | 40 |
| tools/player_trial/CursorRawLag.cs | - | 51 |
| tools/player_trial/CursorPercentile.cs | - | 21 |
| tests/DanceLab.View.Tests/CursorFrameSampleTests.cs | - | 42 |
| tests/DanceLab.View.Tests/CursorRayGeometryTests.cs | - | 63 |
| tests/DanceLab.View.Tests/CursorCalmSpeedTests.cs | - | 80 |
| tests/DanceLab.View.Tests/CursorHonestPairsTests.cs | - | 90 |
| tests/DanceLab.View.Tests/CursorRawLagTests.cs | - | 84 |
| tests/DanceLab.View.Tests/CursorPercentileTests.cs | - | 40 |

Все файлы не больше 200 строк кода, CursorMetrics.cs в целевом диапазоне 80-180.

## Итог проверки

Строки Passed! (copy_check.sh t111f8sd3_after):
- Passed!  - Failed:     0, Passed:   922, Skipped:     2, Total:   924 - DanceLab.Core.Tests.dll
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll
- Passed!  - Failed:     0, Passed:    88, Skipped:     0, Total:    88 - DanceLab.Capture.Tests.dll
- Passed!  - Failed:     0, Passed:   946, Skipped:     0, Total:   946 - DanceLab.View.Tests.dll
- test exit 0, build exit 0, число строк с "error" в логе сборки: 0.

Числа тестов DanceLab.View.Tests: до 919, после 946; рост ровно на 27 новых фактов.
Прежние тесты не менялись (CursorMetricsTests.cs не тронут, 6 фактов).

## Сделано

- Файл tools/player_trial/CursorMetrics.cs (292 строки кода) разбит на 7 файлов по сущностям,
  код перенесён слово в слово; менялись только квалификация вызовов, using и шапки файлов.
- Сущности: CursorFrameSample (структура кадра, перенос без изменений), CursorRayGeometry
  (азимут, угол места, угол между лучами, приведение угла), CursorCalmSpeed (скорость
  центрированного среднего азимута), CursorHonestPairs (флаги честных пар + курсор внутри
  экрана), CursorRawLag (отставание от сырого луча, p90), CursorPercentile (персентиль).
- Новые типы internal static; публичная поверхность CursorMetrics и CursorFrameSample
  (имена, сигнатуры, константы, свойства, LogLine) не менялась; другие файлы не правились.
- Новые тесты в tests/DanceLab.View.Tests (27 фактов): CursorFrameSampleTests (3),
  CursorRayGeometryTests (6), CursorCalmSpeedTests (3), CursorHonestPairsTests (5),
  CursorRawLagTests (5), CursorPercentileTests (5).

## Неверно или неточно

- Частный бриф называет копию s27-cursormetrics; такое имя занято другой задачей
  (s27-visibility), рабочая копия из задания: s28-cursormetrics, правки только в ней.
- Честные пары: в конструкторе счёт HonestPairs заменён подсчётом флагов
  CursorHonestPairs.Mark (поведение одинаковое), блок (д) оформлен методом
  CursorRawLag.P90Deg с тем же телом; это минимальные швы переноса.

## Пропущено

- нет
