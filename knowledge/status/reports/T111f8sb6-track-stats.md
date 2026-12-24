# T111f8sb6: дробление src/DanceLab.Core/Canonical/TrackStats.cs

Дата: 24.12.2026
Статус: в работе

## Перечень сущностей

Исходник `src/DanceLab.Core/Canonical/TrackStats.cs`, 218 строк кода, три публичных типа.

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависит от | Файл / тип |
|---|---|---|---|---|---|
| Итоговые величины (TrackStats) | Контейнер показателей + звёзды + точка входа Compute | константы TempoLagSec/TurnSmoothSec (13-17), конструктор (20-27), 5 свойств (29-42), Difficulty (44-57), Compute (59-68) | ~60 | DifficultyScale, TrackStatsCompute | TrackStats.cs / public TrackStats (без изменений) |
| Вспомогательные расчёты | Расчёт показателей по кадрам: темп с лагом, H90 и низкие позы, повороты со сглаживанием, руки вверх | ComputeCore (70-204), ~106 LOC | ~115 | CanonicalFrame, Vec3, TrackStats (константы) | TrackStatsCompute.cs / internal TrackStatsCompute |
| Шкала сложности | Опорные числа, веса, Score/Ratio/Level, Default | DifficultyScale (222-330) | ~85 | TrackStats, MetricLevel | DifficultyScale.cs / public DifficultyScale (без изменений) |
| Уровень показателя | Метки Low/Mid/High для слов карточки | MetricLevel (211-216) | ~8 | нет | MetricLevel.cs / public MetricLevel (без изменений) |

В исходном файле остаётся: TrackStats (константы, конструктор, свойства, Difficulty, Compute-делегат).
ComputeCore (~106 LOC) превышает лимит метода в 80 LOC, поэтому при переносе разбит на 4
приватных хелпера (Tempo, LowPoseFrac, TurnsPerMin, ArmsUpFrac); фрагменты перенесены слово в слово.
MetricLevel не получает отдельный тестовый файл: это перемещаемый существующий enum без логики,
он уже покрыт тестами DifficultyScaleTests (Level) и TrackStatsTests.

## Таблица размеров до/после (LOC без комментариев)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Canonical/TrackStats.cs | 218 | 39 |
| src/DanceLab.Core/Canonical/TrackStatsCompute.cs | - | 130 |
| src/DanceLab.Core/Canonical/DifficultyScale.cs | - | 70 |
| src/DanceLab.Core/Canonical/MetricLevel.cs | - | 9 |
| tests/DanceLab.Core.Tests/TrackStatsComputeTests.cs | - | 85 |

## Новые тесты

- `tests/DanceLab.Core.Tests/TrackStatsComputeTests.cs`: 6 фактов (пустой список, темп с лагом,
  низкие позы по H90, повороты со сглаживанием, руки вверх с невалидными костями, один кадр).
- База DanceLab.Core.Tests до правок: 661 passed, 2 skipped, 663 total (фоновый прогон до правок).

## Сделано

- Вынесены сущности (см. таблицу выше): `internal static TrackStatsCompute` (вспомогательные
  расчёты, TrackStatsCompute.cs), `public DifficultyScale` (DifficultyScale.cs),
  `public MetricLevel` (MetricLevel.cs). Публичные имена и сигнатуры не менялись; новый тип
  internal, тесты идут через InternalsVisibleTo (CoreTestsVisibility.cs, без правок).
- В TrackStats.cs остались итоговые величины: константы, конструктор, 5 свойств, Difficulty,
  Compute (делегирует в TrackStatsCompute.Compute).
- Проверка `bash copy_check.sh s14-trackstats t111f8sb6`: build exit 0, 0 Warning(s), 0 ошибок;
  строки Passed!: Core.Tests 667 passed / 2 skipped / 669 total; Capture.Tests 57; Voice.Tests 9
  (1 skipped); View.Tests 901; test exit 0.
- Число тестов Core.Tests: до 661 passed / 663 total, после 667 passed / 669 total: рост ровно
  на 6 новых фактов.

## Неверно или неточно

- ComputeCore перенесён не одним куском: метод был ~106 LOC, а бриф запрещает методы длиннее
  80 LOC, поэтому он разбит на 4 приватных хелпера (Tempo, LowPoseFrac, TurnsPerMin, ArmsUpFrac)
  с оркестратором Compute; фрагменты кода перенесены слово в слово, поведение не менялось.
- В шапке TrackStats.cs поправлена одна строка комментария: раньше было «шкала сложности — здесь
  же», теперь ссылка на DifficultyScale и TrackStatsCompute.
- TrackStats.cs после дробления 39 LOC, ниже «идеальной» полосы 80-180: в нём остался один
  тип-контейнер, выносить больше нечего.

## Пропущено

Нет.
