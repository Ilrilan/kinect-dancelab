# Факты: покрытие экранов жестами и голосом, критерии интерфейса, матрица снимков
(explorer, 2026-12-31; бриф .pm/briefs/explorer-e2e-coverage.md; код только читался)

Легенда ввода: Ж = жест (DriveGestures/демо-поза, Regression/Drivers.cs:47-97); Г = голос
FeedFixture с WAV (Regression/VoiceFixtures.cs:14-57); К = клавиша SendKey (Drivers.cs:124);
В = внутренний вызов (Press/RaiseEvent/переход потока/--game-state).

## 1. Таблица покрытия

Все регрессии запускаются одинаково: player.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game
--no-sensor --regress <набор> --journal (.pm/main_check.sh:31-35); music меняет seq
(gLO_sFM_cAll_d13_mLO1_ch02, main_check.sh:34). Игроки: по умолчанию 1, duo включает
--regress duo (Startup/StartupProfiles.cs:17, по facts-e2e-ui-testing.md); ракурсы: по
умолчанию из data/preview/appearance-demo.json (Startup/WindowSettingsLoader.cs:50-52).
Снимки: тот же seq + --game-state s --shot-after 3 --shot png (.pm/shots.sh:8), без
--players/--views.

Экран (Screens.cs:18-81) | регрессия | ввод
Login | PreGameLoginRegression (Regression/PreGameRegression.cs:78) | Ж (демо-ритуал --ritual-demo, OptionsParser.cs:70); duo: DuoLoginConfirm/Entrance/Profiles/HeadAnswers (Regression/DuoRegression.cs:76-88), Ж duo-головы
Menu | PreGameMenuRegression (PreGameRegression.cs:84) | Ж; плюс ассерт «кивок без цели ничего не жмёт» (PreGameRegression.cs:99-107)
Styles | PreGameStylesRecordsRegression (:116), PreGameStyleGesturesRegression (:132) | Ж (наведение+кивок, PreGameRegression.cs:124-133)
Records | PreGameStylesRecordsRegression (:116); вкладки голосом: CatalogVoiceTabsRegression.cs:51 (набор catalog) | Ж; Г (фикстуры фильтров)
Record (карточка) | PreGameRecordCardGesturesRegression (:147), PreGamePlaybackRegression (:150), PreGameVoiceOpenCardRegression | Ж; Г (PreGamePlaybackRegression.cs:71); открытие: OpenRecord(opts.Seq) В (PreGameRegression.cs:143)
Camera | UiGameScreensRegression (Regression/UiRegression.cs:124) на паузе | Ж, В
Views | сегмента регрессии нет | только В: снимок --game-state views (Startup/StartupRecordShots.cs:61-66)
Profiles | PreGameRitualProfilesRegression (:111) | Ж
Profile, ProfileEdit, ProfileColours, ProfileDelete | PreGameProfileEditorRegression (:113) | Ж, В
History | HistoryAttempts (:180), DemoHistory (:183), HistoryTail (:186), NewcomerJournal (:206) | Ж, В (временное хранилище истории, PreGameRegression.cs:159-176)
NextUp | отдельный сегмент не нашёл (не подтвердил) | снимок --game-state next-up (В); вероятно проходится в RitualProfiles, не подтвердил
Measures | регрессии нет | только В: снимок --game-state measures
PreviewOffer, PreviewDone | UiPreviewOffer/StopRegression (UiRegression.cs:207) | В (переходы потока); снимки: StartupRecordShots.cs:67-78
Tutorial | PreGameTutorialStepsRegression (:135) | Ж (демо-позы шагов)
SceneCheck | PreGameSceneCheckRegression (:81) | Ж, В
SceneParams | PreGameSceneParamsEmptyRegression (facts, PreGameRegression.cs:78-206) | В, Ж
SceneSetup | SetupEntry/Points/Accuracy/Answers/Exit (:87-109) | Ж; Г (PreGameSceneSetupAnswersRegression.cs:110)
Scene3d | сегмента нет | только В: снимок --game-state scene-3d
Settings | UiSettingsRegression (UiRegression.cs:211) | Ж; страница 2 открывается кликом В (GameScreenShots.cs:258-264 для снимка)
Stub | ничего (панель убрана, Screens.cs:77-80) | нет

