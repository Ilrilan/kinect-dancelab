# T111f8sv1: SceneSetupSolver и CaptureGestureTracker из MainWindow.Solver.cs

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sv1-solver.

## Сделано

Разбор исходного файла MainWindow.Solver.cs (285 строк, 209 строк кода) выполнен, две сущности вынесены.

| Сущность | Обязанность | Члены (Solver.cs:строки) | Куда | Тип и файл |
|---|---|---|---|---|
| Решатель полной настройки сцены | решение места по показам всех мест, запись данных и исхода | SolveSceneSetup (61-171), sceneSetupLastDeviationM (40) | новый класс | SceneSetupSolver, Features/SceneSetupSolver.cs, метод Solve, свойство LastDeviationM |
| Трекер протокола записи | кивок/покачивание/курсор протокола capture, снимок плоскости окна | TrackCaptureGestures (193-267), SnapshotCapturePlane (176-186), captureEvents, captureCursorLastSec, capturePlane, captureWidth, captureHeight (279-283) | новый класс | CaptureGestureTracker, Features/CaptureGestureTracker.cs, методы Track и Snapshot |

Личные данные трекера из MainWindow.cs (1345-1351) переехали в трекер: captureGestures, captureSync, captureCursorBuffer, captureCursorFrames, captureNodSecs, captureShakeSecs, captureLastFrameTicks.

Остаётся в MainWindow.Solver.cs: CoverageOk, PoseScore01, однострочные SolveSceneSetup/SnapshotCapturePlane/TrackCaptureGestures, EmitSceneSolved, данные показов настройки (sceneSetupAims, sceneSetupPassAims, sceneSetupRound, sceneSetupActing), preGameFlow, переходники sceneSetupLastDeviationM и captureEvents, явные реализации ISceneSetupSolverHost и ICaptureGestureTrackerHost.

Поверхности: ISceneSetupSolverHost: SceneSetupDiagonal, SceneSetupAims, SceneSetupPassAims, SceneSetupPlace, SceneSetupActing (чтение и запись), SceneSetupRound, SceneSetupCenterSamples, SceneSetupSolved (запись), SceneSetupLastMeanM (запись), SceneSetupCenterX/Z (запись), Scene (чтение и запись), SceneSetupPlaceName(place), SceneSetupPlayerPosition(), Note(kind, details), SayDebug, SceneCheckTolM, SetupMaxRounds, SaveScene, EmitSceneSolved(outcome). ICaptureGestureTrackerHost: ReplaySec(), NearestPoseForGestures(hold).

Замены в MainWindow.cs (единственная правка чужого файла, строки 1345-1351): шесть объявлений полей стали переходниками internal к трекеру (captureSync, captureCursorBuffer, captureCursorFrames, captureNodSecs, captureShakeSecs, captureLastFrameTicks; captureSync отдаёт тот же объект замка); объявление captureGestures удалено без переходника: внешних читателей у него нет (использовался только телом TrackCaptureGestures). В MainWindow.Solver.cs объявление captureEvents (строка 279) стало переходником internal к трекеру.

Отступление от буквы частного брифа: Solve и Track приняли хост параметром (Solve(host), Track(host)) вместо конструктора: this в инициализаторе поля запрещён (CS0027), а правка конструктора окна в MainWindow.cs вне брифа; общий бриф разрешает подачу хоста «через параметры конструктора или метода». Окно зовёт solver.Solve(this) и tracker.Track(this) одной строкой.

## Неверно или неточно

- Solve и Track приняли хост параметром метода (Solve(this), Track(this)) вместо конструктора: this в инициализаторе поля запрещён (CS0027), а единственная разрешённая правка MainWindow.cs это переходники полей. Общий бриф разрешает подачу хоста через параметр метода; окно оставило методы одной строкой.
- Первый прогон copy_check упал на CS0540 (частичное объявление класса окна в MainWindow.Solver.cs не перечисляло новые интерфейсы); добавлены ISceneSetupSolverHost, ICaptureGestureTrackerHost в объявление класса, прогон повторён. Итоговый прогон зелёный (четыре Passed!, отказов 0, build exit 0, test exit 0).
- Метод Solve: около 87 строк кода (тело 86 по сверке) больше лимита 80 из общего брифа: частный бриф требует перенос слово в слово; разрез метода менял бы перенесённый текст. Тело SnapshotCapturePlane осталось в окне с гейтом opts.Regress (частный бриф), поэтому занимает 7 строк.
- moved_check (host как instance): missing 76, surplus 213. Объяснение: имена членов окна в новом коде заменены на свойства хоста (sceneSetupAims → host.SceneSetupAims и т.п., счётчик не приводит регистр), плюс новые строки интерфейсов, using, явных реализаций и шапок. Точная сверка замен сделана отдельным скриптом .pm/normdiff.cjs (нормализация: journal?. → host., preGameFlow.Emit(SceneSolved, X) → host.EmitSceneSolved(X), имена полей → host-свойства): тело Track совпало целиком (разница 0/0), тело Solve отличается ровно пятью строками Emit (заложенная в брифе замена preGameFlow.Emit → EmitSceneSolved), тело Snapshot отличается ровно на замену трёх присваиваний параметрами (capturePlane = plane и т.д.) и уезд гейта opts.Regress в окно.
- MainWindow.cs остался длинным (777 строк кода до, 776 после): файл затронут переходниками, но его размер это сущности вне задачи (группы A1-A4, B1-B3, C1-C3 из facts-window-members.md, части цепочки T111f8); сокращать его в этой задаче нельзя по границам брифа.

