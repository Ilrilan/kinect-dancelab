# T111f8ea4: дробление tools/player_trial/SceneCanvas.cs, шаг 1

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s33-scenecanvas (ветка s33-scenecanvas от main)

## Ход работы

- Прочитан SceneCanvas.cs целиком, счётчик подтвердил 742 строки кода.
- Внешние ссылки: публичные члены SceneCanvas используют MainWindow.Scene3d.cs, PreGameChrome,
  SceneFeatureTests (только публичная поверхность), ограничение «не менять публичные имена» учтено.
- Тесты WPF-объектов без окна: прецедент StaRunner в SceneFeatureTests и SettingsFeatureTests.

## Перечень сущностей

| N | Сущность | Члены (строки исходника) | LOC кода | Зависимости | Новый файл, тип |
|---|----------|--------------------------|----------|-------------|-----------------|
| 1 | Скелет: топология костей и отрисовка человека | Gold (29), PersonColors (32-38), группы имён суставов и BonePairs (40-75), DrawUser (827-921) | около 115 | ReconstructedPose/Joint/JointOrigin, WPF Media, AxonShape, делегат отрисовки подписи | SkeletonBones.cs, internal static class SkeletonBones |
| 2 | Фигура аксонометрии и чистая геометрия | AxonShapeKind (313-320), AxonShape (322-330), AxonFigureBounds (480-514), RescaleAxonShapes и ScalePoint (516-538), SegmentIntersectsRect и SegmentsIntersect (641-669), Freeze (940-945), блок масштаба из BuildAxonShapes (352-359) | около 95 | WPF Point/Rect/Pen/Freezable | AxonGeometry.cs, enum AxonShapeKind + struct AxonShape + internal static class AxonGeometry |
| 3 | Раскладка подписей аксонометрии | тело AxonLabelsClearOfDrawing (197-240), PlaceAxonLabels (543-570), ChooseLabelRect (577-610), LabelRectScore (614-639) | около 105 | AxonShape, AxonGeometry, замер текста через делегат | AxonLabelLayout.cs, internal static class AxonLabelLayout |

- Остаётся в SceneCanvas.cs: кисти и перья (24-28, 332-334), EmptyUsers и поля видов (77-103),
  свойства (105-118), конструкторы, публичные методы (SetAxonScene, RotateAxon, AxonViewYawDegrees,
  AxonViewPitchDegrees, AxonSummary, AxonDrawBounds, обёртка AxonLabelsClearOfDrawing, SetFloor,
  SetUsers), OnRender (256-287), DrawAxon (294-311), BuildAxonShapes (сокращённый), CollectAxonShapes
  (368-476), обработчики клавиш и мыши (671-745), DrawFront (748-795), DrawTop (797-825), обёртка
  DrawUser, MakeText/Caption/Text (923-938). Построение и обновление элементов WPF (OnRender,
  DrawAxon, DrawFront, DrawTop, MakeText) не тронуто.
- Это две-три самых изолированных сущности файла: чистая геометрия, раскладка подписей и
  скелетный отрисовщик с таблицей костей. Остальное (CollectAxonShapes, виды, ввод) связано
  с состоянием холста и выносится следующими задачами цепочки.

## Вынос и размеры

- Созданы файлы: tools/player_trial/AxonGeometry.cs (internal enum AxonShapeKind + internal
  struct AxonShape + internal static class AxonGeometry), tools/player_trial/AxonLabelLayout.cs
  (internal static class), tools/player_trial/SkeletonBones.cs (internal static class).
- SceneCanvas.cs: удалены перенесённые члены; остались только обёртки DrawUser (в SkeletonBones.Draw
  с делегатом Text), AxonLabelsClearOfDrawing (в AxonLabelLayout.ClearOfDrawing), вызовы
  AxonGeometry.FigureBounds/FitToCanvas и AxonLabelLayout.Place из BuildAxonShapes и AxonDrawBounds;
  локальный helper Freeze удалён (переехал в AxonGeometry). Публичные имена и сигнатуры прежние.
- Внутри SkeletonBones.Draw сбор словаря суставов вынесен в helper ValidJoints, чтобы метод
  остался не длиннее 80 строк кода (правило брифа); тело перенесено слово в слово.
- Замеры (locfile, строк кода, до -> после):
  | файл | до | после |
  |------|----|-------|
  | tools/player_trial/SceneCanvas.cs | 742 | 403 |
  | tools/player_trial/AxonGeometry.cs | - | 113 |
  | tools/player_trial/AxonLabelLayout.cs | - | 129 |
  | tools/player_trial/SkeletonBones.cs | - | 149 |
  | tests/DanceLab.View.Tests/SkeletonBonesTests.cs | - | 100 |
  | tests/DanceLab.View.Tests/AxonGeometryTests.cs | - | 84 |
  | tests/DanceLab.View.Tests/AxonLabelLayoutTests.cs | - | 89 |
