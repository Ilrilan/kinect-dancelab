# T111f8sl35: tools/player_trial/Shots/GameShots.cs

Дата: 25.12.2026
Статус: в работе

## Исходный файл: что в нём

tools/player_trial/Shots/GameShots.cs: 416 строк кода, partial MainWindow. Замеры по locfile:

| Группа (по порядку файла) | Методы, строк кода | Члены состояния окна (чтение/запись) | Кто зовёт |
|---|---|---|---|
| Снимок жеста | ApplyGestureShot, 10 | preGame, shell, SetStatus, GestureAimAt, DriveGestures, GesturePointAt, Checks.SetGesturesFrozen | MainWindow.Startup.cs:577 |
| Снимок шага обучения | ApplyTutorialShot, 14 | tutorial.StepMethodsMask, preGame, Checks.SetGesturesFrozen, tutorialFrozen (запись) | MainWindow.Startup.cs:654 |
| Прогон снимка --shot | ShotIfRequested, 12 | opts.ShotPath/ShotAfterSec, RepoRoot, SavePng, Close, ApplyGameStateForShot | MainWindow.Startup.cs:697, 751 |
| Состояние игрового экрана --game-state | ApplyGameStateForShot, 110 | opts.GameState, mediaOk, paused, media, Checks.StagePlay, countdownText, game, attemptFeature, startGateSessionDemo/startGateDemoFrame (запись), track, preGame | только ShotIfRequested |
| Тур ракурсов: обход | RunTourAsync, 170 | timer, uiMode, SetUiMode, media, speedMedia, speedSoundFile, track, TourExitCode (запись), TourTsvColumns, currentCamera, ghost, FindVideo, opts | MainWindow.Startup.cs:742 |
| Тур ракурсов: перемотка момента | SeekTourMomentAsync, 20 | videoPanel, media | только RunTourAsync |
| Тур ракурсов: шаг (момент, множитель) | TourZoomStepAsync, 50 | zoomSlider, follower (запись), camTracks, StepVideoFrame, track, UpdateHud, ghost, ghostPanel, videoOk | только RunTourAsync |

Методы длиннее 80 строк кода: ApplyGameStateForShot (110), RunTourAsync (170). При выносе
разбиты на методы до 80 строк: тела случаев и шагов перенесены слово в слово, меняются
только точки вызова и приставки window. у членов окна.

## План выноса

Доступ к приватным членам окна из нового класса: вложенный internal-класс с полем
MainWindow window (паттерн ClockForward в MainWindow.Card.cs, уRegression-водителей
через window + internal-члены). IGameChecks используется как в исходнике (Checks.StagePlay,
SetMediaOk, SetGesturesFrozen). Поверхность MainWindow не меняется: прежние private-методы
остаются однострочными пересылками (их зовёт Startup).

| Новый файл | Новый тип | Методы | Строк кода (цель) |
|---|---|---|---|
| Shots/PreGameShots.cs | MainWindow.PreGameShots (internal) | ApplyGestureShot, ApplyTutorialShot | ~30 |
| Shots/GameScreenShots.cs | MainWindow.GameScreenShots (internal) | ShotIfRequested, ApplyGameStateForShot + 10 методов-случаев | ~140 |
| Shots/TourRunner.cs | MainWindow.TourRunner (internal) | RunTourAsync, PauseForTour, RefMissing, BuildCameraFiles, BuildCameraVideoName, RunCamerasAsync, RunNoVideoAsync, SaveSheets, FlushLog, Say | ~190 |
| Shots/TourMomentSteps.cs | MainWindow.TourMomentSteps (internal) | SeekTourMomentAsync, TourZoomStepAsync | ~80 |
| Shots/GameShots.cs (остаток) | MainWindow (partial) | пересылки ApplyGestureShot, ApplyTutorialShot, ShotIfRequested, RunTourAsync + ленивые свойства водителей | ~25 |

Чистая логика: BuildCameraVideoName (имя файла видео камеры): 4 факта в
tests/DanceLab.View.Tests/TourStepsTests.cs.

## Сделано

Новые файлы (все в tools/player_trial/Shots/ и tests/DanceLab.View.Tests/):

| Файл | Тип | Строк кода |
|---|---|---|
| Shots/PreGameShots.cs | MainWindow.PreGameShots (internal, вложенный) | 49 |
| Shots/GameScreenShots.cs | MainWindow.GameScreenShots (internal, вложенный) | 163 |
| Shots/TourRunner.cs | MainWindow.TourRunner (internal, вложенный) | 184 |
| Shots/TourSteps.cs | MainWindow.TourSteps (internal, вложенный) | 126 |
| Shots/GameShots.cs (остаток) | MainWindow (partial), пересылки | 17 |

Методы по классам:

- PreGameShots: ApplyGestureShot (10), ApplyTutorialShot (14): слово в слово.
- GameScreenShots: ShotIfRequested (12); ApplyGameStateForShot стала диспетчером
  switch (42) над десятью методами-случаями: PauseForShot, CameraViewPauseForShot,
  TwoViewsForShot, CountdownForShot, FinalForShot, GesturePauseForShot,
  StopPoseForShot, StartGateForShot, PreviewForShot, SettingsMethodsForShot: 
  тела случаев перенесены слово в слово.
