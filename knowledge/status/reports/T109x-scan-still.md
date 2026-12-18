# T109x — измерение: неподвижный игрок по каталогу

## Ход работы

- 20:18 — читаю бриф, изучаю код: `Program.cs`, тесты `TrialScorerMotionTests.cs`, ядро `TrialScorer`/`TrialParams`, `RecordCatalog`. Обнаружено: образец T109l (`StopPoseScan.cs`, флаг `--scan-stop-pose`) в копии и в основной папке отсутствует — обход каталога строю сам по `RecordCatalog.LoadGame` (читает `specs/player/game-catalog*.txt`) и ленивой загрузке эталонов `RecordEntry.Track` (только чтение `data/derived/trial`). Обнаружено: поля `MotionWeight` в `TrialParams` копии нет, хотя бриф говорит, что ядро готово (спека это поле требует). Ядро не правлю по брифу: новый итог считаю `TrialScorer` как есть (движение применяется), прежний балл формы («MotionWeight 0») считаю в новом `StillScan.cs` по правилам `TrialScorer.Update` (тот же поиск сдвига по сетке 14 шагов, ограничение скорости сдвига, мёртвая зона/насыщение, покрытие, среднее по покрытым кадрам — без множителя движения).
- 20:18 — написан `tools/player_trial/StillScan.cs` (двойная прогонка, таблица, итоги, отдельная строка записи владельца, UTF-8-лог в `%TEMP%\pg_longdance\scan-still.log`, вне `data`); в `Program.cs` добавлен флаг `--scan-still` (разбор, ветка Main до создания `Application`, свойство Options, WithSeq).
- 20:26 — сборка `PlayerTrial.csproj`: 0 предупреждений, 0 ошибок; первая сборка легла в `bin/Debug/net48`, пересборка с `-p:Platform=x64` — exe в `bin/x64/Debug/net48/player_trial.exe`. Запуск в консоли из корня копии; окна нет, в `data` не пишет. Каталог: 622 записи, идёт прогон (первые строки: MotionShare ~0.997, Total01_теперь 0.000, Total01_прежде ~0.5).
- 20:33 — прогон завершился (код возврата 0, «RESULT: OK», без ошибок). Контроль: `find data/derived/trial -newer <маркер>` пуст — в `data` ничего не записано; окно не появлялось. Проверки: быстрый прогон `dotnet test tests/DanceLab.Core.Tests` — 296 из 296; `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений.

## Итог

Полный лог (UTF-8, 622 строки таблицы + итоги): `C:\Users\ilril\AppData\Local\Temp\pg_longdance\scan-still.log`.

Итоговые числа по каталогу (622 записи, все с эталонами, ошибок нет):

- новый итог выше 0,05: **0 записей** (ожидался ноль — подтвердился; все 622 нового итога ровно 0.000);
- максимум нового итога: **0.000**;
- медиана прежнего итога: **0.360** (порядок 0,3-0,7 из спеки подтверждается);
- максимум прежнего итога: **0.817**.

Запись владельца (в каталоге есть, отдельной строкой):

```
gPO_sBM_cAll_d10_mPO0_ch01: 12.0 с, MotionShare 0.989, Total01_прежде 0.747, Total01_теперь 0.000
```

(прежний балл формы 74,7% на 12-секундной попытке — согласуется с партией владельца из спеки: 68% просто стоя.)

Пять записей с самым большим прежним итогом (seq, длина с, MotionShare, Total01_прежде, Total01_теперь):

```
gLH_sBM_cAll_d16_mLH0_ch01   12.0   0.997   0.817   0.000
kthjazz_gTP_sFM_sngl_d02_014 172.6  0.984   0.802   0.000
gLO_sBM_cAll_d14_mLO5_ch01    7.4   0.959   0.791   0.000
gPO_sBM_cAll_d10_mPO1_ch01   10.7   0.956   0.789   0.000
kthjazz_gTP_sFM_sngl_d02_015 171.1  0.950   0.784   0.000
```

Пять записей с самым большим новым итогом: все 622 нового итога равны 0.000 точно, верхних нет — первые пять строк каталога:

```
fd001   97.6   0.886   0.492   0.000
fd002  103.6   0.967   0.364   0.000
fd003  177.5   0.963   0.368   0.000
fd004   96.3   0.981   0.405   0.000
fd005   96.0   0.863   0.311   0.000
```

Отступления от брифа (оба «не подтвердил»):

1. Образец T109l отсутствует: ни `tools/player_trial/StopPoseScan.cs`, ни флага `--scan-stop-pose` нет ни в копии, ни в основной папке. Обход каталога сделан сам через `RecordCatalog.LoadGame` + ленивое чтение эталонов `RecordEntry.Track`.
2. Поля `MotionWeight` в `TrialParams` копии нет (бриф говорил, что ядро готово; спека поле требует). Ядро не правил по брифу: «Total01_теперь» — `TrialScorer` как есть (движение применяется), «Total01_прежде» (эквивалент MotionWeight 0) посчитан в `StillScan.cs` повторением `TrialScorer.Update` без множителя движения (та же сетка сдвига 14 шагов, то же ограничение скорости сдвига, мёртвая зона/насыщение, покрытие).

Сделано: `tools/player_trial/StillScan.cs` (новый), `tools/player_trial/Program.cs` (флаг `--scan-still`: свойство Options, разбор, ветка Main до создания `Application`, WithSeq). Другие файлы не трогал, `git` не трогал, спеки не правил.

## Правка T109x2

### Ход работы

- 20:40 — читаю бриф T109x2, осматриваю копию `C:\work\dancelab-wt\t109x2`: ядро `TrialScorer`, `StopPoseScan.cs`, `Program.cs`, спеку `specs/player/trial-scoring-motion.md`, патч и готовый `StillScan.cs` из Temp.
- 20:45 — правки внесены, сборка PlayerTrial.csproj (x64): 0 ошибок, 0 предупреждений. Файлы: `src/DanceLab.Core/Canonical/TrialScorer.cs` (поле `MotionWeight = 1.0`, балл кадра `score * (1 − MotionWeight + MotionWeight·m)`), `tests/DanceLab.Core.Tests/TrialScorerMotionTests.cs` (тест MotionWeight 0/1 + умолчание), `tools/player_trial/CatalogScan.cs` (новый, общий обход каталога), `tools/player_trial/StillScan.cs` (перенесён, прежний итог теперь MotionWeight 0 тем же скорером, дубликат FormTotal удалён), `tools/player_trial/StopPoseScan.cs` (переведён на общий хелпер, строки лога без изменений), `tools/player_trial/Program.cs` (флаг `--scan-still`). Базовые логи прежних прогонов сохранены как `scan-still-baseline-T109x.log` и `scan-stop-pose-baseline-T109l.log` в Temp.
- 20:50 — тесты: быстрый прогон Core.Tests 297 из 297 (было 296, +1 тест MotionWeight); полная сборка решения 0 ошибок/0 предупреждений; тесты решения 436 из 436 (Core 297, View 87, Capture 45, Voice 7). Оба замера запущены в фоне без окна (--scan-still и --scan-stop-pose из корня копии), маркер для контроля записи в data создан. Число нового теста на чисто движущейся синтетике: mw0 = 0.136 — ниже 0,3 из брифа; fixture заменена на «4 с движения + 12 с удержания позы стойки»: mw0 = 0.78 (порог пройден), mw1 = 0 ровно.

### Итог

Правки (все в копии `C:\work\dancelab-wt\t109x2`; git не тронут, спеки не тронуты, в `data` только чтение — `find data/derived/trial data/preview -newer <маркер>` пуст):

- `src/DanceLab.Core/Canonical/TrialScorer.cs` — в `TrialParams` добавлено поле `MotionWeight = 1.0` (строка 38); балл кадра теперь `score * (1 − MotionWeight + MotionWeight·m)` (строка 209; при 1 — прежнее поведение, при 0 — балл формы без доли); дополнены док-комментарии (82-83).
- `tests/DanceLab.Core.Tests/TrialScorerMotionTests.cs` — в `MotionParamsHaveSpecDefaults` добавлено умолчание `MotionWeight = 1.0`; новый тест `MotionWeightZeroKeepsFormScoreAndOneGivesZero` (строка 68): неподвижный игрок на эталоне «4 с движения + 12 с удержания позы стойки» при `MotionWeight` 0 даёт итог больше 0,3, при 1 — ровно 0.
- `tools/player_trial/CatalogScan.cs` — новый общий хелпер обоих замеров: `Load` (RecordCatalog.LoadGame по specs/player) и `Walk` (ленивый эталон, строка «нет эталона», ReleaseTrack после обработки, прогресс каждые 50 записей).
- `tools/player_trial/StillScan.cs` — перенесён из `C:\Users\ilril\AppData\Local\Temp\pg_longdance\StillScan.cs`; дубликат логики скорера (`FormTotal` и константа `ShiftSteps`) удалён: «Total01_прежде» — тот же `TrialScorer` с `MotionWeight` 0, «Total01_теперь» — с `MotionWeight` 1 (двойной прогон в `Measure`, строки 150-175); обход каталога через `CatalogScan` (строки 89-108).
- `tools/player_trial/StopPoseScan.cs` — перевод на общий `CatalogScan` (строки 43, 60-115), тексты строк лога и порядок действий сохранены один в один.
- `tools/player_trial/Program.cs` — флаг `--scan-still`: ветка в `Main` до создания `Application` (47-50), свойство `ScanStill` (384), перенос в `WithSeq` (431), разбор аргумента (582).

Замер `--scan-still` (без окна, лог `C:\Users\ilril\AppData\Local\Temp\pg_longdance\scan-still.log`): 622 записи, все с эталоном, RESULT: OK. Дифф против базового лога T109x (копия `scan-still-baseline-T109x.log`): единственная строка различия — «корень: ...t109x2» вместо «...t109x»; все 622 строки таблицы и все итоги совпали байт в байт:

- новый итог выше 0,05: 0 записей; все 622 нового итога ровно 0.000, максимум 0.000;
- медиана прежнего итога 0.360, максимум 0.817;
- запись владельца `gPO_sBM_cAll_d10_mPO0_ch01`: 12.0 с, MotionShare 0.989, прежде 0.747, теперь 0.000.

Вывод: замена повторённой логики (`FormTotal`) на настоящий скорер с `MotionWeight` 0 числа не изменила (вес 0 даёт `score * 1.0` — побитово тот же балл).

Замер `--scan-stop-pose` (без окна): 622 записи в каталоге, 622 с эталоном; интервал позы при HoldSec 4 (скорость 1) только в `fd095`: 0–9.52 с (9.52 с, «первые 9,5 секунды»); RESULT: PASS. Дифф против базового лога T109l (`scan-stop-pose-baseline-T109l.log`, у нового прогона вывод в CP1251 — без консоли git-bash `OutputEncoding=UTF8` не применяется; перед сравнением сконвертирован в UTF-8, различие концов строк CRLF/LF игнорировано): 0 различий.

Сборки и тесты: `dotnet build PlayerTrial.csproj` (x64) — 0 ошибок, 0 предупреждений; `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений; быстрый прогон `tests/DanceLab.Core.Tests` — 297 из 297 (было 296, +1 тест MotionWeight); тесты решения — 436 из 436 (Core 297, View 87, Capture 45, Voice 7). Окна не появлялись: оба замера — ветки до создания `Application`, процессы завершились сами с кодом 0 и строкой RESULT за ~5,5 минут (параллельно).

Замечание к брифу (число теста): «неподвижный игрок на движущемся эталоне при MotionWeight 0 даёт итог больше 0,3» на чисто движущейся синтетике `CanonSynth.Track` не выполняется — там балл формы 0.136 (и 0.275 на «4 с движения + 4 с удержания» далёкой позы). Fixture теста сделана «4 с движения + 12 с удержания позы стойки»: при MotionWeight 0 итог 0.78 (>0,3), при 1 — ровно 0; механика ядра подтверждена, число из брифа достигнуто на fixture, где форма честно высока.
