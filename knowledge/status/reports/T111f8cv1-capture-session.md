# T111f8cv1: часть окна «захват»: часы воспроизведения, запись сеанса, сеанс сенсора

Дата: 25.12.2026
Статус: готово, полная проверка зелёная

## Разведка

Исходник: tools/player_trial/MainWindow.Capture.cs, 420 строк кода (счётчик locfile). Образец: Features/CarrierEvents.cs (ICarrierEventsHost, явная реализация окном). Разведка: facts-window-members.md, разделы B1, B2, B3.

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Новый файл, тип |
|---|---|---|---|---|---|
| ReplayClock | секунда записи по DeviceTimeUs кадров | TrackReplayFrame (321-337, кроме гейта), ReplaySec (342-350), поля replayClockSync/replayFirstUs/replayLastUs (547-549) | ~25 | SkeletonFrame.DeviceTimeUs | Features/ReplayClock.cs, ReplayClock |
| SessionRecorder | запись сеанса кнопкой «Запись» | ToggleRecord (198-218), StopRecorder (221-234), поле recorder (529) | ~30 | PlayerSession, LiveRecorder, RepoRoot, opts.Seq, recordButton, SetStatus | Features/SessionRecorder.cs, SessionRecorder + ISessionRecorderHost |
| SensorSessionController | жизненный цикл сеанса сенсора и воспроизведения (B3) | OnModeChanged (39-53), OnTrackerChanged (157-170), OnSensorButton (173-194), StartAsync (375-449), StopAsync (452-489), WatchTrialSession (246-273), RestartTrialSessionAsync (279-318), поля session/busy/wantRunning (530-532), сторож: консты (535-538) и trialDeadSince/trialRestarts/trialRestarting/trialRestartLimitHit (539-542) | ~190 с телами сторожа | PlayerSession, Options, journal, sessionRecorder, lastSensorFrameUtc, TrackFloorY/TrackReplayFrame, preGame, ghost, sceneFeature, ResetBodyCalibration, StopRecorder, SelectedKey | Features/SensorSessionController.cs + Features/ISensorSessionHost.cs, SensorSessionController |
| TrialSessionWatchdog | сторож Nuitrack-триала (T19), вынесен, чтобы контроллер был не длиннее 200 LOC | WatchTrialSession (246-273), консты (535-538), trialDeadSince/trialRestarts/trialRestarting/trialRestartLimitHit (539-542) | ~50 | контроллер (busy, wantRunning, session), opts.Replay, SelectedKey; рестарт через делегат от контроллера | Features/TrialSessionWatchdog.cs, TrialSessionWatchdog |
| Остаётся в окне | B1 целиком, отладка записи, закрытие окна, переходники | NearestUserId (56), playerPicker/playerPickerFeed/returningToStart (61-69), UpdatePlayerPicker (79-128), CollectPeople (135), ApplyKnownBuilds (141-144), KnownBuilds (150), IndexOfTracker (154), TrackReplayFrame-гейт, ReplaySec-переходник, UpdateReplayDebug (357-372), StopNow (492-525), sensorButton (528), SelectedKey (543), lastReplayDebugTicks (550) | ~150 | нет нового | MainWindow.Capture.cs |

Читатели членов (grep -w по tools/player_trial и tests, вне MainWindow.Capture.cs): OnModeChanged (MainWindow.cs:883), OnTrackerChanged (MainWindow.cs:880), OnSensorButton (MainWindow.cs:881), ToggleRecord (MainWindow.cs:882), WatchTrialSession (MainWindow.Startup.cs:773), StartAsync (MainWindow.Startup.cs:678, 715), wantRunning (MainWindow.Startup.cs:677, 714: запись и чтение), ReplaySec (MainWindow.Solver.cs:102, CaptureGestureTracker.cs:22/64, Regression/CaptureRegression.cs:120, Regression/CaptureRunRegression.cs:47/138), session (Duo.cs:568-я область UpdateLiveDuo, StopNow/UpdateReplayDebug/UpdatePlayerPicker в самом файле; чтение регрессиями через internal), StopRecorder (StopNow и контроллер в самом файле). Нет читателей вне файла: recorder, busy, SelectedKey, StopAsync, RestartTrialSessionAsync, TrackReplayFrame (подписка уходит через ISensorSessionHost): переходники для них не заводятся, чтобы не копить мёртвые пересылки.

## Сделано

Вынесены четыре типа в tools/player_trial/Features/ (тела слово в слово, узкие поверхности хоста, окно реализует интерфейсы явно по одной строке на член, хост подаётся параметром метода как solver.Solve(this)):

- ReplayClock (Features/ReplayClock.cs): поля replayClockSync/replayFirstUs/replayLastUs, тела TrackReplayFrame (накопление) и ReplaySec; поверхность TrackFrame(long), Sec, Reset(). Гейт opts.Regress остался в окне.
- SessionRecorder (Features/SessionRecorder.cs) + ISessionRecorderHost (в том же файле): поле recorder, тела ToggleRecord/StopRecorder; поверхность: session, Seq (opts.Seq), SetStatus, RepoRoot, recordButtonText.
- SensorSessionController (Features/SensorSessionController.cs): тела OnModeChanged, OnTrackerChanged, OnSensorButton, StartAsync, StopAsync, RestartTrialSessionAsync; busy/wantRunning и сторож-сбросы здесь.
- TrialSessionWatchdog (Features/TrialSessionWatchdog.cs): тело WatchTrialSession, консты TrialDeadFps/TrialDeadSeconds/TrialStartupGraceSec/TrialRestartLimit, trialDeadSince/trialRestarts/trialRestarting/trialRestartLimitHit; рестарт зовёт делегатом, который контроллер дал в конструкторе; Reset() для ручного Стоп/Старт и смены трекера.
- ISensorSessionHost (Features/ISensorSessionHost.cs): modeBox, trackerBox, sensorButton, views, sceneView, sceneMode, session, SelectedKey, opts, journal, sessionRecorder (set), lastSensorFrameUtc (set), SetStatus, ResetBodyCalibration, ResetReplayClock, TrackFloorY, TrackReplayFrame, StopSessionRecorder, StopRecorder, preGame, ghost, sceneFeature.

