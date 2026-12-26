# T111f12: карта значения скорости воспроизведения

Дата: 2026-12-26. Разведка по брифу .pm/briefs/audit/explore-t111f12-speed.md.

## 1. Где живёт значение скорости: записи и чтения по именам

### Ползок SpeedSlider (отладочная панель)
- создание: Min 0.2, Max 2.0, шаг 0.1, старт 1.0: tools/player/DebugPanelView.cs:64 (запись, инициализация)
- свойство SpeedSlider: tools/player/DebugPanelView.cs:190 (чтение)
- подписка ValueChanged на window.OnSpeedChanged: tools/player/Startup/WindowChromeSetup.cs:50
- старт --speed: значение ставится до подписки, обработчик досзывается если не 1.0: tools/player/Startup/WindowChromeSetup.cs:58-64; запись _speedSlider.Value: tools/player/DebugPanelView.cs:145-148
- шов IRecordCardHost.SpeedSlider: tools/player/Features/IRecordCardHost.cs:72, реализация tools/player/MainWindow.Card.cs:70; читает RecordCardSpeed.cs:67
- запись Value = target в StepSpeed: tools/player/MainWindow.Flow.Record.cs:244 (голос «медленнее/быстрее»)
- запись Value = value в SetSpeed: tools/player/MainWindow.Flow.Record.cs:250 (действие Speed: и «обычная скорость»)
- единственное чтение значения: tools/player/Features/RecordCardSpeed.cs:80
- записи из регрессий: см. часть 6

### Состояние carrierState.SpeedFactor (долговременное хранилище)
- объявление, умолчание 1.0: tools/player/Features/CarrierState.cs:55
- свойство окна speedFactor (get/set на carrierState): tools/player/MainWindow.Input.cs:245
- шов IRecordCardHost.SpeedFactor: tools/player/Features/IRecordCardHost.cs:56, реализация tools/player/MainWindow.Card.cs:54
- единственная запись значения: speedFactor = v: tools/player/Features/RecordCardSpeed.cs:91 (в OnSpeedChanged)
- переустановка подсветки из хранилища: tools/player/Features/RecordCardFeature.cs:159, tools/player/MainWindow.ModeView.cs:94 (чтение)
- media.SpeedRatio при открытии носителя: tools/player/Features/CarrierEvents.cs:87, 184 (чтение)
- MusicTailClock.SetRate(owner.SpeedFactor) при продолжении: tools/player/Attempt/CarrierOps.cs:62; шов IPlaybackOwner.SpeedFactor: tools/player/Attempt/IPlaybackOwner.cs:20, реализация tools/player/Features/AttemptOwnerHost.cs:130
- граница защиты часов при перезапуске: tools/player/TrackClock.cs:168; шов ITrackClockHost: реализация tools/player/MainWindow.Startup.cs:233
- RecomputeIntervals(track, speedFactor): tools/player/Attempt/StopPoseWatcher.cs:82-86, вызов tools/player/Features/AttemptStopPoseOps.cs:163; шов IAttemptStopPoseHost: tools/player/Features/AttemptOpsHost.cs:143
- HUD и флаги: tools/player/Features/AttemptHudOps.cs:69, 110; шов IAttemptHudHost: tools/player/Features/AttemptOpsHost.cs:185
- строки журнала попытки и показа: tools/player/Features/HistoryFeature.cs:249, tools/player/Features/PreviewFlow.cs:144; шов IHistoryHost.SpeedFactor: tools/player/Features/IHistoryHost.cs:50, реализация tools/player/MainWindow.Advisor.cs:83
- ступень подготовленного звука: tools/player/Features/SpeedSoundController.cs:202-213, 243; шов IMediaHost.SpeedFactor: tools/player/Features/MediaHost.cs:48, реализация tools/player/MainWindow.Media.cs:72
- шов ICarrierEventsHost.speedFactor: tools/player/Features/CarrierEvents.cs:27, реализация tools/player/CarrierWindowHost.cs:33

### shownSpeed (подсветка карточки)
- поле: tools/player/RecordCardState.cs:63-64 (вне ступеней null); наружу ShownSpeed: там же 94-95
- запись в SetSpeed: tools/player/RecordCardState.cs:137-139; чтение при сборке ряда: tools/player/PreGameChrome.Card.cs:199-200, 107; выделение кнопки: tools/player/RecordSpeedBand.cs:43-47

