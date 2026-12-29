# Факты для T109ze-b: вторая сцена в парной игре

Статус: готово

## Итог

### 1. DuoLayoutView.cs, строки 90-126
- Подтверждено: при duoAttemptOn панель видео и панель сцены переносятся из views в среднюю колонку duoCenter: ghostPanel добавляется первым («сцена с призраком эталона, низ»), videoPanel поверх («видео поверх, когда запись с видео») — tools/player/DuoLayoutView.cs:82-88.
- secondViewPanel в парной игре изымается из ghostPanel и добавляется отдельным ребёнком duoCenter поверх панели видео (внутри ghostPanel его закрывает непрозрачное видео) — tools/player/DuoLayoutView.cs:90-97.
- Ветка возврата в соло (108-127): панели возвращаются в views, secondViewPanel вставляется в ghostPanel перед hudPlate (IndexOf(hudPlate), Insert на 126).
- Колонки строит DuoScreenView, не DuoLayoutView: сетка duoViews из трёх Star-колонок, левая зона (строка счёта + холст _ghostLeft), центр = duoCenter, правая зона (_ghostRight), поверх слой разделителей — tools/player/DuoScreenView.cs:47-94; доступ к зонам ZoneGhostLeft/ZoneGhostLeft — DuoScreenView.cs:106,109.

### 2. Канал кадров игроков в парной игре
- Подтверждено: в парной игре кадры игроков НЕ проходят через game.SetGhostUser. Живой тик при DuoAttemptOn уходит в UpdateLiveDuo и соло-ветка не исполняется — tools/player/Features/AttemptLiveRun.cs:91-97 (комментарий 87-90: «при игре вдвоём тик уходит в UpdateLiveDuo»); вызов game.SetGhostUser на строке 142 относится только к соло.
- Путь пары: AttemptLiveRun.UpdateLiveDuo (AttemptLiveRun.cs:80) → MainWindow.UpdateLiveDuo (tools/player/MainWindow.Duo.cs:70) → DuoAttemptRunner.UpdateLiveDuo (tools/player/Features/DuoAttemptRunner.cs:179); на каждый тик места: host.StepUserBody(run, ...) (DuoAttemptRunner.cs:229 демо, 236 с сенсором), результат в run.LastFrame и run.LastComparison (231-232, 238-239).
- Рисуются игроки в холсты зон: DuoZoneRenderer берёт run.LastFrame и зовёт zoneGhost.SetUser(frame, deviation) — tools/player/Features/DuoZoneRenderer.cs:119-135; zoneGhost это duoScreen.ZoneGhostLeft/ZoneGhostRight (tools/player/DuoScreenView.cs:106,109; связка в MainWindow.Duo.cs:90-96).
- Сброс зон идёт мимо game.SetGhostUser: clearZoneGhostLeft/Right зовут duoScreen.ZoneGhostLeft/Right.SetUser(null, null) напрямую — tools/player/MainWindow.Duo.cs:82-83.
- game.SetGhostUser кормит оба холста: attemptGhost.SetUser + attemptSecondScene?.SetUser — tools/player/GameChrome.Attempt.cs:193-197. Вызовы SetGhostUser: соло-тик (AttemptLiveRun.cs:129,142), канал сенсора ISensorSessionHost (tools/player/MainWindow.Capture.cs:284), сбросы UserBodyDisplay.cs:65, SensorSessionController.cs:233, RecordCardLoader.cs:75 — все не тик парной попытки.

### 3. Средняя колонка в парной игре
- Подтверждено: средняя колонка показывает призрак эталона (ghostPanel с window.ghost; эталон кормится на каждом тике: ghost.SetReference(track.Sample(t)) — tools/player/MainWindow.Startup.cs:109) и панель видео поверх при видео; игроков в центре нет, они только в боковых зонах (см. вопрос 2). Плюс secondViewPanel как отдельный ребёнок duoCenter (DuoLayoutView.cs:90-97).
- GhostCanvas игровой сцены в парной игре — тот же window.ghost: он передаётся в UseAttemptElements при сборке (tools/player/MainWindow.Play.cs:76-78), внутри GameChrome становится attemptGhost (GameChrome.Attempt.cs:71). Полей-типа «игровой экран парной игры» нет.
- AttachSecondScene зовётся один раз на оба режима: tools/player/MainWindow.Play.cs:79 в CreateAttemptFeature; игровой экран один — internal readonly GameChrome game = new GameChrome() (tools/player/MainWindow.Input.cs:211). Отдельного игрового экрана парной игры нет.

