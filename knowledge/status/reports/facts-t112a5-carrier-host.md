# Факты: T112a5, поверхности ICarrierEventsHost и ISensorSessionHost (состав и имена)

Статус: готово

## Вопрос 1: состав ICarrierEventsHost (tools/player/Features/ICarrierEventsHost.cs)

1. Всего 43 члена: 34 свойства и 9 методов. Интерфейс объявлен на строках 13-67.
2. Свойства (тип, строка): MediaElement media, media2 (16); MediaElement speedMedia (17); GhostCanvas secondGhost (18); bool mediaOk (21, только set); bool media2Ok (22); bool videoOk (23); double speedFactor (24); UiMode uiMode (25); string? currentVideoFile, currentVideoFile2 (26); TimeSpan? pendingRestore (29); bool pendingResume (30); bool switchingCamera (31, только set); Stage stage (32); PreGameScreen CurrentScreen (33); bool paused (34); int viewCount (35); SessionJournal? journal (38); bool PauseCameraOpen, PauseViewsOpen (39); int mediaEndedCount (42); double musicEndSeconds, bool musicEnded (43, только set); StopwatchLike musicTailClock (44); bool speedSoundOpened (47, set); int speedSoundRetries (48, set); int speedMediaOpenedCount (49); int speedMediaFailedCount (50); string? speedSoundFailMessage (51, set); string? speedSoundFailedFile (52); double speedSoundFailedStep (53, set); string? speedSoundFile (54); double speedSoundStep (55).
3. Методы: void ShowSecondSceneLayers (18); SetStatus (59); RestartDiag (60); UpdatePlayButton (61); double ClockSeconds (62); ClosePauseCameraScreens (63); PauseScreensClosedByWindow (64); FinishPlayback (65); ApplySpeedSound (66).
4. Имен в camelCase: 31, все свойства, кроме CurrentScreen, PauseCameraOpen, PauseViewsOpen (список и новые имена в вопросе 8).

## Вопрос 2: потребители и реализации

1. Потребитель один: Features/CarrierEvents.cs:19 (поле host) и :25 (параметр конструктора CarrierEvents(ICarrierEventsHost host, Func<IAttemptActions> attempt)). Других приёмок интерфейса нет (grep по tools/player, tests, src).
2. Рабочая реализация одна: CarrierWindowHost.cs:14, переходник MainWindow -> CarrierEvents; вторая реализация только заглушка StubCarrierEventsHost (tests/DanceLab.View.Tests/CarrierEventsTests.cs:17).
3. Пересылки CarrierWindowHost.cs:26-68, по строке на член. Прямо в члены и методы окна: media, media2, speedMedia (26-28), secondGhost (29), ShowSecondSceneLayers (30), speedFactor (34), stage (41), CurrentScreen (42, window.preGame.CurrentScreen), paused (43), viewCount (44, window.viewsFeature.ViewCount), journal (45), PauseCameraOpen и PauseViewsOpen (46-47, window.game), SetStatus (61), RestartDiag (62), UpdatePlayButton (63), ClockSeconds (64), ClosePauseCameraScreens (65), PauseScreensClosedByWindow (66), FinishPlayback (67), ApplySpeedSound (68).
4. Через состояние окна window.carrierState: mediaOk (31), media2Ok (32), videoOk (33), currentVideoFile (36), currentVideoFile2 (37), pendingRestore (38), pendingResume (39), switchingCamera (40), mediaEndedCount (48), musicEndSeconds (49), musicTailClock (50), musicEnded (51), speedSoundOpened (52), speedSoundRetries (53), speedMediaOpenedCount (54), speedMediaFailedCount (55), speedSoundFailMessage (56), speedSoundFailedFile (57), speedSoundFailedStep (58), speedSoundFile (59), speedSoundStep (60); отдельно uiMode (35) в window.settingsState.UiMode.

## Вопрос 3: читатели и вызывающие в tools/player (без Regression и Shots)