## 2. Цепочка от смены скорости до её действия
1. ValueChanged ползка: подписка tools/player/Startup/WindowChromeSetup.cs:50 на window.OnSpeedChanged.
2. tools/player/MainWindow.Card.cs:39: OnSpeedChanged пересылает recordCard.OnSpeedChanged.
3. tools/player/Features/RecordCardFeature.cs:211: обёртка зовёт speed.OnSpeedChanged() (RecordCardSpeed).
4. tools/player/Features/RecordCardSpeed.cs:78-119, тело OnSpeedChanged:
   - 80: чтение speedSlider.Value, округление до 0.1, зажим 0.2..2.0 (81-89);
   - 91: запись speedFactor (единственное место записи значения);
   - 92: подпись speedValue «x1.0» (шов SpeedValue: IRecordCardHost.cs:43, MainWindow.Card.cs:43, DebugPanelView.cs:65, 191);
   - 93: game.SetSpeed(v): подсветка сегментов нижней полосы;
   - 94: preGame.SetSpeed(v): подсветка ряда «Скорость» карточки;
   - 97, 100: media.SpeedRatio = v и media2.SpeedRatio = v при двух видах;
   - 104: host.FallbackClock.SetRate(v): резервные часы;
   - 105-109: если музыка кончилась, host.MusicTailClock.SetRate(carrierHalted ? 0 : v);
   - 111: сброс restartClockGuardUtc (линия защиты часов считается от новой скорости);
   - 115: RecomputeStopPoseIntervals (пороги позы масштабируются скоростью);
   - 116: ApplySpeedSound: применить или снять звук ступени.
5. game.SetSpeed: tools/player/GameChrome.cs:243 пересылает bottomBand.SetSpeed; подсветка tools/player/BottomBand.cs:182-188 (допуск 0.01).
6. preGame.SetSpeed: tools/player/PreGameChrome.Card.cs:68 пересылает recordCardState.SetSpeed (tools/player/RecordCardState.cs:137-144).
7. Звук скорости: ApplySpeedSound: tools/player/Features/MediaFeature.cs:152 к SpeedSoundController.ApplySpeedSound (tools/player/Features/SpeedSoundController.cs:48); ступень и файл вариантов: SpeedSoundStep (там же 202-213); тик и поправка позиции speedMedia: 145-197; события speedMedia: tools/player/Startup/WindowChromeSetup.cs:97-98. Во время попытки speedMedia: Attempt/AttemptPlayback.cs:36-60, Attempt/AttemptRestart.cs:34-95, 269, Attempt/AttemptFinalizer.cs:18-65, Attempt/CarrierOps.cs:16-86, Attempt/RestartMedia.cs:17-81.
8. При старте попытки значение читается из carrierState.SpeedFactor через швы (часть 1): часы, стоп-поза, HUD, журнал.
9. Смена режима окна переустанавливает подсветку: tools/player/MainWindow.ModeView.cs:94.
10. Открытие носителей ставит SpeedRatio из speedFactor заново: tools/player/Features/CarrierEvents.cs:87 (MediaOpened), 184 (Media2Opened).

## 3. Ступени и подсветка
- таблица ступеней «0,5×» 0.5, «1×» 1.0, «1,5×» 1.5, «2×» 2.0: tools/player/SpeedStepTable.cs:16-22
- фасад GameChrome.SpeedSteps: tools/player/GameChrome.cs:28-29; фасад GameChrome.SetSpeed: tools/player/GameChrome.cs:243
- сегменты скорости нижней полосы (BottomBand), цель Targets.Speed(speed): tools/player/BottomBand.cs:136-145; подсветка SetSpeed: 182-188
- ступени карточки PreGameTargetTables.RecordSpeedSteps: tools/player/PreGameTargetTables.cs:31
- построение ряда RecordSpeedBand.Items: tools/player/RecordSpeedBand.cs:24-31; подсветка Highlight: 43-47
- сборка ряда и кнопки ступеней карточки: tools/player/PreGameChrome.Card.cs:105-113
- подсветка при сборке карточки (preGame.SetSpeed из фичи): tools/player/Features/RecordCardFeature.cs:159
- карточка помнит свою скорость: shownSpeed: tools/player/RecordCardState.cs:63-64, 137-144

