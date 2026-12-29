# Разведка T109ze: второй вид эталона, призрак эталона и ракурс

## Второй вид (найдено)
- SecondViewController.cs:19-38 — состояние viewCount (1|2) и secondViewCamera (старт "c03"); хост IViewsHost даёт SecondViewPanel, SecondViewLabel, Media2, SecondGhost.
- SecondViewController.cs:80-99 UpdateSecondView: панель видна только при viewCount==2; ширина 45% ghostPanel.ActualWidth, высота 16:9; в парной игре не выше трети высоты duoCenter.
- SecondViewController.cs:165-227 ApplySecondViewSource: файл второй камеры = имя основного видео с заменой кода cXX на secondViewCamera (File.Exists рядом, иначе FindVideo); файла нет или запись без видео — secondGhost (GhostCanvas) с CameraYawRad=YawRad(secondViewCamera).
- SecondViewController.cs:119-140 — media2 позиция догоняет media при дрейфе >0.1с, счётчик secondViewCorrections; второй вид никогда не источник времени (S131).
- ViewsFeature.cs:59-90 — ViewsFeature = AngleRing + SecondViewController + CardViewController; IViewsState: CurrentCamera, ViewCount, SecondViewCamera, ZoomValue.

## Сцена и человек (найдено)
- GhostCanvas.cs:24-49 — сцена призраков: CameraYawRad (радиан, 0 = фронтальный c05) синхронизируется в GhostSceneView (GhostSceneView.cs:41-42), проекция мира в Project (GhostSceneView.cs:123-134).
- Угол основного призрака привязан к кольцу: AngleRing.cs:77,103 (PopulateAngles: ghost.CameraYawRad = YawRad(currentCamera)), ViewsFeature.cs:186,235 (SwitchAngle: сцена поворачивается вместе с видео). У secondGhost угол отдельный: SecondViewController.cs:178 из secondViewCamera.
- Человек рисуется тем же GhostCanvas: SetUser (GhostCanvas.cs:160-171), OnRender рисует GhostFigurePainter.DrawGhost(user, GhostSkin.UserBaseColor...) (GhostCanvas.cs:336-339). Якорь GhostUserAnchor (S123), у игрового холста UserAtReferenceRoot=true (MainWindow.Duo.cs:125).
- secondGhost человека не получает: единственные вызовы SetReference/SetFrame в MainWindow.Startup.cs:114-124; SetUser на secondGhost не вызывается нигде (MainWindow.cs:106-107: «без пола, подписей, стрелки направления и человека»; флаги MainWindow.cs:112-113 ShowFloor=false, ShowLabels=false, ShowDirectionArrow=false).
- Канал человека: тик попытки -> AttemptLiveRun.cs:100,129,142 -> game.SetGhostUser -> GameChrome.Attempt.cs:183-186 SetGhostUser -> attemptGhost.SetUser. Кадр сцены: VideoFrameStep.cs:65-88 -> game.SetGhostFrame -> GameChrome.Attempt.cs:174-182 -> attemptGhost.SetFrame.
- Истина о человеке: AttemptLiveRun.cs:100 (opts.NoSensor || s == null — демо), :129 (в показе S106 призрак игрока отключён SetGhostUser(null,null)); SensorSessionController.cs:233 (потеря сессии -> ghost.SetUser(null,null)); UserBodyDisplay.cs:65; DuoZoneRenderer.cs:64-65,135; RecordCardLoader.cs:75. Отдельного флага «показывать человека» у GhostCanvas нет: человек появляется, если SetUser получил кадр.

## Настройка «Ракурсы эталона» (найдено)
- Экран «Ракурсы эталона» паузы (S146, S148): IAttemptView.cs:27-33; корень GameChrome.cs:109-117; ряды строит CameraRowsBuilder.cs:49-55 (Targets.PauseViewsCount(1|2), текущий выбор отмечен).
- Переключение: CardViewController.cs:114-119 SetViewsCount — SetViewCount (SecondViewController.cs:235-259: 2 показывает панель и грузит источник, 1 прячет и закрывает media2) + SaveAppearance + UpdateCardViewCamera. Голос «один ракурс»/«два ракурса» идёт тем же путём (CardViewController.cs:109-112).
- Хранилище: CardViewController.cs:141-153 AppearanceStore.Save(appearancePath, new AppearanceSettings(viewCount, secondViewCamera)) — сохраняется сразу, переживает перезапуск. Второй ракурс: PickSecondView (CardViewController.cs:125-136).
- До игры: CardViewController.cs:95 preGame.SetViewsState(viewCount, secondViewCamera); экран «Ракурс» карточки показывает состояние (S130, T109zc).
- Видимость панели по viewCount ставит MediaFeature.cs:98 (MediaHost.SecondViewPanel).

