# T111f5b-Scene. Вынос фичи

## Ход работы

- 04:56 Старт. Прочитан бриф, спека (раздел «Фичи», шаблон выноса, принципы 1,2,4,5,7,11), инвентаризация arch-facts-areas (область scene3d), образцы TutorialFeature/MediaFeature/ProfilesFeature.
- 05:05 Карта области снята фактическим поиском: файл MainWindow.Scene3d.cs — 7 методов (CollectFloorSample, RecalcFloor, TrackFloorY, UpdateFloor, FloorHudLine, UpdateScene, RootHeight static) + 2 поля (floorYmSmoothed, measuredFloorHeightM). Все 6 нестатических методов зовутся из чужих файлов окна (Capture: TrackFloorY +=; Startup: UpdateFloor/RecalcFloor/UpdateScene; Play: CollectFloorSample/FloorHudLine) — всем пересылки. RootHeight зовётся только внутри области.
- 05:05 Решение по виду: sceneFront/sceneTop/sceneStats/sceneNoSensor — приватные поля MainWindow (MainWindow.cs:84-98), ни PreGameChrome, ни GameChrome их не держат (конструктор GameChrome() без ссылки на окно), поэтому пустая частица GameChrome.Scene.cs : ISceneView не соберётся (CS0535). ISceneView реализует само окно явной реализацией в MainWindow.Scene3d.cs (там же, где ISceneHost) — по образцу MediaFeature, поверхности которой тоже выставляют WPF-элементы (Grid VideoPanel).
- 05:06 Скрипт переноса .pm/transfer_scene.mjs (по строкам, с проверкой сохранности) — выполнен успешно. Сборка: после исправления namespace (SceneSettings — DanceLab.Core.Scene, не Settings; поправлено в SceneFeature.cs, MainWindow.Scene3d.cs, SceneFeatureTests.cs) — 0 ошибок, 0 предупреждений. Тесты решения одним вызовом — все зелёные.
- 05:08 Проверка фактов тестов в собранной DLL, git status копии: изменены только файлы задачи. Отчёт.

## Итог

### Сделано

