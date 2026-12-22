# Разведка: правило 10 (носители, звук, часы) из AttemptFeature - группа 1

Копия репозитория: C:\work\dancelab-wt\exp10y
HEAD: c01ef66bed774e1c8e0b774a736d84c9ca45404c
Дата: 2026-12-22
Формат: семь секций, каждая строка с файл:строка на HEAD c01ef66 копии. Пути от корня репозитория.

## 1. Хранение: объявления полей окна и прямые обращения

| имя | файл:строка | объявление | инициализатор | readonly |
|---|---|---|---|---|
| speedSoundFile | MainWindow.cs:252 | private string? | нет | нет |
| speedSoundStep | MainWindow.cs:253 | private double | = 1.0 | нет |
| speedSoundOpened | MainWindow.cs:254 | private bool | нет | нет |
| speedSoundAppliedUtc | MainWindow.cs:258 | private DateTime | нет | нет |
| speedSoundPendingSource | MainWindow.cs:259 | private string? | нет | нет |
| media2Ok | MainWindow.cs:311 | private bool | нет | нет |
| fallbackClock | MainWindow.cs:850 | private readonly StopwatchLike | = new StopwatchLike() | да |
| mediaOk | MainWindow.cs:938 | private bool | нет | нет |
| videoOk | MainWindow.cs:939 | private bool | нет | нет |
| currentMusicFile | MainWindow.cs:957 | private string? | нет | нет |
| musicEnded | MainWindow.cs:961 | private bool | нет | нет |
| musicTailClock | MainWindow.cs:963 | private readonly StopwatchLike | = new StopwatchLike() | да |
| mediaGeneration | MainWindow.cs:965 | private int | нет | нет |
| speedFactor | MainWindow.cs:968 | private double | = 1.0 | нет |

Побочное: MainWindow.cs:958 - internal string? CurrentMusicFileForChecks => currentMusicFile (только чтение, комментарий: для Regression/CatalogBrowseRegression К16-cat1).

Прямые обращения вне явных реализаций интерфейсов (R - чтение, W - запись или вызов метода часов):

| файл:строка | имя | R/W | где (обработчик или метод) |
|---|---|---|---|
| MainWindow.cs:1245 | mediaOk | W | лямбда media.MediaOpened (1243) |
| MainWindow.cs:1246 | speedFactor | R | media.MediaOpened |
| MainWindow.cs:1249 | videoOk | R | media.MediaOpened |
| MainWindow.cs:1291 | media2Ok, videoOk | R | media.MediaOpened |
| MainWindow.cs:1317 | media2Ok | W | media2.MediaOpened (1315) |
| MainWindow.cs:1318 | speedFactor | R | media2.MediaOpened |
| MainWindow.cs:1335 | media2Ok | W | media2.MediaFailed (1333) |
| MainWindow.cs:1344 | videoOk | R | media.MediaEnded (1341) |
| MainWindow.cs:1350 | musicTailClock | W (.Restart) | media.MediaEnded |
| MainWindow.cs:1351 | musicTailClock | W (.SetRate) | media.MediaEnded |
| MainWindow.cs:1351 | speedFactor | R | media.MediaEnded (аргумент SetRate) |
| MainWindow.cs:1352 | musicEnded | W | media.MediaEnded |
| MainWindow.cs:1364 | speedSoundOpened | W | speedMedia.MediaOpened (1362) |
| MainWindow.cs:1374 | speedSoundFile | R | speedMedia.MediaOpened |
| MainWindow.cs:1376, 1380 | speedSoundStep | R | speedMedia.MediaOpened |
| MainWindow.cs:1388 | speedSoundFile | R | speedMedia.MediaFailed (1383) |
| MainWindow.cs:1389 | speedSoundStep | R | speedMedia.MediaFailed |
| MainWindow.cs:958 | currentMusicFile | R | свойство CurrentMusicFileForChecks |
| MainWindow.Input.cs:777, 781, 782, 788, 789, 795 | speedFactor | R | StepSpeedVoice (774) |
| MainWindow.Input.cs:914 | speedFactor | R | SetUiMode (859) |
| MainWindow.Startup.cs:302 | mediaOk | R | ApplyStartup (39) |
| MainWindow.Startup.cs:717 | videoOk | R | ApplyStartup |
| MainWindow.Startup.cs:813 | mediaOk, videoOk | R | TickCore (769) |
| MainWindow.Startup.cs:924, 926 | mediaOk; fallbackClock | R | ClockSeconds (914) |
| MainWindow.Startup.cs:934, 936 | musicEnded; musicTailClock | R | ClockSeconds |
| MainWindow.Startup.cs:955 | mediaOk, videoOk, musicEnded | R | GuardRestartClock (953) |
| MainWindow.Startup.cs:978 | speedFactor | R | GuardRestartClock |
| MainWindow.Duo.cs:283 | videoOk | R | UpdateDuoLayout (256) |
| MainWindow.Play.cs:105 | musicTailClock | R | ленивое свойство attemptMusicTailClock (обёртка IAttemptClock) |
| MainWindow.Play.cs:109 | fallbackClock | R | ленивое свойство attemptFallbackClock |
| MainWindow.Card.cs:99 | fallbackClock | R | ленивое свойство fallbackClockForward |
| MainWindow.Card.cs:101 | musicTailClock | R | ленивое свойство musicTailClockForward |
| MainWindow.Card.cs:128, 133 | window.fallbackClock, window.musicTailClock | W (.Restart/.SetRate) | вложенный класс ClockForward (115) |

