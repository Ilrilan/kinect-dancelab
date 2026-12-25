# T111f9rn7: факты по мёртвым ссылкам на удалённые спеки изменения

Дата: 2026-12-26
Бриф: `C:/work/dancelab/.pm/briefs/audit/T111f9rn7-x.md`
Копия: `C:/work/dancelab-wt/x8` (только чтение, кроме этого файла отчёта)
Метод: git grep по "src tools tests specs knowledge AGENTS.md docs .agents" with pathspec exclude ":(exclude)knowledge/status/reports"; git log/read-only only.

## 1. Имена trial-* вне knowledge/status/reports

### 1а. Вхождений на имя
     37 trial-duel-change
     23 trial-gesture-menu-confirmation
     21 trial-scene-players
     13 trial-login-no-mouse-change
      9 trial-scene-change
      7 trial-architecture
      6 trial-regress-ui
      5 trial-voice-menu
      5 trial-sound
      5 trial-scene-height
      5 trial-pre-game
      5 trial-play-states
      5 trial-gesture-menu-change
      5 trial-gesture-menu
      4 trial-scene
      4 trial-regress-pregame
      4 trial-regress-media
      4 trial-regress-
      4 trial-history
      4 trial-duel
      4 trial-catalog
      3 trial-sound-change
      3 trial-regress-catalog
      3 trial-regress-capture
      3 trial-debug-journal-change
      2 trial-shot-
      2 trial-scoring-motion
      2 trial-regress-music
      2 trial-regress-duo
      2 trial-labels
      2 trial-ghost-sides
      2 trial-fullscreen
      2 trial-console
      1 trial-store-tests-
      1 trial-settings
      1 trial-set-download
      1 trial-set
      1 trial-replay
      1 trial-rename-change
      1 trial-reference-views
      1 trial-preview-tests-
      1 trial-pregame-states
      1 trial-layout-gesture
      1 trial-history-tests-
      1 trial-gesture-targets
      1 trial-gesture-menu-
      1 trial-debug-journal-variants
      1 trial-debug-journal
      1 trial-dance-flow
      1 trial-architecture-change

### 1б. Число файлов на имя
trial-scene-players 20
trial-gesture-menu-confirmation 18
trial-duel-change 17
trial-login-no-mouse-change 8
trial-scene-height 5
trial-scene-change 4
trial-regress-ui 3
trial-regress-pregame 3
trial-regress-catalog 3
trial-regress- 3
trial-history 3
trial-gesture-menu-change 3
trial-voice-menu 2
trial-sound-change 2
trial-sound 2
trial-scene 2
trial-regress-capture 2
trial-pre-game 2
trial-play-states 2
trial-labels 2
trial-ghost-sides 2
trial-gesture-menu 2
trial-fullscreen 2
trial-duel 2
trial-debug-journal-change 2
trial-console 2
trial-catalog 2
trial-architecture 2
trial-store-tests- 1
trial-shot- 1
trial-settings 1
trial-set-download 1
trial-set 1
trial-scoring-motion 1
trial-replay 1
trial-rename-change 1
trial-regress-music 1
trial-regress-media 1
trial-regress-duo 1
trial-reference-views 1
trial-preview-tests- 1
trial-pregame-states 1
trial-layout-gesture 1
trial-history-tests- 1
trial-gesture-targets 1
trial-gesture-menu- 1
trial-debug-journal-variants 1
trial-debug-journal 1
trial-dance-flow 1
trial-architecture-change 1

Total occurrences:
224

### 1в. Живые файлы с именем trial-*
specs/player/trial-rename-change.md

### 1г. Состав папки specs/player
architecture-change.md
architecture.md
catalog.md
dance-flow.md
debug-journal-change.md
debug-journal-variants.md
debug-journal.md
duel.md
fullscreen.md
game-catalog-finedance.txt
game-catalog-motorica.txt
game-catalog.txt
gesture-menu-change.md
gesture-menu.md
gesture-targets.md
ghost-sides.md
history.md
index.md
labels.md
layout-gesture.md
music-pick.tsv
play-states.md
player.md
pre-game.md
pregame-states.md
reference-views.md
replay.md
scene-change.md
scene.md
scoring-motion.md
set.txt
settings.md
sound.md
trial-rename-change.md
ui.md
voice-menu.md

