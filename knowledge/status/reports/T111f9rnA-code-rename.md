# T111f9rnA: снятие слова trial с имён игры, часть 1 (код)

Дата: 26.12.2026
Копия: C:/work/dancelab-wt/rnA-code, ветка rnA-code

## Сделано

- Перенесено git mv: 33 файла и папка игры. Папка tools/player_trial -> tools/player,
  PlayerTrial.csproj -> Player.csproj, 6 файлов в src/DanceLab.Core/Canonical/,
  6 файлов в src/DanceLab.Core/Profiles/, TrialData.cs -> RunData.cs,
  TrialSessionWatchdog.cs -> AttemptSessionWatchdog.cs, 18 тестовых файлов
  в tests/DanceLab.Core.Tests/ по списку брифа. Все команды git mv прошли без ошибок.
- Пробный прогон скрипта (.pm/rn_dry.txt), последняя строка:
  DRY mode cs, files scanned 1717, files 1384, replacements 3306, report lines 2613.
  LIT 0. MISSING ровно четыре строки, все со словом text: tools/player_trial,
  PlayerTrial.csproj, player_trial.exe, trial-debug-journal-variants.md.
  Совпало с ожиданием ведущего (files scanned 1717, files 1384, replacements около 3300).
- Рабочий прогон --apply (.pm/rn_apply.txt), последняя строка:
  APPLIED mode cs, files scanned 1717, files 1384, replacements 3306, report lines 2613.
  Совпала с пробным прогоном, кроме слова APPLIED вместо DRY.
- Три правки руками:
  1. tools/player/Player.csproj: RootNamespace PlayerTrial -> DanceLab.Player,
     AssemblyName player_trial -> player.
  2. DanceLab.sln: строка проекта игры -> = "Player", "tools\player\Player.csproj"
     (тип проекта и идентификатор в фигурных скобках не тронуты).
  3. tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj: ProjectReference
     -> ..\..\tools\player\Player.csproj.
- Остатки слова trial в .cs (src, tools, tests), полный список из .pm/rn_left.txt:
      2 _trial_
      1 player_trial_regress_duo
      1 player_trial_regress_history
      1 player_trial_regress_preview_history
      1 player_trial_regress_ui_history
    547 trial
      1 trial_
  Только слово trial в нижнем регистре (комментарии и строки) и шаблоны имён данных
  из перечня "вне области". Имён типов, членов и пространств имён со словом Trial нет.
- Полная проверка (bash /c/work/dancelab/.pm/copy_check.sh rnA-code rnA):
  сборка 0 Warning(s), 0 Error(s), build exit 0, test exit 0. Четыре строки Passed!:
    Core:    Passed! - Failed: 0, Passed: 1085, Skipped: 2, Total: 1087 (DanceLab.Core.Tests)
    Capture: Passed! - Failed: 0, Passed: 93,   Skipped: 0, Total: 93   (DanceLab.Capture.Tests)
    Voice:   Passed! - Failed: 0, Passed: 22,   Skipped: 1, Total: 23   (DanceLab.Voice.Tests)
    View:    Passed! - Failed: 0, Passed: 2480, Skipped: 0, Total: 2480 (DanceLab.View.Tests)
  Числа тестов совпали с ожидаемыми. player.exe есть в
  tools/player/bin/x64/Debug/net48/.
- git status самопроверки: 1388 записей (1384 изменённых файлов скриптом,
  33 перенесённых, новый файл отчёта).

## Неверно или неточно

- Первая попытка рабочего прогона с порядком аргументов "скрипт --apply план"
  упала: скрипт воспринял --apply как путь плана (ENOENT) и ничего не применил.
  Повтор с порядком "скрипт план --apply" прошёл, результат совпал с пробным
  прогоном. В брифе команда была записана как "та же команда с --apply", точный
  порядок аргументов не указан. Других отклонений нет.

## Пропущено

Нет.


## Первый контур (ведущий, 23:10 мск)

- Сверка с планом: 1387 изменённых записей, 1384 файла совпадают с планом ровно (старый текст после плана равен новому). Три записи вне плана (`tools/player/Player.csproj`, `DanceLab.sln`, `tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj`) отличаются ровно правками брифа: две строки проекта (`RootNamespace`, `AssemblyName`), строка проекта игры в решении (имя `Player`, путь `tools\player\Player.csproj`, идентификатор проекта прежний), ссылка на проект в тестах вида. Не объяснённых файлов 0.
- Остатки слова trial в `.cs`: только слово в нижнем регистре (547 вхождений, комментарии и строки) и шаблоны имён данных из перечня «вне области». Имён типов, членов и пространств имён со словом Trial нет.
- Проверки в копии (журналы прочитаны ведущим): сборка 0 предупреждений, 0 ошибок; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480; `player.exe` на новом месте. Полный прогон с окном и второй контур идут задачей rn3 в основной ветке.
- Неточности отчёта: разбивка «1388 записей: 1384 изменённых скриптом, 33 перенесённых, новый файл» не сходится (в сумме 1418). Верно так: 1388 = 1387 записей git (579 переименований с правками, из них вся папка игры, и 808 изменённых файлов) и новый файл отчёта; число 1384 у скрипта означает файлы с заменами.
- Неточность брифа: порядок аргументов рабочего прогона не был выписан, первая попытка исполнителя упала, повтор по верному порядку прошёл.
- Расход: один исполнитель, 25 вызовов, около 0,39 миллиона токенов.
