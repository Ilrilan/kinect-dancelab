# Второй контур, партия 80o

База 594ca64c, копия C:/work/dancelab-wt/c80o. HEAD копии содержит все четыре коммита партии (проверено git merge-base --is-ancestor), рабочее дерево соответствует конечному состоянию. Задачи: 1 T111f9rn1 (35132dd7), 2 T111f9rn2 (ff33c882), 3 T111f9rn4 (58dbfe1b), 4 T111f9rn5 (dd698f41). По брифу стандартные пункты 1, 2, 4, 5, 7 заменены проверками S1-S9 и rn4; остались пункт 3 (wsonly 0) и пункт 6 (разбор ведущего).

## Независимый прогон

copy_check.sh c80o t80o завершён без ошибок: t80o_build.out "build exit 0", "Build succeeded, 0 Warning(s), 0 Error(s)"; t80o_test.out "test exit 0" и четыре строки "Passed!": Core Failed 0 / Passed 1085 / Skipped 2 / Total 1087; Capture 0 / 93 / 0 / 93; Voice 0 / 22 / Skipped 1 / Total 23; View 0 / 2480 / 0 / 2480. Совпало с ожиданием брифа полностью. Замечание: t80o_test.out в смешанной кодировке, Read его не открыл ("Unsupported or binary text encoding"), декодирован во временный файл в .pm копии.

## Задача 1 T111f9rn1 (35132dd7)

1.1 S1: подтверждено. tools/player/Player.csproj строки 6-7: RootNamespace DanceLab.Player, AssemblyName player. DanceLab.sln:34: Project(...) = "Player", "tools\player\Player.csproj", идентификатор сохранён. Каталога tools/player_trial нет (ls tools | grep -i trial пусто). tools/player/bin/x64/Debug/net48/player.exe существует после моего прогона.

1.2 S2: подтверждено. git grep -n -w "PlayerTrial" -- src tools tests = 0 строк; git grep -c "namespace PlayerTrial" -- src tools tests пусто (код возврата 1).

1.3 S3: подтверждено. Все 13 старых имён таблицы А отсутствуют (git grep -w по каждому: TrialParams, TrialScorer, TrialFrameScore, TrialScoreAccumulator, TrialScore, TrialComparison, TrialComparer, TrialAttempt, TrialHistory, TrialHistoryLineParser, TrialHistoryStore, TrialStatistics, TrialSeqLookup, везде 0). Новые имена объявлены в одноимённых файлах: 12 проверок src/DanceLab.Core/Canonical/<Имя>.cs и Profiles/<Имя>.cs дают по одному объявлению; AttemptComparison объявлен в AttemptComparer.cs:6 "public sealed class AttemptComparison", что соответствует примечанию спеки "TrialComparer.cs с двумя типами -> AttemptComparer.cs".

1.4 S4: подтверждено. Все 15 старых имён членов таблицы Б отсутствуют (git grep -w по каждому, включая trialDeadSince, trialRestarts, trialRestarting, trialRestartLimitHit, WatchTrialSession, RestartTrialSessionAsync, trialParams, TrialParamsValue, TrialParamsHaveBriefDefaults: везде 0).

1.5 S7 (rn1): подтверждено с оговоркой. Имен типов, членов и пространств нет: git grep "Trial" (точный регистр) -- src tools tests = 0 строк. После исключений брифа остаётся 151 строка: комментарии с именами давно удалённых файлов изменения (trial-gesture-menu-confirmation.md 21, trial-scene-players.md 20, trial-login-no-mouse-change.md 7, trial-sound-change.md 3, trial-scene-height.md 3, trial-duel-change), шаблоны данных data/derived/trial 14, trial-regress-* 18, player_trial_regress_* 4, _trial_ 2 (SessionRecorder.cs:29,41), опция --trial и каталог вывода tools/aist_import. Вне строгого перечня брифа 6 строк тестовой инфраструктуры со словом trial: [Collection("player-trial-console")] в SceneCheckTests.cs:13 и JournalPrintTests.cs:13; префиксы временных каталогов "dancelab-trial-*-tests-" в AttemptHistoryPreviewTests.cs:18, AttemptHistoryStoreTests.cs:21, AttemptHistoryTests.Helpers.cs:16; комментарий "2 trial-history" в AttemptHistoryPreviewTests.cs:145. По смыслу это те же шаблоны имён тестовых данных; ведущий в разборе rn1 принял все остатки как комментарии и строки.

1.6 Пункт 3 (wsonly): подтверждено. cc_35132dd7.txt: "pairs 1343, same 588, wsonly 0, differs 755, unpaired 0".

1.7 Пункт 6 (разбор ведущего): подтверждено. Три файла вне плана ровно правки брифа: Player.csproj:6-7, DanceLab.sln:34, tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj:15 (ProjectReference на tools\player\Player.csproj). Арифметика ведущего сходится: name-status коммита даёт 1388 записей = 1 A (отчёт) + 808 M + 579 R (3+1+5+46+524), то есть 1387 записей git (579 R + 808 M) плюс новый файл отчёта. Прогоны подтверждены моим независимым прогоном. Неточность брифа о порядке аргументов рабочего прогона к коду не относится (принята к сведению).

