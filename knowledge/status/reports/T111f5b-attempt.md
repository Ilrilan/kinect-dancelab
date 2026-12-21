# T111f5b-Attempt. Вынос фичи

## Ход работы

- 04:44 — старт. Прочитан бриф. Спека прочитана (раздел «Фичи», «Шаблон выноса фичи», принципы 1, 2, 4, 5, 7, 11).
- 04:52 — инвентаризация области: MainWindow.Play.cs (29 методов, 1151 строка) и MainWindow.PlayGate.cs (10 методов, 319 строк); прозвонены внешние вызовы каждого метода (другие области окна, Regression/, Shots/ — проверки являются partial-классом MainWindow).
- 04:55 — классификация полей по фактам использования (grep по всем файлам): 7 полей только своей области плюс 4 константы области переезжают; ghostLen — структурный тип с мутацией в фиче и пересылкой в окне; остальные поля области имеют потребителей вне области и остаются в окне. Образец — TutorialFeature/MediaFeature: тела переносятся слово в слово, члены окна зовутся через private-пересылки внутри фичи (имена сохранены).
- 04:57 — генерирующий скрипт .pm/extract_attempt.mjs (Node): вырезка методов, трансформация private→internal и preGame.MenuHintText→host.MenuHintText, проверка сохранности строк, генерация AttemptFeature.cs, MainWindow.Play.cs, MainWindow.PlayGate.cs.
- 05:00 — первая генерация прошла (39 методов, 1218 непустых строк, расхождений 0); сборка поймала пропущенные члены (media2Ok, restartClockStartUtc, restartClockFixes, запись floorYm, struct GhostLengths, System.Linq) и дубли полей — скрипт доработан, файлы перегенерированы из подлинных оригиналов; оригиналы восстанавливались чтением git-объекта (read-only) в .pm/orig3.
- 05:10 — правки MainWindow.cs: удалены строки полей/констант одной области, ghostLen заменён пересылкой, private→internal у трёх вложенных классов (UserBody, PlayerRun, StopwatchLike). GameChrome.Attempt.cs — частица вида.
- 05:15 — сборка решения 0 ошибок / 0 предупреждений.
- 05:25 — AttemptFeatureTests.cs (8 фактов, записывающие заглушки). Первый прогон: 3 факта упали (ошибки самого теста: канонический кадр 24 числа/8 костей, вызов окна в host.Calls, инверсное ожидание кнопки) — исправлены.
- 05:35 — финальные прогоны (см. «Итог»). Флейк GhostCanvasRootTests исследован: изолированно 5/5 зелёный, использует только нетронутые классы.
- 05:40 — контрольная проверка сохранности строк против подлинных оригиналов fc4d3d-коммита (fcf4d3d): 39 методов, 1218 непустых строк, расхождений 0.

## Итог

### Перенесено

- 39 методов области «ход танца» (29 из MainWindow.Play.cs + 10 из MainWindow.PlayGate.cs) переехали в класс `AttemptFeature` (Features/AttemptFeature.cs, 1812 строк) слово в слово: 1218 непустых строк методов — каждая есть в новом файле ровно столько же раз (скриптная проверка, расхождений 0; два «лишних» `        {`/`        }` — каретка конструктора фичи и инициализатор StartGateLimbs, перенесённые вместе с полями, не тела методов).
- Допускаемые отличия: 39 подписей `private` → `internal`; одна строка тела — `preGame.MenuHintText` → `host.MenuHintText` (SetPauseMenu, S148/T110y1b); обращения к членам окна сохранены именами через private-пересылки в фиче (образец TutorialFeature), к виду — через поле `game` (IAttemptView).
- MainWindow.Play.cs: 182 строки (было 1151) — свойство `private AttemptFeature attemptFeature => _attemptFeature ??= new AttemptFeature(this, game, journal, media, …)` + закрытое поле `_attemptFeature`, 24 пересылки в одну строку, явные реализации IAttemptHost. Конструктор окна не правился. Имя `attemptFeature` было свободно.
- MainWindow.PlayGate.cs: 53 строки (было 319) — 6 пересылок. Класс окна: `internal sealed partial class MainWindow : Window, IAttemptHost`.
- MainWindow.cs (только строки полей одной области): удалены 7 строк полей (finalDurationSec, lastUserSeen, livePose01, livePoseValid, stopPoseWallSec, stopPoseLastTickUtc, startGateReadySince) и 4 константы области (PoseLineFontSize, CalibrationSeconds, StartGateLimbs, StartGateNoPersonHint) вместе с собственными комментариями; `ghostLen` заменён свойством-пересылкой в одну строку.