## 4. Действия таблицы переходов
- члены узла StepSpeed(int), SetSpeed(double): tools/player/MainWindow.Flow.Record.cs:70, 73
- регистрация SpeedDown: node.StepSpeed(-1), голос «медленнее»: tools/player/MainWindow.Flow.Record.cs:179
- регистрация SpeedUp: node.StepSpeed(1), голос «быстрее»: tools/player/MainWindow.Flow.Record.cs:180
- регистрация SpeedNormal: node.SetSpeed(1.0), голос «обычная скорость»: tools/player/MainWindow.Flow.Record.cs:181
- регистрация SpeedPrefix: node.SetSpeed(Targets.SpeedValue(step)): действие ступени Speed:<значение>: tools/player/MainWindow.Flow.Record.cs:182
- тело StepSpeed: ближайшая ступень среди GameChrome.SpeedSteps, запись в ползок: tools/player/MainWindow.Flow.Record.cs:221-246 (запись на 244)
- тело SetSpeed: запись в ползок: tools/player/MainWindow.Flow.Record.cs:250
- строки таблицы Press Speed:<значение> на WaitStartPose, Countdown, Playing, Preview: specs/player/play-states.md:147, 154, 167, 181
- контракт действия Speed: запись в debugPanel.SpeedSlider.Value: specs/player/play-states.md:272; задача T111f11: specs/player/play-states.md:361
- S92 голосовые ступени, на паузе не действуют: specs/player/voice-menu.md:39; маршрутизация голоса и кнопок: specs/player/voice-menu.md:166

## 5. Поверхности (швы) про скорость
- IAttemptView: void SetSpeed(double): tools/player/Attempt/IAttemptView.cs:61; зовёт Attempt/HudTexts.cs:68
- IRecordCardGameView: void SetSpeed(double): tools/player/Features/IRecordCardGameView.cs:43; реализация GameChrome.cs:243
- IRecordCardView: void SetSpeed(double): tools/player/Features/IRecordCardView.cs:43; реализация PreGameChrome.Card.cs:68
- IRecordCardHost: SpeedFactor {get;set;}: Features/IRecordCardHost.cs:56; Slider SpeedSlider: 72; TextBlock SpeedValue: 43; MediaElement SpeedMedia: реализация MainWindow.Card.cs:73; FallbackClock/MusicTailClock: MainWindow.Card.cs:86-87, 129-132
- IPlaybackOwner: double SpeedFactor: Attempt/IPlaybackOwner.cs:20; MusicTailClock (IAttemptClock.SetRate): Attempt/IPlaybackOwner.cs:38, Attempt/IAttemptClock.cs:12; StopwatchLike.SetRate: tools/player/StopwatchLike.cs:21
- ITrackClockHost: double SpeedFactor: реализация MainWindow.Startup.cs:233
- ICarrierEventsHost: double speedFactor: Features/CarrierEvents.cs:27
- IAttemptHudHost: double SpeedFactor: Features/AttemptOpsHost.cs:185
- IAttemptStopPoseHost: double SpeedFactor: Features/AttemptOpsHost.cs:143
- IHistoryHost: double SpeedFactor: Features/IHistoryHost.cs:50
- IMediaHost: double SpeedFactor: Features/MediaHost.cs:48; SetTailClockRate(double): MainWindow.Media.cs:52
- IGameChecks: членов про скорость нет (git grep -i speed по файлу пуст)

