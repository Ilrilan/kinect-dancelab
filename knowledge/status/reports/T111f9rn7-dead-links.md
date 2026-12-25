# T111f9rn7: мёртвые ссылки на переименованные и слитые спеки

Дата: 2026-12-26
Копия: C:/work/dancelab-wt/rn7x (ветка rn7x, от main)
Сценарий: C:/work/dancelab/.pm/rn7_links.cjs (не меняется)
Задача: применить план замен ссылок на спеки, проверить, что код не задет.

## Ход работы

- Создан файл отчёта.
- Пробный прогон: `mode: plan; files scanned: 1909; files changed: 58, group 1 replacements: 9, group 2 replacements: 83 (by scenario number 33, by file 11, by first document 39); quoted 3`.
- Настоящий прогон: та же строка с `mode: apply`. git diff --stat: 58 files changed, 91 insertions, 91 deletions. Код (src tools tests): 56 files changed, 84 insertions, 84 deletions; документы: 2 files changed, 7/7.
- Сверка плана .pm/rn7_plan.txt:
  - Раздел `## Lines with quotes`: ровно три строки, все на ожидаемых местах. Проверено инструментом Read: specs/player/scene.md:15: строка блок-цитаты документа (замена change-spec trial-scene-change → scene-change); src/DanceLab.Core/Settings/TuningSettings.cs:9: внутри `///` XML-комментария, строковых констант рядом нет; tools/player/LoginRitualState.cs:79: замена в `//`-комментарии после `return "Question";`, сам строковый литерал "Question" не тронут.
  - Все пары «-/+» по коду (src, tools, tests) различаются только именем спеки; все изменённые места: комментарии (`///`, `//`), код и строковые литералы не задеты. Особая строка ровно одна и ожидаемая: tools/player/Startup/StartupDuoShots.cs:8, `(duel, trial-duel-change)` → `(duel)`. Оговорка: сценарий усекает строки плана по ширине (~160 знаков), хвосты длинных строк в плане не видны; компенсировано остаточными grep'ами (см. ниже).
  - Путей из запретного списка в плане нет: только specs/player/gesture-menu.md, specs/player/scene.md, src, tests, tools.
- Остатки:
  - `trial-(duel-change|scene-players|gesture-menu-confirmation|login-no-mouse-change|scene-height|sound-change)` в src/tools/tests: 0 строк.
  - Большой regex по переименованным/слитым именам в src/tools/tests: 0 строк.
  - `git grep -n "trial-" -- src tools tests`: 24 строки (.pm/rn7_left_code.txt). Группы: 3 префикса временных каталогов тестов `dancelab-trial-*-tests-` (AttemptHistoryPreviewTests.cs:18, AttemptHistoryStoreTests.cs:21, AttemptHistoryTests.Helpers.cs:16); 2 имени коллекций xunit `[Collection("player-trial-console")]` (JournalPrintTests.cs:13, SceneCheckTests.cs:13); 18 путей логов и снимков регрессии `data/preview/trial-regress-*.log/png` в tools/player/Regression (часть в строковых литералах RepoPath: живые пути файлов протоколов, не ссылки на спеки); 1 разорванный переносом комментарий со ссылкой на слитую спеку: tests/DanceLab.View.Tests/GestureSideArmFootInputTests.Helpers.cs:3-4, `specs/player/trial-gesture-menu-` + перенос строки + `confirmation.md`: сценарий не смог сопоставить из-за разрыва; правок руками не делал.
  - `git grep -c "trial-" -- specs knowledge docs AGENTS.md .agents`: 168 файлов (.pm/rn7_left_docs.txt, в нём полный список). Состав: STATUS.md (30 вхождений); сама спека изменения specs/player/trial-rename-change.md (35); 155 файлов истории в knowledge/status/reports (отчёты задач, критиков и фактов, в т.ч. facts-t111f9rn7-dead-spec-links.md: 167); 9 прочих спек specs/player по 1-2 вхождения (architecture, catalog, duel, gesture-menu, player, pre-game, replay, scene, sound); 2 заметки knowledge/zettel (dev-environment-pitfalls, general-working-rules).
- Проверка copy_check.sh rn7x rn7x: сборка exit 0, без ошибок и предупреждений. Четыре строки `Passed!`, отказов 0:
  - DanceLab.Core.Tests: Passed 1085, Skipped 2, Failed 0;
  - DanceLab.Capture.Tests: Passed 93, Skipped 0, Failed 0;
  - DanceLab.Voice.Tests: Passed 22, Skipped 1, Failed 0;
  - DanceLab.View.Tests: Passed 2497, Skipped 0, Failed 0.
