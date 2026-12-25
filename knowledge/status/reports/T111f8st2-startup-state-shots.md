# T111f8st2: вынос лестницы состояний снимков из MainWindow.Startup.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/st2-ladder (ветка st2-ladder)
Статус: в работе

## План

- Разбить лестницу ApplyStartup (около строк 80-535) на четыре статических типа:
  StartupLoginShots, StartupRecordShots, StartupDuoShots, StartupProfileShots.
- В окне остаются ветки catalog, null-состояние и хвост после лестницы.
- Новых фактов нет; механическая сверка строк веток до/после; полная проверка copy_check.sh.

## Прогресс

- Прочитаны оба брифа, отчёт создан.
- Лестница ApplyStartup (исходные строки 107-535) вынесена в четыре статических типа; в окне
  остались ветки catalog и null-состояния, четыре вызова в прежнем порядке и хвост после лестницы.
- Вставка вызовов: `else if (StartupLoginShots.Apply(this, preGameState)) { }` и далее
  RecordShots (с await и entry), DuoShots, ProfileShots; порядок проверки прежний.
- Открыты с private на internal 17 членов окна (список ниже); WaitFor, SendKey, StepRitual,
  StepRitualDuo, StartSceneCheck, StartSceneSetup, ShowSceneSetupDone, ShowPreGame, ShowLogin,
  EnsureHistory, OpenRecord, LoadRecord, SetViewCount, SetDuoDemoRightBody, viewCount,
  secondViewCamera, ritualMatch, RitualTimeoutLimitSec, duoRitualFinished, duoDemoMatchKind,
  mediaOk, LoginDemoPeople, RitualDemoLimitSec, profiles, catalog, preGame, lastRitualState
  уже были internal/public и не менялись.

## Сущности

| Тип (файл) | Обязанность | Исходные строки | LOC после | Зависимости |
|---|---|---|---|---|
| StartupLoginShots (tools/player_trial/Startup/StartupLoginShots.cs) | снимки входа и ритуала: login, login-count и родственные, scene-check, scene-check-empty, login-suggest | 107-192 | 85 | ShowLogin, StepRitual, ritualDemo, ritualFrozen, ritualDemoStand, remeasureProfileId, ritualMatch, RitualTimeoutLimitSec, RitualDemoLimitSec, ritualLeader, lastRitualState, profiles, scene, preGame |
| StartupRecordShots (tools/player_trial/Startup/StartupRecordShots.cs) | снимки записей и ракурсов: record, record-card, camera-view*, record-card-duo, views, preview-offer, preview-done, record-duo, game-duo, game-duo-lost, two-views-duo; параметр entry | 193-280 | 96 | OpenRecord, LoadRecord, ShowPreGame, StartDuoDemo, TakesOf, SetViewCount, WaitFor, SendKey, SetDuoDemoRightBody, viewCount, secondViewCamera, mediaOk, catalog, preGame |
| StartupDuoShots (tools/player_trial/Startup/StartupDuoShots.cs) | снимки входа вдвоём: login-duo, login-duo-confirm, login-duo-result | 281-333 | 57 | StepRitualDuo, StepRitual, UpdateLoginMode, duoRitualState, duoRitualFinished, duoDemoMatchKind, LoginDemoPeople, duoLoginDemo, ritualDemo, ritualFrozen, ritualLeader, RitualDemoLimitSec, ShowLogin |
| StartupProfileShots (tools/player_trial/Startup/StartupProfileShots.cs) | tutorial-*, measures, profile, history*, next-up, profiles* и вложенные состояния библиотеки (library*, main-menu, settings*, scene-*, scene-setup*, scene-3d, records-page2, styles*, default) | 334-535 | 193 | preGame, EnsureHistory, scene, DemoSceneParams, StartSceneSetup, GoSceneSetupNext, GoSceneSetupReady, sceneSetupCenterX/Z, BeginSceneSetupPlace, UpdateSceneSetupPlaceHint, ShowSceneSetupDone |
| остаётся в окне (MainWindow.Startup.cs) | план старта, сцена, каталог, ветки catalog и null, четыре вызова, хвост с регрессиями и await, OnTick/TickCore, часы и диагностика | 38-106, 536-911 | 346 | весь контекст окна |