Комментарии без обращений: MainWindow.cs:1183, 1279; MainWindow.Startup.cs:831.

## 2. Контракты с членами с прописной буквы

| контракт (файл) | члены: строка, доступ | явная реализация в окне | пересылка во фиче |
|---|---|---|---|
| IAttemptHost (Attempt/IAttemptHost.cs) | MediaOk 36 get; Media2Ok 37 get; VideoOk 38 get; MusicEnded 39 get/set; SpeedFactor 40 get; MediaGeneration 41 get/set; CurrentMusicFile 42 get; SpeedSoundFile 43 get; SpeedSoundOpened 44 get/set; SpeedSoundStep 45 get; SpeedSoundAppliedUtc 46 set; SpeedSoundPendingSource 47 set; MusicTailClock 54 get (IAttemptClock); FallbackClock 55 get | MainWindow.Play.cs:234-245 (по порядку декларации), 252-253 (MusicTailClock => attemptMusicTailClock, FallbackClock => attemptFallbackClock) | AttemptFeature.cs:71-93 (закрытые свойства-пересылки к host; часы 92-93) |
| IMediaHost (Features/MediaFeature.cs:36) | MediaOk 62 get; VideoOk 63 get; MusicEnded 64 get; Media2Ok 65 get; CurrentMusicFile 67 get; MediaGeneration 68 get; SpeedFactor 69 get; SpeedSoundFile 75 get/set; SpeedSoundStep 76 get/set; SpeedSoundOpened 77 get/set; SpeedSoundAppliedUtc 81 get/set; SpeedSoundPendingSource 82 get/set | MainWindow.Media.cs:65-72, 78-86; SetTailClockRate 52 (=> musicTailClock.SetRate); IGameChecks 91-92 | нет (фича-владелец читает host напрямую) |
| IRecordCardHost (Features/RecordCardFeature.cs:77) | SpeedFactor 94 get/set; CurrentMusicFile 106 get/set; MusicEnded 107 get/set; MediaGeneration 108 get/set; MediaOk 118 get/set; VideoOk 119 get/set; Media2Ok 120 get/set; SpeedSoundFile 121 get; FallbackClock 129 get (IRecordCardClock); MusicTailClock 130 get | MainWindow.Card.cs:56, 68-70, 80-83, 88-89 | RecordCardFeature.cs:201-202 (конструктор, поля 225-226), 231, 243-245, 256-259 |
| IViewsHost (Features/ViewsFeature.cs:51) | VideoOk 71 get; MediaOk 72 get; MusicEnded 74 get; Media2Ok 82 get/set | MainWindow.Views.cs:78-79, 81, 89 | ViewsFeature.cs:207-208, 210, 218 |
| IPlaybackOwner (Attempt/IPlaybackOwner.cs) | MediaOk 12 get; Media2Ok 14 get; VideoOk 16 get; MusicEnded 18 get; SpeedFactor 20 get; SpeedSoundFile 28 get; SpeedSoundStep 30 get; SpeedSoundOpened 32 get; MusicTailClock 38 get (IAttemptClock) | окно не реализует | AttemptFeature.cs:1062-1075 (явная реализация, каждая строка через пересылки 71-93) |
| IRestartOwner (Attempt/IRestartOwner.cs) | MediaOk 19 get; Media2Ok 20 get; VideoOk 21 get; MusicEnded 22 get/set; CurrentMusicFile 24 get; MediaGeneration 25 get/set; SpeedSoundFile 26 get; SpeedSoundStep 27 get; SpeedSoundOpened 28 get/set; SpeedSoundAppliedUtc 29 set; SpeedSoundPendingSource 30 set; FallbackClock 43 get | окно не реализует | AttemptFeature.cs:1089-1115 |
| IGameChecks (Regression/GameChecks.cs:16) | SetMediaOk(bool) 25; SetMusicEnded(bool) 28 | MainWindow.Media.cs:91-92 (MainWindow объявлен с IGameChecks: MainWindow.Media.cs:21); свойство private IGameChecks Checks => this - GameChecks.cs:38 | нет |
| IHistoryHost (Features/HistoryFeature.cs:40) - дополнительно найден поиском | SpeedFactor 76 get | MainWindow.Advisor.cs:80 | нет |
| IRecordCardClock (Features/RecordCardFeature.cs:142) | Restart 144; SetRate 145 | MainWindow.Card.cs:115-134 (класс ClockForward) | поля RecordCardFeature.cs:225-226 |
| IAttemptClock (Attempt/IAttemptClock.cs:9) | SetRate 12; Restart 15 | MainWindow.Play.cs:148-157 (класс AttemptClockForward) | свойства AttemptFeature.cs:92-93 |

