# T111f8sh, si, sj, разведка: состав четырёх длинных файлов утилит (24.12.2026)

Назначение: инвентаризация для задач дробления T111f8sh1 (окно просмотра сенсора, цепочка), T111f8sh4 (полотно скелета просмотра сенсора), T111f8si1 (пробник голоса, цепочка) и T111f8sj1 (отчёт по записи скелета, скрипт на Node TypeScript). Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026; правила проекта: классы окна не режутся частичными файлами, из окна выносится логика; у просмотра сенсора и пробника голоса прямых тестов нет, доступ тестов к внутренним типам открыт файлами `InternalsVisibleTo.cs`; у отчёта по записи тесты рядом (`report.test.ts`, 6 тестов, 19 проверок). Предложение по разрезу в пункте E каждого файла принадлежит разведчику; имена новых типов и границы файлов назначает ведущий в частных брифах. Ниже отчёт разведчика.

# Отчёт по четырём файлам

## 1. C:\work\dancelab\tools\sensor_view\MainWindow.cs

Файл: 903 физ. строки, 773 код-строки (без `//`, включая `///`-док-комментарии как комментарии, и без пустых). Класс `SensorView.MainWindow : Window`, MainWindow.cs:16.

### A. Члены

| Член | Вид | Строки | Код |
|---|---|---|---|
| Panel, Text | стат. поля (кисти) | 18–19 | 2 |
| trackerBox…timer | поля-контролы (11 шт.) | 21–35 | 15 |
| session, busy, wantRunning, tick, depthBitmap, lastDepthDrawn | поля состояния | 37–42 | 6 |
| MainWindow() | конструктор | 44–130 | 80 |
| ApplyCommandLine | метод (async) | 133–213 | 71 |
| ShotIfRequested | метод | 215–236 | 20 |
| replay, replayRecon, replayTracker, replayStart, replayFrom, replayName | поля | 238–243 | 6 |
| LoadReplay | метод | 245–263 | 18 |
| OnReplayTick | метод | 265–307 | 39 |
| RecState | вложенный enum | 309–314 | 6 |
| RecCountdownSeconds, recState, recPhaseStart, recSeconds, recScenario | const + поля | 316–320 | 5 |
| RepoRoot | стат. метод | 322–331 | 9 |
| OnRecordButton | метод (обработчик recButton) | 333–356 | 22 |
| StopRecordingNow | метод | 358–387 | 28 |
| OnRecordTick | метод | 389–436 | 44 |
| reconOn | поле | 438 | 1 |
| SetRecon | метод (обработчик reconBox) | 440–448 | 9 |
| SetGhost | метод (обработчик ghostBox) | 450–456 | 7 |
| SelectedKey | свойство | 458 | 1 |
| IndexOfTracker | стат. метод | 461 | 1 |
| OnStartStop | метод (обработчик startButton) | 463–479 | 15 |
| OnTrackerChanged | метод (обработчик trackerBox) | 481–490 | 9 |
| StartAsync | метод | 492–545 | 51 |
| StopAsync | метод | 547–577 | 29 |
| StopNow | метод (Closing) | 579–592 | 12 |
| ApplyDepth | метод (обработчик depthBox) | 594–618 | 23 |
| LimitMinutes | метод | 620–623 | 4 |
| OnTick | метод (timer.Tick) | 625–686 | 53 |
| FaceText | стат. метод | 689–711 | 20 |
| lastFloor, lastHFov | поля | 713–714 | 2 |
| BuildStats | метод | 716–793 | 69 |
| AppendUser | стат. метод | 795–868 | 68 |
| DrawDepth | метод | 870–901 | 28 |

### B. Внутренние связи (кто -> что)

