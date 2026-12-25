# T111f8u10: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026

## Ход работы

### Шаг 1. Группы по исходным файлам

ProfileTests.cs (334 строки, Fact 11, Theory 0):
- ProfileTests.BodyMeasures.cs, группа «Мерки тела (BodyMeasures)»: строки 12-36 (помощники J, PoseWith), 61-82 (AssertInvalid, AssertMeasuresEqual), тесты 84-163; Fact 6.
- ProfileTests.UserProfile.cs, группа «Профиль и история версий (UserProfile)»: 165-242, 301-332; Fact 3.
- ProfileTests.ProfileMatcher.cs, группа «Сходство и выбор профиля (ProfileMatcher)»: 50-54 (Proportional), 244-299; Fact 2.
- ProfileTests.Helpers.cs, общие помощники (M, Sample, InvalidMeasures): 38-48, 56-59; Fact 0.

EdgePagerTests.cs (368 строк, Fact 17, Theory 0):
- EdgePagerTests.Forward.cs, группа «Листание вперёд»: 61-75, 94-168; Fact 5; сюда перенесён документирующий комментарий класса (строки 9-13).
- EdgePagerTests.Backward.cs, группа «Листание назад»: 170-211; Fact 2.
- EdgePagerTests.ZonesAndReset.cs, группа «Контракт, прогресс, зоны и Reset»: 55-59, 77-92, 213-269; Fact 5.
- EdgePagerTests.CoreConstants.cs, группа «Тесты от констант ядра»: 271-366 (вместе с комментарием T110y0b); Fact 5.
- EdgePagerTests.Helpers.cs, общие помощники (константы HoldSec..RightIn, Feed, CollectEvents): 16-53; Fact 0.

PoseReconstructorTests.cs (290 строк, Fact 15, Theory 0):
- PoseReconstructorTests.LearnedArm.cs, группа «Рука с выученными длинами костей»: 55-65 (Learned), 86-129, 155-202, 282-288; Fact 8.
- PoseReconstructorTests.MeasuredAndReprocess.cs, группа «Измеренные суставы и повторная обработка»: 67-84, 131-153, 204-225; Fact 4.
- PoseReconstructorTests.Nuitrack.cs, группа «Nuitrack»: 227-260; Fact 2.
- PoseReconstructorTests.Leg.cs, группа «Нога как рука»: 262-280; Fact 1.
- PoseReconstructorTests.Helpers.cs, класс Synth целиком (10-51); Fact 0.

PlayerSlotsTests.cs (296 строк, Fact 16, Theory 0):
- PlayerSlotsTests.Attachment.cs, группа «Крепление мест за телами»: 26-121; Fact 5; сюда перенесён документирующий комментарий класса (8-13).
- PlayerSlotsTests.Selection.cs, группа «Выбор свободных тел»: 123-136, 184-278; Fact 7.
- PlayerSlotsTests.EmptySlots.cs, группа «Пустые места»: 138-182, 280-294; Fact 4.
- PlayerSlotsTests.Helpers.cs, общие помощники (B, Frame): 16-24; Fact 0.

Сумма Fact до задачи: 11 + 17 + 15 + 16 = 59.

### Шаг 2. Перенос скриптом (.pm/split_tests.cjs)

Сверка скрипта: ALL OK по всем четырём исходникам; каждая непустая строка исходника
попала ровно в один новый файл (не в счёт: объявление класса, каркас using/namespace
и скобки-разделители, они переэмиссируются каркасом). Сумма Fact по новым файлам
сошлась с исходной по каждому файлу: 11/17/15/16. Исходные файлы удалены.
Кириллица в консольном выводе скрипта отображается битой (кодировка консоли),
сами файлы пишутся в UTF-8 как прочитаны.

### Шаг 3. Проверка

- node C:/work/dancelab/.pm/locfile.cjs: 18 новых файлов, максимум 119 строк кода
  (ProfileTests.BodyMeasures.cs), норма 200 соблюдена.
