# T111f8ea2: GhostCanvas.cs, шаг 2 (кадр сцены/камера/проекция + измерения пикселей + помощники отрисовки)

Дата: 2026-12-24. Копия: `C:/work/dancelab-wt/s32-ghostcanvas`. Исходный файл: `tools/player_trial/GhostCanvas.cs` (595 строк кода). Ограничение шага: в исходном файле не больше 400 строк кода; тела OnRender, DrawFloor, DrawLabels, DrawGhost не трогать (третий шаг).

## Ход работы

- Брифы прочитаны (общий + частный). Файл отчёта создан.
- GhostCanvas.cs (595 строк кода) и отчёт первого шага прочитаны целиком. Существующие тесты
  (GhostCanvasRootTests, GhostCanvasAnchorResetTests) зовут CameraYawRad, SetLengths, SetGroundShift,
  SetReference, SetUser, SetStaticView, ReferenceBounds, UserBounds, ResetFrame, DisplayRoot,
  AnchorUtcNow — вся эта поверхность сохраняется.

## Сущности GhostCanvas.cs (595 строк кода, после шага 1)

| Сущность | Обязанность | Члены (строки файла) | Зависимости | Решение |
|---|---|---|---|---|
| Кадр сцены с камерой и проекцией | следящий кадр SceneFollower, цель камеры, перспектива S18/S26 | sceneFollower 163, sceneFrame 166, framed 169, lastRoot 172, targetXm/Zm 57, cameraYawRad 54, SetFrame 219, SetStaticView 242, UpdateCameraTarget 525, Project 537, DepthFactor 551 | SceneFollower, GhostPoseSolver | Выносится: GhostSceneView.cs (вместе с измерениями, они зовут проекцию) |
| Измерения габаритов в пикселях | габариты и корень эталона в пикселях панели сцены | BoundsOf 324, ReferenceBounds 303, UserBounds 313, ReferenceRootPoint 417, ReferenceRootX 446, ReferenceRootY 456, ScalePxPerM 84 | проекция, Solve, ActualHeight (запасной масштаб — параметр) | Выносится: GhostSceneView.cs (там же, зависят от проекции) |
| Чистые помощники отрисовки | геометрия и подписи без состояния | Quad 838, ConeGeometry 858, MakeText 900, TextOnPill 910, LabelPillBrush 28 | Point, StreamGeometry, FormattedText; GetDpi (MakeText) и пилюля — параметры/поле нового типа | Выносится: GhostRenderHelpers.cs (static) |
| Отрисовка WPF (шаг 3 цепочки) | рисование сцены | OnRender 473, DrawFloor 562, DrawLabels 588, FloorLine 607, DrawGhost 652 | всё выше | Остаётся по брифу (тела не трогать) |
| Поверхность холста | публичные/internal API, состояние WPF-элемента | свойства CameraYawRad/Show*/ScalePxPerM и др., SetLengths/SetReference/SetUser/SetGroundShift/ResetFrame, обёртки шага 1 | GhostUserAnchor, GhostPoseSolver, GhostSceneView, GhostRenderHelpers | Остаётся: обёртки с прежними именами и сигнатурами |

Защищённые тела (OnRender, DrawFloor, DrawLabels, DrawGhost, FloorLine) переносятся слово в слово,
не меняются; ссылки из них на вынесенное (Project, DepthFactor, UpdateCameraTarget, sceneFrame,
framed, SceneCenterYm, cameraYawRad, targetXm/Zm, Quad, ConeGeometry, MakeText, TextOnPill) идут
через зеркала и однострочные обёртки GhostCanvas с прежними именами.

## Сделано (черновик, до прогона проверки)

Вынесены две сущности (код слово в слово, типы internal):

1. GhostSceneView.cs (`tools/player_trial/`): кадр сцены (sceneFollower/sceneFrame/framed/lastRoot),
   камера (CameraYawRad, targetXm/targetZm), проекция (Project, DepthFactor, константы
   CameraDistanceM/SceneCenterYm), кадр сцены (SetFrame с расчётом габарита позы и корня эталона
   явными параметрами, SetStaticView, Reset, UpdateCameraTarget), измерения пикселей (EffectiveScale,
   BoundsOf, ReferenceRootPoint). Состояние позы эталона передаётся параметрами; запасной масштаб
   (ActualHeight / 3.2 холста) передаётся параметром fallbackScale.
2. GhostRenderHelpers.cs (`tools/player_trial/`, static): Quad, ConeGeometry, MakeText
   (pixelsPerDip параметром), TextOnPill (пилюля LabelPillBrush переехала сюда), свой Freeze.

