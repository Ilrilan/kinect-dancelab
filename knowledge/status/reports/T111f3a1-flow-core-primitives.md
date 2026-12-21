# T111f3a этап 1: ядро автомата — имена шагов, цели, события, допустимые исходы, подбор по префиксу

## Ход работы

- 16:57 — прочитал спеку `specs/player/trial-play-states.md`, `FlowModel.cs`, `FlowMachine.cs`, `FlowTests.cs`; концы строк CRLF подтверждены. Начал правки ядра.
- 17:06 — создал `PlaySteps.cs` (10 констант шагов, `StopSuffix`, `All` на 14 имён, `IsPlayStep`, `IsPauseStep`, `HasStopSuffix`, `WithStop`, `BaseOf`, `State`) и `Targets.cs` (8 простых констант, 4 префикса, 4 функции составных целей). В `FlowModel.cs` добавил 4 вида-события в `CommandKind` и третий член `AlsoTo` в `FlowEdge`; в `FlowMachine.Send` — подбор строки `Press` по префиксу цели (до последнего двоеточия включительно). Точные ключи имеют приоритет, не-Press по префиксу не ищется, команда в шаге не меняется.
- 17:06 — написал 4 тестовых файла: `PlayStepsTests` (8 фактов), `TargetsTests` (3 факта), `FlowMachineTargetsTests` (5 фактов), `FlowEdgeTests` (3 факта). Все новые файлы переведены в CRLF. Запускаю сборку решения.

## Итог

17:09. Задача выполнена полностью. Сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: код возврата 0 — Core.Tests 532 пройдено / 2 пропущено / 0 не пройдено (534), Capture.Tests 57/0/0, View.Tests 601/0/0 (известный неустойчивый GhostCanvasRootTests прошёл с первого раза, повтор не потребовался), Voice.Tests 9/0/1. Всего 1199 пройдено, 0 не пройдено, 3 пропущено (пропущенные — прежние owner-fixture тесты без данных владельца).

Сделано (все файлы CRLF):

- `src/DanceLab.Core/Flow/PlaySteps.cs` — новый, 123 строки (76 строк кода без комментариев и пустых): константы 10 шагов (`WaitStartPose`, `Countdown`, `Prepare`, `Playing`, `Paused`, `PauseMenu`, `PauseCamera`, `PauseViews`, `Final`, `Preview`), `StopSuffix = ".Stop"`, `All` — 14 имён (10 шагов + `Paused.Stop`, `PauseMenu.Stop`, `PauseCamera.Stop`, `PauseViews.Stop`), `IsPlayStep`, `IsPauseStep` (8 пауз с суффиксом и без), `HasStopSuffix`, `WithStop` (повтор не удваивает), `BaseOf`, `State(name)` → `FlowState.Play(name)`.
- `src/DanceLab.Core/Flow/Targets.cs` — новый, 77 строк (35 кода): 8 простых (`PlayPause`, `PauseCameraScreen`, `PauseViewsScreen`, `PauseSecondRow`, `PauseMainRow`, `PauseScreensClose`, `PauseViewsClose`, `StopPreview`), 4 префикса с двоеточием (`PauseCamera:`, `PauseSecond:`, `PauseViewsCount:`, `Camera:`), 4 функции полного `TargetId` (`PauseCamera(cNN)`, `PauseSecond(n)`, `PauseViewsCount(n)` — число инвариантной культурой, `Camera(cNN)`).
- `src/DanceLab.Core/Flow/FlowModel.cs` — было 88 строк (56 кода), стало 102 (61 кода; проверено дельтами правок). `CommandKind` +4 вида-события в конец (`CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired` — прежние значения 0–10 не сдвинуты), комментарий дополнен («события попытки — источник только Program»). `FlowEdge`: третий позиционный член `IReadOnlyList<FlowState>? AlsoTo = null`; добавлен `using System.Collections.Generic`.
- `src/DanceLab.Core/Flow/FlowMachine.cs` — было 53 строки (32 кода), стало 88 (53 кода). `Send`: точный ключ первым; не найден и вид `Press` и в цели есть двоеточие — второй поиск по ключу до последнего двоеточия включительно; команда в `FlowStep` остаётся с полным `TargetId`; `null` — состояние прежнее. Точные цели без двоеточия и не-`Press` виды по префиксу не ищутся.
- Тесты новые (19 фактов, файлы не меняли `FlowTests.cs`): `PlayStepsTests.cs` (8 фактов, 143 строки), `TargetsTests.cs` (3, 50), `FlowMachineTargetsTests.cs` (5, 141), `FlowEdgeTests.cs` (3, 52).

Отступление от проекта: одно, техническое. В `BaseOf` явная проверка `name == null` перед снятием суффикса — net48 не имеет атрибута `[NotNullWhen]`, и компилятор (TreatWarningsAsErrors) дал CS8602 на тернарнике из проекта; поведение ровно как в проекте («чужие имена как есть», `null` → `null`).

Не подтвердил: ничего. Состав файла и строка таблицы-моста не тронуты (`PlayerFlow*.cs` не менялись, поведение игры прежнее).

Поправка ведущего проекта (21.12.2026, 17:21 мск, первый контур): исправлена опечатка «дельфами» (было в строке о FlowModel.cs). Числа совпали при сверке ведущим: строк кода — FlowModel.cs 56 → 61, FlowMachine.cs 32 → 53, PlaySteps.cs 76, Targets.cs 35; тесты — 114, 39, 114 и 38; фактов 8 + 3 + 5 + 3 = 19. Замечание к следующему этапу: в шапке `PlaySteps.cs` строка «строки таблицы — следующие этапы T111f3b» неточна (строки таблицы — этап 2 задачи T111f3a); исправляется при переносе строк таблицы.

Уточнение по замечанию критика партии 14 (21.12.2026, 17:36 мск): число тестов View в «Итоге» (601) относится к прогону в копии на dabf091 — до влива T111f8i; после влива в основной ветке View 609. Остальные числа подтверждены критиком.
