# Факты: T112a4, часть 2: состояние попытки, IAttemptActions, IHistoryActions, IHistoryHost

Дата: 2026-12-31. Разведка по брифу .pm/briefs/explorer-facts-t112a4b.md. Код по main 4913a1a7 (git rev-parse подтверждает).


## Вопрос 1: IAttemptActions (tools/player/Attempt/IAttemptActions.cs)

Объявление: internal interface IAttemptActions, строки 12-97, namespace DanceLab.Player. 18 членов: 2 свойства только для чтения и 16 методов.

1. bool CarrierHalted { get; } (17), IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals { get; } (81).
2. Методы: void Hold() (21), void ResetForNewRecord() (26), void LeaveToPreGame() (31), void BeginPreview() (36), void PreviewEnded() (40), void ResumeOrHold(bool resume) (46), bool HoldAtZero(bool previewScreenOpen) (52), bool ApplyStepToCarrier() (61), void UpdatePlayButton() (65), void StartAttempt() (69), void HideFinalOverlay() (72), void RecomputeStopPoseIntervals() (76), void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) (85), void RestartFromZero() (88), void ClosePauseCameraScreens() (93), void ResetBodyCalibration() (96).

Реализатор: tools/player/Features/AttemptFeature.cs:33 (AttemptFeature : IAttemptActions, IAttemptCoreActions), явные реализации 506-547 (506, 507, 508, 510, 512, 514, 516, 518, 520, 524, 526, 528, 530, 539, 541, 543, 545, 547).

Потребители (принимают IAttemptActions полем, параметром конструктора или фабрикой Func<IAttemptActions>):
1. Features/CarrierEvents.cs:20 (поле attemptFactory), 25 (ctor), 23 (свойство Attempt).
2. Features/MediaFeature.cs:37 (ctor, Func<IAttemptActions> attempt).
3. Features/RecordCardFeature.cs:53 (поле), 65 (свойство Attempt), 76 (ctor).
4. Features/RecordCardHostBridge.cs:20 (поле attemptFactory), 25 (ctor), 33 (свойство Attempt).
5. Features/RecordCardLoader.cs:28 (ctor).
6. Features/RecordCardSpeed.cs:48 (поле), 51 (свойство), 56 (ctor).
7. Features/RecordCardStart.cs:25 (поле), 30 (свойство), 35 (ctor).
8. Features/SpeedSoundController.cs:24 (поле), 29 (свойство), 32 (ctor).
9. Features/ViewsFeature.cs:65 (поле), 75 (свойство), 79 (ctor).
10. Features/PreviewFlow.cs:19 (поле), 25 (свойство), 33 (ctor).
11. Features/ProfilesFeature.cs:32 (поле), 37 (свойство), 57 (ctor).
12. Окно: MainWindow.Play.cs:69 (internal IAttemptActions attempt => attemptFeature; комментарий: единственный читатель, лямбда () => window.attempt в Startup/WindowChromeSetup.cs:85, фабрика уходит в CarrierEvents).

Чтение состояния: членов, читающих оценку (LastScore), покрытие (CoverageSum/Count) или открытую попытку (AttemptOpen), в интерфейсе нет. Единственные get-члены: CarrierHalted (носитель стоит или идёт, 17) и StopPoseIntervals (интервалы эталона для наблюдателя позы остановки, 81). Остальные 16 членов, операции.

## Вопрос 2: IHistoryActions (tools/player/Features/IHistoryActions.cs)

Объявление: internal interface IHistoryActions, строки 10-27. 5 членов, все методы, свойств нет:
1. void EnsureHistory() (13).
2. void DeleteHistoryFile(string profileId) (16).
3. void AppendAttemptsForAll(bool done, double sec) (20).
4. string HistoryPath(string profileId) (23).
5. void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title) (26).

Реализатор: Features/HistoryFeature.cs:27 (HistoryFeature : IHistoryActions), явные реализации 57, 59, 61, 63, 65.

Потребители (поле, ctor или фабрика Func<IHistoryActions>):
1. Features/AttemptFeature.cs:84 (ctor, Func<IHistoryActions> history).
2. Features/AttemptParts.cs:111 (ctor, перепродаёт дальше).
3. Features/AttemptOwnerHost.cs:29 (поле historyFactory), 46 (ctor), 121 (свойство History).
4. Features/MediaFeature.cs:37 (ctor).
5. Features/PreviewFlow.cs:21 (поле historyFactory), 30 (свойство History), 33 (ctor).
6. Features/ProfilesFeature.cs:28 (поле history), 56 (ctor).
7. Features/RecordCardFeature.cs:55 (поле historyFactory), 70 (свойство History), 76 (ctor).
8. Features/RecordCardStart.cs:26 (поле historyFactory), 31 (свойство History), 35 (ctor).

Чтение состояния попытки: членов с состоянием нет, все 5 методов, операции и чтение данных каталога.

## Вопрос 3: IHistoryHost (tools/player/Features/IHistoryHost.cs)

