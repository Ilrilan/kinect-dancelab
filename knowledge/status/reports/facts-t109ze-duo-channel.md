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

## Дополнение: холст призрака и зоны игроков (в работе)
