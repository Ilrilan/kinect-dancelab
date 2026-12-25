# T111f8mw5b: доводка шага 1 держателей (файл регрессии носителей)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/mw5-carriers (ветка mw5-carriers)

Итог: подтверждено. План mw5b.json закрыл единственную ошибку прошлого шага,
сборка и все тесты зелёные, правки руками не потребовались.

## Сделано

Числа утилиты: пробный и рабочий прогон одинаковые: 1 файл, 21 замена, 6 строк
RULE, SUSPECT 0, WARN 0, MISSING 0, ERROR 0. Уже переименованные места план не
трогал. Отчёты: .pm/rename_trial.txt, .pm/rename_apply.txt в копии.

Перенос «имя окна: держатель и член», файл tools/player_trial/Regression/MediaRegression.cs:

| Окно | Держатель и член | Замен |
|---|---|---|
| speedSoundFile | carrierState.SpeedSoundFile | 8 |
| speedSoundOpened | carrierState.SpeedSoundOpened | 1 |
| speedSoundFailMessage | carrierState.SpeedSoundFailMessage | 2 |
| media2Ok | carrierState.Media2Ok | 5 |
| currentVideoFile2 | carrierState.CurrentVideoFile2 | 2 |
| mediaOk | carrierState.MediaOk | 3 |

Правки руками: нет. Сборка tools/player_trial/PlayerTrial.csproj прошла с
первого раза без ошибок и предупреждений. Имена в строковых литералах
Assert/Say утилита не тронула, метки именованных аргументов не тронуты.

Самопроверка отступов (pairs_norm, требование wsonly 0):
- Regression/MediaRegression.cs: pairs 18, same 0, wsonly 0, differs 18, unpaired 0
  (differs 18 это сами замены имён, пробельные различий нет).

Полная проверка copy_check.sh mw5-carriers mw5b: код возврата 0, строк warning
и error в журнале сборки проверки 0. Четыре строки Passed!, отказов 0:
- Passed! - Failed: 0, Passed: 1085, Skipped: 2 - DanceLab.Core.Tests
- Passed! - Failed: 0, Passed: 93, Skipped: 0 - DanceLab.Capture.Tests
- Passed! - Failed: 0, Passed: 22, Skipped: 1 - DanceLab.Voice.Tests
- Passed! - Failed: 0, Passed: 2475, Skipped: 0 - DanceLab.View.Tests

Числа тестов прежние и совпали с брифом, до и после одинаково: Core 1085
(2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475.

Размеры (locfile, строки кода), до -> после:
- MainWindow.cs: 366 -> 366 (бриф: около 366)
- Features/CarrierState.cs: 34 -> 34 (бриф: около 34)
- Attempt/RestartState.cs: 15 -> 15 (бриф: около 15)
- Regression/MediaRegression.cs: 153 -> 153 (бриф: 153, замены размер не меняют)

## Неверно или неточно

Нет. Отклонений от ожиданий брифа не найдено: файл один, 21 замена, шесть
RULE, подозрительных строк нет, сборка и тесты зелёные с первого прогона.

## Пропущено

Нет.
