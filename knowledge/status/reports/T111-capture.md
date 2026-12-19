# T111a: захват, источник «из записи»

## Ход работы

16:05 — читаю спеку `specs/player/trial-replay.md`, `Frames.cs`, `SkeletonRecord.cs`, тесты.

16:07 — написаны `src/DanceLab.Capture/ReplayPoseSource.cs` (класс целиком: конструктор с чтением записи, реальные часы на фоновом потоке, ручные часы с `Pump`/`ManualTime`, loop кругами) и `tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.cs` (10 тестов).

16:08 — первая сборка: 1 ошибка nullable в тестах (CS8602, цепочка `Scene.Other` через индексатор), поправил `!`. Сборка: 0 предупреждений, 0 ошибок.

16:09 — прогон тестов решения: Core 306/306, View 153/153, Voice 8 прош. + 1 пропуск (как ожидалось), Capture 54/55 — упал мой тест Pump: создал источник с настоящими часами вместо manualClock:true и фоновый поток подал кадр. Правка теста (manualClock: true во всех Pump-тестах), перегон.

16:11 — перегон: Capture 55/55.

16:12 — финальный прогон тестов решения: Core 306, Capture 55, View 153 — все пройдены, 0 упавших; Voice 8 пройдено + 1 пропуск (ожидаемо без папки data). Сборка 0 предупреждений, 0 ошибок.

## Итог

Сделано (только файлы из брифа, только в копии `C:\work\dancelab-wt\t111lib`):
- `src/DanceLab.Capture/ReplayPoseSource.cs` — новый файл, класс `ReplayPoseSource : IPoseSource` по контракту спеки `specs/player/trial-replay.md`, блок «Захват».
- `tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.cs` — новый файл, 10 тестов.
- Другие файлы не трогал, игру не трогал (ключи --replay — T111b).

Итоговая сигнатура своими словами:
- `ReplayPoseSource(string path, double speed = 1.0, bool loop = false, bool manualClock = false)`: читает skeleton.jsonl целиком (File.OpenRead + SkeletonRecordReader), кадры в памяти в исходном порядке. Файла нет/запись не читается/0 кадров — InvalidOperationException с путём в сообщении и InnerException; speed <= 0 или NaN — ArgumentOutOfRangeException. Время кадра = (DeviceTimeUs − DeviceTimeUs первого кадра)/1e6; FrameCount, DurationSec (время последнего кадра).
- Свойства: TrackerId и Sensor из заголовка записи, IsAvailable всегда true, событие FrameReceived.
- Настоящие часы: Start запускает фоновый IsBackground-поток, который по Stopwatch с шагом Thread.Sleep(1) (меньше 2 мс) подаёт кадры с временем записи не больше elapsed*speed, по одному, тем же объектом кадра (HostTimeUtcTicks/Scene/FloorY как записаны); Stop останавливает поток и ждёт его; повторный Start — с первого кадра; без loop поток по конце записи заканчивается, с loop — играет снова с первого кадра без сброса часов (время кадра = (lap*DurationSec + sec)/speed); Dispose зовёт Stop.
- Ручные часы (manualClock: true): Start/Stop — пустые; `int Pump(double toSec)` синхронно подаёт все ещё не поданные кадры с временем воспроизведения (lap*DurationSec + sec)/speed не больше toSec и возвращает число поданных (кадр с временем 0 подаётся первым Pump(0)); `double ManualTime` — время воспроизведения последнего поданного кадра (0, пока ничего не подано).

Проверка:
- Сборка решения: 0 предупреждений, 0 ошибок.
- Тесты решения: Core.Tests 306 пройдено / 0 упало; Capture.Tests 55 пройдено / 0 упало (было 45 + 10 новых); View.Tests 153 пройдено / 0 упало; Voice.Tests 8 пройдено + 1 пропуск Fixtures_RecognizedAsTheirPhrases (ожидаемо в копии без папки data).

