# Д21 факты: состояния окна и переходы

Только чтение. Ничего не правилось, git не трогался, окна не запускались.
Время в метках — машина −2 ч. Старт 16:36, завершение 16:44.
Основной файл: `tools/player_trial/MainWindow.cs` (≈19,6 тыс. строк).
Пути ниже относительные от корня репозитория `C:\work\dancelab`.

## A. Переменные состояния

### Перечисления

| Перечисление | Объявлено | Члены |
|---|---|---|
| `Stage` | MainWindow.cs:862 | `PreGame, Play` |
| `UiMode` | GameChrome.cs:21-25 | `Debug, Game` |
| `AppMode` | MainWindow.cs:1190-1194 | `Probe, Scene` |
| `SceneSetupStage` | MainWindow.cs:733-746 | `Diagonal, Ready, Points, Retry, AccuracyLow, Done` |
| `DuoDemoMatchKind` | MainWindow.cs:476-483 | `Normal, RightNoMatch, RightSuggest` |
| `PreGameScreen` | PreGameChrome.cs:52-115 | `Login, Menu, Styles, Records, Record, Camera, Views, Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures, PreviewOffer, PreviewDone, Tutorial, SceneCheck, SceneParams, SceneSetup, Scene3d, Settings, Stub` (114) |
| `SceneSetupStep` | PreGameChrome.cs:355-376 | `Diagonal, Ready, Points, Retry, AccuracyLow, Done` |
| `TutorialStep` | src/DanceLab.Core/Gestures/GestureLeader.cs:8-21 | `Point, Nod, Shake, Stop` |
| `RitualPhase` | src/DanceLab.Core/Profiles/RitualTracker.cs:9-31 | `Waiting, Settle, ArmsOut, ArmsUp, ArmsDown, Done, TimedOut` |
| `VoiceAction` | src/DanceLab.Voice/VoicePhraseTable.cs:10-77 | `None, Style, FilterBasic, FilterAdvanced, FilterFull, OpenType, Profile, Start, Back, Resume, Restart, ToTracks, SpeedDown, SpeedUp, SpeedNormal, ViewAngle, ViewsTwo, ViewsOne, Yes, No, PageNext, PagePrev` |

### Поля окна