## Пропущено

Нет.

### Проверки

| Файл | Строк кода до | после |
|---|---|---|
| tools/player_trial/MainWindow.Solver.cs | 209 | 56 |
| tools/player_trial/Features/SceneSetupSolver.cs | новый | 124 |
| tools/player_trial/Features/CaptureGestureTracker.cs | новый | 98 |
| tools/player_trial/MainWindow.cs | 777 | 776 |
| tests/DanceLab.View.Tests/SceneSetupSolverTests.cs | новый | 122 |
| tests/DanceLab.View.Tests/CaptureGestureTrackerTests.cs | новый | 80 |

dead_fwd2 по tools/player_trial: у новых типов и окна пустых пересылок нет; единственная пометка unused в Features/LoginFeature.cs:122 (EnterDuo) осталась от другой задачи, чужой файл не тронут.

Имена перед созданием проверены поиском: SceneSetupSolver и CaptureGestureTracker в проекте нигде не встречались.

Проверка одной командой: bash /c/work/dancelab/.pm/copy_check.sh sv1-solver sv1. Строки Passed!:
- Passed! Failed: 0, Passed: 1087, Skipped: 2, Total: 1089 - DanceLab.Core.Tests.dll (ожидалось 1087, 2 пропуска)
- Passed! Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed! Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (ожидалось 22, 1 пропуск)
- Passed! Failed: 0, Passed: 2206, Skipped: 0, Total: 2206 - DanceLab.View.Tests.dll (2199 + 7 новых фактов)

Сборка без ошибок и предупреждений (build exit 0, предупреждения в проекте считаются ошибками), отказов 0.

Новые тесты: tests/DanceLab.View.Tests/SceneSetupSolverTests.cs, 4 факта (сошёлся на середине круга даёт Place и обновляет acting; не сошёлся даёт Retry и отклонение по экрану места; не сошёлся снимает показы места и пробы центра; конец круга в допуске пишет сцену и даёт Saved). tests/DanceLab.View.Tests/CaptureGestureTrackerTests.cs, 3 факта (кивок даёт строку nod и секунду в списке; без указывающей руки строк курсора нет и буфер пуст; строки курсора идут с шагом не меньше 0,5 секунды).

Строки сняты (dead_fwd2 unused в своих файлах): 0.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка sv1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2206 (2199 и 7 новых фактов), отказов 0.
- `MainWindow.Solver.cs` прочитан целиком, `SceneSetupSolver.cs` прочитан целиком; механическое сравнение строк (split_norm.cjs с таблицей имён членов): не найдены только ожидаемые строки (объявления, строка журнала, пять подач события через `EmitSceneSolved`, две строки с переименованным членом-местом, три строки снимка и поле `captureEvents`, переехавшие к трекеру); тела совпали.
- Отступления исполнителя приняты: хост подаётся параметром метода (`Solve(this)`, `Track(this)`), потому что инициализатор поля окна не видит `this`, а конструктор окна вне брифа; метод `Solve` около 87 строк кода (выше ориентира 80), потому что тело перенесено слово в слово.
- Размеры: `MainWindow.Solver.cs` 209 → 56, `SceneSetupSolver.cs` 124, `CaptureGestureTracker.cs` 98, тесты 122 и 80; `MainWindow.cs` 777 → 776 (шесть полей стали переходниками к трекеру, одно снято).
- Первый полный прогон упал на CS0540 (интерфейсы не были перечислены в объявлении класса окна), исправлено, второй зелёный.
