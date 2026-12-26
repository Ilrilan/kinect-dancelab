# Факты T111f12, часть 2: значение масштаба кадра (Zoom)

Дата: 2026-12-26. Разведка, только чтение. Адреса: файл:строка.


## 1. Хранение значения: два ползка, источник истины один

Именованный ползок отладочной панели хранит значение; игровой ползок зеркалит его.

| Имя | Файл:строка | Запись/чтение | Кто пользуется |
| --- | --- | --- | --- |
| DebugPanelView._zoomSlider (создание, 1..3, шаг 0.1, старт 1.0) | tools/player/DebugPanelView.cs:36,68 | хранение | единственный источник значения |
| DebugPanelView._zoomSlider.Value = --zoom (стартовое) | tools/player/DebugPanelView.cs:133-139 | запись | ApplyStartValues, до подписки окна (WindowChromeSetup.cs:54-56) |
| DebugPanelView.ZoomSlider (экспозиция) | tools/player/DebugPanelView.cs:198 | чтение | окно, тесты, Regression, Shots |
| DebugPanelView.ZoomValue => _zoomValue (подпись «xN.N × авто») | tools/player/DebugPanelView.cs:199 | запись (ViewsFeature.cs:262) | чтение через MainWindow.Views.cs:69 |
| ZoomControl._zoomSlider (создание, 1..3, шаг 0.1) | tools/player/ZoomControl.cs:20,44-54 | хранение-зеркало | игровой ползок |
| ZoomControl.SetZoom(zoom) пишет ползок и подпись «xN.N» без события | tools/player/ZoomControl.cs:75-88 | запись | GameChrome.SetZoom |
| ZoomControl._zoomUpdateGuard (защита от эха) | tools/player/ZoomControl.cs:24,77-84,92-95 | чтение | подавляет ZoomSelected при SetZoom |
| ZoomControl.OnZoomValueChanged поднимает ZoomSelected с округлением | tools/player/ZoomControl.cs:90-98 | чтение | единственный путь значения с игрового ползка наружу |
| ZoomControl.ZoomSelected (событие) | tools/player/ZoomControl.cs:27 | событие | GameChrome.cs:178 |
| GameChrome.ZoomSelected (ре-событие) | tools/player/GameChrome.cs:163,178 | событие | WindowViewParts.cs:113 |
| GameChrome.SetZoom => zoomControl.SetZoom | tools/player/GameChrome.cs:245-246 | запись | ViewsFeature.cs:263, HudTexts.cs:69, MainWindow.ModeView.cs:96 |
| GameChrome.Attempt.ZoomValue => attemptZoomSlider.Value | tools/player/GameChrome.Attempt.cs:195 | чтение | HudTexts.cs:69, VideoFrameStep.cs:50 |
| attemptZoomSlider = аргумент zoomSlider | tools/player/GameChrome.Attempt.cs:54,72 | привязка | MainWindow.Play.cs:77 передаёт debugPanel.ZoomSlider |
| attemptVideoZoom (ScaleTransform) | tools/player/GameChrome.Attempt.cs:55,74 | запись (SetVideoZoom:158-162) | поле window.videoZoom (MainWindow.cs:71) |
| window.videoZoom / window.videoPan | tools/player/MainWindow.cs:71-72 | хранение трансформа | WindowViewParts.cs:25-26 |
| mainWindow.opts.Zoom (--zoom 1..3) | tools/player/MainWindow.ModeView.cs через WindowChromeSetup.cs:41; specs/player/player.md:176 | вход | Options.Parse: tests/DanceLab.View.Tests/OptionsParserTests.cs:85-88 |

## 2. Цепочка от смены кадра до действия

Игровой ползок (рука): ZoomControl.OnZoomValueChanged (ZoomControl.cs:90-98) -> ZoomSelected -> GameChrome.cs:178 -> подписка WindowViewParts.cs:113 `window.game.ZoomSelected += (s, v) => window.debugPanel.ZoomSlider.Value = v;`: обработчик пишет значение в отладочный ползок, сам видео не трогает.