1. Все 91 обращение к членам живёт в одном файле: Features/CarrierEvents.cs (строки 33-220). Regression и Shots: ноль обращений, интерфейс там не упоминается (grep ICarrierEventsHost пуст по обеим папкам).
2. Использования по членам (строки CarrierEvents.cs): media 34, 37, 54, 72, 76, 96, 97, 105, 120, 144, 176; media2 105, 108, 112, 141, 144, 149, 153, 163; speedMedia 195 (два), 204; secondGhost 164; mediaOk 33; media2Ok 101, 140, 159; videoOk 37, 101, 171; speedFactor 34, 141, 178; uiMode 39; currentVideoFile 41; currentVideoFile2 146; pendingRestore 46, 48, 54, 55; pendingResume 57, 58; switchingCamera 56, 126; stage 60, 88, 90; CurrentScreen 91, 92; paused 106, 147; viewCount 101; journal 127; PauseCameraOpen 128; PauseViewsOpen 128; mediaEndedCount 170; musicEndSeconds 176; musicEnded 179; musicTailClock 177, 178; speedSoundOpened 191; speedSoundRetries 192; speedMediaOpenedCount 193; speedMediaFailedCount 213; speedSoundFailMessage 194, 218; speedSoundFailedFile 196 (два), 198, 216; speedSoundFailedStep 217; speedSoundFile 201, 216; speedSoundStep 203, 207, 217; ShowSecondSceneLayers 165; SetStatus 39, 135, 160, 219; RestartDiag 116, 145, 205; UpdatePlayButton 121; ClockSeconds 145, 203, 205; ClosePauseCameraScreens 129; PauseScreensClosedByWindow 132; FinishPlayback 183; ApplySpeedSound 220.

## Вопрос 4: мёртвые члены

1. Мёртвых нет: все 43 члена читаются или зовутся в Features/CarrierEvents.cs хотя бы один раз (карта в вопросе 3); читателей, кроме потребителя CarrierEvents, у интерфейса нет.

## Вопрос 5: заглушка в тестах

1. StubCarrierEventsHost: tests/DanceLab.View.Tests/CarrierEventsTests.cs:17-121 (105 строк), реализует все 43 члена (методы 70-82, свойства 85-120), плюс журналы Calls и DiagCalls (19, 22) и поля состояния с суффиксом Value (25-58).
2. Прямые обращения тестов к членам интерфейса: host.secondGhost (CarrierEventsTests.cs:218), host.media2 (220).
3. Проверки через поля состояния (член, файл:строка): mediaOk (MediaOkValue, 137), speedFactor (SpeedFactorValue и MediaValue.SpeedRatio, 138), videoOk (VideoOkValue, 161 и 178), switchingCamera (SwitchingCameraValue, 152), PauseCameraOpen (PauseCameraOpenValue, 147), mediaEndedCount (MediaEndedCountValue, 169 и 183), musicEnded (MusicEndedValue, 170 и 185), speedMediaFailedCount (SpeedMediaFailedCountValue, 196), speedSoundFailedFile (SpeedSoundFailedFileValue, 197), speedSoundFailedStep (SpeedSoundFailedStepValue, 198), speedSoundFailMessage (SpeedSoundFailMessageValue, 199); вызовы методов проверяются журналом Calls: SetStatus (155, 200), RestartDiag (139), UpdatePlayButton (140), ClosePauseCameraScreens (153), PauseScreensClosedByWindow (154), FinishPlayback (171, 184), ApplySpeedSound (201), ShowSecondSceneLayers (219).
4. Другой тест, читающий заглушку: CarrierEventsDiagTests.cs, поля pendingRestore (PendingRestoreValue, 22, 132, 161), pendingResume (PendingResumeValue, 162), stage (StageValue, 45, 68), RestartDiag (DiagCalls, 31, 54, 77, 100, 127, 156).
5. Члены, которых тесты не касаются: media2Ok, currentVideoFile, currentVideoFile2, paused, viewCount, journal, PauseViewsOpen, musicEndSeconds, musicTailClock, speedSoundOpened, speedSoundRetries, speedMediaOpenedCount, speedSoundFile, speedSoundStep, uiMode.