## Задача 2 T111f9rn2 (ff33c882)

2.1 S5, первая часть (нет файлов с приставкой trial-): неверно. ls specs/player | grep -c "^trial-" = 1, а не 0; и на ff33c882, и на HEAD (git ls-tree) присутствует ровно один такой файл specs/player/trial-rename-change.md, сама спека изменения этой партии, оставлена по замыслу (отчёт исполнителя: "29 строк, по замыслу").

2.2 S5, вторая часть (player.md есть): подтверждено. specs/player/player.md существует, строка 1 "# Player: игрок".

2.3 S5, третья часть (ссылки на старые имена вне исторических отчётов): подтверждено с оговоркой. Ссылки на 29 переименованных имён таблицы Г вне отчётов находятся только внутри самой спеки изменения (по одному разу на имя, trial-architecture.md трижды). Остальные ссылки вне отчётов ведут на имена давно удалённых файлов изменения (trial-gesture-menu-confirmation.md, trial-scene-players.md, trial-login-no-mouse-change.md, trial-duel-change, trial-sound-change.md, trial-scene-height.md) в комментариях кода, в specs/player/sound.md (2 строки) и в knowledge/status/STATUS.md (5 строк). STATUS.md в перечне исключений брифа не назван, но его ссылки тоже на давно удалённые имена. Четыре устаревшие ссылки в spec/70-manual-tuning.md (строки 50-53 на момент rn2) к текущему HEAD исправлены: текущие строки 48-55 называют gesture-menu.md, gesture-targets.md, scene.md, pre-game.md.

2.4 S6: подтверждено. Выборочно шесть файлов из 322 (A2-genre-run, D21-facts, E1-controls, E10-follow, E11-neck, E12-debounce): в каждой паре снятая и добавленная строки отличаются только именем файла спеки (trial-set.txt -> set.txt, trial.md -> player.md, trial-pre-game.md -> pre-game.md, trial-layout-gesture.md -> layout-gesture.md, trial-dance-flow.md -> dance-flow.md, trial-gesture-menu.md -> gesture-menu.md, trial-voice-menu.md -> voice-menu.md, trial-duel.md -> duel.md); прочий текст строк совпадает.

2.5 Пункт 3 (wsonly): не применимо. В коммите 0 файлов .cs (cc_ff33c882.txt: ".cs: 0"), пары не формировались.

2.6 Пункт 6 (разбор ведущего): подтверждено. Записи коммита: 387 = 1 A + 357 M + 29 R (git show --name-status), 357 + 29 = 386 изменённых записей, как в разборе. Три ручные правки на месте: player.md:1 "# Player: игрок"; specs/player/index.md:56 строка Drill-down "| [player.md](player.md) | Игрок: одна последовательность..."; specs/player/architecture.md содержит пункт "Имена игры (T111f9, решение владельца 24.12.2026)" в разделе "Размеры и размещение" сразу после пункта "Код проверок". История чиста на коммите: git grep старых имён таблицы Г на ff33c882 -- knowledge/status пусто (код возврата 1). Находка ведущего о девяти ссылках в двух py-скриптах подтверждается состоянием на HEAD: trial- в canonical_export.py и music_speed.py = 0 (исправлено задачей rn4).

## Задача 3 T111f9rn4 (58dbfe1b)

3.1 rn4 (пути к файлу набора): подтверждено. tools/player/Startup/WindowStartup.cs:43: RecordCatalog.Load(... "specs", "player", "set.txt"); tools/player/StatsLaunch.cs:18: opts.TourSet ?? "specs/player/set.txt".

3.2 rn4 (py-скрипты и csproj): подтверждено. trial- в tools/aist_import/canonical_export.py и music_speed.py = 0; ссылки в них ведут на новые имена (specs/player/player.md, catalog.md, sound.md). tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj:14 комментарий называет tools/player.

3.3 S7 (rn4): подтверждено. Остатки те же, что в 1.5; новых не появилось: размеры всех пяти .cs до и после равны (cc_58dbfe1b.txt), test facts delta 0.

3.4 Пункт 3 (wsonly): подтверждено. cc_58dbfe1b.txt: "pairs 5, same 0, wsonly 0, differs 5, unpaired 0".

3.5 Пункт 6 (разбор ведущего): подтверждено. Коммит 9 файлов: 2 py по плану (13 замен) + 6 файлов вне плана по одной строке + отчёт (cc: files 9 changed, .cs 5). Журналы прогона подтверждены моим независимым прогоном. Неточность брифа о 15 минутах ожидания к коду не относится.

## Задача 4 T111f9rn5 (dd698f41)