### 4. Что получает secondGhost в парной игре
- Подтверждено: secondGhost получает только призрак эталона под вторым углом, игроков не получает.
- Цепочка: поле окна secondGhost — tools/player/MainWindow.cs:114 (GhostCanvas без пола, подписей и стрелки); сборка в рамку второго вида — tools/player/Startup/WindowViewParts.cs:41-51 (media2 строка 0, secondGhost строка 1); передача в GameChrome — MainWindow.Play.cs:79 AttachSecondScene(secondGhost); на каждом тике при видимости: secondGhost.SetReference(track.Sample(t)) и запасный SetFrame с нулями — tools/player/MainWindow.Startup.cs:110-123 (комментарий: перерисовка вручную, SetFrame основного призрака его не касается); угол: secondGhost.CameraYawRad = YawRad(secondViewCamera) — tools/player/Features/SecondViewController.cs:183; пропорции: secondGhost.SetLengths(ghostLen) — tools/player/Features/RecordCardLoader.cs:91.
- Кадров игроков в парной игре второй холст не получает: единственный канал в него — SetGhostUser (GameChrome.Attempt.cs:196), а на тике пары он не вызывается (вопрос 2). Регрессия проверяет у secondGhost только видимость и угол (tools/player/Regression/DuoNoVideoRegression.cs:79-90), содержимое игрока не проверяет.

### 5. Тесты DuoLayoutViewTests.cs и заглушки
- Подтверждено, факты (tests/DanceLab.View.Tests/DuoLayoutViewTests.cs): Solo_KeepsPanelsInViews_AndClearsZones (77), DuoGame_MovesPanelsIntoCenterColumn (103), DuoGame_WithoutVideo_VideoPanelHidden (128), DuoThenSolo_RestoresPanels_AndSecondViewBeforeHud (146).
- Заглушка окна: Harness (21-61) — панели как поля (Views, DuoCenter, DuoViews, VideoPanel, GhostPanel, SecondViewPanel, HudPlate, разделители), записывающие делегаты Calls (33), Scores (34-35), счётчики ClearLeft/ClearRight (36), флаги DuoOn/VideoOk/GameMode (37-39); стартовое размещение PlacePanels (54-60): второй вид в GhostPanel. Окно не создаётся, STA через StaRunner (63-71, комментарий 4).
- Заглушек самого игрового экрана парной игры (DuoScreenView/GameChrome для duo) в этом файле нет. SetGhostUser логируют: tests/DanceLab.View.Tests/StubAttemptView.cs:88 (Calls.Add("SetGhostUser " + (frame != null))), RecordCardLoaderTests.Fakes.cs:54, RecordCardFeatureTests.Stubs.cs:44; без лога RecordCardSpeedTests.Fakes.cs:40. Для второй сцены записывающей заглушки холста нет вообще: GhostCanvas запечатан, факты читают UserAnchor/UserBounds реального холста — tests/DanceLab.View.Tests/GameChromeSecondSceneTests.cs:1-6, тесты 18, 35, 51, сборка 69-84. Аналогичный приём для «вторая сцена получает кадры игроков»: реальный GhostCanvas + чтение UserAnchor/UserBounds.
- Факт «SetGhostUser кормит и вторую сцену» уже покрыт: GameChromeSecondSceneTests.cs:18 (оба холста), 35 (без присоединения только основной), 51 (null уходит в оба).

### 6. Регрессии: набор duo и окно второго вида
- Подтверждено: ключ --regress принимает duo — tools/player/OptionsRegress.cs:17-26 (duo на 26). Состав набора — RunDuoRegression (tools/player/Regression/DuoRegression.cs:46-105): DuoLoginConfirmRegression (76), DuoLoginEntranceRegression (79), DuoLoginProfilesRegression (82), DuoLoginHeadAnswersRegression (85), DuoPlayStartRegression (88), DuoPlayFinalRegression (91), DuoPlaySoloRegression (94), DuoNoVideoRegression (97), DuoGestureFloorRegression (100), DuoPlayerLossRegression (103). Лог data/preview/trial-regress-duo.log (49). Запуск — tools/player/Startup/WindowStartupGame.cs:104.
- DuoPlayStartRegression про окно второго вида (блок window.viewsFeature.ViewCount == 2, строки 133-183): панель второго вида в средней колонке и видима (138-141); ширина 32% ширины панели сцены (142-146); панель в duoCenter с порядком выше videoPanel (151-160); высота не выше 2/3 duoCenter и 90% панели сцены (163-168); высота сходится с шириной как 16:9 на число частей (2 при показанном media2) плюс 4 пикселя рамки (171-177); строка журнала «второй-вид-вдуо» (178-182). Проверок содержимого второй сцены (кадры игроков) нет.

