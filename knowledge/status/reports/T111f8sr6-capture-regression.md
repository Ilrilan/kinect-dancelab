# T111f8sr6: нарезка сценария проверок tools/player_trial/Regression/CaptureRegression.cs

Дата: 25.12.2026. Статус: выполнено. Копия репозитория: C:/work/dancelab-wt/sr6-capture (ветка sr6-capture).

## Сделано

Исходник CaptureRegression.cs (340 строк, 266 кода) читается как один сценарий с пятью
группами. Связная группа «прогон по записи до конца» перенесена в новый класс; после неё
остаток вошёл в коридор 100-200 строк кода, поэтому второй класс не требовался (частный
бриф: достаточно одного).

Таблица групп сценария (строки исходника до правок, число вызовов Assert):

| Группа | Строки | Проверок |
| --- | --- | --- |
| Установка прогона: лог, Say/Assert, демо-хранилище профилей, открытие записи | 70-113 | 1 («запись открылась») |
| Прогон по записи до конца: состояние и Pump (события окна между тиками), цикл ожидания конца записи, строка «end» | 115-239 | 0 |
| «Запись прочитана до конца», снятие счётчиков под замком | 241-262 | 1 |
| Проверки ожиданий по имени записи: movements (5), pointing (4), без ожиданий | 263-322 | 9 |
| Итог: catch, RESULT, статус, закрытие | 324-337 | 0 |

Файлы:

- Новый: tools/player_trial/Regression/CaptureRunRegression.cs, класс internal sealed
  CaptureRunRegression (окно: MainWindow window, RegressionChecks checks, CultureInfo inv;
  метод public async Task Run(double duration); закрытые методы S и Pump). 174 строки,
  138 строк кода. Код перенесён слово в слово; замены: Say( на checks.Say(, члены окна
  через window. (preGame, opts, stage, lastRitualState, ritualMatch, stopPoseTrackers,
  captureSync, captureEvents, captureLastFrameTicks, ReplaySec()).
- Остаток: tools/player_trial/Regression/CaptureRegression.cs, 217 строк, 162 строки кода.
  На месте группы: `var run = new CaptureRunRegression(this, checks, inv);` и
  `await run.Run(duration);` (внутри прежнего try, отступ 20: исключение из Run ловится
  тем же catch, поведение прогона не меняется). Добавлена строка
  `var checks = new RegressionChecks(log, journal: null);` (checks.Say транслирует в тот же
  log, как у образцов).

Правки видимости (9, каждая с маркером `// internal: Regression/CaptureRunRegression (T111f8sr)`,
номера строк не сдвигались):

1. MainWindow.cs:347 поле ritualMatch: private в internal
2. MainWindow.cs:801 поле stopPoseTrackers
3. MainWindow.cs:1640 поле captureSync
4. MainWindow.cs:1645 поле captureLastFrameTicks
5. MainWindow.Startup.cs:991 поле opts
6. MainWindow.Startup.cs:995 поле lastRitualState
7. MainWindow.Input.cs:1021 поле stage
8. MainWindow.Solver.cs:279 поле captureEvents
9. MainWindow.Capture.cs:342 метод ReplaySec()

## Прогнал

- Конец строки нового файла: eol_crlf.cjs, fixed 155 line(s) до CRLF.
- Размеры (locfile.cjs): остаток 162, новый файл 138 строк кода, оба в коридоре 100-200.
- names_ms.cjs: before 34 (12/0/22), after 34 (12/0/22), only before 0, only after 0:
  мультимножество строк протокола и проверок идентично, новых и пропавших Say/Assert нет.
- moved_check.cjs: missing 7, surplus 54. Missing 7: var-объявления состояния Pump
  (lastPhase, matchKey, lastScreen, lastStage, lastSetup, stopHoldingSeen, stopFiredSeen),
  ставшие полями класса и присваиваниями в Run (правило 4). Surplus 54: каркас (заголовок
  и summary, usings, класс, 10 полей, конструктор, подписи S/Pump/Run) плюс 7 присваиваний,
  2 строки вызова сегмента и строка создания checks в остатке.
- Число проверок: grep -c "Assert(": до 12 (1 определение + 11 вызовов), после: остаток 12 +
  новый файл 0 = 12.
- copy_check.sh sr6-capture capture: build exit 0, test exit 0, все Passed!:
  DanceLab.Core.Tests 1075 passed / 2 skipped; DanceLab.View.Tests 2047 passed;
  DanceLab.Capture.Tests 93 passed; DanceLab.Voice.Tests 22 passed / 1 skipped.
  Числа тестов прежние, новых тестов нет (сценарий гоняет прогон с окном, его делает
  ведущий после слияния).

## Неверно или неточно

- Pump (зовётся только перенесёнными строками) по правилу 4 переехал закрытым методом; его
  захваты стали полями нового класса, а var-объявления в Run стали присваиваниями. Это
  объясняет missing 7 и часть surplus в moved_check; поведение то же (Run присваивает те же
  значения до первого вызова Pump).
- S оказалась зываемой только перенесёнными строками (строка «end» тоже переехала), поэтому
  из остатка она удалена целиком, а не «осталась и скопирована»; в новом классе своя копия.
- Первый прогон copy_check упал: внутри MainWindow нет имени window (строка вызова
  исправлена на this, как в образце CatalogRegression.cs) и S стала неиспользуемой
  (CS8321). Обе ошибки исправлены, второй прогон зелёный.
- names_ms: ожидал «only after N» с N больше 0, получилось N=0: это верный результат,
  новых строк протокола у нарезки нет.

## Пропущено

Нет.

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк кода после снятия обращений через окно, журнал проверок и статические помощники окна: из 266 строк старого файла не найдено 9, все объяснены: семь объявлений состояния накачки кадра стали полями нового класса (накачка перенесена закрытым методом, её захваты стали полями), строка объявления накачки и строка локальной функции `S` (переехала целиком, её зовут только перенесённые строки). Число проверок то же (12), тексты и порядок строк протокола прежние. Правки в файлах окна (9 строк в пяти файлах) только меняют закрытость членов на внутреннюю с пометкой причины. Пустых пересылок нет. Числа тестов в копии: Core 1075 (2 пропуска), View 2047, Capture 93, Voice 22 (1 пропуск), отказов 0; новых тестов нет, сценарий гоняет прогон с окном после слияния. Остаток 162 строки кода, новый файл 138.

Расход: один исполнитель, 30 вызовов, около 1,48 миллиона токенов, 22 минуты.
