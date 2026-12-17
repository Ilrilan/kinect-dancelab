# T107f — режим «Два игрока»: устойчивость и правки по приёмке

Статус: в работе. Начало: 2026-12-18 (мск).

## План

- Часть 1 (правки T107e): 1А ZoneProjection (ZoneFrame расширен, AxisCenterX, ZoneScale, удаление ZonePoint/Project + тесты), 1Б окно через ZoneProjection, 1В масштаб зон под строку имени, 1Г скрытие плашки «Совпадение» вдвоём, 1Д снимки game-duo / game-duo-no-video.
- Часть 2 (устойчивость): 2А потеря игрока, 2Б возврат, 2В управляемые демо-тела, 2Г жесты в меню при duo, 2Д дополнения регрессии --regress duo, 2Е снимок game-duo-lost.

## Журнал

- Прочитаны спека trial-duel.md (S5, S6, S8, S10, Contract 2/4/5), trial-labels.md (строка
  «Игровой экран вдвоём»), отчёты T107e (приёмка: три отступления), duo-game-code-facts
  (пункты 3, 9), T107ab (PlayerSlots), T107d (ход попытки), код: ZoneProjection.cs,
  ZoneProjectionTests.cs, MainWindow.cs (UpdateZones/UpdateZoneSide/UpdateLiveDuo/
  StartDuoAttempt/AttemptBodySpots/UpdateGestures/NearestPoseForGestures/RunDuoRegression/
  ApplyStartup/ApplyGameStateForShot/ShotIfRequested), GameChrome.cs (BuildTop/SetScore/
  SetZoneScore/Overlay-плашки), GhostCanvas.cs (RootOf, SetStaticView, ReferenceBounds),
  Program.cs (--game-state), PlayerSlots.cs, TrialScorer.cs. План реализации ясен.

## Решения на своё усмотрение

(заполняется по ходу)
