# Факты: T112a4, поверхность IRecordCardHost и её потребители

Дата: 2026-12-31. Разведка по брифу .pm/briefs/explorer-facts-t112a4.md. Код по main 8815a514 (git rev-parse подтверждает).

## Вопрос 1: объявление

1. tools/player/Features/IRecordCardHost.cs, internal interface IRecordCardHost (строки 39-105), namespace DanceLab.Player. 50 членов: 45 свойств (42-98) и 5 методов (ShowSpeed 46, ClockSeconds 101, LoadCamRoot 102, RepoRoot 103, DuoAttemptOn 104).
2. Свойства: Status 42, Opts 49, Catalog 50, Scorer 51, LastScore 52, AttemptOpen 53, CoverageSum 54, CoverageCount 55, LastScoredT 56, GhostLen 57, CardSeq 58, SpeedFactor 59, PreviewOfferShownSeq 60, SecondViewCorrections 61, CurrentVideoFile2 62, CurrentVideoFile 63, ViewCount 64, ReferenceGroundShift 65, History 66, Track 67, CamTracks 68, Follower 69, AttemptParams 70, CurrentMusicFile 71, MusicEnded 72, MediaGeneration 73, LastVideoSeconds 74, Media 75, Media2 76, SpeedMedia 77, Ghost 78, SecondSceneCanvases 82, ZoneGhostLeft 83, ZoneGhostRight 84, MediaOk 85, VideoOk 86, Media2Ok 87, SpeedSoundFile 88, CurrentCamera 89, ViewCamera 90, UiMode 91, RestartClockGuardUtc 92, FallbackClock 96, MusicTailClock 97, DuoPlayers 98.
3. С установщиками (get;set) 28: Opts, Catalog, Scorer, LastScore, AttemptOpen, CoverageSum, CoverageCount, LastScoredT, GhostLen, CardSeq, SpeedFactor, PreviewOfferShownSeq, SecondViewCorrections, CurrentVideoFile2, CurrentVideoFile, ReferenceGroundShift, Track, CamTracks, Follower, CurrentMusicFile, MusicEnded, MediaGeneration, LastVideoSeconds, MediaOk, VideoOk, Media2Ok, CurrentCamera, RestartClockGuardUtc. Только для чтения 17: Status, ViewCount, History, AttemptParams, Media, Media2, SpeedMedia, Ghost, SecondSceneCanvases, ZoneGhostLeft, ZoneGhostRight, SpeedSoundFile, ViewCamera, UiMode, FallbackClock, MusicTailClock, DuoPlayers.
4. Имена в camelCase: нет, все 50 PascalCase.

## Вопрос 2: потребители и реализация

1. Потребителей 5, поле host + параметр конструктора: Features/RecordCardFeature.cs:50 (ctor 75), Features/RecordCardHostBridge.cs:19 (ctor 24), Features/RecordCardSpeed.cs:45 (ctor 55), Features/RecordCardStart.cs:23 (ctor 34), Features/RecordCardLoader.cs:27 (параметр; класс 22 наследует RecordCardHostBridge, поля не имеет).
2. Реализует окно: MainWindow.Card.cs:21, partial MainWindow : IRecordCardHost; явные реализации интерфейса в строках 42-95 того же файла.
3. Мост RecordCardHostBridge: 34 линзы-свойства к host (38-71, camelCase, часть с сеттерами) и 12 пересылок к чужим фичам через фабрики Attempt/Media/Views (74-84): HideFinalOverlay, RecomputeStopPoseIntervals, RestartFromZero к IAttemptActions; ApplySecondViewSource, PopulateAngles к IViewsActions; EnsureMusicOpenedAsync, ApplySpeedSound, RemoveSpeedSound, FindVideo, FindMusic, MusicFromCatalog к IMediaActions; свой SetStatus (87-91) пишет status.Text и ToolTip.
4. Раздача: RecordCardFeature передаёт host.Catalog и host.RepoRoot в RecordCardTakes (87) и RecordCardTitleLookup (91) через лямбды.
5. Regression и Shots: обращений к IRecordCardHost нет (grep по tools/player: имя встречается только в объявлении, окне и пяти потребителях).

## Вопрос 3: члены и читатели (файл:строка обращения host.Имя)

Мост (RecordCardHostBridge.cs): Status 38, Opts 39, Scorer 40, LastScore 41, AttemptOpen 42, CoverageSum 43, CoverageCount 44, LastScoredT 45, GhostLen 46, FallbackClock 47, SecondViewCorrections 48, CurrentVideoFile2 49, CurrentVideoFile 50, ReferenceGroundShift 51, Track 52, CamTracks 53, Follower 54, AttemptParams 55, CurrentMusicFile 56, MusicEnded 57, MediaGeneration 58, LastVideoSeconds 59, Media 60, Media2 61, Ghost 62, SecondSceneCanvases 63, ZoneGhostLeft 64, ZoneGhostRight 65, MediaOk 66, VideoOk 67, Media2Ok 68, CurrentCamera 69, ViewCamera 70, UiMode 71.