## Вопрос 6: дубли имён в других поверхностях окна

1. journal: ICarrierEventsHost.cs:38 и Features/ISensorSessionHost.cs:30.
2. SetStatus: ICarrierEventsHost.cs:59 и ISensorSessionHost.cs:36, Attempt/IRestartOwner.cs:50, Features/SessionRecorder.cs:18 (ISessionRecorderHost), Features/IRecordCardActions.cs:42.
3. RestartDiag: ICarrierEventsHost.cs:60 и Features/IViewsHost.cs:18, Attempt/IAttemptHost.cs:22, Attempt/IRestartOwner.cs:49, Features/MediaHost.cs:21 (IMediaHost), Features/AttemptStopPoseOps.cs:44.
4. ClockSeconds: ICarrierEventsHost.cs:62 и Features/MediaHost.cs:17 (IMediaHost), Features/IRecordCardHost.cs:100, Attempt/IAttemptHost.cs:23, Attempt/IRestartOwner.cs:63, Features/AttemptStopPoseOps.cs:38, Features/DuoAttemptRunner.cs:36.
5. ShowSecondSceneLayers: ICarrierEventsHost.cs:18 и Features/IViewsHost.cs:26.
6. PauseCameraOpen: ICarrierEventsHost.cs:39 и Features/EdgePagerDriver.cs:42 (IEdgePagerHost), Features/GestureTargetScanner.cs:29 (IGestureScanHost), Attempt/IAttemptView.cs:43.
7. PauseViewsOpen: ICarrierEventsHost.cs:39 и EdgePagerDriver.cs:44, GestureTargetScanner.cs:25, Attempt/IAttemptView.cs:46.
8. CurrentScreen: ICarrierEventsHost.cs:33 и Features/GesturePosePicker.cs:22 (IGesturePoseHost), Features/VoiceGate.cs:24 (IVoiceGateHost), Features/ScreenPaging.cs:17, RecordCardState.cs:22, Login/ILoginView.cs:25, Features/ITutorialView.cs:20, SceneSetup/ISceneSetupView.cs:58, Features/ISceneCheckView.cs:17, RecordsLibrary.cs:20.
9. Остальные camelCase-имена в точном написании больше нигде не объявлены; в IMediaHost (Features/MediaHost.cs:15) живут PascalCase-варианты того же смысла: MediaOk (41), VideoOk (42), MusicEnded (43), Media2Ok (44), ViewCount (45), SpeedFactor (48), Media2 (49), SpeedMedia (50), SpeedSoundFile (54), SpeedSoundStep (55), SpeedSoundOpened (56), SpeedSoundFailedFile (57), SpeedSoundFailedStep (58), SpeedSoundFailMessage (59), SpeedSoundRetries (62). После переименования ICarrierEventsHost эти имена совпадут с IMediaHost по написанию.

## Вопрос 7: ISensorSessionHost, имена в camelCase

1. Одиннадцать членов (tools/player/Features/ISensorSessionHost.cs): modeBox (17), trackerBox (18), sensorButton (19), views (20), sceneView (21), sceneMode (26), session (27), opts (29), journal (30), sessionRecorder (31), lastSensorFrameUtc (32).
2. Реализация: MainWindow.Capture.cs:263-274, по строке на член. Заглушка StubSensorSessionHost: SensorSessionControllerTests.cs:46, члены 73-85.
3. Чтение и запись (Features/SensorSessionController.cs, если не сказано иное): modeBox 39; trackerBox 137, 202, 209, 241; sensorButton 138, 175, 194, 203, 210, 234, 242; views 46; sceneView 47; sceneMode 40, 45, 196; session 119, 172, 179, 213, 214 и AttemptSessionWatchdog.cs:55, 63; opts 50, 149, 150 (четыре обращения в строке), 183 (два), 198 и AttemptSessionWatchdog.cs:56; journal 183, 189; sessionRecorder 189; lastSensorFrameUtc 182; тесты читают host.session (SensorSessionControllerTests.cs:173, 210) и пишут поле OptsValue (204).
4. Не путать: host.session в Features/SessionRecorder.cs:34 и в SessionRecorderTests.cs:50, 68, 79 принадлежит другому интерфейсу ISessionRecorderHost (SessionRecorder.cs:16) и в правку ISensorSessionHost не входит.