4.1 S9: подтверждено. tools/player/Startup/WindowChromeSetup.cs:36: window.Title = "DanceLab: игрок (" + window.opts.Seq + ")", содержит слово «игрок», не содержит «пробный плеер». grep_ru «пробный плеер» по всем .cs, .csproj, .xaml папки tools/player: hits 0.

4.2 S7 (rn5): подтверждено. Остатки те же, что в 1.5; test facts delta 0.

4.3 Пункт 3 (wsonly): подтверждено. cc_dd698f41.txt: "pairs 13, same 12, wsonly 0, differs 1, unpaired 0".

4.4 Пункт 6 (разбор ведущего): подтверждено. Коммит 12 = 1 A (отчёт) + 11 M (.cs), как в разборе. Тестов на текст заголовка нет: git grep "DanceLab: " -- tests = 0 строк. Поиск «пробн» по tools/player даёт ровно 3 места (grep_ru hits 3: MediaFeature.cs:104, GhostLengths.cs:3, WindowSettingsState.cs:43), ни одно не «пробный плеер».

## Число тестов на всех четырёх коммитах

Подтверждено цепочкой: число фактов тестов одинаково на родителе rn1, на всех четырёх коммитах и на HEAD (3591 совпадений \[Fact\] и \[Theory\], git grep -o); test facts delta 0 во всех четырёх cc-отчётах; View = 2480 измерен моим прогоном на HEAD. Прямых прогонов тестов на каждом промежуточном коммите второй контур не делал (вне бюджета), поэтому пункт подтверждён косвенно.

## Строки MISSING

Не сформированы. Проверка слово-в-слово не запускалась ни на одном из четырёх коммитов: cc-отчёты всех четырёх дают "word-for-word check not run" (новых типов и новых файлов инструментов нет; для партии переименования стандартный пункт 4 заменён проверками S1-S9).

## Сторонние находки

1. C:/work/dancelab/.pm/commit_check.cjs падает с ENAMETOOLONG на коммите 35132dd7 (около 800 изменённых .cs в одной команде git show, строка 91 скрипта). Оригинал не менял; проверка выполнена исправленной копией C:/work/dancelab-wt/c80o/.pm/commit_check_big.cjs (пакетная нарезка diff по 40 файлов), остальной код копии скрипта без изменений.
2. C:/work/dancelab/.pm/out/t80o_test.out в смешанной кодировке, инструмент Read его не открывает; декодирован во временный файл в .pm копии.
3. Ожидание S5 брифа ("grep -c даёт 0") противоречит собственному замыслу изменения: спека изменения specs/player/trial-rename-change.md остаётся на диске, счёт равен 1.
4. В историческом отчёте knowledge/status/reports/T111f9rn4-tails.md встречается старое имя trial-set.txt: это описание выполненной самой задачей rn4 правки, а не ссылка на старый файл.

## Итог по статусам

Подтверждено: 21 пункт. Неверно или неточно: 1 пункт (2.1, счёт trial- файлов спеки равен 1, а не 0; причина по замыслу изменения). Не подтвердил: 0. Не применимо: 2 пункта (2.5 wsonly без .cs в коммите; строки MISSING не формировались). Пропущено по бюджету: 0.

Бюджет: около 39 вызовов инструментов из 70.

## Разбор ведущего (00:57 мск)

Отчёт критика принят целиком. Второй контур по задачам rn1, rn2, rn4 и rn5 пройден.

- Подтверждено 21 пункт, не применимо 2, «не подтвердил» нет. Независимый прогон в копии: сборка без предупреждений, Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Единственное «неверно» (пункт 2.1) относится к моему брифу, а не к коду: я ожидал ноль файлов спеки с приставкой `trial-`, но сама спека изменения `trial-rename-change.md` носит эту приставку по замыслу и снимается при закрытии изменения. Ожидание было сформулировано неверно.
- Проверка S7 подтверждена с той же оговоркой, что и в первом контуре: вне кода остаются комментарии с именами давно удалённых файлов изменения, шаблоны имён данных и шесть строк тестовой инфраструктуры (имя коллекции тестов `player-trial-console` и приставки временных каталогов тестов `dancelab-trial-*-tests-`). Это те же шаблоны имён данных, в перечень «вне области» они не были вписаны явно; дописываются при закрытии изменения.
- Сторонние находки: (1) мой сценарий сверки `commit_check.cjs` падает на коммите с восемьюстами файлами (слишком длинная команда); сценарий ведущего, правится ведущим, к коду игры отношения не имеет; (2) журнал тестов в смешанной кодировке, известное свойство журналов, читается командой `grep -a`; (3) противоречие в ожидании брифа разобрано выше; (4) упоминание старого имени в историческом отчёте rn4 описывает саму правку, остаётся.
- Расход: один критик, 42 вызова, около 1,88 миллиона токенов (дорого: независимый полный прогон и построчная сверка четырёх коммитов; для партий переименования дешевле проверять конечное состояние, а не каждый коммит).
