# Факты: высота сенсора рулеткой и верх головы (S133, S134)

Сбор только чтение, 2026-12-21. Дополняет knowledge/status/reports/height-facts.md (формула роста, фазы мерок, тесты) — там см. вопросы B частично. Здесь: пол сенсора, сцена, экран «Параметры сцены», быстрая проверка, тесты пола/сцены.

## Важно: MainWindow разбит на partial-файлы

`tools/player_trial/MainWindow.cs` сейчас 2341 строка (MainWindow.cs:1-2341), код разнесён по partial: `MainWindow.SceneCheck.cs`, `MainWindow.Scene3d.cs`, `MainWindow.SceneSetup.cs`, `MainWindow.Ritual.cs`, `MainWindow.Play.cs`, `MainWindow.Capture.cs`, `MainWindow.Startup.cs` и др. (ls tools/player_trial/MainWindow.*.cs). Старые ссылки вида «MainWindow.cs:1170» в height-facts.md частично устарели — актуальные места ниже.

## A. Пол

Два независимых «пола»:

1) **Поверхностный пол кадра floorYm** (S15/T17) — плоскость Kinect как число FloorY.
- Источник: Kinect FloorClipPlane → `SkeletonFrame.FloorY` — src/DanceLab.Capture/Frames.cs:125 (`Пол от трекера: SkeletonFrame.FloorY из FloorClipPlane (Kinect)`), :154; выбор источника `PickFloorSource(double? frameFloorY, bool anklesReady)` — Frames.cs:162-164 (валидный |y| < 3 м приоритетен над лодыжками).
- Приём: подписка `created.Source.FrameReceived += TrackFloorY` — MainWindow.Capture.cs:348; `TrackFloorY` — MainWindow.Scene3d.cs:102-108; итог `UpdateFloor()` — MainWindow.Scene3d.cs:113-131 (формула сглаживания floorYm += 0.3*(raw−floorYm), константы FloorSampleCap/FloorMinSamples/KinectFloorAlpha — там же, блок 60-97; fallback лодыжек — 2-й перцентиль, RecalcFloor MainWindow.Scene3d.cs:82-97).
- Вид: одно число — высота пола в системе сенсора (м); наклона нет.
- Потребители floorYm (таблица):

| файл:строка | для чего |
|---|---|
| MainWindow.Play.cs:192 | Canonicalizer.ToCanonical(pose, bones, legM, floorYm, heading) — канонизация позы |
| MainWindow.Tutorial.cs:122 | ToCanonical для обучения |
| MainWindow.Ritual.cs:46, 207 | пол передаётся в мерки (BodyMeasures) при ритуале; демо — 0.0 |
| MainWindow.Scene3d.cs:183 | sceneFront.SetFloor(floorYm, ...) — рисование пола в «Сцена сенсора» |
| SceneCanvas.cs:86, 245, 751, 770 | призрак/HUD: линия пола floorPx и подпись «пол N м» |

2) **Пол сцены FloorInfo** (S110) — объект с высотой И наклонами; он же в scene.json.
- `public sealed record FloorInfo(double SensorHeightM, double PitchDeg, double RollDeg)` — src/DanceLab.Core/Scene/FloorInfo.cs:7 (высота сенсора над полом в метрах + тангаж вокруг X, крен вокруг Z в градусах).
- Из плоскости Kinect: `FloorGeometry.FromPlane(a,b,c,d)` — src/DanceLab.Core/Scene/FloorGeometry.cs:14-29: высота = |d|/√(a²+b²+c²), нормаль переворачивается при b>0, тангаж atan2(nz,ny), крен atan2(−nx,ny). Плоскость приходит как `SceneInfo.FloorPlane` (double[4]) — src/DanceLab.Capture/Frames.cs:75-89.
- Запись в сцену: `CalibrateSceneFromRitual` — MainWindow.SceneCheck.cs:43-74 (plane из кадра ритуала, WithFloor:58, вырожденная плоскость — пропуск:61-64), вызовы из MainWindow.Ritual.cs:144, 151.
- Повтор по записи: при воспроизведении FloorPlane сохраняется/читается в записи как есть — src/DanceLab.Capture/SkeletonRecord.cs:261-286 (запись floorPlane и floorY в scene.other), :449 (чтение FloorY из scene.other, в старых записях null); ReplayPoseSource «Scene и FloorY остаются как записаны» — src/DanceLab.Capture/ReplayPoseSource.cs:14. Отдельного пересчёта пола из записи в MainWindow не нашёл.