- конструктор -> все контролы; вешает OnTrackerChanged, OnStartStop, ApplyDepth, SetRecon, SetGhost, OnRecordButton, StopRecordingNow (PreviewKeyDown, MainWindow.cs:89-96), OnTick, StopNow, ApplyCommandLine.
- ApplyCommandLine -> LoadReplay (145), ShotIfRequested (146, 212), IndexOfTracker (156, 190), StartAsync (164), OnRecordButton (182); пишет trackerBox, depthBox, recSecondsBox, recNameBox, wantRunning, session, busy (162-208).
- LoadReplay -> replay*, MultiUserReconstructor; трогает startButton/trackerBox/status (260-262).
- OnReplayTick -> reconOn (282), lastFloor (287), front/top.SetData (289-290), tick (291), stats (305), AppendUser (302).
- OnRecordButton -> recState/recSeconds/recScenario/recPhaseStart, StopRecordingNow (337), recSecondsBox/recNameBox/recButton, session, busy, status.
- StopRecordingNow -> recState, recButton/recSecondsBox/recNameBox, front/top.SetOverlay (365-366), session?.StopRecording (380), status.
- OnRecordTick -> recState/recPhaseStart/recSeconds/recScenario, RepoRoot (406), session.StartRecording (407), front/top.SetOverlay (397-398, 432-433), StopRecordingNow (414, 427), status, s.Recorder (434).
- SetRecon -> reconOn, session.UseReconstruction; SetGhost -> front/top.ShowGhost + InvalidateVisual; SelectedKey -> trackerBox.
- OnStartStop/OnTrackerChanged -> busy, wantRunning, StartAsync, StopAsync.
- StartAsync -> SelectedKey, lastFloor/lastHFov (498-499), status, depthBox (501), reconOn (509), session, wantRunning, LiveSession.Create (508), startButton/trackerBox.
- StopAsync -> session, front/top.SetData (566-567), wantRunning, startButton/trackerBox/status.
- StopNow -> timer, session; ApplyDepth -> session, busy, depthBox, depthImage; LimitMinutes -> limitBox.
- OnTick -> replay/OnReplayTick (627-630), session, tick, busy, recState, OnRecordTick (645), front/top.SetData (664-665), FaceText (666), front/top.SetFace (667-668), BuildStats (672), depthBox (675), DrawDepth (677), LimitMinutes (680, 684), StopAsync (683), lastFloor/lastHFov (656-662).
- BuildStats -> s.Snapshot/Sensor/LastError, LimitMinutes (732), depthBox (738), FaceText (756), lastFloor (765, 770, 777), AppendUser (765), FloorGeometry.FromPlane (777).
- FaceText, AppendUser, RepoRoot, IndexOfTracker, статические, внешнего состояния окна не читают. DrawDepth -> lastDepthDrawn, depthBitmap, depthImage.
- Читают состояние окна: ApplyCommandLine (trackerBox/depthBox/rec*Box), OnReplayTick (reconOn, tick, stats, front/top), OnRecord* (rec*, recButton/recSecondsBox/recNameBox/status), Start/StopAsync (startButton/trackerBox/status/busy/session), ApplyDepth (depthBox/depthImage), LimitMinutes (limitBox), OnTick (почти всё выше), BuildStats (depthBox, lastFloor).

### C. Внешние использования

- tools/sensor_view/Program.cs:12, `app.Run(new MainWindow())`, единственное внешнее использование.
- tests/DanceLab.View.Tests: 0 упоминаний `SensorView` (grep по всему каталогу, пусто). Все попадания `MainWindow` в тестах, другой тип: `PlayerTrial.MainWindow` (tools/player_trial/MainWindow*.cs, тесты с `using PlayerTrial;`, например tests/DanceLab.View.Tests/GameChecksTests.cs:11). Ссылка на SensorView.csproj в tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj:17 есть, но кодом тестов не используется.

### D. Тесты

Прямых тестов нет: ни один файл tests/DanceLab.View.Tests не упоминает тип `SensorView.MainWindow`. tools/sensor_view/InternalsVisibleTo.cs:2 открывает internals для DanceLab.View.Tests, но ссылок нет.

### E. Разрез (окно не резать partial, логику выносить)

| Новый тип | Члены | Код | Нужен из окна |
|---|---|---|---|
| ReplayController | replay*-поля, LoadReplay, OnReplayTick | ~63 | кадр/trackerId/позиция наверх; колбэк для front/top/stats; флаг reconOn |
| RecordingController | RecState, rec*-поля, RepoRoot, OnRecordButton, StopRecordingNow, OnRecordTick | ~114 | колбэки на recButton/recSecondsBox/recNameBox/status, front/top.SetOverlay, session.StartRecording/StopRecording |
| StatsTextBuilder | FaceText, BuildStats, AppendUser | ~157 | LiveSession, frame, lastFloor, bool depthOn; почти чистые |
| DepthImageRenderer | DrawDepth + depthBitmap, lastDepthDrawn | ~30 | WPF Image (куда Source) |

Остаётся в MainWindow: конструктор, StartAsync/StopAsync/OnStartStop/OnTrackerChanged/StopNow/ApplyDepth/SetRecon/SetGhost/LimitMinutes/SelectedKey/IndexOfTracker/ShotIfRequested/ApplyCommandLine, ~505 код-строк (ApplyCommandLine 91 можно тоже вынести, но он тянет почти всё окно).

## 2. C:\work\dancelab\tools\sensor_view\SkeletonCanvas.cs