## Кольцо ракурсов (найдено)
- Углы c01..c09: YawRad = -1 * (n-5)*40° (CameraCodes.cs:20-38), 0 у c05; позиции кнопок CameraRing.Layout (AngleRing.cs:110-128, c05 внизу-спина).
- PopulateAngles (AngleRing.cs:57-105): с видео — только камеры с существующим файлом; без видео — все девять, наличие не проверяется.
- SwitchAngle (ViewsFeature.cs:162-248): с видео переоткрывает файл с заменой кода cXX, позиция/пауза через pendingRestore/pendingResume/switchingCamera; ghost.CameraYawRad = YawRad(cam) (:235). Без видео (:169-193) — только ракурс, подпись, подсветка, азимут сцены. media2 и secondViewCamera SwitchAngle не трогает.
- «Второй ракурс» — не угол кольца, а отдельная камера второго вида secondViewCamera (SecondViewController.cs:33), выбирается рядом второго ракурса экрана «Ракурсы эталона» (IAttemptView.cs:33; PauseScreensOps.cs:47-86).

## Компоновка второго вида (найдено)
- Панель: MainWindow.Duo.cs:130-138 secondViewPanel — Grid в правом нижнем углу ghostPanel (Right/Bottom, Margin 0,0,8,8), IsHitTestVisible=false, по умолчанию Collapsed.
- Состав: Startup/WindowViewParts.cs:38-45 — secondViewHost (Grid) кладёт secondGhost и media2 друг на друга, обёрнуто в secondViewBorder (MainWindow.cs:116-121, рамка 2px), поверх secondViewLabel; вся панель добавляется в ghostPanel.
- Размер: SecondViewController.cs:88-99 — ширина 45% ширины ghostPanel, высота 16:9; в парной игре не выше трети высоты duoCenter; пересчёт каждый тик UpdateSecondView (SecondViewController.cs:80-141: позиция media2 догоняет media при дрейфе >0.1с, счётчик secondViewCorrections; второй вид никогда не источник времени).
- Носитель media2: MainWindow.cs:105-107 — MediaElement без звука (IsMuted, Volume 0), Manual/Close. Источник: SecondViewController.cs:180-196 — имя основного файла с заменой кода cXX на secondViewCamera (File.Exists рядом, иначе FindVideo); файла нет или запись без видео — призрак (SecondViewController.cs:199-226, ветки взаимно исключающие: файл -> secondGhost скрыт, призрак -> media2 закрыт).
- Кормление призрака второго вида: MainWindow.Startup.cs:108-124 — каждый тик secondGhost.SetReference(track.Sample(t)) и secondGhost.SetFrame(false,0..., secondGhost.ActualWidth/Height, 1.0) — тот же кадр эталона, своя камера, без рамки танцора.
- Парная игра: DuoLayoutView.cs:90-126 переезжает secondViewPanel между duoCenter и ghostPanel.

## Тесты и регрессии (найдено)
- Тесты View.Tests: SecondViewControllerTests.cs (5 методов), AngleRingTests.cs (7), GhostSceneViewTests.cs (8), CardViewControllerTests.cs:92-99 (PickSecondView вне 1..9 игнор), MediaFeatureTests.VideoLayout.cs:81,97 (видимость панели по viewCount, S136), CarrierOpsTests.cs:82 (ResumeCarrier_TwoViews_SecondViewSynced), DuoLayoutViewTests.cs:114,139,146-159 (переезд панели парной игры), ViewsFeatureTests.ViewsCount.cs, LoginLayoutTests.cs:188 (secondGhost.UserAtReferenceRoot=false).
- Регрессии player (вхождения secondGhost/SetViewsCount/PickSecondView/secondView): DuoPlayStartRegression.cs 16, DuoNoVideoRegression.cs 8 (сегмент попытки вдвоём без видео: центральный эталон, ракурсы), UiStartGateRegression.cs 8, MediaRegression.cs 8, UiPauseVoiceViewsRegression.cs 6 (голос числа ракурсов на паузе, S134), CatalogCameraRegression.cs 4, UiGameScreensRegression.cs 2.

## Итог

