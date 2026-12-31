# Факты для T112y: две отложенные задачи изменения T112w

Дата: 31.12.2026. Разведка по брифу .pm/briefs/explorer-t112y-facts.md, read-only. HEAD при чтении: 597d0149 (T112w-p3, 29.12.2026 21:40). Слиты T112a1, T112a3, T112a8 учтены (код читался после их влива).

## 1. Журналы прогонов

Все шесть файлов существуют: .pm/out/185_ui.fails (543 байта), 185_ui.out (259 байта), 185_ui.start (пустой, 0 байт), .pm/out/189_ui.fails (220 байта), 189_ui.out (259 байта), 189_ui.start (пустой, 0 байт).

185_ui.fails, все строки:
run lines 210, PASS 195, FAIL 2
[15:39:58.538] ASSERT Повторного рестарта носителя с нуля за 1,5 с: FAIL (pos=0.000)
[15:40:03.464] ASSERT После R в отсчёте повторного рестарта носителя нет: FAIL (pos=0.000s)
[15:42:14.092] RESULT: FAIL: Повторного рестарта носителя с нуля за 1,5 с (pos=0.000); После R в отсчёте повторного рестарта носителя нет (pos=0.000s)

189_ui.fails, все строки:
run lines 210, PASS 196, FAIL 1
[16:12:31.514] ASSERT видео прошло дальше за 1.2 с: FAIL (delta=-0.552s)
[16:15:30.530] RESULT: FAIL: видео прошло дальше за 1.2 с (delta=-0.552s)

185_ui.out: команда player.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --regress ui --journal, полный журнал направлен в data\preview\sessions\20261229-153914. 189_ui.out: то же, data\preview\sessions\20261229-161225. Полные журналы по 210 строк лежат в data/, которую бриф запрещает читать: последовательность событий с таймингами кроме самих строк ASSERT не извлечена. Тайминги из .fails: прогон 185 стартовал 15:39:14, отказы в 15:39:58.538 и 15:40:03.464 (сегмент UiCountdownRestartRegression, начало набора ui); прогон 189 стартовал 16:12:25, отказ в 16:12:31.514, через 6 секунд после старта.

Сопоставление с текущим кодом: формулировки в .fails до переименования проверок задачей T112w-a2 (коммит ebb4c93a, 29.12.2026 21:40; прогоны в 15:39-16:15, то есть до коммита):
- «Повторного рестарта носителя с нуля за 1,5 с» = tools/player/Regression/UiCountdownRestartRegression.cs:138 (сейчас «повторного рестарта нет: за окно контроля 1,5 с носитель вырос не меньше чем на 0,5 с», отказ печатает pos строки 139-142);
- «После R в отсчёте повторного рестарта носителя нет» = UiCountdownRestartRegression.cs:185;
- «видео прошло дальше за 1.2 с» = tools/player/Regression/UiGameScreensRegression.cs:234 (сейчас «видео прошло дальше: за окно контроля 1,2 с от первого роста прирост от 0,5 до 5,0 с»). delta=-0.552s: в окне контроля позиция не выросла, а ушла назад на 0,552 с. Сегмент перед этой проверкой делает window.SwitchAngle(camBefore) на UiGameScreensRegression.cs:117 с комментарием «прежний ракурс для шагов ниже (позиция сохраняется)».

Формат диагностических строк открытия носителя:
- tools/player/Features/CarrierEvents.cs:116-120: RestartDiag("музыка-открыта", "ветка=" + branch + " pendingRestore=" + ... + " pos=" + ...); branch = "open" (строка 47), "restore" (50), "hold" (95).
- CarrierEvents.cs:145-146: RestartDiag("второй-вид-открыт", "clock=" + ... + " файл=" + ...).
- CarrierEvents.cs:205-207: RestartDiag("второй-открыт", ...) относится к подготовленному звуку скорости, не ко второму виду.
- Канал: tools/player/TrackClock.cs:100-121, строки вида «диаг R#<run> dt=<сек> <who> <extra>»; строка, совпадающая с последней, не пишется (TrackClock.cs:7).
- Все имена диагностик: «защита-часов» (TrackClock.cs:201), «продолжение», «музыка-закрыта», «второй-закрыт», «продолжить-откат», «поза-остановки», «музыка-открыта», «второй-вид-открыт», «второй-открыт», «тик-пуск-второго», «тик-пауза-второго», «тик-поправка», «второй-вид-поправка».

## 2. Где уже описано