- TourRunner: RunTourAsync (диспетчер хода тура, 74), RefMissing (7), PauseForTour (9),
  RunCamerasAsync (46), RunNoVideoAsync (17), FlushLog (6), Say (6): тела слово в слово;
  локальные функции FlushLog/Say стали методами полей log и logPath.
- TourSteps: BuildCameraFiles (30), BuildCameraVideoName (4, чистая), SeekTourMomentAsync (22),
  TourZoomStepAsync (52), SaveSheets (13): тела слово в слово.

Изменения против слово в слово (все из разрешённых правилом «обращения к приватным членам»):
приставка window. у членов окна, квалификатор MainWindow. у статических членов
(TourExitCode, TourTsvColumns, RepoRoot, RepoPath, WaitFor, FindButtonByText, YawRad),
`window.track!` там, где проверка не-null осталась в другом методе, параметры
(Action&lt;string&gt; say, CultureInfo inv) у BuildCameraFiles и SaveSheets вместо
локальных функций и переменных RunTourAsync, вызовы шагов через steps.
Тело выражения `videoName.Remove(camMatch.Index, camMatch.Length).Insert(camMatch.Index, cam)`
выделено в чистую функцию BuildCameraVideoName (имя файла: пример чистой логики из брифа).
Имя класса шагов тура: TourSteps (по обязанности, TourMomentSteps было слишком узко после
переноса списка камер и листов). dead_fwd2 по всем файлам tools/player_trial: unused
forwarders 0, снятых строк пересылок нет; пересылка ApplyGameStateForShot не создавалась
(её единственный зов был внутри исходного файла).

Тесты: tests/DanceLab.View.Tests/TourStepsTests.cs, 4 факта (замена кода камеры в имени
AIST-файла, в начале имени, только первое вхождение, путь и расширение не меняются).
DanceLab.View.Tests: 2123 прошло, 0 упало, 0 пропущено; до правки 2119 (в копию добавлен
ровно один файл с 4 фактами, прежние тесты не менялись).

Проверка copy_check.sh sl35-gameshots sl35 (сборка решения и все тесты):

- build exit 0 (без ошибок и предупреждений)
- `Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077 - DanceLab.Core.Tests`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests`
- `Passed!  - Failed:     0, Passed:  2123, Skipped:     0, Total:  2123 - DanceLab.View.Tests`
- test exit 0

Поверхность MainWindow не изменилась: прежние имена и сигнатуры (ApplyGestureShot,
ApplyTutorialShot, ShotIfRequested, RunTourAsync) остались однострочными пересылками
в GameShots.cs, их зовёт MainWindow.Startup.cs. Файлы-соседи Shots/ не тронуты,
чужие файлы не редактировались.

## Неверно или неточно

- ApplyGameStateForShot (110) и RunTourAsync (170) длиннее лимита метода в 80 строк кода:
  перенесены не целиком, а разбиты на методы (диспетчер + случаи, шаги хода тура). Тела
  перенесены слово в слово, менялись только точки вызова; поведение не меняется.
- Новый класс объявлен вложенным internal внутри partial MainWindow (обёртка partial в
  шапке каждого файла): доступ к приватным членам окна (countdownText, follower, camTracks,
  track, timer, TourTsvColumns, tutorialFrozen, startGate*) без правки чужих файлов
  возможен только из вложенного класса. Паттерн как у ClockForward в MainWindow.Card.cs.
  Если ведущий хочет отдельные (не вложенные) классы, нужны internal-члены окна: правки
  файлов MainWindow.*.cs вне брифа.
- Сравнение числа фактов с основной папкой некорректно: main ушёл вперёд после точки
  ветвления копии (2047 фактов в main против 2043 в копии). Рост копии считаю по
  построению: +1 файл, +4 факта.

## Пропущено

Нет: вынос, тесты, замеры, dead_fwd2 и copy_check выполнены полностью. Остаток
GameShots.cs (17 строк кода) короче 200, вопросов «необходимо ли?» не осталось.

## Итог ведущего (первый контур)

Перенос сверен сравнением строк после снятия обращений через окно и статические помощники: из 416 строк старого файла не найдено 49, все объяснены: директивы подключений и объявление класса (уехали с частями), объявления методов (получили модификаторы доступности во вложенных классах), переменные метода тура, ставшие полями класса `TourRunner` (`log`, `failures`, `logPath`), вызовы локальных функций, ставшие вызовами через `steps.` (`SeekTourMomentAsync`, `TourZoomStepAsync`), допуск `!` у эталона, а также несколько строк в разрезанных методах подготовки состояний снимка (`break` в конце ветки, `media.Pause()` и условие играющего носителя перешли в отдельные методы): это единственное место, где перенос не слово в слово, его построчную сверку получает второй контур. Поверхность окна в снимках прежняя: 17 строк кода остатка это пересылки с прежними именами. Пустых пересылок нет. Числа тестов в копии (база 109d0a0d): View 2123 (рост на 4 факта построителя имени видео), Core 1075 (2 пропуска), Capture 93, Voice 22 (1 пропуск), отказов 0. Файлы: `PreGameShots` 49, `GameScreenShots` 163, `TourRunner` 184, `TourSteps` 126.

Расход: один исполнитель, 47 вызовов, около 2,31 миллиона токенов, 40 минут.