Объявление: internal interface IHistoryHost, строки 14-51. 17 членов: 16 свойств и 1 метод:
1. bool AdvisorAutoEnabled { get; } (16).
2. AdvisorClient? Advisor { get; } (18).
3. System.Windows.Threading.Dispatcher Dispatcher { get; } (20).
4. void SayDebug(string line) (22), метод.
5. List<RecordEntry> Catalog { get; } (24).
6. string ProfilesPath { get; } (26).
7. ProfileStoreState Profiles { get; } (28).
8. CanonicalTrack? Track { get; } (30).
9. UiMode UiMode { get; } (32).
10. bool AttemptOpen { get; set; } (34).
11. AttemptScore? LastScore { get; } (36).
12. double CoverageSum { get; } (38).
13. int CoverageCount { get; } (40).
14. bool DuoAttemptOn() (42), метод.
15. IRecordCardDuoRun[] DuoPlayers { get; } (46).
16. Options Opts { get; } (48).
17. double SpeedFactor { get; } (50).

Реализатор: MainWindow.Advisor.cs:15 (partial MainWindow : IHistoryHost), явные реализации 51-83 (по строке на член: 51, 53, 55, 57, 59, 61, 63, 65, 67, 69, 71, 73, 75, 77, 79, 81, 83).

Потребители, принимающие IHistoryHost:
1. Features/HistoryFeature.cs:29 (поле host), 43 (ctor). Читает или пишет: ProfilesPath 117; Profiles 126, 173; Track 144; SayDebug 161, 265; UiMode 161, 265; AttemptOpen 171 (читает) и 172 (пишет false); LastScore 173; CoverageSum 173; CoverageCount 173; DuoAttemptOn 191; DuoPlayers 193, 194; Opts 206, 248; SpeedFactor 249; Catalog 285. Итого 14 из 17, не трогает AdvisorAutoEnabled, Advisor, Dispatcher.
2. Features/NextUpAdvisor.cs:20 (поле host), 39 (ctor). Читает: AdvisorAutoEnabled 59, 103; Advisor 61, 95, 117, 123, 124, 158; Dispatcher 74, 80; SayDebug 76, 80, 193, 206. Итого 4 из 13 остальных членов не использует вовсе (Catalog, ProfilesPath, Profiles, Track, UiMode, AttemptOpen, LastScore, CoverageSum, CoverageCount, DuoAttemptOn, DuoPlayers, Opts, SpeedFactor).

## Вопрос 4: дубли имён IRecordCardHost и IHistoryHost, явные реализации окна

Слева IRecordCardHost (MainWindow.Card.cs), справа IHistoryHost (MainWindow.Advisor.cs). Тексты строк:

1. Catalog: Card 49 «{ get => catalog; set => catalog = value; }», Advisor 59 «=> catalog». Тело одного переходит к другому: get-ветка та же (поле catalog), Card добавляет сеттер того же поля.
2. Track: Card 66 «{ get => track; set => track = value; }», Advisor 65 «=> track». Тот же случай: get совпадает (поле track), Card добавляет сеттер.
3. UiMode: Card 87 «=> settingsState.UiMode», Advisor 67 «=> settingsState.UiMode». Тела совпадают слово в слово.
4. AttemptOpen: Card 52 «{ get => attemptOpen; set => attemptOpen = value; }», Advisor 69 «{ get => attemptOpen; set => attemptOpen = value; }». Тела совпадают слово в слово, включая сеттер.
5. LastScore: Card 51 «{ get => lastScore; set => lastScore = value; }», Advisor 71 «=> lastScore». Get совпадает (поле lastScore), Card добавляет сеттер.
6. CoverageSum: Card 53 «{ get => soloBody.CoverageSum; set => soloBody.CoverageSum = value; }», Advisor 73 «=> soloBody.CoverageSum». Get совпадает, Card добавляет сеттер.
7. CoverageCount: Card 54 «{ get => soloBody.CoverageCount; set => soloBody.CoverageCount = value; }», Advisor 75 «=> soloBody.CoverageCount». Get совпадает, Card добавляет сеттер.
8. DuoPlayers: Card 91 «=> duoPlayersForward», Advisor 79 «=> duoPlayersForward». Тела совпадают слово в слово (один и тот же кешированный адаптер duoPlayersForward).
9. Opts: Card 48 «{ get => opts; set => opts = value; }», Advisor 81 «=> opts». Get совпадает (поле opts), Card добавляет сеттер.
10. SpeedFactor: Card 58 «{ get => speedFactor; set => speedFactor = value; }», Advisor 83 «=> speedFactor». Get совпадает (поле speedFactor), Card добавляет сеттер.
11. DuoAttemptOn: Card 95 «=> DuoAttemptOn()», Advisor 77 «=> DuoAttemptOn()». Тела совпадают слово в слово (пересылка к методу окна).

Итого: 4 совпадения полностью (UiMode, AttemptOpen, DuoPlayers, DuoAttemptOn), 7 случаев, где get-тело совпадает, а реализация IRecordCardHost дополнительно содержит сеттер того же поля или свойства (Catalog, Track, LastScore, CoverageSum, CoverageCount, Opts, SpeedFactor). Разных тел (разное поведение при чтении) нет.

## Вопрос 5: владение состоянием попытки (8 членов)