Отладочный ползок (рука или запись из игры): ValueChanged -> WindowChromeSetup.cs:51 `window.debugPanel.ZoomSlider.ValueChanged += (s, e) => window.OnZoomChanged();` -> MainWindow.Views.cs:54 -> ViewsFeature.OnZoomChanged (ViewsFeature.cs:249-265): читает zoomSlider.Value (host.ZoomSlider = debugPanel.ZoomSlider, MainWindow.Views.cs:69-70 и Features/IViewsHost.cs:27-28), клампит 1..3, пишет подпись debugPanel «xN.N × авто» (ViewsFeature.cs:262) и зовёт game.SetZoom(v) (ViewsFeature.cs:263): игровой ползок синхронизируется, эхо гасит _zoomUpdateGuard.

Реальное применение отложено до тика (ViewsFeature.cs:246-248, 264: «видео-зум здесь не ставится»):
- VideoFrameStep.Step (tools/player/Features/VideoFrameStep.cs:48-81): на каждом тике читает game.ZoomValue (строка 50, кламп 1..3), кормит FrameFollower.Update (63), затем game.SetVideoZoom(frame.Zoom) (64) и game.SetGhostFrame(..., sliderZoom) (57, 78).
- SetVideoZoom пишет attemptVideoZoom.ScaleX/ScaleY (GameChrome.Attempt.cs:158-162): это window.videoZoom, трансформ только window.media (WindowViewParts.cs:23-27). media2 и speedMedia зума не имеют (grep media2 по zoom/transform/frame: пусто; speedMedia добавлен в панель без трансформа, WindowViewParts.cs:30-32).
- SetGhostFrame -> attemptGhost.SetFrame (GameChrome.Attempt.cs:171-179): кадр сцены призрака, sliderZoom входит в сглаживание камеры сцены (specs/player/player.md:309,317,321).
- Призрак (ghost), панорама: videoPan ведётся на тике (MainWindow.cs:72, WindowViewParts.cs:26), GameChrome.SetVideoPan (GameChrome.Attempt.cs:164-169).
- HUD-тик: HudTexts.ShowChrome (tools/player/Attempt/HudTexts.cs:59-70) читает game.ZoomValue и зовёт game.SetZoom (строка 69): каждый 6-й тик в игре (specs/player/player.md:436).
- Смена оформления: RefreshModeForms (MainWindow.ModeView.cs:92-101): game.SetZoom из debugPanel.ZoomSlider.Value (96), follower?.Reset с тем же значением (98), ghost.ResetFrame() (99).
- Сцена (камера 3D) и призрак получают кадр через SetGhostFrame; отдельной записи в сцену ракурсов (ring, SwitchAngle, ViewsFeature.cs:156-242) зум не касается.

## 3. Ползок отладочной панели

- Строится в DebugPanelView (поле 36, создание 68, монтаж в controls 176-178: _zoomLabel, _zoomSlider, _zoomValue).
- Обработчик один: WindowChromeSetup.cs:51 -> window.OnZoomChanged(). Плюс первичный вызов WindowChromeSetup.cs:56 (стартовые --zoom и умолчание 1.0).
- Дублирование с игровым ползком: да, двусторонняя синхронизация. Игра -> отладка: WindowViewParts.cs:113. Отладка -> игра: ViewsFeature.cs:263 (game.SetZoom). Значение хранят оба Slider, читает его код только из отладочного (ZoomValue => attemptZoomSlider.Value, attemptZoomSlider = debugPanel.ZoomSlider, GameChrome.Attempt.cs:195 и MainWindow.Play.cs:77); игровой ползок только показывает и передаёт ручной ввод. Подписи тоже две: «xN.N × авто» у отладки (ViewsFeature.cs:262) и «xN.N» у игры (ZoomControl.cs:87).

## 4. Поверхности (швы)

| Шов | Член | Файл:строка |
| --- | --- | --- |
| IAttemptView | SetZoom(double) | tools/player/Attempt/IAttemptView.cs:64 |
| IAttemptView | SetVideoZoom(double) | tools/player/Attempt/IAttemptView.cs:129 |
| IAttemptView | SetGhostFrame(..., double sliderZoom) | tools/player/Attempt/IAttemptView.cs:136-138 |
| IAttemptView | double ZoomValue { get; } | tools/player/Attempt/IAttemptView.cs:147 |
| IViewsHost | TextBlock ZoomValue | tools/player/Features/IViewsHost.cs:27 |
| IViewsHost | Slider ZoomSlider | tools/player/Features/IViewsHost.cs:28 |
| IViewsView | SetZoom(double) | tools/player/Features/IViewsView.cs:15 |
| MainWindow | internal OnZoomChanged() => viewsFeature.OnZoomChanged() | tools/player/MainWindow.Views.cs:54 |
| IMediaView | членов про кадр нет (grep zoom/кадр по tools/player/Features/MediaView.cs пусто) | Features/MediaView.cs |
| IGameChecks | членов про кадр нет (grep zoom/кадр по tools/player/Regression/GameChecks.cs пусто) | Regression/GameChecks.cs |
| ChromeWiring | ZoomControl => zoomControl (доступ подвида) | tools/player/ChromeWiring.cs:104,154 |
| BottomBand | конструктор принимает ZoomControl, ставит в правый ряд | tools/player/BottomBand.cs:29,51,132 |
| play-states.md | Кадр/zoom не упоминаются (grep пусто) | specs/player/play-states.md |