### 7. Снимки GameScreenShots.cs
- Подтверждено: выбор состояния — switch по window.opts.GameState, tools/player/Shots/GameScreenShots.cs:56-93; случаи two-views (66-68) и two-views-no-video (69-71).
- two-views-no-video: TwoViewsNoVideoForShot (130-135) — ставит SecondViewCamera = c09, LoadRecord(NoVideoSeq), затем TwoViewsForShot; константы NoVideoSeq = gMH_sBM_cAll_d22_mMH2_ch01, NoVideoCamera = c09 (23-24, комментарий 20-22: единственная последовательность без файла ракурса c09).
- Другие состояния пары в этом файле не упомянуты; отдельного duo-состояния нет (это и есть место для two-views-duo).

- Пропущено / не в объёме: не читал спеки, чужие отчёты, картинки, credentials.json и data/; примеры включения duo-режима для снимка вне перечисленных файлов не искал по ограничению объёма.

## Дополнение: холст призрака и зоны игроков (готово)

### 1. GhostCanvas
- tools/player/GhostCanvas.cs:24: `internal sealed class GhostCanvas : FrameworkElement`. Файл 373 строки, из них 187 строк кода без комментариев и пустых строк.
- Свойства: CameraYawRad (GhostCanvas.cs:40), ShowLabels (:52), ShowFloor (:55), ShowDirectionArrow (:58), ScalePxPerM только чтение (:65), FloorScreenY только чтение (:68), ReferenceOpacity = 1.0 (:71), UserAtReferenceRoot (:79), UserAnchorResetSec (:86), HeadShiftXM (:93), HeadShiftYM (:104), internal AnchorUtcNow (:125), internal UserAnchor (:132).
- Методы: SetLengths(GhostLengths) (:149), SetReference(CanonicalFrame) (:154), SetUser(CanonicalFrame?, double[]?) (:160), SetFrame(15 параметров) (:185), SetStaticView(scalePxPerM, floorScreenY, centerScreenX) (:201), ReferencePoseHeightM (:212), ReferencePoseWidthM (:222), SetGroundShift(double) (:241), ResetFrame (:248), ReferenceBounds (:259), internal UserBounds (:267), ReferenceRootX (:277), ReferenceRootY (:284), static ComputeGroundShift(CanonicalTrack) (:293), internal static RootOf (:351), internal static DisplayRoot (:357), OnRender (:295).
- Угол вида: CameraYawRad (:40-49, пишет в scene и InvalidateVisual). Привязка человека к корню эталона: UserAtReferenceRoot (:79), вспомогательные UserAnchorResetSec (:86) и internal AnchorUtcNow/UserAnchor. Цвета костей: свойств нет, цвета статические из GhostSkin: эталон GhostSkin.ReferenceColor/ReferenceSkin (GhostCanvas.cs:333), игрок GhostSkin.UserBaseColor/UserSkin (:339). Видимость призрака эталона: ReferenceOpacity (:71), подаётся в DrawGhost (:333).

### 2. Позиционирование при UserAtReferenceRoot = true
- Смещение: чистая функция GhostUserAnchor.DisplayRoot (tools/player/GhostUserAnchor.cs:73-77): reference.RootForward + (user.RootForward - anchor.RootForward), то же по RootSide; высота корня остаётся от игрока (GhostUserAnchor.cs:97-98). Данные: корень эталона, текущий кадр игрока и якорь.
- Якорь: первый непустой кадр после ResetFrame или после перерыва без игрока дольше ResetSec (0,5 с); ставит GhostUserAnchor.Observe (GhostUserAnchor.cs:37-59), вызывается из SetUser при frame != null (GhostCanvas.cs:166); пустой кадр якорь не трогает (:168).
- SetUser (GhostCanvas.cs:160-171): запоминает user и userDeviation, зовёт Observe, InvalidateVisual.
- SetReference (GhostCanvas.cs:154-157): только присваивает поле reference, без InvalidateVisual.
- SetFrame (GhostCanvas.cs:185-193): прокидывает параметры в scene.SetFrame (GhostSceneView, следящий кадр SceneFollower) вместе с reference, lengths, groundShiftU, сдвигами головы; InvalidateVisual.
- ResetFrame (GhostCanvas.cs:248-252): scene.Reset() и userAnchor.Reset() (якорь и lastUserUtc в null, GhostUserAnchor.cs:63-67).