- Журналы: C:/work/dancelab/.pm/out/rn7x_build.out, rn7x_test.out; артефакты задачи в C:/work/dancelab-wt/rn7x/.pm (rn7_plan.txt, rn7_apply.txt, rn7_left_a.txt, rn7_left_b.txt, rn7_left_code.txt, rn7_left_docs.txt).

## Итог

Сделано: замены задачи T111f9rn7 применены: 58 файлов, 91 замена, из них 84 в коде и 7 в документах. Остатки: 24 строки служебных имён в коде, 168 файлов документов с историческими записями. Проверка зелёная: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2497. Плюс эта правка: вручную исправлен разорванный переносом комментарий tests/DanceLab.View.Tests/GestureSideArmFootInputTests.Helpers.cs (строки 2-4), ссылка на слитую спеку заменена на живой документ specs/player/gesture-menu.md (S153-S158 теперь там), остальное без изменений.

Неверно или неточно: план замен усекает длинные строки, хвосты строк длиннее ~160 знаков в плане не видны.

Пропущено: ничего.


## Первый контур (ведущий, 02:02 мск)

- Сверка с планом: сценарий ведущего заменил 91 строку в 58 файлах: 84 в коде (`src`, `tools`, `tests`; все изменённые места в комментариях, строковые литералы не тронуты) и 7 в живых спеках (`gesture-menu.md`, `scene.md`: записи о спеках изменения, которые живут под новыми именами). Замены сверены по сводке плана: девять старых имён живых спек переведены на новые, 83 указания на шесть слитых спек изменения ведут на главный документ слияния (`trial-duel-change` и `trial-login-no-mouse-change` на `duel.md`, `trial-scene-players` и `trial-scene-height` на `scene.md`, `trial-gesture-menu-confirmation` на `gesture-menu.md`). Номера сценариев слитых спек сохранены при слиянии: диапазоны S13-S16, S17-S27, S131, S132, S133, S134, S153-S158 сверены по последнему тексту удалённых спек в истории git.
- Решение об исторических записях: десять упоминаний слитых спек изменения в шапках живых спек («change-spec ..., слит и удалён») остаются: это история редакций, а не указания читателю.
- Находка первого контура: одно имя спеки разорвано переносом строки в заголовочном комментарии `tests/DanceLab.View.Tests/GestureSideArmFootInputTests.Helpers.cs` (строки 2-4), сценарий его не увидел. Поправлено задачей T111f9rn7b (5 вызовов, около 0,06 миллиона токенов): ссылка ведёт на `specs/player/gesture-menu.md`, поиск остатка по `src`, `tools`, `tests` пуст.
- Остатки по замыслу: в коде 24 строки со словом trial служебные (три приставки временных каталогов проверок, два имени коллекций проверок, восемнадцать путей протоколов регрессий в `data/preview`); в документах 168 файлов с историческими записями (STATUS, история отчётов, сама спека изменения).
- Неточности брифов: в микро-задаче ожидание «три строки» против двух в диффе (первая строка блока не менялась); файл плана усекает длинные строки, полнота замен проверена двумя поисками остатков.
- Проверки в копии: сборка без ошибок и предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2497, отказов 0. После микро-задачи менялись только строки комментария.
- Расход: два исполнителя, 19 вызовов (14 и 5), около 0,28 миллиона токенов (0,22 и 0,06).

## Поправки формулировок (ведущий, 26.12.2026, по второму контуру партии 80u)

- Старых имён живых спек переведено восемь (два `trial-gesture-menu-change`, пять `trial-scene-change`, одно `trial-history` в комментарии проверки), а не девять: девятая строка плана была разорванная ссылка на слитую спеку, поправленная руками.
- Десять оставшихся упоминаний слитых спек изменения стоят в шапках живых спек и в строках задач их тела (`duel.md`, `gesture-menu.md`, `scene.md`); все они исторические записи «change-spec ..., слит и удалён».
- Служебных строк со словом trial в коде на коммите 23 (три приставки временных каталогов проверок, два имени коллекций, восемнадцать путей протоколов регрессий), а не 24: двадцать четвёртая была разорванной ссылкой, исправленной в том же коммите.
