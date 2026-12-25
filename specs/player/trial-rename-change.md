# Изменение: снятие слова trial с имён игрока (T111f9)

> Status: scenarios
> Revision of: [trial-architecture.md](trial-architecture.md) (строка задачи T111f9), [index.md](index.md), [trial.md](trial.md)

Приставка trial появилась на старте, когда игрок был пробным, и осталась в именах, хотя игра давно настоящая: имя обещает пробу, а по нему живёт игра. Решение владельца 24.12.2026: «убирай конечно этот триал. врет же, ставь в план» (журнал решений, Д22). Изменение только переименовывает: папку игры, проект, исполняемый файл, пространство имён, типы ядра, члены окна и фич, файлы спеки игрока и ссылки на них. Поведение игры, форматы данных и содержание спек не меняются. Факты для таблиц: [facts-t111f9-rename.md](../../knowledge/status/reports/facts-t111f9-rename.md).

Решения ведущего по умолчанию (владелец может отменить): папка игры остаётся в `tools/`; имена на диске в папках данных не меняются.

## Вопросы владельцу (не блокируют: пока решено по умолчанию, владелец может отменить)

- [ ] Перенос папки игры в `src/DanceLab.Player`, куда её зовут решения Д4 и Д5. По умолчанию не делается: перенос отдельным изменением, когда по спеке появятся Studio и Player как разные приложения.
- [ ] Имена на диске в папках данных: `data/derived/trial`, часть `_trial_` в именах каталогов записей сессий, каталоги прогонов `player_trial_regress_*` и файлы `trial-regress-*`, `trial-shot-*` в `data/preview`. По умолчанию не меняются: это данные владельца, а шаблоны имён читает код.

---

## Scenarios (изменения)

**S1.** Исполняемый файл игры называется `player.exe` и собирается из проекта `tools/player/Player.csproj`; в решении проект назван `Player`.

**S2.** Все типы папки игры объявлены в пространстве имён `DanceLab.Player`; слова `PlayerTrial` в коде нет.

**S3.** Типы ядра, их файлы и классы тестов носят имена из таблицы А; сигнатуры и поведение прежние, все тесты зелёные.

**S4.** Члены окна и фич, названные словом trial, носят имена из таблицы Б; сигнатуры и поведение прежние.

**S5.** Файлы спеки игрока не имеют приставки `trial-`, корневой спека игрока называется `player.md` (таблица Г); заголовки, называющие игрока пробным, переписаны; ссылки во всех спеках, базе знаний, скиллах, описании репозитория и комментариях кода ведут на новые имена.

**S6.** В исторических отчётах исправлены только ссылки на переименованные файлы спеки; остальной текст отчётов прежний.

**S7.** После изменения поиск по `src`, `tools` и `tests` не находит слова trial в именах типов, членов, пространств имён и путях, кроме строковых литералов из перечня «вне области».

**S8.** После изменения сборка без ошибок и предупреждений, все тесты зелёные, полный прогон с окном по шести наборам без отказов и без расхождений с базелью строк переходов.

### Out of scope

- идентификаторы задач (`T111f9` и прочие) и имена исторических отчётов (например `E35-trial-set-download.md`);
- тексты прошлых коммитов;
- имена на диске в `data/` и шаблоны имён в строковых литералах кода: `data/derived/trial`, `_trial_`, `player_trial_regress_*`, `trial-regress-*`, `trial-shot-*`;
- скрипты импорта датасетов (`tools/aist_import`): опция `--trial` и каталог вывода по умолчанию `data/derived/trial`; жанр industrial словом trial не является;
- содержание спек, кроме заголовков, называющих игрока пробным, и строки таблицы Drill-down в `index.md`, описывающей корневой спека;
- перенос папки игры в `src/`.

---

## Contract (дельта)

Правило замены: имена заменяются целиком по границам слова (регулярное выражение с `\b`), с учётом регистра; пути заменяются как строки. Порядок задач: rn1 и rn2 (идентификаторы), rn3 (структура), rn4 (документы и ссылки), rn5 (проверка). Задачи rn1-rn4 идут строго по очереди: каждая следующая копия создаётся от основной ветки после слияния предыдущей.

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

Файл типа получает имя типа (`TrialParams.cs` → `ScoringParams.cs`; `TrialComparer.cs` с двумя типами → `AttemptComparer.cs`). Классы тестов в `tests/DanceLab.Core.Tests/`: `Trial<Остаток>Tests` → `<Новое имя типа>Tests` (`TrialHistoryTests` в пяти файлах-частях → `AttemptHistoryTests`; `TrialParamsScoreTests` → `ScoringParamsScoreTests`; `TrialScorerInvariantTests` → `AttemptScorerInvariantTests`; `TrialScorerMotionTests` → `AttemptScorerMotionTests`; `TrialHistoryPreviewTests` → `AttemptHistoryPreviewTests`; `TrialScorerMotionTests` объявлен в двух файлах). Файлы тестов получают имена классов.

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

---

## Tasks

_(добавляется при переходе в `realisation`)_

- [ ] rn1. Таблица А: типы ядра, файлы, классы тестов. Один исполнитель, замены скриптом по границам слова, `git mv` файлов; сборка решения, тесты ядра и тесты окна.
- [ ] rn2. Таблица Б: члены окна и фич, тип `RunData`.
- [ ] rn3. Таблица В: папка, проект, решение, пространство имён.
- [ ] rn4. Таблица Г и ссылки: файлы спеки, база знаний, скиллы, описание репозитория, комментарии кода, ссылки в отчётах; правило имён (папка `tools/player`, пространство имён `DanceLab.Player`, исполняемый файл `player`) записывается в `architecture.md`.
- [ ] rn5. Проверка: сборка без ошибок и предупреждений, все тесты, поиск остатков слова по `src`, `tools`, `tests` (S7), полный прогон с окном по шести наборам (S8), второй контур критика; изменение вливается в оригиналы, этот файл удаляется, владельцу сообщаются новые имена папки и исполняемого файла.

---

_По завершении: смержить в оригинал, поднять `Revision`, удалить этот файл._