Файлы (все — в копии C:\work\dancelab-wt\feat-scene):
- `tools/player_trial/Features/SceneFeature.cs` (новый, 315 строк): ISceneView, ISceneHost, класс SceneFeature — 7 методов области, 2 поля области (floorYmSmoothed +FloorSampleCap, FloorMinSamples, KinectFloorAlpha, AnkleNames из MainWindow.cs), приватные пересылки с прежними именами (образец TutorialFeature: «имена сохранены — тела не менялись»).
- `tools/player_trial/MainWindow.Scene3d.cs` (233 → 52 строки): пересылки области (6), свойство `private SceneFeature sceneFeature => _sceneFeature ??= new SceneFeature(this, this);` (имя `sceneFeature` свободно; окно владеет элементами сцены и общими полями пола, поэтому реализует обе поверхности и передаётся фиче дважды), явные реализации ISceneView (4) и ISceneHost (13). Конструктор окна не правился.
- `tools/player_trial/MainWindow.cs` (2303 → 2298): только строки полей области — удалены 8 строк, уехавших в фичу (FloorSampleCap, FloorMinSamples, KinectFloorAlpha, AnkleNames 5 строк; комментарий блока «пол сцены (S15 + T17)…» остался — над оставшимися общими полями), вставлены 3 строки measuredFloorHeightM (///+поле дословно, после rawFloorY) — поле осталось в окне, его читает SceneCheck (MainWindow.SceneCheck.cs:121,127,130).
- `tests/DanceLab.View.Tests/SceneFeatureTests.cs` (новый): заглушки StubSceneView (живые SceneCanvas/TextBlock в STA), StubSceneHost (поля пола + Session=null), 9 фактов.
- Скрипт: `.pm/transfer_scene.mjs` (временный, .pm).

Перенос: 7 методов, 173 строки (включая пустые), из них непустых 163. Проверка сохранности строк скриптом: **потерянных 0**; 100 строк встречаются в новом файле ровно столько же раз; 57 структурных строк (`        {`/`        }`, `return;`, `lock (floorYSync)`) — чаще, т.к. в файле появились интерфейсы и конструктор; 6 подписей изменены единственным допустимым образом `private` → `internal` (RootHeight остался `private static` — зовётся только внутри области, строка не менялась). Тела методов — слово в слово: доступ к членам окна/вида оставлен через приватные пересылки с прежними именами (`private double floorYm { get => host.FloorYm; ... }`, `private SceneCanvas sceneFront => view.SceneFront;`), как в TutorialFeature.

### Поверхности (обе объявлены в SceneFeature.cs)

`ISceneView` — 4 члена, 7 обращений перенесённого кода: SceneFront (3: TrackerId=200, SetUsers 202, SetFloor 204), SceneTop (2: TrackerId 201, SetUsers 203), SceneStats (1: Text 208), SceneNoSensor (1: Visibility 213). Реализует MainWindow явной реализацией в MainWindow.Scene3d.cs (члены вида — его поля; «члены, которых не хватает, сделать internal» не понадобилось). GameChrome.Scene.cs не создавался: у GameChrome нет членов живой сцены и ссылки на окно — пустое объявление `class GameChrome : ISceneView { }` не компилируется (CS0535).

`ISceneHost` — 13 членов (число обращений перенесённого кода): LastFloorSampleUs get/set 2 (41,46); FloorAnkleHeights get 4 (71,73,76,84); AnkleReady get/set 3 (86,96,125); AnkleFloorYm get/set 4 (87,95,139,141); FloorYSync get 2 (104,119); RawFloorY get/set 2 (106,121); FloorSource get/set 4 (124,125,157,204); FloorYm get/set 5 (134,139,160,161,204); MeasuredFloorHeightM get/set 3 (130,139,141); Scene get 1 (126); Session get 1 (172); Tick get 1 (205); NearestUserId 1 (181). Реализует окно явной реализацией; закрытые члены окна остались закрытыми. Устройства и ядро напрямую фича не получает: область их не зовёт (сессия и настройки сцены — через host; кадр пола приходит вызовом TrackFloorY).

### Пересылки (6, все в MainWindow.Scene3d.cs, вызывающий код не менялся)

- `CollectFloorSample(ReconstructedPose, long)` — MainWindow.Play.cs:190
- `RecalcFloor()` — MainWindow.Startup.cs:768
- `TrackFloorY(SkeletonFrame)` — MainWindow.Capture.cs:448,491,535 (подписка/отписка обработчика кадров)
- `UpdateFloor()` — MainWindow.Startup.cs:765
- `FloorHudLine(CultureInfo)` — MainWindow.Play.cs:356
- `UpdateScene()` — MainWindow.Startup.cs:779

Из проверок (Regression/, Shots/) методы области не зовутся: RootHeight там — свойство кадра, не метод окна.

### Таблица полей

| Поле | Пользователи до выноса | Решение |
| --- | --- | --- |
| FloorSampleCap, FloorMinSamples, KinectFloorAlpha (const) | только scene3d | переехали в фичу (строки из MainWindow.cs удалены) |
| AnkleNames (static readonly) | только scene3d | переехала в фичу |
| floorYmSmoothed (был в Scene3d.cs) | только scene3d | переехал в фичу |
| measuredFloorHeightM (был в Scene3d.cs) | scene3d + SceneCheck (3) | остался в окне (строки перенесены в MainWindow.cs), host get+set |
| floorAnkleHeights | scene3d + Play (сброс :244) | остался в окне, host get (только мутация ссылки) |
| ankleFloorYm | scene3d + Play (:246) | остался, host get+set |
| ankleReady | scene3d + Play (:245) | остался, host get+set |
| floorYm | scene3d + Play (:192,249) + Capture (:100) + Tutorial/Login (через ITutorialHost/ILoginHost) | остался, host get+set |
| floorSource | scene3d + Play (:248) | остался, host get+set |
| lastFloorSampleUs | scene3d + Play (:247) | остался, host get+set |
| floorYSync | scene3d + Capture (:494,549) + Play (:240) | остался, host get |
| rawFloorY | scene3d + Capture (:496,551) + Play (:242) | остался, host get+set |
| scene (SceneSettings) | общее (SceneCheck, SceneSetup, Solver, Input) | остался, host get (фича только читает) |
| session, tick | общее по брифу | остались, host get |
| sceneFront, sceneTop, sceneStats, sceneNoSensor | startup (раскладка) + scene3d | остались в окне, доступны фиче через ISceneView |
| FloorRecalcTicks | не поле области (зовёт Startup рядом с вызовом RecalcFloor) | не тронут |

### Имущество входа (шаблон, п. 6)

MainWindow.Input.cs проверен: регистраций действий таблицы и мостов `Legacy…` области scene3d **не найдено** — 0. Все Legacy-мосты (HeadYes, HeadNo, TutorialShake, Shake, CameraRowBack, CloseProfiles, CancelEditor, HeaderBack) и упоминания «scene» в Input.cs относятся к областям входа/жестов/scenesetup (чужие задачи) — не тронуты.

### Тесты (9 фактов, без окна, StaRunner; стиль MediaFeatureTests)

CollectFloorSample_DeduplicatesByDeviceTimeUs; CollectFloorSample_PoseWithoutAnklesAddsNothing; RecalcFloor_ReadyOnlyAfterMinSamples; UpdateFloor_TrackerFloorAcceptedImmediately; UpdateFloor_ShiftsFloorByManualSensorHeight; UpdateFloor_AnkleFallbackWhenNoTrackerFloor; FloorHudLine_ReportsSource; UpdateScene_WithoutSessionShowsNoSensor; UpdateScene_StatsRefreshEverySixthTick.

Без окна не проверяются (устройства): UpdateScene при запущенной сессии (нужна живая PlayerSession сенсора) — проверен только путь «сенсор не запущен». Методов с медиа и таймерами у фичи нет.

### Прогон

- `dotnet build C:/work/dancelab-wt/feat-scene/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — **0 ошибок, 0 предупреждений**.
- `dotnet test C:/work/dancelab-wt/feat-scene/DanceLab.sln -p:NuitrackNet=...` (один вызов): DanceLab.View.Tests **442 пройдено / 0 провалено** (включая 9 новых фактов — вхождение проверено по собранной DLL), DanceLab.Core.Tests **491 / 0** (2 skip — fixture-тесты владельца), DanceLab.Capture.Tests **55 / 0**, DanceLab.Voice.Tests **9 / 0** (1 skip). Регрессии с окном не запускались (по брифу).

### Не подтвердил / проблемы

- Первый прогон сборки: 3 ошибки CS0246 SceneSettings — неверно выбранный namespace (DanceLab.Core.Settings вместо фактического DanceLab.Core.Scene), исправлен в 3 файлах задачи; далее сборка 0/0.
- Частица `GameChrome.Scene.cs` из брифа не создавалась (обоснование выше); вид для этой области — само окно. Выбор по букве шаблона описан в «Ход работы», 05:05.
- Числа из arch-facts-areas.md устарели (строки 4899–5064 не совпадают с нынешними 38–231 в файле области) — состав методов области совпадает с фактическим файлом.
