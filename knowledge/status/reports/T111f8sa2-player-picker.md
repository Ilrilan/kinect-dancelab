# T111f8sa2: дробление src/DanceLab.Core/Play/PlayerPicker.cs

Дата: 24.12.2026
Статус: завершена

## План

1. Прочитать исходный файл целиком, составить перечень сущностей.
2. Вынести сущности в новые файлы, код слово в слово.
3. Новые тесты в tests/DanceLab.Core.Tests/.
4. Прогнать copy_check.sh, замерить размеры.

## Перечень сущностей исходного файла (467 строк кода)

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| PersonAt | данные человека в кадре (id, глубина, X, Y, мерки) | ctor + 5 свойств (11-36) | 20 | BodyMeasures | PersonAt.cs / PersonAt (public, как было) |
| BuildMatcher | совпадение сложения: окна валидных мерок, медиана, сравнение с известными сложениями | Sample (95-108), WindowState (134-141), _builds (148), _windows (162), SetKnownBuilds-копия (185-199), UpdateWindows (495-540), FindKey (543-554), MatchesBuild (560-587), MatchesAnyBuild (590-601), WindowReady (604-607), PruneBefore (610-613) | 115 | BodyMeasures.Median, ProfileMatcher.Similarity, константы PlayerPicker | BuildMatcher.cs / BuildMatcher |
| PickerSlot | состояние слота игрока/второго (id, потеря, место) | Slot (111-130), ClearSlot (616-621) | 25 | PersonAt | PickerSlot.cs / PickerSlot |
| SlotKeeper | удержание и потеря игрока при заданных сложениях | UpdateSlot (259-333) | 60 | BuildMatcher.Matches, PlayerPicker.PlayerLostSec, FrameOps | SlotKeeper.cs / SlotKeeper |
| EntranceSelector | выбор на входе: ближайший в зоне, кандидат вдвоём | поля входа (151-154), UpdateEntrance (337-390), UpdateEntranceDuo (394-435) | 90 | PlayerPicker.ZoneHalfWidthM/PlayerEnterSec/DuoMaxGapM/DuoEnterSec, FrameOps | EntranceSelector.cs / EntranceSelector |
| NewcomerWatcher | новичок в центре зоны | поля новичка (157-159), UpdateNewcomer (442-492), CloserToCenter (624-629) | 65 | BuildMatcher.MatchesAny, PlayerPicker.CenterHalfWidthM/NewcomerSec/PlayerStandTolM | NewcomerWatcher.cs / NewcomerWatcher |
| FrameOps | чистые помощники кадра: дедупликация, поиск, ближайший | DistinctById (632-651), Find (654-665), Nearer (668-671) | 30 | нет | FrameOps.cs / FrameOps |
| PlayerPicker (остаётся) | дирижёр: константы (публичная поверхность), свойства, SetKnownBuilds/Reset/Update | константы (63-92), свойства (167-180), SetKnownBuilds (185-212), Reset (217-227), Update (230-255), поля | 110 | все сущности выше | PlayerPicker.cs / PlayerPicker |

Новые типы публичные: в DanceLab.Core нет InternalsVisibleTo для тестов, а править существующие
файлы (csproj/AssemblyInfo) запрещено брифом. Публичная поверхность PlayerPicker не меняется.

## Журнал

- 24.12.2026: задача начата, исходник прочитан, перечень сущностей составлен.
- 24.12.2026: 7 новых файлов в src/DanceLab.Core/Play написаны, PlayerPicker.cs переписан,
  сборка DanceLab.Core без ошибок и предупреждений. Пишу тесты новых типов.
- 24.12.2026: 6 тестовых файлов написаны (27 фактов). Прогон DanceLab.Core.Tests: 622
  пройдено, 2 пропущено (старые owner-фикстуры), 0 не пройдено; было 595+2, рост ровно 27.
  Запускаю полную проверку copy_check.sh.
- 24.12.2026: copy_check.sh пройден: build exit 0, test exit 0, все четыре тестовых проекта
  зелёные. Задача завершена.

## Сделано