| Поле | Тип/начальное | Объявлено | Мест присваивания |
|---|---|---|---|
| `stage` | `Stage` = `Stage.Play` | MainWindow.cs:865 | 1: 5083 |
| `uiMode` | `UiMode` = `Debug` | 896 | 1: 8584 |
| `tutorialStep` | `TutorialStep` = `Point` | 827 | 1: 5904 |
| `sceneSetupStage` | `SceneSetupStage` = `Diagonal` | 751 | 7: 8087, 8134, 8178, 8279, 8313, 8462, 8508 |
| `paused` | `bool` = false | 1097 | 23 (B) |
| `pauseMenuOpen` | `bool` = false | 1171 | 1: 9055 (`SetPauseMenu(open)`) |
| `finalShown` | `bool` = false | 1162 | 3: 9532, 9580 (true), 9604 (false) |
| `resumeCountdown` | `bool` = false | 1174 | 7: 9109 (true); 2527, 3169, 9281, 9328, 9352, 10086 (false) |
| `startGate` | `bool` = false | 1181 | 3: 2520 (false), 8978 (false), 10091 (false/true условно `gateHere`) |
| `previewMode` | `bool` = false | 1186 | 3: 9360 (true); 2522, 9382 (false) |
| `attemptOpen` | `bool`, свойство над `soloBody.AttemptOpen` | 1015 | 7: 3008, 3161 (false); 13425, 16869, 16916, 16932, 17024 (true) |
| `duoMode` | поля НЕТ: читается `preGame.LoginDuoMode` => `duoLoginOn` (PreGameChrome.cs:2098) | — | 1 в PreGameChrome: `duoLoginOn = on` (3387) |
| `duoJoinOffer` (предложение входа вдвоём) | `bool`, PreGameChrome.cs:882 | 882 | 1: 3461 |
| `loginDuoConfirmOffer` (вопрос «Да, вдвоём») | `bool`, PreGameChrome.cs:887; наружу `LoginDuoConfirmOffer => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode` (2102) | 887 | 1: 3478 |
| `duoConfirmDeclined` | `bool` = false, MainWindow.cs:424 | 424 | 4: 1862 (true); 5148, 5245, 5266 (false) |
| `remeasureMode` | `bool`, PreGameChrome.cs:1024 | 1024 | 1: 4208 (в `Show`, из `remeasureProfileId != null`) |
| `sceneSetupActive` | `bool` = false, MainWindow.cs:749 | 749 | 3: 8086 (true); 8520, 8535 (false) |
| `sceneCheckActive` | `bool` = false, MainWindow.cs:681 | 681 | 5: 7925 (true); 8032, 8053, 2833, 14734 (false) |
| `gesturesFrozen` | `bool` = false, MainWindow.cs:821 | 821 | 8, все `= true`: 4064, 4079, 4091, 4100, 4107, 6476, 6495, 11299; присваивания `false` после старта нет — разморозки в коде не нашёл (читается в 5281, 7963, 8328) |
| `_phase` (ритуал) | `RitualPhase` = `Waiting` | RitualTracker.cs:107 | 7 в `Update`/`Reset`: 134, 214, 224, 240, 276, 304, 330, 356 |
| `CurrentScreen` | `PreGameScreen`, init `Login` | PreGameChrome.cs:628 | 1: 4198 (внутри `Show(screen)`) |
| `ProfileReturnScreen` | `PreGameScreen`, init `Records` | PreGameChrome.cs:642 | 1: 4195 (в `Show`) |
| `editBack` | `PreGameScreen`, init `Profile` | PreGameChrome.cs:679 | см. PreGameChrome (навигация профиля) |
| `duoDemoMatchKind` | `DuoDemoMatchKind` = `Normal` | MainWindow.cs:485 | (демо-матч вдвоём; присваивания не выписывал) |

Прочее из журнала состояний (RegisterJournalWatchers, MainWindow.cs:1997-2018): `stage`, `screen`, `ui`, `gestures`, `duo` (`DuoLoginEngaged()`), `ritual` (фазы `duoRitualState[0..1]` или `lastRitualState`), `scene-setup`, `scene-check`, `paused`, `final`, `people`.

## B. Переходы

Формат: метод (файл:строка присваивания) — триггер — переход. Триггеры подписок см. C.

### `stage`
- `ShowPreGame(bool on)` (5083): `stage = on ? PreGame : Play`. Вызовы: `preGame.PreviewDanceSelected`/`PreviewDoneDanceSelected` (1821-1822, кнопки «Сразу танцевать»/«Танцевать»), ещё места не выписаны (см. Пропущено).

### `uiMode`
- `SetUiMode(UiMode)` (8584): F4 (1971, toggle Game/Debug), `preGame.DebugRequested` (1796), `game.DebugClick` (1906).

### `tutorialStep` — `StartTutorialStep(step)` (5904)
- 5893 `OpenTutorialFromHeader` → `Point` (шапка «Обучение», подписка 1803);
- 6029-6031 `NextTutorialStep` → Point→Nod→Shake→Stop; Stop → `FinishTutorial` (6019-6021);
- 6476-6495 `ApplyGestureShot`/`ApplyTutorialShot` — снимок `--game-state tutorial-*` (регрессия/снимки).
- Зачёт шага: `OnGestureActivated` 6009-6011 (кивок по учебной кнопке на шаге Nod), `OnGestureShake` 5850-5852 (покачивание на шаге Shake).

