# exp-rule10-restart — разведка по правилу 10 (состояние рестарта -> AttemptRestart)

Копия: C:\work\dancelab-wtxp10ab
HEAD: c01ef66bed774e1c8e0b774a736d84c9ca45404c


## 1. Хранение: поля окна и прямые обращения в MainWindow*.cs

Объявления (tools/player_trial/MainWindow.cs):
| Поле | файл:строка | Инициализатор |
|---|---|---|
| restartDiagClock | MainWindow.cs:265 | `= new System.Diagnostics.Stopwatch()` (readonly) |
| restartDiagLines | MainWindow.cs:266 | `= new()` (readonly List<string>) |
| restartDiagRun | MainWindow.cs:267 | нет (int) |
| restartClockGuardUtc | MainWindow.cs:268 | нет |
| restartClockStartUtc | MainWindow.cs:269 | `= DateTime.MinValue` |
| restartClockFixes | MainWindow.cs:270 | нет (int) |
| stopPoseStartClock | MainWindow.cs:976 | нет (double) |

Прямые обращения в MainWindow*.cs:
| файл:строка | что | где |
|---|---|---|
| MainWindow.cs:1848-1849 | чтение restartDiagClock | свойство RestartDiagActive (1848) |
| MainWindow.Startup.cs:900-901 | чтение restartDiagRun, restartDiagClock; запись restartDiagLines.Add | метод RestartDiag(string,string) (893) |
| MainWindow.Startup.cs:960 | чтение restartClockGuardUtc | метод GuardRestartClock() (953) |
| MainWindow.Startup.cs:967,972 | чтение/запись restartClockStartUtc | GuardRestartClock() |
| MainWindow.Startup.cs:978,986 | чтение restartClockStartUtc | GuardRestartClock() |
| MainWindow.Startup.cs:983 | запись restartClockFixes++ | GuardRestartClock() |
| MainWindow.Card.cs:87 | пересылка get/set restartClockGuardUtc | явная реализация IRecordCardHost.RestartClockGuardUtc |
| MainWindow.Views.cs:85 | пересылка get/set restartClockGuardUtc | явная реализация IViewsHost.RestartClockGuardUtc |
| MainWindow.Play.cs:246-251 | пересылка get/set (RestartDiagClock — get) | явные реализации IAttemptHost.RestartClock* / RestartDiag* |
| MainWindow.Play.cs:257 | пересылка get/set stopPoseStartClock | явная реализация IAttemptHost.StopPoseStartClock |
Других прямых обращений к этим полям в MainWindow*.cs нет (grep по всем частям).

## 2. Контракты

| контракт (файл, строка объявления) | член: строка | доступ | явная реализация в окне | пересылка во фиче |
|---|---|---|---|---|
| IAttemptHost (Attempt/IAttemptHost.cs:15) | RestartClockGuardUtc 48, RestartClockStartUtc 49, RestartClockFixes 50 | get+set | MainWindow.Play.cs:246-248 | AttemptFeature.cs:86-88 |
| IAttemptHost | RestartDiagClock 51 | get | MainWindow.Play.cs:249 | AttemptFeature.cs:89 |
| IAttemptHost | RestartDiagRun 52, RestartDiagLines 53 | get+set / get | MainWindow.Play.cs:250-251 | AttemptFeature.cs:90-91 |
| IAttemptHost | StopPoseStartClock 64 | get+set | MainWindow.Play.cs:257 | AttemptFeature.cs:100 |
| IRestartOwner (Attempt/IRestartOwner.cs:15) | RestartClockGuardUtc 31, RestartClockStartUtc 32, RestartClockFixes 33 | только set | — (окно не реализует) | AttemptFeature.cs:1099-1101 (→ host.*) |
| IRestartOwner | RestartDiagClock 34 | get | — | AttemptFeature.cs:1116 |
| IRestartOwner | RestartDiagRun 35, RestartDiagLines 36 | get+set / get | — | AttemptFeature.cs:1117-1118 |
| IPlaybackOwner (Attempt/IPlaybackOwner.cs:10) | StopPoseStartClock 24 | get | — | AttemptFeature.cs:1068 |
| IPlaybackOwner | RestartClockGuardUtc 26 | set | — | AttemptFeature.cs:1069 |
| IRecordCardHost (Features/RecordCardFeature.cs:77) | RestartClockGuardUtc 125 | get+set | MainWindow.Card.cs:87 | RecordCardFeature.cs:263 |
| IViewsHost (Features/ViewsFeature.cs:51) | RestartClockGuardUtc 78 | get+set | MainWindow.Views.cs:85 | ViewsFeature.cs:214 |
| IGameChecks (Regression/GameChecks.cs:16) | членов с этими именами нет | — | — | — («не подтвердил» наличие) |

## 3. Читатели/писатели через контракты вне окна