Не подтвердил / проблемы:
- Шаг опроса реальных часов — Thread.Sleep(1); фактическая гранулярность зависит от системного таймера Windows и может превышать 2 мс, но кадры никогда не приходят раньше своего времени (подача — по elapsed), тест реальных часов укладывается в границы брифа (31 кадр быстрее 1,5 с, Stop быстрее 1 с).
- Один ложный провал по пути: мой первый вариант теста Pump создавал источник с настоящими часами и звал Start — после явного manualClock: true всё зелёное; класс в этом месте ведёт себя как задумано.

# T111b. Игра по записи сенсора: ключи --replay

## Ход работы

17:32 — читаю спеку `specs/player/trial-replay.md` (раздел «Игра») и кусочки `Program.cs`, `PlayerSession.cs`, `MainWindow.cs` из копии `C:\work\dancelab-wt\t110win3`.

17:36 — правки написаны: Program.cs (свойства Options Replay/ReplaySpeed/ReplayLoop/ParseError, разбор в Parse с ошибками в ParseError, выход с кодом 2 в Main до окна, копия в WithSeq), PlayerSession.cs (CreateReplay), MainWindow.cs (ветка CreateReplay в StartAsync, строка отладки в статусной строке с троттлингом 4 Гц, guard сторожа nuitrack против рестарта по концу записи), tests/DanceLab.View.Tests/ReplayOptionsTests.cs (6 тестов). Запускаю сборку.

17:37 — первая сборка: 3 ошибки. Environment.TickCount64 отсутствует (проект на net48, не .NET Core) — троттлинг переведён на DateTime.UtcNow.Ticks; CS8602 был каскадом от CS0117. Пересборка: 0 предупреждений, 0 ошибок.

17:39 — тесты решения: Core.Tests 319 пройдено / 0 упало; Capture.Tests 55 / 0; View.Tests 186 / 0 (в том числе 6 новых ReplayOptionsTests); Voice.Tests 8 пройдено + 1 пропуск Fixtures_RecognizedAsTheirPhrases (ожидаемо без папки data). Все числа совпали с ожиданиями брифа.

## Итог

Сделано (только файлы из брифа, только в копии `C:\work\dancelab-wt\t110win3`):
- `tools/player_trial/Program.cs`: в `Options` добавлены `Replay` (string?), `ReplaySpeed` (double, по умолчанию 1.0), `ReplayLoop` (bool), `ParseError` (string?); `WithSeq` копирует новые поля. В `Options.Parse` блок разбора после `--no-sensor` (около строки 655): `--replay` без значения → ParseError «--replay: не указан путь…»; `--replay-speed` не число, NaN или ≤ 0 → ParseError; `--replay` вместе с `--no-sensor` → ParseError; при ошибке — ранний return. В `Main` сразу после Parse: `Console.Error.WriteLine(opts.ParseError); return 2;` до создания Application/окна.
- `tools/player_trial/PlayerSession.cs`: `using System.IO;` и новый статический метод `PlayerSession.CreateReplay(string path, double speed, bool loop)` — сессия на `ReplayPoseSource(path, speed, loop)` с той же достройкой `MultiUserReconstructor`; `LastError` всегда `() => null`, `Version` — `«replay <имя файла>»`; ключ достройки по заголовку записи: nuitrack-записи → «nuitrack-ai» (Topology.Nuitrack), остальные → «kinect». InvalidOperationException от конструктора источника вылетает из CreateReplay при создании.
- `tools/player_trial/MainWindow.cs`: (1) в `StartAsync` (около бывшей строки 9550) `created = opts.Replay != null ? PlayerSession.CreateReplay(opts.Replay, opts.ReplaySpeed, opts.ReplayLoop) : PlayerSession.Create(key);` — ошибка чтения записи показывается существующим путём ошибки сенсора («Сенсор не запустился: …» через SetStatus, найдено по catch в StartAsync; прямых чтений LastError в MainWindow нет). Автозапуск воспроизведения получает существующий `if (!opts.NoSensor) … StartAsync()` при старте окна. (2) Строка отладки `UpdateReplayDebug()` из `OnTick`: «запись: <имя файла> · <секунда> с из <длительность> · людей в кадре: N» в статусную строку (там же, где SayDebug/SetStatus показывает прочие отладочные сведения), троттлинг 250 мс (~4 Гц) по DateTime.UtcNow.Ticks. Секунда записи считается по кадрам источника (первый кадр записи = минимум DeviceTimeUs, подписка TrackReplayFrame рядом с TrackFloorY), потому что `ReplayPoseSource.ManualTime` на настоящих часах не идёт (обновляется только в Pump, PlayRealTime его не пишет). Длительность — `ReplayPoseSource.DurationSec` через cast `s.Source is ReplayPoseSource`, люди — `s.Latest?.Users.Count ?? 0`. (3) Одна строка в guard `WatchTrialSession`: `opts.Replay != null` — иначе сторож nuitrack-триала по концу записи (SkeletonFps падает ниже 0,5) перезапустил бы сессию и нарушил «игра остаётся на последнем кадре». Вне двух разрешённых мест — минимальное отклонение, обоснование: пункт 4 брифа (конец записи без рестартов и ошибок).
- `tests/DanceLab.View.Tests/ReplayOptionsTests.cs` — новый файл, 6 тестов через `Options.Parse` (InternalsVisibleTo в tools/player_trial/InternalsVisibleTo.cs): три ключа читаются; скорость по умолчанию 1; скорость 0 / −2 / abc / NaN даёт ParseError; `--replay` без пути даёт ParseError; `--replay` + `--no-sensor` даёт ParseError.

