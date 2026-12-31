# Факты для сквозного тестирования плеера (жесты и голос, все сочетания настроек)

## 1. Целевые экраны и состояния

UI строится кодом, XAML в tools/player нет (find: 0 файлов). Экраны до игры: enum PreGameScreen,
src/DanceLab.Core/Flow/Screens.cs:18-81: Login, Menu, Styles, Records, Record, Camera (ракурс), Views (ракурсы эталона), Profiles,
Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures, PreviewOffer, PreviewDone, Tutorial, SceneCheck,
SceneParams, SceneSetup, Scene3d, Settings, Stub. Ступени Stage PreGame|Play (Screens.cs:8-12). Состояния игры: play, pause,
pause-menu, countdown, final, camera, camera-view-pause, stop-pose, two-views, two-views-no-video, gesture-pause, start-gate,
preview (tools/player/ShotStates.cs:39-44). Снимки до игры (ShotStates.cs:16-35): login*, ritual-timeout, scene-check*, library*,
main-menu, styles*, records*, record, record-card, record-card-duo, camera-view*, views, profiles*, history*, next-up, measures,
scene-params*, scene-setup*, scene-3d, settings, settings-methods, voice-heard, login-duo*, record-duo, game-duo*, two-views-duo,
tutorial-*, preview-offer, preview-done.

Виды: MainWindow.cs + файлы вида в tools/player (GameChrome.Views.cs, CountdownView.cs, FinalResultsView.cs, TutorialView.cs,
SceneSetupView.cs, SceneParamsView.cs, DuoScreenView.cs, DebugPanelView.cs, HudShellView.cs). Раскладка состояний:
Startup/StartupLoginShots.Apply, StartupRecordShots, StartupDuoShots, StartupProfileShots (Startup/WindowStartupGame.cs:79-82);
игровые состояния: Shots/GameScreenShots.cs, Shots/PreGameShots.cs.

Проверки регрессий по экранам:
- вход и ритуал: PreGameLoginRegression (Regression/PreGameRegression.cs:78); duo-вход:
DuoLoginConfirm/Entrance/Profiles/HeadAnswersRegression (Regression/DuoRegression.cs:76-88)
- проверка сцены: PreGameSceneCheckRegression (PreGameRegression.cs:81); главное меню:
PreGameMenuRegression (:84); настройка сцены: PreGameSceneSetupEntry/Points/Accuracy/ Answers/ExitRegression (:87-109);
PreGameSceneParamsEmptyRegression
- стили и записи: PreGameStylesRecordsRegression (:116), PreGameStyleGesturesRegression
(:132); каталог: CatalogBrowse/RingCards/RunsRegression (Regression/CatalogRegression.cs:54-62)
- карточка записи: PreGameRecordCardGesturesRegression (:147), воспроизведение:
PreGamePlaybackRegression (:150)
- профили и история: PreGameRitualProfilesRegression (:111), ProfileEditor (:113),
HistoryAttempts (:180), DemoHistory (:183), HistoryTail (:186), NewcomerJournal (:206)
- обучение: PreGameTutorialStepsRegression (:135); голос: PreGameVoiceSpeedAngleRegression
(:138), PreGameVoiceOpenCardRegression
- игра: UiStart, UiGameScreens, UiStopPosePause, UiPauseContinue, UiPauseVoiceViews,
UiCountdownRestart, UiStartGate, UiPreviewOffer/Stop, UiOpenRace*Regression (Regression/UiRegression.cs:118-211); настройки:
UiSettingsRegression (:211)
- вдвоём: DuoPlayStart/Final/Solo/NoVideo/PlayerLossRegression (DuoRegression.cs:88-103)

## 2. Жесты