Вхождений по словам «гонка|быстрых смен|отмотк|зависан|rewind» два:
- specs/player/regression-waits-change.md:26: «Вне изменения: строка «тик-пауза-второго» пишется на каждом тике; гонка двух быстрых смен ракурса; зависание носителя после отмотки на ноль | architecture.md, раздел «Tasks», задачи T112x и T112y».
- knowledge/status/reports/review-t112wa.md:13: разбор ветки Threshold (RegressionChecks.cs:96), упоминание «Для исторической гонки (RestartFromZero без отсчёта, knowledge/status/reports/facts-ui-media-flake.md, раздел 2) защита не слабее…» и вывод «Может ли историческая гонка дать рестарт в первые 0,3 с: не подтвердил».

В T112w-*.md, critic-t112w-*.md, review-t112w[b-d]* таких слов нет.

Что уже пробовали и что решили отложить: T112w-a заменила фиксированные паузы проверок на ожидания факта MediaPositionWait (коммит bb43bfd6), T112w-a2 добавила признаки отката и повторной паузы и переименовала проверки (ebb4c93a); сама гонка и зависание вынесены за рамки изменения явно (regression-waits-change.md:26) и числятся задачей T112y в specs/player/architecture.md:447 (строка непомеченной).

## 3. Код смены ракурса

Число видов: свойство viewCount живёт в tools/player/Features/SecondViewController.cs:34, запись только через SetViewCount (SecondViewController.cs:261-286; установщик ViewCount снят по T112a8, ViewsFeature.cs:115). Писатели SetViewCount:
- Startup/WindowSettingsLoader.cs:68 (appearance.json) и :71 (--views);
- Startup/WindowFlowActions.cs:98 (шаг потока);
- Features/CardViewController.cs:41 внутри SetViewsCount (цели карточки: MainWindow.Flow.Record.cs:175,184);
- регрессии: DuoNoVideoRegression.cs:81,158; DuoPlayStartRegression.cs:138,241; UiPauseVoiceViewsRegression.cs:71; MediaRegression.cs:176; снимки GameScreenShots.cs:145, StartupRecordShots.cs:97.
Пересылки фичи: ViewsFeature.cs:129 (SetViewCount) и :138 (SetViewsCount).

Смена ракурса: ViewsFeature.SwitchAngle, ViewsFeature.cs:162-248. Порядок: guards 164-224; 226 pendingRestore = media.Position (или Zero); 227 pendingResume = !paused; 228 switchingCamera = true; 229 restartClockGuardUtc = DateTime.MinValue; 230-232 смена currentVideoFile, currentCamera, viewCamera; 241 media.Source = new Uri(newPath); 242-245 media.Play() при pendingResume; 247 статус.

Открытие носителя: CarrierEvents.MediaOpened, CarrierEvents.cs:31-122. Ветка restore (48-78): Media.Position = PendingRestore (54), PendingRestore = null (55), SwitchingCamera = false (56), PendingResume сброшен (57-58); на ступени Play зовётся Attempt.ApplyStepToCarrier() (62), вне её Attempt.ResumeOrHold(resume) (66); затем Media.Pause() (72) или Media.Play() (76). Ветка open (79-99): при holdAtZero (ступень Play по ApplyStepToCarrier или экраны PreviewOffer/PreviewDone, 88-92) branch = "hold", Media.Pause() и Media.Position = TimeSpan.Zero (96-97). Второй вид: Media2Opened, CarrierEvents.cs:138-155: Media2Ok = true (140), Media2.Position = Media.Position (144), Pause/Play по Paused (147-154).

Закрытие и перезапуск второго носителя: SetViewCount(1): media2Ok = false, currentVideoFile2 = null, media2.Stop/Close, media2.Source = null (SecondViewController.cs:273-277). SetViewCount(2): ApplySecondViewSource (281); тело 191-253: файл найден: media2Ok = false (235), media2.Pause/Stop/Close (236-238; квирк MediaElement из T106b, комментарий 229-233), media2.Source = new Uri(file2) (239), media2.Play() (240; пуск обязателен даже на паузе: без Play событие открытия не приходит). Ведение второго вида на тиках: UpdateSecondView (89-148); при switchingCamera второй вид ставится на паузу (114-124).

Окно гонки (кандидат 1, смена файла носителя): две быстрые SwitchAngle подряд. Открытие Source в WPF асинхронно, MediaOpened приходит по очереди диспетчера. Второй вызов (строки 226-228) перезаписывает однослотовые pendingRestore/pendingResume до отработки MediaOpened первой смены. Первый MediaOpened съедает pendingRestore второй смены и снимает switchingCamera (54-56); второй MediaOpened находит PendingRestore == null и уходит в ветку open, при holdAtZero получает Pause + Position = Zero (96-97) при pendingResume == true: носитель «открыт, но не идёт», часы попытки идут. Обратная сторона: если Source перезаписан раньше завершения первого открытия, MediaOpened один и restore второй смены проходит; гонка видна, когда событие первого открытия успело встать в очередь.

