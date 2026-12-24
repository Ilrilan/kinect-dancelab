# T111f8ea3: GhostCanvas.cs, шаг 3 (вынос отрисовки)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s32-ghostcanvas, ветка s32-ghostcanvas
Исходный файл: tools/player_trial/GhostCanvas.cs

## Ход работы

- Брифы прочитаны, отчёт создан. Исходник GhostCanvas.cs (386 строк кода) и отчёты шагов 1-2
  прочитаны. Остаток по ним: OnRender, DrawFloor, DrawLabels, FloorLine, DrawGhost и обёртки
  (Project, DepthFactor, Quad, ConeGeometry, MakeText, TextOnPill, Solve, UpdateCameraTarget
  с зеркалами targetXm/targetZm).
- План: три внутренних типа в tools/player_trial/: GhostFloorPainter (пол, FloorLine, GridPen/
  FloorPen), GhostLabelPainter (подписи, LabelBrush, pixelsPerDip параметром), GhostFigurePainter
  (DrawGhost слово в слово, константы слоёв и стрелки, lengths/showDirectionArrow/scene параметрами).
  В GhostCanvas.cs остаются OnRender, тонкие вызовы и вся публичная/internal поверхность.
  targetXm/targetZm и приватные обёртки, оставшиеся без читателей, удаляются.

## Сущности GhostCanvas.cs (386 строк кода, после шага 2)

| Сущность | Обязанность | Члены (строки файла) | Зависимости | Решение |
|---|---|---|---|---|
| Пол и сетка сцены | линии пола 4x4 м, зелёная линия поперёк взгляда | DrawFloor 390-410, FloorLine 434-438, GridPen/FloorPen 25-26 | проекция, yaw, цель камеры | GhostFloorPainter.cs (internal static) |
| Подписи сцены | «пол» у левого края, заголовок панели справа сверху | DrawLabels 416-432, LabelBrush 27, обёртки MakeText/TextOnPill 664-668 | проекция, yaw, цель камеры, PixelsPerDip | GhostLabelPainter.cs (internal static) |
| Фигура призрака | капсулы-конусы тремя слоями, торс, бейсболка, стрелка | DrawGhost 468-651, константы слоёв/стрелки 29-45, Solve 457-458 | Solve, проекция, GhostSkin, длины костей | GhostFigurePainter.cs (internal static) |
| Поверхность и состояние холста | публичные/internal API, OnRender, обёртки шагов 1-2 | свойства, Set*, Bounds, Project/DepthFactor/Quad/ConeGeometry 383-387, 653-662, UpdateCameraTarget 369-374 | GhostSceneView, GhostPoseSolver, GhostUserAnchor | Остаётся: OnRender + тонкие вызовы |

В исходном файле остаются: вся публичная/internal поверхность (без изменений), OnRender,
UpdateCameraTarget, RootOf/DisplayRoot/DrawnUserFrame, состояние (reference/user/deviation/lengths,
userAnchor, groundShiftU, headShift, cameraYawRad, scene). Приватные обёртки без читателей после
выноса удалены: Project, DepthFactor, Solve, Quad, ConeGeometry, MakeText, TextOnPill, зеркала
targetXm/targetZm.

## Итог (прогон ea3e, 24.12.2026)

### Сделано

Вынесены три сущности отрисовки из `tools/player_trial/GhostCanvas.cs` (код слово в слово,
типы internal static; состояние холста передаётся явными параметрами):

| Файл | Строк кода до | после |
|---|---|---|
| tools/player_trial/GhostCanvas.cs | 386 | 187 (лимит задачи 200) |
| tools/player_trial/GhostFloorPainter.cs | - | 37 |
| tools/player_trial/GhostLabelPainter.cs | - | 26 |
| tools/player_trial/GhostFigurePainter.cs | - | 166 |
| tests/DanceLab.View.Tests/GhostFloorPainterTests.cs | - | 64 (3 факта) |
| tests/DanceLab.View.Tests/GhostLabelPainterTests.cs | - | 61 (3 факта) |
| tests/DanceLab.View.Tests/GhostFigurePainterTests.cs | - | 61 (3 факта) |

