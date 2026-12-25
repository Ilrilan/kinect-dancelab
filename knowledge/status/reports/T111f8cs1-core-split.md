# T111f8cs1: ядро, раздвижение зон жеста и условие позы остановки

Дата: 25.12.2026. Статус: в работе.

План: два разреза в src/DanceLab.Core (копия cs1-core-split):
1. GestureTargetsMath.cs -> новый internal static класс GestureZoneSeparation (ApplyGaps + SeparatePair + Shrink* + константы Eps/MaxPasses).
2. StopPoseTracker.cs -> тип StopPoseCondition в свой файл без изменений текста и видимости.
Тесты: новый файл GestureZoneSeparationTests.cs, 3-6 фактов.

## Разбор сущностей

Исходник 1: src/DanceLab.Core/Gestures/GestureTargetsMath.cs (202 строки кода, статический класс).

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Зависит от | Файл и имя типа |
|---|---|---|---|---|---|
| расчёт и отбор зон (остаётся) | расширение до минимальной зоны, обрезка краями, выбор зоны курсором, проверка экрана | Build 44-68, BuildStrip 79-103, Pick 109-137, Fits 143-166, Clip 270-284; константы MinZoneFrac, GapFrac, StripGapFrac, HystFrac, MaxTargets, Eps | 119 | Zone, GestureZoneSeparation.ApplyGaps | GestureTargetsMath.cs, public static GestureTargetsMath |
| кластер раздвижения пар зон | соприкасающиеся стороны пар отодвигаются внутрь до зазора GapFrac*height | ApplyGaps 173-192, SeparatePair 194-244, ShrinkLeft/Right/Top/Bottom 246-268, MaxPasses 37-38 | 90 | Zone, GestureTargetsMath.GapFrac, GestureTargetsMath.Eps | Gestures/GestureZoneSeparation.cs, internal static GestureZoneSeparation |

Исходник 2: src/DanceLab.Core/Canonical/StopPoseTracker.cs (201 строка кода, 4 типа).

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Файл и имя типа |
|---|---|---|---|---|
| параметры и состояние (остаётся) | пороги позы, состояние удержания | StopPoseParams 10-22, enum StopPoseState 25, StopPoseTracker 34-152 | 111 | StopPoseTracker.cs, без изменений имён и видимости |
| условие позы и неподвижность | PoseHolds, Anchor, StillnessBroken; HalfLength, RequiredBones | 154-284 | 95 | Canonical/StopPoseCondition.cs, internal static StopPoseCondition, текст и видимость без изменений |

## Ход работы

- Проверка имён поиском: GestureZoneSeparation и GestureZoneSeparationTests в проекте не встречались.
- Проверка поиска констант: Eps читается не только кластером, но и Pick (стр. 121) и Fits (стр. 159), поэтому по условию брифа («константы, которые читает только этот кластер») Eps остаётся в GestureTargetsMath и стал internal; новый класс читает GestureTargetsMath.Eps по образцу GapFrac из брифа. MaxPasses читается только ApplyGaps, переехал в новый класс.
- StopPoseCondition используется также в StopPoseSearch.cs; имя, namespace и видимость прежние, там правок не нужно.
- Вызов ApplyGaps из Build оставлен тем же кодом (ApplyGaps(zones, height)) через using static DanceLab.Core.Gestures.GestureZoneSeparation.
- Опечатка при переносе StopPoseCondition.Bone (index вместо i) найдена по grep до сборки и исправлена.
- split_check: разрез 1 missing 4, все четыре строки это разрешённые брифом изменения (private->internal у Eps и ApplyGaps, квалификация GestureTargetsMath.GapFrac и GestureTargetsMath.Eps в новом классе); разрез 2 missing 0; surplus это шапки новых файлов, using и квалифицированные строки.
- Новые тесты: tests/DanceLab.Core.Tests/GestureZoneSeparationTests.cs, 6 фактов: пара раздвигается до нужного зазора (точная геометрия), зоны не пересекаются, порядок зон сохранён, зоны остаются внутри поля, одна зона не меняется, уже разведённая пара не меняется.

## Проверка

- copy_check.sh cs1-core-split T111f8cs1: build exit 0 (сборка без ошибок и предупреждений), строки Passed! по всем четырём проектам:
  - DanceLab.Core.Tests: Passed 1087, Skipped 2, Total 1089 (было 1083, стало 1089: ровно +6 новых фактов);
  - DanceLab.Capture.Tests: Passed 93, Total 93;
  - DanceLab.Voice.Tests: Passed 22, Skipped 1, Total 23;
  - DanceLab.View.Tests: Passed 2185, Total 2185.

## Таблица размеров (строк кода, до и после)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Gestures/GestureTargetsMath.cs | 202 | 120 |
| src/DanceLab.Core/Gestures/GestureZoneSeparation.cs (новый) | - | 90 |
| src/DanceLab.Core/Canonical/StopPoseTracker.cs | 201 | 111 |
| src/DanceLab.Core/Canonical/StopPoseCondition.cs (новый) | - | 95 |
| tests/DanceLab.Core.Tests/GestureZoneSeparationTests.cs (новый) | - | 94 |

Все затронутые файлы не больше 200 строк кода.

## Неверно или неточно

- split_check разреза 1 даёт missing 4 вместо 0: это ровно те строки, которые меняет сам частный бриф (private->internal у ApplyGaps как «наружу один вход», чтение GapFrac как GestureTargetsMath.GapFrac; Eps по проверке поиска читается ещё Pick и Fits, поэтому остался в GestureTargetsMath и стал internal, а в новом классе квалифицирован). Их текст перечислен в «Ходе работы».
- Точный счётчик тестов ядра «до» отдельным прогоном не снимался (повторные прогоны запрещены брифом): 1083 получено вычитанием 6 новых фактов из 1089 после.

## Пропущено

- нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка T111f8cs1): ошибок 0, предупреждений 0, четыре строки `Passed!`, Core 1087 (ровно 6 новых фактов), View 2185, отказов 0.
- Сравнение строк (split_check.cjs): тип `StopPoseCondition` перенесён без изменений (старый файл 250 строк, не найдено 0, лишние только три строки шапки нового файла); по раздвижению зон не найдено 4 строки, и это ровно те четыре, которые меняет бриф (доступ `Eps`, доступ `ApplyGaps`, уточнение `GapFrac` и `Eps` именем класса); лишние строки: шапка и сводка нового класса и те же четыре строки в новом виде.
- Размеры после задачи: `GestureTargetsMath.cs` 120, `GestureZoneSeparation.cs` 90, `StopPoseTracker.cs` 111, `StopPoseCondition.cs` 95, тесты 94 строки кода.