Проверка:
- Сборка решения: 0 предупреждений, 0 ошибок.
- Тесты решения: Core.Tests 319 пройдено / 0 упало; Capture.Tests 55 / 0; View.Tests 186 / 0 (153 прежних + 33 от задач этого ворк-три, в том числе 6 новых); Voice.Tests 8 пройдено + 1 пропуск Fixtures_RecognizedAsTheirPhrases (ожидаемо в копии без папки data).

Не подтвердил / проблемы:
- Живой прогон окна по записи не делал по запрету брифа (никаких player_trial.exe и окон): конец записи без loop, поведение --shot/--shot-after в окне и вид строки отладки подтверждает ведущий проекта прогоном в основной папке.
- Незначение `--replay-speed` (ключ без значения в конце строки) трактуется как «не задано» → скорость 1, как у остальных числовых ключей Parse; ошибка даётся только на присутствующее некорректное значение.
- Сторож: правка guard — единственное место вне перечисленных в брифе зон MainWindow; без неё пункт 4 спеки нарушался бы при `--replay` с nuitrack-трекером.

## T111c

### Ход работы

17:44 Начало: бриф прочитан, спецификация и код по якорям.
17:54 Код написан в копии C:\work\dancelab-wt\t110ghost: Program.cs (значение capture у --regress, ParseError без --replay); MainWindow.cs — playDirectly пропускает capture, диспетчер RunCaptureRegression после старта сессии, ReplaySec() вынесена из UpdateReplayDebug, зона capture у TrackReplayFrame (поля, CaptureCursorSample, TrackCaptureGestures, SnapshotCapturePlane, статический класс CaptureRegression с чистыми функциями), метод RunCaptureRegression с протоколом и проверками, хук SnapshotCapturePlane в OnTick. Дальше: тесты, сборка.
18:01 Сборка решения 0 предупреждений / 0 ошибок. Тесты: View.Tests 193/0 (186 прежних + 7 новых CaptureRegressTests: интервалы, пустой буфер, доля 0 на спокойных, шаг 12 пкс — доля 1, скачок 30° — движение, персентиль, ключ --regress capture без --replay); по решению Core 320/0, Capture 55/0, Voice 8 + 1 пропуск (ожидаемо в копии без data). Тест скачка поймал переходные кадры ±0,5 с от перепада — фикс ожиданий теста, не кода. Наполняю итог.

