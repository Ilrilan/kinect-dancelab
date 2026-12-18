# T109k — ядро: поза остановки танца

## Ход работы

- 19:12 — старт: читаю спеку specs/player/trial-dance-flow.md (строки 49-101) и код Canonical.
- 19:21 — спека и код прочитаны. Ключевые решения: (1) вертикаль мира в системе торса = (basis[1], basis[4], basis[7]) — Y-компоненты осей left/up/fwd из basis (это transpose(basis)·(0,1,0) при чтении осей как столбцов); беру через frame.TorsoFrame(), при отсутствии basis — по lean/roll/heading. (2) «угол с вертикалью» для костей — угол с вертикальной ПРЯМОЙ (acos|dot|): висящие вниз руки стойки 8° дают ~8°, иначе стойка не прошла бы «левое плечо ≤ 30°». (3) Update возвращает Fired ровно один кадр, свойство State держит Fired до Reset. Пишу StopPoseTracker.cs, StopPoseSearch.cs, StopPoseDemo.cs, StopPoseTests.cs.
- 19:26 — код написан, сборка и тесты прогнаны. Core и View собираются 0/0; Core.Tests 233/233 (14 новых StopPoseTests), Voice.Tests 6 прош/1 пропущен. Сборка sln и sln-тесты падают только на DanceLab.Capture.Nuitrack (в копии нет папки data с nuitrack-sdk) — не чинил, по брифу.

## Итог

### Сигнатуры (новые файлы, DanceLab.Core/Canonical/)

- `StopPoseTracker.cs`: `StopPoseParams` — публичные поля с числами из спеки: HoldSec 4.0, GraceSec 0.3, ArmMinDeg 30.0, ArmMaxDeg 65.0, ArmSidewaysMin 0.5, OtherArmMaxDeg 30.0, TorsoLeanMaxDeg 15.0, LegsMaxDeg 25.0, StillDeg 8.0, StillRootM 0.15; `enum StopPoseState { None, Holding, Fired }`; `StopPoseTracker`: конструкторы `()` и `(StopPoseParams)`, свойства `State`, `HeldSec`, `HoldStartTrackSec` (NaN, пока поза не началась), `Reset()`, `StopPoseState Update(double wallSec, double trackSec, CanonicalFrame? user)`. Там же internal `StopPoseCondition` (PoseHolds / Anchor / StillnessBroken) — общее условие позы и неподвижности для трекера и поиска.
- `StopPoseSearch.cs`: `IReadOnlyList<(double FromSec, double ToSec)> Find(CanonicalTrack track, StopPoseParams p, double speed)`; speed должен быть конечным положительным, иначе ArgumentException.
- `StopPoseDemo.cs`: `CanonicalFrame Pose()`, `public const double ArmDeg = 45.0`.
- `tests/DanceLab.Core.Tests/StopPoseTests.cs`: 14 тест-кейсов (10 Fact + Theory на 4 варианта).

### Как построен демо-кадр

StopPoseDemo.Pose() повторяет стойку RitualDemo (голова 1.70, шея 1.52, плечи ±0.20 на 1.42, SpineBase 0.95, бёдра ±0.10 на 0.92, колени ±0.11 на 0.50, лодыжки ±0.11 на 0.09; константы скопированы с комментарием — зависимости Canonical→Profiles нет): левая рука вдоль тела 8°, правая вбок 45° от вертикали в сторону правой руки (−X), торс вертикален, корень (0,0). Кадр канонизируется настоящим Canonicalizer.ToCanonical (legLength 0.830119 м, пол 0) — тот же путь, что у живого игрока: кости единичные и валидные, basis единичный, heading 0, lean 0. Правое плечо в кадре даёт угол 45.0° с вертикалью, вбок 0.707, вперёд/назад 0 — внутри окна 30–65°; прохождение условия проверено и прямыми проверками углов, и трекером (срабатывание ровно одним кадром).

### Соглашения, которых в коде не было (выбор)

1. Вертикаль мира в системе торса = Y-компоненты осей left/up/fwd из basis, то есть (basis[1], basis[4], basis[7]) — это транспонированная basis (оси как столбцы) на (0,1,0); беру через frame.TorsoFrame(), при отсутствии basis — по lean/roll/heading (у развалившегося кадра кости невалидны, условие и так нарушено).
2. «Угол кости с вертикалью» — угол с вертикальной ПРЯМОЙ (acos|dot|): руки стойки, висящие вдоль тела, дают ~8°, иначе «левое плечо ≤ 30°» не выполнялось бы ни в какой стойке.
3. StillRootM (метры) сравнивается с долями длины ноги root.forward/root.side напрямую, как записано в спеке (длины ног в CanonicalFrame нет, перевод единиц не вводил).
4. «Fired ровно один кадр» и «Fired держится до Reset» согласованы так: Update возвращает Fired ровно один раз (кадр достижения HoldSec), свойство State держит Fired до Reset.
5. В StopPoseSearch запас GraceSec масштабируется скоростью (GraceSec·speed — те же реальные секунды, что и HoldSec·speed).

### Ожидания строки 97 спеки — все подтвердились

Поза с нуля: Fired ровно один кадр на 4.0 с, HoldStartTrackSec = trackSec первого кадра; часы трека вдвое медленнее (старт wall 10 / track 5): Fired на wall 14.0, HoldStartTrackSec = 5.0; рука опустилась: счёт заново, Fired на 3.0+4.0 = 7.0; стойка за 10 с — ни одного Fired; движение другой руки > StillDeg — ни одного Fired; нарушение 0.2 с не сбрасывает (Fired на 4.0), 0.4 с сбрасывает (Fired на 1.4+4.0 = 5.4); без человека 0.4 с — всё сброшено (None, NaN, счёт заново, Fired на 2.6+4.0 = 6.6); поиск: интервал 5 с находится при (speed 1, HoldSec 4) и (speed 0.5, HoldSec 8), не находится при (1, 6) и (0.5, 12); границы найденного интервала 2.5–7.5. Расхождений с правилами спеки нет. Дополнительно один тест сверх списка (RootShiftBeyondStillRootMPreventsFiring) — на ветку неподвижности корня StillRootM.

### Сборка и тесты

- `dotnet build src/DanceLab.Core/DanceLab.Core.csproj`: 0 предупреждений, 0 ошибок. `DanceLab.View`: 0/0.
- `dotnet test tests/DanceLab.Core.Tests`: 233 пройдено, 0 не пройдено (включая 14 новых), ~0.66 с.
- `dotnet test tests/DanceLab.Voice.Tests`: 6 пройдено, 1 пропущен (Fixtures_RecognizedAsTheirPhrases — пропускался и до правок), 0 не пройдено.
- `dotnet build DanceLab.sln`: не подтвердил — 8 ошибок CS0246 и 1 предупреждение MSB3245, все в DanceLab.Capture.Nuitrack: не найдена nuitrack.net.dll из data/third_party/nuitrack-sdk (папки data в копии нет, по брифу не чинить). К моим файлам ошибок нет.
- `dotnet test DanceLab.sln`: не подтвердил, нет данных — выполнение падает на сборке Nuitrack; tests/DanceLab.Capture.Tests и tests/DanceLab.View.Tests не выполняются по той же причине (ссылаются на Nuitrack напрямую или через PlayerTrial).
