# T110ad факты: отладочная запись сеанса

## Ход работы

- 13:47 старт: создан файл, обход каталогов tools/player_trial, src/DanceLab.Capture, src/DanceLab.Core, src/DanceLab.Voice.
- 13:49 собраны: диагностические крючки (п.1), регистратор и реплей (п.2), точки смены состояний (п.3), жесты (п.4), голос (п.5), ошибки (п.6), ввод (п.7).
- Собраны: хранилище и пути (п.8), регрессия capture (п.9), настройки между запусками (п.10). Файл заполнен окончательно.

## Факты

Все пути абсолютные; MainWindow.cs = C:\work\dancelab\tools\player_trial\MainWindow.cs.

### 1. Диагностические крючки окна

| Пункт | Факт | Файл | Строка | Цитата/сигнатура |
|---|---|---|---|---|
| SayDebug | пишет строку и в saySink (журнал регрессии, если подключён), и в статусную строку окна. 16 упоминаний SayDebug в MainWindow.cs | MainWindow.cs | 2400-2404 | `private void SayDebug(string line) { saySink?.Invoke(line); SetStatus(line); }` |
| saySink | поле-делегат; в обычном запуске null, строки теряются; подключается только внутри регрессий | MainWindow.cs | 604 | `private Action<string>? saySink;` |
| saySink подключение | в регрессии capture: `saySink = line => Say(line)` (строки SayDebug идут в протокол, T111c); второй подключ — в следующей регрессии; сброс `saySink = null` после прогона | MainWindow.cs | 13505, 13765, 13742, 16656 | `saySink = line => Say(line); // ... идут в протокол (T111c)` |
| прямые вызовы saySink | «сходство N» из ритуала: solo (6286) и duo (6419) | MainWindow.cs | 6286, 6419 | `saySink?.Invoke("сходство " + ritualMatch.Similarity...)` |
| Say (локальная) | 8 локальных функций Say в регрессиях: добавляют строку с меткой времени в список лога, потом файл | MainWindow.cs | 10911, 11533, 11764, 12382, 13478, 13755, 16686, 17977 | `void Say(string line) => log.Add("[" + DateTime.Now.ToString("HH:mm:ss.fff", inv) + "] " + line);` |
| UpdateReplayDebug | статусная строка «запись: <файл> · <сек> с из <дл> · людей в кадре: N», не чаще 4 раз/с, только при --replay; зовётся из OnTick | MainWindow.cs | 10504-10522, вызов 3910 | `SetStatus("запись: " + Path.GetFileName(opts.Replay) + ...)`; лимит `lastReplayDebugTicks + 2_500_000 > nowTicks` |
| AdvisorDebug | отладка модели советов: маршалинг в поток интерфейса, дальше SayDebug (т.е. статус + журнал регрессии) | MainWindow.cs | 2522-2532 | `Dispatcher.CheckAccess() ? SayDebug(line) : Dispatcher.InvokeAsync(() => SayDebug(line))` |
| AdvisorDebug подписка | advisor создаётся с этим колбэком | MainWindow.cs | 1763 | `advisor = new AdvisorClient(RepoRoot(), AdvisorDebug);` |

### 2. Запись сенсора и реплей