## Открытые члены (private -> internal, пометка `// internal: StartupXxxShots (T111f8st2)`)

- MainWindow.Startup.cs: ritualDemo, ritualFrozen, ritualDemoStand (LoginShots, DuoShots), scene (LoginShots, ProfileShots).
- MainWindow.cs: ritualLeader (LoginShots, DuoShots), remeasureProfileId (LoginShots), duoRitualState (DuoShots), sceneSetupCenterX, sceneSetupCenterZ (ProfileShots).
- MainWindow.SceneCheck.cs: DemoSceneParams, static (ProfileShots).
- MainWindow.SceneSetup.cs: GoSceneSetupNext, GoSceneSetupReady, BeginSceneSetupPlace, UpdateSceneSetupPlaceHint (ProfileShots).
- MainWindow.Login.cs: UpdateLoginMode (DuoShots).
- MainWindow.Duo.cs: StartDuoDemo (RecordShots).
- MainWindow.Card.cs: TakesOf (RecordShots).

## Механическая сверка переноса (.pm/check_st2.cjs)

Нормализация (убрать `window.`, отбросить `return true/false`, скобки, `else`, шапки новых файлов):
231 строки лестницы против 238 строк новых файлов. Расхождения, все ожидаемые:
- `? RitualTimeoutLimitSec` -> `? MainWindow.RitualTimeoutLimitSec` (const, доступ по имени типа);
- `WaitFor(...)` -> `MainWindow.WaitFor(...)` (static, доступ по имени типа);
- `scene = DemoSceneParams();` x3 -> `scene = MainWindow.DemoSceneParams();` (static);
- `return ApplyLibraryStates/ApplySceneStates/ApplyStyleStates(window, preGameState);` x3
  (разбиение switch на три private-метода, чтобы методы не превышали 80 строк кода);
- `switch (preGameState)` +2 и `default:` +2 (тот же разбиение; сами кейсы и тела слово в слово,
  порядок кейсов прежний: библиотека, сцена, стили и записи, исходный default последним).

## Тесты

Новых фактов нет: все ветки работают с живым окном (ShowLogin, StepRitual, preGame), чистой
поверхности без окна нет, поэтому tests/DanceLab.View.Tests/StartupStateShotsTests.cs не
создавался (частный бриф, пункт 5). Число тестов вида не меняется.

## Размеры (LOC, счётчик locfile.cjs; до -> после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Startup.cs | 674 | 346 |
| tools/player_trial/Startup/StartupLoginShots.cs | новый | 85 |
| tools/player_trial/Startup/StartupRecordShots.cs | новый | 96 |
| tools/player_trial/Startup/StartupDuoShots.cs | новый | 57 |
| tools/player_trial/Startup/StartupProfileShots.cs | новый | 193 |

MainWindow.Startup.cs остался выше 200: бриф шага 2 выносит только лестницу; в файле остались
план старта и ветки catalog/null, хвост ApplyStartup с регрессиями и await (не выносится без
разрыва потока с локальными plan/entry/await), тики OnTick/TickCore, часы ClockSeconds,
GuardRestartClock, LoadCamRoot, SceneDt, RestartDiag и объявления членов. Их вынос не входит в
файлы этого брифа и остаётся следующим шагам цепочки. Ответ на «необходимо ли?»: да, оставить:
это другие семейства логики (тики, медиа-часы), не лестница состояний снимков.

Ожидание брифа для окна было 240-270 строк кода, фактически 346: в исходной лестнице
107-535 оказалось 332 строки кода (счётчик locfile), а не около 400.

## Проверка копии (copy_check.sh st2-ladder st2, финальный прогон)

- build exit 0, ошибок компиляции 0 (в проекте предупреждения считаются ошибками).
- `Passed!  - Failed:     0, Passed:  1085, Skipped:     2, Total:  1087 ... DanceLab.Core.Tests.dll`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 ... DanceLab.Voice.Tests.dll`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 ... DanceLab.Capture.Tests.dll`
- `Passed!  - Failed:     0, Passed:  2295, Skipped:     0, Total:  2295 ... DanceLab.View.Tests.dll`
- Числа Core, Capture, Voice совпали с ожидаемыми брифа; новых фактов нет, файлы тестов не менялись.

