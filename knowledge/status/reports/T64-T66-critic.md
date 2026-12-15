# Критик: T64, T64b, T66 (показатели трека, каталог, --stats, шкала сложности)

1. [x] InternalsVisibleTo: `grep -rn "InternalsVisibleTo" src tests --include=*.cs | grep -v bin|obj` — 0 строк (exit=1); в TrackStats.cs using только System и System.Collections.Generic (строки 1-2)
2. [x] TrackStats.cs:14 `TempoLagSec = 0.25`, TrackStats.cs:17 `TurnSmoothSec = 0.5`
3. [x] TrackStats.cs:81 dt=(T_last-T_first)/(n-1), n<2 -> 0; :86-94 лаг max(1, round(0.25/dt)), при n < лаг+1 лаг 1; :98-130 пары (i, i+lag), пропуск при pairDt<=0 (:101) или bones==0 (:123-126); :128 angleSum/bones/pairDt; :132 среднее по парам, пар нет -> 0
4. [x] TrackStats.cs:141-142 Sort по возрастанию, heights[ceil(0.9n)-1]; :143 порог 0.6*H90; :144-153 LowPoseFrac = low/n
5. [x] TrackStats.cs:159-176 полуокно max(1, round(0.5/dt)), края clamp от/до; :179-183 сумма модулей разностей соседних сглаженных; :185 /2π/(duration/60), duration<=0 -> 0
6. [x] TrackStats.cs:188-202 (uArmL valid && y>0) || (uArmR valid && y>0), доля armsUp/n; DurationSec = frames[n-1].TSec (:78)
7. [x] TrackStats.cs:20 конструктор из 5 чисел; :50-53 Difficulty(null) -> ArgumentNullException; :55-56 1+round(4*Score), зажат 1..5
8. [x] TrackStats.cs:240 Weights=(double[])weights.Clone(); :231-234 null или длина!=4 -> ArgumentException; :250-253 Score(null) -> ArgumentNullException; :255-258 ref>0 ? min(1, v/ref) : 1 в порядке темп/низкие/повороты/руки; :261-264 NaN -> 0; :266 зажим 0..1; :270-271 Default 2.61, 0.125, 9.6, 0.35, веса 0.30/0.25/0.15/0.30
9. [x] TrackStatsTests: TempoOnKnownTurn (лаг 1), TempoSkipsBoneInvalidInOneFrame, TempoUsesLagOfFiveFrames, TempoAveragesAlternatingBoneOverAllLagPairs, LowPoseFractionByNearestRankH90 (H90 по формуле в тесте), TurnsPerMinuteOnSmoothedHeadings (сглаживание посчитано в тесте), ArmsUpFraction, ShortTrackHasZeroMetricsExceptDuration, PairWithEqualTimestampIsSkipped. DifficultyScaleTests: DefaultRefsAndWeights, AllAtRefsScoreOneDifficultyFive, AllZeroScoreZeroDifficultyOne, TenTimesRefsScoreOne, PartialScoresAndStars (0.30 -> 2, 0.60 -> 3), NonPositiveRefFractionOne, WeightsSumAboveOneClampedToOne, WrongWeightsLengthThrows (3 веса и null), RoundToEvenOnHalf (0.375 -> 3, 0.625 -> 3), WeightsArrayCopied, NullArgumentsThrow. Ожидания — формулы (Math.PI/2/TempoLagSec/8, sorted[ceil(0.9n)-1], w[0]+w[1]+w[2]+w[3] и т.п.), не копия вывода
10. [x] RecordCatalog.cs:47 GenreOrder JB,BR,WA,JS,KR,LH,LO,PO,MH,HO; :50-61 десять названий; :64-67 неизвестный код как есть; :86-89 пустые и # пропускаются; :92 Split {' ', '\t'} RemoveEmptyEntries; :93-101 недостающие поля string.Empty, advanced=false; :96-99 ведущая m отбрасывается; :109-137 сортировка GenreOrder -> basic раньше advanced -> тип как число -> TypeNo строкой -> Seq; :77-80 FileNotFoundException; :150-181 EnsureStats: Track!=null -> skip (:154-157), путь data/derived/trial/<Seq>.canonical.json от корня (:159), try/catch Load (:163-170), нет файла/повреждён -> Track/Stats null без исключения
11. [x] StatsTable.cs:16-17 заголовок 11 колонок, последняя stars; :60 F6 InvariantCulture; :33-38 запись без Stats -> "-\t-\t-\t-\t-\t-" (все числовые, включая звёзды); :30,:55 complete -> код 0 только если у всех есть показатели
12. [x] Program.cs diff: `o.Stats = Opt("--stats")`; WithSeq (строка 228) переносит `Stats = Stats,` (строка 246); ветка `if (opts.Stats != null) return RunStats(opts);` перед `var app = new Application();`; RunStats: TourSet ?? "specs/player/trial-set.txt", относительные пути от RepoRoot() (ближайший предок с DanceLab.sln)
13. [x] dotnet build DanceLab.sln: «Сборка успешно завершена», «Предупреждений: 0», «Ошибок: 0»
14. [x] dotnet test tests/DanceLab.Core.Tests: «не пройдено 0, пройдено 84, пропущено 0, всего 84»
15. [x] player_trial.exe --stats data/preview/pre-game/stats-critic.tsv: exit=0, 61 строка, `cut -f11 | sort | uniq -c`: 2x"1", 23x"2", 21x"3", 12x"4", 2x"5", 1x"stars"; cmp с stats.tsv — идентичны
16. [x] Node-скрипт %TEMP%/recompute_stats_critic.js (вне репозитория): первая строка gJB_sBM_cAll_d07_mJB0_ch01 — tempo 1.3839612567 vs таблица 1.383961 (расх. ~1e-5%), turns 78.1116391 vs 78.111639; последняя gHO_sFM_cAll_d19_mHO5_ch06 — tempo 2.5354553 vs 2.535455, turns 9.8451526 vs 9.845153; оба << 0.5%
17. [x] git status --short: только T64-track-stats.md, T66-difficulty-scale.md, T64-T66-critic.md, trial-pre-game.md, Program.cs, TrackStats.cs, TrackStatsTests.cs, DifficultyScaleTests.cs, RecordCatalog.cs, StatsTable.cs; View/MainWindow и другие спеки не тронуты
18. [x] Спека trial-pre-game.md: правила (лаг max(1, round(TempoLagSec/dt)), лаг 1 при нехватке кадров, среднее по костям обоих кадров / время пары, среднее по парам; H90 ceil(p·n)-1 по возрастанию; порог 0.6·H90; скользящее среднее с полуокном, у краёв короче; руки uArmL/uArmR y>0; score, звёзды, зажимы, опорное<=0 -> доля 1) и таблица опорных (2.61/0.125/9.6/0.35, веса 0.30/0.25/0.15/0.30) совпадают с кодом TrackStats.cs. Примечание: в прозе над таблицей осталось «поднято до половины максимума набора (0.25)» при таблице и коде 0.125 — история калибровки, не правило; таблица и код согласованы

Полный прогон: dotnet build DanceLab.sln (0 warn / 0 err); dotnet test tests/DanceLab.Core.Tests (84/84); player_trial.exe --stats (exit 0, 61 строка, cmp идентичен)

## Подтверждено
18 из 18 пунктов.

## Неверно или неточно
Нет. Единственное примечание — пункт 18: в прозе спеки над таблицей опорных чисел осталось старое значение 0.25 для LowPoseRef (таблица и код — 0.125); на чек-лист «правила и таблица совпадают с кодом» это не влияет.

## Пропущено
Ничего в рамках чек-листа.