| Пункт | Факт | Файл | Строка | Цитата/сигнатура |
|---|---|---|---|---|
| recordButton | кнопка «Запись» (Content «Запись»/«Стоп записи»), Click → ToggleRecord | MainWindow.cs | 70, 1249, 1320 | `private readonly Button recordButton = new Button { Content = "Запись", ... }` |
| recorder | поле `LiveRecorder? recorder` | MainWindow.cs | 239 | `private LiveRecorder? recorder;` |
| ToggleRecord старт | каталог `data/captures/<yyyyMMdd-HHmmss>_<ключ трекера>_trial_<seq>`; LiveRecorder.Start(источник, dir, "trial_"+seq, версия, движок nuitrack-ai = "CNN_HPE") | MainWindow.cs | 10057-10072 | `var dir = Path.Combine(RepoRoot(), "data", "captures", DateTime.Now... + "_" + s.Key + "_trial_" + opts.Seq);` |
| ToggleRecord стоп | StopRecorder: recorder=null, кнопка обратно, `r?.Stop()` возвращает число кадров; исключение ловится и даёт 0 | MainWindow.cs | 10075-10092 | `return r?.Stop() ?? 0;` |
| LiveRecorder | пишется ТОЛЬКО скелет (цвет/глубина нет); формат skeleton.jsonl, тот же писатель, что у CaptureSession; частота = темп FrameReceived источника | C:\work\dancelab\src\DanceLab.Capture\LiveRecorder.cs | 7, 26-39 | `Start(...)`: `Path.Combine(directory, "skeleton.jsonl")`, заголовок RunHeader(trackerId, версия, engine, сенсор, UTC, сценарий), буфер 8192 |
| LiveRecorder.Stop | отписка от кадров, writer.Complete, возврат FramesWritten; при переполнении очереди — CaptureBufferOverflowException | LiveRecorder.cs | 42-62 | `pose.FrameReceived -= writer.Write; ... writer.Complete();` |
| PlayerSession.CreateReplay | реплей читает skeleton.jsonl (ReplayPoseSource → SkeletonRecordReader), ключ трекера берётся из заголовка записи (nuitrack-топология → "nuitrack-ai", иначе "kinect") | C:\work\dancelab\tools\player_trial\PlayerSession.cs | 93-98; ReplayPoseSource.cs 11, 32, 49, 74 | `var replay = new ReplayPoseSource(path, speed, loop); var key = replay.TrackerId == Topology.Nuitrack ? "nuitrack-ai" : "kinect";` |
| совместимость запись↔replay | ДА: LiveRecorder пишет тем же форматом skeleton.jsonl, которым ReplayPoseSource читает; запись кнопкой «Запись» проигрывается через --replay | LiveRecorder.cs 7, ReplayPoseSource.cs 11 | — | «тот же формат skeleton.jsonl и тот же писатель, что в CaptureSession» |
| CreateReplay вызов | из StartAsync при opts.Replay != null | MainWindow.cs | 10537-10540 | `created = opts.Replay != null ? PlayerSession.CreateReplay(...)` |

### 3. Точки смены состояний