GhostCanvas.cs сохраняет публичные/internal имена и сигнатуры; вынесенное доступно через зеркала
(sceneFrame/framed свойства) и однострочные обёртки (SetFrame, SetStaticView, ResetFrame,
ReferenceBounds, UserBounds, ReferenceRootX/Y, UpdateCameraTarget, Project, DepthFactor, Quad,
ConeGeometry, MakeText, TextOnPill); SceneCenterYm — const-псевдоним GhostSceneView.SceneCenterYm.
Тела OnRender, DrawFloor, DrawLabels, FloorLine, DrawGhost перенесены слово в слово, не менялись.

Новые тесты: GhostSceneViewTests.cs (8 фактов), GhostRenderHelpersTests.cs (6 фактов).
Ожидание: DanceLab.View.Tests 972 + 14 = 986.

Размеры после правок (счётчик locfile.cjs): GhostCanvas.cs 386 (лимит 400), GhostSceneView.cs 163,
GhostRenderHelpers.cs 77, GhostSceneViewTests.cs 99, GhostRenderHelpersTests.cs 61.

## Итог (прогон ea2b, 24.12.2026)

### Сделано

Вынесены две сущности из `tools/player_trial/GhostCanvas.cs` (код слово в слово, типы internal):

| Файл | Строк кода до | после |
|---|---|---|
| tools/player_trial/GhostCanvas.cs | 595 | 386 (лимит задачи 400) |
| tools/player_trial/GhostSceneView.cs | - | 163 |
| tools/player_trial/GhostRenderHelpers.cs | - | 77 |
| tests/DanceLab.View.Tests/GhostSceneViewTests.cs | - | 99 (8 фактов) |
| tests/DanceLab.View.Tests/GhostRenderHelpersTests.cs | - | 61 (6 фактов) |

- GhostSceneView: кадр сцены (SceneFollower, framed, lastRoot), камера (CameraYawRad, targetXm/Zm),
  проекция (Project, DepthFactor, CameraDistanceM/SceneCenterYm), кадр (SetFrame с расчётом габарита
  позы и корня эталона параметрами, SetStaticView, Reset, UpdateCameraTarget), измерения пикселей
  (EffectiveScale, BoundsOf, ReferenceRootPoint). Состояние позы и запасной масштаб — параметры.
- GhostRenderHelpers (static): Quad, ConeGeometry, MakeText (pixelsPerDip параметром), TextOnPill
  (пилюля LabelPillBrush переехала сюда).
- GhostCanvas: публичные/internal имена и сигнатуры прежние; вынесенное доступно через зеркала
  (sceneFrame, framed) и однострочные обёртки; SceneCenterYm — const-псевдоним GhostSceneView.
  Тела OnRender, DrawFloor, DrawLabels, FloorLine, DrawGhost перенесены слово в слово (шаг 3 цепочки).
- Новые тесты: GhostSceneViewTests (8), GhostRenderHelpersTests (6).
- Числа тестов: DanceLab.View.Tests 1133 → 1147 (рост ровно на 14 новых фактов); остальные проекты
  не изменились: Core.Tests 922 (skip 2), Capture.Tests 93, Voice.Tests 22 (skip 1).
- Прогон copy_check, метка ea2b: build exit 0, ошибок и предупреждений 0; строки Passed!:
  - Passed!  - Failed:     0, Passed:   922, Skipped:     2, Total:   924 - DanceLab.Core.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:  1147, Skipped:     0, Total:  1147 - DanceLab.View.Tests.dll (net48)

### Неверно или неточно

- Попытка ea2: 1 упавший факт — мой новый тест Reset_ClearsFrame с неверным ожиданием (ждал, что
  Reset чистит кадр сцены; прежнее поведение снимает только флаг framed и сохраняет последний кадр,
  EffectiveScale возвращает его масштаб). Код не менялся, исправлен только тест, прогон ea2b зелёный.
- Обёртки-однострочники — новый клей, которого не было в исходнике. Обёртки шага 1 (RootOf,
  DisplayRoot, DrawnUserFrame, Solve, ComputeGroundShift) переоформлены в expression-bodied
  (только форматирование, поведение прежнее) ради лимита 400 строк.
- База View.Tests этой копии — 1133, а не 972 из отчёта шага 1: main ушёл вперёд между шагами
  цепочки. Рост от базы этой копии ровно +14.

### Пропущено

Нет. Третий шаг цепочки (OnRender, DrawFloor, DrawLabels, DrawGhost) остаётся в файле по брифу.