## 3. Читатели и писатели через контракты вне окна

Features/AttemptFeature.cs - пересылки к IAttemptHost (R, кроме указанных): 71 mediaOk=>host.MediaOk; 72 media2Ok; 73 videoOk; 77 musicEnded get/set; 78 speedFactor; 79 mediaGeneration get/set; 80 currentMusicFile; 81 speedSoundFile; 82 speedSoundOpened get/set; 83 speedSoundStep; 84 speedSoundAppliedUtc set-only; 85 speedSoundPendingSource set-only; 92 musicTailClock; 93 fallbackClock. Использование в телах: 235 videoOk R + mediaOk R (StartDuoAttempt); 425 mediaOk R (UpdateGameChrome); 436 speedFactor R (UpdateGameChrome); 884 speedFactor R (RecomputeStopPoseIntervals).

Attempt/AttemptRestart.cs - через owner (IPlaybackOwner/IRestartOwner): 81 MediaOk R (StartAttempt, 71); 89 Media2Ok R (StartAttempt); 94 SpeedSoundFile R (StartAttempt); 172 MediaOk R, VideoOk R (CountdownTick, 113 - диагностика); 173 MusicEnded R; 174 SpeedSoundOpened R, SpeedSoundStep R; 186 MusicEnded W (CountdownTick); 248 MediaOk R (CountdownRestart, 243); 250 FallbackClock.Restart() W (CountdownRestart).

Attempt/StopPoseWatcher.cs:76, 80 - speedFactor это имя параметра RecomputeIntervals(CanonicalTrack?, double speedFactor), не член контракта (ложное совпадение поиска).

Features/MediaFeature.cs - все через host:

| метод (строка) | обращения |
|---|---|
| ApplyVideoLayout (185) | 187 VideoOk R |
| EnsureMusicOpenedAsync (222) | 224 MediaGeneration R; 227 MediaOk R; 243 MediaOk R, MediaGeneration R |
| EndPreview (291) | 295 MediaOk R; 301 Media2Ok R; 306 SpeedSoundFile R; 311 MusicEnded R |
| WritePreviewRow (356) | 369 SpeedFactor R |
| ApplySpeedSound (399) | 417-419 SpeedSoundFile R, SpeedSoundStep R; 434 SpeedSoundOpened W; 435 SpeedSoundAppliedUtc W; 437 SpeedSoundFile W; 438 SpeedSoundStep W; 442 SpeedSoundPendingSource W; 444-445 SpeedSoundOpened R, SpeedSoundAppliedUtc R; 452 SpeedSoundAppliedUtc W; 455 SpeedSoundPendingSource W |
| RemoveSpeedSound (479) | 481 SpeedSoundFile R; 487 SpeedSoundFile W; 488 SpeedSoundStep W; 489 SpeedSoundOpened W; 491 SpeedSoundPendingSource W |
| TrackSpeedSound (512) | 516-519 SpeedSoundPendingSource R и W; 526 SpeedSoundFile R, SpeedSoundOpened R; 531 MediaOk R, MusicEnded R; 538 SpeedSoundStep R и host.ClockSeconds() |
| SpeedSoundStep (562) | 566 SpeedFactor R |
| SpeedSoundName (588) | 590-592 CurrentMusicFile R |
| UpdateSoundStatusLine (605) | 608 SpeedSoundFile R; 610 SpeedSoundStep R; 612 SpeedFactor R |

