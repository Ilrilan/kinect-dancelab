# T84 — Наставник в три четверти (GestureLeader.TurnRad)

Задача: развернуть наставника обучения на 3/4 (45°, взгляд π + TurnRad),
правая рука в мире смотрит на зрителя (в системе торса −TurnRad).
Спека: `specs/player/trial-gesture-menu.md`, S81, `GestureLeader` / `GestureLeader.PoseAt`.
Бюджет: 2 файла, 20 минут. Код заготовлен в `C:\Users\ilril\AppData\Local\Temp\t84_code.txt`.

- [x] A. GestureLeader — часть 1 в `src/DanceLab.Core/Gestures/GestureLeader.cs` (константа TurnRad, HeadingRad = π + TurnRad, RightArmDir с −TurnRad, доки)
- [x] B. тесты — часть 2 в `tests/DanceLab.Core.Tests/GestureTests.cs` (2 заменены, 1 добавлен: Leader_BodyTurnedThreeQuarters_RightSideToViewer)
- [x] C. сборка `dotnet build DanceLab.sln` — 0 предупреждений, 0 ошибок
- [x] D. тесты `dotnet test tests/DanceLab.Core.Tests` — 146/146 пройдено, 0 не пройдено
- [x] E. регрессия pregame — `RESULT: PASS`, 74 ASSERT PASS, 0 FAIL (лог `data/preview/trial-regress-pregame.log`, строки 1180-1261 после последнего старта)
- [x] F. снимки обучения — все 4 созданы: tutorial-point.png 95884 Б, tutorial-dwell.png 99528 Б, tutorial-nod.png 94538 Б, tutorial-shake.png 90301 Б (2026-12-16 15:56-15:58)