| Состояние | Где присваивается | Файл | Строка | Примечание |
|---|---|---|---|---|
| stage (enum Stage { PreGame, Play }) | объявление 829/832; единственное присваивание в ShowPreGame | MainWindow.cs | 829, 832, 4751-4753 | `stage = on ? Stage.PreGame : Stage.Play; // ступень хранится отдельно...` |
| ApplyStage | применяет ступень к окну | MainWindow.cs | 4758 | `private void ApplyStage()` |
| preGame.Show(...) | вызовы: 1691 (Records), 1721/2252/2381 (Menu), 1745 (SceneParams), 2109 (Record), 2171 (PreviewOffer), 2263 (Profiles), 2286/2325 (Login) | MainWindow.cs | 1691-2381 | экран до трека задаётся вызовами Show(PreGameScreen.X) |
| ScreenShown (рождение) | событие `Action<PreGameScreen>` в PreGameChrome, raise при показе экрана | C:\work\dancelab\tools\player_trial\PreGameChrome.cs | 1088, 4300 | `ScreenShown?.Invoke(screen);` — несёт перечисление PreGameScreen |
| OnPreGameScreenShown | окно подписано (1766); обработчик: уход с полной настройки = AbandonSceneSetup, уход с быстрой проверки = сброс, NextUp → AdvisorOnSectionShown, иначе advisor?.Close() | MainWindow.cs | 1766, 2537-2557 | `private void OnPreGameScreenShown(PreGameScreen screen)` |
| ритуал: окно тикает | UpdateRitual вызывает StepRitualDuo/StepRitual по местам | MainWindow.cs | 4825-4842 | `StepRitualDuo(dt); ... StepRitual(dt);` |
| StepRitual (solo) | фазы ритуала, узнавание: `ProfileMatcher.Match(measures, profiles.Profiles)`; решение узнавания — сходство ≥ KnownAt | MainWindow.cs | 6167, 6283, 6292 | `ritualMatch.Profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt` |
| StepRitualDuo (duo) | два RitualTracker по местам; match 6409, решение 6411 | MainWindow.cs | 6324, 6409-6411 | `duoRitualMatch[i].Similarity >= ProfileMatcher.KnownAt` |
| RitualTracker | класс в ядре | C:\work\dancelab\src\DanceLab.Core\Profiles\RitualTracker.cs | 68 | `public sealed class RitualTracker` |
| ProfileMatcher | KnownAt = 0.50, SuggestAt = 0.15; Match(BodyMeasures, profiles) → ProfileMatch(profile, similarity) | C:\work\dancelab\src\DanceLab.Core\Profiles\ProfileMatcher.cs | 22, 25, 28, 40 | `public const double KnownAt = 0.50;` |
| быстрая проверка сцены | sceneCheckActive=true, sceneCheckIndex=0 при старте; FinishSceneCheck решает по средней ошибке после 3 точек; сбросы active=false: 7668, 7689, 2546 (уход шапкой), 14236 (сброс в регрессии) | MainWindow.cs | 7578-7579, 7649, 7656-7668, 7689 | `sceneCheckActive = true; sceneCheckIndex = 0;` / `private void FinishSceneCheck()` |
| полная настройка сцены | поля: sceneSetupStage (723, старт Diagonal), sceneSetupPass (735, =1), sceneSetupPoint; старт 7722-7730; BeginSceneSetupPoints 7811-7814 (Points, point=0); Ready 7769/7914; Done 7937/8096; Retry 8064; AccuracyLow 8111; AbandonSceneSetup 8123/8137 (active=false) | MainWindow.cs | 723, 735, 7722-7730, 7769, 7811-7814, 7937, 8036-8111, 8123, 8137 | `private void SolveSceneSetup()` на 8036; `private void BeginSceneSetupPoints()` на 7811 |
| вход вдвоём | ResetDuoLogin 4795; SwitchLoginMode(bool toDuo) 4923; EnterDuo 6757; EnterSolo(PlayerSide) 6815 | MainWindow.cs | 4795, 4923, 6757, 6815 | сигнатуры как слева |
| paused | присваивания (осн.): 1359, 1379, 2167, 2245, 2874 (false), 8751/8765 (false), 8785 (true), 8851 (true), 8885 (true), 8986, 9644/9648, 10760-10847 (регрессии), 10939, 12181, 13165, 16018, 16048 | MainWindow.cs | как слева | единого сеттера нет — много разрозненных точек |
| StartAttempt | `private void StartAttempt()` на 8874 (внутри 8885 paused=true); кнопки attemptButton (1261) и finalRetryButton (1262) | MainWindow.cs | 8874, 8885 | — |
| FinishPlayback | `private void FinishPlayback()` на 8823; внутри 8851 paused=true; зовётся и по концу трека без видео из OnTick (3946-3949) | MainWindow.cs | 8823, 8851, 3946-3949 | — |
| finalShown | true: 9130, 9178; false: 9202 (HideFinalOverlay) | MainWindow.cs | 9130, 9178, 9202 | — |

### 4. Жесты