Файл: 450 физ. строк, 364 код-строки. Типы: `ViewKind` (11-15), `SkeletonCanvas : FrameworkElement` (18-448).

### A. Члены

| Член | Вид | Строки | Код |
|---|---|---|---|
| ViewKind | enum (вложен в namespace) | 11–15 | 5 |
| стат. кисти/перы/цвета | стат. поля | 20–28 | 8 |
| kind, frame, trackerId, floor, hfovRad, title | поля | 30–35 | 6 |
| SkeletonCanvas() | конструктор | 37–42 | 6 |
| scalePx | поле | 44 | 1 |
| ShowGhost | свойство | 47 | 1 |
| faceText, faceOk | поля | 49–50 | 2 |
| SetFace | метод | 53–63 | 10 |
| overlay, overlayRed | поля | 65–66 | 2 |
| SetOverlay | метод | 69–79 | 10 |
| SetData | метод | 81–92 | 11 |
| OnRender | переопределение | 94–149 | 50 |
| DrawFrontGrid | метод | 151–171 | 20 |
| DrawTopGrid | метод | 173–194 | 20 |
| DrawUser | метод | 196–289 | 83 |
| FirstUserRootX | метод | 291–308 | 16 |
| GhostColor | стат. поле | 310 | 1 |
| Dist | стат. метод | 312 | 1 |
| LimbRadius | стат. метод | 315–343 | 24 |
| DrawGhost | метод | 346–424 | 71 |
| SideColor | стат. метод | 426 | 1 |
| IsMissing, IsRebuilt, IsWeak | стат. методы | 429–434 | 4 |
| Text | метод | 436–440 | 5 |
| Freeze | стат. метод | 442–447 | 6 |

### B. Внутренние связи

- SetFace/SetOverlay/SetData -> поля faceText/faceOk, overlay/overlayRed, frame/trackerId/floor/hfovRad + InvalidateVisual.
- OnRender -> kind, frame, trackerId, floor, hfovRad, faceText, overlay, title, FirstUserRootX (111), DrawFrontGrid/DrawTopGrid (115, 122), DrawUser (147), Text (133), Topology.ScreenXSign (104).
- DrawFrontGrid -> floor (163), GridPen/FloorPen/LabelBrush, Text (162, 169).
- DrawTopGrid -> hfovRad (189-193), GridPen/FovPen/LabelBrush, Text (179, 193).
- DrawUser -> ShowGhost (198), DrawGhost (200), kind (203), trackerId (227, 276-277), Topology.Bones/SideOf, SideColor (240, 260), IsWeak/IsRebuilt/IsMissing, локальные Pos/Find, Text (282, 287).
- FirstUserRootX -> frame, trackerId, Topology.Root, IsMissing.
- DrawGhost -> kind (357), trackerId (359-364), Topology, LimbRadius (390), Dist (365, 390), IsMissing (351), scalePx (377, 396, 412, 418), GhostColor (360).
- SideColor -> LeftColor/RightColor/CenterColor; Text -> instance-зависим (VisualTreeHelper.GetDpi(this), 438).
- Изоляция хорошая: IsMissing/IsRebuilt/IsWeak/Dist/LimbRadius/SideColor чистые.

### C. Внешние использования

- tools/sensor_view/MainWindow.cs:33, 34, создание `front` и `top`; MainWindow.cs:289-290, 365-366, 397-398, 432-433, 452-455, 566-567, 664-668, вызовы SetData/SetOverlay/SetFace/ShowGhost. Больше никого.
- tests: 0 попаданий (grep SkeletonCanvas в tests/DanceLab.View.Tests, пусто).

### D. Тесты

Нет: тип в tests/DanceLab.View.Tests не упоминается.

### E. Разрез

| Новый тип | Члены | Код | Поверхность |
|---|---|---|---|
| GhostFigurePainter | DrawGhost, LimbRadius, Dist, GhostColor | ~97 | стат. функция: (dc, user, map, kind, trackerId, scalePx) |
| SkeletonFigurePainter | DrawUser, SideColor, IsMissing, IsRebuilt, IsWeak | ~89 | стат.: (dc, user, map, kind, trackerId, showGhost, ghostPainter) |
| CanvasGridPainter | DrawFrontGrid, DrawTopGrid | ~40 | стат.: (dc, w, h, cx, cy, scale, floor, hfovRad) |

Остаётся в SkeletonCanvas: SetData/SetFace/SetOverlay/OnRender/FirstUserRootX/Text/Freeze, поля и кисти, ~140 код-строк.