## B. Рост (дополнение к height-facts.md, там формула и тесты)

- Константа: `public const double HeadTopM = 0.11;` — src/DanceLab.Core/Profiles/BodyMeasures.cs:14; все обращения: doc-комментарий BodyMeasures.cs:16 и формула `var heightM = head.Y - floorYm + HeadTopM;` — BodyMeasures.cs:104-105. Других обращений в коде нет (grep HeadTopM по src/tools/tests).
- Пол в формулу приходит аргументом floorYm из MainWindow.Ritual.cs:46 и 207 (`var floor = ritualDemo ? 0.0 : floorYm;`) — то есть из поверхностного пола кадра (п. A.1), НЕ из сцены FloorInfo. Сдвиг пола сцены сам по себе рост не изменит; изменит только сдвиг floorYm.
- Показ роста: строка «Рост N см …» — `MeasuresText` tools/player_trial/PreGameChrome.Profiles.cs:473-477; таблица мерок профиля — PreGameChrome.Profiles.cs:687 (`AddMeasureRow(table, "Рост", Cm(reference.HeightM))`); округление `Cm` до целого см — PreGameChrome.Profiles.cs:479-480 (комментарий «Метры в сантиметрах с округлением до целого (S67, T71)»).
- Правка константы по спеке: S134 — specs/player/trial-scene-height.md:18 («плюс 0,18 метра (прежде 0,11)»); старое значение в таблице specs/player/trial-pre-game.md:169. Обоснование — specs/player/trial-scene-height.md:10.

## C. Сцена

- Класс: `SceneSettings` — неизменяемый, With-методы (src/DanceLab.Core/Scene/SceneSettings.cs:10-106). Поля: `DiagonalIn` double (39-40, «внесена руками»), `Screen` ScreenPlane? (42-43), `Floor` FloorInfo? (45-46, «null: сенсор пола не дал»), `FacingDeg` double NaN-маркированный (48-49), `PlayerStart` Vec3? (51-52), `CheckErrorM` (54-55), `CalibratedUtc`/`CheckedUtc` (57-61), `Sensors` (63-64). `WithFloor(FloorInfo)` — SceneSettings.cs:86-94.
- Состояние хранилища: `SceneStoreState(Current, Versions)` — src/DanceLab.Core/Scene/SceneStoreState.cs:10-31 (Versions — список прежних текущих).
- Файл: путь `корень/data/scene/scene.json` — SceneStore.cs:25-26, 369-379 (корень — ближайший предок каталога сборки с DanceLab.sln). Формат (SceneStore.cs:87-163): `formatVersion` (1 или 2, :22-23, :101-104), `current` — объект настроек, `versions` — массив настроек. Ключи настроек: `diagonalIn` (обязателен, :145-148), `screen` {centerX, centerY, centerZ, yawDeg, pitchDeg, widthM, heightM} (:165-184), `floor` {sensorHeightM, pitchDeg, rollDeg} (:186-201), `facingDeg` (:157), `playerStart` {x,y,z} (:152, 203-224), `checkErrorM` (:159), `calibratedUtc`/`checkedUtc` (:160-161), `sensors` (:162, 271-296). NaN пишется как null (:18), Load при любой неудаче даёт Empty (:13-14, 44-48), Save — через .tmp + File.Replace (:51-85).
- Версии: при каждом сохранении прежний current дописывается в versions — MainWindow.SceneCheck.cs:88-90 (`var versions = new List<SceneSettings>(previous.Versions) { previous.Current };`); запись идёт из CalibrateSceneFromRitual (:73) и ApplySceneParamsSave (:112). Версия файла (formatVersion) и версии сцены (versions) — разные вещи; тесты Store_Versions_AccumulateOnNewCurrent и др. (п. F).
- Поля «вносятся руками»: пометка «внесено» в таблице «Параметров сцены» сейчас только у «Диагональ» — PreGameChrome.SceneParams.cs:244 (`Add("Диагональ", …, "внесено")`); все остальные строки — «измерено» или «—» (например «Высота сенсора» … «измерено» — :262-267). Документальное подтверждение ручного поля — SceneSettings.cs:39.

