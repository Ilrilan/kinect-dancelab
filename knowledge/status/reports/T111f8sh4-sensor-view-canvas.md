# T111f8sh4: tools/sensor_view/SkeletonCanvas.cs

Дата: 24.12.2026. Дробление на сущности по правилу размеров (150-200 строк кода).

Ход работы:
- Прочитаны брифы (общий и частный).

Исходный файл: tools/sensor_view/SkeletonCanvas.cs, 377 строк кода (замер locfile.cjs).
Класс SensorView.SkeletonCanvas (internal sealed, FrameworkElement) + enum ViewKind в том же файле.

Перечень сущностей:

| Часть | Члены (строки исх.) | Обязанность | Зависит от | Новый файл / тип |
| --- | --- | --- | --- | --- |
| enum ViewKind | Front, Top (11-15) | выбор вида | нет | остаётся в SkeletonCanvas.cs |
| Каркас канвы | Background (20), поля kind/frame/trackerId/floor/hfovRad/title/scalePx/face*/overlay* (30-66), ctor (37-42), ShowGhost (47), SetFace (53-63), SetOverlay (69-79), SetData (81-92), OnRender (94-149), FirstUserRootX (291-308) | состояние вида, маппинг координат, фон, надписи лица/оверлея/заголовка, вызов художников | Topology, ViewGridPainter.LabelBrush/Text, ViewFigurePainter.IsMissing, ViewGhostPainter | SkeletonCanvas.cs (остаётся) |
| Сетки видов | DrawFrontGrid (151-171), DrawTopGrid (173-194) + GridPen/FloorPen/FovPen (21-23) | линии сетки, пол, конус поля зрения | floor, hfovRad (параметры), LabelBrush, Text | tools/sensor_view/ViewGridPainter.cs / ViewGridPainter |
| Помощники рисования | Text (436-440), Freeze (442-447), LabelBrush (24) | текст по dpi, заморозка кистей | pixelsPerDip (параметр) | ViewGridPainter (внутр. статические, общие) |
| Фигура человека | DrawUser (196-289), SideColor (426), IsMissing (429-430), IsRebuilt (432), IsWeak (434), LeftColor/RightColor/CenterColor (26-28) | кости и суставы по топологии, качество суставов, метки Л/П | Topology, Side, RawJoint, TrackedUser, ViewGridPainter.Text | tools/sensor_view/ViewFigurePainter.cs / ViewFigurePainter |
| Призрак | DrawGhost (346-424), LimbRadius (315-343), Dist (312), GhostColor (310) | полупрозрачный силуэт капсулами | Topology, RawJoint, TrackedUser, ViewFigurePainter.IsMissing, scalePx (параметр) | tools/sensor_view/ViewGhostPainter.cs / ViewGhostPainter |

Остаётся в SkeletonCanvas.cs: enum ViewKind, состояние вида и публичная поверхность (SetData, SetFace,
SetOverlay, ShowGhost, ctor), OnRender (фон, маппинг, лицо, оверлей, заголовок, цикл пользователей,
вызовы художников), FirstUserRootX. Все три новых типа internal static, методы Draw* принимают то,
что было приватными полями (trackerId, kind, floor, hfovRad, scalePx), плюс pixelsPerDip.
Публичная поверхность SkeletonCanvas не меняется. ViewGridPainter без чистых помощников: методы
принимают DrawingContext, тесты по правилу брифа не пишутся.

Размеры (строки кода счётчиком locfile.cjs, до и после):

| Файл | До | После |
| --- | --- | --- |
| tools/sensor_view/SkeletonCanvas.cs | 377 | 138 |
| tools/sensor_view/ViewGridPainter.cs | новый | 65 |
| tools/sensor_view/ViewFigurePainter.cs | новый | 98 |
| tools/sensor_view/ViewGhostPainter.cs | новый | 109 |
| tests/DanceLab.View.Tests/ViewGhostPainterTests.cs | новый | 47 |
| tests/DanceLab.View.Tests/ViewFigurePainterTests.cs | новый | 49 |

Новые тесты: ViewGhostPainterTests (6 фактов: Dist, LimbRadius локоть/колено, запястье/лодыжка,
кисть для двух трекеров, стопа, шея/неизвестные суставы), ViewFigurePainterTests (6 фактов:
IsMissing 2, IsRebuilt, IsWeak 2, SideColor). Методы с DrawingContext не тестировались,
для ViewGridPainter тестов нет (вся поверхность с DrawingContext, правило брифа).
Проверка copy_check.sh s51-svcanvas f8sh4 запущена, результат будет дописан ниже.

Прогон 1 (copy_check.sh s51-svcanvas f8sh4): сборка без ошибок и предупреждений; Core 982+2sk,
Capture 93, Voice 22+1sk Passed; View.Tests Failed: 1 из 1292. Причина: факт
LimbRadius_Hand_FixedForBothTrackers предполагал 0.045 для Kinect-имён HandLeft/HandRight, но в
оригинальном коде EndsWith("Hand") на них не срабатывает (они кончаются на Left/Right) и радиус 0;
код перенесён слово в слово, ошибка была в ожидании теста. Факт исправлен на фактическое поведение
(Hand и суффикс Hand, например Nuitrack LeftHand, дают 0.045; Kinect HandLeft/HandRight дают 0),
прогон 2 запущен.

Прогон 2 (copy_check.sh s51-svcanvas f8sh4), финальный: сборка без ошибок и предупреждений
(build exit 0, 0 Error(s)), все тесты зелёные:
- Passed!  - Failed: 0, Passed: 982, Skipped: 2, Total: 984 - DanceLab.Core.Tests.dll
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
- Passed!  - Failed: 0, Passed: 1292, Skipped: 0, Total: 1292 - DanceLab.View.Tests.dll

Число тестов DanceLab.View.Tests: до 1280, после 1292 (ровно +12 новых фактов), отказов 0.
Остальные проекты без изменений (Core 984, Capture 93, Voice 23).
