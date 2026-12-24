# T111f8sb2: дробление src/DanceLab.Core/Profiles/RitualTracker.cs

Дата: 24.12.2026
Исполнитель: implementer, копия s10-ritualtracker

## Ход работы

- Читаю исходный файл, составляю перечень сущностей.
- Прочитан исходник (295 LOC) и существующие тесты RitualTrackerTests (хелпер Pose, 14 фактов; не меняются).

## Перечень сущностей исходного файла

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Файл и тип |
|---|---|---|---|---|---|
| RitualPhase | перечисление фаз | enum, 8-31 | 24 | нет | RitualPhase.cs (перенос как есть, public) |
| RitualState | состояние одного кадра | класс 33-62 | 28 | BodyMeasures | RitualState.cs (перенос как есть, public) |
| Классификация кадра | мерки из позы, углы сторон, видимость, признак человека | Update 167-187, Finite 385-388 | 27 | BodyMeasures, ReconstructedPose, JointOrigin | RitualFrameAnalysis.cs, internal sealed |
| Образцы и медианы | списки образцов стойки и счётов, медианы, терминальные мерки | поля 109-116, MedianOf 395-403 | 45 | BodyMeasures, RitualTracker.MinMeasures | RitualMeasureSamples.cs, internal sealed |
| Таймаут и уход | первое появление (TimeoutSec), уход (GraceSec) | поля 119, 123; блоки Update 189-210, 221-222 | 22 | RitualTracker.GraceSec, TimeoutSec | RitualTimeoutWatch.cs, internal sealed |
| Фазы и переходы | switch фаз, счёт, удержания, возврат в стойку, заморозка, прогресс, терминальные состояния | поля 107-108, 117-118, 120-121; switch 230-336; ReturnToSettle 353-362; Freeze 364-371; DoneState/TimedOutState 373-383; Clamp01 390-393 | 130 | BodyMeasures, RitualMeasureSamples, публичные константы | RitualPhaseEngine.cs, internal sealed |
| Остаток | публичные константы, HoldSec, конструктор, Reset, оркестрация Update, _lastFrameSec | 71-103, 126-129, 132-151, Update сокращён | ~80 | все выше | остаётся в RitualTracker.cs |

Свитч фаз в исходнике длиннее 80 строк кода, поэтому в движке он разбивается на StepSettle/StepArmsOut/StepArmsUp/StepArmsDown (тела переносятся слово в слово, порядок операторов сохранён).

Новые тесты: RitualFrameAnalysisTests, RitualMeasureSamplesTests, RitualTimeoutWatchTests, RitualPhaseEngineTests (tests/DanceLab.Core.Tests/).

## Размеры (LOC счётчиком, до и после)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Profiles/RitualTracker.cs | 295 | 72 |
| src/DanceLab.Core/Profiles/RitualPhase.cs | новый | 13 |
| src/DanceLab.Core/Profiles/RitualState.cs | новый | 21 |
| src/DanceLab.Core/Profiles/RitualFrameAnalysis.cs | новый | 49 |
| src/DanceLab.Core/Profiles/RitualMeasureSamples.cs | новый | 72 |
| src/DanceLab.Core/Profiles/RitualTimeoutWatch.cs | новый | 37 |
| src/DanceLab.Core/Profiles/RitualPhaseEngine.cs | новый | 199 |
| tests/.../RitualFrameAnalysisTests.cs | новый | 104 |
| tests/.../RitualMeasureSamplesTests.cs | новый | 96 |
| tests/.../RitualTimeoutWatchTests.cs | новый | 64 |
| tests/.../RitualPhaseEngineTests.cs | новый | 141 |
| tests/.../RitualTrackerTests.cs (не менялся) | 317 | 317 |

RitualPhaseEngine 199 LOC: под жёстким потолком 200, выше идеала 180 за счёт четырёх приватных Step-методов фаз; дальнейшее дробление разорвало бы связность автомата.

Новые факты: 7 + 6 + 6 + 7 = 26; ожидание Core 663 → 689.

## Проверка

copy_check s10-ritualtracker sb2, финальный прогон: build exit 0 (без ошибок и предупреждений), test exit 0.

- `Passed! - Failed: 0, Passed: 687, Skipped: 2, Total: 689 - DanceLab.Core.Tests.dll` (было 663, выросло ровно на 26 новых фактов)
- `Passed! - Failed: 0, Passed: 57 - DanceLab.Capture.Tests.dll`
- `Passed! - Failed: 0, Passed: 9, Skipped: 1, Total: 10 - DanceLab.Voice.Tests.dll`
- `Passed! - Failed: 0, Passed: 901 - DanceLab.View.Tests.dll`

Первый прогон: 1 новый факт падал (FreshWatch_NeverExpires: IsExpired до MarkPresent, вне контракта класса); факт заменён на RepeatedAbsentFrames_KeepAbsenceStartAtFirst, второй прогон полностью зелёный.

## Итог

### Сделано

- RitualTracker.cs (295 → 72 LOC) разбит на сущности, код перенесён слово в слово, публичная поверхность (enum RitualPhase, класс RitualState, константы, HoldSec, конструктор, Reset, Update) прежняя, другие существующие файлы не менялись:
  - RitualPhase.cs (перенос enum), RitualState.cs (перенос класса состояния кадра);
  - RitualFrameAnalysis.cs, internal: классификация кадра (мерки, углы сторон, видимость, признак человека) + Finite;
  - RitualMeasureSamples.cs, internal: образцы стойки и счётов, медианы, мерки Done и TimedOut + MedianOf;
  - RitualTimeoutWatch.cs, internal: первое появление (TimeoutSec) и уход (GraceSec);
  - RitualPhaseEngine.cs, internal: фазы и переходы по кадрам, счёт, удержания, возврат в стойку, заморозка, прогресс, терминальные состояния; свитч разбит на StepSettle/StepArmsOut/StepArmsUp/StepArmsDown (исходный Update был длиннее лимита 80 строк на метод);
  - в RitualTracker.cs остались константы, Reset и оркестрация Update, _lastFrameSec.
- Новые тесты (xunit): RitualFrameAnalysisTests 7 фактов, RitualMeasureSamplesTests 6, RitualTimeoutWatchTests 6, RitualPhaseEngineTests 7.
- Числа тестов: Core 663 → 689 (ровно +26), Capture 57, Voice 10, View 901 — без изменений.
- Размеры после: все затронутые и новые файлы до 200 LOC (таблица выше); RitualTrackerTests не менялся.

### Неверно или неточно

- RitualPhaseEngine.cs 199 LOC: в пределах жёсткого потолка 200, но выше идеала 80-180; дальнейшее дробление разорвало бы связный автомат фаз.
- В движке и часах константа Epsilon = 1e-9 продублирована приватным членом (в исходнике была одной приватной константой RitualTracker); значения одинаковы.
- Тела фазовых случаев переносом слово в слово сохранены операторы, но обёрнуты в приватные методы Step* и обращения к полям заменены вызовами RitualMeasureSamples (Add/Complete/Clear) — минимальные адаптации, разрешённые брифом.

### Пропущено

- нет.