| файл:строка | метод | член | чтение/запись |
|---|---|---|---|
| Attempt/RestartMedia.cs:39 | FromZero (17) | owner.RestartClockGuardUtc | запись MinValue |
| Attempt/RestartMedia.cs:72-74 | FromZero | owner.RestartClockGuardUtc / RestartClockStartUtc / RestartClockFixes | запись (UtcNow / MinValue / 0) |
| Attempt/AttemptRestart.cs:168 | RestartFromZeroCore (155) | owner.RestartDiagClock | чтение + Restart() |
| Attempt/AttemptRestart.cs:169,171 | RestartFromZeroCore | owner.RestartDiagRun; owner.RestartDiagLines.Add | запись; чтение Run в 171 |
| Attempt/AttemptPlayback.cs:111 | ResumeFromPause (93) | owner.StopPoseStartClock | чтение |
| Attempt/AttemptPlayback.cs:124 | ResumeFromPause | owner.RestartClockGuardUtc | запись MinValue |
| Features/AttemptFeature.cs:859 | FireStopPose (850) | stopPoseStartClock (пересылка → host.StopPoseStartClock) | запись |
| Features/AttemptFeature.cs:863 | FireStopPose | stopPoseStartClock | чтение (строка диагностики) |
| Features/RecordCardFeature.cs:675 | OnSpeedChanged (642) | restartClockGuardUtc → host.RestartClockGuardUtc | запись MinValue |
| Features/ViewsFeature.cs:613 | SwitchAngle (546) | restartClockGuardUtc → host.RestartClockGuardUtc | запись MinValue |

Login/, PreGameChrome*.cs, SceneSetup/, Input/ — 0 обращений (grep -i restartClock|restartDiag|stopPoseStart пусто). Остальные корневые файлы tools/player_trial (кроме MainWindow*, Attempt/, Features/, Regression/) — 0 обращений (два grep: строчные и прописные имена по всем tools/player_trial дают только перечисленные выше файлы).

## 4. Regression/ и Shots/

MusicRegression.cs:35, DuoRegression.cs:35, UiRegression.cs:35 — `internal sealed partial class MainWindow`: доступ прямой к полям окна, не через IGameChecks/Checks. (в GameChecks.cs таких членов нет).

| файл:строка | член | чтение/запись |
|---|---|---|
| MusicRegression.cs:273 | restartDiagLines | чтение (foreach) |
| MusicRegression.cs:278 | restartDiagLines | запись (Clear) |
| MusicRegression.cs:291,363,380,386,430 | restartClockFixes | чтение |
| MusicRegression.cs:292,359,381 | restartDiagClock | чтение |
| MusicRegression.cs:366 | restartClockStartUtc | чтение |
| DuoRegression.cs:1105,1107 | stopPoseStartClock | чтение |
| UiRegression.cs:408,427,429,468,470,472,476,479,503,504,524,525,682 | stopPoseStartClock | только чтение |
| Shots/ | — | 0 обращений |

## 5. Владельцы по спеке

PlayState — Attempt/PlayState.cs:15 (`internal sealed class`), комментарий 11-14: 8 флагов хода + 4 поля показа.
| член | строка | категория (по комментарию класса) |
|---|---|---|
| Paused 17, PreviewMode 18, ResumeCountdown 19, StopPoseRollback 20, StartGate 21, CountdownRemaining(int) 22, FinalShown 23, PauseMenuOpen 24 | 17-24 | флаги хода |
| FinalDurationSec 25, LastUserSeen(DateTime?) 26, LivePose01 27, LivePoseValid 28 | 25-28 | поля показа |

Создание/хранение: создаёт AttemptFeature (AttemptFeature.cs:133 `private readonly PlayState state = new PlayState();`); хранится у фичи; передаётся в конструкторы AttemptPlayback (AttemptFeature.cs:210 → поле AttemptPlayback.cs:22) и AttemptRestart (AttemptFeature.cs:211 → поле AttemptRestart.cs:24).
Читатели/писатели членов:
- AttemptFeature.cs:66-76 — закрытые get/set пересылки (paused, previewMode, resumeCountdown, stopPoseRollback, startGate, countdownRemaining, finalShown, pauseMenuOpen); AttemptFeature.cs:134-137 — finalDurationSec, lastUserSeen, livePose01, livePoseValid.
- AttemptPlayback.cs — прямые state.*: 28 обращений (49, 75, 95, 99, 104, 110, 131-133, 135, 153, 158, 163, 165, 172, 175, 190, 210, 212, 240-242, 256, 263, 283-285).
- AttemptRestart.cs — прямые state.*: 58, 60, 79, 81, 84, 115-119, 127-129, 147, 182-183, 188, 191, 195, 223, 245.
- Тесты: tests/DanceLab.View.Tests/PlayStateTests.cs:13.