Имена: Nod (кивок), Shake (покачивание), SideArm (вторая рука), Foot Right/Left (нога), CursorHold (удержание курсора), Pointing
(курсор-указка), листание у края (EdgePager). Распознавание: src/DanceLab.Core/Gestures/GestureTracker.cs:37 (кадр: Nod, Shake,
Pointing, SideArmConfirmCount), FootConfirmTracker.cs:39, EdgePager.cs:24, демо-позы GestureDemo.cs:16. Слой окна:
tools/player/GestureController.cs:39 (события Activated:126, FreeNod:131, SideArm:136, Foot:142, Shake:145; Step:169; HoldSec:76;
маска Methods:82). Перевод в команды (единый вход UserInput): tools/player/Input/GestureInput.cs:44 (Shake = Cancel), :57 (Nod без
цели = Confirm), :74 (Nod на цели = Press/команда цели), :99 (SideArm = Confirm), :112 (Foot правая Confirm, левая Cancel), :137
(TurnPage = PageNext/PagePrev). Куда ведут: таблица переходов PlayerFlow (src/DanceLab.Core/Flow/PlayerFlow.cs:71 TableData,
строки по семействам PlayerFlow.PreGame.*.cs и PlayerFlow.Play*.cs); «‹ Назад» шапки: BackRoutes.cs:21-74. Включатели способов:
Startup/WindowCommandInput.cs:20, Startup/WindowSettingsLoader.cs:33.

Моделирование в регрессиях и снимках: DriveGestures(pose, ticks) по 1/30 с (Regression/Drivers.cs:65), поза наведения
GesturePointAt (:55), точка цели GestureAimAt (:47), кивок/покачивание сдвигом головы WithHeadShift (:78), удержание HoldTicks
(:97), duo-голова DriveDuoHead (:85), клавиша SendKey (:124). Демо-ритуал: ключ --ritual-demo (OptionsParser.cs:70) ставит
ritualState.RitualDemo (Startup/WindowStartupGame.cs:22); поза стойки RitualDemo (src/DanceLab.Core/Profiles/RitualDemo.cs:13),
распознаётся на входе (MainWindow.Login.cs:71-125).

## 3. Голос

Словарь: 57 команд, src/DanceLab.Voice/VoicePhraseTable.cs:166-242. Стили: балетный джаз, брейк, ваак, стрит, крамп, эль эй, лок,
поп музыка, хип хоп, хаус (:170-179); полные: урбан, корейский поп, микс, китайский классический, китайский народный, классический
джаз, чарльстон, тэп, свободный стиль (:182-190); фильтры базовые/продвинутые/полные (:191-193); связка ноль..пять (:195-200);
выбрать профиль, старт, назад, продолжить, сначала, к трекам (:201-206); медленнее, быстрее, обычная скорость (:208-210); ракурс
один..девять и ракурс спереди/сзади/слева/справа (:214-226); два/один ракурс (:229-230); да, готово, нет (:234-236);
следующая/предыдущая страница (:240-241).

Обработка: распознавание Vosk, src/DanceLab.Voice/VoiceListener.cs; модель data/models/vosk-model-ru-0.42
(tools/player/VoiceController.cs:18); разбор текста VoicePhraseTable.Parse (VoicePhraseTable.cs:273). Точка входа в плеер: событие
VoiceController.Command (VoiceController.cs:42) -> VoiceInput.Command (tools/player/Input/VoiceInput.cs:45) -> Translate таблицей
(:71-123) -> UserInput.Submit (Startup/WindowCommandInput.cs:48-63). Слушает только на разрешённых экранах: SetAllowed
(VoiceController.cs:101), состояние VoiceStateResolver.Resolve (:144).

Подача без микрофона есть: FeedFixture(byte[] pcm16kMono, length) подаёт WAV 16 кГц моно 16 бит в слушатель
(VoiceController.cs:116-133; нужна модель Vosk). Фикстуры: data/voice-fixtures/manifest.json и WAV-файлы
(Regression/VoiceFixtures.cs:40-52; в каталоге есть baletnyy_dzhaz.wav, da.wav, dva_rakursa.wav и др.). Использование: Regression/
CatalogVoiceTabsRegression.cs:51, PreGamePlaybackRegression.cs:71, PreGameSceneSetupAnswersRegression.cs:110. Минимальная точка
без модели и звука: VoiceInput.Command(VoiceCommand) (VoiceInput.cs:45) либо сразу UserInput.Confirm/Cancel/ Press с
FlowSource.Voice (WindowCommandInput.cs:48-63): тем же путём зовут проверки.

