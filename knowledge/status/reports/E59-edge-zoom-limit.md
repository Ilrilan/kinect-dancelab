# E59: предел роста зума у края (S46)

Статус: в работе
Бюджет: 2 файла (FrameFollower.cs, FrameFollowerTests.cs), 15 минут.

## План
- FrameFollower: константа EdgeZoomHeadroom = 1.2, новая формула итогового зума (zEdge = min(zFrame*1.2, max(zX,zY)); z = max(1, min(MaxTotalZoom, max(zFrame, zEdge)))).
- Тесты: переделать ZoomGrowsNearFrameEdge, добавить ZoomNearEdgeIsBounded, проверить старые тесты.

## Прогресс
- [2026-11-24] Начало: файл статуса создан, читаю FrameFollower.cs и тесты.
- [2026-11-24] Спека S46 прочитана (specs/player/player.md, сценарий и контракт): формула
  брифа эквивалентна контракту. Правки в FrameFollower.cs внесены: константа
  EdgeZoomHeadroom = 1.2, zEdge = min(zFrame*1.2, max(zX,zY)), z = clamp(max(zFrame, zEdge)),
  XML-комментарии дополнены.
- [2026-11-24] Тесты: ZoomGrowsNearFrameEdge переделан (bbox 330..470, zX = 2.4, верхняя
  граница зум по рамке · 1.2 + 0.01, центр в окне ±1 px), добавлен ZoomNearEdgeIsBounded
  (bbox 40..180, зум ограничен зумом по рамке · 1.2 + 0.01, не равен MaxTotalZoom).
- [2026-11-24] Прогон: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок;
  dotnet test tests/DanceLab.View.Tests — 44/44 зелёные (43 прежних + 1 новый;
  Clamps_ZoomBetween1And9_PanWithinContent и ZoomUnchangedInFrameCenter остались зелёными
  без пересчёта: zY гигантского танцора 1.166 < zFrame·1.2, ожидание не изменилось).

Статус: завершено. Файлы: src/DanceLab.View/FrameFollower.cs,
tests/DanceLab.View.Tests/FrameFollowerTests.cs. Не коммитил (по брифу).