## 2. История удаления по мёртвым именам (git log --all --diff-filter=D)

### 2а. Имена, чей файл существовал и был удалён

Bulk rename commit ff33c882 (2026-12-26), subject (first 200 chars): "docs(specs, knowledge): T111f9rn2: снятие слова trial с документов игры: 29 файлов спеки игрока переименованы по таблице Г (trial-architecture.md -> architecture.md, trial.md -> player.md и другие), ссылки на них заменены во всех д". Body: "(cherry picked from commit 4fbb79656ac82031305770fe09c914a3753dca6d)". Merge target per subject: rename trial-X.md -> X.md in specs/player/ (28 trial-* files deleted; live results confirmed in specs/player listing, section 1d). Names deleted in ff33c882 -> merge target file:

trial-architecture -> architecture.md; trial-architecture-change -> architecture-change.md; trial-catalog -> catalog.md; trial-dance-flow -> dance-flow.md; trial-debug-journal -> debug-journal.md; trial-debug-journal-change -> debug-journal-change.md; trial-debug-journal-variants -> debug-journal-variants.md; trial-duel -> duel.md; trial-fullscreen -> fullscreen.md; trial-gesture-menu -> gesture-menu.md; trial-gesture-menu-change -> gesture-menu-change.md; trial-gesture-targets -> gesture-targets.md; trial-ghost-sides -> ghost-sides.md; trial-history -> history.md; trial-labels -> labels.md; trial-layout-gesture -> layout-gesture.md; trial-play-states -> play-states.md; trial-pre-game -> pre-game.md; trial-pregame-states -> pregame-states.md; trial-reference-views -> reference-views.md; trial-replay -> replay.md; trial-scene -> scene.md; trial-scoring-motion -> scoring-motion.md; trial-set -> set.txt (was trial-set.txt); trial-settings -> settings.md; trial-sound -> sound.md; trial-voice-menu -> voice-menu.md.

Individual change-spec merges (subject names the merge target explicitly):

имя | deletion commit | date | merged into (per commit subject)
trial-gesture-menu-confirmation | cf3bdef2 | 2026-12-21 | trial-gesture-menu.md (= gesture-menu.md), rev 4, S153-S158
trial-scene-players | 3aac742e | 2026-12-21 | trial-scene.md (= scene.md), S131-S132
trial-scene-height | 5224899b | 2026-12-21 | trial-scene.md (S133), trial-pre-game.md (S134), trial-labels.md, trial-architecture.md
trial-scene-change | a49fc761 | 2026-12-20 (last of several create/delete cycles same day: created in 1a400b08, deleted in 3b6a23ea and a49fc761) | trial-scene.md (S124-S126), trial-gesture-menu.md, trial-labels.md; note: specs/player/gesture-menu.md:11 (rev 5 header) also says "change-spec trial-scene-change" merged 24.12.2026
trial-login-no-mouse-change | 3b6a23ea | 2026-12-20 | trial-scene.md (S122-S123), trial-gesture-menu.md, trial-duel.md
trial-duel-change | 1a400b08 | 2026-12-20 | trial-duel.md (= duel.md, Revision 2: S1, S12-S16), trial-pre-game.md (S63), trial-gesture-menu.md, trial-scene.md (S121), trial-labels.md
trial-sound-change | c5dafe7f | 2026-12-18 | trial-sound.md (= sound.md, Revision 1: S7-S13)

Note: content merges of gesture-menu-change (24.12.2026, rev 5, S152) and debug-journal-change (24.12.2026, per knowledge/status/STATUS.md:40) happened before the ff33c882 rename; their deletion commit names only the rename table ("таблица Г"), no explicit merge target in subject/body.

### 2б. Имена, которых в истории git как файлов не было

trial-regress-ui, trial-regress-pregame, trial-regress-catalog, trial-regress-capture, trial-regress-duo, trial-regress-media, trial-regress-music, bare "trial-regress-", "trial-shot-", "trial-store-tests-", "trial-preview-tests-", "trial-history-tests-", trial-console, trial-set-download, bare "trial-gesture-menu-". Nature from example lines (section 3 appendix): data/preview log/snapshot name patterns (owner data, not repo files) and C# temp-dir string literals "dancelab-trial-store-tests-" + Guid. These are not links to deleted spec files.
## 3. Формы ссылок