AttemptRestart — Attempt/AttemptRestart.cs:21; файл 257 строк (≈180 непустых некомментарных). Поля 23-28: game(IAttemptView), state(PlayState), media, media2, speedMedia, countdownTimer, journal, owner(IRestartOwner). Конструктор 31-42, 8 параметров, «только запоминает переданное» (30). Методы: RestartAttemptCountdown 47; RestartAttemptCountdownCore 55 (owner.CountdownIndex 57; state.CountdownRemaining 58); StartAttempt 71 (state.StopPoseRollback 78, state.ResumeCountdown 79, state.Paused 81/84); CountdownTick 113 (state.C
## 6. Тесты (tests/DanceLab.View.Tests/)

| файл:строка | заглушка | интерфейс | шесть членов |
|---|---|---|---|
| StubAttemptHost.cs:18 | StubAttemptHost | IAttemptHost | поля 38-43, 58 (GuardUtc/StartUtc = DateTime.MinValue, Fixes/Run = 0, Lines = List, DiagClock = Stopwatch.StartNew(), StopPoseStartClockValue); реализации 108-113, 119 get/set через *Value |
| RestartOwnerStub.cs:15 | RecordingRestartOwner | IRestartOwner | Guard/Start/Fixes set-only пусто (25-26); RestartDiagClock новый Stopwatch (27); RestartDiagRun get/set (28); RestartDiagLines List (29) |
| AttemptPlaybackTests.cs:150 | RecordingOwner (инлайн) | IPlaybackOwner | StopPoseStartClock автосвойство get/set (157); RestartClockGuardUtc set {} (158) |
| RestartMediaTests.cs:153 | RecordingOwner (инлайн) | IRestartOwner | Guard set -> RestartClockWritten=true + RestartClockGuardUtcValue (165); Start set -> флаг (166); Fixes set -> флаг (167); RestartDiagClock (177), RestartDiagRun (178), RestartDiagLines (179) |
| ViewsFeatureTests.cs:85 | FakeHost (инлайн) | IViewsHost | RestartClockGuardUtc автосвойство get/set (113); RestartDiag метод (89) |
| RecordCardFeatureTests.cs:260 | (инлайн) | IRecordCardHost | явная реализация get/set -> RestartClockGuardUtcValue (поле 213) |
| MediaFeatureTests.cs:35 | StubMediaHost | IMediaHost | RestartDiag метод (95) |
| AttemptEventTests.cs:118 | комментарий (RestartDiag не звался); AttemptFeatureTests.cs:446 — комментарий | | |

Упоминания имён: StubAttemptHost.cs — Guard 2, Start 2, Fixes 2, DiagClock 2, Run 2, Lines 2, StopPoseStartClock 2 (строки 38-43, 58, 108-113, 119); RestartOwnerStub.cs — Guard/Start/Fixes по 1 (25-26), DiagClock 2 (14, 27), Run 1 (28), Lines 1 (29); RestartMediaTests.cs — Guard 2 (144, 165), Start 1 (166), Fixes 1 (167), DiagClock 1 (177), Run 1 (178), Lines 1 (179), флаг RestartClockWritten на 48, 65, 80, 105, 128, 157; AttemptPlaybackTests.cs — StopPoseStartClock 1 (157), Guard 1 (158); ViewsFeatureTests.cs — Guard 1 (113); RecordCardFeatureTests.cs — Guard 2 (213, 260); AttemptRestartTests.cs — Lines 2 (173-174), Run 1 (175).

AttemptRestartTests.cs:166-176 — факт 11 RestartFromZeroCore_Regress_WritesDiagLine: owner.Regress="x", restart.RestartFromZeroCore(), читает owner.RestartDiagLines (одна строка, начинается «диаг R#») и owner.RestartDiagRun=1. PlayStateTests.cs:13 — тесты PlayState, шести членов не касается.

## 7. Шаблон 7dda025 (T111f8aa, состояние пола -> SceneFeature)

Добавлено во фичу (HEAD):
- хранилище: SceneFeature.cs:97-104 (lastFloorSampleUs 97, floorAnkleHeights 98, ankleReady 99, ankleFloorYm 100, floorYSync 101, rawFloorY 102, floorSource 103, floorYm 104);
- операции: ClearRawFloor 112, ResetFloor 122-124; внутреннее FloorYmForChecks 158;
- поверхность ISceneActions (объявлена там же, SceneFeature.cs:62): явные реализации 189 (CollectFloorSample), 191 (FloorHudLine), 193 (FloorYm get), 195 (ResetFloor).
Снято из IAttemptHost: 8 членов (FloorYm, FloorYSync, RawFloorY, FloorAnkleHeights, AnkleReady, AnkleFloorYm, LastFloorSampleUs, FloorSource) — коммит 7dda025, дифф IAttemptHost.cs (блок «--- пол сцены и калибровка пола… ---» удалён; в HEAD этих строк нет).
Снято из AttemptFeature: 8 закрытых пересылок floorYm…floorSource -> host.* (дифф AttemptFeature.cs); ResetBodyCalibration зовёт Scene.ResetFloor(), StepUserBody читает Scene.FloorYm (дифф).
Окно: пересылка сохранена — MainWindow.cs:950 (floorYm => sceneFeature.FloorYm); MainWindow-файлы в stat 7dda025 отсутствуют (не правились).