## D. Экран «Параметры сцены»

- Построение: `RebuildSceneParams()` — tools/player_trial/PreGameChrome.SceneParams.cs:83-200. Таблица из `SceneParamRows()` (:235-308) — 14 строк, два блока по 7 (:140-149), блок строит `BuildSceneParamsBlock` (:322-361): колонки имя/значение/пометка, `IsHitTestVisible = false` (:328) — таблица текстовая, ввода в ней нет. Сцены нет — «Сцена не настроена» и кнопка «Настроить сцену» (:103-129).
- Числовое поле сейчас одно — диагональ: кнопки-ступени в полосе ряда 2. Ступени `DiagonalSteps` (:160-172): замыкание Pick пишет `selectedDiagonal = step` (без сохранения), «Сохранить» (:174-180) зовёт событие `SceneParamsSaveRequested` только если ступень выбрана. Полосу строит `SetBand` — tools/player_trial/PreGameChrome.cs:1983; поиск кнопки по подписи — `FindBandButton` PreGameChrome.cs:1285. Ввода с клавиатуры на экране нет; мышью кнопки не водятся (курсор жеста и полоса — жесты; прямого mouse-ввода значений не нашёл — «не подтвердил»).
- Как изменение доходит до сцены: событие `SceneParamsSaveRequested` подписано в MainWindow.cs:1944 (`preGame.SceneParamsSaveRequested += ApplySceneParamsSave;`) → `ApplySceneParamsSave()` — MainWindow.SceneCheck.cs:104-113: `scene = scene.WithDiagonal(diagonal); SaveScene();`. Обновление открытого экрана — `SetScene` → `RebuildSceneParams` — tools/player_trial/PreGameChrome.Scene.cs:61-73.
- Где хранится измеренная сенсором высота: поле `sceneData` типа SceneSettings в PreGameChrome — tools/player_trial/PreGameChrome.cs:248; значение ставится `SetScene(scene)` (PreGameChrome.Scene.cs:63). Сама высота — `sceneData.Floor.SensorHeightM` (читается в SceneParams.cs:265). В окне — поле `scene` MainWindow (сцена загружается при старте: scenePath и SceneStore.Load — MainWindow.cs:644, MainWindow.Startup.cs:45-48).
- Строка «Высота сенсора» уже есть в таблице (SceneParams.cs:264-265) — для внесённого значения потребуется новая пометка (сейчас жёстко «измерено») и редактируемость.

## E. Быстрая проверка и настройка сцены: кто читает высоту пола/сенсора