| Пункт | Факт | Файл | Строка | Цитата |
|---|---|---|---|---|
| GestureController события | Activated (Action<FrameworkElement>), FreeNod, Shake, PointingChanged; события Nod НЕТ — кивок внутренний (передний фронт frame.Nod → HandleNodPress: нажатие цели или FreeNod) | C:\work\dancelab\tools\player_trial\GestureController.cs | 78, 82, 85, 88; raise: 124, 136, 152, 169, 282, 314; HandleNodPress 269 | `public event Action? FreeNod;` ... `FreeNod?.Invoke();` |
| подписки окна | gestures.Shake += OnGestureShake; gestures.FreeNod += () => AnswerHead(true); gestures.Activated += OnGestureActivated | MainWindow.cs | 1678, 1679, 1684 | — |
| GestureTracker (ядро) | GestureFrame.Update(tSec, pose) возвращает GestureFrame(pointing, nod, shake); PointingState: Hand, yaw, pitch, PersonVisible, Still, StillShoulder, StillWrist, Directed | C:\work\dancelab\src\DanceLab.Core\Gestures\GestureTracker.cs | 465, 132-146, 842; PointingState 22-126 | `public GestureFrame Update(double tSec, ReconstructedPose? pose)` |
| пороги | StillSpeedDegPerSec=12.0 (203), StillHoldSec=0.30 (206), StillMeanSec=1.5 (209), StillDeadbandDeg=0.3 (200), StillDeadbandM=0.02 (221), NodMinM=0.07 (254), ShakeMinM=0.07 (257), ShakeWindowSec=1.4 (260), NodPitchDeg=12 (266), ShakeYawDeg=12 (269) | GestureTracker.cs | как слева | — |
| NearestPoseForGestures | выбор человека для жестов: GesturePerson.Pick(ids, nearestId, gesturePersonId) — держит человека, пока в кадре | MainWindow.cs | 5286, 5340, 5344 | `gesturePersonId = GesturePerson.Pick(ids, nearestId, gesturePersonId);` |
| gesturePersonId | поле `private int? gesturePersonId;` | MainWindow.cs | 781 | — |
| тик жестов | gestures.Step(1/30, gestureDemoPose ?? NearestPoseForGestures(), ...) — вызовы 4974, 5000, 5013; клавиша G переключает gestures.Enabled (1839-1843) | MainWindow.cs | 4974-5013 | — |
| captureGestures | в регрессии capture отдельный трекер жестов окна, «который на игру не влияет» | MainWindow.cs | 13453 | из доккомментария RunCaptureRegression |

### 5. Голос

| Пункт | Факт | Файл | Строка | Цитата |
|---|---|---|---|---|
| VoiceController события | `Command` (Action<VoiceCommand>), `Heard` (Action<string,double>), `StatusChanged` (Action<VoiceStatus>) | C:\work\dancelab\tools\player_trial\VoiceController.cs | 61, 64, 66 | как слева |
| LastPhrase | строка последней фразы, показывается PhraseShowSec | VoiceController.cs | 81 | `public string LastPhrase => DateTime.UtcNow - lastPhraseUtc <= TimeSpan.FromSeconds(PhraseShowSec)...` |
| Level01 | уровень микрофона 0..1 | VoiceController.cs | 78, 223 | `public double Level01 { get; private set; }` |
| SetAllowed | `public void SetAllowed(bool value)` — где голос слушает | VoiceController.cs | 102; вызов окна 5757 | — |
| подписки окна | voice.Command += OnVoiceCommand (маршрутизация по экранам, S87); voice.StatusChanged += OnVoiceStatusChanged (индикатор шапки, S86) | MainWindow.cs | 1687, 1688; хендлеры 5780, 5768 | — |
| OnVoiceCommand | маршрутизация VoiceAction по текущему экрану: records/record/profile, onPause, onFinal; листание голосом (5796-5798) | MainWindow.cs | 5780-5822 | `switch (command.Action) { case VoiceAction.Style when records: ...` |
| VoiceCommand тип | enum VoiceAction и class VoiceCommand в VoicePhraseTable | C:\work\dancelab\src\DanceLab.Voice\VoicePhraseTable.cs | 10, 80 | — |
| показ фразы/уровня | preGame.SetVoice / game.ShowVoicePhrase | MainWindow.cs | 5760, 5764, 5770 | — |

### 6. Ошибки