В окне остались: B1 целиком (playerPicker, playerPickerFeed, returningToStart, UpdatePlayerPicker, CollectPeople, ApplyKnownBuilds, KnownBuilds, IndexOfTracker, NearestUserId), UpdateReplayDebug, StopNow, поле sensorButton, SelectedKey, lastReplayDebugTicks; поля replayClock/sessionRecord/sensorSession; переходники с прежними именами: OnModeChanged, OnTrackerChanged, OnSensorButton, ToggleRecord, StopRecorder, WatchTrialSession, StartAsync, TrackReplayFrame (гейт + часы), ReplaySec, wantRunning (get+set), session (поле, как было). Контроллеру сеанс отдаётся через ISensorSessionHost.session.

Новые тесты: tests/DanceLab.View.Tests/ReplayClockTests.cs: 5 фактов; SessionRecorderTests.cs: 4 факта на заглушке хоста (запись идёт во временную папку, try/finally убирает файлы). Для контроллера сеанса новых фактов нет по брифу: ему нужен живой сенсор или сеанс воспроизведения, гоняет регрессия записи (делает ведущий с окном игры).

Размеры (locfile, строк кода, до -> после):

| Файл | До | После |
|---|---|---|
| MainWindow.Capture.cs | 420 | 189 |
| Features/ReplayClock.cs | - | 41 |
| Features/SessionRecorder.cs | - | 51 |
| Features/ISensorSessionHost.cs | - | 31 |
| Features/SensorSessionController.cs | - | 198 |
| Features/TrialSessionWatchdog.cs | - | 56 |
| ReplayClockTests.cs | - | 49 |
| SessionRecorderTests.cs | - | 127 |

Проверка copy_check.sh cv1-capture cv1: сборка без ошибок и предупреждений (build exit 0, error 0), четыре строки Passed!:
- Passed! Voice 22 (1 пропуск): было 22 (1 пропуск)
- Passed! Core 1087 (2 пропуска): было 1087 (2 пропуска)
- Passed! Capture 93: было 93
- Passed! View 2239: было 2230, выросло ровно на 9 новых фактов
Отказов 0. dead_fwd2 после выноса: мёртвых пересылок в моих файлах нет (единственная: Features/LoginFeature.cs:122, чужой файл до задачи, не тронут).

## Неверно или неточно

- brief: «личные данные session ... уезжают» в контроллер. Не подтвердил в этой форме: прежний тест FlowTutorialStepsTests.SessionInto читает у окна закрытое поле session отражением (GetField("session")), свойство переходник ломало его NRE, менять прежние тесты нельзя. Сеанс остался полем окна с прежним именем, типом и доступностью; контроллер читает и пишет его через ISensorSessionHost.session. busy и wantRunning уехали в контроллер (отражений на них нет; wantRunning виден окну переходником get+set: его пишет прямой старт игры).
- AppMode оказался закрытым вложенным перечислением окна, в интерфейсе он невозможен: на поверхности ISensorSessionHost узкий флаг sceneMode (true = Scene), явная реализация окна переводит в/из AppMode. Тело OnModeChanged и статус StartAsync сравнивают флаг вместо enum.
- Контроллер вышел 198 строк кода (лимит 200), поэтому сторож вынесен четвёртым типом TrialSessionWatchdog, как предписывал бриф.

## Пропущено

- Нет. Первый и второй прогоны copy_check ловили мои ошибки сборки (модификаторы доступа и порядок аргументов ассерта), исправлены в своих файлах; чужих ошибок сборки не было.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка cv1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2239 (2230 и 9 новых фактов), отказов 0.
- `SensorSessionController.cs` прочитан целиком; механическое сравнение строк старой части окна с пятью новыми файлами: не найдены только строки с переименованными обращениями (`busy`, `wantRunning`, поля сторожа, `mode`, кнопка записи) и подписи, расхождений в телах нет. Порядок асинхронных операций, подписки источника кадров и тексты строки состояния перенесены.
- Отступления исполнителя приняты: сеанс `session` остался полем окна (тест `FlowTutorialStepsTests` читает закрытое поле рефлексией, переходник давал пустую ссылку; контроллер работает с ним через поверхность); режим `AppMode` передан на поверхность узким флагом `sceneMode` (перечисление закрытое, вложенное в окно); сторож вынесен отдельным типом, чтобы контроллер уложился в 200 строк.
- Неточность в новом коде (принято, правится следующей задачей захвата): комментарий в шапке `SensorSessionController.cs` говорит, что сеанс живёт в контроллере, а сеанс остался полем окна.
- Размеры: `MainWindow.Capture.cs` 420 → 189 (минус 231), `SensorSessionController.cs` 198, `TrialSessionWatchdog.cs` 56, `SessionRecorder.cs` 51, `ReplayClock.cs` 41, `ISensorSessionHost.cs` 31. Часть окна «захват» в норме.
- Три полных прогона: первые два ловили ошибки исполнителя в новых файлах (модификаторы доступа, порядок аргументов проверки, предупреждение в фикстуре), третий зелёный. Контроллер сеанса проверяется регрессией записи с окном (ведущий, после слияния волны).