Цепочка "член интерфейса, поверхность окна, хранилище". Хранилище соло-состояния: поле soloBody (UserBody, MainWindow.cs:214, комментарий Card.cs 160-161: состояние живёт в soloBody, у окна прежние имена).

1. Scorer: Card.cs 50 (setter), у окна свойство scorer (Card.cs 162) поверх soloBody.Scorer. Пишут: RecordCardLoader.cs 64 (null, метод ResetPreviousRecord, загрузчик карточки), RecordCardLoader.cs 88 (новый AttemptScorer(track, attemptParams), LoadReference); AttemptRestart.cs 257 (owner.SoloBody.Scorer = new AttemptScorer(...), метод RestartCore, фича попытки). У игрока пары отдельное хранилище run.Scorer (PlayerRun): DuoAttemptRunner.cs 158 (StartDuoAttempt), DuoEntryOps.cs 131 (EnterDuo), 195 (FillDemoPlayer), доступ через DuoRunForward (Card.cs 148).
2. LastScore: Card.cs 51 (setter), у окна свойство lastScore (MainWindow.Advisor.cs 86, internal для регрессий) поверх soloBody.LastScore. Пишут: RecordCardLoader.cs 67 (null, ResetPreviousRecord); AttemptRestart.cs 251 (owner.SoloBody.LastScore = null, RestartCore); UserBodyStep.cs 68 (body.LastScore = body.Scorer.Update(t, userFrame), метод Step, фича попытки); регрессии пишут window.lastScore: PreGameDemoHistoryRegression.cs 57 (Run), PreGameHistoryAttemptsRegression.cs 45, 94, 110 (Run), UiCountdownRestartRegression.cs 74 (Run). Пара: DuoAttemptRunner.cs 159 (StartDuoAttempt), DuoEntryOps.cs 132, 196.
3. AttemptOpen: Card.cs 52 (setter) и Advisor.cs 69 (get и set), у окна свойство attemptOpen (Advisor.cs 90, internal для регрессий) поверх soloBody.AttemptOpen. Пишут: RecordCardLoader.cs 69 (false, ResetPreviousRecord); HistoryFeature.cs 172 (host.AttemptOpen = false, метод AppendAttempt(bool, double), фича истории, пишет через IHistoryHost); UserBodyStep.cs 70 (true, метод Step, фича попытки); регрессии пишут window.attemptOpen = true: PreGameDemoHistoryRegression.cs 56, PreGameHistoryAttemptsRegression.cs 44, 93, 109, UiCountdownRestartRegression.cs 73 (все Run). Пара: DuoAttemptRunner.cs 163 (false), HistoryFeature.cs 183 (false, перегрузка AppendAttempt с run).
4. CoverageSum: Card.cs 53 (setter) прямо на soloBody.CoverageSum, отдельного свойства окна нет. Пишут: RecordCardLoader.cs 70 (0, ResetPreviousRecord); AttemptRestart.cs 253 (0, RestartCore); UserBodyStep.cs 71 (+= body.LastScore.Coverage, метод Step); регрессии пишут window.soloBody.CoverageSum = 24.0: PreGameDemoHistoryRegression.cs 58, PreGameHistoryAttemptsRegression.cs 46, 95, 111, UiCountdownRestartRegression.cs 75. Пара: DuoAttemptRunner.cs 161 (0), DuoEntryOps.cs 133, 197 (0).
5. CoverageCount: Card.cs 54 (setter) прямо на soloBody.CoverageCount. Пишут: RecordCardLoader.cs 71 (0, ResetPreviousRecord); AttemptRestart.cs 254 (0, RestartCore); UserBodyStep.cs 72 (++, метод Step); регрессии пишут window.soloBody.CoverageCount = 30: PreGameDemoHistoryRegression.cs 59, PreGameHistoryAttemptsRegression.cs 47, 96, 112, UiCountdownRestartRegression.cs 76. Пара: DuoAttemptRunner.cs 162 (0), DuoEntryOps.cs 134, 198 (0).
6. LastScoredT: Card.cs 55 (setter), у окна свойство lastScoredT (Card.cs 165) поверх soloBody.LastScoredT. Пишут: RecordCardLoader.cs 68 (double.NaN, ResetPreviousRecord); AttemptRestart.cs 252 (double.NaN, RestartCore); UserBodyStep.cs 69 (= t, метод Step). Пара: DuoAttemptRunner.cs 160 (double.NaN).
7. GhostLen: Card.cs 56 (setter), у окна свойство ghostLen (MainWindow.Duo.cs 163), оно ведёт к attemptFeature.ghostLen (AttemptFeature.cs 50), тот к UserBodyDisplay.GhostLen (UserBodyDisplay.cs 29) над полем ghostLen (UserBodyDisplay.cs 26). Пишут: RecordCardLoader.cs 89 (GhostLengths.FromLeg(track.LegLengthM), LoadReference); UserBodyDisplay.cs 54 (FromLeg(done.LegM), FollowSoloCalibration, фича попытки), UserBodyDisplay.cs 81 (FromLeg(track.LegLengthM), ResetBodyCalibration, фича попытки).
8. AttemptParams: Card.cs 69 (только get, set нет) прямо на settingsState.AttemptParams; поле settingsState (WindowSettingsState) объявлено в MainWindow.cs 89. Присваиваний settingsState.AttemptParams в tools/player не найдено (rg по "AttemptParams =": только пересылки "=>": Card.cs 69, Duo.cs 173, Play.cs 238, AttemptOpsHost.cs 187, AttemptOwnerHost.cs 177). Читают: RecordCardLoader.cs 88 (параметры нового AttemptScorer), DuoAttemptRunner.cs 158. IHistoryHost этого члена не имеет.