| Пункт | Факт | Файл | Строка |
|---|---|---|---|
| DispatcherUnhandledException | НЕТ обработчика (grep по всем .cs tools/player_trial без obj — 0 вхождений) | — | — |
| AppDomain.CurrentDomain.UnhandledException | НЕТ (тот же поиск — 0) | — | — |
| TaskScheduler.UnhandledException | НЕТ (тот же поиск — 0) | — | — |
| try/catch вокруг тика | НЕТ: `timer.Tick += (s, e) => OnTick();` без try; тело OnTick (3905-3949) без try/catch; ближайший try рядом — LoadCamRoot (3991-4005), к тику не относится | MainWindow.cs | 1850, 3905-3949 |
| Closing | `Closing += (s, e) => StopNow();` | MainWindow.cs | 1852 |
| локальные try/catch | около 30 catch по файлу (профили 2392, медиа 9496, запись 10088, старт сенсора 10544, регрессии и т.д.) | MainWindow.cs | 2392...18761 |

### 7. Ввод

| Пункт | Факт | Файл | Строка |
|---|---|---|---|
| PreviewKeyDown | один обработчик окна: фокус-гард (TextBox/PasswordBox — клавиша уходит полю, кроме Esc); Space→PlayOrResume; R→RestartFromZero; F4→оформление Debug/Game; F11→полный экран; G (в игре)→gestures.Enabled toggle (S79); V (в игре)→ToggleVoice (S90) | MainWindow.cs | 1808-1849 |
| Click += (нижняя панель) | sensorButton 1248 (async OnSensorButton), recordButton 1249 (ToggleRecord), playButton 1259 (PlayOrResume), restartButton 1260 (RestartFromZero), attemptButton 1261 (StartAttempt), finalRetryButton 1262 (StartAttempt), finalCloseButton 1263 (HideFinalOverlay+BackToLibrary), uiButton 1316 (SetUiMode Game) | MainWindow.cs | 1248-1316 |
| события игрового экрана | game.PlayClick 1769, RestartClick 1770, AttemptClick 1771, FinalRetryClick 1772, FinalCloseClick 1773, DebugClick 1774, BackClick 1775, CameraMenuClick 1776, PauseResumeClick 1782, PauseRestartClick 1783, PauseCameraClick 1784, PauseBackClick 1785, PreviewStopClick 1786 | MainWindow.cs | 1769-1786 |
| общий обработчик кликов | НЕТ — каждая подписка отдельная лямбда/метод | — | — |
| VoiceToggled | `preGame.VoiceToggled += ToggleVoice;` (кнопка микрофона шапки, S90) | MainWindow.cs | 1686 |
| клавиша G | в PreviewKeyDown, только при uiMode == UiMode.Game: `gestures.Enabled = !gestures.Enabled;` (S79) | MainWindow.cs | 1839-1843 |
| прочее | регрессии жмут клавиши по реальному пути — RaiseEvent PreviewKeyDown | MainWindow.cs | 18859-18867 |

### 8. Хранилище

| Пункт | Факт | Файл | Строка |
|---|---|---|---|
| ProfileStore.DefaultPath | `<корень с DanceLab.sln>/data/profiles/profiles.json`; окно: `profilesPath = opts.Profiles ?? ProfileStore.DefaultPath` | C:\work\dancelab\src\DanceLab.Core\Profiles\ProfileStore.cs | 20, 324-334; MainWindow.cs 1707-1708 |
| путь сцены | `private string scenePath` (636); присваивание 3258-3261 (в регрессии/снимках — другой путь), Load 3261/7507, Save 7509 и 13795 | MainWindow.cs | 636, 3258-3261, 7500-7514 |
| SceneStore.DefaultPath | `<корень>/data/scene/scene.json` (содержимое файла не читал по правилам задачи) | C:\work\dancelab\src\DanceLab.Core\Scene\SceneStore.cs | 21, 354-364 |
| RepoRoot() | `private static string RepoRoot()` — подъём от BaseDirectory до предка с DanceLab.sln | MainWindow.cs | 10721-10728 |
| data/ сейчас | каталоги: aist, captures, derived, finedance, models, motorica, preview, profiles (внутри profiles.json + history/), scene (внутри scene.json), smpl, third_party, voice-fixtures; файл drift-series.log; каталога data/settings сейчас НЕТ (появится при первой записи вида) | C:\work\dancelab\data | листинг |
| .gitignore | `data/` (строка 24), `datasets/` (25), `light_metadata-*.zip` (54) — весь data/ вне гита | C:\work\dancelab\.gitignore | 24-25, 54 |

