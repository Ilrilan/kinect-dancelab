# T109la — ядро: двенадцать целей на экран

## Ход работы

- 20:05 — бриф прочитан, копия `C:\work\dancelab-wt\t109la` на месте. Начал: читаю `GestureTargetsMath.cs` и `GestureTargetsTests.cs`.
- 20:06 — сверил со спекой в копии (`specs/player/trial-gesture-targets.md`): S98 — «не больше двенадцати целей», контракт в спеке задаёт `MaxTargets = 12`. Код отстаёт. Внёс правки: константа 10 → 12; тест `Contract_NumbersMatchSpec` на 12; тест `Fits_TwelveZones_FalseByCount` заменён двумя — `Fits_TwelveZones_TrueByCount` (двенадцать непересекающихся зон 195 на 195, отдельные экземпляры `Zone` без построения) и `Fits_ThirteenZones_FalseByCount` (тринадцать не проходят).
- 20:07 — сборка решения: 0 предупреждений, 0 ошибок. Тесты решения: все пройдены. Точечный прогон трёх изменённых тестов: 3 из 3.

## Итог

Правки (только в копии `C:\work\dancelab-wt\t109la`):

- `src/DanceLab.Core/Gestures/GestureTargetsMath.cs` — `MaxTargets` 10 → 12 (S98).
- `tests/DanceLab.Core.Tests/GestureTargetsTests.cs` — `Contract_NumbersMatchSpec` ожидает 12; вместо `Fits_TwelveZones_FalseByCount` два теста: `Fits_TwelveZones_TrueByCount` (двенадцать зон проходят `Fits` по числу) и `Fits_ThirteenZones_FalseByCount` (тринадцать — `false`). Остальные тесты не тронуты.

Числа:

- Сборка `DanceLab.sln`: предупреждений 0, ошибок 0.
- Тесты `DanceLab.sln`: не пройдено 0; пройдено — Core.Tests 280, View.Tests 87, Voice.Tests 6 (плюс 1 пропущенный — voice-фикстура, помечена SKIP до задачи), Capture.Tests 45. Всего 418 пройдено, 1 пропущен.
- Точечный прогон трёх изменённых тестов Core.Tests: 3 пройдено, 0 не пройдено.

Не подтвердил: ничего; расхождений с брифом и спекой не найдено (спека правок не требовала — S98 и контракт уже говорят про 12).