Feature (RecordCardFeature.cs): Status 105, Catalog 87 и 106, CardSeq 109, SpeedFactor 110, ViewCount 111, MediaGeneration 112, Media 113, Media2 114, SpeedMedia 115, MediaOk 117, Media2Ok 118, SpeedSoundFile 119, ClockSeconds 126, RepoRoot 91 и 128.

Speed (RecordCardSpeed.cs): SpeedFactor 66, ViewCount 67, MusicEnded 68, Media 69, Media2 70, MediaOk 72, Media2Ok 73, RestartClockGuardUtc 74, ShowSpeed 101, FallbackClock 113, MusicTailClock 117.

Start (RecordCardStart.cs): CardSeq 47, Opts 48, PreviewOfferShownSeq 49, MediaOk 50, Media 51, ViewCount 52, Media2Ok 53, Media2 54, SpeedSoundFile 55, SpeedMedia 56, DuoPlayers 57, History 58, DuoAttemptOn 65.

Loader (RecordCardLoader.cs, единственный наследник моста): RepoRoot 84, LoadCamRoot 118; остальные 33 линзы моста использует по имени линзы (все, кроме линзы status моста, строка 38).

Писатели: прямых присваиваний host.X вне линз нет. Запись через сеттеры линз: мост 39-46, 48-54, 56-59, 66-69 (23 линзы); Feature Catalog 106, CardSeq 109, SpeedFactor 110, MediaGeneration 112, MediaOk 117, Media2Ok 118; Speed SpeedFactor 66, MusicEnded 68, MediaOk 72, RestartClockGuardUtc 74; Start CardSeq 47, Opts 48, PreviewOfferShownSeq 49, MediaOk 50. Все 28 членов с установщиками покрыты линзами-сеттерами.

## Вопрос 4: мёртвые члены

Мёртвых нет: все 50 членов читаются хотя бы одним потребителем (списки вопроса 3). Пограничный случай: линза моста status (host.Status, Bridge 38) не используется наследником RecordCardLoader, но читается самой Feature (105).

## Вопрос 5: группировка по потребителям

1. RecordCardFeature, 14: Status, Catalog, CardSeq, SpeedFactor, ViewCount, MediaGeneration, Media, Media2, SpeedMedia, MediaOk, Media2Ok, SpeedSoundFile, ClockSeconds, RepoRoot.
2. RecordCardHostBridge + RecordCardLoader (одна ветка), 36: все 34 линзы моста плюс RepoRoot, LoadCamRoot.
3. RecordCardSpeed, 11: SpeedFactor, ViewCount, MusicEnded, Media, Media2, MediaOk, Media2Ok, RestartClockGuardUtc, ShowSpeed, FallbackClock, MusicTailClock.
4. RecordCardStart, 13: CardSeq, Opts, PreviewOfferShownSeq, MediaOk, Media, Media2, Media2Ok, SpeedSoundFile, SpeedMedia, ViewCount, DuoPlayers, History, DuoAttemptOn.

Читаются более чем одним потребителем, 15 членов: Media, Media2, MediaOk, Media2Ok, ViewCount по 4 (Feature, Speed, Start, Bridge); Status, Opts, CardSeq, SpeedFactor, MediaGeneration, MusicEnded, SpeedSoundFile, SpeedMedia, FallbackClock, RepoRoot по 2 (парные списки в вопросе 3).

## Вопрос 6: состояние попытки

1. Повторов имён с IAttemptActions (tools/player/Attempt/IAttemptActions.cs, члены 17-96: CarrierHalted, Hold, ResetForNewRecord, LeaveToPreGame, BeginPreview, PreviewEnded, ResumeOrHold, HoldAtZero, ApplyStepToCarrier, UpdatePlayButton, StartAttempt, HideFinalOverlay, RecomputeStopPoseIntervals, StopPoseIntervals, SetStopPoseIntervals, RestartFromZero, ClosePauseCameraScreens, ResetBodyCalibration) нет: ни одно имя не входит в IRecordCardHost.
2. Попыточное состояние в хосте карточки (Scorer 51, LastScore 52, AttemptOpen 53, CoverageSum 54, CoverageCount 55, LastScoredT 56, GhostLen 57, AttemptParams 70) не пересекается по именам с IAttemptActions; это дубли состояния фичи попытки, а не её контракта.
3. Читают это состояние через хост карточки только мост и его наследник: RecordCardHostBridge.cs:40-46, 55 (линзы), RecordCardLoader.cs использует линзы scorer, lastScore, attemptOpen, coverageSum, coverageCount, lastScoredT, ghostLen, attemptParams. Feature, Speed и Start этих членов не касаются.

## Вопрос 7: дубли деклараций с IHistoryHost (Features/IHistoryHost.cs)