## 5. Регрессия и снимки

| Файл:строка | Что делает |
| --- | --- |
| tools/player/Regression/UiStartRegression.cs:51 | запись window.debugPanel.ZoomSlider.Value = 2.0 («Кадр» x2 слайдером) |
| tools/player/Regression/UiStartRegression.cs:54-56 | чтение для лога и assert «Кадр 2.0 задан слайдером» |
| tools/player/Regression/UiRegression.cs:226 | чтение assert «Кадр 2.0 сохранён в отладке» после F4 |
| tools/player/Regression/UiGameScreensRegression.cs:226 | чтение assert «Кадр 2.0 сохранён в игре» (сценарий --regress ui, specs/player/player.md:439) |
| tools/player/Regression/CaptureMath.cs:9 | «Кадр» здесь про кадр протокола курсора, не про зум |
| tools/player/Shots/TourSteps.cs:110-119 | запись window.debugPanel.ZoomSlider.Value = z (тур, шаг TourZoomStepAsync); чтение кортежа (Zoom, PanX, PanY, Box) |
| tools/player/Shots/TourRunner.cs:84-107,161-225 | список zooms из opts.TourZooms (--tour-zooms, умолчание 1,2,3) |
| tools/player/Shots/TourTsvRow.cs:26,66-74,105 | чтение step.Zoom: отображение рамки в пиксели окна, колонка zoom в tour.tsv |
| tools/player/Shots/TourSheetWriter.cs:64 | запись подписи листа «Кадр xN.N» |
| tools/player/Shots/TourReport.cs:14 | заголовок tsv с колонкой zoom |
| specs/player/player.md:239,244,391,393 | --tour-zooms, колонки tour.tsv и scan.tsv с zoom |

## 6. Тесты без окна (tests/DanceLab.View.Tests)

| Файл:строка | Факт |
| --- | --- |
| ZoomControlTests.cs:33-40 | Build: ползунок 1..3, шаг 0.1, подпись «x1.0» |
| ZoomControlTests.cs:46-56 | SetZoom пишет подпись и ползунок, ZoomSelected не поднимается (guard) |
| ZoomControlTests.cs:60-66 | ручная смена поднимает ZoomSelected с округлением до 0.1 |
| ViewsFeatureTests.Helpers.cs:55-57,97-98 | стаб IViewsView.SetZoom пишет Calls; стаб хоста отдаёт ZoomValue/ZoomSlider |
| ViewsFeatureTests.Labels.cs:9 | тесты OnZoomChanged без окна |
| HudTextsTests.cs:129-142 | ShowChrome: SetZoom округляет ZoomValue 1.25/1.26/1.8 до 1.2/1.3/1.8 |
| DebugPanelViewTests.cs:63-65,72-80,134-136 | старт 1.0 и «x1.0 × авто», --zoom 2.0 применён, порядок детей «Кадр» |
| MainWindowModeViewTests.cs:158-163 | RefreshModeForms округляет зум (слайдер 1.234) |
| VideoFrameStepTests.cs:29-101 | без видео Zoom равен слайдеру; кламп ZoomValue 5.0 -> 3.0 и 0.5 -> 1.0 |
| FrameFollowerTests.Zoom.cs:11-40,90-137 | слайдер множитель к плану, потолок MaxTotalZoom, рамки и панорама |
| FrameFollowerTests.Follower.cs:24-31,103-112 | запасной вид AutoZoomFallback * sliderZoom, MaxPanX/Y от зума |
| SceneFollowerTests.cs:40-45,184,226-275 | sliderZoom в SceneFollower.Update: gain min(0.5, 0.2 * sliderZoom) |
| OptionsParserTests.cs:85-88,140-146 | --zoom диапазон (2.5 ок, 5 null), --tour-zooms кламп 1..3 |
| StubAttemptView.cs:20-21,52-55,82,90 | стаб: LastZoom, ZoomValue, SetVideoZoom |
| AngleRingTests.cs:128-129 | стаб хоста: ZoomValue, ZoomSlider |

