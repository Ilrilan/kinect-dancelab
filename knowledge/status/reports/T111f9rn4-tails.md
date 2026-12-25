# T111f9rn4 rename tails (dataset import scripts)

Status: done
Started: 2026-12-26

## Сделано

- Скрипт замен, пробный прогон: последняя строка `DRY mode text, files scanned 16, files 2, replacements 13, report lines 29` (совпало с ожиданием).
- Скрипт замен, рабочий прогон: последняя строка `APPLIED mode text, files scanned 16, files 2, replacements 13, report lines 29` (совпало с ожиданием). Поправлены ссылки в `tools/aist_import/canonical_export.py` и `tools/aist_import/music_speed.py` (13 замен: комментарии, справки, подсказки).
- Шесть правок руками (Edit, по одной строке на файл, остальной текст строк не тронут):
  - `tools/player/Startup/WindowStartup.cs` строка 43: `"specs", "player", "trial-set.txt"` -> `"specs", "player", "set.txt"`;
  - `tools/player/StatsLaunch.cs` строка 18: `"specs/player/trial-set.txt"` -> `"specs/player/set.txt"`;
  - `src/DanceLab.Voice/VoiceListener.cs` строка 46: `specs/player/trial-voice-menu.md` -> `specs/player/voice-menu.md`;
  - `tools/player/Regression/UiStopPosePauseRegression.cs` строка 134: `trial-labels.md` -> `labels.md`;
  - `tools/voice_probe/Program.cs` строка 116: `specs/player/trial-voice-menu.md` -> `specs/player/voice-menu.md`;
  - `tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj` строка 14 (комментарий): `tools/player_trial` -> `tools/player`.
- Проверка остатков: grep по src/tools/tests с четырьмя исключениями из брифа дал пустой вывод.
- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh rn4-py rn4`: exit 0. Сборка exit 0 без ошибок и предупреждений (строк warning/error в выводе 0). Четыре строки `Passed!`:
  - Core: Failed 0, Passed 1085, Skipped 2, Total 1087;
  - Capture: Failed 0, Passed 93, Skipped 0, Total 93;
  - Voice: Failed 0, Passed 22, Skipped 1, Total 23;
  - View: Failed 0, Passed 2480, Skipped 0, Total 2480.
  Отказов 0, числа совпали с брифом.
- Git не трогал (коммитов нет), файлы отчётов прогонов лежат в `C:/work/dancelab-wt/rn4-py/.pm/` (rn4_dry.txt, rn4_apply.txt, rn4_check.txt).

## Неверно или неточно

- Ожидание брифа «ждать полную проверку в том же вызове, не меньше 15 минут» технически недостижимо: максимум таймаута одной команды 10 минут, поэтому проверка запущена фоном с ожиданием её завершения (вышла за ~6 минут, время не потеряно). На результат не повлияло.

## Пропущено

- Нет.


## Первый контур (ведущий, 23:31 мск)

- Сверка с планом: два скрипта `tools/aist_import` совпадают с планом ровно (13 замен); шесть файлов вне плана отличаются от базы ровно одной строкой каждый, все шесть строк прочитаны и совпадают с брифом. Не объяснённых файлов 0.
- Проверка остатков ведущим по всем типам файлов кода, кроме `.md`: старых имён файлов спеки не осталось, кроме четырёх имён давно удалённых файлов изменения в комментариях кода (вне области по спеке изменения).
- Журналы проверки в копии прочитаны ведущим: сборка 0 предупреждений, 0 ошибок; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Зачем задача: контракт переименования перечислял только комментарии кода, а два рабочих пути к файлу набора были записаны строками и остались со старым именем после слияния rn1 и rn2. Находка ведущего при поиске остатков по всем типам файлов, до прогона с окном.
- Неточность брифа: «ждать полную проверку в том же вызове, не меньше 15 минут» неисполнимо, предел ожидания одной команды 10 минут; исполнитель запустил проверку с ожиданием её завершения, она заняла около 6 минут, результат не пострадал.
- Расход: один исполнитель, 25 вызовов, около 0,20 миллиона токенов.