### Поверхности (обе объявлены в файле фичи)

- `IAttemptView` — 21 член, реализует GameChrome (пустая частица `GameChrome.Attempt.cs`: `internal sealed partial class GameChrome : IAttemptView { }`; все члены вида уже публичные, GameChrome.cs не тронут): SetPauseMenuHint, SetPauseMenu, SetPauseCameraScreens, OpenPauseCamera, ClosePauseCameraScreens, PauseCameraOpen, PauseViewsOpen, SetTime, SetScore, SetPlaying, SetPaused, SetSpeed, SetZoom, ShowCountdown, ShowPrepare, ShowFinal, ShowFinalDuo, SetStopPoseHold, SetStartGateHint, ShowStartGate, SetStartGateProgress. Число вызовов вида в перенесённом коде — 66.
- `IAttemptHost` — 18 методов (DuoAttemptOn ×5, UpdateLiveDuo ×1, CollectFloorSample ×1, FloorHudLine ×1, CoverageOk ×2, PoseScore01 ×1, ProfileLegM ×1, CardViewCameras ×2, CameraNumber ×4, RestartDiag ×4, Pos ×2, ClockSeconds ×4, EndPreview ×2, AppendAttemptsForAll ×2, AttemptPlayersText ×1, BackToLibrary ×1, SetStatus ×1, StartDuoAttempt ×1) и 57 свойств (общее состояние: Opts, UiMode, Stage, Session, Tuning, Track; флаги хода танца get/set: Paused, PreviewMode, ResumeCountdown, StopPoseRollback, StartGate, CountdownRemaining, FinalShown, MusicEnded, PauseMenuOpen; носители/звук/диагностика: MediaOk, Media2Ok, VideoOk, SpeedFactor, MediaGeneration get/set, CurrentMusicFile, SpeedSoundFile, SpeedSoundOpened get/set, SpeedSoundStep, SpeedSoundAppliedUtc set, SpeedSoundPendingSource set, RestartClockGuardUtc get/set, RestartClockStartUtc get/set, RestartClockFixes get/set, RestartDiagClock, RestartDiagRun get/set, RestartDiagLines, MusicTailClock, FallbackClock, CountdownTimer, ZoomSlider, VideoPanel, VideoZoom, VideoPan, CurrentCamera, ViewCount, SecondViewCamera; пол и калибровка: FloorYm get/set, FloorYSync, RawFloorY get/set, FloorAnkleHeights, AnkleReady get/set, AnkleFloorYm get/set, LastFloorSampleUs get/set, FloorSource get/set; TrialParams, StopPoseDemoFrame get/set, StopPoseStartClock get/set, StopPoseIntervals get/set, StartGateDemoFrame get/set, StartGateSessionDemo get/set, MenuHintText). Реализация — явными реализациями интерфейса в MainWindow.Play.cs; видимость чужих членов не менялась.
- Устройства и ядро переданы конструктором (29 параметров, конструктор только запоминает): journal (SessionJournal?), media, media2, speedMedia, ghost, follower, playerPicker, soloBody (MainWindow.UserBody), duoPlayers (MainWindow.PlayerRun[]), stopPoseTrackers, stopPoseParams, countdownText, countdownBox, countdownTimer, playButton, hud, finalCard, finalTitle, finalTotal, finalStats, finalSoloStack, finalDuoGrid, finalDuoNames, finalDuoTitles, finalDuoBigs, finalDuoStats, finalDuoDuration. Личное состояние одиночной игры (lastScore, lastScoredT, scorer, coverageSum/Count, userHeading, calibrated, calibStart, lastCalibUs, userBones, userLegM, calArm*/calLeg*) фича ведёт через переданный soloBody теми же именами — строки окна не тронуты.

### Пересылки (30, по одной строке; вызывающий код чужих файлов не менялся)