## 6. Регрессии с окном (папка Shots: совпадений не найдено)
- DuoNoVideoRegression.cs:136: пишет Value = 1.0
- MediaPlaybackRegression.cs:70, 84: пишет 2.0, затем 1.0
- MediaRegression.cs:130, 156: пишет 0.5, затем 1.0
- MusicPlaybackRegression.cs:106, 131: пишет 0.5, затем 1.0
- MusicSpeedGuardRegression.cs:96, 105, 122, 132: пишет 0.7, 1.0, 0.5, 1.0
- MusicStageHalfRegression.cs:40, 129: пишет 0.5, 2.0
- PreGameHistoryAttemptsRegression.cs:66-73: читает window.speedFactor против журнала
- PreGamePlaybackRegression.cs:65-75: фикстура «быстрее» на паузе, читает speedFactor, проверяет что не меняется
- PreGameVoiceSpeedAngleRegression.cs:45-87: голос «быстрее/медленнее/обычная скорость», ждёт speedFactor 1.5, 1.0, 0.5, 1.0
- UiCountdownRestartRegression.cs:75: пишет 1.5
- UiGameScreensRegression.cs:223-225: читает speedFactor == 1.5 в игре
- UiPauseContinueRegression.cs:76, 97, 136: пишет 1.5, читает speedFactor для ожидания
- UiPauseVoiceViewsRegression.cs:101: пишет 1.5
- UiRegression.cs:99, 223-225: пишет 1.0, читает speedFactor == 1.5 в отладке
- UiStartRegression.cs:50-55: пишет 1.5, читает speedFactor == 1.5
- UiStopPosePauseRegression.cs:53, 113: пишет 1.5

## 7. Тесты без окна (tests/DanceLab.View.Tests)
- RecordCardSpeedTests.cs:20-21, 35-36, 48-49, 64-65, 79-80, 93-94, 102-103, 114: ставит host.SpeedSliderValue.Value и зовёт RecordCardSpeed.OnSpeedChanged: зажим 0.2/2.0, округление, запись speedFactor, SetSpeed видов, SpeedRatio, часы; фейки: RecordCardSpeedTests.Fakes.cs:29, 38, 104, 141
- FlowPreGameActionsTests.Record.cs:75-81: таблица: цель Speed(1.5) даёт SetSpeed:1.5, порядок SetSpeed/StepSpeed голосовых целей; заглушка узла: FlowPreGameActionsStubNode.Record.cs:31-32
- RecordCardStateTests.cs:74-87, 119: SetSpeed запоминает скорость и подсвечивает ступень; на чужом экране только запоминание
- BottomBandTests.cs:79, 148: SetSpeed подсвечивает сегмент; сегменты несут Press цели Targets.Speed(ступени)
- GameBandsWiringTests.cs:59 и GameChromeCommandsTests.cs:112: цели сегментов равны ступеням GameChrome.SpeedSteps
- AttemptHudOpsTests.cs:117: HUD получает «SetSpeed 1.0»
- RecordCardFeatureTests.Navigation.cs:55-56 и RecordCardFeatureTests.Open.cs:32: переходы и открытие карточки завершаются SetSpeed 1.0
- заглушки SetSpeed: RecordCardFeatureTests.Stubs.cs:32, 42; RecordCardLoaderTests.Fakes.cs:51; RecordCardStartTests.Fakes.cs:191; StubAttemptView.cs:47-50
- раскладка: LayoutBandFixTests.RecordCard.cs:111; LayoutBandTests.RecordCardScreens.cs:166; LayoutFitsCatalogData.cs:66, 82: chrome.SetSpeed(1.0) перед сборкой
- DebugPanelViewTests.cs:62, 79, 131: ползок панели: 1.0, ApplyStartValues 1.5, место в иерархии

## 8. Число строк кода (node .pm/locfile.cjs, предел 200)
DebugPanelView 156, Startup/WindowChromeSetup 65, MainWindow 171, MainWindow.Card 118, MainWindow.Input 130, MainWindow.Flow.Record 152, MainWindow.Media 69, MainWindow.ModeView 73, MainWindow.Play 153, MainWindow.Startup 166, MainWindow.Advisor 45, GameChrome 189, SpeedStepTable 13, BottomBand 128, PreGameChrome.Card 137, RecordCardState 180, RecordSpeedBand 29, PreGameTargetTables 20, CarrierWindowHost 59, TrackClock 106, StopwatchLike 24, Startup/WindowViewParts 75, Features: RecordCardFeature 137, RecordCardSpeed 94, CarrierState 34, CarrierEvents 199, RecordCardStart 94, RecordCardLoader 153, RecordCardHostBridge 77, MediaFeature 104, MediaHost 49, SpeedSoundController 182, AttemptHudOps 77, AttemptOpsHost 158, AttemptOwnerHost 166, AttemptStopPoseOps 96, HistoryFeature 195, PreviewFlow 108, IRecordCardHost 84, IRecordCardView 37, IRecordCardGameView 37, IHistoryHost 26, Attempt: CarrierOps 67, IPlaybackOwner 30, StopPoseWatcher 104, HudTexts 75, IAttemptView 56, AttemptPlayback 138, AttemptRestart 193, AttemptFinalizer 70, RestartMedia 70, IAttemptClock 8, Regression: PreGameVoiceSpeedAngle 190, PreGamePlayback 133, MusicSpeedGuard 104, тесты: RecordCardSpeedTests 109, FlowPreGameActionsTests.Record 67, RecordCardStateTests 141, BottomBandTests 129. Предел не превышен нигде (максимум CarrierEvents.cs 199).