## 7. Размер файлов (строк кода без комментариев, предел 200)

ZoomControl.cs 69; Features/ViewsFeature.cs 179; DebugPanelView.cs 156; GameChrome.cs 189; GameChrome.Attempt.cs 148; Startup/WindowViewParts.cs 75; Startup/WindowChromeSetup.cs 65; MainWindow.Views.cs 83; MainWindow.ModeView.cs 73; Attempt/HudTexts.cs 75; Features/VideoFrameStep.cs 56; Attempt/IAttemptView.cs 56; Features/IViewsView.cs 8; Features/IViewsHost.cs 46; MainWindow.Play.cs 153; BottomBand.cs 128; ChromeWiring.cs 96. Все в пределах 200.

## Подтверждено

- Значение «Кадра» хранится в двух Slider: отладочный DebugPanelView._zoomSlider (источник, его читают ZoomValue и тик) и игровой ZoomControl._zoomSlider (зеркало и вход ручного ввода), адреса в таблицах 1 и 3.
- Полный путь значения: ручная смена любого из двух ползков -> WindowChromeSetup.cs:51 или WindowViewParts.cs:113 -> MainWindow.Views.cs:54 -> ViewsFeature.OnZoomChanged (чтение, подпись, game.SetZoom) -> применение отложено до тика: VideoFrameStep.Step (FrameFollower, SetVideoZoom на window.media, SetGhostFrame в призрак и сцену) и HudTexts.ShowChrome (HUD, каждый 6-й тик в игре).
- Ползок отладочной панели строится в DebugPanelView.cs:36,68,176-178, обработчик один (WindowChromeSetup.cs:51), значение дублируется с игровым ползком в обе стороны (ViewsFeature.cs:263 туда, WindowViewParts.cs:113 обратно), эхо гасит ZoomControl._zoomUpdateGuard.
- Швы: IAttemptView несёт SetZoom/SetVideoZoom/SetGhostFrame/ZoomValue (IAttemptView.cs:64,129,136-138,147); IViewsHost/IViewsView несут ZoomSlider/ZoomValue/SetZoom; IMediaView и IGameChecks членов про кадр не имеют; play-states.md кадр не упоминает.
- Регрессия ui пишет «Кадр» x2 отладочным ползком (UiStartRegression.cs:51) и читает после переключений (UiRegression.cs:226, UiGameScreensRegression.cs:226); тур пишет ползок на каждый множитель (TourSteps.cs:114) и выгружает zoom в tour.tsv (TourTsvRow.cs:105).
- Все перечисленные файлы кода в пределах 200 строк кода.

## Неверно или неточно

- Ожидание брифа «обработчик ZoomSelected раздаёт значение частям (media, media2, панорама, сцена, призрак)»: обработчик WindowViewParts.cs:113 только переписывает значение в отладочный ползок; раздачу делает тик (VideoFrameStep.cs:48-81), и media2 со speedMedia зум не получают вовсе (трансформ только у window.media, WindowViewParts.cs:23-27).
- «Значение связано с ползком и событием ZoomSelected игрового экрана» уточнение: читаемый источник сегодня только отладочный ползок (GameChrome.Attempt.cs:195 читает attemptZoomSlider = debugPanel.ZoomSlider, привязка MainWindow.Play.cs:77); игровой ползок своё значение наружу не отдаёт, кроме обратной записи в отладочный.

## Пропущено

- GhostCanvas.SetFrame внутри (призрак) построчно не читал: путь SetGhostFrame -> attemptGhost.SetFrame подтверждён по GameChrome.Attempt.cs:171-179 и specs/player/player.md:309-321, внутреннее использование sliderZoom в GhostCanvas не открывал (бюджет).
- Конкретный вызов HudTexts.ShowChrome в коде тика по строкам не зафиксирован (частота каждый 6-й тик из specs/player/player.md:436).
- Упоминания «кадр» в другом смысле (кадр сенсора/видео, например CaptureMath.cs:9, TutorialUserFrameSource.cs) в карту зума не включены как не относящиеся.
