# Факты: карта окна игрока для спеки архитектуры

Отчёт агента-исследователя (explorer), 2026-12-21. Бюджет 25 минут, израсходован полностью. Только чтение. Номера строк текущие
(MainWindow.cs = 20617 строк, PreGameChrome.cs = 8350 строк на момент снятия).

Порядок разделов в файле: A, D, E, B, C (запись шла по частям, все разделы на месте).


## A. Карта MainWindow.cs (20617 строк)

Формат: строки «от–до» | ответственность | методов (примерно).
Границы отрезков — по строкам объявлений методов (grep сигнатур) и полям.

| Строки | Ответственность | Методов |
|---|---|---|
| 1–41 | using, namespace | — |
| 42–1321 | поля, константы, кисти, WPF-контролы, вложенные типы: DuoDemoMatchKind (476), SceneSetupStage (749), SceneSetupPlace (768), Stage (944), AppMode (1272), UserBody (1049), StopwatchLike (1282), internal-гейты для тестов (GameGhost 527 и др.) | ~15 свойств |
| 1322–1325 | краткий ctor MainWindow(Options, seq) | 1 |
| 1326–2085 | **конструктор MainWindow(Options)** — 756 строк: сборка UI, тёмные стили применяются, все подписки 1448–2081 (см. C/B) | 1 |
| 2086–2310 | журнал сеанса: RegisterJournalWatchers 2086, PeopleWatch 2115, JournalSensor 2143, JournalHeadRange 2206, JournalCursor 2226, JournalHead 2245, JournalRememberPose 2260, JournalSampleHeadTick 2270, HoverWatch 2280, ButtonLabel 2287 | 10 |
| 2311–2372 | чтение журнала (PreviewSessionDirCount 2311, ReadJournalLines 2320), AttemptPlayersText 2340, StopSessionRecorder 2351 | 4 |
| 2373–2600 | окно и стиль: ApplyPlayArea 2373, ApplyFullScreen 2386, CreateDarkButtonStyle 2413, CreateDarkComboBoxStyle 2473, CreateDarkComboBoxItemStyle 2562 | 5 |
| 2601–2746 | библиотека и карточка записи: SetStatus 2601, OpenRecord 2610, TakesOf/TakeKey/ResolveTake, StartFromCard 2670, PreviewOfferWanted 2697, DismissPreviewOffer 2726 | 8 |
| 2747–2772 | BackToLibrary («к трекам») | 1 |
| 2773–2953 | профили: OpenProfiles 2773, CreateProfile 2786, EditProfile 2815, SelectProfile 2826, DeleteProfile 2866, ApplyProfiles 2875, SaveProfiles 2900, SayDebug 2916, HistoryPath, EnsureHistory 2933 | 10 |
| 2954–3234 | рекомендации и советчик (Advisor*): RefreshRecommendations 2960, EnsureDanceRefs 2984, OnPreGameScreenShown 3054, AdvisorOpenAndAsk 3098, AdvisorAskAsync 3137, DeleteHistoryFile 3214 | 12 |
| 3235–3368 | история попыток: AppendAttempt x2 3235/3246, AppendAttemptsForAll 3255, CatalogHistoryFields 3271, AppendAttemptCore 3314 | 5 |
| 3369–3517 | LoadRecord (141 строк) | 1 |
| 3518–3773 | видео-раскладка, второй ракурс, открытие музыки: ApplyVideoLayout 3518, UpdateSecondView 3557, ApplySecondViewSource 3640, SetViewCount 3709, EnsureMusicOpenedAsync 3742 | 6 |
| 3774–4477 | ApplyStartup — 702 строки: восстановление снимка --game-state / аргументов запуска | 1 |
| 4478–4602 | тики: OnTick 4478, TickCore 4491, LoadCamRoot 4576 | 3 |
| 4603–4770 | кадр и живой ход: StepVideoFrame 4603, UpdateLive 4650, StepUserBody 4725 | 4 |
| 4771–4916 | сброс отображения, калибровка: ResetUserDisplay 4771, ResetBodyCalibration 4799, CollectCalibration 4826, Median 4903 | 6 |
| 4917–5139 | HUD, игровой экран, пол: UpdateHud 4917, UpdateGameChrome 4971, LegHudLine 5003, CollectFloorSample 5035, RecalcFloor 5077, TrackFloorY 5096, UpdateFloor 5106, FloorHudLine 5126 | 8 |
| 5140–5294 | вид сцены и заголовки: UpdateScene 5140, OnModeChanged 5203, TitleEntry 5223, GameTrackTitle 5249 | 4 |
| 5295–5337 | экраны паузы ракурсов: OpenPauseCameraScreens 5295, RefreshPauseCameraScreens 5322, ClosePauseCameraScreens 5332 | 3 |
| 5338–5535 | ступени и вход: ShowPreGame 5338, ApplyStage 5345, ShowLogin 5359, ResetDuoLogin 5382, UpdateRitual 5412, DuoLoginEngaged 5438, UpdateLoginMode 5458, ApplyLoginPeople 5479, SwitchLoginMode 5511 | 9 |
| 5536–6022 | жестовая подсистема: UpdateGestures 5536 (130 строк), ScreenFits 5666, UpdateEdgePager 5696, UpdatePauseEdgePager 5743, BuildScreenZones 5791, CollectPauseGestureTargets 5843, NearestPoseForGestures 5884, GestureBodyIdForDuo 5949, GestureDuoSlotViews 5968, CollectGestureTargets 5982/5989 | 11 |
| 6023–6374 | «да/нет» и обучение: AnswerHead 6023, OnGestureShake 6047 (75 строк), TutorialDue 6124, TutorialDt 6131, SceneDt 6143, OpenTutorial 6152, OpenTutorialFromHeader 6163, StartTutorialStep 6169, ShowTutorialStep 6188, TutorialUserFrame 6198, StepTutorial 6222, OnGestureActivated 6268, NextTutorialStep 6285, FinishTutorial 6305, ToggleTutorialSpeaker 6329 | 15 |
| 6343–6381 | голос-статус: UpdateVoice 6343, OnVoiceStatusChanged 6368, ToggleVoice 6375 | 3 |
| 6382–6498 | **OnVoiceCommand** — маршрутизация голоса (116 строк) | 1 |
| 6499–6646 | скорость голосом и поиск контролов: StepSpeedVoice 6499, ReadWavPcm16 6527, VoiceFixturePath 6551, FindButtonByText 6575, ButtonContentText 6602, FindTextBox 6614 | 6 |
| 6647–6769 | драйвер жестов и снимки жестов: GestureScreenPlane 6647, GestureAimAt 6686, GesturePointAt 6693, DriveGestures 6702, WithHeadShift 6714, ApplyGestureShot 6732, ApplyTutorialShot 6753 | 7 |
| 6770–7157 | ритуал: StepRitual 6770 (153), StepRitualDuo 6932 (144), UpdateDuoLoginPanel 7082, DuoSlotButtonsFor 7110, DuoPlaceKindFor 7133 | 5 |
| 7158–7371 | ответы входа вдвоём: ApplyDuoAnswer 7158, StepDuoHead 7204, DriveDuoHead 7222, DuoLineText 7233, SlotUserFrame 7289, CollectBodySpots 7312, DemoDuoMatch 7336 | 7 |
| 7372–7593 | вход вдвоём: EnterDuo 7372, EnterSolo 7430, AcceptDuoSlot 7455, OpenDuoSlotProfiles 7472, OpenDuoSlotNewProfile 7481, SetPlayersCount 7490, DuoHeaderText 7497, StartDuoDemo 7516, FillDemoPlayer 7528, AttemptBodySpots 7555 | 12 |
| 7594–7973 | попытка вдвоём: FindPlayerByBody 7604, StartDuoAttempt 7635, UpdateLiveDuo 7689, UpdateDuoLayout 7767, UpdateZones 7853, UpdateZoneSide 7890, DuoDemoProfiles 7959 | 8 |
| 7974–8190 | профиль и сцена из ритуала: EnterAs 7974, FinishRemeasure 7990, CloseProfiles 8009, LoginMeasures 8027, CalibrateSceneFromRitual 8078, SaveScene 8113, ApplySceneParamsSave 8137, DemoSceneParams 8151 | 9 |
| 8171–8370 | **быстрая проверка сцены**: OpenSceneCheckAfterLogin 8171, StartSceneCheck 8191, StepSceneCheck 8217, FinishSceneCheck 8289, SkipSceneCheck 8322, UpdateSceneCheckUi 8333 + константы 8343–8370 | 6 |
| 8372–9225 | **настройка сцены**: StartSceneSetup 8372, OpenScene3d 8411, GoSceneSetupNext 8419, GoSceneSetupReady 8453, BeginSceneSetupPoints 8475, BeginSceneSetupPlace 8495, StepSceneSetupPlace 8518, UpdateSceneSetupPlaceHint 8545, UpdateSceneSetupUi 8555, RestartSceneSetupShow 8566, тексты-хелперы 8579–8731, DriveSceneSetupPass 8732, DriveSceneSetupPlaceWait 8775, DriveSceneSetupLowShot 8795, RestartSceneSetup 8811, KeepSceneSetupAsIs 8845, ShowSceneSetupDone 8865, StepSceneSetup 8880, StepSceneSetupPoints 8942, SolveSceneSetup 9032 (135 строк), FinishSceneSetup 9167, AbandonSceneSetup 9182, UpdateScene3d 9192 | ~30 |
| 9226–9403 | режим и диагностика: SetUiMode 9226, RestartDiagActive 9291, RestartDiag 9297, ClockSeconds 9317, GuardRestartClock 9355 | 5 |
| 9404–9686 | пауза позой и гейт старта: UpdateStopPoseTick 9404, FireStopPose 9468, ResetStopPoseTrackers 9489, RecomputeStopPoseIntervals 9502, InReferenceStopPose 9510, StartGateWanted 9529, ResetStartGateHold 9532, StartGateMismatchedLimbs 9553, UpdateStartGateTick 9590, StartGatePlayerReady 9646 | 10 |
| 9687–9921 | пауза/продолжить/конец: PlayOrResume 9687, SetPauseMenu 9702, ResumeFromPause 9720, TogglePlay 9768 (117 строк), UpdatePlayButton 9855, FinishPlayback 9869, RestartAttemptCountdown 9909 | 7 |
| 9922–10129 | попытка и показ: StartAttempt 9922, CountdownTick 9961, StartPreview 9996, StopPreviewByButton 10015, EndPreview 10029, WritePreviewRows 10066, WritePreviewRow 10089 | 7 |
| 10130–10256 | итоги: ShowFinalOverlay 10130, ShowFinalOverlayDuo 10191, FinalRetry 10234, FinalToTracks 10241, HideFinalOverlay 10249 | 5 |
| 10257–10605 | ракурсы: PopulateAngles 10272, SwitchAngle 10362 (94 строки), CardViewCameras 10456, PickCardView 10505, SetViewsCount 10516, PickSecondView 10526, SaveAppearance 10541, ApplyTuning 10561, VoiceViewAngle 10606, OnSpeedChanged 10631, OnZoomChanged 10678 | 15 |
| 10702–11091 | RestartFromZero 10702 (166 строк); звук скорости: ApplySpeedSound 10882, RemoveSpeedSound 10959, TrackSpeedSound 10989, UpdateSoundStatusLine 11070 |
 11092–11317 | сенсор и сторож: OnTrackerChanged 11117, OnSensorButton 11132, ToggleRecord 11156, StopRecorder 11178, WatchTrialSession 11202, RestartTrialSessionAsync 11234, TrackReplayFrame 11283, ReplaySec 11303 | 8 |