## Вопрос 8: новые имена по правилу PascalCase (architecture.md:265) и цена правки

1. ICarrierEventsHost, 31 имя; цена = объявление + пересылка CarrierWindowHost + член заглушки + обращения в CarrierEvents.cs. media -> Media, 14; media2 -> Media2, 11; speedMedia -> SpeedMedia, 6; secondGhost -> SecondGhost, 4; mediaOk -> MediaOk, 4; media2Ok -> Media2Ok, 6; videoOk -> VideoOk, 6; speedFactor -> SpeedFactor, 6; uiMode -> UiMode, 4; currentVideoFile -> CurrentVideoFile, 4; currentVideoFile2 -> CurrentVideoFile2, 4; pendingRestore -> PendingRestore, 7; pendingResume -> PendingResume, 5; switchingCamera -> SwitchingCamera, 5; stage -> Stage, 6; paused -> Paused, 5; viewCount -> ViewCount, 4; journal -> Journal, 4; mediaEndedCount -> MediaEndedCount, 4; musicEndSeconds -> MusicEndSeconds, 4; musicEnded -> MusicEnded, 4; musicTailClock -> MusicTailClock, 5; speedSoundOpened -> SpeedSoundOpened, 4; speedSoundRetries -> SpeedSoundRetries, 4; speedMediaOpenedCount -> SpeedMediaOpenedCount, 4; speedMediaFailedCount -> SpeedMediaFailedCount, 4; speedSoundFailMessage -> SpeedSoundFailMessage, 5; speedSoundFailedFile -> SpeedSoundFailedFile, 7; speedSoundFailedStep -> SpeedSoundFailedStep, 4; speedSoundFile -> SpeedSoundFile, 5; speedSoundStep -> SpeedSoundStep, 6.
2. Итого ICarrierEventsHost: 165 мест (93 базовых + 72 обращения).
3. ISensorSessionHost, 11 имён; цена = объявление + строка MainWindow.Capture.cs + член заглушки + обращения. modeBox -> ModeBox, 4; trackerBox -> TrackerBox, 7; sensorButton -> SensorButton, 10; views -> Views, 4; sceneView -> SceneView, 4; sceneMode -> SceneMode, 6; session -> Session, 12; opts -> Opts, 13; journal -> Journal, 5; sessionRecorder -> SessionRecorder, 4; lastSensorFrameUtc -> LastSensorFrameUtc, 4.
4. Итого ISensorSessionHost: 73 места (33 базовых + 40 обращений).

## Не подтвердил и расхождения с брифом

1. Список нарушений в брифе и arch-critic-t109.md:33 (запах 5) неполон: там названы 4 имени в ICarrierEventsHost и 2 в ISensorSessionHost, фактически членов в camelCase 31 и 11.
2. Счёт 41 член ICarrierEventsHost (arch-critic-t109.md:29) с текущим файлом не сходится: сейчас 43, а 41 минус 5 снятых T112a1 плюс 1 добавленная T112a8 давало бы 37; история добавок сверх этих задач не изучалась.
3. Мёртвых членов не нашлось: для сужения по остатку (arch-critic-t109.md:53) мёртвый резерв пуст, весь состав читает единственный потребитель CarrierEvents.
4. Конфликты новых PascalCase-имён с локальными переменными в телах CarrierEvents.cs и SensorSessionController.cs не проверялись (вне объёма брифа).

## Заметки

1. Regression и Shots интерфейс не трогают: отдельный столбец нулевой по всем 43 членам, сужение и переименование проверок там не требуют.
2. Поля заглушек с суффиксом Value (например, OptsValue, SensorSessionControllerTests.cs:204) переименовывать не нужно: это собственные поля заглушек, а не члены интерфейсов.
