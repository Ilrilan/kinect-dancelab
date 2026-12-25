# Второй контур, партия 78b

Дата: 2026-12-25. Копия: C:/work/dancelab-wt/c78b (база 056cfb9). Только чтение, git только читается.
Скрипты и временные файлы: .pm/chk_a.sh, .pm/chk_b2.sh, .pm/nc_<commit>.txt, .pm/to_/tt_ токенные списки.

## Пункт 1. Разборки файлов тестов (девять коммитов)

Способ: .pm/chk_a.sh, для каждого коммита сравнение множеств имён методов с атрибутами Fact/Theory
и счёта атрибутов до/после (git show <commit>^:<path> против git show <commit>:<path>).
Для 5645efc учтено переименование R051 (старый LoginDuoConfirmTests.cs против новых ConfirmOffer.cs,
DuoMode.cs, Helpers.cs), проверка пересчитана включённо.

| коммит | статус | доказательство |
|---|---|---|
| 5645efc (u16) | подтверждено | атрибуты 28 = 28, имена совпали (28 уникальных); в коммите только тестовые файлы и отчёт |
| 9a7e300 (u20) | подтверждено | атрибуты 20 = 20, имена совпали (20) |
| b144250 (u21) | подтверждено | атрибуты 35 = 35, имена совпали (35) |
| 949217b (u22) | подтверждено | атрибуты 18 = 18, имена совпали (18) |
| c9a83ff (u23) | подтверждено | атрибуты 4 = 4, имена совпали (4) |
| 5327332 (u24) | подтверждено | атрибуты 25 = 25, имена совпали (25) |
| 6dca5a2 (u25) | подтверждено | атрибуты 28 = 28, имена совпали (28) |
| 8046a4a (u26) | подтверждено | атрибуты 14 = 14, имена совпали (14) |
| 09206c8 (u27) | подтверждено | атрибуты 16 = 16, имена совпали (16) |

Во всех девяти коммитах, кроме тестовых файлов, изменён только отчёт задачи в knowledge/status/reports/
(git show --name-status каждого коммита).

## Пункт 2. Отчёты задач разборок тестов

Все девять отчётов существуют: T111f8u16-tests.md, T111f8u20-tests.md, T111f8u21-tests.md,
T111f8u22-tests.md, T111f8u23-tests.md, T111f8u24-tests.md, T111f8u25-tests.md,
T111f8u26-tests.md, T111f8u27-tests.md. В отчётах записаны числа строк до и после и счёт Fact/Theory.

