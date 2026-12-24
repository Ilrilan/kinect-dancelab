# T111f8ea5: SceneCanvas.cs, второй шаг дробления

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s33-scenecanvas
Задача: вынести сбор фигур аксонометрии (CollectAxonShapes), виды спереди и сверху (DrawFront, DrawTop) и текстовый стек (MakeText, Caption, Text) из tools/player_trial/SceneCanvas.cs; в исходном файле осталось не больше 230 строк кода. Обработчики ввода и OnRender не трогать (третий шаг).

## Ход работы

- 24.12.2026: задача начата, отчёт создан, исходный файл прочитан.

## Перечень сущностей SceneCanvas.cs (403 строк кода, после шага 1)

| N | Сущность | Члены (строки текущего файла) | LOC кода | Зависимости | Новый файл, тип |
|---|----------|-------------------------------|----------|-------------|-----------------|
| 1 | Сбор фигур аксонометрии | AxonScreenPen/AxonSensorPen/AxonPlayerPen (226-228), CollectAxonShapes (255-363) | 94 | вид (yaw/pitch), сцена (screen/floor/player/facing/sensors), users, GridPen, SkeletonBones.Draw, AxonShape | AxonSceneShapes.cs, internal sealed class AxonSceneShapes (статический вход Collect) |
| 2 | Вид спереди | FloorPen (26), DrawFront (442-489) | 38 | dc, w/h, floorYm/floorReady, users, TrackerId, GridPen, LabelBrush, SkeletonBones.Draw, drawText | SceneViews.cs, internal static class SceneViews.DrawFront |
| 3 | Вид сверху | DrawTop (492-519) | 24 | dc, w/h, users, TrackerId, GridPen, LabelBrush, SkeletonBones.Draw, drawText | SceneViews.cs, SceneViews.DrawTop |
| 4 | Текстовый стек | CaptionPillBrush (28), MakeText (527-530), Caption (533-537), Text (539-542) | 13 | Visual владельца (DPI), DrawingContext, CaptionPillBrush | SceneTextStack.cs, internal sealed class SceneTextStack |
| - | Остаются в SceneCanvas.cs | Background/GridPen/LabelBrush (24-27), EmptyUsers и поля (30-56), свойства (60-71), конструкторы (73-90), публичные методы (96-167), OnRender (169-200), DrawAxon (207-224), BuildAxonShapes (236-250), обработчики клавиш и мыши (367-439) | около 230 | - | остаются; OnRender, DrawAxon и ввод выносит третий шаг |

- Делегат отрисовки подписи: SkeletonBones.Draw принимает Action(DrawingContext, string, double, double, double, Brush);
  в sink-пути он не вызывается (подпись идёт фигурой Label), вынесенным типам передаётся textStack.Text.
- MakeText замеряет текст через VisualTreeHelper.GetDpi(владелец): текстовый стек становится
  экземпляром с полем-владельцем, SceneCanvas создаёт его в обоих конструкторах.
- CollectAxonShapes как единый метод даёт 94 строки кода, больше лимита 80: тело разбито на
  приватные методы по секциям сцены (пол, телевизор, сенсоры, игрок, скелеты) с теми же строками.

## Вынос и размеры

- Созданы файлы (tools/player_trial/):
  - AxonSceneShapes.cs, internal sealed class AxonSceneShapes: статический вход Collect, приватные
    секции Build/AddFloorGrid/AddScreen/AddSensors/AddPlayer/AddUsers, Project и Line/Dot/Label;
    перья AxonScreenPen/AxonSensorPen/AxonPlayerPen переехали с собой.
  - SceneViews.cs, internal static class SceneViews: DrawFront и DrawTop; FloorPen переехал с собой.
  - SceneTextStack.cs, internal sealed class SceneTextStack: MakeText/Caption/Text, DPI берётся
    от визуала-владельца (поле owner), CaptionPillBrush переехал с собой.
- SceneCanvas.cs: удалены перенесённые члены; текстовые вызовы идут через textStack, виды через
  SceneViews, сбор фигур через AxonSceneShapes.Collect из BuildAxonShapes; приватная обёртка
  DrawUser удалена (после переноса не используется). Публичные имена и сигнатуры прежние.
- Отклонения от переноса слово в слово (в рамках разрешённых изменений приватных членов):
  - CollectAxonShapes (94 строки) разбит на секции по правилу «метод не длиннее 80»: локальные
    функции Project/Line/Dot/Label стали методами экземпляра, состояние холста — полями конструктора;
  - строка floorY продублирована в AddPlayer (в исходнике была локальной переменной метода);
  - DrawFront/DrawTop и Collect стали статическими методами с явными параметрами вместо
    чтения полей холста; подписи идут через параметр-делегат drawText (textStack.Text).