Сущности и файлы (все в src/DanceLab.Core/Play/, код перенесён слово в слово, менялись только
обращения к членам через параметры/внутренние члены, using, объявления типов и шапки файлов):

- BuildMatcher.cs / BuildMatcher: окна валидных мерок, медиана, совпадение со сложениями.
- PickerSlot.cs / PickerSlot: состояние слота игрока/второго + Clear (бывший ClearSlot).
- SlotKeeper.cs / SlotKeeper: удержание и потеря игрока при заданных сложениях.
- EntranceSelector.cs / EntranceSelector: выбор на входе, ближайший в зоне и кандидат вдвоём.
- NewcomerWatcher.cs / NewcomerWatcher: новичок в центре зоны.
- FrameOps.cs / FrameOps: чистые помощники кадра (DistinctById, Find, Nearer).
- PersonAt.cs / PersonAt: struct вынесен из PlayerPicker.cs без изменений.
- PlayerPicker.cs переписан в дирижёра: публичные константы, свойства, SetKnownBuilds,
  Reset, Update; публичная поверхность прежняя (10 констант, 5 свойств, 3 метода).

Таблица размеров (строк кода без комментариев, счётчик locfile.cjs), до -> после:

| Файл | До | После |
|---|---|---|
| Play/PlayerPicker.cs | 467 | 74 |
| Play/PersonAt.cs | (в PlayerPicker.cs) | 20 |
| Play/PickerSlot.cs | новый | 18 |
| Play/FrameOps.cs | новый | 41 |
| Play/BuildMatcher.cs | новый | 141 |
| Play/SlotKeeper.cs | новый | 75 |
| Play/EntranceSelector.cs | новый | 103 |
| Play/NewcomerWatcher.cs | новый | 71 |
| Tests/BuildMatcherTests.cs | новый | 92 |
| Tests/PickerSlotTests.cs | новый | 47 |
| Tests/FrameOpsTests.cs | новый | 47 |
| Tests/SlotKeeperTests.cs | новый | 95 |
| Tests/EntranceSelectorTests.cs | новый | 82 |
| Tests/NewcomerWatcherTests.cs | новый | 82 |

Новые тесты (xunit, по файлу на тип): BuildMatcherTests 5 фактов, PickerSlotTests 3,
FrameOpsTests 4, SlotKeeperTests 5, EntranceSelectorTests 5, NewcomerWatcherTests 5;
всего 27 новых фактов. Прежние тесты не менялись.

Числа тестов DanceLab.Core.Tests: до 595 пройдено + 2 пропущено (597), после 622 пройдено
+ 2 пропущено (624): рост ровно на 27 новых фактов, 0 не пройдено.

Строки Passed! полной проверки copy_check.sh (в .pm/out/):
- sa2_test.out:Passed!  - Failed: 0, Passed: 622, Skipped: 2, Total: 624 - DanceLab.Core.Tests.dll
- sa2_test.out:Passed!  - Failed: 0, Passed: 57, Skipped: 0, Total: 57 - DanceLab.Capture.Tests.dll
- sa2_test.out:Passed!  - Failed: 0, Passed: 9, Skipped: 1, Total: 10 - DanceLab.Voice.Tests.dll
- sa2_test.out:Passed!  - Failed: 0, Passed: 901, Skipped: 0, Total: 901 - DanceLab.View.Tests.dll
- sa2_build.out: build exit 0 (TreatWarningsAsErrors включён, предупреждений нет).

## Неверно или неточно

- Новые типы объявлены public, хотя в исходнике их прообразы были приватными вложенными:
  в DanceLab.Core нет InternalsVisibleTo для тестов, а править существующие файлы (csproj,
  AssemblyInfo) бриф запрещает; без публичности тесты новых типов невозможны.
- PlayerPicker.cs после дробления 74 строки кода: немного ниже идеального коридора 80-180,
  остальное (74) — дирижёр и публичная поверхность, дробить дальше нечего.
- Локальная переменная player в EntranceSelector.Update переименована в seen (пересечение
  с новым параметром слота player); тела операторов перенесены слово в слово.

## Пропущено

Нет.