- SceneCanvas.cs остался больше 200 строк кода: по частному брифу цепочки предел этой задачи
  500 строк, файл режется следующими задачами. Ответ на вопрос «необходимо ли?»: остались
  CollectAxonShapes (сбор сцены аксонометрии, tied к полям холста и DrawUser), DrawAxon/DrawFront/
  DrawTop/OnRender (отрисовка в DrawingContext, по брифу построение WPF не трогать), обработчики
  ввода (protected override FrameworkElement), текстовый стек MakeText/Caption/Text (используется
  всеми видами), публичные методы. Каждый блок связан с несколькими полями холста
  (users, floorYm, TrackerId, axon*-поля) и переносится отдельной сущностью следующей задачи.
- Тесты: 19 новых фактов (SkeletonBones 8, AxonGeometry 6, AxonLabelLayout 5), все без окна,
  WPF-объекты через StaRunner. Фактов в DanceLab.View.Tests: было 891, стало 910 (+19).
- Проверка copy_check.sh (сборка + все тесты): запущена, результат ниже.

## Проверка и правки по ходу

- Прогон 1: ошибка сборки CS8601 в AxonGeometryTests (параметр Pen? в непустое поле Pen
  структуры AxonShape; в продакшен-коде поле всегда непустое) — тестовый helper заменён
  на непустой Pen. Прогон 2: сборка зелёная, 7 падений в моих новых тестах: (а) неверная
  арифметика ожидания в ScalePoint_ScalesAroundCenter (исправлено на (80, 120)); (б) перья
  и кисти создаются в STA-потоке и чужому потоку недоступны — утверждения скелетных тестов
  перенесены внутрь StaRunner.Run; (в) в тесте Invalid-суставов оставлена точка измерённого
  сустава — ожидание поправлено (нет Line и Label). Прогон 3: всё зелёное.
- Итог copy_check.sh (прогон 3): build exit 0, test exit 0, строки Passed!:
  DanceLab.Core.Tests Passed 922 (Total 924), DanceLab.Capture.Tests Passed 93 (Total 93),
  DanceLab.Voice.Tests Passed 22 (Total 23), DanceLab.View.Tests Passed 961 (Total 961,
  Failed 0).
- View.Tests: было 942 теста, стало 961 (+19 ровно на новые факты; [Fact]-файлов 891 -> 910).
- Уточнённые размеры тестов (locfile): SkeletonBonesTests 125, AxonGeometryTests 84,
  AxonLabelLayoutTests 89. Размеры исходников не менялись: SceneCanvas 403, AxonGeometry 113,
  AxonLabelLayout 129, SkeletonBones 149.

## Сделано

- Из SceneCanvas.cs вынесены три самые изолированные сущности (код слово в слово, поведение
  прежнее, публичные имена и сигнатуры SceneCanvas не менялись):
  - SkeletonBones.cs (internal static class): топология костей (палитра, группы имён суставов,
    BonePairs) и отрисовка скелета человека; подпись id идёт через делегат drawText.
  - AxonGeometry.cs (internal enum AxonShapeKind, internal struct AxonShape, internal static
    class AxonGeometry): фигура аксонометрии, габарит сцены, вписывание в холст, пересчёт
    масштаба, пересечения отрезков, helper Freeze.
  - AxonLabelLayout.cs (internal static class): раскладка подписей (Place, ChooseLabelRect,
    LabelRectScore) и проверка «подписи вне рисунка» (ClearOfDrawing).
- SceneCanvas.cs: 742 -> 403 строки кода (предел задачи 500 выполнен); файл остаётся больше
  200 строк сознательно, остаток режут следующие задачи цепочки (см. перечень выше).
- Новые тесты: SkeletonBonesTests 8 фактов, AxonGeometryTests 6, AxonLabelLayoutTests 5 —
  все без окна, через StaRunner.

## Неверно или неточно

- Сборка словаря валидных суставов в SkeletonBones.Draw вынесена в private helper ValidJoints:
  перенос слово в слово давал метод 83 строки кода, правило брифа «метод не длиннее 80»
  потребовало минимальной вставки; поведение то же.
- Комментарий «те же прямоугольники, что ставит PlaceAxonLabels» переименован в Place после
  переноса метода; комментарии-шапки новых файлов написаны заново (разрешено брифом).
- Блок масштаба BuildAxonShapes перенесён в AxonGeometry.FitToCanvas как новый метод
  (9 строк из тела BuildAxonShapes) — вне перечня «меняются только», отмечаю явно.

## Пропущено

- Нет: заявленный объём задачи выполнен; CollectAxonShapes, виды DrawFront/DrawTop/DrawAxon
  и обработчики ввода остались в SceneCanvas сознательно (следующие задачи цепочки).
- Отрисовка SkeletonBones в DrawingContext (путь без sink) unit-тестом не покрыта: без окна
  контекст не создаётся; путь покрыт существующими регрессиями SceneCanvas (AxonSummary,
  AxonDrawBounds, AxonLabelsClearOfDrawing — все зелёные).