## Вопрос 6: восемь членов в паре мост-загрузчик

Линзы моста (RecordCardHostBridge.cs, чтение и запись через host): scorer 40, lastScore 41, attemptOpen 42, coverageSum 43, coverageCount 44, lastScoredT 45, ghostLen 46, attemptParams 55.

Чтение и запись в RecordCardLoader.cs (по линзе, строка, зачем):
1. scorer: 64 (запись null, сброс прежней оценки при смене записи, ResetPreviousRecord), 88 (запись нового AttemptScorer(track, attemptParams), создать оценщик новой записи, LoadReference).
2. attemptParams: 88 (чтение, параметры конструктора AttemptScorer).
3. lastScore: 67 (запись null, сброс последней оценки, ResetPreviousRecord).
4. lastScoredT: 68 (запись double.NaN, сброс времени последней оценки, ResetPreviousRecord).
5. attemptOpen: 69 (запись false, новая запись, попытка не в ходу, ResetPreviousRecord).
6. coverageSum: 70 (запись 0, сброс накопителя покрытия, ResetPreviousRecord).
7. coverageCount: 71 (запись 0, сброс счётчика покрытия, ResetPreviousRecord).
8. ghostLen: 89 (запись GhostLengths.FromLeg(track.LegLengthM), вычислить длины костей призрака, LoadReference), 90 (чтение, применить к призраку ghost.SetLengths), 95 (чтение, применить к холстам второй сцены canvas.SetLengths).

Члена, который читается, но результат никуда не идёт, нет: каждое чтение используется в той же строке или на соседних.

## Вопрос 7: поверхности пары мост-загрузчик

RecordCardHostBridge.cs: поля host (IRecordCardHost, 19), attemptFactory (Func<IAttemptActions>, 20), mediaFactory (Func<IMediaActions>, 21), viewsFactory (Func<IViewsActions>, 22); ctor 24-25 принимает те же четыре; свойства Attempt, Media, Views 33-35. Пересылки к чужим фичам 74-84: HideFinalOverlay, RecomputeStopPoseIntervals, RestartFromZero к IAttemptActions; ApplySecondViewSource, PopulateAngles к IViewsActions; EnsureMusicOpenedAsync, ApplySpeedSound, RemoveSpeedSound, FindVideo, FindMusic, MusicFromCatalog к IMediaActions.

RecordCardLoader.cs: ctor 27-29 принимает host (IRecordCardHost), game (IRecordCardGameView), attempt (Func<IAttemptActions>), media (Func<IMediaActions>), views (Func<IViewsActions>), titleEntry (Func<string, RecordEntry?>), передаёт host, attempt, media, views в base (30).

Из перечисленного в брифе у пары нет: IHistoryActions и IHistoryHost. Остальные три есть у обоих.

## Вопрос 8: тесты

Заглушки IAttemptActions (интерфейс требует 18 членов, все реализуют все 18 плюс свои журналы):
1. CarrierEventsAttemptStub.cs 15, StubCarrierAttempt (реализации 23-44; журнал Calls, управляемые возвраты HoldAtZeroReturnValue и ApplyStepToCarrierReturnValue). Используют: CarrierEventsTests.cs 132, 148, 165, 179, 192, 214; CarrierEventsDiagTests.cs 23, 46, 69, 92, 119, 148.
2. MediaFeatureTests.Helpers.cs 139, StubMediaAttempt (реализации 150-172; Calls, PausedState). Используют: MediaFeatureTests.VideoLayout.cs 62; PreviewFlowTests.cs 55; SpeedSoundControllerTests.cs 25.
3. ProfilesFeatureTests.Helpers.cs 118, ProfilesAttemptStub (реализации 124-140; счётчик ResetBodyCalibrationCalls). Использует: ProfilesFeatureTests.Helpers.cs 36.
4. RecordCardFeatureTests.Stubs.cs 58, StubAttempt (реализации 68-93; Log, PausedState). Использует: RecordCardFeatureTests.Helpers.cs 161.
5. RecordCardSpeedTests.Fakes.cs 52, StubAttempt (реализации 60-83; Log, PausedState). Использует: RecordCardSpeedTests.Fakes.cs 183.
6. RecordCardStartTests.Fakes.cs 147, SplitAttempt (реализации 153-171; Log). Используют: RecordCardStartTests.cs 24; RecordCardLoaderTests.cs 22; RecordCardLoaderSecondSceneTests.cs 111.
7. ViewsFeatureTests.Helpers.cs 159, FakeAttempt (реализации 164-182; Calls). Использует: ViewsFeatureTests.Helpers.cs 39.

