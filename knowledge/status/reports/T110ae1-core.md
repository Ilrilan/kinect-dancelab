# T110ae1 настройки: ядро

## Ход работы

- 14:23 старт; спека `specs/player/trial-settings.md` (раздел «Ядро») и факты `T110ae-facts.md` прочитаны.
- Прочитаны: StopPoseTracker, RitualTracker, RitualLeader, EdgePager, GestureTracker (PageHoldSec), AppearanceStore (образец), RitualDemo, места MainWindow.cs, тесты RitualTrackerTests, RitualDemoTests, StopPoseTests, EdgePagerTests, AppearanceStoreTests.
- Решения по неясностям контракта:
  - `Load` вне границ даёт `Default` (2,5), а не прижимание к границе — прижимание делает только конструктор `TuningSettings`;
  - `Save` пишет с отступами, как у `AppearanceStore` (в контракте механика записи «как у AppearanceStore»; JSON-пример — перечень полей);
  - `RitualDemo.cs` не назван в списке файлов, но перестаёт компилироваться (статический `RitualLeader.ElevationDegAt`) — минимальная правка: класс остался статическим, внутри держит `static readonly RitualLeader` с `DefaultHoldSec`;
  - в контракте названы «RitualLeaderTests» — такого файла нет, руководителя покрывает `RitualDemoTests.cs`, он и переписан под экземпляр;
  - `MainWindow.RitualDemoLimitSec` был `const` от `RitualLeader.DurationSec` — стал `private static readonly double` (const от экземплярного свойства невозможен), потребители — только рантайм-циклы;
  - View-тесты (5 файлов, 17 вызовов `RitualLeader.PoseAt`) — механическая замена на `new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(...)`, поведенчески то же (кадр стойки).
- 14:33 сборка: после двух правок (в TFM нет `double.IsFinite` — заменено на `IsNaN/IsInfinity`; забытый using в TuningSettingsTests) — 0 ошибок, 0 предупреждений.
- 14:37 Core-тесты: 1 отказ `RootShiftBeyondStillRootMPreventsFiring` (сдвиг корня 0,05/с при HoldSec 2,5 больше не успевает пройти StillRootM до срабатывания) — скорость поднята до 0,08/с, инвариант «порог проходится раньше HoldSec» сохранён; повтор 423/0.
- 14:40 полный прогон решения: Core 423, Capture 55, View 288, Voice 9 + 1 пропуск — отказов 0.

## Итог

Сборка решения: 0 ошибок, 0 предупреждений. Тесты: Core 405 → 423 (+18 новых фактов: 9 TuningSettingsTests, 9 TuningStoreTests), отказов 0; Capture 55, View 288, Voice 9 + 1 пропуск — без изменений, отказов 0.

Таблица изменённых сигнатур:

| Было | Стало |
|---|---|
| — | `src/DanceLab.Core/Settings/TuningSettings.cs`: `DefaultHoldSec=2.5`, `MinHoldSec=1.0`, `MaxHoldSec=6.0`, `HoldStepSec=0.5`; `HoldSec { get; }`; `Default`; `TuningSettings(double holdSec)` (прижимает, NaN даёт умолчание); `WithHoldSec(double)`; `StepHold(int)` |
| — | `src/DanceLab.Core/Settings/TuningStore.cs`: `FormatVersion=1`; `DefaultPath` (`<корень>/data/settings/tuning.json`, корень как у AppearanceStore); `Load(string)` (любая порча/версия/не-число/NaN/вне границ → `Default`); `Save(string, TuningSettings)` (каталог, tmp, Replace/Move) |
| `StopPoseParams.HoldSec = 4.0` | `HoldSec = TuningSettings.DefaultHoldSec` (трекер читал параметр на каждом шаге и прежде) |
| `RitualTracker`: без конструктора, `public const double HoldSec = 4.0` | `RitualTracker(double holdSec = TuningSettings.DefaultHoldSec)`; `public double HoldSec { get; }`; 4 чтения внутри — свойство; комментарии «4,0»/«13 секунд» приведены к умолчанию (8,5 с) |
| `public static class RitualLeader`, const `LeaderHoldSec/OutHoldEndSec/LiftUpEndSec/UpHoldEndSec/LowerEndSec/DurationSec`, статические `PoseAt/StepAt/ElevationDegAt` | `public sealed class RitualLeader`, `RitualLeader(double holdSec)`; те же времена — свойства экземпляра (`LeaderHoldSec = holdSec + 0.5`); `PoseAt/StepAt/ElevationDegAt` — экземплярные; `StanceEndSec`, `LiftOutEndSec`, углы, RootHeightM остались const |
| `EdgePager`: `private readonly double holdSec` | `public double HoldSec { get; set; }`, чтение в `Feed` на каждом шаге |
| `GestureTracker.PageHoldSec = 2.0` | удалён вместе с упоминаниями в комментариях (GestureTracker, EdgePager, MainWindow, EdgePagerTests) |
| `MainWindow.RitualDemoLimitSec` const | `private static readonly double` от `new RitualLeader(DefaultHoldSec)` и `DefaultHoldSec` |
| `MainWindow`: 5 мест `RitualLeader.*`, `EdgePager(GestureTracker.PageHoldSec, …)` | временно `new RitualLeader(TuningSettings.DefaultHoldSec)` / `TuningSettings.DefaultHoldSec` с пометкой «T110ae2 заменит на настройку» |
| `RitualDemo` статический | остался статическим, внутри `static readonly RitualLeader Leader = new RitualLeader(TuningSettings.DefaultHoldSec)` |
| тесты: RitualTrackerTests, RitualDemoTests, StopPoseTests, EdgePagerTests, View (GhostCanvas×2, Login×3) | числа шагов/событий от переданного удержания (`TuningSettings.DefaultHoldSec` или явный `holdSec`), инварианты прежние |

Не делал (по брифу — следующая задача): экран «Настройки», чтение настройки при старте, `ApplyTuning`, `SceneSetupShowAccept.NeedHoldSec`, регрессии, шаги с числами удержания в MainWindow.
