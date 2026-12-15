# T74: ядро жестов (GestureTracker / GestureMath / GestureDemo / GestureLeader)

Спека: specs/player/trial-gesture-menu.md, раздел Contract, «Ядро: жесты».
Бюджет: 5 файлов, 35 минут.

- [x] A. GestureMath (src/DanceLab.Core/Gestures/GestureMath.cs)
- [x] B. GestureTracker (src/DanceLab.Core/Gestures/GestureTracker.cs)
- [x] C. GestureDemo (src/DanceLab.Core/Gestures/GestureDemo.cs)
- [x] D. GestureLeader (src/DanceLab.Core/Gestures/GestureLeader.cs)
- [x] E. тесты (tests/DanceLab.Core.Tests/GestureTests.cs)
- [x] F. сборка: dotnet build DanceLab.sln → 0 предупреждений / 0 ошибок
- [x] G. прогон тестов: dotnet test tests/DanceLab.Core.Tests

## Итог (2026-12-15)

- [x] G. прогон тестов: dotnet test tests/DanceLab.Core.Tests → 143 пройдено, 0 не пройдено
      (было 130, добавлено 13 тестов GestureTests).

Сборка: dotnet build DanceLab.sln → 0 предупреждений, 0 ошибок.
Замечание: пункт брифа «правого плеча (индекс 4)» противоречит порядку костей
(uArmL, uArmR, lArmL, lArmR, ...): индекс 4 — это бедро L, а Bones[4] — Y правого
плеча (≈0.05). Проверено по смыслу спеки: Z правого плеча (uArmR) и правого
предплечья (lArmR) ≥ 0.9 — оба ≈0.965 на t=1.0.
