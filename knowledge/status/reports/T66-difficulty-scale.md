# T66: шкала сложности (S65)

- [x] A. DifficultyScale и TrackStats.Difficulty
- [x] B. тесты
- [x] C. StatsTable: колонка stars
- [x] D. сборка и тесты (dotnet build: 0 пред./0 ош.; dotnet test: 84/84)
- [x] E. прогон --stats и распределение звёзд (--stats: код 0, 61 строка; звёзды 2/23/21/12/2 — как в спеке)

## Итог (2026-12-15)

- A: `src/DanceLab.Core/Canonical/TrackStats.cs` — публичный конструктор, метод
  `Difficulty(DifficultyScale)` (1 + round(4·score), зажим 1..5), класс
  `DifficultyScale` (копия весов, доля 1 при неположительном опорном, зажим 0..1,
  NaN — нуль, `Default` 2.61/0.125/9.6/0.35, веса 0.30/0.25/0.15/0.30).
- B: `tests/DanceLab.Core.Tests/DifficultyScaleTests.cs` — 11 тестов (пункты a-j
  из брифа + null-аргументы).
- C: `tools/player_trial/StatsTable.cs` — колонка `stars`, прочерк у записи без
  показателей.
- D: `dotnet build DanceLab.sln` — 0 предупреждений, 0 ошибок;
  `dotnet test tests/DanceLab.Core.Tests` — 84 пройдено, 0 не пройдено.
- E: `--stats data/preview/pre-game/stats.tsv` — код возврата 0, 61 строка,
  распределение звёзд 2/23/21/12/2 (от одной к пяти), как в спеке.