Заглушки IHistoryActions (5 членов, все методы):
1. AttemptActionsStubs.cs 38, StubAttemptHistory (реализации 44-50; Calls). Используют: AttemptCarrierOpenReasonTests.cs 50; AttemptEventTests.cs 34; AttemptFeatureTests.Helpers.cs 68; AttemptFinalModeTests.cs 33; AttemptPauseScreensTests.cs 29; AttemptProgramStepTests.cs 32; AttemptStageTests.cs 37; AttemptStepTests.cs 31, 68.
2. MediaFeatureTests.Helpers.cs 180, StubMediaHistory (реализации 186-196). Используют: MediaFeatureTests.VideoLayout.cs 55; PreviewFlowTests.cs 48.
3. ProfilesFeatureTests.Helpers.cs 143, ProfilesHistoryStub (реализации 148-159; счётчики EnsureHistoryCalls, DeleteHistoryFileCalls). Использует: ProfilesFeatureTests.Helpers.cs 87.
4. RecordCardFeatureTests.Stubs.cs 110, StubHistory (реализации 120-134; Log). Использует: RecordCardFeatureTests.Helpers.cs 162.
5. RecordCardStartTests.Fakes.cs 172, SplitHistory (реализации 176-183; Log). Использует: RecordCardStartTests.cs 25.

Заглушка IHistoryHost:
1. HistoryFeatureTests.Helpers.cs 63, StubHistoryHost (17 членов интерфейса: свойства Opts, UiMode, Profiles, Catalog, ProfilesPath, Track, SpeedFactor, AdvisorAutoEnabled, Advisor, AttemptOpen, LastScore, CoverageSum, CoverageCount, DuoPlayers, Dispatcher и методы SayDebug, DuoAttemptOn; состояние в открытых полях OptsValue и т.д.). Используют: HistoryFeatureTests.Helpers.cs 189; NextUpAdvisorTests.cs 31.

Чтение состояния попытки через заглушки:
1. Через StubHistoryHost: да, и читают, и пишут. HistoryFeatureTests.AppendAttempt.cs 35-38 (host.AttemptOpen = true, host.LastScore = Score(0.9), host.CoverageSum = 1.5, host.CoverageCount = 2), 52 (чтение: Assert.False(host.AttemptOpen)), 61-62, 80-81, 85, 126-127, 138-139 (запись AttemptOpen и LastScore), 144 (чтение: Assert.False(host.AttemptOpen)); строка 106 читает run.AttemptOpen ду-пары (IRecordCardDuoRun-заглушка RecordCardStartTests.Fakes.cs 208-211).
2. Через заглушки IAttemptActions: нет. В IAttemptActions членов Scorer, LastScore, AttemptOpen, CoverageSum, CoverageCount, LastScoredT, GhostLen, AttemptParams нет, тесты читают только журналы Calls/Log и PausedState (например, RecordCardFeatureTests.Stubs.cs 71-73: CarrierHalted => PausedState).
3. Через заглушки IHistoryActions: нет, членов состояния в интерфейсе нет.
4. Чтение попытко-состояния через IRecordCardHost-заглушки собрано в первой разведке (facts-t112a4-record-card-host.md, вопрос 8); дополнение: RecordCardFeatureTests.Helpers.cs 95-101 и 114, RecordCardSpeedTests.Fakes.cs 124-130 и 143, RecordCardStartTests.Fakes.cs 84-90 и 103, заглушки держат значения в полях Value.

## Не подтвердил

1. Писателя settingsState.AttemptParams в tools/player нет: rg "AttemptParams\s*=[^=]" по tools/player дал только пересылки "=>" (Card.cs 69, Duo.cs 173, Play.cs 238, AttemptOpsHost.cs 187, AttemptOwnerHost.cs 177). Где состояние заполняется изначально, в границах брифа (tools/player, tests) не нашёл; вероятно, вне player (Options или конфигурация окна), не проверял.
2. Tool Write в этом окружении недоступен (у исполнителя только Bash и Read), файл собран дописыванием через shell; содержимое соответствует брифу.

## Заметки

1. IHistoryHost.AttemptOpen единственный из 11 дублей с сеттером в обоих интерфейсах; через него фича истории реально пишет состояние окна (HistoryFeature.cs 172, AppendAttempt).
2. Состояние соло-попытки целиком живёт в soloBody (UserBody, MainWindow.cs 214); свойства окна lastScore, attemptOpen (Advisor.cs 86, 90), scorer, lastScoredT (Card.cs 162, 165) это пересылки, маркированные internal для регрессий.
3. GhostLen не в soloBody: цепочка Card.cs 56 -> Duo.cs 163 -> AttemptFeature.cs 50 -> UserBodyDisplay.cs 26; AttemptParams в settingsState (MainWindow.cs 89). То есть из восьми членов шесть в soloBody, один в UserBodyDisplay фичи попытки, один в settingsState.
4. У AttemptFeature два интерфейса: IAttemptActions и IAttemptCoreActions (AttemptFeature.cs 33); явные реализации IAttemptActions на 506-547, ядро отдельно.
5. Окно отдаёт AttemptFeature наружу как IAttemptActions через MainWindow.Play.cs 69 (internal), фабрика в CarrierEvents строится в Startup/WindowChromeSetup.cs 85 по комментарию строки.
6. RecordCardLoader читает AttemptParams (строка 88) из той же линзы attemptParams, которая у моста только для чтения (Bridge 55): IRecordCardHost.AttemptParams без сеттера (Card.cs 69), сузить на сеттер нечего.

