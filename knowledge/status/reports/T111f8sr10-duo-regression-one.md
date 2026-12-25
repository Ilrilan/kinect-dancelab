# T111f8sr10: DuoRegression.cs, часть 1 (нарезка на файлы-сценарии)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sr10-duo-one (ветка sr10-duo-one)
Исходник: tools/player_trial/Regression/DuoRegression.cs

## План

1. Прочитать исходник (двумя диапазонами) и образец каркаса.
2. Выделить первые связные группы, перенести в новые файлы (каждый 100-200 строк кода), остаток <= 650 строк кода.
3. Механические проверки: names_ms, moved_check, locfile, число Assert, copy_check.sh.

## Ход работы

- 25.12.2026: брифы прочитаны, отчёт создан.
- 25.12.2026: исходник прочитан, группы выделены, 4 новых файла записаны, видимость поправлена, DuoRegression.cs переписан (awk: группы заменены вызовами сегментов, остаток переведён на RegressionChecks), CRLF выровнен, механические проверки пройдены.

## Сделано

### Таблица групп сценария (тема, строки исходника до правок, число проверок Assert)

| Тема | Строки исходника | Проверок | Куда ушла |
| --- | --- | --- | --- |
| Вопрос «Играем вдвоём?» на одиночном входе, T110z1 (шаги 1-7, возврат демо-входа) | 114-223 | 9 | DuoLoginConfirmRegression.cs |
| Вход вдвоём: строки мест, рамка сцены, счёт, «Играть вдвоём» (шаги 1-3) | 225-318 | 12 | DuoLoginEntranceRegression.cs |
| Карточка записи и профили правого места (шаги 4-10) | 320-513 | 27 | DuoLoginProfilesRegression.cs |
| Ответ головой и голосом за своё место, T110aa-1..14, восстановление шага 11 | 515-705 | 20 | DuoLoginHeadAnswersRegression.cs |
| Остаток: начало прогона (лог, profiles, HasText), шаги 11-16, проверка журнала, RESULT | 1-113, 707-1347 | 63 | DuoRegression.cs |
| Итого | | 131 | |

Уходит в этой задаче: группы начала сценария (вход вдовоём, вопрос T110z1, шаги 4-10, T110aa). В остатке на следующую часть: шаг 11 «попытка вдвоём» (вход в игру, старт-R, счётчики, 6 секунд, три колонки, плашка и масштаб, итог двумя колонками, T110y4, выход в меню, история), шаг 12 «одиночная попытка», шаг 13 «запись без видео» (ракурсы, масштаб, T109le поза остановки), шаг 14 «выбор позы для жестов», DemoFrameOnFloor, шаг 15 «потеря и возврат игрока», шаг 16 «Сначала при отсутствующем игроке», проверка журнала, завершение (RESULT, SetStatus, Close).

### Новые файлы и размеры (locfile, строки кода)

- tools/player_trial/Regression/DuoLoginConfirmRegression.cs: 124
- tools/player_trial/Regression/DuoLoginEntranceRegression.cs: 104
- tools/player_trial/Regression/DuoLoginProfilesRegression.cs: 190
- tools/player_trial/Regression/DuoLoginHeadAnswersRegression.cs: 189
- остаток tools/player_trial/Regression/DuoRegression.cs: 628 (лимит 650)

### Механические проверки

- Число проверок Assert: до правок 131, после 131 (остаток 63 + 9 + 12 + 27 + 20): сходится.
- names_ms: only before 1, only after 1. Разница в .pm/names.txt: исчез вызов Say("ASSERT ...") из тела старого локального Assert (тело переехало в RegressionChecks.Assert, как в образцах), появился вызов checks.Assert(ok, name, detail) в делегате остатка. Объяснено каркасом checks.
- moved_check (первый прогон без остатка: missing 672: это неперенесённые строки остатка, инструменту остаток не передавался; второй прогон с остатком): missing 19, все объяснены: 8 строк старого каркаса failures/Say/Assert (тело Assert переехало в RegressionChecks), сигнатура DuoCount (+ параметр step), bothFinished стал локальной внутри DuoCount, 10 мест вызова DuoCount с добавленным параметром step.
- locfile: размеры в таблице выше, все новые файлы в коридоре 100-200, остаток 628 <= 650.
- EOL: все 5 затронутых файлов прогнаны через eol_crlf.cjs (CRLF).

### Правки видимости (private → internal + комментарий в конце строки)

- MainWindow.cs:351 ritualLastTickUtc → DuoLoginConfirmRegression
- MainWindow.cs:381-385 duoRitualMatch → DuoLoginHeadAnswersRegression (комментарий на строке 385, объявление многострочное)
- MainWindow.cs:388 duoRitualFinished → DuoLoginProfilesRegression
- MainWindow.cs:408 duoDemoMatchKind → DuoLoginProfilesRegression
- MainWindow.cs:661 playAreaHost → DuoLoginConfirmRegression
- MainWindow.Startup.cs:1008 duo → DuoLoginEntranceRegression
- MainWindow.Startup.cs:1010 duoLoginDemo → DuoLoginConfirmRegression
- MainWindow.Duo.cs:582 playersCount → DuoLoginEntranceRegression
- MainWindow.Duo.cs:584 duoPlayers → DuoLoginConfirmRegression
- MainWindow.Duo.cs:591 duoSlotProfiles → DuoLoginHeadAnswersRegression
- MainWindow.Input.cs:989 duoSlotChoosing → DuoLoginHeadAnswersRegression
- MainWindow.Input.cs:991 duoSlotCreating → DuoLoginHeadAnswersRegression
- MainWindow.Login.cs:98 UpdateRitual → DuoLoginConfirmRegression
- MainWindow.Login.cs:101 SwitchLoginMode → DuoLoginConfirmRegression
- MainWindow.Ritual.cs:40 StepRitualDuo → DuoLoginEntranceRegression
- MainWindow.Ritual.cs:41 UpdateDuoLoginPanel → DuoLoginHeadAnswersRegression
- Regression/Drivers.cs:85 DriveDuoHead → DuoLoginHeadAnswersRegression

