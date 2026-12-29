# T111f12f: правки по первому контуру ревью T111f12b–T111f12d

Статус: готово, влита в main коммитом 1e0ef691.

План:
1. Тест входа игрового ползка кадра (tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs).
2. Прямой тест узла таблицы голосовой скорости (RecordCardSpeed.SetSpeed).
3. Комментарии: MainWindow.Views.cs:54, ViewsFeature.cs:7, ViewsFeature.cs:252.
4. Имена: VideoFrameStep.cs sliderZoomProvider -> zoomProvider, sliderZoom -> zoom.
5. Имя факта: MainWindowModeViewTests.cs:158.

Ход работы:
- старт, статус создан.
- Прочитаны все целевые файлы; схема события ZoomSelected подтверждена (GameChrome -> ZoomControl,
  смена ползунка рукой поднимает событие, образец ZoomControlTests).
- Внесены правки по пунктам 1-5: новый факт GameZoomSliderInput_ReachesFeatureAndDebugLabel
  (MainWindowStartValuesTests.cs), новый файл RecordFlowNodeSetSpeedTests.cs (прямой вызов
  IRecordFlowNode.SetSpeed на окне, шов не потребовался), комментарии MainWindow.Views.cs:54 и
  ViewsFeature.cs:7 и 250, переименование sliderZoomProvider/sliderZoom -> zoomProvider/zoom в
  VideoFrameStep.cs (места вызова в AttemptParts.cs и VideoFrameStepTests.cs позиционные, правки
  не требуют), имя факта RefreshModeForms_ShowsZoomValueAndWritesStatus.
- Запущен прогон: bash copy_test.sh f12f f12ff view Tests (сборка + все тесты View).

Итог

Сделано
1. Тест входа игрового ползка кадра: tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs:56,
   факт GameZoomSliderInput_ReachesFeatureAndDebugLabel: смена ползунка в игровом виде поднимает
   ZoomSelected, значение идёт через пересылку окна (WindowViewParts.cs:113), фича ZoomValue
   стала 2,5, подпись отладочной панели «x2.5 × авто».
2. Прямой тест узла: tests/DanceLab.View.Tests/RecordFlowNodeSetSpeedTests.cs:14, факт
   RecordFlowNode_SetSpeed_ReachesRecordCardSpeed: вызов ((IRecordFlowNode)window).SetSpeed(1.5),
   реальный узел окна (MainWindow.Flow.Record.cs:252), значение дошло до RecordCardSpeed.SetSpeed
   (speedFactor 1,5 и подпись ShowSpeed «x1.5»). Новый шов не потребовался.
3. Комментарии: tools/player/MainWindow.Views.cs:54 устаревший хвост «// internal: WindowChromeSetup
   (T111f8mw3)» убран; tools/player/Features/ViewsFeature.cs:7 оговорка про OnZoomChanged(double);
   tools/player/Features/ViewsFeature.cs:250 описание всех трёх входов по S4 (ползок отладочной
   панели, игровой ползок, стартовое значение --zoom).
4. Имена: tools/player/Features/VideoFrameStep.cs:24,28,35 sliderZoomProvider -> zoomProvider;
   там же :53 и далее sliderZoom -> zoom (локальная переменная метода Step). Места вызова
   конструктора (tools/player/Attempt/AttemptParts.cs:133, tests/DanceLab.View.Tests/
   VideoFrameStepTests.cs:25) позиционные, без именованных аргументов, правки не требуют.
   Заодно в том же методе поправлена фраза комментария «зум слайдера» на «значение кадра фичи».
5. Имя факта: tests/DanceLab.View.Tests/MainWindowModeViewTests.cs:158
   RefreshModeForms_RoundsZoomAndWritesStatus -> RefreshModeForms_ShowsZoomValueAndWritesStatus
   (округление делает фича на входе, RefreshModeForms показывает готовое значение и пишет статус).

Неверно или неточно
- Пункт 1 брифа: «подать событие window.game.ZoomSelected» напрямую нельзя: это field-like
  событие, извне GameChrome оно не поднимается. Факт подаёт реальную цепочку события: смена
  ползунка ZoomControl рукой (приём ZoomControlTests) поднимает ZoomSelected вида и проходит
  через настоящую подписку WindowViewParts.cs:113. Новый шов для этого не нужен.
- Список git grep sliderZoom содержит члены, не относящиеся к переименованным: параметр sliderZoom
  в цепочке SetGhostFrame/GhostScene (IAttemptView.cs:138, GhostCanvas.cs, GameChrome.Attempt.cs,
  GhostSceneView.cs, StubAttemptView.cs, SceneFollowerTests.cs). По объёму брифа (только
  переименованные члены и их места вызова) их не трогал.

Пропущено
- Нет.

Прогон: bash /c/work/dancelab/.pm/copy_test.sh f12f f12ff view Tests: сборка без ошибок
(error 0), тесты View: прошло 2518, отказов 0 (было 2516, плюс 2 новых факта).