## Дополнение, вопрос 9: ResetForNewRecord изнутри

Цепочка: IAttemptActions.ResetForNewRecord (Attempt/IAttemptActions.cs 26) реализована в AttemptFeature.cs 508 «void IAttemptActions.ResetForNewRecord() => parts.Commands.ResetForNewRecord();», класс команд AttemptFlowCommands (Features/AttemptFlowCommands.cs 53), тело метода 69-75:
1. host.CarrierHalted = false (71): пауза хода снята.
2. host.SetPauseMenuCore(false) (72): меню паузы закрыто.
3. host.CountdownTimer.Stop() (73): таймер отсчёта «Приготовиться» остановлен.
4. host.ResetStopPoseTrackers() (74): трекеры позы остановки сброшены.

AttemptOpen не ставит, Scorer не трогает, GhostLen не трогает: среди четырёх строк нет ни одного обращения к soloBody, скореру или длинам призрака. Сброс AttemptOpen, Scorer, Coverage и GhostLen при загрузке записи делает сам загрузчик (RecordCardLoader.cs 64-71, 88-89), не команда хода.

## Дополнение, вопрос 10: кто вызывает ResetForNewRecord и порядок в загрузчике

Вызовы ResetForNewRecord в tools/player, все: объявление IAttemptActions.cs 26; реализация AttemptFlowCommands.cs 69; явная реализация AttemptFeature.cs 508; единственный вызов RecordCardLoader.cs 74 (Attempt.ResetForNewRecord(), метод ResetPreviousRecord, через свойство Attempt моста, RecordCardHostBridge.cs 33). Тесты зовут через cast: AttemptProgramStepTests.cs 46, 59 (вне tools/player, для полноты).

LoadRecord (RecordCardLoader.cs 39-45) вызывает по порядку: ResetPreviousRecord() 41, LoadReference(seq) 42, ChooseMedia(seq) 43, StartMedia(musicPath) 44.
1. ResetPreviousRecord (47-79): media.Close 50, RemoveSpeedSound 51, сброс носителей и флагов 52-62, track = null 63, scorer = null 64, camTracks 65, follower 66, lastScore = null 67, lastScoredT = NaN 68, attemptOpen = false 69, coverageSum = 0 70, coverageCount = 0 71, fallbackClock.Restart 72, lastVideoSeconds = 0 73, Attempt.ResetForNewRecord() 74, game.SetGhostUser(null, null) 75, ghost.ResetFrame() 76, HideFinalOverlay() 77 (мост 74, к IAttemptActions), game.HideAllOverlays() 78.
2. LoadReference (81-124): заголовок 83, host.RepoRoot 84, track = CanonicalTrack.Load 87, scorer = new AttemptScorer(track, attemptParams) 88, ghostLen = GhostLengths.FromLeg(track.LegLengthM) 89, применение длин призраку и второй сцене 90-96, groundShift 100-109, camTracks = host.LoadCamRoot 118, follower 119, RecomputeStopPoseIntervals() 123 (мост 75, к IAttemptActions).
3. StartMedia (186-203): ApplySecondViewSource() 190 (IViewsActions), Media.ApplyVideoLayout() 191, RestartFromZero() 192 (мост 78, к IAttemptActions), currentMusicFile 195, EnsureMusicOpenedAsync 198, ApplySpeedSound() 201, Attempt.UpdatePlayButton() 202.

Попыточные операции по файлам карточных фич:
1. RecordCardLoader: Attempt.ResetForNewRecord() 74, RestartFromZero() 192, Attempt.UpdatePlayButton() 202. ResetBodyCalibration и StartAttempt не зовёт.
2. RecordCardFeature: Attempt.CarrierHalted 116 (чтение), Attempt.UpdatePlayButton() 124, Attempt.LeaveToPreGame() 186, Attempt.Hold() 187. ResetForNewRecord, RestartFromZero, ResetBodyCalibration, StartAttempt не зовёт.
3. RecordCardStart: Attempt.StartAttempt() через private StartAttempt (64), вызывается из StartRecord (100, метод 96-102: LoadCardRecord, ShowPreGame(false), StartAttempt). Остальные три операции не зовёт. Чтение Attempt.CarrierHalted 59, Attempt.UpdatePlayButton() 62.
4. RecordCardSpeed: Attempt.CarrierHalted 71 (чтение), Attempt.RecomputeStopPoseIntervals() 75. Остальные четыре операции не зовёт.

## Дополнение, вопрос 11: AttemptRestart.RestartCore

Класс: internal sealed class AttemptRestart (Attempt/AttemptRestart.cs 28). Метод private void RestartCore(RestartOutcome outcome, string fromStep = "") (206-288).