- MainWindow.Play.cs (24): StepVideoFrame, UpdateVideoFrame, UpdateLive, StepUserBody, ResetUserDisplay, ResetBodyCalibration, UpdateHud, UpdateGameChrome, OpenPauseCameraScreens, RefreshPauseCameraScreens, ClosePauseCameraScreens, PlayOrResume, SetPauseMenu, ResumeFromPause, TogglePlay, UpdatePlayButton, FinishPlayback, StartAttempt, CountdownTick, ShowFinalOverlay, FinalRetry, FinalToTracks, HideFinalOverlay, RestartFromZero.
- MainWindow.PlayGate.cs (6): UpdateStopPoseTick, ResetStopPoseTrackers, RecomputeStopPoseIntervals, StartGateWanted, ResetStartGateHold, UpdateStartGateTick.
- Без пересылок (зовутся только внутри области): CollectCalibration, Median, LegHudLine, ShowFinalOverlayDuo, RestartAttemptCountdown, FireStopPose, InReferenceStopPose, StartGateMismatchedLimbs, StartGatePlayerReady.

### Таблица «поле — области-пользователи — решение»

| Поле/константа | Пользователи вне файлов области | Решение |
|---|---|---|
| finalDurationSec, lastUserSeen, livePose01, livePoseValid | нет | переехали в фичу, строки удалены |
| stopPoseWallSec, stopPoseLastTickUtc, startGateReadySince | нет | переехали в фичу, строки удалены |
| PoseLineFontSize, CalibrationSeconds, StartGateLimbs, StartGateNoPersonHint | нет | константы переехали в фичу, строки удалены |
| ghostLen (struct) | Duo, Card/RecordCardFeature (чтение целым значением) | переехал в фичу (internal-поле: мутация в CollectCalibration), в окне свойство-пересылка |
| paused, previewMode, resumeCountdown, stopPoseRollback, startGate, countdownRemaining, finalShown, musicEnded, pauseMenuOpen | Input, Media, Card, Journal, Startup, Duo, RecordCardFeature, Regression/Shots | остались в окне, доступ через IAttemptHost get/set (флаги хода танца — общее по букве задачи) |
| mediaOk, videoOk, media2Ok, mediaGeneration, currentMusicFile, speedSoundFile, speedSoundOpened, speedSoundStep, speedSoundAppliedUtc, speedSoundPendingSource, speedFactor | Media, Card, Views, Startup, RecordCardFeature, Regression/Shots | остались в окне, через IAttemptHost |
| restartClockGuardUtc, restartClockStartUtc, restartClockFixes, restartDiagClock, restartDiagRun, restartDiagLines | Startup, Card, Views, RecordCardFeature, MusicRegression | остались в окне, через IAttemptHost |
| stopPoseDemoFrame, stopPoseStartClock, stopPoseIntervals, startGateDemoFrame, startGateSessionDemo | Startup, Regression/Shots (частичный класс окна) | остались в окне, через IAttemptHost get/set |
| floorYm, floorYSync, rawFloorY, floorAnkleHeights, ankleReady, ankleFloorYm, lastFloorSampleUs, floorSource | Scene3d, Capture, Ritual, TutorialFeature | остались в окне, через IAttemptHost |
| countdownRemaining, countdownText, countdownTimer, countdownBox | Media, Card, Capture, Input, MediaFeature, RecordCardFeature, Shots | остались в окне; таймер и контролы переданы конструктором |
| playButton, hud, finalCard, finalTitle, finalTotal, finalStats, finalSoloStack, finalDuoGrid, finalDuoNames/Titles/Bigs/Stats, finalDuoDuration | конструктор окна (раскладка), DuoRegression | остались в окне, переданы конструктором фичи |
| zoomSlider, videoPanel, videoZoom, videoPan, follower, currentCamera, viewCount, secondViewCamera | Input, Views, Card, Media, RecordCardFeature, Shots | остались в окне; follower/ghost — конструктором, остальные через IAttemptHost |
| opts, uiMode, stage, session, track, tuning, trialParams, journal | повсюду (общее состояние) | journal — конструктором, остальные через IAttemptHost |
| soloBody, duoPlayers, stopPoseTrackers, stopPoseParams, playerPicker, media, media2, speedMedia, ghost | Duo, Journal, Card, RecordCardFeature, Capture, Regression | остались в окне, переданы конструктором фичи |
| lastScore, lastScoredT, scorer, coverageSum/Count, userHeading, calibrated, calibStart, lastCalibUs, userBones, userLegM, calArm*/calLeg* | Journal, Card, Duo, RecordCardFeature | строки окна не тронуты (свойства над soloBody); фича ведёт те же имена через переданный soloBody |

### Тесты

