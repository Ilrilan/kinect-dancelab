# T111f8sb8: разбивка BodyMeasures.cs на сущности

Дата: 24.12.2026
Статус: в работе

## План

- Прочитать исходный файл, составить перечень сущностей.
- Вынести сущности в новые файлы, код слово в слово.
- Новые тесты в tests/DanceLab.Core.Tests/.
- Прогон copy_check.sh, замер размеров.

## Перечень сущностей (исходник 207 строк кода)

| Сущность | Обязанность | Члены (строки) | Строк кода | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| Point3 | Точка в метрах | ctor, X/Y/Z (253-267) | 15 | нет | Profiles/Point3.cs, internal struct Point3 |
| Вспомогательные расчёты | Расстояние, середина, угол поднятия, точка сустава | Dist (219-225), ElevationDeg (227-241), Of (243-246), Mid (248-251) | 27 | Point3, ReconstructedJoint | Profiles/MeasureGeometry.cs, internal static MeasureGeometry |
| Мерки из позы | Шесть длин + высота из достроенной позы, углы рук | FromPose (54-118), ArmElevationDeg (156-179) | 60 | MeasureGeometry, Point3, BodyMeasures (HeadTopM, Invalid) | Profiles/PoseMeasures.cs, internal static PoseMeasures |
| Сравнение мерок | Медиана и среднее по замерам | Median (120-154), Mean (181-198), MedianOf (210-217) | 45 | BodyMeasures | остаётся в BodyMeasures: публичная поверхность, оперирует публичным типом; вынос потребовал бы раскрывать 7 значений и дал только индирекцию |
| Сам record BodyMeasures | Семь чисел, IsValid, конструктор | св-ва (13-39), ctor (41-52), Invalid (200-203), IsFinite (205-208) | 30 | нет | остаётся в BodyMeasures (публичный тип, поверхность не меняется) |

Публичные обёртки BodyMeasures.FromPose / ArmElevationDeg остаются с прежними сигнатурами
и делегируют в PoseMeasures. Point3 был приватным вложенным типом: новый тип internal;
у MeasureGeometry и PoseMeasures члены internal (доступ тестов открыт через
CoreTestsVisibility.cs, файл существует, правка не нужна). Другие потребители BodyMeasures
(BuildMatcher, PlayerPicker, ProfileMatcher, RitualDemo, UserProfile, ProfileStore,
RitualTracker, PersonAt) используют только публичную поверхность: правок вне брифа не требуется.

## Прогресс

- Вынесены сущности: Point3.cs, MeasureGeometry.cs, PoseMeasures.cs; BodyMeasures.cs переписан
  (публичная поверхность прежняя, FromPose и ArmElevationDeg делегируют в PoseMeasures,
  Invalid стал internal).
- Базовый прогон до правок: DanceLab.Core.Tests = 661 passed, 2 skipped, total 663.
  Новых фактов: 18 (Point3 3, MeasureGeometry 8, PoseMeasures 7); ожидаемо после: total 681.
- Размеры (строк кода, счётчик locfile.cjs): BodyMeasures 102 (было 207), Point3 15,
  MeasureGeometry 36, PoseMeasures 81; тесты: Point3Tests 26, MeasureGeometryTests 69,
  PoseMeasuresTests 112.
- Идёт прогон copy_check.sh s16-bodymeasures T111f8sb8 (сборка и все тесты решения).

## Сделано

Сущности и их файлы (код перенесён слово в слово, публичная поверхность BodyMeasures прежняя):

| Файл | Тип | Строк кода | Было |
|---|---|---|---|
| Profiles/BodyMeasures.cs | public sealed BodyMeasures (record, Median, Mean, делегирующие FromPose/ArmElevationDeg) | 102 | 207 |
| Profiles/Point3.cs | internal readonly struct Point3 (бывший приватный вложенный тип) | 15 | - |
| Profiles/MeasureGeometry.cs | internal static MeasureGeometry: Dist, ElevationDeg, Of, Mid | 36 | - |
| Profiles/PoseMeasures.cs | internal static PoseMeasures: FromPose, ArmElevationDeg (тела из BodyMeasures) | 81 | - |

Сравнение мерок (Median, Mean, MedianOf) осталось в BodyMeasures: публичные методы публичного
типа; вынос дал бы только индирекцию, см. перечень сущностей выше.

Новые тесты: Point3Tests.cs (3 факта), MeasureGeometryTests.cs (8), PoseMeasuresTests.cs (7),
итого 18 фактов.

Число тестов DanceLab.Core.Tests: до 661 passed / 2 skipped / 663 total, после
679 passed / 2 skipped / 681 total: рост ровно 18. Остальные проекты без изменений:
Capture.Tests 57, Voice.Tests 9 (1 skipped), View.Tests 901.

Проверка copy_check.sh s16-bodymeasures T111f8sb8: build exit 0 (0 ошибок, 0 предупреждений),
test exit 0, строки Passed! по всем четырём тестовым проектам (см. выше, .pm/out/T111f8sb8_*.out).

## Неверно или неточно

- Первая дописка прогресса ушла командой printf в основную папку
  C:/work/dancelab/knowledge/status/reports/T111f8sb8-body-measures.md (cd между вызовами
  терминала не сохраняется). Файл был создан этой же командой, удалён, состояние основной
  папки восстановлено; проверено: файла там больше нет. Дальше все пути абсолютные.
- Тела FromPose/ArmElevationDeg при переносе в PoseMeasures получили квалификаторы
  (BodyMeasures.HeadTopM, BodyMeasures.Invalid, MeasureGeometry.Dist и т.п.) — это разрешённые
  брифом правки обращений к членам исходного типа; Invalid сменил private на internal.

## Пропущено

нет
