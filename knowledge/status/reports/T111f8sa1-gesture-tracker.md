# T111f8sa1: разбор src/DanceLab.Core/Gestures/GestureTracker.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s1-tracker (ветка s1-tracker, от main 601576a)

Ход работы: (заполняется по ходу)

## Разбор исходника (шаг 2)

Исходник: src/DanceLab.Core/Gestures/GestureTracker.cs, 684 строк кода (счётчик locfile.cjs).
В файле 4 типа: PointingHand (enum), PointingState, GestureFrame, GestureTracker.
Замечание: тяжёлые ступени спокойного луча (One Euro, заморозка, покой курсора, точка
остановки) уже вынесены в RaySmoother.cs (RaySmoother, CursorFreeze, CursorCalm,
StillPointDetector); в GestureTracker осталась связка этих ступеней с выданным лучом.

Сущности:

| Сущность | Обязанность | Члены в исходнике (строки) | Код, строк | Новый файл и тип |
| --- | --- | --- | --- | --- |
| Контракт кадра наведения | Данные состояния наведения | enum 9-19, PointingState 22-159 | ~90 | PointingState.cs: PointingHand, PointingState |
| Выбор указывающей руки | Условие «рука направлена к экрану» и удержание руки | Directed 978-988; блок 580-603; поля 378-381; константы 195-211 | ~35 | PointingHandTracker.cs: PointingHandTracker |
| Спокойный луч | Связка сглаживания, заморозки, остановки и покоя с выданным лучом | блоки 604-619 и 637-699; Direction 1035-1076, DirectionVector 1083-1094, Clamp 1078-1081; поля 386-404; CenterHeightM 189-193 | ~150 | CalmRayTracker.cs: CalmRayTracker |
| Вторая рука в стороне | Условие SideArmOut и счётчик подтверждений | блок 701-745; SideArmOut 998-1033, ArmAngleDeg 990-996; поля 429-433; константы 350-372 | ~60 | SideArmTracker.cs: SideArmTracker |
| Кивок и покачивание по углам лица | Базы yaw/pitch, окно размаха, гейт кивка | блок 765-889; ResetAngleState 471-482, NoteAnglesAbsent 484-501, PeakToPeak 514-536; поля 411-426; константы 294-314 | ~140 | HeadAngleGestures.cs: HeadAngleGestures |
| Кивок и покачивание по сдвигу точки | База точки головы, взводы пути без углов | блок 891-973; ResetPointState 503-512; поля 405-410; константы 285-289, 329-333 | ~85 | HeadPointGestures.cs: HeadPointGestures |
| Кулдаун жестов | Общий таймер паузы между жестами | cooled 767; огни 845, 869, 934, 953; сброс 465 | ~15 | GestureCooldown.cs: GestureCooldown |
| Остаётся в исходнике | Оркестрация Update: человек есть/нет, сырой луч, сборка PointingState; Reset; GestureFrame; все публичные константы | 181-1095 (остаток) | ~190 | GestureTracker.cs: GestureFrame, GestureTracker |

Пороги констант остаются публичными членами GestureTracker (публичная поверхность не
меняется), новые типы получают их через параметры конструктора; кулдаун общий для обоих
путей головы, поэтому он отдельный тип с одним экземпляром на оба.

## Вынесение (шаги 3-4)

Созданы файлы: PointingState.cs, GestureCooldown.cs, PointingHandTracker.cs,
SideArmTracker.cs, HeadPointGestures.cs, HeadAngleGestures.cs, CalmRayTracker.cs.
GestureTracker.cs переписан: оркестрация, все публичные константы на месте, публичная
поверхность прежняя (Update, Reset, константы, GestureFrame). Код перенесён слово в слово;
менялись только обращения к членам (пороги идут через параметры конструктора), using,
шапки файлов. Отступление: кадр без человека выделен в приватный AbsentFrame, чтобы Update
остался в пределах 80 строк кода.