### 3а. Числа по формам (формы пересекаются)
F1a "name, Snnn": 8
F1b "Snnn, name": 0
F2 "player/name": 70
F3 "name.md": 86
F4 markdown link "](...name": 1
F5 bare name + delimiter: 93

### 3б. Примеры (путь, строка, фрагмент)
-- F1a:
knowledge/status/STATUS.md:trial-gesture-menu, S72
knowledge/status/STATUS.md:trial-voice-menu, S84
knowledge/status/STATUS.md:trial-pre-game, S58
knowledge/status/STATUS.md:trial-pre-game, S58
-- F1b:
-- F2:
knowledge/status/STATUS.md:r/trial-scene-players
knowledge/status/STATUS.md:r/trial-duel-change
knowledge/zettel/dev-environment-pitfalls.md:w/trial-regress-
knowledge/zettel/general-working-rules.md:w/trial-regress-
-- F3:
knowledge/status/STATUS.md:trial-scene-players.md
knowledge/status/STATUS.md:trial-gesture-menu-confirmation.md
knowledge/status/STATUS.md:trial-scene-players.md
knowledge/status/STATUS.md:trial-scene-height.md
-- F4:
specs/player/trial-rename-change.md:](trial-architecture
-- F5:
knowledge/status/STATUS.md:trial-scene)
knowledge/status/STATUS.md:trial-gesture-menu)
knowledge/status/STATUS.md:trial-voice-menu)
knowledge/status/STATUS.md:trial-pre-game)
knowledge/status/STATUS.md:trial-scene-change,
knowledge/status/STATUS.md:trial-gesture-menu-change,