| 11318–11602 | захват-жесты и метрики курсора: поля capture*, struct CaptureCursorSample 11333, SnapshotCapturePlane 11353, TrackCaptureGestures 11369, class CaptureRegression 11447–11602 (Expectations, ExpectationsOf, CountEvents, CenteredMeanAzimuthDeg, MeanSpeedsDegPerSec, Percentile, SampleNear, WrapDegrees, class CursorMetrics 11587), UpdateReplayDebug 11603 | 12 |
| 11623–11846 | жизненный цикл сенсора и поиск файлов: StartAsync 11623, StopAsync 11699, StopNow 11741, FindVideo 11779, FindMusic 11808, MusicFromCatalog 11823, RepoRoot 11835 | 7 |
| 11847–11998 | снимки состояний: ShotIfRequested 11847, ApplyGameStateForShot 11865 (134 строки) | 2 |
| 11999–12641 | тур снимков и помощники: RunTourAsync 11999 (212), SeekTourMomentAsync 12219, ImageHash 12248, TourZoomStepAsync 12279, BuildTourRow 12340, SaveTourSheet 12453, CaptureElement 12535, SavePng 12611 | 12 |
| 12642–13492 | медиа-регрессии: RunMediaRegression 12642 (219), RunMusicRegression 12874 (494), TryWriteShortWav 13377 | 3 |
| 13493–14882 | UI- и capture-регрессии: RunUiRegression 13493 (1083), RunCaptureRegression 14608 (270) | 2 |
| 14883–19643 | пре-игровые и duo-регрессии: RunPreGameRegression 14883 (3468 строк — самый длинный метод файла), RunDuoRegression 18373 (1254), OpenStyleFromMenu 19644 | 3 |
| 19667–20471 | RunCatalogRegression 19667 (802) | 1 |
| 20472–20617 | помощники регрессий: EntryTypeNo 20472, CountCardTitles 20478, FindTextBlockByText 20500, FindCardByTitle 20525, WaitFor 20538, SendKey 20559, Pos 20597, Dur 20600, RepoPath 20605 | 9 |

