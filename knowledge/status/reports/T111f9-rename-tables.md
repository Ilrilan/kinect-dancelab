# T111f9: таблицы переименования (сохранены из спеки изменения)

Дата: 26.12.2026. Спека изменения `specs/player/trial-rename-change.md` слита в оригиналы и удалена при закрытии T111f9. Её таблицы «старое имя, новое имя» сохранены здесь для чтения старых отчётов и коммитов: текст таблиц перенесён без изменений из последней редакции спеки изменения.

Что сделано задачами: rn1 код (35132dd7: папка `tools/player`, проект `Player.csproj`, пространство имён `DanceLab.Player`, исполняемый файл `player.exe`, типы ядра по таблице А); rn2 документы (ff33c882: 29 файлов спеки игрока переименованы по таблице Г, ссылки заменены); rn3 проверка (сборка без предупреждений, все тесты, прогоны с окном 171 и 172, вторые контуры 80o и 80p); rn4 хвосты (58dbfe1b: пять строковых литералов кода, девять ссылок в скриптах импорта, комментарий в проекте тестов вида); rn5 имена игрока в коде (dd698f41: заголовок окна «DanceLab: игрок», двенадцать комментариев); rn6 короткие имена спек (81b64dc3: 166 файлов, 415 замен); rn7 мёртвые ссылки на слитые спеки изменения (dc0ec03b: 93 строки в 59 файлах).

Что осталось со словом trial (вне области изменения; решения ведущего по умолчанию, владелец может отменить): идентификаторы задач и имена исторических отчётов; тексты прошлых коммитов; имена на диске в `data/` и шаблоны имён в строковых литералах кода (`data/derived/trial`, `_trial_`, `player_trial_regress_*`, `trial-regress-*`, `trial-shot-*`); опция `--trial` и каталог вывода `data/derived/trial` скриптов `tools/aist_import`; служебные имена проверок (коллекция `player-trial-console` в двух файлах, приставки временных каталогов `dancelab-trial-*-tests-` в трёх файлах); исторические записи в STATUS и отчётах; записи «change-spec ..., слит и удалён» в шапках живых спек.

Вопросы владельцу (не блокируют): перенос папки игры в `src/DanceLab.Player`; имена на диске в папках данных; тексты `player.md` (строки 12, 24, 26, 115), называющие игрока пробой и оценку пробной.

## Таблицы (дословно из спеки изменения)

### Таблица А. Типы ядра, их файлы и классы тестов

| Старое имя | Новое имя | Папка файла |
|---|---|---|
| `TrialParams` | `ScoringParams` | `src/DanceLab.Core/Canonical/` |
| `TrialScorer` | `AttemptScorer` | `src/DanceLab.Core/Canonical/` |
| `TrialFrameScore` | `AttemptFrameScore` | `src/DanceLab.Core/Canonical/` |
| `TrialScoreAccumulator` | `AttemptScoreAccumulator` | `src/DanceLab.Core/Canonical/` |
| `TrialScore` | `AttemptScore` | `src/DanceLab.Core/Canonical/` |
| `TrialComparison` | `AttemptComparison` | `src/DanceLab.Core/Canonical/` |
| `TrialComparer` | `AttemptComparer` | `src/DanceLab.Core/Canonical/` |
| `TrialAttempt` | `AttemptRecord` | `src/DanceLab.Core/Profiles/` |
| `TrialHistory` | `AttemptHistory` | `src/DanceLab.Core/Profiles/` |
| `TrialHistoryLineParser` | `AttemptHistoryLineParser` | `src/DanceLab.Core/Profiles/` |
| `TrialHistoryStore` | `AttemptHistoryStore` | `src/DanceLab.Core/Profiles/` |
| `TrialStatistics` | `AttemptStatistics` | `src/DanceLab.Core/Profiles/` |
| `TrialSeqLookup` | `AttemptSeqLookup` | `src/DanceLab.Core/Profiles/` |