### 3в. Приложение: совпадения, не являющиеся именами спек
-- trial-console:
tests/DanceLab.View.Tests/JournalPrintTests.cs:    [Collection("player-trial-console")]
tests/DanceLab.View.Tests/SceneCheckTests.cs:    [Collection("player-trial-console")]
-- trial-set-download:
specs/player/trial-rename-change.md:тов (например `E35-trial-set-download.md`);
-- trial-rename-change (only live trial- file):
specs/player/architecture.md:µРЅРёСЏ T111f9 (26f39de5; `specs/player/trial-rename-change.md`, СЃС‚
-- tracked check:
0

## 4. Номера сценариев рядом с мёртвыми именами

### 4а. Номера сценариев в строках с именем (по строкам)
-- trial-duel-change:
         5 S16
         3 S13
         3 S1
         2 S15
         1 S123
         1 S122
-- trial-scene-players:
         6 S132
         2 S131
         1 S158
         1 S157
         1 S156
         1 S155
-- trial-gesture-menu-confirmation:
         7 S153
         5 S156
         3 S158
         2 S157
         2 S155
         2 S154
-- trial-scene-change:
         3 S127
         1 S158
         1 S153
         1 S152
         1 S138
         1 S137
-- trial-login-no-mouse-change:
         3 S27
         3 S18
         3 S17
         2 S23
         1 S126
         1 S124
-- trial-scene-height:
         4 S134
         4 S133
         1 S158
         1 S157
         1 S156
         1 S155
-- trial-sound-change:
         2 S7
         2 S13
         1 S12
         1 S1
-- trial-gesture-menu-change:
         2 S152
         1 S158
         1 S153
         1 S138
         1 S137
         1 S127
-- trial-debug-journal-change:

### 40431. 041404350441044f0442044c 04410430043c044b0445 0447043004410442044b0445 043f04300440 00ab0438043c044f, 043d043e043c0435044000bb: 043d0430043b0438044704380435 043d043e043c043504400430 0432 0434043e043a0443043c0435043d04420435 0441043b0438044f043d0438044f (grep -cE "Snnn([^0-9]|$)"): presence in merge target (grep -cE "Snnn([^0-9]|$")
pairs (by count): gesture-menu-confirmation/S153=7, scene-players/S132=6, duel-change/S16=5, gesture-menu-confirmation/S156=5, scene-height/S133=4, scene-height/S134=4, scene-change/S127=3, duel-change/S13=3, duel-change/S1=3, login-no-mouse-change/S27=3 (tie S18=3, S17=3 also checked)
S153 in specs/player/gesture-menu.md: 8
S156 in specs/player/gesture-menu.md: 7
S132 in specs/player/scene.md: 7
S16 in specs/player/duel.md: 1
S13 in specs/player/duel.md: 2
S1 in specs/player/duel.md: 3
S133 in specs/player/scene.md: 6
S134 in specs/player/pre-game.md: 3
S127 in specs/player/scene.md: 15
S27 in specs/player/scene.md: 0
S27 in specs/player/duel.md: 3
S27 in specs/player/pre-game.md: 0
S18 in specs/player/scene.md: 2
S18 in specs/player/duel.md: 2
S17 in specs/player/scene.md: 0
S17 in specs/player/duel.md: 2

### 3г. Уточнение к приложению 3в (точные совпадения)
-- trial-set-download:
specs/player/trial-rename-change.md:trial-set-download
-- trial-rename-change:
specs/player/architecture.md:trial-rename-change
-- trial-console:
tests/DanceLab.View.Tests/JournalPrintTests.cs:[Collection("player-trial-console")]
tests/DanceLab.View.Tests/SceneCheckTests.cs:[Collection("player-trial-console")]

### 1д. Живые файлы trial-*
Only trial-rename-change.md is a live file (specs/player/trial-rename-change.md, tracked in git). All other trial-* names in section 1 have no live file.

## 5. Подтверждающий замер

files with >=1 match of trial-[a-z0-9-]+ (same pathspec): 85
per-file list (file | match-lines count, sorted by count):
specs/player/trial-rename-change.md:33
knowledge/status/STATUS.md:29
tools/player/PreGameChrome.Login.cs:7
specs/player/scene.md:7
tools/player/Features/LoginEntryStep.cs:5
tools/player/Regression/MediaRegression.cs:4
tools/player/LoginDuoPanelView.cs:4
tools/player/Features/GesturePosePicker.cs:4
src/DanceLab.Core/Play/DuoLoginAnswers.cs:4
tools/player/Regression/UiRegression.cs:3
tools/player/GestureController.cs:3
specs/player/gesture-menu.md:3
tools/player/Startup/StartupDuoShots.cs:2
tools/player/Regression/MusicRegression.cs:2
tools/player/Regression/DuoRegression.cs:2
tools/player/Regression/DuoLoginHeadAnswersRegression.cs:2
tools/player/Regression/DuoLoginConfirmRegression.cs:2
tools/player/Regression/CaptureRegression.cs:2
tools/player/PreGameChrome.Settings.cs:2
tools/player/LoginBlockUpdater.cs:2
tools/player/Features/WindowLoginState.cs:2
tests/DanceLab.Core.Tests/FootConfirmTests.Helpers.cs:2
tests/DanceLab.Core.Tests/AttemptHistoryPreviewTests.cs:2
specs/player/sound.md:2
specs/player/pre-game.md:2
specs/player/duel.md:2
tools/player/Regression/UiGameScreensRegression.cs:1
tools/player/Regression/PreGameRegression.cs:1
tools/player/Regression/PreGameRecordCardGesturesRegression.cs:1
tools/player/Regression/PreGameNewcomerJournalRegression.cs:1
tools/player/Regression/CatalogUi.cs:1
tools/player/Regression/CatalogRegression.cs:1
tools/player/PlayerSession.cs:1
tools/player/MainWindow.Login.cs:1
tools/player/MainWindow.Capture.cs:1
tools/player/LoginRitualState.cs:1
tools/player/Login/DuoLoginText.cs:1
tools/player/HeadAnswerTracker.cs:1
tools/player/GestureHoldState.cs:1
tools/player/Flow/FlowCoordinator.cs:1
tools/player/Features/SettingsFeature.cs:1
tools/player/Features/LoginSoloStep.cs:1
tools/player/Features/LoginFeature.cs:1
tools/player/FaceAngleReader.cs:1
tests/DanceLab.View.Tests/VoiceInputTests.cs:1
tests/DanceLab.View.Tests/SettingsSwitchesScreenTests.Pages.cs:1
tests/DanceLab.View.Tests/SceneParamsHeightScreenTests.HeightRow.cs:1
tests/DanceLab.View.Tests/SceneCheckTests.cs:1
tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs:1
tests/DanceLab.View.Tests/PlayerReturnTests.cs:1
tests/DanceLab.View.Tests/PlayerPickerWiringTests.cs:1
tests/DanceLab.View.Tests/NoButtonTests.NoButtonTableTests.cs:1
tests/DanceLab.View.Tests/LoginEntryStepTests.cs:1
tests/DanceLab.View.Tests/LoginDuoConfirmTests.ConfirmOffer.cs:1
tests/DanceLab.View.Tests/LoginDuoAnswerTests.cs:1
tests/DanceLab.View.Tests/JournalPrintTests.cs:1
tests/DanceLab.View.Tests/GestureSideArmFootInputTests.Helpers.cs:1
tests/DanceLab.View.Tests/GestureHoldTests.Press.cs:1
tests/DanceLab.View.Tests/DuoLoginTextTests.cs:1
tests/DanceLab.View.Tests/ConfirmMethodsMaskTests.Helpers.cs:1
tests/DanceLab.Core.Tests/TutorialPlanTests.cs:1
tests/DanceLab.Core.Tests/TuningSwitchesTests.cs:1
tests/DanceLab.Core.Tests/SceneHeightTests.cs:1
tests/DanceLab.Core.Tests/PlayerPickerTests.Entrance.cs:1
tests/DanceLab.Core.Tests/FootConfirmTests.Confirm.cs:1
tests/DanceLab.Core.Tests/DuoLoginAnswersTests.PlaceYes.cs:1
tests/DanceLab.Core.Tests/AttemptHistoryTests.Helpers.cs:1
tests/DanceLab.Core.Tests/AttemptHistoryStoreTests.cs:1
tests/DanceLab.Capture.Tests/FaceBindingTests.cs:1
src/DanceLab.Core/Settings/TuningSettings.cs:1
src/DanceLab.Core/Play/SlotKeeper.cs:1
src/DanceLab.Core/Play/PlayerPicker.cs:1
src/DanceLab.Core/Play/PersonAt.cs:1
src/DanceLab.Core/Play/NewcomerWatcher.cs:1
src/DanceLab.Core/Play/FrameOps.cs:1
src/DanceLab.Core/Play/EntranceSelector.cs:1
src/DanceLab.Core/Play/BuildMatcher.cs:1
src/DanceLab.Core/Gestures/FootConfirmTracker.cs:1
src/DanceLab.Core/Gestures/ConfirmMethods.cs:1
specs/player/replay.md:1
specs/player/player.md:1
specs/player/catalog.md:1
specs/player/architecture.md:1
knowledge/zettel/general-working-rules.md:1
knowledge/zettel/dev-environment-pitfalls.md:1

-- six example files named by critic (item 1.1), current counts:
specs/player/scene.md:7
tools/player/GestureController.cs:3
specs/player/gesture-menu.md:3
specs/player/sound.md:2
specs/player/pre-game.md:2
src/DanceLab.Core/Play/PersonAt.cs:1
-- critic comparison: critic-80p.md item 1.1 states 44 files at commit 81b64dc3 with alternation of the four change-spec names; the full 44-file list is not written in critic-80p.md (only the six per-file examples above). My measurement: 85 files at HEAD 96876c59 with broad pattern trial-[a-z0-9-]+ (includes log/snapshot name patterns, test temp-dir literals, and trial-rename-change.md itself). Direct list comparison impossible (different commit, different pattern, critic list incomplete); the six examples are comparable from the lines above.
-- rename-change tracked recheck (git ls-files):
0
-- snapshot note: sections 1 and 3 were measured minutes before HEAD 96876c59; commits are landing in this copy concurrently (rename-spec work in progress), so counts are a moving snapshot; section 5 is fixed at 96876c59.

## 6. Поправки и оговорки
1) The lines "rename-change tracked recheck: 0" in section 5 are an artifact of the "(^|/)...$" anchored regex check in this Git Bash session. Verified clean: git ls-files -- specs/player/trial-rename-change.md returns the path; od dump of ls-files output shows plain LF. The file IS tracked and live; sections 1e and 2 are unaffected (every other name has no file: see 1c/1d listing and section 2 add/delete history).
2) specs/player/trial-rename-change.md itself carries 33 match-lines, the largest single file in section 5: those lines quote old names inside the live rename-plan spec, not external dead links.
3) HEAD moved during the session (01082467 -> 96876c59) from concurrent tasks (T111f7f refactor, docs(status) 80o/80p commits); trial-rename-change.md was untouched by them. Sections 1/3 counts are a minutes-earlier snapshot; section 5 is fixed at 96876c59.
4) Fragment rows (bare "trial-regress-", "trial-gesture-menu-", "trial-shot-", "trial-store-tests-", "trial-preview-tests-", "trial-history-tests-") are left-edge fragments of longer strings (Cyrillic continuations in prose, data/preview log patterns, C# Guid literals), counted as separate rows in section 1.

-- 4b interpretation: token present in named merge target for all ten pairs except S27 and S17 vs scene.md (0 hits): S27 and S17 are found in duel.md (3 and 2 lines) instead, S18 in both scene.md and duel.md. Counts are line counts of token "Snnn" with non-digit boundary, any context (heading or reference), not necessarily scenario headings.

## Разбор ведущего (01:15 мск)

Факты приняты. Чтение ведущего:

- 224 вхождения 50 имён в 85 файлах (без исторических отчётов). Живой файл один: сама спека изменения `trial-rename-change.md`.
- Три разные группы. (1) Старые имена живых спек, переименованных задачей rn2 (`trial-architecture`, `trial-scene`, `trial-duel`, `trial-gesture-menu` и другие, 27 имён с вариантами): остались в комментариях кода и документах в формах, которые не покрыла задача rn6. Это недоделка того же рода: имена заменяются на новые механически, по границам слова. (2) Указания на семь спек изменения, слитых и удалённых 18-21.12.2026 (`trial-duel-change` 37, `trial-gesture-menu-confirmation` 23, `trial-scene-players` 21, `trial-login-no-mouse-change` 13, `trial-scene-change` 9, `trial-scene-height` 5, `trial-sound-change` 3): в комментариях кода это указания читателю на сценарий, их нужно перевести на живой документ по номеру сценария; в заголовках живых спек, в заметках базы знаний и в журнале состояния это исторические записи о самой спеке изменения, они остаются. Из десяти самых частых пар «имя, номер» восемь находятся в главном документе слияния, две (`S27`, `S17` у `trial-login-no-mouse-change`) живут в `duel.md`, а не в `scene.md`: замена только по имени давала бы неверные указания, номер сценария обязателен. (3) Шаблоны имён данных владельца (`trial-regress-*`, `trial-shot-*`) и литералы временных каталогов проверок: вне области изменения (имена на диске в данных не меняются), шесть строк тестовой инфраструктуры вписываются в остатки.
- Решение: задача T111f9rn7. Ведущий пишет сценарий плана: замены по границам слова для группы 1 в `src`, `tools`, `tests` и живых документах; для группы 2 в комментариях кода (`src`, `tools`, `tests`) цель выбирается по номеру сценария из перечня документов слияния, строки без номера или без подходящего документа остаются и перечисляются; исторические отчёты, журнал состояния и сама спека изменения не трогаются. Сценарий применяет исполнитель в копии; проверка: сборка, тесты, поиск остатков.
- Неточности разведки: отчёт написан по-английски (в брифе ведущий не указал язык; заголовки заменены на русские, остальной текст без изменений); одна строка файла была в чужой кодировке, перекодирована сценарий ведущего; разделы 3г и 1д стоят не по порядку; замечание о сдвиге HEAD копии с 01082467 не подтвердилось (копия создана на 96876c59, её HEAD не менялся); сверка с перечнем критика невозможна, потому что полного перечня в его отчёте нет, шесть названных им файлов совпали.

Расход: один разведчик, 22 вызова, около 0,57 миллиона токенов.
