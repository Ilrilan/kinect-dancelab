# T109l — измерение: поза остановки в эталонах

## Ход работы

- 20:09 — начало: бриф прочитан, копия `C:\work\dancelab-wt\t109l` на месте, `data` — ссылка на реальные данные (только чтение). Читаю код `tools/player_trial` (Program.cs, RecordCatalog.cs, TrialData.cs), спеку `specs/player/trial-dance-flow.md` и контракт `StopPoseSearch`.
- 20:14 — код готов: новый `tools/player_trial/StopPoseScan.cs` (обход `RecordCatalog.LoadGame`, ленивое `RecordEntry.Track`, `StopPoseSearch.Find` для порогов 3..7 × скорости 1/1.5/2, освобождение эталона после записи) и подключение флага `--scan-stop-pose` в `Program.cs` (свойство, разбор, диспетчер до создания Application — окно не создаётся). Вывод только в stdout, ничего в `data` не пишет.
- 20:14 — сборка `dotnet build C:/work/dancelab-wt/t109l/tools/player_trial/PlayerTrial.csproj ... -p:NuitrackNet=...`: успешно, 0 ошибок, 0 предупреждений. Первый прогон не нашёл exe по пути из брифа: сборка легла в `bin/Debug/net48` без платформенной папки; пересобрал с `-p:Platform=x64`, exe появился по пути брифа `tools/player_trial/bin/x64/Debug/net48/player_trial.exe`, сборка снова 0/0. Запущен скан с выводом в `C:\Users\ilril\AppData\Local\Temp\pg_longdance\scan-stop-pose.log`; в каталоге 622 записей (game-catalog 298 + motorica 121 + finedance 203), окно не появляется, в `data` программа только читает.
- 20:17 — прогон закончился сам, код возврата 0, `RESULT: PASS`. Лог конвертирован из cp1251 в UTF-8 тем же путём. Быстрый прогон тестов ядра в копии: `dotnet test C:/work/dancelab-wt/t109l/tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj -p:NuitrackNet=...` — пройдено 289, не пройдено 0. `git status --porcelain` копии: изменён только `tools/player_trial/Program.cs`, добавлен `tools/player_trial/StopPoseScan.cs`, остальное чисто.

## Итог

- Всего записей в игровом каталоге: **622** (game-catalog.txt 298 + game-catalog-motorica.txt 121 + game-catalog-finedance.txt 203), все 622 с эталоном `data/derived/trial/<seq>.canonical.json`, без эталона 0.
- Поза остановки в эталонах почти не встречается: при HoldSec 4 интервалы нашлись только у **1 записи из 622** — `fd095` (длительность 115.37 с), интервал **0–9.52 с трека** (дансер стоит в начале записи). Полный список «десяти самых длинных» на HoldSec 4/скорость 1 состоит из этой одной записи — длиннее интервалов нет ни у кого.
- Таблица ложных срабатываний (порог — секунды реального времени; в ячейке число записей, где есть хотя бы один интервал не короче порога; для порога Find с `StopPoseParams.HoldSec = порог`):

| Порог, с | Скорость 1 | Скорость 1.5 | Скорость 2 |
|---|---|---|---|
| 3 | 1 | 1 | 1 |
| 4 | 1 | 1 | 1 |
| 5 | 1 | 1 | 0 |
| 6 | 1 | 1 | 0 |
| 7 | 1 | 0 | 0 |

  Единственная запись во всех ячейках — та же `fd095`; при скорости 2 порог 5 с (10 с трека) и выше её интервал 9.52 с уже не проходит, при скорости 1.5 не проходит порог 7 с (10.5 с трека).
- Вывод для решения по `HoldSec`: ложных срабатываний в эталонах нет даже при пороге 3 с; единственное попадание — стояние в начале `fd095`, длиной 9.52 с трека (на скорости 2 это 4.76 с реального времени — порог 5 с реального времени его уже отсекает).
- Полный лог (1893 строки: параметры, по три строки на запись для скоростей 1/1.5/2, таблица, список): `C:\Users\ilril\AppData\Local\Temp\pg_longdance\scan-stop-pose.log` (UTF-8). Консольный вывод .NET Framework при перенаправлении пишется в cp1251 — смена `Console.OutputEncoding` в этом случае не действует, поэтому лог после прогона конвертирован в UTF-8 тем же путём.
- Код: `C:\work\dancelab-wt\t109l\tools\player_trial\StopPoseScan.cs` (новый, измерение) и `C:\work\dancelab-wt\t109l\tools\player_trial\Program.cs` (флаг `--scan-stop-pose`, диспетчер до создания Application — окно не появляется). Запуск: `cd C:/work/dancelab-wt/t109l && tools/player_trial/bin/x64/Debug/net48/player_trial.exe --scan-stop-pose`; сборка с `-p:Platform=x64` (без него exe лежит в `bin/Debug/net48`). Окно не открывалось, в `data` программа только читает.
