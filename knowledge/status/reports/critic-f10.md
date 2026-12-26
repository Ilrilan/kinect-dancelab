# Critic f10 (T111f10: слово «проба» уходит из кода игры)

Дата: 2026-12-26. Проверяемая копия: C:/work/dancelab-wt/f10 (незакоммиченные правки исполнителя).
Инструменты: grep по копии, скрипт .pm/critic_subs_check.cjs в копии, node hits_compact.cjs (первый запуск ошибочно шёл по основной папке из-за cwd, повторён изнутри копии; файлы .pm/out/critic_* в копии), git diff/numstat/status (только чтение), независимый прогон bash /c/work/dancelab/.pm/copy_check.sh f10 f10cc.

| Пункт | Вердикт | Чем подтверждено |
| --- | --- | --- |
| 1 | подтверждено | DebugPanelView.cs:122 `_modeBox.Items.Add("Игра");`; SensorSessionController.cs:50 `"Режим игры: "`, :198 `"Идёт игра: "`; MainWindow.ModeView.cs:100 `"Режим игры: "`; WindowStartupDirect.cs:38 `"Идёт игра: "` (grep по копии, .pm/out/critic_grep.txt). Других строковых литералов с именем игры «проба» в tools/player нет: скан остатков critic_leftovers.txt по 1693 файлам даёт только комментарии, «пробел» и смыслы вне имени игры |
| 2 | подтверждено | MainWindowModeViewTests.cs:170 содержит `"Режим игры: "`. Grep «проба» (без регистра) по tests/, tools/player/Regression, tools/player/Shots: только RecordTests.cs:22,67 (строка «проба», разрешена перечнем п.6) и комментарий GestureControllerJournalTests.cs:207 (смысл отбора значения, файл из перечня). Прежних надписей («Проба», «Режим пробы», «Идёт проба») нет |
| 3 | подтверждено | git diff --numstat: files=33 added=49 deleted=49. Untracked ровно один: knowledge/status/reports/T111f10-proba-removed.md (отчёт, не код). Множество изменённых файлов совпадает со списком f10_subs.json: subfiles=33, changed=33, only_in_subs=0, only_in_changed=0 (скрипт .pm/critic_subs_check.cjs в копии) |
| 4 | не подтвердил (37 из 40 троек точны) | Все 40 троек: «было» = 0. «Станет» равен ожидаемому в 37. Три исключения (слово «станет» уже встречалось в файле до правки, замены сами применены, дифф это показывает): UiModeSwitcher.cs «Игре» now=5 exp=3 и «Игра» now=3 exp=2 (дифф: ровно 5 заменённых строк, 15,24,46,62,81); canonical_export.py «игры» now=9 exp=4 (дифф: ровно 4 заменённых строки, 15,26,726,836) |
| 5 | не подтвердил (буквальному критерию не соответствуют 3 строки; логику не меняет ни одна) | Дифф (critic_diff.txt, -U0): все + строки, кроме шести разрешённых надписей (5 надписей п.1 и строка теста MainWindowModeViewTests.cs:170), комментарии или докстринги, кроме трёх: UiModeSwitcher.cs:162 (код `host.ResetModeBox();` в минусовой строке идентичен, изменён только хвостовой комментарий), tools/voice_probe/Program.cs:116 (строка вывода `Line("voice_probe - проверка голосовых команд ...")`, замена t40 из списка), canonical_export.py:836 (строковый литерал в main(), замена t28). Строки py 15, 26, 726 внутри докстрингов: пары тройных кавычек 1-108, 710-732. Управления потоком и вычислений дифф не трогает |
| 6 | не подтвердил (5 вхождений вне перечня) | Скан pat_proba_allforms по 1693 файлам (critic_leftovers.txt, 54 строки). Вне перечня: tools/player/GhostLengths.cs:3 «пробные доли длины ноги» (строчная «п», заменой «Пробные доли» не покрыта); tools/player/Startup/WindowSettingsState.cs:43 «пробные пороги оценки (DeadZone 0.3...)»; tools/player/Features/MediaFeature.cs:104 «замер минимальным пробником»; tools/aist_import/music_speed.py:5 «окно пробы играет»; tests/DanceLab.View.Tests/SceneSetupSolverTests.cs:124 «пробы центра сброшены». Остальное в перечне: NuitrackPump.cs:28, «пробел», глаголы (в т.ч. «Попробуй» AnswerTextRulesTests.cs:36, форма вне трёх названных), смысл отбора в названных файлах, RecordTests.cs:22,67. Строка AdvisorCheck.cs из перечня в хитах не встретилась |
| 7 | подтверждено | copy_check.sh f10 f10cc: build exit 0, строк warning/error в f10cc_build.out нет; тесты: Core Passed 1085 Skipped 2 Failed 0, Capture Passed 93 Failed 0, Voice Passed 22 Skipped 1 Failed 0, View Passed 2502 Failed 0, test exit 0 (f10cc_test.out) |
| 8 | не подтвердил | Отчёт исполнителя существует. Секций четыре (Ход работы, Сделано, Не подтвердил или отступил, Пропущено), а не три. Числа по п.3 совпадают (33 файла, 40 троек, 49 замен, новых код-файлов нет). Чисел полного прогона по п.7 в отчёте нет: только точечные прогоны (view 10, view 6, core 28, все Failed 0), им ожидание п.7 не противоречит |

## Итог независимого прогона

bash /c/work/dancelab/.pm/copy_check.sh f10 f10cc: сборка без ошибок и предупреждений (build exit 0), тесты все Passed, Failed 0: Core 1085 (Skipped 2), Capture 93, Voice 22 (Skipped 1), View 2502, test exit 0. Совпало с ожиданием брифа.

## Замечание к методике

Подсчёт «станет» в п.4 считает вхождения строки в весь файл, поэтому перевыполняется там, где слово уже было. Сам факт применения замен подтверждён диффом (число заменённых строк совпадает с троек).

Расход: 17 вызовов инструментов.