### `sceneSetupStage`
- 8087 `StartSceneSetup` — меню «Настройка сцены» (1871) — →Diagonal;
- 8134 `GoSceneSetupNext` — «Дальше ›» — Diagonal→Ready;
- 8178 `BeginSceneSetupPoints` — «Готов» — Ready→Points;
- 8462 `SolveSceneSetup` — решатель не сошёлся — Points→Retry;
- 8508 `SolveSceneSetup` — низкая точность — Points→AccuracyLow;
- 8279 `RestartSceneSetup` — «Повторить настройку» — AccuracyLow→Ready;
- 8313 `ShowSceneSetupDone` — →Done.

### `paused` (пользовательские пути; остальные — регрессия)
- true: `StartFromCard` 2451 (пауза на нуле перед стартом, условие `mediaOk && !paused`), `BackToLibrary` 2529, `TogglePlay` 9182 (Space/кнопка PlayClick), `FinishPlayback` 9250 (конец трека — тик), `StartAttempt` 9286, `RestartFromZero` 10094 (отсчёт/гейт держат ноль);
- false: `LoadRecord` 3166, `TogglePlay` 9148/9162, `RestartFromZero` 10098;
- регрессия/снимки: `Restart` 1478/1498, `ApplyGameStateForShot` 11225-11312, `Say` 11404, `Check9` 12648, `StopPoseRunwayAsync` 13651, `SetupEnterPoints` 16685/16715, `CountText` 16876-16932.

### `startGate`
- false: `BackToLibrary` 2520 («К трекам»), `UpdateStartGateTick` 8978 (начальная поза найдена — тик часов), `RestartFromZero` 10091;
- true: только 10091 (`startGate = gateHere`, условно — рестарт «Сначала» через ожидание позы).

### `resumeCountdown`
- true: `ResumeFromPause` 9109 («Продолжить» меню паузы/голос/покачивание);
- false: `BackToLibrary` 2527, `LoadRecord` 3169, `StartAttempt` 9281 (старт перебивает отсчёт), `CountdownTick` 9328 (отсчёт кончился), `StartPreview` 9352 (показ перебивает), `RestartFromZero` 10086.

### `previewMode`
- true: `StartPreview` 9360 («Посмотреть» на PreviewOffer);
- false: `BackToLibrary` 2522, `EndPreview` 9382 (конец/«Остановить показ» 1918).

### `finalShown`
- true: `ShowFinalOverlay` 9532, `ShowFinalOverlayDuo` 9580 (конец попытки, одиночный/вдвоём);
- false: `HideFinalOverlay` 9604.

### `pauseMenuOpen`
- `SetPauseMenu(open)` 9055 — открытие/закрытие меню паузы (S103); вызовы не выписаны.