| имя | IRecordCardHost | IHistoryHost | тип и доступ |
|---|---|---|---|
| Catalog | 50 (get;set) | 24 (get) | тип совпадает, доступ нет |
| Track | 67 (get;set) | 30 (get) | тип совпадает, доступ нет |
| UiMode | 91 (get) | 32 (get) | совпадают |
| AttemptOpen | 53 (get;set) | 34 (get;set) | совпадают |
| LastScore | 52 (get;set) | 36 (get) | тип совпадает, доступ нет |
| CoverageSum | 54 (get;set) | 38 (get) | тип совпадает, доступ нет |
| CoverageCount | 55 (get;set) | 40 (get) | тип совпадает, доступ нет |
| DuoPlayers | 98 (get) | 46 (get) | совпадают |
| Opts | 49 (get;set) | 48 (get) | тип совпадает, доступ нет |
| SpeedFactor | 59 (get;set) | 50 (get) | тип совпадает, доступ нет |
| DuoAttemptOn | 104 (метод) | 42 (метод) | сигнатура совпадает |

Итого 11 дублей: 4 с одинаковым доступом (UiMode, AttemptOpen, DuoPlayers, DuoAttemptOn), 7 где IHistoryHost разрешает только чтение. Остальные члены IHistoryHost (AdvisorAutoEnabled, Advisor, Dispatcher, SayDebug, ProfilesPath, Profiles) в IRecordCardHost не повторяются.

## Вопрос 8: тесты (tests/DanceLab.View.Tests)

Три заглушки, каждая реализует все 50 членов явно:

1. RecordCardFeatureTests.Helpers.cs:35, StubHost (реализации 87-142). Тесты partial-класса читают 39 членов поимённо: Opts, Catalog, Scorer, LastScore, AttemptOpen, CoverageSum, CoverageCount, LastScoredT, GhostLen, CardSeq, SpeedFactor, PreviewOfferShownSeq, SecondViewCorrections, CurrentVideoFile, ViewCount, ReferenceGroundShift, History, Track, CamTracks, Follower, AttemptParams, CurrentMusicFile, MusicEnded, MediaGeneration, LastVideoSeconds, Media, SpeedMedia, Ghost, SecondSceneCanvases, ZoneGhostLeft, ZoneGhostRight, MediaOk, VideoOk, SpeedSoundFile, CurrentCamera, ViewCamera, UiMode, RestartClockGuardUtc, FallbackClock; не читают Status, ShowSpeed, CurrentVideoFile2, MusicTailClock, DuoPlayers, ClockSeconds, LoadCamRoot, RepoRoot (Media2 и Media2Ok по grep однозначно не отделились: имена значений дробятся на цифре).
2. RecordCardStartTests.Fakes.cs:23, SplitHost (реализации 76-134). RecordCardStartTests.cs читают 7: CardSeq, Opts, PreviewOfferShownSeq, MediaOk, DuoPlayers, History, DuoAttemptOn. Тот же SplitHost используется в RecordCardLoaderSecondSceneTests.cs:109 (new SplitHost), тест читает SecondSceneCanvases через cast ((IRecordCardHost)host), строка 113.
3. RecordCardSpeedTests.Fakes.cs:95, StubHost (реализации 115-171). RecordCardSpeedTests.cs читают 11: SpeedFactor, ViewCount, MusicEnded, Media, Media2, MediaOk, Media2Ok, RestartClockGuardUtc, ShowSpeed (счётчик ShowSpeedCalls), FallbackClock, MusicTailClock.

Заглушек IRecordCardHost больше нет; RecordCardLoaderTests.cs строит хост через Rig (строки 19, 61: host = state.Item2), своего класса-заглушки интерфейса в RecordCardLoaderTests.Fakes.cs нет.

## Вопрос 9: размеры (node .pm/locfile.cjs, первое число, LOC)

1. Features/IRecordCardHost.cs 83, Features/IHistoryHost.cs 26, Features/RecordCardHostBridge.cs 77, Features/RecordCardLoader.cs 159.
2. Потребители: Features/RecordCardFeature.cs 137, Features/RecordCardSpeed.cs 96, Features/RecordCardStart.cs 94 (мост и загрузчик в п.1).
3. Сверх брифа: MainWindow.Card.cs 121, Attempt/IAttemptActions.cs 25, Features/IHistoryActions.cs 11.

## Не подтвердил

1. camelCase-имён в IRecordCardHost нет (бриф допускал их возможными), все 50 PascalCase.
2. Мёртвых членов нет (контекст брифа предполагал возможные): каждый член имеет читателя, см. вопрос 3.
3. Мост пересылает не только члены хоста: 12 методов уходят к IAttemptActions, IViewsActions, IMediaActions через фабрики, хост для них не нужен.

## Заметки

1. Поверхность сужается по потребителям: Speed читает 11 членов, Start 13, Feature 14, ветка мост-загрузчик 36, то есть больше половины интерфейса держит только пара мост-загрузчик.
2. Медиа-пятёрка (Media, Media2, MediaOk, Media2Ok, ViewCount) читается всеми четырьмя самостоятельными потребителями, это ядро пересечения.
3. После T112a3 поимённых слоёв secondUserLeft/secondUserRight в интерфейсе нет; вторая сцена идёт одним членом SecondSceneCanvases (IRecordCardHost.cs:82, мост 63, окно 78, тест 113).