### Итог

Сделано (копия `C:\work\dancelab-wt\t110ghost`, основная папка не трогалась):

- `tools/player_trial/Program.cs` (743-763): значение `capture` допустимо у `--regress`; без `--replay` — `ParseError` «--regress capture работает только вместе с --replay <skeleton.jsonl>» → консоль и код выхода 2 до окна (тот же путь, что ключи T111b). Сенсор для capture не выключается: `NoSensor` остаётся как в ключах, а `--replay` + `--no-sensor` уже даёт ParseError (правка T111b).
- `tools/player_trial/MainWindow.cs`:
  - 3221-3225: `playDirectly` пропускает `capture`, и блок экранов до трека входит при `opts.Regress == "capture"` даже без `--ui game` — иначе игра шла бы напрямую в Play и ритуала с узнаванием в протоколе не было бы. Это два однострочных включения вне «нового метода» (как сторож в T111b): без них пункты 4 брифа недостижимы.
  - 3679-3686: диспетчер `RunCaptureRegression()` после старта сессии (запись уже играет), до полноэкрана/снимка.
  - 3758: хук `SnapshotCapturePlane()` в `OnTick` — снимок `GestureScreenPlane()` и размеров окна на поток окна; фоновый поток кадров WPF не трогает.
  - 9562 `ReplaySec()` — секунда записи `(replayLastUs − replayFirstUs) / 1e6` по последнему кадру, вынесена из `UpdateReplayDebug` (теперь тоже зовёт её). 9554: `TrackReplayFrame` при `--regress capture` зовёт `TrackCaptureGestures()`.
  - 9568-9689 зона capture: поля (отдельный `GestureTracker captureGestures`, `captureEvents`, `captureCursorBuffer`, `captureNodSecs`/`captureShakeSecs`, `captureCursorLastSec`, `captureLastFrameTicks`, снимки `capturePlane`/`captureWidth`/`captureHeight`), `internal readonly struct CaptureCursorSample` (сек, азимут, угол, x, y), `SnapshotCapturePlane()` (9611), `TrackCaptureGestures()` (9627, поток кадров): поза первого человека тем же путём, что у жестов окна — `NearestPoseForGestures()` (два человека в кадре → `Update(t, null)`), время — секунда записи; строки «<сек> nod» и «<сек> shake» на каждый кадр события, «<сек> cursor <x> <y> <азимут> <угол>» раз в 0,5 с записи, пока рука указывает (точка — `GestureMath.ToScreen(new AimRay(Pointing.Shoulder, (Wrist−Shoulder).Normalized()), плоскость, ширина, высота)`, азимут/угол — Atan2 по выданным плечу и запястью, как в трекере); каждый кадр с указывающей рукой с непустым пересечением — в буфер.
  - 9691 `internal static class CaptureRegression` — чистые функции: `CountEvents` (события в интервале, границы входят), `CenteredMeanAzimuthDeg` (среднее углов окна с разворотом вокруг опорного), `MeanSpeedsDegPerSec` (скорость центрированного среднего: среднее половины окна после кадра против половины до, делённое на 0,5 с; пороги 3 и 20 град/с — константы), `ComputeCursorMetrics` (спокойные: доля шагов >10 пкс, p99 шага, p90 размаха направления за 1 с; движение: p90 отставания выданного направления от центрированного среднего ±0,5 с), `Percentile` (линейная интерполяция), `WrapDegrees`.
  - 12683 `RunCaptureRegression()`: демо-профили тем же путём, что у pregame (`data/preview/pre-game/profiles-regress.json` удаляется, `DemoProfiles.Build(withDemo: true, demoCurrent: false)`); сцена демо идёт сама (`scenePath` уже ветвится по `opts.Regress != null`); `saySink = line => Say(line)` — SayDebug («сходство N», «угол N принят…») идёт в протокол. Опрос каждые 100 мс: «<сек> ritual <фаза>», «<сек> match <имя> <сходство>» (Done/TimedOut), «<сек> screen <экран>», «<сек> stage <Play|PreGame>», «<сек> setup <текст результата настройки>» («Принято», «Сцена настроена», «Точность низка (N см)»), «<сек> stoppose начало удержания | сработала»; выемка строк фонового трекера. Конец записи: без loop — 3 секунды без нового кадра и неизменная секунда, с loop — прошла `DurationSec / скорость`; «<сек> end»; плюс страховка-таймаут duration+180 с. Проверки по имени файла: `movements` — кивки 26,3–47,0 ≥ 5, 0–26,2 = 0; покачивания 47,0–81,9 ≥ 8, 0–47,0 = 0; удержания позы 82,30–86,67 / 89,84–93,47 / 96,44–99,97 — строкой в протокол без утверждений; `pointing` — строка «cursor: спокойных=… движений=… шагов=… доляШагов>10пкс=… p99ШагПкс=… p90РазмахГрад=… p90ОтставаниеГрад=…» и 4 утверждения (≤1,0%, ≤8 пкс, ≤1,0 град, ≤2,5 град); другой файл — только «запись прочитана до конца» (последняя секунда ≥ длительность − 0,5). Итог «RESULT: PASS/FAIL» последней строкой, код выхода 0 при любом исходе, окно закрывается. Журнал `data/preview/trial-regress-capture.log` перезаписывается целиком каждый опрос: падение окна протокол не теряет.
