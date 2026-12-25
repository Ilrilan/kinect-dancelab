# E57b: SceneFollower по рамке, позе и корню (T49)

- Статус: в работе
- Начато: 2026-11-24
- Файлы: src/DanceLab.View/SceneFollower.cs, tests/DanceLab.View.Tests/SceneFollowerTests.cs

## Ход работы

- Прочитана спека specs/player/player.md (S44, S45, Contract «Доведения по финальному туру»), SceneFollower.cs, SceneFollowerTests.cs, FrameFollower.cs (read-only), ScreenBox.cs (read-only).
- База до правок: dotnet build tests/DanceLab.View.Tests — 0 предупреждений, 0 ошибок; dotnet test — 34/34.
- Замечена проблема брифа: tests/DanceLab.View.Tests.csproj содержит ProjectReference на tools/player_trial/PlayerTrial.csproj (для MediaQuirksTests), а GhostCanvas.cs:301 вызывает старую сигнатуру SceneFollower.Update. Править GhostCanvas запрещено → команда проверки из брифа упрётся в чужой файл. Проверю отдельно и отражу в отчёте.
- Найдено grep-ом: FollowerGain используется только внутри SceneFollower.cs (ни src, ни tests больше не ссылаются) → удаляю, заменяю документацией правила gain.

## Результат (2026-11-24)

- SceneFollower.cs переписан: новая сигнатура Update (15 параметров, S44/S45), базовый масштаб по высоте рамки, поправки fitH/fitW по габариту позы с допуском Tolerance = 30, пол = feetY, центр = rootXpx, запасный вид без рамки прежний; двухзвенное сглаживание цели камеры с gain = min(0.5, 0.2·sliderZoom); FollowerGain удалён, XML-комментарии переписаны.
- SceneFollowerTests.cs переписан: 8 тестов (было 3) — базовый масштаб, поправка по ширине, по высоте, меньшая из двух, габарит 0/NaN, запасный вид, двухзвенное сглаживание с независимым пересчётом (1e-9) и Reset, сходимость на x3 быстрее x1.
- Сборка src/DanceLab.View: 0 предупреждений, 0 ошибок.
- Проверка из брифа dotnet build tests/DanceLab.View.Tests: НЕ проходит — 1 ошибка в tools/player_trial/GhostCanvas.cs(301): старая сигнатура SceneFollower.Update (CS7036). Файл по брифу править нельзя, его переводит следующая задача (T50). До правок собиралось и давало 34/34.
- Тесты проверены через временный xunit-харнесс вне репо (ссылка на src/DanceLab.View.csproj): 8/8 зелёные, 0 упавших.
- Ожидаемое число тестов проекта после перевода GhostCanvas (T50): 34 − 3 + 8 = 39.