### 3. Человек без видимого эталона
- Да, через ReferenceOpacity = 0: раннего выхода по нулевой прозрачности в DrawGhost нет, рисование обёрнуто dc.PushOpacity(opacity) (tools/player/GhostFigurePainter.cs:43-45, :112).
- SetReference принимает non-nullable CanonicalFrame (GhostCanvas.cs:154), null передать нельзя; поле reference nullable (:116). Если эталон не задан: OnRender эталон не рисует (GhostCanvas.cs:331-334), а DrawnFrame возвращает кадр игрока без смещения (GhostUserAnchor.cs:91-94): привязка к корню не применяется, игрок рисуется в своём корне; якорь при этом всё равно запоминается через Observe.
- SetStaticView при reference == null берёт default-корень (GhostCanvas.cs:203).

### 4. Зоны парной игры
- zoneGhost имеет тип GhostCanvas: DuoZoneRenderer.cs:22-23; экземпляры new GhostCanvas() в tools/player/DuoScreenView.cs:30-31, наружу ZoneGhostLeft/ZoneGhostRight (DuoScreenView.cs:106-109).
- Создание зон: DuoScreenView.cs:47-94. Сетка трёх равных колонок (:53-55); строка счёта сверху зоны, холст в star-строке (:56-59, :74-77). Свойства холстов зон: ShowLabels=false, ShowFloor=false, ShowDirectionArrow=false, ReferenceOpacity=0.35, UserAtReferenceRoot=true (:60-64 левый, :78-82 правый); Margin от разделителя (:66, :84).
- Зона показывает: бледный эталон (0.35) и призрак игрока с краской отклонений; подписи и стрелка выключены. Строка «имя NN%» и подсказка «игрока не видно» внешние: game.ZoneScoreElement/ZoneHintElement (DuoScreenView.cs:58-59, :68-69, :76-77, :86-87).
- Цвета разделителей GameStyle.PanelBorder (DuoScreenView.cs:36-45); цвета фигур те же статические GhostSkin (п.1).

### 5. Кадры игроков
- run.LastFrame: CanonicalFrame?, унаследовано от UserBody.LastFrame (tools/player/UserBody.cs:40): кадр последнего тика StepUserBody, сбрасывается в null. run.LastComparison: AttemptComparison?, объявлено в tools/player/PlayerRun.cs:39, результат тика для зоны.
- Заполнение: DuoAttemptRunner.cs:231-232 (демо) и :238-239 (живой); пустое место: null (:211-212, :243-244).
- В зону: zoneGhost.SetUser(frame, deviation) (DuoZoneRenderer.cs:130), deviation = comparison.BoneDeviationRad при coverageOk, иначе null (:127-129); вид: SetStaticView(zoneScale, floor, centerScreenX) (:131, :141).
- Различие кадров: демо: левый Sample(t), правый Sample(t - DuoDemoLagSec) (DuoAttemptRunner.cs:227); живой: свой человек места через TryGetUser(view.Id) (:234). Цвет и skin у обеих зон одинаковы (GhostSkin.UserBaseColor, GhostCanvas.cs:339); надписей внутри холста нет (ShowLabels=false), имя даёт строка через setZoneScore (DuoZoneRenderer.cs:149-150).

### 6. Сброс зон
- MainWindow.Duo.cs:82-83: делегаты clearZoneGhostLeft/clearZoneGhostRight = () => duoScreen.ZoneGhostLeft/Right.SetUser(null, null), переданы в конструктор DuoLayoutView (:75-83).
- Вызов: DuoLayoutView.Update при выключении duo-вида зовёт clearZoneGhostLeft()/clearZoneGhostRight() (tools/player/DuoLayoutView.cs:138-139) и setZoneScore(0/1, empty, false, 0) (:136-137).
- Тик: окно зовёт UpdateDuoLayout() (MainWindow.Duo.cs:87, вызов в MainWindow.Startup.cs:91) и UpdateZones(t) (MainWindow.Duo.cs:100, вызов в MainWindow.Startup.cs:129). Тик зон: duoZone.Update → UpdateZoneSide с SetUser на каждой зоне (DuoZoneRenderer.cs:64-65, :130, :135). Интерфейс здесь не участвует: операции идут делегатами конструктора (Action/Func); IDuoAttemptHost (MainWindow.Duo.cs:158-171) поверхность раннера, зон не касается.