## 3. C:\work\dancelab\tools\voice_probe\Program.cs

Файл: 632 физ. строки, 532 код-строки. Класс `VoiceProbe.Program` (internal static), Program.cs:22.

### A. Члены

| Член | Вид | Строки | Код |
|---|---|---|---|
| StateLock, WriteLock, _log | стат. поля | 24–27 | 3 |
| _pendingText, _pendingConfidence, _pendingCommand | стат. поля | 32–34 | 3 |
| LevelClock | стат. поле | 37 | 1 |
| Main | стат. метод (точка входа) | 39–131 | 90 |
| PrintHelp | стат. метод | 134–145 | 12 |
| ListDevices | стат. метод | 148–159 | 12 |
| SynthesizeFixtures | стат. метод | 166–203 | 37 |
| ManifestEntry | вложенный класс | 206–213 | 7 |
| SynthesizeNewFixtures | стат. метод | 220–258 | 37 |
| CheckFixtures | стат. метод | 265–329 | 65 |
| RecognizeFile | стат. метод | 335–366 | 32 |
| ListenMicrophone | стат. метод | 373–397 | 25 |
| OnHeard | стат. обработчик | 399–408 | 10 |
| OnCommand | стат. обработчик | 410–417 | 8 |
| FlushPending | стат. метод | 420–450 | 31 |
| OnLevel | стат. обработчик | 453–459 | 7 |
| ReadWavPcm16kMono | стат. метод | 465–528 | 63 |
| Transliterate | стат. метод | 531–546 | 16 |
| TransliterateLetter | стат. метод | 549–588 | 40 |
| DefaultModelPath | стат. метод | 591–594 | 4 |
| FindRoot | стат. метод | 597–608 | 12 |
| OpenLog | стат. метод | 611–619 | 9 |
| Line | стат. метод | 622–629 | 8 |

### B. Внутренние связи

- Main -> FindRoot (42), OpenLog (43), Line, PrintHelp (72, 102, 120), ListDevices (109), SynthesizeNewFixtures (111), CheckFixtures (113), SynthesizeFixtures (115), RecognizeFile (117), ListenMicrophone (119), _log/WriteLock (125-129).
- ListDevices -> VoiceListener.Devices (150), Line. SynthesizeFixtures -> VoicePhraseTable.Default.Phrases (179), Transliterate (184), Line.
- SynthesizeNewFixtures -> ManifestEntry (224, 226, 249), Transliterate (240), VoicePhraseTable (238), Line.
- CheckFixtures -> ManifestEntry (273), ReadWavPcm16kMono (290), DefaultModelPath (279), VoiceListener (283), VoicePhraseTable.Default.Parse (299), Line.
- RecognizeFile -> ReadWavPcm16kMono (342), DefaultModelPath (348), VoiceListener (351), OnHeard/OnCommand (353-354), FlushPending (357), Line.
- ListenMicrophone -> DefaultModelPath (375), VoiceListener (378), OnHeard/OnCommand/OnLevel (380-382), LevelClock (385), FlushPending (388), Line.
- OnHeard/OnCommand -> StateLock, _pending* (402-415), FlushPending; FlushPending -> StateLock, _pending*, Line (443-448); OnLevel -> LevelClock, Line (455-458).
- ReadWavPcm16kMono, Transliterate (-> TransliterateLetter, 541), DefaultModelPath, FindRoot, OpenLog (-> _log), Line (-> WriteLock, _log), чистые или слабо связанные.
- Общий узел, Line (все режимы печатают через неё) и пара VoiceListener + VoicePhraseTable (внешние, DanceLab.Voice).

### C. Внешние использования

- Все члены private, класс internal. Grep `VoiceProbe` по .cs в src/tests, 0 попаданий; ссылка на проект в tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj:18 есть, но ни один тест .cs не упоминает VoiceProbe. VoiceFixturesTests.cs не содержит VoiceListener/VoicePhraseTable/Transliterate/ManifestEntry/ReadWavPcm (grep пуст).
- tools/voice_probe/InternalsVisibleTo.cs:2, доступ для DanceLab.View.Tests открыт, но не используется.

### D. Тесты

Нет прямых тестов Program.cs в tests/DanceLab.View.Tests (grep по именам членов, 0).

### E. Разрез (всё static, выносится в отдельные классы проекта)