Файл типа получает имя типа (`TrialParams.cs` → `ScoringParams.cs`; `TrialComparer.cs` с двумя типами → `AttemptComparer.cs`). Классы тестов в `tests/DanceLab.Core.Tests/`: `Trial<Остаток>Tests` → `<Новое имя типа>Tests` (`TrialHistoryTests` в пяти файлах-частях → `AttemptHistoryTests`; `TrialParamsScoreTests` → `ScoringParamsScoreTests`; `TrialScorerInvariantTests` → `AttemptScorerInvariantTests`; `TrialScorerMotionTests` → `AttemptScorerMotionTests`; `TrialHistoryPreviewTests` → `AttemptHistoryPreviewTests`; `TrialScorerMotionTests` объявлен в двух файлах). Файлы тестов получают имена классов. Три части класса `CanonicalTests`, названные по проверяемому типу, получают новые имена типа: `CanonicalTests.TrialComparer.cs` -> `CanonicalTests.AttemptComparer.cs`, `CanonicalTests.TrialParams.cs` -> `CanonicalTests.ScoringParams.cs`, `CanonicalTests.TrialScorer.cs` -> `CanonicalTests.AttemptScorer.cs`.

Смысл новых имён: `ScoringParams` держит пороги оценки (мёртвая зона, насыщение, окно сдвига); `AttemptScore`, `AttemptScorer`, `AttemptFrameScore`, `AttemptScoreAccumulator` считают и копят оценку попытки; `AttemptComparison` и `AttemptComparer` сравнивают попытку с эталоном; `AttemptRecord` одна запись попытки в истории профиля; `AttemptHistory*`, `AttemptStatistics`, `AttemptSeqLookup` читают историю попыток профиля. Занятость новых имён проверена поиском по `src`, `tools`, `tests`: все свободны.

### Таблица Б. Члены окна и фич, тип папки игры

| Старое имя | Новое имя | Где |
|---|---|---|
| `TrialData` | `RunData` | `tools/player_trial/TrialData.cs` → `RunData.cs`; читатели `Program.cs`, `FrameScan.cs`, `ScanLaunch.cs`, `MainWindow.Startup.cs` |
| `TrialSessionWatchdog` | `AttemptSessionWatchdog` | `tools/player_trial/Features/TrialSessionWatchdog.cs` → `AttemptSessionWatchdog.cs` (тип сторожа сеанса попытки, вынесен из окна рефакторингом T111f8); читатели `MainWindow.Capture.cs`, `Features/SensorSessionController.cs` |
| `TrialDeadFps` | `AttemptDeadFps` | `tools/player_trial/Features/TrialSessionWatchdog.cs` |
| `TrialDeadSeconds` | `AttemptDeadSeconds` | там же |
| `TrialStartupGraceSec` | `AttemptStartupGraceSec` | там же |
| `TrialRestartLimit` | `AttemptRestartLimit` | там же |
| `trialDeadSince` | `attemptDeadSince` | там же |
| `trialRestarts` | `attemptRestarts` | там же |
| `trialRestarting` | `attemptRestarting` | там же |
| `trialRestartLimitHit` | `attemptRestartLimitHit` | там же |
| `WatchTrialSession` | `WatchAttemptSession` | `tools/player_trial/Features/ISensorSessionHost.cs`, `Features/SensorSessionController.cs`, `Features/TrialSessionWatchdog.cs`, `MainWindow.Capture.cs`, `MainWindow.Startup.cs` |
| `RestartTrialSessionAsync` | `RestartAttemptSessionAsync` | `tools/player_trial/Features/ISensorSessionHost.cs`, `Features/SensorSessionController.cs` |
| `trialParams` | `attemptParams` | `tools/player_trial/Features/AttemptOpsHost.cs`, `Features/AttemptOwnerHost.cs`, `Features/RecordCardLoader.cs` (свойства) |
| `TrialParams` (свойства) | `AttemptParams` | `tools/player_trial/Attempt/IAttemptHost.cs`, `Attempt/IRestartOwner.cs`, `Features/IRecordCardHost.cs`, `Startup/WindowSettingsState.cs` |
| `TrialParamsValue` | `ScoringParamsValue` | свойство помощников тестов вида: `tests/DanceLab.View.Tests/DuoAttemptRunnerTests.cs`, `RecordCardStartTests.Fakes.cs`, `RecordCardFeatureTests.Helpers.cs` |
| `TrialParamsHaveBriefDefaults` | `ScoringParamsHaveBriefDefaults` | метод теста в `tests/DanceLab.Core.Tests/CanonicalTests.TrialParams.cs` |

Свойства с именем `TrialParams` переименовываются в `AttemptParams` (а не в `ScoringParams`), чтобы имя свойства не совпадало с именем типа. Новые имена свободны (поиск по `src`, `tools`, `tests`).