### 7. Вторая сцена
- Создание secondGhost: tools/player/MainWindow.cs:114: new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true }.
- Компоновка: WindowViewParts.cs:41-51: secondViewHost, две Auto-строки, media2 строка 0, secondGhost строка 1 (:44-47); свойства холста при компоновке не задаются.
- Угол: secondGhost.CameraYawRad = YawRad(secondViewCamera) (tools/player/Features/SecondViewController.cs:183); высота: secondGhost.Height = layout.PartHeight (:99); видимость: Collapsed при одном ракурсе (:178), Visible при двух (:184).
- Кормление эталоном: на каждом тике secondGhost.SetReference(track.Sample(t)) и SetFrame(false, 0,..., ActualWidth, ActualHeight, 1.0), запасной широкий вид (tools/player/MainWindow.Startup.cs:110-123).
- Пропорции и пол: при загрузке записи SetLengths(ghostLen) и SetGroundShift(groundShift) (tools/player/Features/RecordCardLoader.cs:91, :97; зонам там же :98-99).
- Человек: game.AttachSecondScene(secondGhost) один раз (tools/player/MainWindow.Play.cs:79); GameChrome.SetGhostUser кормит оба холста одними аргументами (tools/player/GameChrome.Attempt.cs:193-197).
- Набор для второго холста с тем же преобразованием, что secondGhost: ShowFloor=false, ShowLabels=false, ShowDirectionArrow=false, UserAtReferenceRoot=true; CameraYawRad = YawRad(камеры); SetLengths(ghostLen); SetGroundShift(referenceGroundShift); на тике SetReference(track.Sample(t)) и SetFrame(false, 0,..., w, h, 1.0); человек: SetUser(кадр, BoneDeviationRad с гейтом покрытия). Нюанс: secondGhost ведёт следящий кадр через SetFrame, зоны используют SetStaticView (DuoZoneRenderer.cs:131); у GhostCanvas один пользователь на холст, двух игроков на одном холст
е он не нарисует.

### 8. Холст с двумя людьми сразу
- GhostCanvas не умеет: одно поле user (GhostCanvas.cs:116-117), SetUser одного кадра (:160). Все экземпляры: главный ghost (MainWindow.Duo.cs:125), secondGhost (MainWindow.cs:114), зоны (DuoScreenView.cs:30-31), сцены входа и обучения (LoginScenesView.cs:111-133, LoginScenePanels.cs:27, TutorialView.cs:92); все вызовы SetUser по одному кадру (grep по tools/player).
- Двух и больше человек показывает другой холст: SceneCanvas.SetUsers(IReadOnlyList of (int id, ReconstructedPose pose)) (tools/player/SceneCanvas.cs:169), экран Scene3d (tools/player/Features/Scene3dUserFeed.cs:40-50) и виды спереди/сверху (tools/player/Features/SceneFeature.cs:220-221). Это аксонометрическая сцена проверки сенсора, другой рендер, не призраки GhostCanvas.

### Причина пустой второй сцены в парной игре (дополнительно)
- AttemptLiveRun.UpdateLive при duo уходит в UpdateLiveDuo(t) и возвращается (tools/player/Features/AttemptLiveRun.cs:95-97): SetGhostUser в парной игре не вызывается, центральный ghost и вторая сцена человека не получают; комментарий «центральный холст ghost в игре вдвоём призрака пользователя не получает» (tools/player/Features/DuoAttemptRunner.cs:176-177). Готовые кадры игроков для кормления уже есть: PlayerRun.LastFrame и PlayerRun.LastComparison.BoneDeviationRad.

### Итог дополнения
Подтверждено: ответы 1-8 выше, все с file:line. Дополнительно: в парной игре канал SetGhostUser не вызывается (AttemptLiveRun.cs:95-97), поэтому вторая сцена без человека; кадры и отклонения обоих игроков уже лежат в PlayerRun.LastFrame/LastComparison.
Неверно/неточно: в брифе «одиночная игра кормит вторую сцену через game.SetGhostUser» верно, но в парной игре канал отключён на входе в UpdateLive, а не из-за отсутствия данных; у зон подписи не в холсте, а отдельными элементами окна.
Пропущено: константы GhostSkin (конкретные цвета) не вскрывал, достаточно факта статичности; SceneCanvas описан только по сигнатуре SetUsers.
