# T111f7b: перечисления и предикат экранов выходят из класса вида

Дата: 2026-12-26
Бриф: C:/work/dancelab/.pm/briefs/audit/T111f7b.md
Копия: C:/work/dancelab-wt/f7b (ветка f7b)

## Ход работы

1. Отчёт создан.
2. Перенос перечислений руками:
   - созданы `tools/player/DuoSlotButtons.cs`, `tools/player/SceneSetupStep.cs`,
     `tools/player/SettingsMethod.cs` (по образцу UiMode.cs, `internal enum`,
     пространство имён DanceLab.Player);
   - из `PreGameChrome.Login.cs` вырезаны док-комментарий и `enum DuoSlotButtons`
     (бывшие строки 33-44);
   - из `PreGameChrome.Scene.cs` вырезаны док-комментарий и `enum SceneSetupStep`
     (бывшие строки 30-59);
   - из `PreGameChrome.Settings.cs` вырезаны док-комментарий и `enum SettingsMethod`
     (бывшие строки 35-46, плюс пустая строка после).
3. В `PreGameChrome.Profiles.cs` сняты док-комментарий и строка
   `public static bool IsProfileScreen(PreGameScreen screen) => ProfilesLibrary.IsProfileScreen(screen);`
   (бывшие строки 89-91). InternalsVisibleTo в tools/player есть, internal-перечисления
   видны тестам.
4. Пробный прогон скрипта: `DRY mode cs, files scanned 1719, files 94, replacements 251,
   report lines 94`. Replacements совпали точно (251); files 94 и report lines 94 в допуске
   брифа. files scanned 1719 против ожидания 1716: разница ровно 3 и это в точности три
   новых файла перечислений, созданных в шаге 2 после замера ожидания; отклонений по
   содержанию (MISSING, LIT) нет, поэтому работу продолжено.
5. Рабочий прогон: `APPLIED mode cs, files scanned 1719, files 94, replacements 251,
   report lines 94`, те же числа, что в пробном. Отчёты: `.pm/f7b_dry.txt`, `.pm/f7b_apply.txt`.
   Строк MISSING 0, строк LIT 0 (проверено grep по обоим файлам).
6. Поиск остатков `PreGameChrome.(DuoSlotButtons|SceneSetupStep|SettingsMethod|IsProfileScreen)`
   по src, tools, tests: пусто. Поиск `enum (DuoSlotButtons|SceneSetupStep|SettingsMethod)`:
   три строки, по одной в `tools/player/DuoSlotButtons.cs`, `tools/player/SceneSetupStep.cs`,
   `tools/player/SettingsMethod.cs`.
7. Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh f7b f7b`: сборка без ошибок
   и предупреждений (build exit 0, строк warning 0), четыре строки `Passed!`:
   Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0
   (test exit 0).

## Отклонение от ожиданий брифа

`files scanned` в обоих прогонах 1719 против ожидания брифа 1716 (допуск 2).
Разница ровно 3 и объясняется механически: три новых файла перечислений
(`DuoSlotButtons.cs`, `SceneSetupStep.cs`, `SettingsMethod.cs`) созданы шагом 2
этого же брифа после замера ожидания и видны скрипту в `tools/`. Все остальные
числа совпали: replacements 251 точно, files 94 и report lines 94 в допуске
(94 или 95), MISSING 0, LIT 0. По содержанию замен отклонений нет.

## Итог (2026-12-26)

Сделано:
- Новые файлы: `tools/player/DuoSlotButtons.cs` (18 строк), `tools/player/SceneSetupStep.cs`
  (36 строк), `tools/player/SettingsMethod.cs` (18 строк): `internal enum`, namespace
  DanceLab.Player, оформление по образцу UiMode.cs.
- Снято из файлов вида: `PreGameChrome.Login.cs` бывшие строки 33-44 (enum DuoSlotButtons
  с док-комментарием), `PreGameChrome.Scene.cs` бывшие строки 30-59 (enum SceneSetupStep),
  `PreGameChrome.Settings.cs` бывшие строки 35-46 и пустая строка после (enum SettingsMethod),
  `PreGameChrome.Profiles.cs` бывшие строки 89-91 (док-комментарий и пересылка
  `IsProfileScreen`).
- Последние строки прогонов скрипта: dry `DRY mode cs, files scanned 1719, files 94,
  replacements 251, report lines 94`; apply `APPLIED mode cs, files scanned 1719, files 94,
  replacements 251, report lines 94`; MISSING 0, LIT 0 в обоих.
- Поиск остатков: пусто; поиск определений: три строки (DuoSlotButtons.cs:8,
  SceneSetupStep.cs:8, SettingsMethod.cs:9).
- Полная проверка: сборка без ошибок и предупреждений (build exit 0, 0 Warning(s),
  0 Error(s)), `Passed!`: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск),
  View 2480, отказов 0 (test exit 0).

Неверно или неточно:
- `files scanned` 1719 против ожидания брифа 1716 (допуск 2): разница ровно 3, это три
  новых файла перечислений, созданных шагом 2 после замера ожидания; replacements, files,
  report lines, MISSING, LIT в норме, содержание замен не отклонялось, работа продолжена.
- Скрипт отчёт печатает в stdout и сам файл не создаёт: `.pm/f7b_dry.txt` и
  `.pm/f7b_apply.txt` сохранены перенаправлением вывода.
- В файлах вида перечисления были `public` внутри internal-класса (фактически internal);
  в новых файлах заявлены `internal` по образцу UiMode.cs, эффективная доступность прежняя.

Пропущено: нет.


## Первый контур (ведущий, 00:16 мск)

- Сверка с планом: 94 изменённых файла ровно по плану (снят квалификатор `PreGameChrome.` у трёх перечислений в читателях, `PreGameChrome.IsProfileScreen` заменён на `ProfilesLibrary.IsProfileScreen`, голые вызовы в файлах вида получили квалификатор), вне плана файлов 0, `MISSING` 0, `LIT` 0 (текстовые строки не тронуты).
- Правки руками (четыре файла вида): три перечисления вырезаны целиком с док-комментариями и членами (`PreGameChrome.Login.cs`, `.Scene.cs`, `.Settings.cs`), пересылка `IsProfileScreen` снята с комментарием (`PreGameChrome.Profiles.cs`); новые файлы корня `DuoSlotButtons.cs` (18 строк), `SceneSetupStep.cs` (36), `SettingsMethod.cs` (18) по образцу `UiMode.cs`. Прежние `public` перечисления внутри внутреннего класса фактически были внутренними; новые объявлены `internal`, доступность прежняя.
- Остатки: поиск `PreGameChrome.` перед четырьмя именами по `src`, `tools`, `tests` пуст; определения по одному в новых файлах.
- Неточность брифа: ожидание числа просмотренных файлов 1716 с допуском 2; фактически 1719, так как три новых файла появились после замера ожидания. Исполнитель верно объяснил разницу и продолжил.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Расход: один исполнитель, 32 вызова, около 0,58 миллиона токенов.