## Неверно или неточно

- Сигнатура StartupRecordShots.Apply: в частном брифе дан шаблон `internal static bool Apply(...)`,
  фактически `internal static async Task<bool> Apply(...)`: ветка game-duo содержит
  `await WaitFor(...)` и `await Task.Delay(1000)`; вызов в окне `else if (await StartupRecordShots.Apply(...))`,
  порядок проверки условий прежний. Остальные три типа соответствуют шаблону `bool Apply`.
- Доступ к статическим членам окна по имени типа (внутри окна они были голыми):
  `MainWindow.RitualTimeoutLimitSec` (const), `MainWindow.WaitFor(...)` (static), 
  `MainWindow.DemoSceneParams()` (private static, открыт с пометкой). Вложенный enum
  DuoDemoMatchKind доступен через using-алиас `PlayerTrial.MainWindow.DuoDemoMatchKind` (тела веток
  DuoShots не менялись).
- Switch состояний библиотеки разбит на три private-метода (ApplyLibraryStates -> ApplySceneStates ->
  ApplyStyleStates) ради предела 80 строк кода на метод; кейсы и тела слово в слово, порядок кейсов
  прежний, исходный default остался последним (сверка выше).
- Промежуточная поломка, исправлена: скрипт открытия членов (gawk, замена `\1`) оставил литеральный
  `\1` в начале 17 строк (gawk не разворачивает `\1` в замене sub, а оболочка схлопывает `\\` в
  кавычках, из-за чего sed/perl получали обратную ссылку). Первый и второй прогоны copy_check падали
  на этом (68 и 2 ошибки CS1056/CS1519); строки восстановлены с отступом 8, финальный прогон зелёный.
- MainWindow.Startup.cs после задачи 346 строк кода вместо ожидаемых 240-270 (см. выше).

## Пропущено

- tests/DanceLab.View.Tests/StartupStateShotsTests.cs не создан: ни одна ветка не имеет чистой
  поверхности без окна (решение по частному брифу, пункт 5); снимки состояний гоняет ведущий
  после слияния.
- Дальнейшее сокращение MainWindow.Startup.cs (тики, часы, хвост ApplyStartup) вне файлов этого
  брифа; осталось следующим шагам цепочки.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метки st2 и st2b): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2295, отказов 0.
- Четыре типа прочитаны целиком. Сверка строк (split_norm.cjs, префиксы `window.` и `MainWindow.` сняты): из 674 строк кода старого файла не найдено 8: четыре заголовка веток лестницы (стали условиями и вариантами switch в новых типах) и четыре объявления полей, ставших внутренними. Набор имён состояний старый и новый совпадает (44 имени).
- Брак первого исполнителя, найденный при слиянии: конфликт в `MainWindow.Duo.cs` и разбор диффа показали, что вспомогательный скрипт открытия членов снял по четыре пробела отступа у строк, которых задача не касалась (около 200 строк в семи файлах окна, включая объявление класса). Слияние остановлено, задача возвращена свежему исполнителю с малым брифом (T111f8st2b): шесть файлов приведены к базовому коммиту символ в символ, кроме 13 открытых членов; в файле запуска отступы возвращены построчно.
- Проверка доделки ведущим (pairs_norm.cjs, сверка с базовым коммитом bf5ccb42): `wsonly 0` во всех семи файлах; `differs` равно числу открытых членов (MainWindow.cs 5, Card 1, Duo 1, Login 1, SceneCheck 1, SceneSetup 4, Startup 8); статистика диффа шести файлов 21 строка добавлений против 446 удалённых строк лестницы.
- Ошибка ведущего: первый вариант сверки (split_norm.cjs) обрезает пробелы с обеих сторон строки и потому не видел порчи отступов. Исправлено: в общий бриф всех цепочек добавлен раздел «Отступы и концы строк» с самопроверкой pairs_norm.cjs (`wsonly 0`); этой же сверкой прогнаны последние 70 коммитов основной ветки: порчи отступов в слитых коммитах нет (два старых коммита с изменениями отступов это законный выход кода на уровень выше при переносе).
- Порядок вызовов в окне: вход, записи (с ожиданием), вход вдвоём, профили; условия веток сравнивают состояние с литералом и взаимно исключающие, поэтому порядок внутри лестницы на результат не влияет.
- Ожидание брифа 240-270 строк кода для файла запуска ниже факта (346): в лестнице было меньше строк, чем оценивал ведущий.
- Поведение проверяется прогоном снимков и тура с окном после слияния волны.
- Расход: два исполнителя, 56 вызовов, около 4,27 миллиона токенов (первый 46 вызовов и около 3,79 миллиона, доделка 10 вызовов и около 0,47 миллиона).