Присваивания и вызовы состояния, строки 233-269:
1. 233 owner.AppendAttemptsForAll(done: false, sec: owner.ClockSeconds()): прерванная попытка пишется в историю до сброса оценки.
2. 234 owner.HideFinalOverlayCore(), 235 owner.SetPauseMenuCore(false), 236 owner.ClosePauseCameraScreensCore(), 238 game.ShowPrepare(null), 239 owner.ResetStopPoseTrackers(), 240 owner.MusicEnded = false, 241 owner.ResetStartGateHold().
3. 242-249: carrier.Halted = true при stoppedAtZero (244), иначе carrier.Halted = false (248).
4. 251 owner.SoloBody.LastScore = null.
5. 252 owner.SoloBody.LastScoredT = double.NaN.
6. 253 owner.SoloBody.CoverageSum = 0.
7. 254 owner.SoloBody.CoverageCount = 0.
8. 255-258: если owner.Track != null, owner.SoloBody.Scorer = new AttemptScorer(owner.Track, owner.AttemptParams).
9. 260 owner.SoloBody.Heading.Reset() (вызов).
10. 262-266: owner.DuoAttemptOn() ведёт к owner.StartDuoAttempt().
11. 269 RestartMedia.FromZero(...), 271-285 ветки отсчёта и ожидания позы, 287 owner.UpdatePlayButton().

AttemptOpen RestartCore не пишет. GhostLen не пишет (ни чтения, ни записи). SoloBody, Track, AttemptParams приходят через IRestartOwner (AttemptOwnerHost.cs 174, 177, 182; источник: host.Track 78, host.AttemptParams 95, где host это IAttemptHost окна).

Вызовы RestartCore, все внутри того же класса: 120 (из CountdownEnd, 114), 157 (из RestartFromZeroCore, 152), 164 (из Restart, 162), 172 (из RestartHeld, 170), 180 (из RestartCountdown, 178), 189 (из StartHeld, 186). Внешний вход: internal RestartFromZero (142) и RestartFromZeroCore (152), их зовёт AttemptFeature.cs 386 и окно (MainWindow.Play.cs 216).

## Дополнение, вопрос 12: UserBodyStep.Step

Файл Attempt/UserBodyStep.cs, класс internal static class UserBodyStep (18), метод internal static AttemptComparison? Step(...) (31-...). Присваивания строк 62-72:
1. 62 body.LastFrame = userFrame: кадр последнего тика для распознавания позы остановки.
2. 68 body.LastScore = body.Scorer.Update(t, userFrame): новая оценка за кадр, раз на новый момент времени (охрана 66: score, body.Scorer != null, не пауза, t отличается от LastScoredT).
3. 69 body.LastScoredT = t: время последней оценки.
4. 70 body.AttemptOpen = true: попытка в ходу, первый оценённый кадр.
5. 71 body.CoverageSum += body.LastScore.Coverage: накопитель среднего покрытия для финала.
6. 72 body.CoverageCount++: счётчик оценённых кадров.

## Дополнение, вопрос 13: доступ AttemptFeature к состоянию

1. soloBody: параметр конструктора IAttemptBody soloBody (AttemptFeature.cs 77), при сборке parts передаётся дальше (AttemptFeature.cs 94, AttemptParts.cs 104, 120, 125, 134, 137, 138). Собственного поля soloBody у AttemptFeature нет (rg по файлу: только строки 77 и 94). Держатели внутри фичи: AttemptOwnerHost.cs 26 (поле, параметр 45), AttemptOpsHost.cs 58 (83, 96), AttemptLiveRun.cs 51 (58, 64), AttemptHudOps.cs 45 (51, 57), UserBodyDisplay через AttemptParts.cs 134. Наружу владельца: IRestartOwner.SoloBody (AttemptOwnerHost.cs 182); им пользуется AttemptRestart.cs 251-257, 260.
2. AttemptParams: через поверхность окна IAttemptHost: член ScoringParams AttemptParams { get; } (Attempt/IAttemptHost.cs 46), реализация окна MainWindow.Play.cs 238 (settingsState.AttemptParams). Внутри фичи: AttemptOpsHost.cs 132 (private attemptParams => host.AttemptParams, наружу IAttemptStartGateHost 187) и AttemptOwnerHost.cs 95 (наружу IRestartOwner 177). Пользователи: AttemptRestart.cs 257, AttemptOpsHost.cs 187, AttemptOwnerHost.cs 177.
3. Текущий трек: тип CanonicalTrack? (DanceLab.Core.Canonical). Поверхности: IAttemptHost.Track (Attempt/IAttemptHost.cs 33), IRestartOwner.Track (Attempt/IRestartOwner.cs 39). Окно: MainWindow.Advisor.cs 65 (IHistoryHost.Track => track). Внутри фичи: AttemptOwnerHost.cs 78 (private CanonicalTrack? track => host.Track), наружу IRestartOwner.Track 174; пользователь AttemptRestart.cs 255, 257. UserBodyDisplay читает трек делегатом () => host.Track (AttemptParts.cs 134) и берёт track.LegLengthM (UserBodyDisplay.cs 81). LegLengthM хранится в CanonicalTrack: свойство public double LegLengthM { get; } (src/DanceLab.Core/Canonical/CanonicalTrack.cs 35, заполняется в конструкторе строкой 25). Другие читатели LegLengthM в player: RecordCardLoader.cs 89.