- bash /c/work/dancelab/.pm/copy_check.sh u10 T111f8u10: exit 0; build exit 0,
  предупреждений 0; test exit 0.
- Journal (.pm/out/T111f8u10_test.out), строки Passed!:
  DanceLab.Core.Tests: Passed 1002, Skipped 2, Failed 0, Total 1004;
  DanceLab.Capture.Tests: Passed 93, Total 93; DanceLab.Voice.Tests: Passed 22,
  Skipped 1, Total 23; DanceLab.View.Tests: Passed 1399, Total 1399.

### Сделано

| исходный файл | новый файл | строк кода | Fact+Theory |
|---|---|---|---|
| ProfileTests.cs (263, Fact 11) | ProfileTests.BodyMeasures.cs | 119 | 6 |
| | ProfileTests.UserProfile.cs | 96 | 3 |
| | ProfileTests.ProfileMatcher.cs | 61 | 2 |
| | ProfileTests.Helpers.cs | 23 | 0 |
| EdgePagerTests.cs (260, Fact 17) | EdgePagerTests.Forward.cs | 82 | 5 |
| | EdgePagerTests.Backward.cs | 42 | 2 |
| | EdgePagerTests.ZonesAndReset.cs | 73 | 5 |
| | EdgePagerTests.CoreConstants.cs | 77 | 5 |
| | EdgePagerTests.Helpers.cs | 34 | 0 |
| PoseReconstructorTests.cs (258, Fact 15) | PoseReconstructorTests.LearnedArm.cs | 115 | 8 |
| | PoseReconstructorTests.MeasuredAndReprocess.cs | 73 | 4 |
| | PoseReconstructorTests.Nuitrack.cs | 43 | 2 |
| | PoseReconstructorTests.Leg.cs | 30 | 1 |
| | PoseReconstructorTests.Helpers.cs (класс Synth) | 42 | 0 |
| PlayerSlotsTests.cs (216, Fact 16) | PlayerSlotsTests.Attachment.cs | 83 | 5 |
| | PlayerSlotsTests.Selection.cs | 90 | 7 |
| | PlayerSlotsTests.EmptySlots.cs | 58 | 4 |
| | PlayerSlotsTests.Helpers.cs | 18 | 0 |

Сумма Fact+Theory до: 11 + 17 + 15 + 16 = 59; после: 59. Theory во всех файлах 0.
Тексты тестов перенесены диапазонами строк скриптом .pm/split_tests.cjs, слово в слово;
исходные файлы удалены; документирующие комментарии классов сохранены в первых файлах
групп (ProfileTests.BodyMeasures.cs, EdgePagerTests.Forward.cs, PlayerSlotsTests.Attachment.cs;
у PoseReconstructorTests комментария класса не было). Классы объявлены partial с прежним
именем, полные имена тестов не изменились.

### Неверно или неточно

- В каждый файл групп добавлена одна директива using static
  DanceLab.Core.Tests.<Имя>TestsHelpers (не было в исходнике): нужна для видимости
  общих помощников, вынесенных по шагу 3 брифа во внутренний тип верхнего уровня.
- У перенесённых общих помощников (ProfileTests.Helpers.cs: M, Sample, InvalidMeasures;
  EdgePagerTests.Helpers.cs: константы HoldSec, EdgeZone, FrameSec, TimeEps, RightOut,
  LeftOut, RightIn, методы Feed, CollectEvents; PlayerSlotsTests.Helpers.cs: B, Frame)
  модификатор private заменён на internal: прямо предписано шагом 3 брифа.
- Пустые строки-разделители между диапазонами групп не перенесены (снятые
  разделители-линии, допустимы по брифу).
- Кириллица в консольном выводе сценария отображалась битой (кодировка консоли);
  содержимое файлов записано корректно, сборка и тесты это подтверждают.

### Пропущено

нет