Окно гонки (кандидат 2, число видов 1 на 2 и обратно): SetViewCount(1) закрывает media2 (Source = null, 273-277), но Media2Opened, уже стоящий в очереди, выполнится без защиты поколения: Media2Ok = true и Play на закрытом носителе (CarrierEvents.cs:140-154). Ср. «тик-пауза-второго» на каждом тике (regression-waits-change.md:26).

Счётчики и защиты:
- SwitchingCamera: пишется ViewsFeature.cs:228, сбрасывается CarrierEvents.cs:56 и :126 (MediaFailed);
- PendingRestore / PendingResume: однослотовые, ViewsFeature.cs:154 и :153, перезапись без очереди;
- RestartClockGuardUtc: ViewsFeature.cs:155, сброс в MinValue при каждой смене ракурса (229);
- MediaGeneration: CarrierState.cs:52, ++ в Attempt/RestartMedia.cs:93, читается в цикле повторов MediaFeature.cs:110-129, шимы AttemptOwnerHost.cs:84,157, RecordCardFeature.cs:112, RecordCardHostBridge.cs:58;
- CardSeq: MainWindow.Card.cs:57 (string), читается карточкой (MainWindow.Flow.Record.cs:191);
- secondViewCorrections: SecondViewController.cs:67, счёт :131, сброс :204;
- MediaEndedCount: CarrierEvents.cs:170.
На самих обработчиках MediaOpened/Media2Opened защиты нет: ни поколение, ни seq там не проверяются (CarrierEvents.cs целиком).

## 4. Код отмотки на ноль

Программная отмотка: замыкание StopPoseRunwayAsync, UiRegression.cs:98-105: debugPanel.SpeedSlider.Value = 1.0; media.Position = TimeSpan.FromSeconds(targetSec); затем WaitFor(() => ClockSeconds() <= targetSec + 0.3, 3 с) и проверка «носитель на X с перед <label>». Паузу не ставит, носитель не перезапускает: это seek позиционного свойства при идущем треке. Вызовы с targetSec = 0.0: UiPauseVoiceViewsRegression.cs:91 («эталонным интервалом позы»), UiPauseContinueRegression.cs:73 и :94. Сегменты получают замыкание параметром: UiRegression.cs:138 (stopPosePause), :143 (pauseContinue), :148 (pauseVoiceViews), :152 (countdownRestart).

Второй путь рестарта с нуля: window.RestartFromZero (MainWindow.Play.cs:216) -> AttemptFeature.RestartFromZero (Attempt/AttemptRestart.cs:142) -> RestartFromZeroCore (AttemptRestart.cs:152); блок носителя Attempt/RestartMedia.cs: media.Source = restartSource (:66), MediaGeneration++ (:93); из регрессий зовёт PreGameHistoryAttemptsRegression.cs:80. В наборе ui случай называется сегментом UiCountdownRestartRegression: «Сначала» (R) во время отсчёта (UiRegression.cs:150-152).

Что происходит с носителем после отмотки: носитель продолжает играть; часы приводит защита GuardRestartClock, диагностика «защита-часов» с clock_было (TrackClock.cs:201).

Ожидания факта из T112w на этом пути: MediaPositionWait.Until, tools/player/Regression/RegressionChecks.cs:95-176; перечисление MediaPositionFactKind (Threshold, FirstGrowth) на :53; перегрузки Until на :102 и :173; опрос 100 мс, предел 8 с, замечает откат (падение больше 0,2 с от максимума) и повторную паузу. Пользователи: UiCountdownRestartRegression.cs:121 и :168 (Threshold 0.5, затем окно контроля 1,5 с с ростом не меньше 0,5, строки 121-142 и 168-188); UiGameScreensRegression.cs:222-234 (FirstGrowth, затем окно 1,2 с).

Состояния «открыт, но не идёт» по коду:
- MediaOk пишется true только в MediaOpened (CarrierEvents.cs:33); MediaFailed (124-136) MediaOk не сбрасывает;
- ветка hold (CarrierEvents.cs:93-98): Pause + Position = Zero при открытом носителе (ступень Play по ApplyStepToCarrier, вне её экраны PreviewOffer/PreviewDone, 88-92);
- ветка restore с resume = false: Pause после восстановления (70-73);
- MediaEnded у видео: FinishPlayback ставит паузу и итог (183);
- switchingCamera остаётся true, если MediaOpened не пришёл (сброс только :56 и :126): UpdateSecondView держит media2 на паузе (SecondViewController.cs:114-124), часы не идут по позиции видео (S19, комментарий CarrierEvents.cs:56);
- прямой сброс MediaOk есть только через GameChecks.SetMediaOk (MainWindow.Media.cs:91), обычный путь его не зовёт.

## 5. Существующие тесты (tests/DanceLab.View.Tests)