### 9. Протокол регрессии захвата (--regress capture)

| Пункт | Факт | Файл | Строка |
|---|---|---|---|
| вход | Program.cs: regress допускает "capture" (773-775) и требует --replay (776); MainWindow: 3832-3836 → RunCaptureRegression | C:\work\dancelab\tools\player_trial\Program.cs | 773-776; MainWindow.cs 3832-3836 |
| куда пишет | `data/preview/trial-regress-capture.log` (через RepoPath) | MainWindow.cs | 13477 |
| как пишет | список строк в памяти, `File.WriteAllLines(logPath, log)` — перезапись целиком по ходу прогона («протокол переживёт падение окна») | MainWindow.cs | 13488 |
| формат строк | `[HH:mm:ss.fff] <текст>`; события «<секунда записи> <событие> <подробности>»: фазы ритуала и результат узнавания (имя, сходство), смены экранов до игры и стадия окна, шаги и принятые точки настройки сцены (проход, точка, луч, среднее смещение), удержания позы остановки, кивок/покачивание на каждом кадре события, курсор жеста раз в 0,5 с (пиксели окна, азимут и угол луча в градусах), конец записи | MainWindow.cs | 13442-13470 (доккомментарий), 13478 |
| утверждения | по имени файла записи: «movements» — кивки 26,3-47,0 с не меньше 5 и в 0-26,2 с ни одного, покачивания 47,0-81,9 с не меньше 8 (13454-13457); «pointing» — метрики курсора строкой «cursor:» (13458-13464); прочие файлы — только «запись прочитана до конца» | MainWindow.cs | 13454-13466 |
| итог | последняя строка RESULT; код выхода 0 и при неудаче | MainWindow.cs | 13467-13469 |
| переиспользование | да как образец: saySink подключён к протоколу (13505 — строки SayDebug и «сходство N» идут в лог), SnapshotCapturePlane зовётся из OnTick (3911), отдельный трекер captureGestures вне игры (13453); это прогон регрессии, не постоянный runtime-журнал | MainWindow.cs | 13453, 13505, 3911 |

### 10. Настройки между запусками

| Пункт | Факт | Файл | Строка |
|---|---|---|---|
| файл настроек вида | AppearanceStore.DefaultPath = `<корень>/data/settings/appearance.json` (viewCount, secondCamera); читается при старте окна 1201-1206, пишется 9494 и 12885; в регрессиях и снимках (--game-state) не читается и не пишется (комментарий 1203) | C:\work\dancelab\src\DanceLab.Core\Profiles\AppearanceStore.cs | 55, 168-178; MainWindow.cs 1201-1206, 9494, 12885 |
| другие настройки | НЕТ (grep -i settings по MainWindow.cs — только appearance и тип SceneSettings); между запусками живут также профиль data/profiles/profiles.json и сцена data/scene/scene.json — пользовательские данные, не настройки окна | MainWindow.cs | — |

### Пропущено / не нашлось

- Хвост RepoRoot после строки 10728 (возврат выражения) не дочитан — смысл подтверждён доккомментарием тех же хранилищ (ProfileStore.cs:323 «Ближайший предок каталога сборки с DanceLab.sln»).
- Полные списки значений enum PreGameScreen и SceneSetupStage не выписывал (перечисления поимённо не запрошены).
- Внутренности VoiceListener (как рождается Command) не смотрел — вне каталогов брифа.
- Состояние экранов до игры (preGame.CurrentScreen) как единая точка не искалось: смена экрана фиксируется через ScreenShown (PreGameChrome.cs:4300).