- `tests/DanceLab.View.Tests/CaptureRegressTests.cs` — новый файл, 7 тестов (без окна).

Прогон:
- `dotnet build DanceLab.sln -p:NuitrackNet=…`: 0 предупреждений, 0 ошибок (проверено дважды, до и после тестов).
- `dotnet test DanceLab.sln -p:NuitrackNet=…`: Core.Tests 320 пройдено / 0 упало; Capture.Tests 55/0; View.Tests 193/0 (186 прежних + 7 новых); Voice.Tests 8 пройдено + 1 пропуск Fixtures_RecognizedAsTheirPhrases (ожидаемо в копии без папки data).

Не подтвердил / проблемы:
- Живой прогон `--regress capture` на записях владельца «movements» и «pointing» не делал по запрету брифа (никаких окон); числа ожиданий (5 кивков, 8 покачиваний, метрики cursor) подтвердит ведущий проекта прогоном в основной папке.
- Заявление брифа «у живых регрессий (pregame, ui, duo) разбор ставит NoSensor в true» не подтвердил: в этой копии `Options.Parse` нигде не ставит `NoSensor` для регрессий (единственное `NoSensor = true` — `--tour`, строка 768 Program.cs). На задачу не влияет: capture сенсор не выключает, источник поз — запись.
- Консоль и код выхода 2 для `--regress capture` без `--replay` подтверждены на уровне `Options.Parse` (тест CaptureRegress_RequiresReplayKey); сам exe не запускался (запрет окон).
- Кадры в пределах ±0,5 с от резкого перепада направления — переходные: ни спокойные (скорость ≥ 3), ни движение (≤ 20); зафиксировано тестом Jump30Deg_CountsAsMovementNotCalm. На метрику «p90 отставания» не влияет (она только по кадрам движения).
- Образцы курсора без пересечения луча с плоскостью (`ToScreen` → null) и кадры до первого тика окна (снимок плоскости пуст) в протокол и буфер не попадают.
- Чекбокс T111c в спеке не ставил: спеки по запрету не правятся.

## T111c2

### Ход работы

18:16 — Бриф прочитан. Причина найдена: в `RunCaptureRegression` выбор ожиданий идёт по
`Path.GetFileName(opts.Replay)` (файл записи — `skeleton.jsonl`, маркера `movements`/`pointing`
в имени файла нет, он в имени каталога `20261219-175210_kinect_movements`), поэтому на записях
владельца всегда попадали в ветку «файл записи без ожиданий» (строка 12940 копии). Правлю:
выбор в чистую функцию `CaptureRegression.ExpectationsOf` по всему пути, регистронезависимо,
строка «ожидания: … по пути …» в журнал перед проверками.