Автоматические проверки (внутри MainWindow.cs, не в тестах):
- RunUiRegression 13493 (1083 строк), RunCaptureRegression 14608 (270), RunPreGameRegression 14883 (3468), RunDuoRegression 18373 (1254), RunCatalogRegression 19667 (802), RunMediaRegression 12642 (219), RunMusicRegression 12874 (494), плюс тур снимков RunTourAsync 11999 (212).
- Вложенный класс CaptureRegression 11447–11602: метрики курсора (CursorMetrics 11587: CalmCount, MoveCount, StepCount, ShareStepsOverPx, StepP99Px, SpreadP90Deg, LagP90Deg), ExpectationsOf 11473, CountEvents 11490, CenteredMeanAzimuthDeg 11506, MeanSpeedsDegPerSec 11528, Percentile 11546.
- Код снимков --game-state: ApplyGameStateForShot 11865–11998 (134 строки,_apply всех полей состояния), ApplyGestureShot 6732–6752 (нажатие кнопки жестом из снимка), ApplyTutorialShot 6753–6769 (состояние обучения из снимка), ShotIfRequested 11847–11864 (сохранение PNG по --shot).
- Помощники: WaitFor 20538–20558 (poll с таймаутом), SendKey 20559–20596, Pos/Dur 20597–20604 (позиция носителя для логов), SayDebug 2916–2924; Say( встречается 302 раза в регресс-маркерах grep — это вызовы лога регрессий по всему телу Run*-методов.
- DriveGestures 6702–6713 (прогон тиков GestureController по синтетической позе), WithHeadShift 6714–6731.

## D. Тесты tests/DanceLab.View.Tests, зависящие от внутренностей окна

Число обращений по grep -c «MainWindow|PreGameChrome» на файл:

| Файл | Обращений |
|---|---|
| LayoutFitsTests.cs | 44 |
| CaptureRegressTests.cs | 32 |
| LayoutBandSceneTests.cs | 21 |
| LayoutBandTests.cs | 17 |
| LayoutBandRecordsTests.cs | 11 |
| GestureHeadTests.cs | 9 |
| LayoutBandFixTests.cs | 8 |
| LoginLayoutTests.cs | 5 |
| SettingsScreenTests.cs | 3 |
| LoginRowStabilityTests.cs | 3 |
| LoginDuoConfirmTests.cs | 3 |
| LoginDuoAnswerTests.cs | 3 |
| LayoutBandFinalTests.cs | 3 |
| LoginPanelFitsTests.cs | 2 |
| MediaQuirksTests.cs | 1 |

Остальные файлы каталога (~23 из 38 .cs) MainWindow/PreGameChrome не упоминают: 0 обращений.
Итого 15 файлов создают MainWindow или обращаются к внутренностям PreGameChrome.

## E. Числа по детекторам (recipes из detectors.md)

Файлы: tools/player_trial/MainWindow.cs (20617 строк), tools/player_trial/PreGameChrome.cs (8350 строк).

### Повторяющиеся проверки состояния
MainWindow.cs: CurrentScreen == — 181; stage == Stage — 53; uiMode == — 38;
строк с «paused && / !paused / finalShown && / !finalShown» — 94.
PreGameChrome.cs: CurrentScreen == — 50.

### Присваивания на флаг (MainWindow.cs)
- paused = : 27
- gesturesFrozen = : 10 (все true; сброса false нет)
- resumeCountdown = : 7
- sceneCheckActive = : 5
- previewMode = : 4
- startGate = : 3; finalShown = : 3; sceneSetupActive = : 3
- pauseMenuOpen = : 1 (через SetPauseMenu 9702)
PreGameChrome.cs: duoJoinOffer = 1; loginDuoConfirmOffer = 1; remeasureMode = 1; duoLoginOn = 1 — писатели единственные.

### События и подписки
- MainWindow.cs: public event — 0; подписок += — 164 (окно только слушает).
- PreGameChrome.cs: public event — 52 (список в разделе C); += — 26 (внутренние подписки своих контролов).

### Самые длинные методы (awk по глубине скобок, >80 строк; первые десять)
MainWindow.cs:
1. RunPreGameRegression — 3468 @14883
2. RunDuoRegression — 1254 @18373
3. RunUiRegression — 1083 @13493
4. RunCatalogRegression — 802 @19667
5. MainWindow(Options) — 756 @1326 (конструктор)
6. ApplyStartup — 702 @3774
7. RunMusicRegression — 494 @12874
8. RunCaptureRegression — 270 @14608
9. RunMediaRegression — 219 @12642
10. RunTourAsync — 212 @11999
Дальше: RestartFromZero 166 @10702, StepRitual 153 @6770, StepRitualDuo 144 @6932, LoadRecord 141 @3369, SolveSceneSetup 135 @9032, ApplyGameStateForShot 134 @11865, TogglePlay 117 @9768, OnVoiceCommand 116 @6382, SwitchAngle 94 @10362, UpdateGestures 130 @5536, OnGestureShake 75 @6047.

PreGameChrome.cs:
1. PreGameChrome() — 559 @2318 (конструктор)
2. Show(PreGameScreen) — 196 @4273
3. RebuildSceneSetup — 126 @5664
4. UpdateLoginState — 119 @3742
5. RebuildSceneParams — 117 @5316
6. RebuildLoginButtons — 104 @3866
7. SetBreadcrumbs — 99 @6086
8. RebuildSceneCheck — 83 @1956
9. RebuildRecord — 81 @7508

### Маркеры заплаток
- костыль|правка по прогону|чтобы не сломал|TODO|HACK|FIXME: MainWindow.cs — 0; PreGameChrome.cs — 0.
- Зато регресс-маркеры Regress|--shot|ApplyGameState|Say( — 302 строки в MainWindow.cs (автопроверка живёт внутри класса окна).

## B. Обработка команд игрока по источникам ввода

Источники (строки подписок в конструкторе MainWindow.cs):
1. Кивок без цели gestures.FreeNod — подписка 1880–1891.
2. Покачивание gestures.Shake — OnGestureShake 6047–6122 (подписка 1879).
3. Нажатие цели жестом gestures.Activated — OnGestureActivated 6268–6283 (подписка 1896); в окне он обрабатывает ТОЛЬКО шаг обучения Nod (элемент preGame.TutorialPracticeButton, 6273–6282). Активацию обычных кнопок ведёт GestureController вне MainWindow (наведённая кнопка = цель; действие то же, что клик мышью — в MainWindow отдельного пути нет, не подтвердил подробности,GestureController вне бюджета).
4. Голос voice.Command — OnVoiceCommand 6382–6497 (подписка 1899); гард uiMode != Game → игнор (6385–6388); журналу Input пишется каждая команда (6384).
5. Клик мышью по кнопке — подписки: отладочная панель 1448–1517, панель Play 1460–1467, события PreGameChrome 1878–1987, события GameChrome 1990–2027.
6. Клавиша — PreviewKeyDown 2029–2077: фокус-гард (текстовое поле/PasswordBox глотает всё кроме Esc, 2032–2039); в журнал пишутся Space/R/F4/F11 (+G/V в Game) 2041–2045; Space 2047–2051 PlayOrResume; R 2052–2056 RestartFromZero(viaStartGate:true); F4 2057–2061 SetUiMode; F11 2062–2066 ApplyFullScreen; G 2067–2071 gestures.Enabled toggle; V 2072–2076 ToggleVoice.

### Общий путь «да/нет» — AnswerHead (6023–6045)
`AnswerHead(bool yes)`: гарды по порядку — uiMode != UiMode.Game → false; stage != Stage.PreGame → false; !gestures.Enabled → false; берёт кортеж preGame.HeadAnswer (PreGameChrome.cs:1743), берёт Yes/No действие, invoke, иначе false. То есть «да/нет» живут только на PreGame и только там, где хром поставил HeadAnswer.

### «да» — все цепочки
- FreeNod (1880–1891): journal.Input("nod", ...) → если sceneSetupActive && sceneSetupStage == AccuracyLow && !SceneSetupAccuracyLowNodAllowed() (8717) → return (кивок запрещён первые AccuracyLowNodDelaySec=1.5 с шага, S130); иначе AnswerHead(true).
- Голос: case VoiceAction.Yes when stage == Stage.PreGame → AnswerHead(true) (6456–6458). Комментарий S87/S121: «да» голосом = кивок.
- Вход вдвоём (ответы по местам, не через HeadAnswer): тики HeadAnswerTracker места — StepDuoHead 7204–7221 → DriveDuoHead 7222–7232 → ApplyDuoAnswer(место, yes) 7158–7203. Голос по местам: preGame.DuoAnswerRequested += yes => ApplyDuoAnswer(null, yes) (1946).
- ApplyDuoAnswer 7158–7203: строит DuoPlaceState по двум местам (DuoPlaceKindFor 7133 + duoSoloAsked), вызывает DuoLoginAnswers.Decide (класс в Core, вне бюджета); switch: PlayDuo → EnterDuo() (7171–7173); EnterSolo → EnterSolo(place) (7174–7176); AskSolo → duoSoloAsked[..] = true + UpdateDuoLoginPanel (7177–6180); AcceptSuggested → AcceptDuoSlot (7181–7183); ChooseProfile → OpenDuoSlotProfiles (7184–7186); NewProfile → OpenDuoSlotNewProfile (7187–7189); default («нет» на вопросе) — снимает duoSoloAsked места и UpdateDuoLoginPanel (7190–7198).
- Куда ставится HeadAnswer в PreGameChrome (вопросные экраны): 2032 (OpenSetup/Skip — проверка сцены), 3669 (VoiceYes/VoiceNo — вход вдвоём), 3894 (Confirm/Decline — вопрос «вдвоём?»), 3917 (Accept/null), 3922 (Accept/PickProfile), 3931 (OpenNewProfileScreen/PickProfile), 3943 (Accept/PickProfile), 3949 (PickProfile/PickProfile — неизвестный профиль), 5255 (null/GoToMenu — настройки), 5360 (OpenSetup/null — параметры сцены), 5725 (GoNext/null — настройка диагональ), 5737 (GoReady/null), 5749 (GoRetry/null); сбросы в (null,null): 1958, 3512, 3878, 4365, 5318, 5667.

### «нет» — все цепочки (OnGestureShake 6047–6122, выписано полностью)
Порядок проверок:
1. 6057–6061: uiMode==Game && stage==PreGame && AnswerHead(false) → return («нет» экрана-вопроса, S121).
2. 6063–6067: uiMode==Game && stage==Play && game.PauseViewsOpen → game.ClosePauseViewsToCamera() (S146).
3. 6069–6073: uiMode==Game && stage==Play && game.PauseCameraOpen → ClosePauseCameraScreens() (S148).
4. 6075–6079: uiMode==Game && stage==Play && paused && !finalShown → ResumeFromPause() (S102/S76).
5. 6081–6084: uiMode!=Game || stage!=PreGame → return.
6. 6086–6088: CurrentScreen==Record → Show(Records) (S145).
7. 6089–6092: CurrentScreen==PreviewOffer || PreviewDone → preGame.GoBack() (S106).
8. 6093–6095: CurrentScreen==Views → Show(Camera) (S146).
9. 6096–6098: CurrentScreen==Camera → preGame.CameraRowBack() (3267).
10. 6100–6102: CurrentScreen==Records → Show(Styles) (T109lb).
11. 6103–6109: CurrentScreen==SceneSetup → ничего (выход только шапкой).
12. 6110–6119: Styles || SceneParams || Settings || Scene3d || Stub → Show(Menu) (S142).
13. 6120–6121: IsProfileScreen(CurrentScreen) → preGame.GoBack().
14. 6122–6124...: CurrentScreen==Tutorial && tutorialOn && tutorialStep==Shake → NextTutorialStep() (S80).
Голос «нет»: case VoiceAction.No when stage == Stage.PreGame → AnswerHead(false) (6459–6461).

### «назад»
- Голос: Back when record → preGame.Show(Records) (6430–6432); Back when profile → preGame.GoBack() (6453–6455).
- Покачивание: ветки 6–14 выше (навигация назад по экранам PreGame).
- Клик: preGame.LibraryRequested → Show(Records) (1903); кнопка шапки «‹ Назад» живёт в PreGameChrome и вызывает GoBack() (4472–4551): switch по CurrentScreen — Styles/SceneCheck/SceneParams/Settings/SceneSetup/Scene3d/Stub → Show(Menu); Records → Show(Styles); Record → LibraryRequested?.Invoke(); Camera → CameraRowBack(); Views → Show(Camera); Tutorial → Show(Menu); Profiles → ProfileClosed?.Invoke(); Profile → Show(Profiles); ProfileEdit → CancelEditor(); ProfileColours → Show(ProfileEdit); ProfileDelete/History/NextUp/Measures → Show(Profile); PreviewOffer/PreviewDone → Show(Record).
- Клавиша: нет.

### «старт»
- Голос: Start when record → StartFromCard() (6427–6429); Start when onPause → StartAttempt() (6468–6470); Start when onFinal → FinalRetry() (6474–6476).
- Клик: preGame.StartRequested → StartFromCard (1904); playButton.Click → PlayOrResume (1460); attemptButton.Click → StartAttempt (1462); finalRetryButton.Click → StartAttempt (1463); game.PlayClick → PlayOrResume (1990); game.AttemptClick → StartAttempt (1992); game.FinalRetryClick → FinalRetry (1993).
- Клавиша: Space → PlayOrResume (2047–2051; на Play продолжает/пaunchает, внутри PlayOrResume 9687–9700).
- Жест: кнопки «Старт» — обычные цели жеста, путь как клик (п.3 выше).

### «продолжить»
- Голос: Resume when onPause → ResumeFromPause() (6462–6464).
- Покачивание: ветка 4 выше → ResumeFromPause (6075–6079).
- Клик: game.PauseResumeClick → ResumeFromPause (2003).
- Клавиша: Space → PlayOrResume → внутри ResumeFromPause при paused.
- ResumeFromPause 9720–9766: resumeCountdown=true (9109 в D21, сейчас внутри 9720-диапазона), закрывает меню паузы, отсчёт «Приготовиться».

### «сначала»
- Голос: Restart when onPause → RestartFromZero(viaStartGate: true) (6465–6467).
- Клик: restartButton.Click (1461), game.RestartClick (1991), game.PauseRestartClick (2004) — все RestartFromZero(true).
- Клавиша: R → RestartFromZero(true) (2052–2056).
- RestartFromZero 10702–10881 (166 строк): откат к нулю, гейт начальной позы, diagnose-часы T106h.

### «к трекам»
- Голос: ToTracks when onPause → BackToLibrary() (6471–6473); ToTracks when onFinal → FinalToTracks() (6477–6479).
- Клик: game.BackClick → BackToLibrary (1996); game.PauseBackClick → BackToLibrary (2006); game.FinalCloseClick → FinalToTracks (1994); finalCloseButton.Click → HideFinalOverlay()+BackToLibrary (1464); PreviewDoneLibrarySelected → BackToLibrary (1912).
- BackToLibrary 2747–2772: previewMode=false, resumeCountdown=false, startGate=false, paused=true-ветка, Show(Menu) (строки присваиваний см. D21 A, сместились: 2520→2747-диапазон).
- FinalToTracks 10241–10248: HideFinalOverlay + BackToLibrary.
- Покачивание/кивок: нет прямого пути.

### «листание»
- Голос: PageNext/PagePrev when pagedPreGame (stage==PreGame && preGame.HasPages) → preGame.TurnPage(±1) (6480–6485); PageNext/PagePrev when pauseCameraLi
st (Play && onPause && game.PauseCameraOpen && !PauseViewsOpen) → game.TurnPauseCameraPage(±1) (6486–6491).
- Жест у края: EdgePager (поле 641, создание 1398). UpdateEdgePager 5696–5742: edgePager.Feed (5721) на экранах PreGame → preGame.TurnPage; UpdatePauseEdgePager 5743–5790: Feed (5767) на паузе → game.TurnPauseCameraPage; сброс при смене экрана 5749.
- Клик: TurnPage 4671–4694 (PreGameChrome) — switch по CurrentScreen к TurnStylesPage 4191 / TurnCameraPage 7762 / TurnProfilesPage 6699 / TurnRecordsPage 4177 / TurnHistoryPage 6999 / TurnNextUpPage 7056 (кнопки полосы). HasPages 4599–4614: Styles, Camera, Profiles, Records, History, NextUp.
- Клавиша: нет.

## C. PreGameChrome.cs (8350 строк) — что в нём кроме раскладки

### Навигация (не раскладка)
- Show(PreGameScreen, remeasureProfileId) — 4273–4470 (196 строк): единственная точка смены CurrentScreen (= screen, 4304); UseBandFrame по экрану (4279–4300); запоминает ProfileReturnScreen при входе в поддерево профилей с чужого экрана (4301–4303, свойство 688); remeasureMode = remeasureProfileId != null (4317); сброс страниц при входе на листаемый экран (Styles/Records/Profiles/Camera/History/NextUp, 4321–4352); HeadAnswer = (null,null) (4365); перестройка контента экрана (Rebuild*-вызовы до конца метода).
- GoBack() — 4472–4551: таблица возвратов по CurrentScreen (полностью в разделе B).
- TurnPage(int) — 4671–4694: диспетчер листания к шести Turn*Page.
- HasPages 4599–4614, CanTurnForward 4616–4640, CanTurnBackward 4642–4667.
- CameraRowBack() — 3267–3280: ряд второго ракурса → основной → карточка.
- IsProfileScreen(screen) — 4253–4263: поддерево профилей (Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures).
- HeadAnswer { get; private set; } — 1743; HasHeadAnswer 1746; установки см. B.
- ShowLastPage 4149, PageCount 4163, CountStylesPages 4177.

### Флаги предложения входа вдвоём
- duoLoginOn — 906; единственный писатель SetLoginDuo(bool) 3484 (присваивание 3387 по D21 — сейчас в теле 3484–3520); наружу LoginDuoMode (2098 по D21).
- duoJoinOffer — 928; писатель SetDuoJoinOffer(bool) 3558–3574.
- loginDuoConfirmOffer — 933; писатель SetDuoConfirmOffer(bool) 3575–3590; наружу LoginDuoConfirmOffer (2102 по D21, сейчас ~2150–2160, не сверял).
- remeasureMode — 1070; писатель Show (4317).
- События вопросов входа: DuoJoinRequested 1176, DuoConfirmRequested 1180, DuoDeclineRequested 1184, DuoAnswerRequested 1189 — бросаются из кнопок duo-входа (строки бросков не выписывал по одному, блок 1157–1192).
- HeadAnswer для duo: 3669 (VoiceYes/VoiceNo), 3894 (Confirm/Decline), 3917–3949 (Accept/PickProfile-варианты).

### Возвраты экранов профиля
- ProfileReturnScreen — свойство 688, пишется только в Show (4301–4303).
- editBack — 725; OpenProfileEditor(id, back, closes) 6586–6599 (пишет editBack); OpenProfileEdit 6601, OpenProfileColours 6608, OpenProfileDelete 6614; CancelEditor 7419 (возврат по editBack).
- GoBack-ветки профилей: Profile→Profiles, ProfileEdit→CancelEditor, ProfileColours→ProfileEdit, ProfileDelete/History/NextUp/Measures→Profile (4472–4551).

### События, которые бросает PreGameChrome (все 52, строки объявлений)
Записи и карточка: RecordOpened 1090, TakeSelected 1093, StartRequested 1096, SpeedSelected 1099, LibraryRequested 1102; показы: PreviewWatchSelected 1105, PreviewDanceSelected 1108, PreviewDoneDanceSelected 1112, PreviewDoneLibrarySelected 1115; профили: ProfileOpened 1118, ProfileClosed 1121, RitualRequested 1124, LoginAccepted 1127, ProfileCreated 1130, ProfileEdited 1133, ProfileSelected 1136, ProfileDeleted 1139; режим: DebugRequested 1142; рекомендации: RecommendationOpened 1146, RecommendSectionShown 1150; навигация: ScreenShown 1154; вдвоём: DuoPlayRequested 1157, DuoSoloRequested 1160, DuoSlotAccepted 1164, DuoSlotProfile 1168, DuoSlotNewProfile 1172, DuoJoinRequested 1176, DuoConfirmRequested 1180, DuoDeclineRequested 1184, DuoAnswerRequested 1189, PlayersCountSelected 1192; ракурсы: ViewCameraSelected 1196, ViewsCountSelected 1200, SecondViewSelected 1204; шапка: VoiceToggled 1316, TutorialRequested 1319, TutorialSkipRequested 1322, SceneCheckSkipped 1326, SceneParamsRequested 1330, SceneParamsSaveRequested 1334, SceneSetupRequested 1338, Scene3dRequested 1342, SettingsRequested 1346, SettingsHoldStepRequested 1350, SceneSetupNext 1354, SceneSetupReady 1358, SceneSetupRetry 1361, SceneSetupRestart 1364, SceneSetupKeep 1368, SceneSetupFinishRequested 1372; обучение: TutorialSpeakerToggled 1716. (Есть ещё вложенный event AreaResized 6271 — у вложенного класса.)

### Диапазоны подписок в MainWindow.cs
Блок подписок на события PreGameChrome: 1878–1987 (единичные: DebugRequested 1878, RecordOpened 1901, TakeSelected 1902, LibraryRequested 1903, StartRequested 1904, PreviewWatchSelected 1909, PreviewDanceSelected 1910, PreviewDoneDanceSelected 1911, PreviewDoneLibrarySelected 1912, SpeedSelected 1913, ViewCameraSelected 1914, ViewsCountSelected 1915, SecondViewSelected 1916, ProfileOpened 1922, ProfileClosed 1923, LoginAccepted 1924, RitualRequested 1936, DuoPlayRequested 1941, DuoSoloRequested 1942, DuoSlotAccepted 1943, DuoSlotProfile 1944, DuoSlotNewProfile 1945, DuoAnswerRequested 1946, DuoJoinRequested 1947, DuoConfirmRequested 1948, DuoDeclineRequested 1949, SceneParamsRequested 1954, SceneParamsSaveRequested 1959, SceneSetupRequested 1960, Scene3dRequested 1961, SettingsRequested 1962, SettingsHoldStepRequested 1963, SceneSetupNext 1964, SceneSetupReady 1965, SceneSetupRetry 1966, SceneSetupRestart 1967, SceneSetupKeep 1968, SceneSetupFinishRequested 1969, PlayersCountSelected 1976, ProfileCreated 1977, ProfileEdited 1978, ProfileSelected 1979, ProfileDeleted 1980, RecommendationOpened 1985, RecommendSectionShown 1986, ScreenShown 1987; обучение 1892–1896: TutorialRequested, TutorialSkipRequested, TutorialSpeakerToggled, SceneCheckSkipped, VoiceToggled 1898).
Подписки на GameChrome: 1990–2027. Жесты: 1879–1896 (Shake 1879, FreeNod 1880, Activated 1896). Голос: 1899–1900.

### Прочее крупное в PreGameChrome (вкратце)
- Конструктор 2318–2876 (559 строк) — сборка всех экранов и шапки.
- Set*-апдейты состояния: SetProfiles 2883, SetDuoHeader 2961, SetPlayersSwitch 2970, SetHistory 2984, SetRecommendations 3001, SetAdvice 3026, SetRecords 3076, SetGenre 3093, SetRecord 3129, SetTakes 3142, SetSpeed 3155, SetCameraPositions 3194, SetViewCamera 3220, SetViewsState 3232, SetSensor 3310, SetRitualScene 3452, SetRitual 3470, SetRitualSceneDuo 3521, SetRitualDuo 3537, SetVoice 4224, SetTuning 5294, SetTutorialHoldText 5306.
- Перестройки экранов (раскладка): RebuildMenu 5230, RebuildSettings 5246, RebuildSceneParams 5316, RebuildSceneSetup 5664, RebuildScene3d 5811, RebuildStyles 5835, RebuildRecords 5882, RebuildProfile 6834, RebuildHistory 6950, RebuildNextUp 7017, RebuildMeasures 7128, RebuildProfileEdit 7205, RebuildProfileColours 7318, RebuildProfileDelete 7369, RebuildRecord 7508, RebuildPreviewOffer 7688, RebuildPreviewDone 7715, RebuildCamera 7748, RebuildViews 7779, RebuildSceneCheck 1956, RebuildTutorial 4042, RebuildLoginButtons 3866, UpdateLoginState 3742, SetBreadcrumbs 6086 (99 строк), BackButtonText 6188.
- Листание списков: TurnStylesPage 4191, TurnRecordsPage 4177, TurnCameraPage 7762, TurnProfilesPage 6699, TurnHistoryPage 6999, TurnNextUpPage 7056.
- Статика для тестов/безоконных проверок: BuildBandItems 8142, BuildViewsItems 8205, PositionLabel 8223, PositionDirection 8237, MakePositionContent 8297, Layout(width,height) 8339, MakeBandButton 5155, CompareTakes 6067.
- SceneSetup-мок и держатели: SetSceneSetupStep 1498, SetSceneSetupHint 1583, SetSceneSetupHold 1609 и др. (1498–1780); SceneCheck: SetSceneCheck 1796, SetSceneCheckHold 1835 и др. (1781–1955).
- Вложенный класс (6271–6300): AreaResized, OnAreaSizeChanged — хост рамки.

## Не подтвердил / пропущено

- Порядок разделов в файле: A, D, E, B, C — запись шла по частям из-за лимита длины команды; содержимое всех разделов полное.
- IsProfileScreen (PreGameChrome.cs:4253): подтвердил состав Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp (4259–4263); Measures в вывод не попал (следующая строка) — не подтвердил.
- LoginDuoConfirmOffer — PreGameChrome.cs:2184 (сверено; в D21 было 2102).
- Броски событий PreGameChrome построчно (какая кнопка в каком Rebuild* бросает) не выписывал — только объявления 52 событий и диапазоны подписок в MainWindow.
- Механизм нажатия цели жестом для обычных кнопок (роль GestureController за пределами MainWindow) не подтверждён: файл GestureController вне бюджета задачи. В MainWindow OnGestureActivated (6268) обрабатывает только обучение.
- Строки присваиваний флагов внутри BackToLibrary/ResumeFromPause и др. даны диапазонами методов, построчно не сверял (в D21 были построчные, сдвиг +200–300).
- Соответствие перечисления SceneSetupStage (MainWindow 749) и SceneSetupStep (PreGameChrome 355) — параллельные перечисления одного процесса (находка D21) — не перепроверял, вне пяти разделов брифа.
- Число методов в карте A — приблизительное (счёт по диапазонам), grep сигнатур даёт ~850 строк объявлений вместе с полями.
- Тест-файлы открыты только на уровне grep-счётчиков; какие именно внутренности дёргает каждый файл — не смотрел (вне бюджета).
