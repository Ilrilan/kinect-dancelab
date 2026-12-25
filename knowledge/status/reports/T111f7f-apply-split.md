# T111f7f-b: применение настроек старта режется на ветви

Дата: 2026-12-26

Статус: готово, полная проверка пройдена.

## Сделано

- Новый файл `C:/work/dancelab-wt/f7fb/tools/player/Startup/WindowStartupGame.cs`:
  класс `WindowStartupGame`, три метода `static async Task`:
  `RunAsync` (строки кода: 6), `LoadCatalogAndOpenStartScreenAsync` (44),
  `RunChecksAsync` (34); файл целиком 97 строк кода.
- Новый файл `C:/work/dancelab-wt/f7fb/tools/player/Startup/WindowStartupDirect.cs`:
  класс `WindowStartupDirect`, метод `RunAsync` (41 строка кода); файл целиком 50 строк кода.
- `C:/work/dancelab-wt/f7fb/tools/player/Startup/WindowStartup.cs`: в `Apply`
  остались план старта, путь сцены, загрузка сцены, сцена в таблицу и условие
  ветвления, тела ветвей заменены на `await WindowStartupGame.RunAsync(window, plan);`
  и `await WindowStartupDirect.RunAsync(window);` с комментарием ветви над каждым
  вызовом. Строк кода `Apply`: 16 (было 130, норма не больше 25). Файл целиком 26 строк кода.
- Тип плана: `StartupPlan` (tools/player/Startup/StartupPlan.cs, namespace
  DanceLab.Player). Игровая ветвь читает свойства `PreGameState` и
  `DemoHistoryWanted` (также `PlayDirectly` в `Apply`); новые члены в
  `StartupPlan` не добавлялись.
- Проверка: `bash /c/work/dancelab/.pm/copy_check.sh f7fb f7fb`, build exit 0,
  test exit 0, четыре строки `Passed!`:
  - `Passed!  - Failed:     0, Passed:  1085, Skipped:     2, Total:  1087, ... DanceLab.Core.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, ... DanceLab.Capture.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, ... DanceLab.Voice.Tests.dll`
  - `Passed!  - Failed:     0, Passed:  2480, Skipped:     0, Total:  2480, ... DanceLab.View.Tests.dll`
  Совпадает с требованием: Core 1085 (2 пропуска), Capture 93, Voice 22
  (1 пропуск), View 2480, отказов 0, сборка без ошибок и предупреждений.

## Неверно или неточно

1. Разрез по строкам 88/89 из брифа невозможен без смены поведения: строки
   62-92 это одна цепочка `if / else if` (catalog, `preGameState == null`,
   StartupLoginShots, StartupRecordShots, StartupDuoShots, StartupProfileShots),
   к тому же `entry` из строки 60 используется в строке 90 при сигнатуре
   `RunChecksAsync` без параметра entry. Решение: цепочка целиком (строки
   62-92) вошла в `LoadCatalogAndOpenStartScreenAsync`, `RunChecksAsync` взял
   строки 94-138. Операторы перенесены слово в слово, порядок и ранние
   возвраты те же.
2. Файл разведки `knowledge/status/reports/facts-t111f7f-parse-apply.md` не
   существует ни в копии, ни в основном репозитории; шаги восстанавливал по
   коду и строкам из брифа.
3. Локальная `preGameState` из шага 5 удалена из `Apply`: после выноса ветвей
   она нигде не читается и дала бы предупреждение CS0219 (требование сборки
   без предупреждений); `playDirectly` осталась и читается в условии ветвления.

## Пропущено

Нет. Прогоны с окном игры не запускались по брифу (их ведущий запускает после слияния).


## Первый контур (ведущий, 00:38 мск)

- Сверка с брифом: `Apply` остался планом, сценой и выбором ветви (16 строк кода, было 130); игровая ветвь вынесена в `tools/player/Startup/WindowStartupGame.cs` (класс 97 строк кода: `RunAsync` 6, `LoadCatalogAndOpenStartScreenAsync` 44, `RunChecksAsync` 34), прямая в `tools/player/Startup/WindowStartupDirect.cs` (50 строк кода). Оба новых файла сверены построчно с прежним телом: операторы, комментарии и порядок те же, локальная `preGameState` заменена чтением `plan.PreGameState`, ранние возвраты стоят на прежних местах (за ветвями в `Apply` ничего не шло).
- Отклонение от брифа (верное): разрез по границе строк 88 и 89 невозможен, строки 62-92 это одна цепочка «если», и локальная `entry` нужна в её конце; цепочка целиком вошла в `LoadCatalogAndOpenStartScreenAsync`, `RunChecksAsync` начался с демо-лучей. Локальная `preGameState` в `Apply` снята: после выноса не читалась и дала бы предупреждение.
- Неточность брифа: он ссылался на отчёт разведки `facts-t111f7f-parse-apply.md`, которого не было в копии (копия создана раньше слияния отчёта); исполнитель восстановил шаги по коду.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0. Прямых тестов у `WindowStartup` нет: ветви старта проверит прогон с окном после слияния.
- Расход: один исполнитель, 15 вызовов, около 0,33 миллиона токенов.