- GhostFloorPainter: DrawFloor и FloorLine (internal, для тестов), GridPen и FloorPen (кисть пола
  нужна и подписи, поэтому internal); yaw, цель камеры и GhostSceneView параметрами.
- GhostLabelPainter: DrawLabels, LabelBrush; showLabels, yaw, цель камеры, pixelsPerDip (вместо
  VisualTreeHelper.GetDpi холста) и GhostSceneView параметрами.
- GhostFigurePainter: DrawGhost с телом слово в слово (локальные функции P/F/Line/Capsule/Panel/Brim),
  шесть констант слоёв и стрелки (FrontBackOffsetFrac, FrontBackWidthFrac, TorsoPanelOffsetFrac,
  ArrowLengthFrac, ArrowOpacity, ArrowBarbAngleRad); lengths, scene, showDirectionArrow параметрами,
  Solve зовётся напрямую в GhostPoseSolver.
- GhostCanvas.cs: OnRender с тонкими вызовами трёх рисовальщиков; UpdateCameraTarget без зеркал
  targetXm/targetZm (цель берётся из scene.TargetXm/TargetZm); удалены ставшие пустыми приватные
  обёртки Project, DepthFactor, Solve, Quad, ConeGeometry, MakeText, TextOnPill. Публичная и
  internal поверхность прежняя (читатели: окно, фичи, регрессии, снимки, тесты якоря и корня).
- Новые тесты: GhostFloorPainterTests (3 факта: горизонтальный отрезок пола даёт ровно 8 м
  масштаба и высоту пера, отрезок вдоль z разводится перспективой, DrawFloor записывает сетку и
  зелёную линию), GhostLabelPainterTests (3 факта: флаг off не рисует, пилюли прижаты к краям
  панели: левый 4, правый 400, подпись «пол» стоит на проекции цели), GhostFigurePainterTests
  (3 факта: нулевая поза рисует торс/голову/позвоночник, массив отклонений не ломает отрисовку,
  стрелка при heading = фронт сцены + PI/2 раздвигает границы по ширине). Тесты без окна:
  DrawingContext через DrawingVisual.RenderOpen в StaRunner.
- Число тестов: DanceLab.View.Tests база этой копии 1203, после 1212 (рост ровно на 9 новых
  фактов); остальные без изменений: Core.Tests 948 (skip 2), Capture.Tests 93, Voice.Tests 22 (skip 1).
- Прогон copy_check, метка ea3e: build exit 0, ошибок и предупреждений 0; строки Passed!:
  - Passed!  - Failed:     0, Passed:   948, Skipped:     2, Total:   950 - DanceLab.Core.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:  1212, Skipped:     0, Total:  1212 - DanceLab.View.Tests.dll (net48)

### Неверно или неточно

- Попытка ea3a: CS7036 в GhostLabelPainter (забыл pixelsPerDip в MakeText заголовка), тесты
  прогнались по старым сборкам; исправлено, ea3b собралась.
- Попытка ea3b: 1 упавший факт — мой DrawGhost_DirectionArrowExtendsBoundsForward с heading PI/2:
  при фронте сцены StageFrontOffsetRad стрелка идёт вдоль глубины камеры, границы не меняются.
  Код рисовальщиков не менялся, исправлен только тест (heading = фронт сцены + PI/2), ea3e зелёная.
- DrawGhost перенесён одним методом (~150 строк кода) вопреки правилу «метод до 80»: тела
  OnRender/DrawFloor/DrawLabels/DrawGhost защищены брифом цепочки как «не трогать» и переносятся
  слово в слово. Разрез DrawGhost на 4-5 подметодов потребовал бы протаскивания ~10 общих локалов
  (dc, j, l, scale, P, F, skin, deviation, f, leg) с сохранением точного порядка отрисовки;
  риск расхождения пикселей выше пользы. Ответ на «необходимо ли?»: на этом шаге нет, файлы в
  лимитах; механический разрез одного прохода отрисовки сущностей не добавляет.
- База View.Tests этой копии 1203, а не 1147 из отчёта шага 2: main ушёл вперёд между шагами
  цепочки (первые прогоны шли по старым сборкам с 1147). Рост от базы этой копии ровно +9.

### Пропущено

Нет. GhostCanvas.cs уложился в 187 строк кода, все четыре тестовых проекта зелёные.