Уже были открыты, правок не требовали: preGame, shell, gestures, stage, opts, profiles, OnVoiceCommand, WaitFor (static), FindButtonByText (static), WithHeadShift (static), ShowLogin, OpenRecord, CreateProfile, SelectProfile, CloseProfiles, RitualDemoLimitSec, LoginDemoPeople (public), PlayArea (internal static class).

### Отклонения от слово-в-слово (в рамках разрешённых замен и каркаса)

- Замены по целым словам: Assert( → checks.Assert(, Say( → checks.Say(, члены окна → window.*; статические помощники → MainWindow.WaitFor / MainWindow.FindButtonByText / MainWindow.WithHeadShift; PlayArea.Layout оставлен без префикса (internal static class в PlayerTrial).
- DuoCount: захваченные локальные перенесены как параметры/локальные: сигнатура (DuoDemoMatchKind kind, double step), 10 мест вызова получили , step; bothFinished объявлен локальной внутри DuoCount (правило 5: переменная не тянется из остатка).
- DuoTick переехал в DuoLoginConfirmRegression закрытым методом (звался только в T110z1); HasText остался в остатке и скопирован в DuoLoginConfirmRegression и DuoLoginHeadAnswersRegression (правило 4, как PagerState в образце).
- Остаток: var failures = new List&lt;string&gt;() заменён на var checks = new RegressionChecks(log, journal); var failures = checks.Failures; локальные Say/Assert стали делегатами checks: по образцу MusicRegression.cs (единый список отказов, иначе отказ сегмента не попал бы в RESULT). step остался в остатке и передаётся параметром Run(...) трём сегментам (правило 5).
- Отступ перенесённого кода 16 → 12 пробелов, как в образцах; заголовочный комментарий исходника дополнен перечнем сегментов.

## Ход работы (продолжение)

- 25.12.2026: copy_check.sh запущена.
- 25.12.2026: copy_check.sh sr10-duo-one duo1: exit 0; в логе нет строк с error/warning (сборка без ошибок и предупреждений); три строки Passed!:
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077, Duration: 2 s - DanceLab.Core.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
- Новых тестов нет (прогон с окном делает ведущий после слияния); числа тестов прежние, все зелёные.

## Неверно или неточно

- moved_check первым прогоном (в списке после только новые файлы, как в шаблоне брифа) дал missing 672: это неперенесённые строки остатка, которых в новых файлах и не должно быть; повторный прогон с остатком в списке дал missing 19, каждая строка объяснена (каркас checks, сигнатура DuoCount со step, bothFinished, 10 мест вызова).
- Отступ перенесённого кода снижен 16 → 12 пробелов (как в образцах сегментов); DuoCount получил параметр step (захваченная локальная исходного метода, правило 5), 10 мест вызова дополнены ", step"; bothFinished объявлен локальной внутри DuoCount.
- Локальный Assert остатка теперь делегирует checks.Assert, который при журнале сеанса вызывает journal?.Reason("регрессия"): старый локальный Assert этого вызова не имел; так во всех образцах серии (RegressionChecks.Assert: общий корпус), отмечаю как единственное поведенческое отличие в журнале сеанса, не в строках протокола.

## Пропущено

- нет (автоматический прогон сценария с окном по брифу делает ведущий после слияния; новых тестов по брифу не пишется).

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк кода после снятия обращений через окно, журнал проверок и статические помощники окна: из 1097 строк старого файла не найдено 22, все объяснены: семь строк тела прежних локальных обёрток проверок (их роль взял общий `RegressionChecks`), четыре объявления локальных функций (стали закрытыми методами новых классов; счёт мест получил параметр шага вместо захваченной переменной), строка флага конца счёта (стала локальной в методе счёта) и десять вызовов счёта мест, дополненных аргументом шага. Число проверок то же (131 вхождение `Assert(` до и после: остаток 63, вопрос входа 9, вход вдвоём 12, карточка и профили 27, ответы головой и голосом 20), тексты и порядок строк протокола прежние. Правки в файлах окна и помощника (18 строк в восьми файлах) только меняют закрытость членов на внутреннюю с пометкой причины. Остаток 628 строк кода; добирается частями 2 и 3. Замечание к прогону: проверки остатка пишут строку причины в журнал сеанса через общий `RegressionChecks`, как в нарезке «музыка» (решение записано в строке хода 13:07). Проверка пары ответов голосом на входе вдвоём (строки 156 и 551 прежнего файла) устарела после входа вдвоём и переводится задачей T111f4k.

Расход: один исполнитель, 32 вызова, около 1,70 миллиона токенов, 42 минуты (бюджет 40 минут превышен на две).