| Новый тип | Члены | Код | Поверхность |
|---|---|---|---|
| WavReader | ReadWavPcm16kMono | ~63 | internal static byte[]? Read(path, out error), тестируем через InternalsVisibleTo |
| PhraseTransliterator | Transliterate, TransliterateLetter | ~56 | internal static string ToFileName(phrase) |
| PendingPrintBuffer | _pending*-поля, OnHeard, OnCommand, FlushPending | ~52 | internal: подписка Heard/Command, Flush() |
| FixtureSynthesizer | SynthesizeFixtures, SynthesizeNewFixtures, ManifestEntry | ~81 | internal static int Run(dir), int RunNew(dir); Line передавать делегатом |

Остаётся в Program: Main, PrintHelp, ListDevices, CheckFixtures, RecognizeFile, ListenMicrophone, OnLevel, DefaultModelPath, FindRoot, OpenLog, Line, StateLock/WriteLock/LevelClock, ~280 код-строк.

## 4. C:\work\dancelab\tools\capture_report\report.ts

Файл: 284 физ. строки, 255 код-строк (без `//` и `/* */`).

### A. Члены

| Член | Вид | Строки | Код |
|---|---|---|---|
| Joint | interface (export) | 7–14 | 8 |
| Frame | interface (export) | 15–21 | 7 |
| Header | interface (export) | 22–27 | 6 |
| parse | функция (export) | 29–35 | 7 |
| mean | стрелочная функция | 37 | 1 |
| std | стрелочная функция | 38–42 | 5 |
| BONES | const (таблица) | 45–66 | 22 |
| SHOULDERS | const | 67–70 | 4 |
| WRISTS | const | 71–74 | 4 |
| dist | функция | 76–78 | 3 |
| Report | interface (export) | 80–98 | 19 |
| isMissing | стрелочная (export) | 101 | 1 |
| analyze | функция (export) | 103–230 | 118 |
| f1, f2 | стрелочные | 232–233 | 2 |
| format | функция (export) | 235–272 | 38 |
| CLI-блок | исполняемый код | 274–283 | 10 |

### B. Внутренние связи

- analyze -> mean/std (106-228: множественно), isMissing (115, 131), BONES (126), SHOULDERS (155), WRISTS (170), dist (131).
- format -> f1/f2 (238-270). CLI-блок -> parse (280), analyze (281), format (282).
- parse, mean, std, dist, isMissing, самостоятельные.

### C. Внешние использования

- parse: tools/capture_report/arms.ts:4 (import `{ parse, type Frame, type Joint } from './report.ts'`, использование arms.ts:149), tools/capture_report/report.test.ts:3, 48, 57, 66, 84, 90, 104.
- analyze: tools/capture_report/report.test.ts:3, 49, 58, 67, 91, 105, 127.
- format: tools/capture_report/report.test.ts:3, 75.
- isMissing: вне report.ts не используется (grep по каталогу, только report.ts:101, 115, 131).
- Типы Joint/Frame/Header: arms.ts:4 (type import).
- Не импортируют report.ts: preview.ts (import только fs/path/zlib, preview.ts:3-5; parse/format на preview.ts:105, 116-118, собственные локальные функции), run_io.ts (run_io.ts:22, 39 parse, своё), scene.ts (analyze на scene.ts:7, это analyzeScene из './analyze.ts', не report), analyze.test.ts (analyzeScene из './analyze.ts', analyze.test.ts:3).

### D. Тесты

- tools/capture_report/report.test.ts: 6 тестов (`test()`), 19 assert-проверок; покрывает parse, analyze, format (импорт report.test.ts:3).
- Косвенно: arms.test.ts (покрывает arms.ts, который импортирует parse и типы из report.ts, arms.ts:4).

### E. Разрез

| Новый модуль | Члены | Код | Поверхность |
|---|---|---|---|
| metrics.ts | mean, std, dist, f1, f2 | ~12 | export функции; нужны report.ts (analyze, format) |
| anatomy.ts | BONES, SHOULDERS, WRISTS + вырезанные из analyze блоки длин костей (126-134), смены плеч (154-166), повторов рук (169-209) | ~110 | функции над (header, frames, Joint[]); Report-тип или его части |
| format.ts | format | ~38 | export format(r: Report) |

Остаётся в report.ts: интерфейсы Joint/Frame/Header/Report (~40), parse (7), isMissing (1), analyze-остов (частота/длительность/шум/состояния, ~45), CLI-блок (10), ~105 код-строк.

## Не собрал

- Содержимое LiveSession.cs не читал, зависимости MainWindow от него перечислены по местам использования (MainWindow.cs:380, 407, 434, 446, 508-511, 640-646, 716-790).
- arms.test.ts (число проверок) не открывал, он тестирует arms.ts, а не report.ts напрямую.
- git-историю файлов не смотрел (не требовалось).
