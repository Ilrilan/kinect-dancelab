# T64: показатели трека, каталог записей, --stats (S65)

- [x] A. TrackStats.cs: `src/DanceLab.Core/Canonical/TrackStats.cs`, namespace `DanceLab.Core.Canonical`, свойства и `Compute` по контракту; `Difficulty`/`DifficultyScale` не добавлены. Для теста пустого списка кадров добавлен `[assembly: InternalsVisibleTo("DanceLab.Core.Tests")]` и internal-перегруз `Compute(IReadOnlyList<CanonicalFrame>)` (публичный `Compute(CanonicalTrack)` не тронут).
- [x] B. тесты: `tests/DanceLab.Core.Tests/TrackStatsTests.cs`, 8 фактов (a-g из брифа), ожидания считаются в тестах по формулам.
- [x] C. RecordCatalog.cs: `tools/player_trial/RecordCatalog.cs`, `RecordEntry` + `RecordCatalog` (GenreOrder, GenreName, Load, EnsureStats), порядок JB, BR, WA, JS, KR, LH, LO, PO, MH, HO, basic перед advanced, тип как число, при равенстве по имени.
- [x] D. StatsTable.cs: `tools/player_trial/StatsTable.cs`, `Run(root, setPath, outPath)`, TSV InvariantCulture F6, прочерки у записей без эталона, каталог outPath создаётся.
- [x] E. Program.cs: `Options.Stats`, разбор `--stats`, перенос в `WithSeq`, ветка в `Main` до `new Application()`, `RunStats` (набор из `--tour-set`, умолчание `specs/player/trial-set.txt`, пути от корня).
- [x] F. сборка и тесты: `dotnet build DanceLab.sln` — 0 предупреждений, 0 ошибок; `dotnet test tests/DanceLab.Core.Tests` — 72 из 72 (было 64, +8 новых). Попутно чинил CS8602 (nullable в TrackStats) и xUnit2000 (порядок аргументов Assert).
- [x] G. прогон --stats: `tools/player_trial/bin/x64/Debug/net48/player_trial.exe --stats data/preview/pre-game/stats.tsv` → код возврата 0, файл 61 строка (заголовок + 60 записей, прочерков нет), порядок стилей JB, BR, WA, JS, KR, LH, LO, PO, MH, HO.

Примечания: правило спеки «у трека короче секунды все показатели, кроме длительности, равны нулю» (строка 124, пункт «Шкала») в TrackStats не реализовано — бриф не включает его в правила расчёта, тест (a) брифа противоречит ему (трек 0.5 с с ненулевым темпом); вопрос шкалы — T65. В колонке genre TSV — код стиля (LO), не русское название. Незакоммиченное изменение `specs/player/trial-pre-game.md` в рабочем дереве — правка ПМ до брифа, не моя; не тронуто.

## T64b: темп с лагом и повороты со сглаживанием
- [x] A. TrackStats.cs: убрать тестовый шов, добавить константы, темп с лагом, повороты со сглаживанием
- [x] B. тесты TrackStatsTests.cs под новые правила (a-i), без теста пустого списка
- [x] C. сборка и тесты (dotnet build DanceLab.sln, dotnet test tests/DanceLab.Core.Tests)
- [x] D. прогон player_trial.exe --stats data/preview/pre-game/stats.tsv
