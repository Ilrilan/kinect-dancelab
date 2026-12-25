# T111f8sr12: Pre-game regression (part two)

Дата: 25.12.2026
Статус: завершена (полный прогон заблокирован чужой ошибкой сборки из main, см. «Неверно или неточно»)

## Сделано

Группы, перенесённые из остатка PreGameRegression.cs (строки по файлу остатка до правок):

| Тема группы | Строки | Код | Assert |
|---|---|---|---|
| Пикер новичка, возврат в начало по новичку в центре (T131b2) | 207-265 | 45 | 6 |
| Журнал сеанса, отладочная запись сеанса (T110ad2) | 267-324 | 49 | 7 |

В перечне каркаса остатка «журнал» прочитан как создание RegressionLog (осталось в остатке, строка 44); проверка журнала сеанса T110ad2 это группа проверок и перенесена. Остались в остатке: каркас (лог, checks/ui/demos, Say/Assert, подготовка прогона), вызовы всех сегментов (переехать нельзя: замена this на window запрещена), кивок в меню (98-108, 9 строк кода, 1 проверка: остаётся, так как остаток в норме), подготовка жестов стиля с вызовами (120-140), карточка seq (142-152), серия «История попыток» с finally (154-205), catch/flow/RESULT/итог.

Новый файл: tools/player_trial/Regression/PreGameNewcomerJournalRegression.cs, 117 строк кода, 13 проверок, класс internal sealed PreGameNewcomerJournalRegression с полями window, checks, inv (ui не нужен) и методом public void Run(int previewSessionsBefore) (awaitов в группах нет, синхронный Run как у образца PreGameMenuRegression; вызов в остатке без await, отступ 16). Имя класса в проекте раньше не встречалось (grep 0).

Остаток: tools/player_trial/Regression/PreGameRegression.cs, 192 строки кода (было 284, лимит 200 выполнен), 6 проверок.

Механические проверки:
- Число проверок: grep -c "Assert(" по копии исходника до правок 19, по остатку 6 + по новому файлу 13 = 19. Число из частного брифа (111) с файлом не сходится, см. «Неверно или неточно».
- names_ms: before 29 (20/0/9), after 29 (20/0/9), only before 0, only after 0: ни одного имени не потеряно и не добавлено.
- moved_check: missing 0; surplus 35: только каркас нового файла (5 usings, namespace, 8 скобок, 2 строки вызова, 5 строк заголовочного комментария, 5 строк summary, объявление класса, 3 поля, конструктор 4 строки, сигнатура Run).
- locfile: остаток 192, новый файл 117, коридоры соблюдены (новый файл в 100-200).
- eol_crlf: новый файл переведён в CRLF (исправлено 141 строка, всего 156).

Правки видимости (private стало internal, комментарий в конце строки):
- MainWindow.Capture.cs: playerPicker (61), playerPickerFeed (65), UpdatePlayerPicker (79)
- MainWindow.Journal.cs: PreviewSessionDirCount (129)

opts (Startup.cs:991), journal (MainWindow.cs:755), profiles (Startup.cs:1016), SelectProfile (Profiles.cs:31), ReadJournalLines (Journal.cs:139) уже были internal, правок не понадобилось.

Проверка копии (bash /c/work/dancelab/.pm/copy_check.sh sr12-pregame-two sr12b):
- build exit 1: две ошибки в чужих файлах (не мои), warnings 0; ошибки в моих файлах отсутствуют.
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 1081, Skipped: 2, Total: 1083 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- DanceLab.View.Tests не строится и не запускается (dll not found): падает на тех же ошибках player_trial.

## Неверно или неточно

- Полная проверка (сборка без ошибок, все тесты зелёные) не подтверждена по чужой причине: main сломан задачей про Duo-логин вне моего брифа. MainWindow.cs:336 объявляет private enum DuoDemoMatchKind, поле duoDemoMatchKind уже internal (CS0052 inconsistent accessibility на MainWindow.cs:345), и Regression/DuoLoginHeadAnswersRegression.cs:210 зовёт тип без квалификации (CS0246). Из-за этого проект player_trial не собирается, View.Tests не запускается. Число тестов Core 1081 против 1075 у части 1: +6 из чужих слитых задач, не от меня (новых тестов моя задача не добавляет). По правилу брифа чужие файлы не правил; правка вне моего брифа: internal на enum в MainWindow.cs:336 и/или квалификация MainWindow.DuoDemoMatchKind в DuoLoginHeadAnswersRegression.cs.
- Число проверок «111» из частного брифа не подтверждено: текущий файл (после части 1) содержит 19 строк с Assert(, отчёт части 1 мерил 93 до и после своего переноса. Проверка по факту сходится (19 = 6 + 13), потерянных проверок нет: вероятно, 111 считалось по подстроке Assert без скобки по исходнику до части 1 (93 строки Assert( плюс строки AssertScreenFits).

## Пропущено

- Прогон с окном не выполнялся по брифу: его делает ведущий после слияния.
- Фикс DuoDemoMatchKind не делал: чужие файлы, вне брифа.

## Итог ведущего (первый контур)

- Сравнение строк: старый файл (снимок 20249f08, 284 строки кода) против остатка и нового файла, не найдено 3, все три строки на месте в остатке (след сравнения: в старом файле они уже содержат `checks.`). Проверок 19 до правок, 6 и 13 после. Размеры: остаток 192, новый файл 117.
- Видимость: MainWindow.Capture.cs (playerPicker, playerPickerFeed, UpdatePlayerPicker) и MainWindow.Journal.cs (PreviewSessionDirCount) стали internal с пометкой T111f8sr; других правок чужих файлов нет.
- Полная проверка в копии не подтверждена из-за поломки базы (перечисление DuoDemoMatchKind, задача T111f8sr10): Core 1081, Capture 93, Voice 22 зелёные, проект игры не собирается. Починка в задаче T111f8fx1, общая проверка после неё. Число 111 в брифе было устаревшим (взято до первой части), верное число 19.
