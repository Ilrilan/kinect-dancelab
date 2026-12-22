# T111f8aa — состояние пола переезжает в SceneFeature (правило 10)

- Копия репозитория: `C:\work\dancelab-wt\t111f8aa` (основная ветка)
- HEAD на старте: 0394f40
- Время начала: 2026-12-22, первая половина дня (локальное)

## Ход работы

- Прочитан бриф `.pm/task.md`.
- Прочитаны все файлы из пунктов A-C брифа; поиск подтвердил: поля-значения заглушек
  (`FloorYmValue`, `RawFloorYValue`, `AnkleReadyValue`, `AnkleFloorYmValue`,
  `LastFloorSampleUsValue`, `FloorSourceValue`, `FloorYSyncValue`,
  `FloorAnkleHeightsValue`) вне `StubAttemptHost.cs` и `SceneFeatureTests.cs`
  не читаются — сняты вместе с членами.
- Сделано по пунктам:
  - A1: из `ISceneHost` сняты 8 членов пола с их комментариями (SceneFeature.cs).
  - A2: 8 пересылок к хосту заменены собственным хранилищем (точно из брифа).
  - A3: добавлены `internal double FloorYm`, `internal void ClearRawFloor()`,
    `internal void ResetFloor()` (тела из брифа слово в слово).
  - A4: в `ISceneActions` добавлены `double FloorYm { get; }` и `void ResetFloor();`
    с комментариями; в классе — явные реализации рядом с остальными.
  - A5: добавлены 7 свойств `...ForChecks`; `RawFloorYForChecks` — get и set под
    `lock (floorYSync)`.
  - B6: в MainWindow.cs сняты 8 полей, `FloorRecalcTicks` с комментарием оставлен,
    добавлена пересылка `private double floorYm => sceneFeature.FloorYm;`.
  - B7: из MainWindow.Scene3d.cs сняты 8 явных реализаций ISceneHost.
  - B8: в MainWindow.Capture.cs два блока `lock` заменены на
    `sceneFeature.ClearRawFloor();` (комментарий StopAsync сохранён на строке).
  - B9: из IAttemptHost.cs сняты 8 членов вместе с заголовком секции
    «пол сцены и калибровка пола» (секция описывала только их).
  - B10: из MainWindow.Play.cs сняты 8 явных реализаций IAttemptHost.
  - B11: из AttemptFeature.cs сняты 8 пересылок; в ResetBodyCalibration блок сброса
    заменён на `Scene.ResetFloor();` (резолвер — `private ISceneActions Scene =>
    sceneFactory()`, строка 229); в StepUserBody `() => floorYm` → `() => Scene.FloorYm`.
  - B12: MainWindow.Login.cs, MainWindow.Tutorial.cs, UserBodyStep.cs, Login/*,
    TutorialFeature.cs, Regression/*, Shots/* не менялись.
  - C13: из StubAttemptHost.cs сняты 8 членов и их поля-значения (у поля
    `AnkleReadyValue` была общая строка объявления с `StartGateSessionDemoValue` —
    объявление сохранено).
  - C14: в StubAttemptScene добавлены `public double FloorYm => 0.9;` и
    `public void ResetFloor() { Calls.Add("ResetFloor"); }`.
  - C15: из StubSceneHost сняты 8 членов и 8 полей-значений; 8 обращений тестов
    переведены на свойства `ForChecks` фичи; действия и ожидания не менялись.
- Осталось: доказательства (п. 16-17), сборка и тесты (п. 18).

## Доказательства (п. 16-17)

- Объявлений-полей окна с восемью именами в MainWindow.cs: 0 (grep, rc=1).
- Обращений `host.` к восьми именам в SceneFeature.cs: 0.
- Членов с этими именами в IAttemptHost.cs: 0; в ISceneHost остались только
  MeasuredFloorHeightM, Scene, Session, Tick, NearestUserId.
- В AttemptFeature.cs обращений к восьми именам в коде: 0 (одно упоминание в
  doc-комментарии, строка 346, не код).
- MainWindow.Capture.cs: `lock (floorYSync)` — 0; вызовов `ClearRawFloor` — ровно 2
  (строки 535 StopAsync, 587 StopNow).
- `TrackFloorY` и `UpdateFloor` держат `lock (floorYSync)` как прежде:
  SceneFeature.cs строки 261 и 275 (плюс ClearRawFloor 114 и RawFloorYForChecks 142/150).
- `git diff --numstat`: 10 файлов — AttemptActionsStubs.cs (2/0),
  SceneFeatureTests.cs (21/36), StubAttemptHost.cs (1/13), IAttemptHost.cs (0/10),
  AttemptFeature.cs (2/19), SceneFeature.cs (76/32), MainWindow.Capture.cs (2/8),
  MainWindow.Play.cs (0/8), MainWindow.Scene3d.cs (0/8), MainWindow.cs (1/8).
  Regression/, Shots/, Login/, TutorialFeature.cs, UserBodyStep.cs,
  MainWindow.Login.cs, MainWindow.Tutorial.cs в диффе отсутствуют (grep по
  git status — 0 строк).
- Формат: во всех 10 файлах CRLF во всех строках, BOM нет, файл кончается
  переводом строки.

## Сборка и тесты (п. 18)

- `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...`: ошибок 0,
  предупреждений 0 (7.3 с).
- `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...`: View.Tests 792
  (пройдено 792, не пройдено 0), Core.Tests 594 (592 пройдено, 2 пропущено,
  не пройдено 0); попутно Capture.Tests 57 (0 не пройдено), Voice.Tests 10
  (9 пройдено, 1 пропущено).
- Замечание: точечный `dotnet test tests/DanceLab.View.Tests` без указания
  платформы ищет dll в bin/Debug, а сборка идёт в bin/x64/Debug; ключ `--platform`
  SDK 6.0.413 не поддерживает, поэтому прогон сделан по решению — числа по
  проектам видны по-отдельности в его сводке.

