# T111f8ea1: разбор tools/player_trial/GhostCanvas.cs, шаг 1

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s32-ghostcanvas (ветка s32-ghostcanvas)
Ограничение: публичные/внутренние имена и сигнатуры исходного типа не меняются; WPF-построение и обновление элементов не трогать; в исходном файле после шага не больше 600 строк кода.

## Прогресс

- Прочитаны частный и общий брифы.
- GhostCanvas.cs прочитан целиком; вне файла зовут GhostCanvas.RootOf (MainWindow.Duo), GhostCanvas.ComputeGroundShift (RecordCardFeature), GhostCanvas.DisplayRoot (тесты) — их сигнатуры сохраняются.
- Тесты GhostCanvasAnchorResetTests пользуются canvas.AnchorUtcNow (set), canvas.UserAnchor, canvas.SetUser, canvas.ResetFrame — поверхность сохраняется.

## Сущности GhostCanvas.cs (916 строк кода)

| Сущность | Обязанность | Члены (строки файла) | Зависимости | Решение |
|---|---|---|---|---|
| GhostVec | 3D-вектор мира призрака, операторы | 59-103 | Math | Выносится: GhostVec.cs |
| GhostLengths | длины костей призрака, FromLeg | 11-56 | нет | Выносится: GhostLengths.cs |
| SideSkin / GhostSkin / палитры | разметка цветов призрака: ReferenceSkin 212-216, UserSkin 223-227, цвета 127-136, DeviationColor 1341-1354, Fade 1326-1330 | 138-205 + поля | Color, TrialParams | Выносится: GhostSkin.cs (внутр. struct SideSkin) |
| Якорь фигуры игрока | userAnchor/lastUserUtc 356-365, UserAnchorResetSec 318-323, блок SetUser 403-425, ResetFrame 592-593, DisplayRoot 951-955 | ок. 40 строк кода | CanonicalFrame, Func<DateTime> | Выносится: GhostUserAnchor.cs |
| Прямая кинематика и метрика позы | RootOf 939-945, Solve 1019-1067, GhostJoints 980-1011, ReferencePoseSize 502-578, ComputeGroundShift 766-796, RotateY 1333-1338, константы StageFrontOffsetRad 261, CapBrimForwardFrac 239 | ок. 150 строк кода | GhostVec, GhostLengths, CanonicalFrame/Track | Выносится: GhostPoseSolver.cs (+GhostVec.cs, GhostLengths.cs) |
| Кадр сцены и камера | SetFrame/SetStaticView/UpdateCameraTarget, Project/DepthFactor, sceneFrame | 263-266, 443-473, 849-884 | SceneFollower | Остаётся (следующая задача цепочки) |
| Измерение габаритов в пикселях | BoundsOf/UserBounds/ReferenceBounds/ReferenceRootPoint/X/Y | 601-758 | проекция, Solve | Остаётся (нужна проекция) |
| Отрисовка WPF | OnRender, DrawFloor, DrawLabels, DrawGhost, Quad, ConeGeometry, MakeText, TextOnPill | 798-847, 886-935, 1069-1260, 1263-1370 | всё выше | Остаётся по брифу (построение элементов WPF не трогать) |

В исходном файле остаются: поверхность GhostCanvas (публичные/internal члены без изменений), кадр сцены, измерения, вся отрисовка WPF.

## Сделано

Вынесены три сущности (код слово в слово, новые типы internal, WPF-отрисовка не тронута):

1. Математика позы: GhostVec.cs (вектор + RotateY), GhostLengths.cs (длины костей), GhostPoseSolver.cs (GhostJoints, константы StageFrontOffsetRad/CapBrimForwardFrac, RootOf, Solve, PoseSize, ComputeGroundShift). На холсте остались обёртки с прежними сигнатурами: GhostCanvas.RootOf (зовёт MainWindow.Duo), GhostCanvas.ComputeGroundShift (зовёт RecordCardFeature), приватные Solve и ReferencePoseSize.
2. Разметка и краска: GhostSkin.cs (struct GhostSkin с вложенным SideSkin, палитры ReferenceSkin/UserSkin, цвета ReferenceColor/UserBaseColor/ErrorColor, пороги TrialParams, DeviationColor, Fade).
3. Якорь фигуры игрока: GhostUserAnchor.cs (Observe/Reset/Anchor/ResetSec/UtcNow, DisplayRoot, DrawnFrame). Холст держит делегирующие члены с прежней поверхностью: AnchorUtcNow, UserAnchor, UserAnchorResetSec, DisplayRoot, DrawnUserFrame; SetUser и ResetFrame зовут GhostUserAnchor.

Размеры (строки кода счётчиком locfile.cjs):

| Файл | До | После |
|---|---|---|
| tools/player_trial/GhostCanvas.cs | 916 | 595 |
| tools/player_trial/GhostVec.cs | - | 41 |
| tools/player_trial/GhostLengths.cs | - | 42 |
| tools/player_trial/GhostPoseSolver.cs | - | 176 |
| tools/player_trial/GhostSkin.cs | - | 77 |
| tools/player_trial/GhostUserAnchor.cs | - | 58 |
| tests/DanceLab.View.Tests/GhostVecTests.cs | - | 57 (6 фактов) |
| tests/DanceLab.View.Tests/GhostLengthsTests.cs | - | 33 (3 факта) |
| tests/DanceLab.View.Tests/GhostPoseSolverTests.cs | - | 75 (8 фактов) |
| tests/DanceLab.View.Tests/GhostSkinTests.cs | - | 54 (6 фактов) |
| tests/DanceLab.View.Tests/GhostUserAnchorTests.cs | - | 105 (8 фактов) |

Тесты DanceLab.View.Tests: до 941, после 972 (рост ровно на 31 новый факт). Прогоны copy_check (метки ea1c): build exit 0, ошибок сборки 0; строки Passed!:

- Passed! - Failed: 0, Passed: 972, Skipped: 0, Total: 972 - DanceLab.View.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 922, Skipped: 2, Total: 924 - DanceLab.Core.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)

Попытки ea1/ea1b были с ошибками в новых тестах (CS7036/CS8625/CS8602 и два неверных ожидания: 3.9 вместо 2.9 в HeightM, канал альфы A вместо R в Fade) — исправлены, финальный прогон ea1c зелёный.

## Неверно или неточно

- Исходник после выноса трёх сущностей — 595 строк кода, в лимит задачи «не больше 600» уложен на последнем шаге (после переноса DrawnFrame в GhostUserAnchor; до него было 605).
- Обёртки-делегаты на GhostCanvas (RootOf, ComputeGroundShift, Solve, ReferencePoseSize, DisplayRoot, AnchorUtcNow, UserAnchor, UserAnchorResetSec, DrawnUserFrame) — новые строки клея, которых не было в исходнике; сигнатуры и поведение прежние.

## Пропущено

- В GhostCanvas.cs осталось (для следующих задач цепочки): кадр сцены и камера (SetFrame/SetStaticView/UpdateCameraTarget/Project/DepthFactor, ~40 строк кода), измерения в пикселях (BoundsOf/UserBounds/ReferenceBounds/ReferenceRootPoint/RootX/RootY, ~90), отрисовка WPF (OnRender, DrawFloor, DrawLabels, DrawGhost, Quad, ConeGeometry, MakeText, TextOnPill, ~230) — измерения и отрисовка связаны через проекцию, поэтому не выносятся без неё; целиком 595 не противоречит правилу, но файл ещё длинный: дробление продолжается следующими задачами.