Поправка 25.12.2026 (после рефакторинга главного окна, T111f8mw1-mw10): место членов в таблице сверено с кодом на 22:09. Константы и поля сторожа сеанса попытки переехали из `MainWindow.Capture.cs` в `Features/TrialSessionWatchdog.cs`; поле окна `trialParams` стало свойством `TrialParams` держателя `Startup/WindowSettingsState.cs`. Добавлены три строки: тип `TrialSessionWatchdog` (появился при выносе сторожа из окна), свойство и метод тестов.

### Таблица В. Структура

| Старое | Новое |
|---|---|
| папка `tools/player_trial/` | папка `tools/player/` |
| `tools/player_trial/PlayerTrial.csproj` | `tools/player/Player.csproj` |
| `RootNamespace` `PlayerTrial`, `AssemblyName` `player_trial` | `RootNamespace` `DanceLab.Player`, `AssemblyName` `player` |
| пространство имён `PlayerTrial` (546 объявлений: 544 в папке игры и 2 в `tests/DanceLab.View.Tests`; слово в 1137 файлах `.cs` по `src`, `tools`, `tests`; в 33 файлах псевдонимы `using X = PlayerTrial.Y`) | `DanceLab.Player` |
| `DanceLab.sln`: проект `PlayerTrial`, путь `tools\player_trial\PlayerTrial.csproj` | проект `Player`, путь `tools\player\Player.csproj` (идентификатор проекта прежний) |
| ссылка на проект в `tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj` | новый путь |
| исполняемый файл `player_trial.exe` | `player.exe` |

Пространство имён `DanceLab.Player` не занято (объявлений нет); типа с именем `Player` нет (слово встречается только как имя поля кортежа).

### Таблица Г. Файлы спеки игрока (`specs/player/`)

| Старое имя файла | Новое имя файла |
|---|---|
| `trial.md` | `player.md` |
| `trial-architecture.md` | `architecture.md` |
| `trial-architecture-change.md` | `architecture-change.md` |
| `trial-catalog.md` | `catalog.md` |
| `trial-dance-flow.md` | `dance-flow.md` |
| `trial-debug-journal.md` | `debug-journal.md` |
| `trial-debug-journal-change.md` | `debug-journal-change.md` |
| `trial-debug-journal-variants.md` | `debug-journal-variants.md` |
| `trial-duel.md` | `duel.md` |
| `trial-fullscreen.md` | `fullscreen.md` |
| `trial-gesture-menu.md` | `gesture-menu.md` |
| `trial-gesture-menu-change.md` | `gesture-menu-change.md` |
| `trial-gesture-targets.md` | `gesture-targets.md` |
| `trial-ghost-sides.md` | `ghost-sides.md` |
| `trial-history.md` | `history.md` |
| `trial-labels.md` | `labels.md` |
| `trial-layout-gesture.md` | `layout-gesture.md` |
| `trial-play-states.md` | `play-states.md` |
| `trial-pre-game.md` | `pre-game.md` |
| `trial-pregame-states.md` | `pregame-states.md` |
| `trial-reference-views.md` | `reference-views.md` |
| `trial-replay.md` | `replay.md` |
| `trial-scene.md` | `scene.md` |
| `trial-scene-change.md` | `scene-change.md` |
| `trial-scoring-motion.md` | `scoring-motion.md` |
| `trial-set.txt` | `set.txt` |
| `trial-settings.md` | `settings.md` |
| `trial-sound.md` | `sound.md` |
| `trial-voice-menu.md` | `voice-menu.md` |

Новые имена не совпадают с имеющимися в папке (`index.md`, `ui.md`, `game-catalog*.txt`, `music-pick.tsv`). Ссылки правятся везде, где они ведут на старые имена: спеки (`specs/`), база знаний (`knowledge/INDEX.md`, заметки, справочники), скиллы (`.agents/skills/`), `AGENTS.md`, `docs/`, комментарии кода, исторические отчёты (`knowledge/status/reports/`, только сами ссылки). Формы ссылок: `player/trial-X.md`, `specs/player/trial-X.md`, `trial-X.md` внутри папки.

Заголовки и описания, называющие игрока пробным: заголовок `player.md` (было «Player: пробный плеер (trial)») и строка корневого спеки в таблице Drill-down файла `index.md` получают название «Player: игрок» без слова «пробный»; остальные тексты не переписываются.

### Что остаётся со словом trial

Перечислено в «Out of scope». После изменения в коде остаются только строковые литералы шаблонов имён данных; их перечень и число приводятся в отчёте задачи rn5.