## Доделка T111f8st2b

План: вернуть отступы в семи файлах окна по коммиту bf5ccb42 (шесть файлов выравниванием построчно, MainWindow.Startup.cs проходом вперёд и назад с подстановкой отступов), затем самопроверка pairs_norm.cjs по семи диффам и прогон copy_check.sh st2-ladder st2b.

## Доделка T111f8st2b: сделано

- Скрипт .pm/fix_indent_st2b.cjs: шесть файлов выровнены по bf5ccb42 построчно (число строк совпало:
  1244, 168, 300, 131, 49, 88), все не-членовские строки взяты из bf5ccb42 символ в символ; текст 13
  открытых членов сохранён из b0079bc3 (internal и пометка), отступ взят из bf5ccb42.
- MainWindow.Startup.cs: проход вперёд дал соответствие текущих строк 1-106 строкам bf5ccb42 1-106,
  проход назад дал текущие 111-486 против bf5ccb42 536-911; удалённая лестница bf5ccb42 107-535
  (429 строк). Четырём полям (ritualDemo, ritualFrozen, ritualDemoStand, scene) отступ из bf5ccb42,
  четырём вызовам (строки 107-110) отступ 16 от строки else if (preGameState == "login").
- У всех 13 членов и 4 полей отступ в bf5ccb42 совпал с текущим (8 пробелов), то есть ломались
  соседние строки, а сами строки членов уже стояли на месте.
- Семь строк самопроверки (pairs_norm.cjs, диффы против bf5ccb42):
  - MainWindow.cs: pairs 5, same 0, wsonly 0, differs 5, unpaired 0
  - MainWindow.Card.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
  - MainWindow.Duo.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
  - MainWindow.Login.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
  - MainWindow.SceneCheck.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
  - MainWindow.SceneSetup.cs: pairs 4, same 0, wsonly 0, differs 4, unpaired 0
  - MainWindow.Startup.cs: pairs 433, same 0, wsonly 0, differs 8, unpaired 425
- Требования брифа выполнены: wsonly 0 во всех семи, differs равно числу открытых членов
  (в Startup.cs 8: четыре поля и четыре вызова), unpaired 0 в шести файлах.
- Пример брифа подтверждается: строка playersCount не входит в 13 членов и восстановлена до отступа
  8 из bf5ccb42 (в b0079bc3 стояла с отступом 4); ломались соседние строки, а не строки членов.

## Доделка T111f8st2b: проверка копии (copy_check.sh st2-ladder st2b)

- build exit 0, ошибок и предупреждений 0; test exit 0, отказов 0.
- `Passed!  - Failed:     0, Passed:  1085, Skipped:     2, Total:  1087 ... DanceLab.Core.Tests.dll`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 ... DanceLab.Capture.Tests.dll`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 ... DanceLab.Voice.Tests.dll`
- `Passed!  - Failed:     0, Passed:  2295, Skipped:     0, Total:  2295 ... DanceLab.View.Tests.dll`
- Все четыре числа совпали с ожидаемыми брифа.

## Доделка T111f8st2b: неверно или неточно

- Бриф ожидает для MainWindow.Startup.cs unpaired равным числу удалённых строк лестницы; фактически
  unpaired 425 при 429 удалённых строках: четыре строки вызовов скрипт проверки спарил с четырьмя
  заголовками веток лестницы, и эти пары вошли в differs 8, как бриф и требует для differs. Все
  жёсткие требования (wsonly 0, differs 8, unpaired 0 в шести файлах) выполнены; расхождение только
  в способе подсчёта unpaired.

## Доделка T111f8st2b: пропущено

- Ничего: все пункты брифа выполнены. Четыре новых файла tools/player_trial/Startup/ не тронуты
  (по брифу). Коммит не создавался, git использовался только на чтение.
