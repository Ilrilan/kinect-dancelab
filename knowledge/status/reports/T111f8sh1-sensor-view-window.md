# T111f8sh1: sensor_view MainWindow, шаг первый (StatsTextBuilder, DepthImageRenderer)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s51-svmain (ветка s51-svmain)
Исходный файл: tools/sensor_view/MainWindow.cs

## Ход работы

- Старт. Создан файл отчёта.
- Замер исходника: MainWindow.cs = 790 LOC (бриф оценивал 773). Прочитан целиком (903 физ. строки).
- Зависимости: LiveSession (SensorView, internal), SkeletonFrame/TrackedUser/RawJoint/ImageFrame/SceneInfo (DanceLab.Capture),
  FloorGeometry это struct из DanceLab.Capture/StreamStats.cs (FromPlane(double[]), HeightAbove), Topology (DanceLab.View).

## Сущности

| Сущность | Обязанность | Члены (было в MainWindow.cs) | LOC | Новый файл, имя типа |
|---|---|---|---|---|
| Статистика | текст правой панели: лицо, сводка сеанса, суставы человека | FaceText (689-711, static), BuildStats (716-793, был instance, читал depthBox/lastFloor/LimitMinutes), AppendUser (795-868, static) | ~155 | tools/sensor_view/StatsTextBuilder.cs, internal static class StatsTextBuilder |
| Глубина | кадр Depth16 в WriteableBitmap Gray8 в элемент Image | DrawDepth (870-900), поля depthBitmap (41), lastDepthDrawn (42) | ~28 | tools/sensor_view/DepthImageRenderer.cs, internal sealed class DepthImageRenderer(Image) |
| Остаются в окне | конструктор/обработчики, командная строка, запись (RecState), воспроизведение (replay*), старт/стоп, OnTick, поля lastFloor/lastHFov | строки 1-687, 713-714 | ~600 | MainWindow.cs (шаг 1 цепочки; запись и воспроизведение выносят следующие шаги) |

- BuildStats: вход вместо полей окна передаётся параметрами (bool depthEnabled, double limitMinutes, double[]? floor).
- DepthImageRenderer: окно отдаёт элемент Image в конструкторе, вызывает depthRenderer.Draw(s.LatestDepth).
- Поверхность MainWindow не меняется: имена/сигнатуры/конструктор прежние, правки только внутренних вызовов.

## Правки

- tools/sensor_view/StatsTextBuilder.cs: новый, internal static class, методы FaceText / BuildStats / AppendUser,
  код перенесён слово в слово; BuildStats теперь принимает (s, frame, depthEnabled, limitMinutes, floor).
- tools/sensor_view/DepthImageRenderer.cs: новый, internal sealed class, Image в конструкторе, метод Draw.
- tools/sensor_view/MainWindow.cs: удалены поля depthBitmap/lastDepthDrawn и методы FaceText/BuildStats/AppendUser/DrawDepth;
  добавлено поле depthRenderer (инициализация в конструкторе первой строкой); 4 точки вызова переписаны:
  StatsTextBuilder.AppendUser (OnReplayTick), StatsTextBuilder.FaceText, StatsTextBuilder.BuildStats(с параметрами),
  depthRenderer.Draw (OnTick). Поверхность окна не менялась.
- tests/DanceLab.View.Tests/StatsTextBuilderTests.cs: новый, 8 фактов (FaceText 6, AppendUser 2).
- tests/DanceLab.View.Tests/DepthImageRendererTests.cs: новый, 6 фактов через StaRunner (без окна).

## Размеры (LOC, счётчик locfile.cjs)

| Файл | До | После |
|---|---|---|
| tools/sensor_view/MainWindow.cs | 790 | 606 |
| tools/sensor_view/StatsTextBuilder.cs | нет | 168 |
| tools/sensor_view/DepthImageRenderer.cs | нет | 45 |
| tests/DanceLab.View.Tests/StatsTextBuilderTests.cs | нет | 110 |
| tests/DanceLab.View.Tests/DepthImageRendererTests.cs | нет | 105 |

- MainWindow 606 LOC больше 200: остаток это запись (RecState, OnRecordButton, StopRecordingNow, OnRecordTick),
  воспроизведение (LoadReplay, OnReplayTick), старт/стоп сеанса и командная строка. Их вынос по брифу это
  следующие шаги цепочки (другие исполнители), в этом шаге не трогать. Методы длиннее 80 LOC не создавались
  (BuildStats ~72, AppendUser ~64).

## Проверка (попытка 1, провал сборки, исправлено)

- copy_check f8sh1: сборка упала, error CS0103 в DepthImageRenderer.cs: PixelFormats не найден
  (в новом файле был using System.Windows.Media.Imaging, а PixelFormats живёт в System.Windows.Media).
  Остальные проекты уже собирались: Core 982 passed + 2 skipped = 984, Capture 93 passed, Voice 22 + 1 skipped = 23.
- Исправление: добавлен using System.Windows.Media; проверка перезапущена.

## Проверка (попытка 2, зелёная)

- `bash /c/work/dancelab/.pm/copy_check.sh s51-svmain f8sh1`: build exit 0 (без ошибок и предупреждений), test exit 0.
- Passed! Core 984 total (982 passed, 2 skipped, отказов 0), Capture 93 passed, Voice 23 total (22 passed, 1 skipped), View 1294 passed, 0 skipped.
- Числа до: Core 984, Capture 93, Voice 23, View 1280. Рост View ровно на 14 новых фактов (8 StatsTextBuilder + 6 DepthImageRenderer), остальные проекты без изменений. Отказов 0.

## Итоговые размеры (LOC)

| Файл | До | После |
|---|---|---|
| tools/sensor_view/MainWindow.cs | 790 | 606 |
| tools/sensor_view/StatsTextBuilder.cs | нет | 168 |
| tools/sensor_view/DepthImageRenderer.cs | нет | 46 |
| tests/DanceLab.View.Tests/StatsTextBuilderTests.cs | нет | 110 |
| tests/DanceLab.View.Tests/DepthImageRendererTests.cs | нет | 105 |

Задача выполнена. Следующие шаги цепочки (вынос записи и воспроизведения) не начаты, по брифу.