- CarrierEventsDiagTests.cs: MediaOpened_WithPendingRestore_ReportsRestoreBranch (:20), MediaOpened_WithHoldAtZero_ReportsHoldBranch (:43), MediaOpened_WithApplyStepHoldAtPlay_ReportsHoldBranch (:66), MediaOpened_WithoutRestoreOrHold_ReportsOpenBranch (:89), MediaOpened_WithRestoreBeforePlay_CallsResumeOrHold (:112), MediaOpened_WithRestoreBeforePlayAndResume_CallsResumeOrHoldWithTrue (:140);
- CarrierEventsTests.cs:126: MediaOpened_SetsOpenFlag;
- SecondViewControllerTests.cs: SetViewCount_SameCount_AppliesLayoutOnly (:17), State_Properties_RoundTrip (:31), UpdateSecondView_OneView_DoesNothing (:46), UpdateSecondView_TwoViews_WritesLabel_AndWaitsForVideo (:60), ApplySecondViewSource_TwoViews_WithCameraFile_ShowsVideoOverSecondScene (:94), ApplySecondViewSource_TwoViews_WithoutCameraFile_ShowsSecondSceneOnly (:133), ApplySecondViewSource_TwoViews_VideoWithoutCameraFile_ShowsSecondSceneOnly (:150), UpdateSecondView_TwoParts_NarrowScenePanel_LimitsHeightAndShrinksWidth (:203);
- ViewsFeatureTests.ViewsCount.cs: SetViewsCount_SameCount_KeepsLayout_SavesAppearance (:14), AngleAvailable_MirrorsSwitchAngleGuards (:36); SwitchAngle упоминается также в ViewsFeatureTests.Labels.cs и FlowCoordinatorPauseScreensFamilyTests.cs;
- рестарт с нуля (юнит, носитель закрыт охранами): AttemptRestartTests.cs: RestartFromZero_InPreview_IsQuiet (:66), RestartFromZero_DoesNotWriteStep (:76), RestartFromZeroCore_DuringCountdown_RestartsFullCountdown (:101), RestartFromZeroCore_ViaStartGate_WaitsStartPose (:113), RestartFromZeroCore_Regress_WritesDiagLine (:140); AttemptStepTests.cs:81: RestartFromZero_DoesNotWriteStep.

Теста с двумя быстрыми SwitchAngle подряд нет; теста отмотки на ноль с ожиданием роста нет (Position = TimeSpan.Zero в тестах не вызывается, прямой seek есть только в прогонных регрессиях: DuoNoVideoRegression.cs:209, PreGameHistoryAttemptsRegression.cs:97,113).

## 6. Размеры файлов (locfile, первое число, строк кода)

- tools/player/Features/ViewsFeature.cs: 186
- tools/player/Features/CarrierEvents.cs: 170
- tools/player/Features/SecondViewController.cs: 192
- tools/player/Regression/UiRegression.cs: 189
- tools/player/Regression/UiCountdownRestartRegression.cs: 163
- tools/player/Regression/UiGameScreensRegression.cs: 192
- tools/player/Regression/RegressionChecks.cs (файл ожиданий): 120

Предел 200 на файл не превышен нигде. Пометодных чисел locfile не даёт (счёт файловый); оценка по диапазонам строк: SwitchAngle (ViewsFeature.cs:162-248) около 60, MediaOpened (CarrierEvents.cs:31-122) около 70, ApplySecondViewSource (SecondViewController.cs:191-253) около 50, SetViewCount (261-286) около 20; против предела 80 на метод превышений не видно.

## Отдельно: что не подтвердилось

- Полные журналы прогонов (по 210 строк) лежат в data\preview\sessions\20261229-153914 и 20261229-161225; бриф запрещает читать data/sessions, поэтому последовательность событий вокруг отказов кроме строк ASSERT не извлечена.
- 185_ui.start и 189_ui.start пустые (0 байт): содержимого нет.
- Точной строки «Повторного рестарта носителя с нуля за 1,5 с» нет ни в HEAD, ни в истории git (git log --all -S); прогоны собраны на коде до переименования T112w-a2, старая формулировка этой проверки в коммитах не сохранилась (по второй строке «видео прошло дальше за 1.2» нашёлся только ebb4c93a).
- Какое именно событие в прогоне 185 дало pos=0.000 (hold-ветка или неготовность открытия): без полного журнала не подтвердил; код даёт два механизма (hold, CarrierEvents.cs:93-98, и откат позиции при повторном MediaOpened).
- Двух быстрых смен ракурса подряд в коде сегментов набора ui не нашёл: в UiGameScreensRegression один SwitchAngle (:117). Где в прогоне 189 возникает вторая быстрая смена, по коду не подтвердил; кандидат остаётся гонкой MediaOpened в очереди диспетчера.
- Пометодные числа строк: locfile считает по файлам, пометодной оценки в нём нет.