Сверка u26: отчёт "Сумма Fact+Theory: до 14, после 14" (4+2+2+1+1+2+2+0). Фактически в новых
файлах 14 атрибутов. LOC-таблица отчёта совпадает с фактом точно (счётчик: непустые строки без
комментариев //): Back 112 = 112, Machine 76 = 76. wc -l сырых строк: сумма 589.

Сверка u27: отчёт "до 16, после 16 (5+3+2+4+2 и 0)". Фактически 16 атрибутов. LOC: Guards 26 = 26,
TableStructure 122 = 122. wc -l сырых строк: сумма 825.

Статус: подтверждено.

## Пункт 3. b0a1d78 (T111f8sk2), SessionJournal.cs

Статус: подтверждено.
- 569 строк кода: в старом файле ровно 569 непустых строк без комментариев (raw 727).
- Семь файлов: SessionJournal.cs (остался, 292 raw) плюс шесть новых: JournalFile.cs, JournalJson.cs,
  JournalLine.cs, JournalPrinter.cs, SessionCleanup.cs, ValueWatchers.cs (git show --name-status).
- Отчёт T111f8sk2-session-journal.md существует, числа совпадают: 569 -> 199 + 161 + 104 + 61 + 53 + 52 + 42.
- Строки, не перенесённые дословно: 26 (.pm/nc_b0a1d78.txt): шапочные комментарии и документы,
  переносы длинных операторов (например writer = new StreamWriter(... без точки с запятой в строке).
  Логики среди них нет.
- Сверка токенов (идентификаторы, старый файл против 7 новых с учётом оставшегося SessionJournal.cs):
  у каждого минуса есть равный плюс (disabled -8/+8, Json -7/+7, CleanupOld -2/+2, WriteLine -2/+2,
  Error -1/+1); чистые добавки только using, System, namespace, class, internal, имена новых типов.
- Имена public/internal членов старого файла: 0 отсутствующих в объединении новых.

## Пункт 4. 455b511 (T111f8sh1, шаг 2), окно просмотрщика

Статус: подтверждено, одна оговорка к формулировке "8 фактов" (см. секцию "Неверно или неточно").
- MainWindow.cs 447 строк кода -> 174 (непустые без комментариев: 447 до, 174 после; raw 513 -> 197).
- Три новых типа: CommandLineRunner.cs, MainWindowControls.cs, SensorSessionManager.cs.
- Тесты: три новых файла (SensorViewCommandLineRunnerTests, SensorViewControlsTests,
  SensorViewSessionManagerTests), в них 4 атрибута: 3 Fact + 1 Theory с 5 InlineData,
  то есть 8 выполняемых кейсов; прогон b4 дал ровно 8 пройденных.
- IndexOfTracker: было private static (MainWindow.cs строка 283 в 455b511^), стало
  internal static int IndexOfTracker (CommandLineRunner.cs строка 150 в 455b511).
- Отчёт T111f8sh1-2-sensor-view-window.md существует: "MainWindow.cs = 447 LOC", таблица
  "MainWindow 447 -> 174".
- Не перенесённых дословно строк: 77 (.pm/nc_455b511.txt): переноски вызовов, подписки событий,
  комментарии; логических правок не видно. Токены симметричны (session -7/+7, busy -2/+2,
  StopRecordingNow -2/+2 и т.п.).
- Имена public/internal: 0 отсутствующих.

## Пункт 5. c46031a (T111f8sk3), GestureController.cs

Статус: подтверждено.
- 512 строк кода в старом файле (непустые без комментариев; raw 773).
- Восемь файлов: GestureController.cs (сокращён, 380 raw) плюс семь новых: GestureHoldState.cs,
  GestureJournalState.cs, GesturePresses.cs, GestureSelection.cs, GestureTarget.cs, HaloLayout.cs,
  RayCursor.cs.
- Отчёт T111f8sk3-gesture-controller.md существует: "512 -> 191".
- Не перенесённых дословно строк: 109 (.pm/nc_c46031a.txt): переноски и комментарии. Токены
  симметричны (activeElement -7/+7, HoldProgress -5/+5, ResetHold -5/+5, CursorX/Y -4/+4 и т.п.).
- Имена public/internal: 0 отсутствующих.

## Пункт 6. Прогоны по областям

Отказов 0 во всех пяти прогон (команда bash /c/work/dancelab/.pm/copy_test.sh ...).

| прогон | фильтр | результат |
|---|---|---|
| b1 core | заданный SessionJournal: 0 тестов; заменён на FlowTests, PlayTable, DuoLoginAnswersTests (файлы u26, u27, u25) | Passed 61, Failed 0 |
| b2 view | заданный SessionJournal: 0 тестов; заменён на Journal (файлы sk2) | Passed 53, Failed 0 |
| b3 view | Gesture (u23 и sk3) | Passed 84, Failed 0 |
| b4 view | SensorView (sh1-2) | Passed 8, Failed 0 |
| b5 view | FlowTests во view-проекте не существует (класс в Core.Tests); заменён на MainWindowFlowWiringTests (u22) | Passed 11, Failed 0 |

## Пункт 7. Независимый прогон

Выполняется: bash /c/work/dancelab/.pm/copy_check.sh c78b t78b (лог .pm/check_t78b.log).
Числа будут дописаны ниже после завершения.

## Неверно или неточно

- Пункт 4: "добавлены тесты (8 фактов)" неточно в терминах атрибутов: добавлено 4 атрибута
  (3 Fact + 1 Theory), но выполняемых кейсов ровно 8 (Theory разворачивается в 5 InlineData-случаев).
- Пункт 6: заданные фильтры b1 (core SessionJournal), b2 (view SessionJournal) и b5 (view FlowTests)
  не находят ни одного теста; применены замены, разрешённые брифом, фильтры указаны в таблице.

## Пропущено

- нет.

## Сторонние находки вне чек-листа

- не обнаружено.
## Пункт 7. Независимый прогон (результат)

bash /c/work/dancelab/.pm/copy_check.sh c78b t78b, код выхода 0, лог .pm/check_t78b.log,
сводки из /c/work/dancelab/.pm/out/t78b_test.out:

- сборка: ошибок 0, предупреждений 0 (grep по " error " и " warning " лога: 0 и 0);
- Core: Passed 1038, Skipped 2, Total 1040, Failed 0;
- View: Passed 1511, Skipped 0, Total 1511, Failed 0;
- Capture: Passed 93, Skipped 0, Total 93, Failed 0;
- Voice: Passed 22, Skipped 1, Total 23, Failed 0.

Совпало с ожиданием брифа по всем четырём проектам.

## Пропущено (итог)

- нет. Все семь пунктов выполнены.

## Итог по статусам

- Подтверждено: пункты 1 (все девять коммитов), 2, 3, 5, 6, 7; пункт 4 подтверждено с оговоркой
  по формулировке "8 фактов" (4 атрибута, 8 выполняемых кейсов).
- Неверно или неточно: формулировка "8 фактов" в пункте 4; фильтры b1, b2, b5 из брифа
  не находят тестов и заменены по правилу брифа.
- Пропущено: нет.