Игровое состояние (ShotStates.cs:39-44) | регрессия | ввод
play | UiStartRegression (UiRegression.cs:118) | Ж, К, В
pause, pause-menu | UiStopPosePause (:137), UiPauseContinue (:142) | Ж (стоп-поза, покачивание), К
countdown | UiCountdownRestart (:151) | К (R)
final | инлайн UiRegression.cs:163-204 | В (FinishPlayback :163), Ж (:184-188), Г подан напрямую OnVoiceCommand (:200), не WAV
camera, camera-view-pause | UiGameScreens (:124) | Ж, К, В
stop-pose | UiStopPosePause (:137) | Ж (демо-кадр StopPoseDemo)
two-views | UiPauseVoiceViews (:147) | Г (число ракурсов, S134), В
two-views-no-video | регрессии нет | только В: снимок --game-state (GameScreenShots.cs:69-71, 133-138)
gesture-pause | сегмента нет | только В: снимок --game-state (GameScreenShots.cs:81-83, 193-211)
start-gate | UiStartGate (:155) | В, Ж
preview | UiPreviewOffer/Stop (:207) | В

Состояния снимков до игры (ShotStates.cs:16-35): все приходят только параметром
--game-state (В; валидация ShotStates.Apply:87-99), дальше раскладывает лестница старта:
StartupLoginShots (login*), StartupDuoShots (login-duo*, StartupDuoShots.cs:13-67),
StartupRecordShots (record*, camera-view*, views, preview-offer/done, record-duo,
game-duo, game-duo-lost, two-views-duo, StartupRecordShots.cs:16-119), StartupProfileShots
(profiles*...), PreGameShots (gesture-point, tutorial-*, PreGameShots.cs:29-69),
GameScreenShots (игровые, GameScreenShots.cs:54-99). Регрессии на эти состояния попадают
своими переходами, снимок поверх не делает проверок.

## 2. Пробелы

(а) Только В, К или --game-state: экраны Views, Measures, Scene3d (регрессий нет, выше);
состояния two-views-no-video и gesture-pause (регрессий нет); финал: голос проверяется
прямым OnVoiceCommand (UiRegression.cs:200), не через FeedFixture; duo-снимки: попытка
стартует клавишей R (StartupRecordShots.cs:105), «Вдвоём» на карточке жмётся RaiseEvent
(DuoNoVideoRegression.cs:49).
(б) Экранов без единого захода нет: каждый экран PreGameScreen достигаем либо регрессией,
либо снимком; исключение Stub (заглушка, экрана больше нет, Screens.cs:77-80).
(в) Состояния снимков без прогона или на одном сочетании (по именам png в
data/preview/pre-game/): countdown png нет на диске (покрыт только регрессией
UiCountdownRestart); camera-view-second снят под именем t109zc2-camera-second-row (имени
состояния нет); все duo-состояния (login-duo*, record-duo, record-card-duo, game-duo,
game-duo-lost, two-views-duo) снимались только в сочетании players=2 (лестница сама
включает duo); two-views-no-video только на одной записи gMH_sBM_cAll_d22_mMH2_ch01 c09
(GameScreenShots.cs:23-24); остальные состояния снимались только в базовом сочетании
players=1, views из appearance-demo.json, запись с видео (shots.sh:8).
(г) Словарь 57 команд (src/DanceLab.Voice/VoicePhraseTable.cs:170-241), в
data/voice-fixtures/manifest.json 55 записей. Нет фикстур у «два ракурса» (ViewsTwo,
VoicePhraseTable.cs:229) и «один ракурс» (:230). При этом файлы dva_rakurs.wav и
odin_rakurs.wav лежат в data/voice-fixtures/, но в манифест не внесены; VoiceFixtures.FindPath
ищет только по манифесту (VoiceFixtures.cs:38-57), эти две команды WAV-путём не подать.
Остальные 55: имя файла = транслит фразы, соответствие 1:1 по манифесту (полный список не
привожу: 19 стилей, 3 фильтра, 6 «связка N», выбрать профиль, старт, назад, продолжить,
сначала, к трекам, медленнее, быстрее, обычная скорость, ракурс один-девять, ракурс
спереди/сзади/слева/справа, да, готово, нет, следующая страница, предыдущая страница).

## 3. Путь к записи без видео

Демо-каталог проверок: specs/player/set.txt, 60 записей (set.txt:1-69), грузится в
window.catalog (Startup/WindowStartupGame.cs:33). Записи «без видео» в set.txt нет:
duo-запись gLO_sFM_cAll_d14_mLO1_ch09 отсутствует в списке (у LO advanced там d13 и d15,
set.txt:49-51); регрессия грузит её напрямую window.LoadRecord по идентификатору
(DuoNoVideoRegression.cs:50-51), отсутствие видео ассертится VideoOk=false (:63-64);
у mLO1_ch01 того же танцора видео есть (DuoNoVideoRegression.cs:44-46). Для снимка
two-views-no-video берётся запись из каталога gMH_sBM_cAll_d22_mMH2_ch01 (set.txt:53) с
подменой второго ракурса на несуществующий c09 (GameScreenShots.cs:20-24, 133-138).
Выбор регрессией: всегда напрямую по идентификатору (В), ни жестом, ни голосом.
Жестами пользователь идёт: Главное меню, «Стиль», вкладка класса (S144), листание карточек
у края, карточка записи, «Старт». Сортировка ставит записи с видео первыми
(tools/player/TakesOrder.cs:20-22), карточка подписывает «без видео»
(tools/player/RecordCardTexts.cs:32). Но в демо-каталоге set.txt записи «без видео» нет,
значит из демо-каталога жестами на «без видео» не попасть; в живом каталоге путь
существует, если такая запись есть в наборе.