18:22 — Готово. Правки в `tools/player_trial/MainWindow.cs` и
`tests/DanceLab.View.Tests/CaptureRegressTests.cs` (только эти два файла). Сборка решения:
0 предупреждений, 0 ошибок. Тесты решения: Core 320/0, Capture 55/0, View 198/0
(4 новых теста, все зелёные), Voice 8 пройдено + 1 пропуск (ожидаемо в копии без data).
Живой прогон `--regress capture` на записях владельца не делал — запрет окон из брифа.

### Итог

Причина (файл и строки). `tools/player_trial/MainWindow.cs`, прежние строки 12896-12914
(до правки): ожидания выбирались сравнением `Path.GetFileName(opts.Replay)` с подстроками
`movements`/`pointing`. У записей владельца имя файла всегда `skeleton.jsonl`, а маркер
лежит в имени каталога (`20261219-175210_kinect_movements`, `20261219-173636_kinect_pointing`),
поэтому обе ветки не срабатывали, регрессия шла по ветке «файл записи без ожиданий»
(«RESULT: PASS» без единой проверки кивков, покачиваний и курсора).

Исправлено:
- В `MainWindow.CaptureRegression` добавлены `internal enum Expectations { None, Movements, Pointing }`
  и чистая функция `public static Expectations ExpectationsOf(string? replayPath)`:
  регистронезависимый `IndexOf` по всему пути — `kinect_movements` → Movements,
  `kinect_pointing` → Pointing, иначе None (null/пустая строка — None). Параметр `string?`
  потому, что `opts.Replay` допускает null; сужение типа через `IsNullOrEmpty` в этом
  проекте не работает (net48-референсные сборки без `NotNullWhen`, `TreatWarningsAsErrors`).
- В `RunCaptureRegression` ветки по имени файла заменены на `ExpectationsOf(opts.Replay)`;
  перед проверками в журнал идёт строка «ожидания: <None|movements|pointing> по пути <путь>»;
  для None — прежняя строка «файл записи без ожиданий: проверяется только чтение до конца».
  Построчные PASS/FAIL с числами по каждой проверке уже печатались существующим локальным
  `Assert` («найдено=N», метрики cursor в деталях) — они не работали только потому, что
  ветки не выбирались; теперь заработают без изменений.
- Тесты в `tests/DanceLab.View.Tests/CaptureRegressTests.cs` (+4): путь каталога
  `20261219-175210_kinect_movements` → Movements; `20261219-173636_kinect_pointing` → Pointing;
  другой путь и пустая строка → None; верхний регистр в пути (`KINECT_MOVEMENTS`,
  `Kinect_Pointing`) не мешает.

Прогон (команды из брифа, ключ `-p:NuitrackNet=…` везде):
- `dotnet build C:/work/dancelab-wt/t110ghost/DanceLab.sln -v q -nologo`: 0 предупреждений,
  0 ошибок (успешно после двух промежуточных правок по ошибкам компилятора CS8604/CS8602).
- `dotnet test C:/work/dancelab-wt/t110ghost/DanceLab.sln`: Core.Tests 320 пройдено / 0 упало;
  Capture.Tests 55/0; View.Tests 198/0 (из них CaptureRegressTests 11 = 7 прежних + 4 новых);
  Voice.Tests 8 пройдено + 1 пропуск Fixtures_RecognizedAsTheirPhrases (ожидаемо в копии
  без папки data). Окно не запускалось.

