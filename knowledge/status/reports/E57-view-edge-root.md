# E57a: корень танцора в ScreenBox и зум у края (T49)

- Статус: завершена
- Дата: 2026-11-24
- Файлы (4): src/DanceLab.View/ScreenBox.cs, src/DanceLab.View/FrameFollower.cs,
  tests/DanceLab.View.Tests/FrameFollowerTests.cs, tests/DanceLab.View.Tests/ScreenBoxTests.cs (новый)

## Итог
- ScreenBox: поле `RootX` (S45) + шестой необязательный параметр конструктора
  `double rootX = double.NaN`, XML-комментарии дополнены.
- FrameFollower.Update: `TryGetNearestFrame` возвращает также `rootU` того же ближайшего
  кадра (через `CamTrack.TryGetRootNearest`, 0.05 с); в `ScreenBox` передаётся
  `RootX = windowW/2 + (rootU − videoW/2)·s·z + smoothedPanX`, без кадра — NaN.
  Зум у края (S46): зум по рамке стал `zFrame`, затем `cV` с запасом головы при
  прежнем зуме, `dU/dV`, `zX/zY` (порог 1e-6, иначе MaxTotalZoom), итог
  `z = clamp(max(zFrame, zX, zY), 1, MaxTotalZoom)`; панорама и LastTarget — с итоговым z.
- Тесты: ScreenBox_RootX_DefaultIsNaN (новый ScreenBoxTests.cs);
  RootXFollowsCurrentFrame, ZoomGrowsNearFrameEdge, ZoomUnchangedInFrameCenter
  (FrameFollowerTests.cs). Ассерт гигантского танцора в
  Clamps_ZoomBetween1And9_PanWithinContent обновлён под S46: вместо клампа 1.0 зум
  поднимается до zY = 360/(2·154.325) ≈ 1.166 (окно с центром на танцоре не влезает
  в кадр по вертикали).

## Прогон
- Попытки `dotnet build tests/DanceLab.View.Tests` во время чужой правки SceneFollower
  падали CS7036 в tools/player_trial/GhostCanvas.cs:301 (не мои файлы); 6 повторов с
  паузами 25/40/60/150/180 с. Параллельно мои тесты проверены временным проектом вне
  репозитория (22/22). После завершения чужой правки:
- `dotnet build tests/DanceLab.View.Tests` — 0 предупреждений, 0 ошибок.
- `dotnet test tests/DanceLab.View.Tests` (без --no-build) — 43/43 зелёные.
- Мои классы фильтром (FrameFollowerTests + ScreenBoxTests) — 22/22.

## Заметки
- Ошибку первого расчёта zY (0.0275 вместо 0.1·0.25 = 0.025 по паддированному vMax)
  нашла прогоном, ассерт исправлен по фактической формуле кода.