| место | что делает |
|---|---|
| SceneSettings.AssumedScreen — SceneSettings.cs:136 | `var centerY = -Floor!.SensorHeightM + AssumedCenterHeightM;` — единственное место в Core, где высота сенсора влияет на геометрию: центр экрана по предположению на 1 м над полом |
| MainWindow.Input.cs:864-900 GestureScreenPlane | экран для курсора жеста: сохранённый scene.Screen (:880-883), иначе AssumedScreen (:887-891), иначе демо — косвенно зависит от высоты через AssumedScreen |
| MainWindow.SceneSetup.cs:143 | `sceneSetupActing = scene.Screen ?? scene.AssumedScreen();` — полная настройка играется по сохранённому экрану или по предположению |
| MainWindow.SceneSetup.cs:704, MainWindow.SceneCheck.cs:241-244 | `ScreenSolver.ResidualM(actingPlane, aim)` — ошибки показов/точек считаются по этой плоскости |
| tools/player_trial/SceneCanvas.cs:91,147,394-404 | 3D сцена (S118): сетка пола на `floorY = -(axonFloor?.SensorHeightM ?? 0.0)`; axonFloor подаётся `SetAxonScene(...)` из RebuildScene3d — PreGameChrome.Scene.cs:99-100 |
| tools/player_trial/Program.cs:228-232 | печать сцены в консоли: «floor: высота сенсора N м, тангаж …, крен …» |
| tools/sensor_view/MainWindow.cs:283, 647 | просмотрщик читает FloorPlane из кадров записи для рисования пола |
| GhostCanvas.cs:283, 305, 830-833, 887-893 | пол призрака — экранная линия FloorScreenY (SceneFollower), FloorInfo не читает; но поза призрака канонизируется с floorYm (MainWindow.Play.cs:192) |

Сама быстрая проверка (StepSceneCheck — MainWindow.SceneCheck.cs:188-254) высоту сенсора напрямую не читает; её результат зависит от плоскости экрана, а значит от AssumedScreen, когда сохранённого экрана нет. Потребление Floor в скоринге не нашёл («не подтвердил»).

## F. Тесты

Пол и наклоны (Core):
- tests/DanceLab.Core.Tests/SceneTests.cs: `FloorGeometry_FromPlane_GivesHeightAndZeroTilts` (:54), `FloorGeometry_FromPlane_FiveDegreeTilts` (:65); roundtrip пола в хранилище (:339-347, 361, 385-388 — «высота сенсора», «тангаж пола», «крен пола»); `Store_FullSettings_RoundTrip` (:358), `Store_Versions_AccumulateOnNewCurrent` (:485), версии файла 1/2 (:525, 569, 595), `AssumedScreen_*` (:640, 647, 667).

Пол в захвате и записях:
- tests/DanceLab.Capture.Tests/FloorTests.cs: `FloorYFromPlaneComputesHeightOnYAxis` (:55), `FloorYFromPlaneReturnsNullForUnmeasuredPlane` (:69), `PickFloorSourcePrefersTrackerFloorOverAnkles` (:76), `PickFloorSourceFallsBackToAnklesWhenFloorYInvalid` (:84), `RecordWritesFloorYIntoSceneOtherAndReadsItBack` (:96), `RecordWithoutFloorYKeepsSceneWithoutF
ield` (:116), `RecordWithFloorYButNoSceneStillRoundTrips` (:127), `LegacyRecordLinesWithoutFloorYReadAsNull` (:142).

Мерки/рост — см. height-facts.md п. 5 (ProfileTests.cs:22, 88-95; RitualDemoTests.cs:141; ProfileStoreTests.cs:64-71).

Фикстура data/preview/pointing-fixture-20261220.json: читает только tests/DanceLab.Core.Tests/PointingRayTests.cs:307-311 (`OwnerRecording_PointingRay_SolverConverges`, SkippableFact — файла нет, пропуск). Проверяет не пол и не рост, а сходимость решателя по лучу указания «глаза → кончик кисти» против «плечо → запястье» на записи владельца от 20.12: после 2 проходов средний остаток <= 0,100 м, после 4 — <= 0,070 м (:296-302). Пол/высоту сенсора фикстура не проверяет.

## Пропущено

- Содержимое data/scene/scene.json и самой фикстуры не читалось (data/ запрещён) — формат подтверждён только по коду SceneStore.cs.
- Ввод с клавиатуры/мыши на «Параметрах сцены» — не подтвердил: числового текстового ввода на экране нет, значения ставятся кнопками полосы.
- Прямого чтения FloorInfo / Floor.SensorHeightM в скоринге не нашёл.
- Спека specs/player/trial-scene-height.md читана выборочно (строки 10, 18) по поиску HeadTopM — полное чтение S133 не делалось, бюджет.
