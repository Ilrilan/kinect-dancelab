# T111f8sr2: UiRegression.cs, часть 2 (поза остановки и пауза)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sr2-ui-two, ветка sr2-ui-two

## Ход работы

- Копия уже содержит часть 1: исходник здесь это остаток после T111f8sr1 (1106 строк, 872 LOC).
  Диапазоны переноса в текущем файле: класс 1: строки 132-261, класс 2: строки 263-375,
  с 377 идёт группа «Голос числа ракурсов на паузе» (не тронута).
- Создан UiStopPosePauseRegression.cs: группы T109le3 (132-161), T110p (163-197), T109m
  (199-228), T109le (230-261); 22 проверки.
- Создан UiPauseContinueRegression.cs: «Продолжить» с отметкой (263-292), покачивание после
  паузы позой (294-314), клавиша продолжения (316-335), пауза клавишей без позы (337-366),
  покачивание в меню паузы (368-375); 20 проверок.
- StopPoseRunwayAsync: выбран вариант «оставить в корне и передавать делегатом»
  (`Func<string, double, Task> StopPoseRunwayAsync` параметром Run, правило 5 общего брифа).
  Первый вариант (закрытая копия в каждом классе, как PagerState) дал 155 вхождений Assert(
  вместо 153: каждая копия добавляла своё `checks.Assert(rewound, ...)`, обязательная
  числовая проверка брифа не сходилась; делегат сохраняет перенос слово в слово (имя
  параметра = имя локальной функции, места вызовов не меняются) и даёт ровно 153.
- Остаток: блок 132-375 заменён на создание классов и `await ... Run(StopPoseRunwayAsync);`
  (отступ 16 пробелов), splice-скрипт .pm/apply_sr2.cjs с якорными проверками.
- Механические проверки: locfile 671 / 139 / 118 (оба новых файла в коридоре 100-200);
  Assert( 153 = 111 + 22 + 20; names_ms before 167 (153/4/10) = after 167, only before 0,
  only after 0; moved_check: old non-empty 1053, new 315, missing 791 (строки остатка и
  преамбулы), surplus 53 (каркас), в диапазоне переноса 132-375 несовпадающих строк 0.
  Новые файлы CRLF (eol_crlf: 0 исправлений после перевода).
- Правки видимости (private → internal, комментарий `// internal: Regression/... (T111f8sr)`):
  1. MainWindow.Play.cs: countdownRemaining, resumeCountdown, stopPoseRollback (используют оба класса).
  2. MainWindow.PlayGate.cs: stopPoseIntervals (UiStopPosePauseRegression).
  3. MainWindow.cs: stopPoseStartClock, stopPoseDemoFrame (оба класса), stopPoseParams (UiStopPosePauseRegression).
- Члены окна уже internal после части 1 и правок не требуют: game, shell, paused, pauseMenuOpen,
  speedSlider, speedFactor, media, media2, media2Ok, viewCount, stopPoseTrackers, ClockSeconds,
  Pos, SendKey, OnGestureShake, CollectPauseGestureTargets; статические WaitFor, FindButtonByText,
  GameChrome.StopPoseSecondsLeft, StopPoseDemo, GestureTargetsMath доступны как есть.
- copy_check: build exit 0, `0 Warning(s)`, `0 Error(s)`, test exit 0; строки Passed!:
  - `Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077, Duration: 3 s - DanceLab.Core.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:  2119, Skipped:     0, Total:  2119, Duration: 29 s - DanceLab.View.Tests.dll (net48)`
  - Числа тестов прежние, новых фактов нет (сценарий гоняет прогон с окном, его делает ведущий после слияния).

## Сделано

Задача T111f8sr2: из остатка UiRegression.cs (после части 1, 872 LOC) вынесены девять групп
про позу остановки и паузу в два класса-сценария. Поведение прогона не менялось: тексты и
порядок строк протокола те же (names_ms: only before 0, only after 0), число проверок то же
(153), порядок шагов тот же (moved_check: в диапазоне переноса несовпадающих строк 0).

| Тема | Строки до части 1 | Строки в остатке до правок | Проверок | Куда перенесена |
|---|---|---|---|---|
| Поза остановки при открытом экране (T109le3) | 344-373 | 132-161 | 6 | UiStopPosePauseRegression |
| Индикатор позы остановки, отдельный эпизод (T110p) | 375-409 | 163-197 | 5 | UiStopPosePauseRegression |
| Поза остановки: пауза с меню и откатом (T109m) | 411-440 | 199-228 | 6 | UiStopPosePauseRegression |
| «Ракурс» меню паузы открывает экран положений (T109le) | 442-473 | 230-261 | 5 | UiStopPosePauseRegression |
| «Продолжить» с отметкой: носитель и отсчёт | 475-504 | 263-292 | 7 | UiPauseContinueRegression |
| Покачивание после паузы позой | 506-526 | 294-314 | 4 | UiPauseContinueRegression |
| Клавиша продолжения после позы | 528-547 | 316-335 | 4 | UiPauseContinueRegression |
| Пауза клавишей без позы (без отметки) | 549-578 | 337-366 | 3 | UiPauseContinueRegression |
| Покачивание в меню паузы продолжает танец | 580-587 | 368-375 | 2 | UiPauseContinueRegression |

- Новые файлы: `tools/player_trial/Regression/UiStopPosePauseRegression.cs` (139 строк кода,
  22 проверки), `tools/player_trial/Regression/UiPauseContinueRegression.cs` (118 строк кода,
  20 проверок); оба CRLF. Остаток `UiRegression.cs`: 671 строка кода (группа «Голос числа
  ракурсов» и дальше не тронуты).
- Сумма проверок: 153 = 111 (остаток) + 22 + 20 (новые файлы), как в исходнике.
- Механические проверки: names_ms `only before 0, only after 0`; moved_check missing 791: 
  только строки преамбулы и остатка, surplus 53: каркас (заголовки, summary, поля
  window/checks/inv, конструкторы, Run с параметром-делегатом); locfile 671/139/118.
- copy_check: см. «Ход работы»: сборка 0/0, четыре тестовых проекта Passed!, числа прежние.
- Правки видимости (7, списком): MainWindow.Play.cs: countdownRemaining, resumeCountdown,
  stopPoseRollback; MainWindow.PlayGate.cs: stopPoseIntervals; MainWindow.cs: 
  stopPoseStartClock, stopPoseDemoFrame, stopPoseParams. Все: private → internal
  с комментарием `// internal: Regression/... (T111f8sr)` в конце строки.

## Неверно или неточно

- Выбор по StopPoseRunwayAsync: первый вариант (закрытая копия в каждом классе, как PagerState
  в образце) давал 155 вхождений Assert( вместо 153: каждая копия несла своё
  `checks.Assert(rewound, ...)`; обязательная проверка суммы брифа не сходилась. Перешёл на
  второй разрешённый частным брифом вариант: функция осталась в корне прогона (её зовут и
  перенесённые группы, и остаток, строки 348 и 390 остатка), в классы пришла делегатом
  параметром `Func<string, double, Task> StopPoseRunwayAsync`. Имя параметра совпадает с именем
  локальной функции, поэтому места вызовов в переносимых строках не меняются (перенос слово в
  слово, правило 3 не нарушено); отступление от соглашения об именах параметров: сознательное,
  ради дословности. При делегате проверка посадки пишется в `failures` через корневой Assert,
  как в исходнике, а не через checks (эквивалентно: отказы сегментов сливаются перед RESULT).
- Остальные отклонений от переноса слово в слово нет: только разрешённые замены (checks.Assert,
  checks.Say, window.<член>, MainWindow.WaitFor/FindButtonByText) и каркас.

## Пропущено

- Прогон с окном не выполнялся (по брифу его делает ведущий после слияния); новых тестов нет
  (по брифу). Другого пропущенного нет.

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк кода после снятия обращений через окно, журнал проверок и статические помощники окна: из 872 строк файла после части 1 не найдено ни одной. Число проверок то же (153 вхождения `Assert(` до и после: остаток 111, поза остановки и пауза 22, продолжение 20), тексты и порядок строк протокола прежние. Корневая локальная функция посадки носителя перед позой осталась в корне и передана обоим новым классам делегатом, поэтому вызовы в перенесённых строках не менялись. Правки в файлах окна (7 строк в трёх файлах) только меняют закрытость членов на внутреннюю с пометкой причины. Пустых пересылок нет. Числа тестов в копии (база 02c3b96): Core 1075 (2 пропуска), View 2119, Capture 93, Voice 22 (1 пропуск), отказов 0; новых тестов нет. Остаток 671 строка кода, добирается частями 3 и 4.

Расход: один исполнитель, 32 вызова, около 1,38 миллиона токенов, 24 минуты.