- tests/DanceLab.View.Tests/AttemptFeatureTests.cs (новый, 8 фактов, записывающие заглушки StubAttemptView/StubAttemptHost, StaRunner, окно не создаётся): SetPauseMenu открыт/закрыт; ClosePauseCameraScreens; StartGateWanted (суррогат сессии/кадра); RecomputeStopPoseIntervals без записи + InReferenceStopPose границы; StartGatePlayerReady без кадра (подсказка «Войдите в кадр целиком»); CountdownTick конца отсчёта «Приготовиться»; CountdownTick рестарта попытки (финал спрятан, счёт и отметка сброшены, история прерванной попытки, кнопка и игровой слой); ResetStopPoseTrackers.
- Методы с медиа, устройствами и таймерами, без окна не проверяются (перечислены в шапке теста): StepVideoFrame, UpdateVideoFrame, UpdateLive, StepUserBody, CollectCalibration, Median, ResetBodyCalibration, UpdateHud, LegHudLine, UpdateGameChrome, OpenPauseCameraScreens, RefreshPauseCameraScreens, PlayOrResume, ResumeFromPause, TogglePlay, FinishPlayback, RestartAttemptCountdown, StartAttempt, ShowFinalOverlay, ShowFinalOverlayDuo, FinalRetry, FinalToTracks, HideFinalOverlay, RestartFromZero (конец пути покрыт через CountdownTick), UpdateStopPoseTick, FireStopPose, UpdateLiveDuo-ветка.

### Прогнано (копия, решения целиком одним вызовом)

- `dotnet build DanceLab.sln -p:NuitrackNet=…`: 0 ошибок, 0 предупреждений.
- `dotnet test DanceLab.sln -p:NuitrackNet=… --no-build` (последний прогон): DanceLab.Core.Tests 491 пройдено + 2 пропущено (владельческие фикстуры), DanceLab.Capture.Tests 55/55, DanceLab.View.Tests 415/415 (включая 8 новых фактов). Итого 961 пройдено, 0 не пройдено, 2 пропущено.

### Имущество входа области в MainWindow.Input.cs (не тронуто)

- Мост `LegacyShake` (строки 582-600 реестра): «нет» на паузе ведёт в мою область — зовёт game.ClosePauseViewsToCamera / ClosePauseCameraScreens() / ResumeFromPause() (теперь пересылки в AttemptFeature), читает game.PauseViewsOpen/PauseCameraOpen. Тело моста не менялось.
- Прочие мосты и строки реестра — других областей: LegacyHeadYes/LegacyHeadNo (AnswerHead), LegacyTutorialShake (Tutorial), LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor, HeaderBack, CancelRow-строки «назад»/«нет» экранов до игры. Прямых регистраций действий именно хода танца (пауза/пуск/отсчёт) в реестре нет: они идут от клавиш, кнопок и тика окна, не из таблицы.

### Отклонения от буквы брифа (сознательные, для отчёта)

1. MainWindow.cs: три вложенных класса `private` → `internal` (UserBody, PlayerRun, StopwatchLike) — это не строки полей. Причина: подписи переносятся слово в слово — `StepUserBody(UserBody body, …)` требует тип в фиче, а `musicTailClock`/`fallbackClock` (StopwatchLike) и `duoPlayers` (PlayerRun[]) зовутся телами; обёрточные интерфейсы сломали бы «слово в слово». В фиче типы подключены using-алиасами — тела и подписи не менялись. Игроки пары и часы уже отдавалисьRecordCardFeature аналогично (IRecordCardDuoRun, IRecordCardClock).
2. `ghostLen` — структурный тип с мутацией полей в CollectCalibration (ghostLen.UpperArm = …): свойство-пересылка возвращала бы копию; поле переехало в фичу, в окне осталась пересылка-свойство (буква шаблона п. 2 «на его месте свойство-пересылка в одну строку»).
3. Отчётный файл .pm/orig в ходе работы был перезаписан самим генератором (writeFileSync по тому же пути) — переподготовлен чтением git-объектов (read-only): .pm/orig3 содержит подлинные файлы области коммита fcf4d3d; контрольная проверка строк выполнена против них.

### Не подтвердил / проблемы

- Flaky-тест GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement: в двух полных прогонах из четырёх падал (разница рамки 7,1 px при допуске 2,0), в одном полном прогоне и 5/5 изолированных прогонов зелёный. Использует только GhostCanvas/RitualLeader/CanonicalFrame — классы, которых задача не трогала; в финальном прогоне зелёный. Связь с переносом не подтвердил; поведение под параллельной нагрузкой — вне задачи.
- Прогон с окном (регрессии, снимки) не выполнялся — запрещён брифом; поведение подтверждается сборкой 0/0, зелёными тестами решения и дословным переносом.