Не подтвердил / проблемы:
- Живой прогон `--regress capture` на записях владельца не делал по запрету брифа (никаких
  окон): что на записях 20261219-175210/173636 теперь печатается «ожидания: movements/pointing»
  и проверки реально срабатывают, подтвердит ведущий проекта прогоном в основной папке.
  Заранее по числам из протоколов брифа: после исправления регрессия на «movements» скорее
  всего даст честный FAIL (6 кивков на 29,13/34,03/37,17/57,27/60,54/79,34 с — в окно
  26,3-47,0 попадают 3 из требуемых 5; покачиваний 0 из 8), т.е. протокол перестанет
  проходить молча — это ожидаемый эффект правки, а не её дефект.
- View.Tests в сумме 198, а не 193+4=197: в копии на текущем коммите есть ещё тесты от
  других задач (мой вклад точно 4, проверено фильтром по классу CaptureRegressTests — 11).

## T111c3

### Ход работы

18:43 — читаю бриф и хвост отчёта; задача: пятое ожидание для записи «movements»
в `--regress capture` — кивков в 47,0–100,0 с ни одного. Код: `tools/player_trial/MainWindow.cs`,
тесты: `tests/DanceLab.View.Tests/CaptureRegressTests.cs`.

18:45 — правки сделаны. `MainWindow.cs`, блок `Movements` в `RunCaptureRegression`
(после проверки «покачиваний в 0–47,0 с нет», до строки «stoppose ожидания записи»):
фильтр `nodSecs` по окну 47,0–100,0 с (границы входят, как в CountEvents) и
`Assert(nodsTailSecs.Count == 0, "кивков в 47,0–100 с ни одного (повороты не кивок)",
"кивков=N" + (окно не пусто ? "; секунды: 57,27; 79,34" : ""))` — PASS даёт ровно формат
из брифа «ASSERT кивков в 47,0–100 с ни одного (повороты не кивок): PASS (кивков=N)»,
FAIL — число и секунды кивков в окне. Обновлён doc-комментарий метода (та же проверка,
одной строкой). Тест `CountEvents_NodsTailInterval` в `CaptureRegressTests.cs`:
секунды 57,27 и 79,34 в окне 47,0–100,0 дают 2; секунды 3,0 и 46,9 дают 0 (окно то же,
что в правке). Подсчёт — уже вынесенная чистая функция `CaptureRegression.CountEvents`.

18:48 — прогон: сборка решения 0 предупреждений / 0 ошибок. Нюанс: `dotnet build
DanceLab.sln` не пересобрал тестовый проект (DLL View.Tests осталась от 20:21 машинного
времени, до моих правок), поэтому первый прогон View.Tests с `--no-build` показал 198 —
это счёт ДО добавления теста, ожидание «198» из брифа. Прогон `dotnet test
tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj` (со сборкой) — 199 пройдено /
0 упало: 198 прежних + 1 мой; фильтр по классу — 12 (было 11), фильтр
NodsTailInterval — 1/1 PASS. Окно не запускалось, живой прогон `--regress capture`
не делался (запрет брифа).

### Итог

- Сделано: пятое ожидание Movements добавлено в `RunCaptureRegression`
  (`tools/player_trial/MainWindow.cs` в копии t110ghost): кивков в 47,0–100,0 с ни
  одного, строка PASS/FAIL ровно по брифу, в FAIL выписываются секунды кивков окна.
  Обновлён doc-комментарий метода. Тест `CountEvents_NodsTailInterval` добавлен.
- Прогон: сборка решения 0 предупреждений / 0 ошибок; View.Tests 199/0
  (до правки 198 — ожидание брифа; +1 новый тест, фильтр 1/1 PASS, класс 12/12).
- Не подтвердил: живой прогон `--regress capture` на записи movements (окна запускать
  нельзя) — новое утверждение на реальной записи не проверялось; по протоколу T110m
  кивки 57,27 и 79,34 с попадают в окно 47,0–100,0, поэтому регрессия на «movements»
  теперь честно даст FAIL (кивков=2; секунды: 57,27; 79,34) — это ожидаемый эффект
  пятого ожидания, подтвердит ведущий прогоном в основной папке.