## Дополнение, вопрос 14: IAttemptView и попытко-состояние

Объявление: tools/player/Attempt/IAttemptView.cs. Заглушка: tests/DanceLab.View.Tests/StubAttemptView.cs.

Из девяти имён брифа в IAttemptView есть только производная от GhostLen подача: void SetGhostLengths(GhostLengths lengths) (IAttemptView.cs 144), заглушка пишет вызов в журнал (StubAttemptView.cs 89). Членов Scorer, LastScore, AttemptOpen, CoverageSum, CoverageCount, LastScoredT, AttemptParams, DuoAttemptOn в IAttemptView нет (rg по файлу дал единственное совпадение GhostLen-строку 144). Вид попытки состояние не читает: длины призрака ему подают готовым значением.

## Дополнение, вопрос 15: DuoAttemptOn

1. IRecordCardHost: bool DuoAttemptOn(); метод (Features/IRecordCardHost.cs 104).
2. IHistoryHost: bool DuoAttemptOn(); метод (Features/IHistoryHost.cs 42).
3. Реализация окна для карточки: MainWindow.Card.cs 95 «bool IRecordCardHost.DuoAttemptOn() => DuoAttemptOn();».
4. Реализация окна для истории: MainWindow.Advisor.cs 77 «bool IHistoryHost.DuoAttemptOn() => DuoAttemptOn();».
5. Обе читают одно и то же: private bool DuoAttemptOn() => duo && playersCount == 2 (MainWindow.Duo.cs 59). Поля: duo (MainWindow.Startup.cs 231, internal bool duo; пишется через ILoginHost.Duo, MainWindow.Login.cs 51 и IDuoEntryHost.Duo, MainWindow.Duo.cs 184) и playersCount (MainWindow.Duo.cs 147, internal int playersCount = 1; пишется через IDuoEntryHost.PlayersCount, 185). Тела явных реализаций совпадают слово в слово, различается только имя интерфейса.
6. Тот же метод окна отдают ещё два интерфейса окна: IAttemptHost.DuoAttemptOn (MainWindow.Play.cs 221, член Attempt/IAttemptHost.cs 18) и IDuoAttemptHost.DuoAttemptOn (MainWindow.Duo.cs 166). Для полноты: IRestartOwner.DuoAttemptOn (AttemptOwnerHost.cs 193) и IAttemptHost-семейство AttemptOpsHost 162, 182, 197 идут через тот же window-метод по цепочке AttemptOpsHost.DuoAttemptOn.

## Дополнение, вопрос 16: тесты сброса состояния при загрузке записи

Файл tests/DanceLab.View.Tests/RecordCardLoaderTests.cs, стенд Rig (19-32): SplitHost (хост), SplitAttempt, SplitMedia, SplitViews, SplitGameView; RecordCardLoader строится в 30. Тесты:
1. LoadRecord_ResetsCarrierAndState_ForNewRecord (42-85): перед загрузкой выставляет AttemptOpenValue = true (50), CoverageSumValue = 5 (51), CoverageCountValue = 3 (52), LastScoredTValue = 0.5 (53); после LoadRecord("zz") проверяет AttemptOpenValue false (67), CoverageSumValue 0 (68), CoverageCountValue 0 (69), LastScoredTValue NaN (70); журнал Attempt содержит ResetForNewRecord (73), RestartFromZero (74), HideFinalOverlay (75), RecomputeStopPoseIntervals (76), UpdatePlayButton (77). LastScore и Scorer этот тест не проверяет.
2. LoadRecord_MissingCanonical_TrackStaysNull_VideoNotFoundStatus (88-97): track остаётся null при битом эталоне (95), то есть scorer и ghostLen в этой ветке не создаются.
3. LoadRecord_NoVideoNoMusic_DefaultCamera_AndNoMusicOpened (100-112), LoadRecord_NoVideo_WithMusic_OpensMusicFile (115-129), LoadRecord_SetsGameTrackTitle_FromName (132-140), LoadRecord_SendsEmptyUserFrame_ToGameView (143-153): попытко-состояние не проверяют.

Соседний файл RecordCardLoaderSecondSceneTests.cs: один [Fact] (88), использует тот же SplitAttempt (111); проверок lastScore, coverageSum, coverageCount, attemptOpen, scorer, ghostLen нет (rg по Value-полям дал только строку [Fact]).

Asserts на GhostLen и Scorer при загрузке в tests/DanceLab.View.Tests есть в других местах, не в тестах загрузчика: AttemptRestartTests.cs 235-242 (сброс LastScore, Coverage, LastScoredT и новый Scorer через RestartCore), DuoAttemptRunnerTests.cs 105-123 (сброс счётчиков пары), UserBodyDisplayTests.cs 55-102 (GhostLen после калибровки и смены трекера).

Заглушка IAttemptActions в тестах загрузчика, обеих файлах: SplitAttempt (объявление RecordCardStartTests.Fakes.cs 147, реализации 153-171); используется в RecordCardLoaderTests.cs 22 (поле Rig.Attempt, фабрика в 30) и RecordCardLoaderSecondSceneTests.cs 111.
