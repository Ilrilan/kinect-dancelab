# T111f8u5: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Статус: в работе

## Группы по исходным файлам

FootConfirmTests.cs (483 строки, 12 Fact):
- Confirm: подтверждение и повторный взвод, строки 29-78, 80-119, 374-418, 3 Fact.
- NoConfirm: случаи без подтверждения, строки 121-135, 137-151, 153-193, 278-292, 4 Fact.
- AccumulationReset: сброс накопления, строки 195-226, 294-326, 2 Fact.
- ReconstructedAnkle: предполагаемый голеностоп, строки 228-256, 258-276, 2 Fact.
- NuitrackNames: имена суставов Nuitrack, строки 328-372, 1 Fact.
- Помощники: константы Step, OutM (23-27) читают все группы, едут в Helpers; WithAnkleOrigin (420-437), WithNuitrackNames (439-462), WithoutLegs (464-481) читает по одной группе, едут с ними приватными.

StopPoseTests.cs (418 строк, 11 Fact + 1 Theory с 4 InlineData):
- Firing: срабатывание и часы, строки 21-119, 4 Fact.
- Stillness: нарушения неподвижности, строки 121-279, 6 Fact.
- DemoSearch: демо-кадр и поиск в эталоне, строки 281-355, 1 Fact + 1 Theory.
- Помощники: Step (18-19), StanceFrame (357-361), PoseFrame (363-387), SetArm (389-396), SetLeg (398-405) общие, едут в Helpers; ToVec (407-410), LineAngleDeg (412-416) только DemoSearch, едут с группой приватными.

RitualTrackerTests.cs (430 строк, 14 Fact):
- FullFlow: полный ритуал и границы HoldSec, строки 85-168, 3 Fact.
- Absence: отсутствие человека, строки 170-239, 3 Fact.
- Timeout: таймаут, строки 241-287, 341-365, 3 Fact.
- States: терминальные состояния, строки 289-339, 2 Fact.
- Freeze: заморозка и подъём рук, строки 367-428, 3 Fact.
- Помощники: константы и построители (13-83) читают все группы, едут в Helpers.

RecommendationsTests.cs (377 строк, 15 Fact):
- Rule12: правила 1 и 2 и приоритет, строки 47-99, 264-288, 3 Fact.
- Rule3: следующая ступень, строки 101-193, 4 Fact.
- Rule45: правила 4 и 5, строки 195-262, 4 Fact.
- Limits: ограничения и тексты причин, строки 290-375, 4 Fact.
- Помощники: TodayLocal, UtcDaysAgo, D, A, AssertPick (15-45) читают все группы, едут в Helpers.

Сумма атрибутов до: 53 (52 Fact + 1 Theory).

## Прогресс

- Прочитан бриф и все четыре исходного файла (по одному разу, целиком).
- Составлен перечень групп, записан выше.
- Создано 21 новый файл (17 групповых и 4 Helpers) механической вырезкой диапазонов строк из исходников, CRLF сохранён; скрипт .pm/split_f8u5.cjs проверил покрытие: каждая непустая строка каждого исходника попала ровно в один диапазон.
- Исходные четыре файла удалены; резервные копии в .pm/f8u5_backup/.
- Проверка байт-в-байт: каждый новый файл содержит свои диапазоны резервной копии дословно (ALL FILES MATCH BACKUP SEGMENTS).
- locfile.cjs: все новые файлы в норме 8-142 строк кода, ни один не больше 200.
- Сумма атрибутов после: 53 (52 Fact + 1 Theory) по групповым файлам, совпадает с исходной.
- Запущена проверка copy_check.sh u5 T111f8u5 (сборка и полные тесты), жду результат.

## Итог (25.12.2026)

### Сделано

FootConfirmTests.cs, было 349 строк кода, 12 Fact:

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| FootConfirmTests.Confirm.cs | 111 | 3/0 |
| FootConfirmTests.NoConfirm.cs | 96 | 4/0 |
| FootConfirmTests.AccumulationReset.cs | 61 | 2/0 |
| FootConfirmTests.ReconstructedAnkle.cs | 61 | 2/0 |
| FootConfirmTests.NuitrackNames.cs | 67 | 1/0 |
| FootConfirmTests.Helpers.cs (константы Step, OutM) | 8 | 0/0 |