## 4. Параметры запуска

tools/player/OptionsParser.cs: --seq (:20), --tracker (:21-25), --mode probe|scene (:27-31), --ui game|debug (:34-38),
--game-state (:40-44, валидация ShotStates.Apply:87-99), --players 1|2 (:48-52), --camera (:55, cNN 1..9), --views 1|2 (:59-63),
--camera2 (:67), --no-sensor (:69), --ritual-demo (:70), --fullscreen (:75), --zoom 1.0..3.0 (:78), --speed (:86), --shot (:91),
--shot-after сек (:92), --live-advisor (:102), --profiles файл (:108). OptionsReplay.cs: --replay skeleton.jsonl (:20),
--replay-speed (:31), --replay-loop (:53); --replay с --no-sensor запрещён (:47). OptionsRegress.cs: --regress
media|ui|pregame|music| catalog|duo|capture|stress (:25-27), capture требует --replay (:30-35). OptionsTour.cs: --tour каталог
(:19), --tour-set (:22), --tour-times (:39), --tour-zooms (:47). OptionsJournal.cs: --journal (:20), --no-journal (:21),
--journal-print (:31). OptionsHeadless.cs: --scan (:21), --stats (:24), --advisor-check (:27), --scan-stop-pose (:30),
--scan-still (:34), --scene-check (:39), --scan-window (:55).

Записи data/captures для переходов: код плеера на них не ссылается; переходы в регрессиях делаются демо-позами (раздел 2) и
--ritual-demo, не записями. Записей 30, имена и размеры: 10 drift-записей kinect по 718-723M, room-corner 579M; kinect_pointing
12M и kinect_movements 9.2M (19.12.2026; по именам похожи на указку/движения, но пригодность для переходов кодом не подтверждена);
spin/static kinect и nuitrack 0.75-6.5M; kinect-face 1.8M; nuitrack_cfg-read 8K, gpu-check 16K/28K. Длительностей в именах нет.

## 5. Режимы и настройки

Режим «с видео» или «без видео» задаётся выбранной записью, отдельной настройки нет: RecordEntry.HasVideo => VideoCameras().Count
> 0 (tools/player/RecordEntry.cs:99), подпись «без видео» на карточке (RecordCardTexts.cs:32), сортировка сначала с видео
(TakesOrder.cs:20-22). Эталон показывается призраком: GhostCanvas (MainWindow.cs:114-121); у записи без видео ракурсы призрачные:
снимок two-views-no-video на записи gMH_sBM_cAll_d22_mMH2_ch01 с камерой c09 (Shots/GameScreenShots.cs:20-24, 133-136); сегмент
вдвоём без видео Regression/DuoNoVideoRegression.cs:26. Мокап игрока: --no-sensor (Startup/ WindowStartupDirect.cs:34-39) и
--players 2, демо-тела (WindowStartupGame.cs:67-71).

Число ракурсов: ключ --views (OptionsParser.cs:57-63), настройка ViewCount в appearance.json, перекрытие --camera2; применение
Startup/WindowSettingsLoader.cs:48-73 (ApplyAppearance, ApplyViewCount через ViewsFeature.SetViewCount). Число игроков: --players
(OptionsParser.cs:48); duo включён при opts.Players == 2 или --regress duo (Startup/StartupProfiles.cs:17). Хранилища:
data/settings/tuning.json (src/DanceLab.Core/Settings/TuningStore.cs:159-168; поля HoldSec, Nod, Shake, SideArm, Foot, CursorHold,
Voice: 172+), data/settings/appearance.json (AppearanceStore.cs:168-176), data/profiles/profiles.json (ProfileStore.cs:32-41). В
регрессиях и снимках читаются демо-файлы data/preview/tuning-demo.json и data/preview/appearance-demo.json
(WindowSettingsLoader.cs:27-29, 50-52), рабочие файлы не читаются и не пишутся.