Новые тесты: GestureCooldownTests (4 факта), PointingStateTests (4), PointingHandTrackerTests (5),
SideArmTrackerTests (4), HeadPointGesturesTests (4), HeadAngleGesturesTests (6),
CalmRayTrackerTests (5). Всего 32 новых факта; было 597 в DanceLab.Core.Tests, ожидается 629.
Прежние тесты не менялись.

Проверка copy_check запущена: сборка решения и все тесты (логи .pm/out/sa1_*.out).

## Проверка (шаги 5-7)

Первая сборка: 4 ошибки CS0102 в двух новых тестах (конфликт имён: константа Step и метод
Step); переименованы методы в Feed. Вторая сборка чистая, но тест SideArm_HandSwitch_RestartsWindow
падал: в самом тесте handPrev после смены руки передавался прежним в каждом кадре; исправлено
(кадр 5 handPrev Right, дальше Left). Третий прогон:

- build exit 0, ошибок сборки 0, предупреждений нет;
- Passed! DanceLab.Core.Tests: Failed 0, Passed 627, Skipped 2, Total 629;
- Passed! DanceLab.Capture.Tests: Failed 0, Passed 57, Total 57;
- Passed! DanceLab.Voice.Tests: Failed 0, Passed 9, Skipped 1, Total 10;
- Passed! DanceLab.View.Tests: Failed 0, Passed 901, Total 901;
- test exit 0.

Число тестов DanceLab.Core.Tests: было 597 (567 Fact + 2 SkippableFact + 28 InlineData), стало 629:
выросло ровно на 32 новых факта.

## Таблица размеров (строк кода, счётчик locfile.cjs)

| Файл | До | После |
| --- | --- | --- |
| src/DanceLab.Core/Gestures/GestureTracker.cs | 684 | 187 |
| src/DanceLab.Core/Gestures/PointingState.cs | новый | 60 |
| src/DanceLab.Core/Gestures/GestureCooldown.cs | новый | 25 |
| src/DanceLab.Core/Gestures/PointingHandTracker.cs | новый | 75 |
| src/DanceLab.Core/Gestures/SideArmTracker.cs | новый | 121 |
| src/DanceLab.Core/Gestures/HeadPointGestures.cs | новый | 119 |
| src/DanceLab.Core/Gestures/HeadAngleGestures.cs | новый | 189 |
| src/DanceLab.Core/Gestures/CalmRayTracker.cs | новый | 181 |
| tests/DanceLab.Core.Tests/GestureCooldownTests.cs | новый | 38 |
| tests/DanceLab.Core.Tests/PointingStateTests.cs | новый | 79 |
| tests/DanceLab.Core.Tests/PointingHandTrackerTests.cs | новый | 89 |
| tests/DanceLab.Core.Tests/SideArmTrackerTests.cs | новый | 88 |
| tests/DanceLab.Core.Tests/HeadPointGesturesTests.cs | новый | 72 |
| tests/DanceLab.Core.Tests/HeadAngleGesturesTests.cs | новый | 82 |
| tests/DanceLab.Core.Tests/CalmRayTrackerTests.cs | новый | 111 |

Исходный файл стал 187 строк кода, вопрос «необходимо ли держать длиннее 200» не встаёт.

## Итог

- Сделано: семь сущностей вынесены из GestureTracker.cs (см. таблицу сущностей), 7 новых
  файлов исходников, 7 файлов тестов на 32 факта, сборка без ошибок и предупреждений,
  все тесты зелёные.
- Неверно или неточно: код перенесён слово в слово с двумя оговорками. Кадр без человека
  выделен в приватный AbsentFrame (иначе Update вышел бы за 80 строк кода). В новых файлах
  пороги идут через параметры конструктора вместо прямых ссылок на константы GestureTracker,
  а незначащие «!» у суставов убраны там, где параметры уже ненулевые. Существующий
  перегруженный метод Direction(ReconstructedJoint, ReconstructedJoint, ...) был и остаётся
  без вызовов (мёртвый код в исходнике, перенесён как есть в CalmRayTracker).
- Пропущено: нет.

