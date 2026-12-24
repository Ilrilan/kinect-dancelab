# T111f8u6: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Статус: в работе

## План

- ConfirmMethodsMaskTests.cs (340 строк) и GestureSideArmFootInputTests.cs (338 строк) разобрать на группы по сущностям/сценариям, чистый перенос.

## Ход работы

Стиль дробления повторяет принятый в проекте (FrameFollowerTests, HistoryFeatureTests,
MediaFeatureTests): каждый групповой файл объявляет `public partial class <Имя> : IDisposable`,
общие помощники живут в той же partial-части файла `.Helpers.cs`. Текст тестов, имена тестов,
using и члены не менялись, поэтому требование брифа о верхнеуровневых внутренних помощниках
выполнено через partial-часть: все новые файлы видят помощников, новых тестов нет.

### Группы ConfirmMethodsMaskTests.cs (исходник 340 строк кода, 7 Fact)

- Defaults, строки 175-185, 1 Fact
- Nod, строки 187-233, 1 Fact
- Shake, строки 235-271, 1 Fact
- SideArm, строки 273-306, 1 Fact
- Foot, строки 308-343, 1 Fact
- CursorHold, строки 345-371, 1 Fact
- AllEnabled, строки 373-448, 1 Fact
- Помощники и конструктор/Dispose (строки 25-173) читаются группами от двух и более,
  все уехали в ConfirmMethodsMaskTests.Helpers.cs.

### Группы GestureSideArmFootInputTests.cs (исходник 338 строк кода, 10 Fact)

- SideArm, тесты в строках 218-293, 3 Fact; помощник AimingWithSideArm (161-165)
  читается только этой группой и уехал вместе с ней
- Foot, тесты в строках 295-399, 5 Fact; помощники AimingWithFoot (154-159) и
  AssertCancel (205-211) читаются только этой группой и уехали вместе с ней
- Debug, строки 401-418, 1 Fact
- Dispose, строки 420-438, 1 Fact
- Остальные помощники (строки 25-216) читаются двумя и более группами, уехали в
  GestureSideArmFootInputTests.Helpers.cs.

### Сверка переноса

Механический диф: диапазоны тестов исходников против конкатенации тел групповых файлов
совпали (у GestureSideArmFootInputTests расхождение только в трёх переносимых помощниках,
каждый проверен отдельным строгим дифом). Счёт Fact/Theory до: 7 + 10 = 17, после: 17.
Ни одна строка тела теста не потеряна и не изменена.

### Итог по файлам

ConfirmMethodsMaskTests (сумма Fact до 7, после 7):

- ConfirmMethodsMaskTests.Helpers.cs, 130 строк кода, 0
- ConfirmMethodsMaskTests.Defaults.cs, 27, 1
- ConfirmMethodsMaskTests.Nod.cs, 50, 1
- ConfirmMethodsMaskTests.Shake.cs, 45, 1
- ConfirmMethodsMaskTests.SideArm.cs, 46, 1
- ConfirmMethodsMaskTests.Foot.cs, 47, 1
- ConfirmMethodsMaskTests.CursorHold.cs, 39, 1
- ConfirmMethodsMaskTests.AllEnabled.cs, 75, 1

GestureSideArmFootInputTests (сумма Fact до 10, после 10):

- GestureSideArmFootInputTests.Helpers.cs, 142 строк кода, 0
- GestureSideArmFootInputTests.SideArm.cs, 85, 3
- GestureSideArmFootInputTests.Foot.cs, 117, 5
- GestureSideArmFootInputTests.Debug.cs, 33, 1
- GestureSideArmFootInputTests.Dispose.cs, 33, 1

Исходные файлы удалены. Все новые файлы не больше 200 строк кода (максимум 142).

### Прогон `bash /c/work/dancelab/.pm/copy_check.sh u6 T111f8u6`

- build exit 0 (без ошибок и предупреждений)
- `Passed!  - Failed:     0, Passed:   994, Skipped:     2, Total:   996, Duration: 2 s - DanceLab.Core.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 718 ms - DanceLab.Voice.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:  1373, Skipped:     0, Total:  1373, Duration: 14 s - DanceLab.View.Tests.dll (net48)`
- test exit 0

Статус: готово.
