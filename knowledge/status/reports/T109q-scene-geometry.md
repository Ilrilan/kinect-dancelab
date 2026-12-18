# T109q — ядро: геометрия комнаты

## Ход работы

- [старт] Задача получена. Читаю спеку `specs/player/trial-scene.md` (раздел Contract, строки 58-144, сценарии S110 и S112), смотрю образец `ProfileStore`.
- Поправка ПМ принята: пределы решателя только из спеки (строка 142) — на точных лучах ошибка центра меньше 0,01 м, азимут/наклон меньше 0,5 градуса; с шумом 1 градус (фиксированное зерно) ошибка центра меньше 0,15 м; один угол без лучей — Ok ложно; два перепутанных угла — MeanResidualM больше MaxResidualM, Ok ложно.
- [19:19] Прочитаны спека (Contract, строки 58-144, сценарии S110/S112), `ProfileStore`/`ProfileStoreState` (образец хранилища), `ProfileStoreTests` (образец тестов с временной папкой). Конвенции: C# 10, net48, nullable, предупреждения как ошибки; System.Text.Json приходит транзитивно из DanceLab.Capture.
- [19:19] Написаны 10 файлов в `src/DanceLab.Core/Scene/` (Vec3, FloorInfo, FloorGeometry, ScreenPlane, AimRay, ScreenCorner, ScreenSolver + ScreenSolveResult, SceneSettings, SceneStoreState, SceneStore) и `tests/DanceLab.Core.Tests/SceneTests.cs` (15 тестов). Запускаю сборку.