StopPoseTests.cs, было 12 атрибутов (11 Fact + 1 Theory):

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| StopPoseTests.Firing.cs | 98 | 4/0 |
| StopPoseTests.Stillness.cs | 142 | 6/0 |
| StopPoseTests.DemoSearch.cs | 84 | 1/1 |
| StopPoseTests.Helpers.cs (Step, StanceFrame, PoseFrame, SetArm, SetLeg) | 45 | 0/0 |

RitualTrackerTests.cs, было 14 Fact:

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| RitualTrackerTests.FullFlow.cs | 71 | 3/0 |
| RitualTrackerTests.Absence.cs | 63 | 3/0 |
| RitualTrackerTests.Timeout.cs | 72 | 3/0 |
| RitualTrackerTests.States.cs | 55 | 2/0 |
| RitualTrackerTests.Freeze.cs | 56 | 3/0 |
| RitualTrackerTests.Helpers.cs (константы, HoldSteps, TimeoutSteps, J, Pose, Run) | 64 | 0/0 |

RecommendationsTests.cs, было 15 Fact:

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| RecommendationsTests.Rule12.cs | 75 | 3/0 |
| RecommendationsTests.Rule3.cs | 87 | 4/0 |
| RecommendationsTests.Rule45.cs | 66 | 4/0 |
| RecommendationsTests.Limits.cs | 86 | 4/0 |
| RecommendationsTests.Helpers.cs (TodayLocal, UtcDaysAgo, D, A, AssertPick) | 31 | 0/0 |

Сумма атрибутов до: 53 (52 Fact + 1 Theory с 4 InlineData). Сумма после: 53 (52 Fact + 1 Theory). Тела тестов перенесены механической вырезкой диапазонов строк (скрипт .pm/split_f8u5.cjs, CRLF сохранён), имена тестов не менялись; помощники одной группы остались приватными в её файле (WithoutLegs, WithAnkleOrigin, WithNuitrackNames, ToVec, LineAngleDeg), общие вынесены в Helpers как internal static class (конвенция прошлых дроблений T111f8u2). Исходные файлы удалены, копии в .pm/f8u5_backup/.

### Прогнал

- node locfile.cjs по всем 21 новым файлам: 8-142 строк кода, все не больше 200.
- bash copy_check.sh u5 T111f8u5: сборка exit 0, ошибок и предупреждений нет.
- Строки Passed!:
  - Passed!  - Failed:     0, Passed:   994, Skipped:     2, Total:   996, Duration: 2 s - DanceLab.Core.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)

### Неверно или неточно

- Бриф ожидал «Passed ровно 996»; в строке Passed! число Passed: 994 при Skipped: 2 и Total: 996. Это базовое состояние, не потеря тестов: все прошлые прогоны (в том числе t111f4b до этой задачи) показывают те же 994/2/996; Total 996 совпадает, отказов 0.

### Пропущено

- нет.

Прогресс 2026-12-25 03:32: вставка заголовочных комментариев исходных файлов в 4 файла *.Helpers.cs выполнена, идёт прогон проверки.

## Поправка после первого контура: возвращены заголовочные комментарии исходных файлов

В начало каждого из четырёх файлов tests/DanceLab.Core.Tests/*.Helpers.cs поставлен заголовочный комментарий класса из исходного файла (.pm/out/c3/_old/), /// заменены на //, текст комментария не менялся, после блока добавлена пустая строка-отделитель. Существующие документирующие комментарии классов помощников не менялись.

- FootConfirmTests.Helpers.cs: 12 строк из _old/FootConfirmTests.cs (строки 9-20)
- StopPoseTests.Helpers.cs: 7 строк из _old/StopPoseTests.cs (строки 9-15)
- RitualTrackerTests.Helpers.cs: 1 строка из _old/RitualTrackerTests.cs (строка 10)
- RecommendationsTests.Helpers.cs: 5 строк из _old/RecommendationsTests.cs (строки 8-12)

Проверка (bash /c/work/dancelab/.pm/copy_test.sh u5 fixhdr core FootConfirm): build exit 0, строк с ошибками сборки 0, строк с warning в логе сборки 2, тесты DanceLab.Core.Tests по фильтру FootConfirm: Passed 12, Failed 0, Skipped 0.

Итог: заголовочные комментарии возвращены во все 4 файла, сборка и тесты проходят без ошибок.