## 6. Меню настроек

Экран «Настройки» (PreGameScreen.Settings, Screens.cs:73-76): открыт из главного меню строкой Press Settings.Open
(src/DanceLab.Core/Flow/Targets.PreGame.Misc.cs:31, PlayerFlow.PreGame.Misc.cs:38), назад «‹ Главное» (BackRoutes.cs:29). Две
страницы: страница 1 «Удержание позы и жеста», значение крупно и полоса «−»/«+»; страница 2 «Способы подтверждения», шесть
строк-включателей (Regression/UiSettingsRegression.cs:35-59); способы Nod, Shake, SideArm, Foot, CursorHold, Voice
(tools/player/SettingsMethod.cs:9-17); нельзя выключить все способы «да» (:84-108). Снимки: --game-state settings и
settings-methods (ShotStates.cs:29, 33). Регрессия: сегмент UiSettingsRegression набора ui (UiRegression.cs:211).

Смежные экраны настроек-вида: Параметры сцены SceneParams (Screens.cs:64-66), Полная настройка SceneSetup (:67-69), 3D сцена
Scene3d (:70-72), Ракурсы эталона Views (:33-35, открывается с «Ракурса», назад в основной ряд BackRoutes.cs:44-47); снимки
scene-params*, scene-setup*, scene-3d, views (ShotStates.cs:24-29); регрессии PreGameSceneCheck (:81),
SetupEntry/Points/Accuracy/Answers/Exit (PreGameRegression.cs:87-109), PreGameSceneParamsEmpty, UiOpenRace*Regression
(UiOpenRaceRegression.cs:93-101).

## 7. Наборы снимков и регрессий

.pm/shots.sh: вызов «bash shots.sh prefix state [state...]» (shots.sh:2); на каждый state один прогон player.exe --seq
gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --game-state s --shot-after 3 --shot data/preview/pre-game/prefix-s.png
(shots.sh:8); набор задаётся перечислением состояний из раздела 1. Тур ракурсов по списку записей: --tour, --tour-set
(OptionsTour.cs:19-22, Shots/TourRunner.cs:103).

Регрессионные наборы --regress (OptionsRegress.cs:26-27):
- ui: старт, игровые экраны, стоп-поза и пауза, пауза-продолжить, пауза+голос+ракурсы,
отсчёт-рестарт, start-gate, показ, настройки (UiRegression.cs:118-211) и ракурсы UiOpenRace* (UiOpenRaceRegression.cs:93-101); лог
data/preview/trial-regress-ui.log
- pregame: сегменты раздела 1 (PreGameRegression.cs:78-206), живая модель советчика с
--live-advisor (OptionsParser.cs:101-102)
- duo: duo-вход, переключатель игроков, solo-вход, игра и финал вдвоём, запись без видео,
потеря игрока (DuoRegression.cs:76-103)
- music: музыка записи без видео, отдельная запись gLO_sFM_cAll_d13_mLO1_ch02
(MusicRegression.cs:69-104, .pm/main_check.sh:32-34)
- catalog: библиотека, карточка связки, ряд исполнений (CatalogRegression.cs:54-62)
- media: медиа-quirks MediaElement (MediaRegression.cs:113)
- stress: стрессы открытий носителя (WindowStartupDirect.cs:51)
- capture: протокол игры по записи, только с --replay (OptionsRegress.cs:30-35,
CaptureRegression.cs:115) Прогон целиком: «bash main_check.sh N наборы...»: сборка, тесты, прогоны, свежесть лога
(.pm/main_check.sh:3-49), запуск окна обёрнут в .pm/run.cjs. Оформления game|debug переключаются по F4, покрывается набором ui
(OptionsRegress.cs:19-20).