Features/RecordCardFeature.cs: конструктор 201 FallbackClock R, 202 MusicTailClock R (поля 225-226); пересылки-свойства 231 speedFactor get/set, 243 currentMusicFile get/set, 244 musicEnded get/set, 245 mediaGeneration get/set, 256 mediaOk get/set, 257 videoOk get/set, 258 media2Ok get/set, 259 speedSoundFile R.

Features/ViewsFeature.cs: пересылки 207 videoOk R, 208 mediaOk R, 210 musicEnded R, 218 media2Ok get/set.

Features/HistoryFeature.cs: 366 host.SpeedFactor R - AppendAttemptCore (336).

Login/*.cs, PreGameChrome*.cs, SceneSetup/*.cs, Input/*.cs - 0 обращений (grep по всем 26 именам). Остальные файлы tools/player_trial (кроме Regression/ и Shots/ и перечисленных выше) - 0 обращений; MainWindow*.cs вне явных реализаций - см. секцию 1.

## 4. Regression/ и Shots/

Все файлы Regression/*.cs и Shots/GameShots.cs - partial class MainWindow (CaptureRegression.cs:35, CatalogRegression.cs:35, MusicRegression.cs:35, MediaRegression.cs:35, Drivers.cs:35, DuoRegression.cs:35, GameShots.cs:35, UiRegression.cs:35, PreGameRegression.cs:35, GameChecks.cs:34): обращения к строчным именам - прямые обращения к полям окна того же класса.

| файл | строки (все R, кроме отмеченных) |
|---|---|
| Regression/CatalogRegression.cs | 133, 139, 145, 354, 360, 363, 367, 443, 448, 449, 453, 454, 462, 463 (currentMusicFile); 176, 179 (mediaOk, videoOk); 360, 363, 368, 450, 464 (videoOk) |
| Regression/DuoRegression.cs | 726, 1091-1092 (mediaOk); 728, 732 (mediaOk, videoOk); 834, 1040, 1043 (media2Ok); 1016, 1020-1021 (videoOk) |
| Regression/MediaRegression.cs | 70, 252-253 (mediaOk); 83-84, 87-88, 109, 159, 161, 245, 249, 251 (media2Ok); 205-209, 232-234 (speedSoundFile; 205 и speedSoundOpened) |
| Regression/MusicRegression.cs | 91, 286, 375, 475 (mediaOk); 211-217, 300-303, 401-412 (speedSoundFile; 211 и 300 - вместе speedSoundOpened); 288, 377 (speedSoundOpened); 289, 378 (speedSoundStep); 460-463 (currentMusicFile); 481-482 (musicEnded) |
| Regression/PreGameRegression.cs | 2016, 2022, 2029, 2030, 2033, 2034, 2038, 2039, 2353-2355, 2508, 2515 (speedFactor); 2156, 2316-2319, 2338, 2368, 2379, 2491, 2527 (mediaOk; 2156 и 2316-2319 вместе videoOk) |
| Regression/UiRegression.cs | 113, 770, 896, 1132 (mediaOk); 118, 127, 264-265, 275-276, 473, 601, 606, 701, 712 (media2Ok); 134, 136, 323, 325, 560, 1248, 1250 (speedFactor); 769-770 (videoOk) |
| Shots/GameShots.cs | 112, 122, 134, 149, 164, 175, 199, 371 (mediaOk; ApplyGameStateForShot и RunTourAsync); 303 (speedSoundFile, RunTourAsync); 602 (videoOk, mediaOk; BuildTourRow) |

Писатели: MusicRegression.cs:471 fallbackClock.Restart() (вызов метода часов у поля окна); MusicRegression.cs:469-470 Checks.SetMusicEnded(false), Checks.SetMediaOk(false) и GameShots.cs:368 Checks.SetMediaOk(false) - запись через IGameChecks. Остальные обращения секции - только чтение (условия WaitFor, Assert, Say-диагностика).

Regression/GameChecks.cs:25, 28 - объявления SetMediaOk/SetMusicEnded (интерфейс внутри partial MainWindow); GameChecksTests.cs:31 фиксирует список членов.

## 5. Владелец по спеке: MediaFeature и часы

| факт | значение |
|---|---|
| файл, размер | tools/player_trial/Features/MediaFeature.cs, 706 строк (wc -l) |
| поля класса | const SpeedSoundOpenTimeoutSec = 3.0 (124); const SpeedSoundOpenRetries = 5 (125); readonly IMediaHost host (127); readonly IMediaView game (128); readonly Func<IAttemptActions> attemptFactory (129); readonly Func<IRecordCardActions> cardFactory (130); readonly Func<IHistoryActions> historyFactory (131); readonly Func<ILoginActions> loginFactory (132); readonly MediaElement media (133); readonly TextBlock soundValue (134); ленивые свойства Attempt/Card/History/Login (137-143). Состояния 14 имён у фичи нет: заголовок файла, строки 3-5 - «Состояния у фичи нет: поля области остаются в окне» |
| конструктор | MediaFeature.cs:145-157: (IMediaHost host, IMediaView game, MediaElement media, TextBlock soundValue, Func<IAttemptActions> attempt, Func<IRecordCardActions> card, Func<IHistoryActions> history, Func<ILoginActions> login) |
| кто создаёт и где хранится | MainWindow.Media.cs:23 (private MediaFeature? _mediaFeature); 28-29 (ленивое свойство mediaFeature => _mediaFeature ??= new MediaFeature(this, game, media, soundValue, () => attemptFeature, () => recordCard, () => historyFeature, () => login)) |
| IMediaHost полный список | методы: 38 ClockSeconds(), 39 DuoAttemptOn(), 40 SayDebug(string), 41 RepoRoot(), 42 RestartDiag(string, string), 43 ShowPreviewDoneScreen(), 44 PreviewHistoryUpdated(IReadOnlyList<TrialAttempt>), 45 SetTailClockRate(double), 46 DuoProfileIds(); свойства: 49 Opts get, 50 UiMode get, 51 Profiles get, 52 Catalog get, 53 History get/set, 54 HistoryOwner get, 55 DemoHistory get, 59 PreviewMode get; носители: 62 MediaOk get, 63 VideoOk get, 64 MusicEnded get, 65 Media2Ok get, 66 ViewCount get, 67 CurrentMusicFile get, 68 MediaGeneration get, 69 SpeedFactor get, 70 Media2 get, 71 SpeedMedia get, 72 VideoPanel get, 73 GhostPanel get, 74 SecondViewPanel get, 75 SpeedSoundFile get/set, 76 SpeedSoundStep get/set, 77 SpeedSoundOpened get/set, 78 SpeedSoundFailedFile get/set, 79 SpeedSoundFailedStep get/set, 80 SpeedSoundFailMessage set, 81 SpeedSoundAppliedUtc get/set, 82 SpeedSoundPendingSource get/set, 83 SpeedSoundRetries get/set |
| IAttemptClock | Attempt/IAttemptClock.cs:9-16: SetRate(double) 12, Restart() 15; окно отдаёт адаптеры над вложенным StopwatchLike |
| обёртки для AttemptFeature | MainWindow.Play.cs:104-105 attemptMusicTailClock => new AttemptClockForward(musicTailClock); 108-109 attemptFallbackClock => new AttemptClockForward(fallbackClock); класс AttemptClockForward 148-157 (поле StopwatchLike clock; Restart => clock.Restart() 154; SetRate(rate) => clock.SetRate(rate) 156); раздача: IAttemptHost.MusicTailClock/FallbackClock => MainWindow.Play.cs:252-253 |
| IRecordCardHost.MusicTailClock/FallbackClock | декларация RecordCardFeature.cs:129-130; интерфейс IRecordCardClock 142-146 (Restart 144, SetRate 145); окно: MainWindow.Card.cs:88-89, ленивые свойства 98-101, класс ClockForward 115-134 (флаг fallback: Restart 126-129 и SetRate 131-134 выбирают window.fallbackClock или window.musicTailClock) |
| кто реализует IRecordCardClock | MainWindow.Card.cs:115 (ClockForward); тест RecordCardFeatureTests.cs:57 (StubClock; экземпляры Fallback/MusicTail 214-215, отдача 261-262) |
| кто реализует IAttemptClock | MainWindow.Play.cs:148 (AttemptClockForward); тесты: StubAttemptHost.cs StubAttemptClock (поля 56-57, создание 74-75), RestartOwnerStub.cs:60 (CountingClock), AttemptPlaybackTests.cs:174 (StubClock), RestartMediaTests.cs (StubClock) |

## 6. Тесты tests/DanceLab.View.Tests/

| файл:строка (класс) | интерфейс | что задают и возвращают эти члены |
|---|---|---|
| StubAttemptHost.cs:18 (StubAttemptHost) | IAttemptHost | поля-значения 31-37: MediaOkValue=false, VideoOkValue=false, Media2OkValue=false, MusicEndedValue=false, SpeedFactorValue=1.0, MediaGenerationValue, CurrentMusicFileValue=null, SpeedSoundFileValue=null, SpeedSoundOpenedValue=false, SpeedSoundStepValue=1.0; часы 56-57 (StubAttemptClock), создаются 74-75; члены 96-107: MusicEnded get/set 99, MediaGeneration get/set 101, SpeedSoundOpened get/set 104, SpeedSoundAppliedUtc set{} 106 (игнорирует значение), SpeedSoundPendingSource set{} 107; 114-115 MusicTailClock/FallbackClock |
| MediaFeatureTests.cs:35 (StubMediaHost) | IMediaHost | поля-значения 52-64 (SpeedSoundAppliedUtcValue=default 63, SpeedSoundPendingSourceValue=null 64); члены 113-120 (MediaOk 113, VideoOk 114, MusicEnded 115, Media2Ok 116, CurrentMusicFile 118, MediaGeneration 119, SpeedFactor 120), 126-133 (SpeedSoundFile/Step/Opened get/set, SpeedSoundAppliedUtc get/set 132, SpeedSoundPendingSource get/set 133); помощник Run задаёт host.VideoOkValue (248) |
| RecordCardFeatureTests.cs:167 (StubHost) | IRecordCardHost | значения 182-209: SpeedFactorValue 182, CurrentMusicFileValue 194, MusicEndedValue 195, MediaGenerationValue 196, MediaOkValue 206, VideoOkValue 207, Media2OkValue 208, SpeedSoundFileValue 209; члены 229, 241-243, 253-256; часы StubClock 57, экземпляры Fallback/MusicTail 214-215 => 261-262 |
| ViewsFeatureTests.cs:85 (FakeHost) | IViewsHost | авто-свойства 106 VideoOk, 107 MediaOk, 109 MusicEnded, 117 Media2Ok; тест 272 задаёт host.VideoOk = false |
| RestartOwnerStub.cs:15 (RecordingRestartOwner) | IRestartOwner | авто-свойства 19-24 (MediaOk, Media2Ok, VideoOk, MusicEnded, SpeedSoundOpened; MediaGeneration, CurrentMusicFile 22; SpeedSoundFile, SpeedSoundStep = 1.0 23; SpeedSoundAppliedUtc set{} и SpeedSoundPendingSource set{} 24); FallbackClock => Clock 39; CountingClock 60 |
| AttemptPlaybackTests.cs:150 (RecordingOwner) | IPlaybackOwner | авто-свойства 154-161 (MediaOk, Media2Ok, VideoOk 154; MusicEnded, SpeedSoundOpened 155; SpeedFactor = 1.0, SpeedSoundStep = 1.0 156; SpeedSoundFile 159; MusicTailClock = new StubClock 161); StubClock 174 |
| RestartMediaTests.cs (вложенный owner 157-176) | IRestartOwner | MediaOk 159, MediaGeneration 160, CurrentMusicFile/SpeedSoundFile 161, SpeedSoundOpened 162, SpeedSoundAppliedUtc set => SpeedSoundWritten = true 163, SpeedSoundPendingSource set => сохраняет значение 164, FallbackClock 171, MusicEnded 175, SpeedSoundStep = 1.0 176 |
| HistoryFeatureTests.cs (заглушка IHistoryHost) | IHistoryHost | поле SpeedFactorValue = 1.0 (74), член SpeedFactor => SpeedFactorValue (99) |

Тесты, которые задают или читают значения:

| тест (файл:строки) | что делает |
|---|---|
| MediaFeatureTests.cs:312 StopPreviewByButton_EndsPreviewWithExpectedCalls | host.MediaOkValue = true |
| MediaFeatureTests.cs:346-355 SpeedSoundStep_MatchesSpeedStepsOnly | host.SpeedFactorValue = 1.5 / 1.0 / 0.9; читает feature.SpeedSoundStep() |
| MediaFeatureTests.cs:377-379 SpeedSoundName_FromMusicFileOrSeq | host.CurrentMusicFileValue = путь, затем null |
| MediaFeatureTests.cs:391-398 UpdateSoundStatusLine_SwitchesCaption | host.SpeedSoundFile = "x.wav" / null; SpeedFactorValue 1.5 / 1.0 |
| MediaFeatureTests.cs:479-480 RemoveSpeedSound_WithoutActiveSound_IsNoop | читает host.SpeedSoundFile (null) и host.SpeedSoundStep (1.0) |
| RecordCardFeatureTests.cs:393 StartFromCard_FirstStart_ShowsPreviewOffer_AndRecordsIt | host.MediaOkValue = true |
| RecordCardFeatureTests.cs:447 BackToLibrary_ResetsPlaybackState_AndRoutesToMenu | host.MediaOkValue = true |
| ViewsFeatureTests.cs:272 VoiceViewAngle_OnPause_SameCamera_ClosesCameraScreensOnly | host.VideoOk = false |
| AttemptStepTests.cs:56, 71, 105, 125 (TogglePlay_Pause_WritesPauseMenu_Resume_WritesPlaying; FireStopPose_WritesPauseMenuStop; StartAttempt_PausedThen_Countdown_Or_WaitStartPose; ResumeFromPause_NoRollback_Playing_WithRollback_Prepare) | host.MediaOkValue = true в четырёх тестах |
| AttemptPlaybackTests.cs:72 TogglePlay_Guards_Quiet | owner.MediaOk = true |
| AttemptPlaybackTests.cs:138 FinishPlayback_OnPause_WritesFinalViaOwner | owner.MediaOk = true |
| AttemptRestartTests.cs:78 CountdownTick_ToZero_RestartsFromZero | читает owner.MusicEnded (False после тика) |
| RestartMediaTests.cs:40-48, 59-65 | owner.CurrentMusicFile = "mLO1.wav", owner.MediaGeneration = 5; читает owner.MediaGeneration (6 и 1) и флаги записей |
| RestartMediaTests.cs:71-80 FromZero_NoMedia_NoMusic_OnlyFallbackClockRestarts | читает owner.MediaGeneration (0) |
| RestartMediaTests.cs:91-105 | owner.MediaOk = true |
| RestartMediaTests.cs:114-129 FromZero_MusicRunning_SpeedSound_ReopensBoth | owner.MediaOk = true, owner.SpeedSoundFile = "x.wav", owner.SpeedSoundOpened = true; читает owner.SpeedSoundOpened (false), SpeedSoundPendingSourceValue ("x.wav"), SpeedSoundWritten (true) |
| RestartMediaTests.cs:139-145 | owner.MediaOk = true; читает SpeedSoundWritten (false) |
| GameChecksTests.cs:31 | список членов IGameChecks: "StagePlay", "SetMediaOk", "SetMusicEnded", "SetGesturesFrozen" |

Число строк с упоминанием (границы слов): MediaFeatureTests.cs - MediaOk 1, Media2Ok 1, VideoOk 1, MusicEnded 1, SpeedFactor 1, MediaGeneration 1, CurrentMusicFile 1, SpeedSoundFile 4, SpeedSoundOpened 2, SpeedSoundStep 5, SpeedSoundAppliedUtc 1, SpeedSoundPendingSource 2. RecordCardFeatureTests.cs - по 1: MediaOk, Media2Ok, VideoOk, MusicEnded, SpeedFactor, MediaGeneration, CurrentMusicFile, SpeedSoundFile, MusicTailClock, FallbackClock. ViewsFeatureTests.cs - VideoOk 2, MediaOk 1, MusicEnded 1, Media2Ok 1. StubAttemptHost.cs - по 1 всех 14. RestartOwnerStub.cs - по 1 из 14, FallbackClock 2. RestartMediaTests.cs - MediaOk 5, Media2Ok 2, VideoOk 4, MusicEnded 1, MediaGeneration 5, CurrentMusicFile 3, SpeedSoundFile 2, SpeedSoundOpened 3, SpeedSoundStep 1, SpeedSoundAppliedUtc 2, SpeedSoundPendingSource 1, FallbackClock 1. AttemptPlaybackTests.cs - MediaOk 5, Media2Ok 1, VideoOk 1, MusicEnded 1, SpeedFactor 1, SpeedSoundFile 1, SpeedSoundOpened 1, SpeedSoundStep 1, MusicTailClock 1. AttemptRestartTests.cs - MediaOk 1, MusicEnded 2. HistoryFeatureTests.cs - SpeedFactor 1. GameChecksTests.cs - 1.

## 7. Шаблон по образцу T111f8aa (коммит 7dda025)

Коммит: 7dda025 (cherry-pick из 1abe44c) «правило 10, T111f8aa: состояние пола … хранится во фиче сцены SceneFeature, прежде это были поля окна».

Добавлено во фичу SceneFeature (SceneFeature.cs на HEAD):

| добавлено | строка |
|---|---|
| private long lastFloorSampleUs = -1 | 97 |
| private readonly List<double> floorAnkleHeights = new List<double>() | 98 |
| private bool ankleReady | 99 |
| private double ankleFloorYm | 100 |
| private readonly object floorYSync = new object() | 101 |
| private double? rawFloorY | 102 |
| private FloorSource floorSource = FloorSource.Estimating | 103 |
| private double floorYm | 104 |
| операция: internal double FloorYm => floorYm (чтение пола для окна) | 108 |
| операция: internal void ClearRawFloor() - тело двух блокировок окна StopAsync/StopNow (lock floorYSync, rawFloorY = null) | 112 |
| операция: internal void ResetFloor() - тело бывшего ResetBodyCalibration попытки | 122 |
| доступ тестов: 7 внутренних свойств ForChecks | 134-158 |
| член поверхности ISceneActions: double FloorYm { get; } | 71 (декларация 62-75) |
| член поверхности ISceneActions: void ResetFloor() | 74 |
| явные реализации: ISceneActions.FloorYm => floorYm; ISceneActions.ResetFloor() => ResetFloor() | 193, 195 |

Снято из узла и явных реализаций окна:

| снято | факт |
|---|---|
| IAttemptHost | потерял 8 членов пола; на HEAD в Attempt/IAttemptHost.cs вхождений "Floor" - 0 (grep) |
| ISceneHost | те же 8 членов удалены из декларации (диф 7dda025: LastFloorSampleUs, FloorAnkleHeights, AnkleReady, AnkleFloorYm, FloorYSync, RawFloorY, FloorSource, FloorYm) |
| явные реализации окна | MainWindow.Play.cs -8 строк, MainWindow.Scene3d.cs -8 строк, правки MainWindow.cs (диф 7dda025); два блока lock в StopAsync/StopNow заменены sceneFeature.ClearRawFloor() (MainWindow.Capture.cs) |
| пересылка, сохранённая в окне | MainWindow.cs:950 private double floorYm => sceneFeature.FloorYm; - имя прежнее, код тика, входа и обучения не менялся |
| AttemptFeature | 8 пересылок к хосту сняты (диф: -21 строка); ResetBodyCalibration зовёт Scene.ResetFloor(), StepUserBody читает Scene.FloorYm (коммит-сообщение 7dda025) |
| тесты | StubAttemptHost.cs -14 строк (8 членов и поля-значения), StubSceneHost то же; SceneFeatureTests расставляет и читает пол через 7 внутренних свойств ForChecks; AttemptActionsStubs.cs +2 |
| размеры файлов | SceneFeature.cs 227 -> 264 строк кода; AttemptFeature.cs 721 -> 704 (коммит-сообщение 7dda025) |