## Подтверждено
- Действия таблицы (StepSpeed, SetSpeed, ступень Speed:) пишут значение только в ползок: MainWindow.Flow.Record.cs:244, 250; контракт совпадает со спекой play-states.md:272.
- Единственное место записи carrierState.SpeedFactor: OnSpeedChanged (RecordCardSpeed.cs:91); вход: событие ValueChanged ползка (WindowChromeSetup.cs:50).
- Разнос значения по частям из OnSpeedChanged: подпись speedValue, подсветка нижней полосы и карточки, SpeedRatio media/media2, резервные часы, часы хвоста музыки, сброс защиты часов, интервалы стоп-позы, звук ступени (RecordCardSpeed.cs:80-118).
- Остальной код читает скорость через швы: открытие носителей (CarrierEvents.cs:87, 184), продолжение после конца музыки (CarrierOps.cs:62), часы трека (TrackClock.cs:168), стоп-поза (StopPoseWatcher.cs:82-86), HUD (AttemptHudOps.cs:69, 110), журнал (HistoryFeature.cs:249, PreviewFlow.cs:144), звук (SpeedSoundController.cs:202-213, 243).
- Ступени: один источник SpeedStepTable.cs:16-22 через фасад GameChrome.cs:28-29; сегменты нижней полосы несут Press цели Speed:<значение> (BottomBand.cs:141-142); карточка помнит скорость отдельно в shownSpeed (RecordCardState.cs:63-64, 137-144).
- Регрессии и тесты зависят от ползка: 16 файлов Regression пишут или читают SpeedSlider/speedFactor, тесты View зовут OnSpeedChanged с подставным ползком.

## Неверно или неточно
- Формулировка брифа «ползок оказывается хозяином игрового состояния» требует уточнения: хозяина два. Мгновенный источник при любом изменении: ползок (действия таблицы и регрессии пишут только в него), долговременное хранилище: carrierState.SpeedFactor (CarrierState.cs:55), куда OnSpeedChanged копирует значение при каждом событии. Мест, пишущих в одно и обходящих другое, в коде нет. Стартовые значения обоих равны 1.0 (DebugPanelView.cs:64, CarrierState.cs:55); --speed идёт в ползок до подписки, обработчик досзывается вручную (WindowChromeSetup.cs:58-64, DebugPanelView.cs:145-148).
- В шве IGameChecks членов про скорость нет; скорость доходит до HUD через IAttemptHudHost и IAttemptView.SetSpeed.

## Пропущено
- Определения строк-целей Targets.Speed, Targets.SpeedPrefix, Targets.SpeedDown/Up/Normal, Targets.SpeedValue: в tools/player их нет (только использования в MainWindow.Flow.Record.cs и BottomBand.cs); тип Targets лежит вне разрешённой брифом области поиска (вероятно src/DanceLab.Core.Flow), туда не ходил по правилу брифа.
- Призрак (GhostCanvas): прямого чтения SpeedFactor по именам поиска не найдено; чем призрак масштабирует время, не прослежено.
- Полоса прогресса: прямое чтение SpeedFactor в ProgressTrack не найдено; время в HUD идёт через TrackClock/HudTexts (HudTexts.cs:64-68).
- Окно игры не запускалось, прогоны с окном не делались (запрещено брифом).