- Замеры (locfile, строк кода, до -> после):
  | файл | до | после |
  |------|----|-------|
  | tools/player_trial/SceneCanvas.cs | 403 | 227 |
  | tools/player_trial/AxonSceneShapes.cs | - | 168 |
  | tools/player_trial/SceneViews.cs | - | 95 |
  | tools/player_trial/SceneTextStack.cs | - | 28 |
  | tests/DanceLab.View.Tests/AxonSceneShapesTests.cs | - | 117 |
  | tests/DanceLab.View.Tests/SceneViewsTests.cs | - | 147 |
  | tests/DanceLab.View.Tests/SceneTextStackTests.cs | - | 89 |
- SceneCanvas.cs 227 > 200: остаток это OnRender (28), DrawAxon (19), BuildAxonShapes (16),
  обработчики ввода вращения (63) и публичные методы с конструкторами — их выносит третий шаг
  цепочки по заданию (предел этой задачи 230, выполнен).
- Новые тесты (xunit, без окна, StaRunner): AxonSceneShapesTests 6 фактов, SceneViewsTests 5,
  SceneTextStackTests 4 — всего 15 новых фактов; виды и текст проверяются отрисовкой в
  DrawingContext от DrawingVisual без окна.

## Проверка copy_check.sh

- Прогон 1: build exit 1 — две ошибки анализатора xUnit2013 в моём SceneTextStackTests
  (Assert.Equal(1, glyphs.Count) вместо Assert.Single); тесты при этом отработали по старым
  бинарникам (--no-build) со старым числом 961, прогон не в счёт. Assert заменены на
  Assert.Single (факты те же), запущен прогон 2.
- Прогон 2: build exit 0, View.Tests Total 1148, Failed 7 — все 7 мои новые факты. Причины:
  (а) в тестах видов drawText был пустой заглушкой, подписи не рисовались вовсе;
  (б) в тестах аксонометрии неверные ожидаемые суммы (забыты точка/подпись: надо 20 и 25, было 19 и 23);
  (в) в тестах текстового стека DrawText от DrawingVisual без окна записывает текст не плоским
  GlyphRunDrawing, а в вложенную DrawingGroup — обход рисунков не раскрывал вложенность
  (проверено пробой вне репозиториев: GetDpi у отключённого визуала 1,5, children = GeometryDrawing + DrawingGroup).
- Правки тестов: обход рисунков стал рекурсивным, в видах передан настоящий drawText через
  SceneTextStack, суммы 19->20 и 23->25. Продакшен-код не менялся.
- Прогон 3: build exit 0 (0 ошибок), test exit 0, строки Passed!:
  DanceLab.Core.Tests Passed 922 (Total 924, Skipped 2 прежние),
  DanceLab.Capture.Tests Passed 93 (Total 93),
  DanceLab.Voice.Tests Passed 22 (Total 23, Skipped 1 прежняя),
  DanceLab.View.Tests Passed 1148 (Total 1148, Failed 0).
- View.Tests: до моих фактов в копии 1133, стало 1148 (+15 ровно на новые факты). Прогон 1 со
  старым числом 961 шёл по устаревшим бинарникам (--no-build) и не в счёт.
- Финальные размеры (locfile): SceneCanvas 227, AxonSceneShapes 168, SceneViews 95,
  SceneTextStack 28; тесты: AxonSceneShapesTests 117, SceneViewsTests 147, SceneTextStackTests 89.

## Сделано

- Вынесены три сущности из SceneCanvas.cs (код слово в слово, публичные и внутренние имена
  и сигнатуры SceneCanvas не менялись): AxonSceneShapes.cs (сбор фигур аксонометрии, Collect),
  SceneViews.cs (виды спереди и сверху, DrawFront и DrawTop), SceneTextStack.cs (текстовый
  стек MakeText, Caption, Text, DPI владельца).
- SceneCanvas.cs: 403 -> 227 строки кода (предел задачи 230 выполнен); состояние холста
  передано вынесенным типам явными параметрами и полями конструктора.
- Новые тесты без окна (StaRunner): AxonSceneShapesTests 6 фактов, SceneViewsTests 5,
  SceneTextStackTests 4 — 15 фактов; отрисовка проверяется через DrawingVisual.RenderOpen
  с рекурсивным обходом вложенных DrawingGroup.

## Неверно или неточно

- CollectAxonShapes (94 строки) разбит на секции-методы по правилу «метод не длиннее 80»:
  локальные функции стали методами экземпляра, состояние холста — полями конструктора.
- Строка floorY продублирована в AddPlayer (в исходнике была локальной переменной метода).
- Приватная обёртка DrawUser удалена из SceneCanvas (после переноса видов и сборки фигур
  больше не нужна).
- Понадобились три итерации прогонов: xUnit2013 в новых тестах, затем ошибки ожиданий и
  вложенная DrawingGroup у DrawText; все правки только в новых тестовых файлах,
  продакшен-код после первой записи не менялся.

## Пропущено

- Нет: объём задачи выполнен, все затронутые файлы в пределах лимитов.