### `attemptOpen`
- false: `AppendAttempt` 3008 (конец попытки), `LoadRecord` 3161;
- true: 13425 (`StopPoseRunwayAsync` — регрессия), `CountText` 16869/16916/16932/17024 (регрессия). Пользовательский путь открытия попытки — `StartAttempt` (через soloBody; прямого `attemptOpen = true
 (через soloBody; прямого `attemptOpen = true` в нём нет).

### `sceneCheckActive`
- true: `StartSceneCheck` 7925 («Быстрая проверка сцены», из входа 7911 или меню);
- false: `FinishSceneCheck` 8032 (пройдена), `SkipSceneCheck` 8053 («Позже»), `OnPreGameScreenShown` 2833 (уход шапкой «‹ Главное»), регрессия 14734.

### `sceneSetupActive`
- true: `StartSceneSetup` 8086; false: `FinishSceneSetup` 8520 (итог), `AbandonSceneSetup` 8535 (шапка).

### `gesturesFrozen`
- только true (8 мест из A) — снимки и регрессия; в живом ходе не переключается.

### `duoConfirmDeclined`
- true: 1862 — `DuoDeclineRequested` («Нет, один»);
- false: 5148, 5245 (сброс входа / меньше двух людей), 5266 (смена режима входа).

### `PreGameScreen.CurrentScreen` — единственная точка `Show()` (PreGameChrome.cs:4198)
Вызовы `preGame.Show(...)` из MainWindow (метод → экран): подписки 1814 (Records), 1844 (Menu после входа), 1868 (SceneParams), 1873 (Settings); `OpenRecord` 2393 (Record); `StartFromCard` 2455 (PreviewOffer); `BackToLibrary` 2536 (Menu); `OpenProfiles` 2547 (Profiles); `CreateProfile` 2570, `SelectProfile` 2609 (Login); `ApplyProfiles` 2665 (Menu); `ApplyStartup` 3622-4042 (~25 вызовов — восстановление снимка `--game-state`/`--regress`, старт по `Loaded` 1992); `ShowLogin` 5118 (Login); `OnGestureShake` 5813 (Records), 5822 (Camera), 5830 (Styles), 5844 (Menu); `StartTutorialStep` 5910 (Tutorial); `FinishTutorial` 6055 (Menu); `OnVoiceCommand` 6162 (Records); `EnterDuo` 7152, `EnterSolo` 7178, `StartDuoDemo` 7254 (Menu); `FinishRemeasure` 7732 (Profile); `CloseProfiles` 7746 (Profile/ProfileReturnScreen); `OpenSceneCheckAfterLogin` 7911, `StartSceneCheck` 7932 (SceneCheck); `StepSceneCheck` 7957, `SkipSceneCheck` 8057 (Menu); `StartSceneSetup` 8112 (SceneSetup); `OpenScene3d` 8120 (Scene3d); `FinishSceneSetup` 8525 (Menu); `EndPreview` 9409 (PreviewDone). Внутри PreGameChrome шапки/кнопки экранов зовут тот же `Show` (например `GoBack()`); `TurnPage` листает без смены экрана.
Регрессии `CheckDrivePoint` (14735-15075), `SetupEnterPoints` (15627-16265), `CountText` (16970-17280), `OpenStyleFromMenu` 18682 — тестовые драйверы, не пользовательские переходы.

### `RitualPhase` (RitualTracker.Update — тик сенсора)
Waiting→Settle (214), Settle→ArmsOut (240), ArmsOut→ArmsUp (276), ArmsUp→ArmsDown (304), ArmsDown→Done (330), таймаут →TimedOut (224), возврат в Settle (356), `Reset()` →Waiting (134; из `ShowLogin` 5104). Для входа вдвоём — два трекера `duoRitualState[0..1]` (2005-2007).

## C. Команды ввода

### Клавиши — `PreviewKeyDown += (s,e) =>` (MainWindow.cs:1940-1988)
Гард фокуса: в текстовом поле/PasswordBox все клавиши, кроме Esc, уходят полю (1944-1949). Журнал: Space/R/F4/F11 (+G/V в Game) пишутся в журнал (1952-1956).

| Клавиша | Условие | Метод | Строки |
|---|---|---|---|
| Space | всегда | `PlayOrResume()` | 1958-1962 |
| R | всегда | `RestartFromZero(viaStartGate: true)` | 1963-1967 |
| F4 | всегда | `SetUiMode(Game <-> Debug)` | 1968-1972 |
| F11 | всегда | `ApplyFullScreen(!(WindowStyle == None))` | 1973-1977 |
| G | `uiMode == UiMode.Game` | `gestures.Enabled = !gestures.Enabled` | 1978-1982 |
| V | `uiMode == UiMode.Game` | `ToggleVoice()` | 1983-1987 |

### Голос — `voice.Command += OnVoiceCommand` (1810), маршрутизация 6113-6224
Гард: `uiMode != Game` -> игнор (6116). Контексты (6121-6132): records=PreGame+Records; record=PreGame+Record; profile=PreGame+профильный экран; onPause=Play+paused+нет отсчёта+!finalShown; onFinal=Play+finalShown; pagedPreGame=PreGame+HasPages; pauseCameraList=Play+пауза+PauseCameraOpen+!PauseViewsOpen.

- Style (records) -> `preGame.SetGenre` (6135); FilterBasic/Advanced/Full (records) -> `SetClass` (6138-6145); OpenType+номер (records) -> `OpenRecord` (6147); Profile (records) -> `OpenProfiles` (6155); Start (record) -> `StartFromCard` (6158); Back (record) -> `Show(Records)` (6161); SpeedDown/Up/Normal (record) -> `StepSpeedVoice`/`speedSlider=1.0` (6164-6171); ViewAngle+номер (record|onPause) -> `VoiceViewAngle` (6173); ViewsTwo/One (record|onPause) -> `SetViewsCount` (6176-6182); Back (profile) -> `GoBack()` (6184); Yes/No (stage==PreGame) -> `AnswerHead(true/false)` (6187-6191); Resume (onPause) -> `ResumeFromPause` (6193); Restart (onPause) -> `RestartFromZero` (6196); Start (onPause) -> `StartAttempt` (6199); ToTracks (onPause) -> `BackToLibrary` (6202); Start (onFinal) -> `FinalRetry` (6205); ToTracks (onFinal) -> `FinalToTracks` (6208); PageNext/Prev (pagedPreGame) -> `TurnPage` (6211-6215); PageNext/Prev (pauseCameraList) -> `TurnPauseCameraPage` (6217-6221).
- Включение голоса: V (1986) или `preGame.VoiceToggled` (1809) -> `ToggleVoice` (6106).

### Жесты — подписки (1797-1807)
- `gestures.Shake += OnGestureShake` (1797); тело 5780-5854, приоритеты: AnswerHead(false) на вопросе (5783); закрытие PauseViews/PauseCamera (5788-5797); `ResumeFromPause` на паузе без финала (5800-5802); навигация назад: Record->Records (5813), PreviewOffer/PreviewDone->`GoBack` (5815-5818), Views->Camera (5822), Camera->`CameraRowBack` (5826), Records->Styles (5830), SceneSetup — ничего (5832-5837), Styles/SceneParams/Settings/Scene3d/Stub->Menu (5838-5844), профильные->`GoBack` (5846-5848), Tutorial шаг Shake->`NextTutorialStep` (5850-5852).
- `gestures.FreeNod += () => AnswerHead(true)` (1798-1802).
- `gestures.Activated += OnGestureActivated` (1807); тело 6001-6013: кивок по `TutorialPracticeButton` на шаге Nod -> `NextTutorialStep`; регрессия 16128.
- Жесты вкл/выкл: клавиша G (1981).

### События PreGameChrome -> методы окна (подписки 1796-1898)
DebugRequested->SetUiMode(Debug); TutorialRequested->OpenTutorialFromHeader; TutorialSkipRequested->FinishTutorial; TutorialSpeakerToggled->ToggleTutorialSpeaker; SceneCheckSkipped->SkipSceneCheck; VoiceToggled->ToggleVoice; RecordOpened/TakeSelected/RecommendationOpened->OpenRecord; LibraryRequested->Show(Records); StartRequested->StartFromCard; PreviewWatchSelected->StartPreview; PreviewDanceSelected/PreviewDoneDanceSelected->ShowPreGame(false)+StartAttempt; PreviewDoneLibrarySelected->BackToLibrary; SpeedSelected->speedSlider.Value; ViewCameraSelected->PickCardView; ViewsCountSelected->SetViewsCount; SecondViewSelected->PickSecondView; ProfileOpened->OpenProfiles; ProfileClosed->CloseProfiles; LoginAccepted->EnterAs или Show(Menu) (1835-1846); RitualRequested->remeasure+ShowLogin (1847-1851); DuoPlayRequested->EnterDuo; DuoSoloRequested->EnterSolo; DuoSlotAccepted->AcceptDuoSlot; DuoSlotProfile->OpenDuoSlotProfiles; DuoSlotNewProfile->OpenDuoSlotNewProfile; DuoAnswerRequested->ApplyDuoAnswer(null, yes); DuoJoinRequested/DuoConfirmRequested->SwitchLoginMode(toDuo:true); DuoDeclineRequested->duoConfirmDeclined=true+SetDuoConfirmOffer(false) (1860-1864); SceneParamsRequested->Show(SceneParams); SceneParamsSaveRequested->ApplySceneParamsSave; SceneSetupRequested->StartSceneSetup; Scene3dRequested->OpenScene3d; SettingsRequested->Show(Settings); SettingsHoldStepRequested->ApplyTuning; SceneSetupNext->GoSceneSetupNext; SceneSetupReady->GoSceneSetupReady; SceneSetupRetry->RestartSceneSetupShow; SceneSetupRestart->RestartSceneSetup; SceneSetupKeep->KeepSceneSetupAsIs; SceneSetupFinishRequested->FinishSceneSetup при stage Done (1880-1886); PlayersCountSelected->SetPlayersCount; ProfileCreated/Edited/Selected/Deleted->CreateProfile/EditProfile/SelectProfile/DeleteProfile; ScreenShown->OnPreGameScreenShown (1898).

### События GameChrome -> методы окна (1900-1932)
PlayClick->PlayOrResume; RestartClick->RestartFromZero; AttemptClick->StartAttempt; FinalRetryClick->FinalRetry; FinalCloseClick->FinalToTracks; DebugClick->SetUiMode(Debug); BackClick->BackToLibrary; CameraMenuClick->OpenPauseCameraScreens; SpeedSelected->speedSlider; ZoomSelected->zoomSlider; PauseResumeClick->ResumeFromPause; PauseRestartClick->RestartFromZero; PauseCameraClick->OpenPauseCameraScreens; PauseBackClick->BackToLibrary; PreviewStopClick->StopPreviewByButton; PauseCameraPicked->SwitchAngle; PauseSecondPicked->PickSecondView+RefreshPauseCameraScreens; PauseViewsCountSelected->SetViewsCount+RefreshPauseCameraScreens.
Тик часов: `timer.Tick += OnTick` (1989) — FinishPlayback, CountdownTick, UpdateStartGateTick.

## D. Ограждения-инварианты

Строки-вхождения в MainWindow.cs: `stage ==` 53; `stage !=` 9; `uiMode ==` 38; `uiMode !=` 13; `paused` 214; `CurrentScreen ==` 185; `pauseMenuOpen` 31; `finalShown` 34; `startGate` 55; `previewMode` 24.

Десять примеров повтора одного условия в разных методах:
1. `stage == Stage.PreGame`: ApplyStage 5090, RegisterJournalWatchers 2001, OnGestureShake 5783/5806, OnVoiceCommand 6121/6187/6190, duo-логика 5286-5319, регрессия 13623/13757/13791.
2. `uiMode == UiMode.Game`: журнал клавиш 1953, G/V 1978/1983, OnGestureShake 5783/5788/5794/5800, Restart 1465, ApplyStartup 3525/3538.
3. `uiMode != UiMode.Game` (ранний выход): OnVoiceCommand 6116, OnGestureShake 5806.
4. `stage == Stage.Play && paused && !finalShown`: OnGestureShake 5800, OnVoiceCommand 6124 (onPause), game.ShowVoicePhrase 6095.
5. `CurrentScreen == PreGameScreen.Records`: OnGestureShake 5828, OnVoiceCommand 6121, ветка 6083, регрессии 16016/16062/16080.
6. `CurrentScreen == PreGameScreen.Record`: OnGestureShake 5811, OnVoiceCommand 6122.
7. `game.PauseViewsOpen`/`game.PauseCameraOpen` на паузе: OnGestureShake 5788/5794, OnVoiceCommand 6131-6132.
8. `finalShown`: OnGestureShake 5800, OnVoiceCommand 6124-6125, журнал 2016; 34 вхождения по файлу.
9. `sceneSetupActive && sceneSetupStage == ...`: SceneSetupFinishRequested 1882, GoSceneSetupNext 8127, GoSceneSetupReady 8161, RestartSceneSetup 8265, тик 8342.
10. `tutorialStep == TutorialStep.Nod`: OnGestureActivated 6009, NextTutorialStep 6030, регрессия 16327/16354.

## E. Сверка со спеками

Имена экранов и команд в коде почти везде снабжены S/T-метками в комментариях, и они находятся в перечисленных спеках:

- trial-pre-game.md: экраны до трека — Contract «Экраны до трека» (стр. 286), вход/ритуал/узнавание (145-259), сценарии 12-46; «Это я», ритуал — 302/328/338-348/402.
- trial-layout-gesture.md: экраны с целями — Scenarios 31-55 (33/37/43/45/47/53/55), Contract «Окно» 140-151, «Экраны сцены в рамке» 155, «Надписи» 163, регрессия и снимки 169; S148 меню паузы — 147-148; S151 итоги и предложение показа — 55; S141 — 151.
- trial-dance-flow.md: S101-S106 — пауза позой, меню паузы (16, 107), ожидание начальной позы S104-S105, предложение показа S106 (111, 117), «Окно: ход танца» 101-115.
- trial-gesture-menu.md: нажатие/подтверждение-отмена/наведение/обучение — Варианты 58-77; кивок/покачивание — 14-48, 100-264; экран обучения 285; поток обучения в окне 309; S80-S84, S95, S137-S138.
- trial-voice-menu.md: команды словаря («старт», «сначала», «продолжить», «к трекам», «да»/«нет», скорость, ракурс, листание) — сценарии 22-35, контракт окна 142-171, листание голосом T110x2 125-135.
- trial-duel.md: «Играть вдвоём»/«Войти одному»/места — Scenarios 29-84 (31/55/63/65/67), «Крепление игроков за местами» 100, окно 133-148, ответы вдвоём без мыши 155-173 (T110aa).

Только в коде (в этих шести спеках по имени не нашёл):
- `PreGameScreen.Stub` (PreGameChrome.cs:114) — заглушка «В разработке»;
- `AppMode` Probe/Scene (MainWindow.cs:1190; ключ --mode, Program.cs:473-474) — режим пробник/сцена сенсора (описан в trial.md, не в этих шести);
- двойная модель шагов настройки: `SceneSetupStage` в MainWindow.cs:733 и `SceneSetupStep` в PreGameChrome.cs:355 — параллельные перечисления одного процесса в двух классах;
- `DuoDemoMatchKind` (демо-матч вдвоём, MainWindow.cs:476);
- `gesturesFrozen` (заморозка часов жестов для снимков, MainWindow.cs:821; сброса false в коде нет);
- F11 полный экран (1973-1977; своя спека trial-fullscreen.md, из шести не входит).

## Итог для решения про конечный автомат

Естественные «состояния» автомата: Stage (2) x UiMode (2) x PreGameScreen (24, только в PreGame) x флаги Play (paused, pauseMenuOpen, finalShown, resumeCountdown, startGate, previewMode, attemptOpen) x шаги настройки сцены (SceneSetupStage 6 при sceneSetupActive, SceneCheck при sceneCheckActive) x фазы ритуала (RitualPhase 7 на экране Login). Входы: 6 клавиш (PreviewKeyDown 1940-1988), ~22 голосовых действия с гардами экрана (6113-6224), 3 жест-события (1797-1807), ~50 событий двух хромов (1796-1932), тик часов (1989), старт-снимок ApplyStartup (1992). Все смены экрана проходят одну точку PreGameChrome.Show (4198); смена ступени — одну точку ShowPreGame (5083); режима — SetUiMode (8584).