### Подтверждено
1. Второй вид: панель secondViewPanel в правом нижнем углу ghostPanel (MainWindow.Duo.cs:130-138, Startup/WindowViewParts.cs:38-45), внутри secondGhost и media2 друг на друге; ширина 45% ghostPanel, 16:9 (SecondViewController.cs:88-99). С видео — файл второй камеры: имя основного видео с заменой кода cXX (SecondViewController.cs:180-196); файла нет или запись без видео — призрак эталона GhostCanvas под YawRad(secondViewCamera), без человека (SecondViewController.cs:178,199-226; MainWindow.cs:106-113; Startup:108-124).
2. Призрак эталона: GhostCanvas + GhostSceneView (GhostCanvas.cs:24-49, GhostSceneView.cs:17-42,42). Угол основного — из кольца/главного ракурса (AngleRing.cs:77,103; ViewsFeature.cs:186,235); у второго вида — отдельное поле secondViewCamera (SecondViewController.cs:33,178).
3. Человек: рисует тот же GhostCanvas через SetUser (GhostCanvas.cs:160-171,336-339), угол CameraYawRad общий с эталоном на этом холсте; канал AttemptLiveRun.cs:129,142 -> GameChrome.Attempt.cs:183-186. secondGhost человека не получает.
4. «Ракурсы эталона»: экран паузы S146 (IAttemptView.cs:27-33, CameraRowsBuilder.cs:49-55), голос тем же путём (CardViewController.cs:109-119); хранение appearance.json через AppearanceStore.Save(viewCount, secondViewCamera) (CardViewController.cs:141-153). viewCount=2 включает панель и грузит источник, 1 выключает (SecondViewController.cs:235-259, MediaFeature.cs:98).
5. Кольцо: c01..c09, шаг 40°, c05=0 (CameraCodes.cs:20-38); с видео только камеры с файлом (AngleRing.cs:91-101); SwitchAngle меняет видео, призрак и сцену, но не второй вид (ViewsFeature.cs:162-248). «Второй ракурс» = secondViewCamera, независим от кольца.
6. Тесты: SecondViewControllerTests, AngleRingTests, GhostSceneViewTests, CardViewControllerTests, MediaFeatureTests.VideoLayout, CarrierOpsTests:82, DuoLayoutViewTests, ViewsFeatureTests.ViewsCount. Регрессии: DuoPlayStart 16, DuoNoVideo 8, UiStartGate 8, Media 8, UiPauseVoiceViews 6, CatalogCamera 4, UiGameScreens 2 вхождений.
7. Чего не хватает (факты): SetUser на secondGhost не вызывается нигде, человек во втором виде невозможен без нового кормления; содержимое вида попеременно «файл XOR призрак» (SecondViewController.cs:199-226), одновременный показ видео и призрака требует нового правила, хотя панель уже содержит оба слоя (WindowViewParts.cs:38-45); у GhostCanvas нет флага «показывать человека» — фигура игрока появляется только если SetUser получил кадр, отключается SetUser(null,null) (AttemptLiveRun.cs:129, UserBodyDisplay.cs:65, SensorSessionController.cs:233); истина о человеке: opts.NoSensor и session == null (AttemptLiveRun.cs:100), показ S106 (AttemptLiveRun.cs:129). Классы к трону: SecondViewController, MainWindow.Startup.cs (кормление), канал человека (AttemptLiveRun/GameChrome.Attempt), MainWindow.cs (флаги secondGhost ShowFloor/ShowLabels), MediaFeature (видимость), DuoLayoutView (парная раскладка).

### Неверно или неточно
- Файла Features/IViewsState.cs нет: интерфейс IViewsState объявлен внутри ViewsFeature.cs:25-33.
- «Второй ракурс» (вопрос брифа «второй угол кольца?») — нет: отдельная камера secondViewCamera, кольцо её не строит, SwitchAngle её не ведёт (ViewsFeature.cs:162-248 не трогает media2).
- S133 в брифе «призрак эталона под углом второй камеры без человека» — точно соответствует коду (SecondViewController.cs:16-17, MainWindow.cs:106-107).

### Пропущено
- Тело AttemptFeature.PauseViewsOpen и устройство AppearanceStore/AppearanceSettings: не читал (бюджет вызовов; путь переключения подтверждён со стороны CameraRowsBuilder и CardViewController).
- Точная инициализация attemptGhost (поле GameChrome) против window.ghost: присвоение не найдено; связность канала подтверждена через SetGhostFrame/SetGhostUser (GameChrome.Attempt.cs:174-186) и ghost в ghostPanel (MainWindow.Duo.cs:125, WindowViewParts.cs:30).