## 4. Критерии интерфейса для визуальных критиков (specs/player/)

вход и ритуал: pre-game.md:15 (S58), :25 (S63), :27 (S64), :33 (S67), :41 (S71)
главное меню: layout-gesture.md:33 (S140)
стили: layout-gesture.md:39 (S143); записи и карточка записи: layout-gesture.md:41 (S144),
:43 (S145); каталог: catalog.md:12-31 (S1-S10)
профили и мерки: layout-gesture.md:47 (S147)
история: history.md:30-60 (S1-S12)
проверка сцены: scene.md:29 (S114); настройка сцены: scene.md:25 (S112), :27 (S113),
:65 (S126), :69 (S128); параметры сцены: scene.md:35 (S117); 3D: scene.md:37 (S118);
синтетические состояния: scene.md:39 (S119)
ракурсы эталона: reference-views.md:15-21 (S131-S134); дубль якорей в scene.md:75-83
обучение: gesture-menu.md:33 (S80), :40 (S83), :57 (S157)
настройки стр.1: settings.md:12-24 (S1-S7); стр.2 способы: gesture-menu.md:55 (S156);
кнопка «Нет»: gesture-menu.md:53 (S155)
игровой экран соло, отсчёт: play-states.md и ui.md якорей вида «**S**» не содержат
(grep 0), требования в прозе без номеров (построчные ссылки не подтвердил); стоп-поза:
dance-flow.md:12 (S101); пауза: dance-flow.md:16 (S103), layout-gesture.md:49 (S148);
ожидание начальной позы: dance-flow.md:18 (S104), :20 (S105); итоги и показ:
layout-gesture.md:55 (S151), dance-flow.md:22 (S106)
вдвоём: duel.md:31-83 (S1-S27; игра S12 duel.md:53, подсказка «игрока не видно» S8
duel.md:45, вопрос «Играем вдвоём?» S16 duel.md:65)
два ракурса в игре: reference-views.md:15-19 (S131-S133)

## 5. Матрица снимков

Вызов: player.exe --seq <id> --ui game --no-sensor --game-state <s> --shot-after N --shot
файл.png (.pm/shots.sh:8). Все ключи одного парсера и сочетаются: --seq (OptionsParser.cs:20),
--players 1|2 (:48-52), --camera (:55), --views 1|2 (:59-63), --camera2 (:67), --shot (:91),
--shot-after (:92); валидация состояния ShotStates.Apply (ShotStates.cs:87-99). То есть
снимок заданного состояния с players 1|2, views 1|2 и любым seq уже выражается командной
строкой: добавить к вызову shots.sh --players 2 --views 2 --camera2 c03 (или сменить --seq).

Сегодня от остальных отличаются:
- two-views-no-video: запись и камера захардкожены (NoVideoSeq/NoVideoCamera,
  GameScreenShots.cs:23-24, 133-138), ключом --seq не переопределить; виды сами ставятся 2.
- two-views: сам ставит 2 вида даже без --views 2 (GameScreenShots.cs:141-153).
- game-duo, game-duo-lost, two-views-duo: duo и попытку включает лестница StartDuoDemo +
  LoadRecord + SendKey R (StartupRecordShots.cs:87-115); two-views-duo сам ставит 2 вида
  (:95-98); game-duo-lost требует --shot-after 4 (:109-110); --players в CLI не нужен.
- record-card-duo, record-duo: StartDuoDemo внутри (StartupRecordShots.cs:42-49, 79-85);
  record-card-duo сам ищет связку с несколькими исполнениями (:47).
- login-duo, login-duo-confirm, login-duo-result: демо duo-ритуала внутри
  (StartupDuoShots.cs:13-67).
- settings-methods: программный клик «›» второй страницы (GameScreenShots.cs:258-264).
Остальные состояния единообразны: один вызов shots.sh, players=1, views из демо-файла,
запись gLO_sBM_cAll_d14_mLO5_ch01 с видео; фактические снимки на диске все в этом
сочетании, кроме duo-имён и two-views-no-video (data/preview/pre-game/).

Итог для планирования: чтобы покрыть сочетания, достаточно комбинаций --players/--views
и смены --seq для записей с видео и без (без видео: gLO_sFM_cAll_d14_mLO1_ch09, но для
состояния two-views-no-video нужна правка кода или новая ветка лестницы, так как запись
там константа; в каталоге set.txt записи без видео нет).
