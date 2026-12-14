# X1: карта окна player_trial

Дата: 2026-12-14. Только чтение; файлы: MainWindow.cs (2883 строк), Program.cs, PlayerSession.cs, MediaQuirks.cs, SceneCanvas.cs, GhostCanvas.cs (сигнатуры), PlayerTrial.csproj. Все ссылки вида файл:строка.

## 1. Методы MainWindow.cs

### Конструкторы и вложенные типы
| Имя | Строки | Что делает |
|---|---|---|
| TourExitCode (стат. свойство) | 36 | Код возврата процесса тура (0 PASS / 1 FAIL), читает Program.Main. |
| StopwatchLike (влож. класс) | 320-343 | Резервные часы без видео; TotalSeconds 327, SetRate 329-335 (смена скорости без скачка), Restart 337-342. |
| MainWindow(Options, string seq) | 346-348 | Окно другой записи тура --tour-set: делегирует в главный конструктор с Options.WithSeq(seq). |
| MainWindow(Options) | 350-575 | Главный конструктор: размеры/фон окна, стили, построение всего UI кодом (418-550), подписки обработчиков, старт таймера (572), Loaded → ApplyStartup (574). |

Обработчики-лямбды внутри конструктора: trackerBox.SelectionChanged 378 → OnTrackerChanged; sensorButton.Click 379 → OnSensorButton; recordButton.Click 380 → ToggleRecord; modeBox.SelectionChanged 384 → OnModeChanged; playButton 390 → TogglePlay; restartButton 391 → RestartFromZero; attemptButton 392 → StartAttempt; finalRetryButton 393 → StartAttempt; finalCloseButton 394 → HideFinalOverlay; speedSlider.ValueChanged 395 → OnSpeedChanged; zoomSlider.ValueChanged 396 → OnZoomChanged; countdownTimer.Tick 397 → CountdownTick; media.MediaOpened 444-472 (восстановление позиции/паузы после смены ракурса); media.MediaFailed 473-477; media.MediaEnded 478-484 (пауза + ShowFinalOverlay); PreviewKeyDown 558-570 (Space → TogglePlay, R → RestartFromZero); timer.Tick 571 → OnTick; Closing 573 → StopNow; Loaded 574 → ApplyStartup.

### Стили (тёмная тема)
| Имя | Строки | Что делает |
|---|---|---|
| CreateDarkButtonStyle | 584-632 | Тёмный шаблон кнопки кодом (FrameworkElementFactory): hover-вуаль 0.12, pressed 0.24, disabled 0.4; регистрируется как умолчание окна (366). |
| CreateDarkComboBoxStyle | 644-724 | Полный тёмный шаблон ComboBox из XAML-строки (XamlReader.Parse); popup #FF1B1C22, hover-рамка #FF5FB3F8. |
| CreateDarkComboBoxItemStyle | 733-766 | Тёмный стиль пункта списка: hover #FF2F323C, выбран #FF42A5F5 с текстом #FF101114. |

### Старт и состояние
| Имя | Строки | Что делает |
|---|---|---|
| SetStatus | 772-776 | Текст в строку состояния + тот же текст в ToolTip. |
| ApplyStartup | 779-859 | Пуск: загрузка эталона/canonical.json (781-794), cams.json (798), поиск видео и старт ракурса --camera (801-830), старт сенсора если не --no-sensor (832-836), затем --regress media (846-849), --tour (852-856) или --shot (858). |

### Тик и кадр
| Имя | Строки | Что делает |
|---|---|---|
| OnTick | 861-891 | Главный тик 33 мс: сторож, пол, следящий кадр, призрак-эталон, UpdateLive, HUD каждый 6-й тик; в режиме Scene — только UpdateScene. |
| LoadCamRoot | 899-953 | Читает <seq>.cams.json в словарь камер → CamTrack для следящего кадра; без файла — fallback. |
| StepVideoFrame | 963-998 | Один шаг следящего кадра: зум/панорама видео через FrameFollower, перенос рамки танцора в систему панели сцены (ghost.SetFrame). |
| UpdateVideoFrame | 1001 | Обёртка тика: вызывает StepVideoFrame без использования результата. |
| UpdateLive | 1005-1061 | Живой пользователь: ближайший по |z|, калибровка, канонизация, скоринг раз на новый t, краска костей с гейтом покрытия, мгновенный процент позы. |
| ResetUserDisplay | 1065-1071 | Пользователя нет: убрать призрака и процент позы, сбросить разворот взгляда. |
| CoverageOk | 1074-1075 | Гейт покрытия: валидных костей >= MinCoverageBones. |
| PoseScore01 | 1079-1087 | Кривая мёртвой зоны/насыщения TrialParams на одном отклонении → 0..1 для HUD паузы. |

### Калибровка тела
| Имя | Строки | Что делает |
|---|---|---|
| ResetBodyCalibration | 1092-1116 | Сброс калибровки ноги, костей и пола (только при смене трекера). |
| CollectCalibration | 1119-1188 | Копит длины костей по кадрам; после 5 с (CalibrationSeconds) фиксирует медианы и длины призрака. |
| Median | 1191-1203 | Медиана объединения левой и правой конечности. |

### HUD и пол
| Имя | Строки | Что делает |
|---|---|---|
| UpdateHud | 1205-1252 | Текст HUD сцены: «без сенсора»/«не вижу»/бегущий итог/пауза с крупной строкой «поза: NN%» (PoseLineFontSize). |
| LegHudLine | 1259-1288 | Строка статуса калибровки ног («нога: калибрую N с» / «нога: X.XX м, готово») или null. |
| CollectFloorSample | 1291-1329 | За кадр минимум высот валидных лодыжек, окно до 300 значений. |
| RecalcFloor | 1333-1348 | Пол по лодыжкам: 2-й перцентиль окна, готово от 30 значений. |
| TrackFloorY | 1352-1358 | FloorY сырого кадра сенсора (поток трекера) под lock. |
| UpdateFloor | 1362-1380 | Итоговый пол: FloorY трекера приоритетен (сглаживание 0.3), иначе лодыжки. |
| FloorHudLine | 1382-1393 | Строка «пол: X.XX м (kinect/лодыжки)» или «пол: оцениваю». |

### Режим «Сцена сенсора»
| Имя | Строки | Что делает |
|---|---|---|
| UpdateScene | 1396-1441 | Скелеты всех людей в оба SceneCanvas, пол, статистика fps/людей/ближайший (каждый 6-й тик), видимость «сенсор не запущен». |
| RootHeight | 1444-1456 | Высота корня (SpineBase/Waist/root) над нулём сенсора, NaN если нет. |
| OnModeChanged | 1459-1473 | Переключение Probe/Scene: views ↔ sceneView, сессия и видео не трогаются. |

### Воспроизведение и финал
| Имя | Строки | Что делает |
|---|---|---|
| ClockSeconds | 1479-1493 | Мастер-часы: позиция видео; при смене ракурса держит последнее значение; без видео — fallbackClock. |
| TogglePlay | 1495-1522 | Space/кнопка: пауза/плей; на конце трека (MediaQuirks.IsAtEnd) — рестарт с нуля. |
| UpdatePlayButton | 1525 | Текст кнопки «▶ Плей»/«⏸ Пауза» по paused. |
| StartAttempt | 1529-1546 | Попытка: прячет финал, отсчёт 3/4/5 с (countdownBox), пауза видео, старт countdownTimer. |
| CountdownTick | 1548-1560 | Тик отсчёта: показывает число, по нулю прячет и RestartFromZero. |
| ShowFinalOverlay | 1570-1594 | Карточка конца трека: с оценкой «Трек пройден» (итог %, грубые, среднее покрытие, длительность), без — «Трек закончен / без оценки». |
| HideFinalOverlay | 1598 | finalCard.Visibility = Collapsed. |

### Кольцо камер
| Имя | Строки | Что делает |
|---|---|---|
| PopulateAngles | 1601-1648 | Кнопки c01..c09 на кольце по CameraRing.Layout — только камеры с существующим файлом; выставляет ghost.CameraYawRad. |
| StyleRingButton | 1651-1655 | Цвета кнопки: выбранная RingActive/RingActiveText, остальная RingIdle/Text. |
| YawRad | 1658-1662 | Азимут камеры: CameraYawSign * (n-5) * 40° в радианах (c05 = 0). |
| SwitchAngle | 1668-1712 | Смена ракурса: сохранить позицию/паузу (pendingRestore/pendingResume), новый файл, yaw сцены, перекраска кнопок. |

### Скорость, зум, рестарт
| Имя | Строки | Что делает |
|---|---|---|
| OnSpeedChanged | 1715-1736 | Скорость 0.2..2.0: SpeedRatio видео + коэффициент fallback-часов. |
| OnZoomChanged | 1742-1757 | Кадр 1.0..3.0: только подпись «xN.N × авто»; реальный зум применяется на тике. |
| RestartFromZero | 1759-1787 | R/конец отсчёта: сброс скорера/покрытия/взгляда, media.Stop→Position 0→Play или fallbackClock.Restart. |

### Пользователи, сенсор, запись, сторож
| Имя | Строки | Что делает |
|---|---|---|
| NearestUserId | 1789-1807 | Ближайший к сенсору пользователь (минимум |z| корня). |
| IndexOfTracker | 1810 | --tracker → индекс ComboBox (kinect=0, nuitrack-native=1, nuitrack-ai=2). |
| SelectedKey (свойство) | 1812 | Ключ трекера по SelectedIndex: kinect / nuitrack-native / nuitrack-ai. |
| OnTrackerChanged | 1814-1827 | Смена трекера: StopAsync → ResetBodyCalibration → StartAsync, сброс сторожа. |
| OnSensorButton | 1829-1850 | Старт/Стоп сенсора кнопкой; ручной цикл сбрасывает счётчик сторожа. |
| ToggleRecord | 1853-1873 | Запись сессии в data/captures/<время>_<трекер>_trial_<seq> (LiveRecorder.Start) / стоп. |
| StopRecorder | 1875-1888 | Остановка рекордера, число кадров, кнопка обратно в «Запись». |
| WatchTrialSession | 1899-1925 | Сторож T19: nuitrack-сессия мертва (SkeletonFps < 0.5 дольше 5 с, после грейса 20 с) → авто-рестарт, максимум 10 подряд. |
| RestartTrialSessionAsync | 1930-1969 | Авто-рестарт: пауза 1 с, Stop → Start; после лимита — стоп сенсора и приглашение включить вручную. |
| StartAsync | 1971-2023 | Создание PlayerSession.Create(key) в Task.Run, подписка TrackFloorY, статусы по текущему режиму. |
| StopAsync | 2025-2064 | Остановка сессии: StopRecorder, отписка TrackFloorY, Dispose, ghost.SetUser(null,null). |
| StopNow | 2066-2091 | Полный останов при закрытии окна: оба таймера, рекордер, сессия. |

### Файлы и пути
| Имя | Строки | Что делает |
|---|---|---|
| FindVideo | 2093-2117 | Поиск файла видео: data/aist/video/10M/<имя>, затем рекурсивно по data/aist/video. |
| RepoRoot | 2119-2128 | Корень репо: вверх от каталога бинина до каталога с DanceLab.sln. |
| ShotIfRequested | 2131-2143 | --shot: задержка --shot-after (по умолчанию 8 с), SavePng, Close. |

### Тур (--tour, S34/T35)
| Имя | Строки | Что делает |
|---|---|---|
| RunTourAsync | 2153-2355 | Обход камер/моментов/зумов: таймер окна остановлен (2204), перемотки, прогон сглаживания, листы sheet-z*-t*.png, tour.tsv, tour.log; TourExitCode и Close (локальные функции FlushLog 2170-2177, Say 2179-2186). |
| SeekTourMomentAsync | 2359-2366 | Перемотка на момент + 600 мс на проявление кадра. |
| TourZoomStepAsync | 2371-2423 | Шаг тура на (камера, момент, зум): слайдер=z, 90 тиков StepVideoFrame от t-3 с, HUD, снимки videoPanel/ghostPanel, строка отчёта. |
| BuildTourRow | 2432-2521 | Строка tour.tsv из 33 колонок (TourTsvColumns): рамки box*/cur*/ghost*, feetDy, sceneOpaquePx, curRootDx, ghostRootDx (локальная функция Num 2435). |
| MinSceneOpaquePx | 2526-2540 | Минимум колонки sceneOpaquePx по строкам (столбец ищется по имени). |
| SaveTourSheet | 2545-2621 | Лист «девять ракурсов»: сетка 3x3, кадры по 300 px, зазоры 8 px, фон #0A0B0E (локальная функция FrameH 2554). |
| CaptureElement | 2627-2649 | Снимок элемента в BitmapSource через VisualBrush (RenderTargetBitmap.Render потомка смещал кадр). |
| CountOpaquePixels | 2652-2671 | Число пикселей с альфа > 0. |
| ReadCanonicalSource | 2674-2688 | Поле source из canonical.json. |
| JoinNums | 2691-2700 | Числа через запятую «0.0#» для tour.log. |

### Снимок и регресс (--regress media)
| Имя | Строки | Что делает |
|---|---|---|
| SavePng | 2703-2720 | Рендер Content окна в PNG (--shot и --regress media). |
| RunMediaRegression | 2733-2836 | Сценарий T23: R, Space, скорость 2.0/1.0, рестарт, конец трека, Space на конце; asserts, лог trial-regress-media.log/png; Close (локальные Say 2738, Assert 2739-2746). |
| WaitFor | 2839-2853 | Ожидание условия с таймаутом, опрос раз в 100 мс. |
| SendKey | 2856-2860 | Клавиша по реальному пути обработки: RaiseEvent PreviewKeyDown. |
| Pos | 2863 | Позиция видео в секундах для лога. |
| Dur | 2866-2868 | Длительность NaturalDuration для лога; без TimeSpan — «нет». |
| RepoPath | 2871-2881 | Путь внутри репозитория с созданием каталога. |

## 2. Поля MainWindow.cs

| Поле | Тип | Строка | Назначение |
|---|---|---|---|
| TourExitCode | static int (свойство) | 36 | Код возврата тура процесса. |
| TourTsvColumns | static string[] | 39-47 | 33 колонки tour.tsv в порядке контракта. |
| Panel | static Brush | 49 | #1B1C22 — фон тулбаров. |
| Text | static Brush | 50 | #E6E6EA — основной текст. |
| RingIdle | static Brush | 51 | #2A2C34 — неактивная кнопка кольца и финальных кнопок. |
| RingActive | static Brush | 54 | #42A5F5 — выбранная кнопка камеры. |
| RingActiveText | static Brush | 57 | #101114 — тёмная подпись на синей кнопке. |
| opts | Options (readonly) | 59 | Параметры командной строки. |
| trackerBox | ComboBox | 60 | Выбор трекера, Width 150, Margin 10,8,8,8. |
| sensorButton | Button | 61 | «Старт сенсора», Width 110. |
| recordButton | Button | 62 | «Запись», Width 90. |
| modeLabel | TextBlock | 65 | «Режим:». |
| modeBox | ComboBox | 66 | «Проба»/«Сцена сенсора», Width 140. |
| sceneFront | SceneCanvas | 69 | Вид спереди (x, y). |
| sceneTop | SceneCanvas | 70 | Вид сверху (x, z). |
| sceneStats | TextBlock | 71-82 | Статистика сцены: Consolas 15, LineHeight 24, Padding 14,10,14,12, Margin 10,0,10,10, фон #1B1C22. |
| sceneNoSensor | TextBlock | 83-91 | «сенсор не запущен», FontSize 22, по центру. |
| playButton | Button | 94 | «⏸ Пауза»/«▶ Плей», Width 100, FontSize 20. |
| restartButton | Button | 95 | «⟳ Рестарт», Width 100, FontSize 20. |
| attemptButton | Button | 96 | «Попытка», Width 100, FontSize 20. |
| countdownLabel | TextBlock | 97 | «Отсчёт:». |
| countdownBox | ComboBox | 99 | 3/4/5 с, Width 70, Height 40, FontSize 18, по умолчанию 5 (389). |
| CameraYawStepDeg | const double | 103 | 40.0 — шаг ракурсов кольца. |
| CameraYawSign | const double | 111 | -1.0 — знак азимутов сцены (подобран по данным AIST++). |
| angleRing | Canvas | 112 | Кольцо камер, размер CameraRing.CanvasW/H, Margin 10,0,14,0. |
| ringButtons | List<Button> | 113 | Кнопки ракурсов на кольце. |
| currentCamera | string? | 114 | Текущий ракурс cXX. |
| speedLabel / speedSlider / speedValue | TextBlock / Slider / TextBlock | 115-117 | Скорость: слайдер Width 120, 0.2..2.0, шаг 0.1; подпись «x1.0». |
| zoomLabel / zoomSlider / zoomValue | TextBlock / Slider / TextBlock | 121-123 | Кадр: слайдер Width 120, 1.0..3.0, шаг 0.1; подпись «x1.0 × авто». |
| countdownText | TextBlock | 124-135 | Крупный отсчёт, FontSize 110 Bold, Padding 24, фон #B0101114, по центру, Collapsed. |
| countdownTimer | DispatcherTimer | 136 | Отсчёт попытки, интервал 1 с. |
| FinalCardBrush | static Brush | 145 | ARGB(0xF0, 1B,1C,22) — фон карточки финала. |
| finalCard | Border | 146-156 | Карточка конца трека: рамка RingIdle 1, радиус 10, Padding 36,26,36,26, Collapsed. |
| finalTitle | TextBlock | 157 | Заголовок финала, FontSize 26 SemiBold. |
| finalTotal | TextBlock | 158-165 | Итоговый процент, FontSize 72 Bold (40 в карточке «без оценки», 1577). |
| finalStats | TextBlock | 166-172 | Грубые/покрытие/длительность, FontSize 18. |
| finalRetryButton | Button | 173 | «Ещё раз», 130x32, фон RingIdle. |
| finalCloseButton | Button | 174 | «Закрыть», 130x32. |
| finalDurationSec | double | 175 | Длительность трека на момент MediaEnded. |
| coverageSum / coverageCount | double / int | 176-177 | Сумма и счёт покрытий для среднего на финале (T20). |
| recorder | LiveRecorder? | 179 | Текущая запись сессии. |
| status | TextBlock | 180 | Строка состояния, MaxWidth 640, обрезка многоточием. |
| videoZoom | ScaleTransform | 181 | Зум кадра видео (авто × слайдер). |
| videoPan | TranslateTransform | 182 | Панорама видео (следящий кадр). |
| media | MediaElement | 183 | Видео эталона: Stretch Uniform, Manual/Close, ScrubbingEnabled. |
| videoPanel | Grid | 186 | Панель видео: фон #0A0B0E, Margin 10,0,5,10, ClipToBounds=true. |
| ghost | GhostCanvas | 187 | Сцена двух призраков. |
| ghostPanel | Grid | 190 | Панель сцены: Margin 5,0,10,10 (её снимает тур). |
| views | Grid | 191 | Две колонки (видео/сцена) — видна в Probe. |
| sceneView | Grid | 192 | Панель «Сцена сенсора», исходно Collapsed. |
| PoseLineFontSize | const double | 195 | 21.0 — крупная строка «поза: NN%» (базовый HUD 15). |
| hud | TextBlock | 196-202 | HUD сцены: Consolas 15, IsHitTestVisible=false. |
| hudPlate | Border | 207-216 | Подложка HUD: фон #B00A0B0E, радиус 4, Padding 8,4,8,4, Margin 14,14,8,8, левый-верхний угол. |
| timer | DispatcherTimer | 217 | Главный тик, интервал 33 мс. |
| fallbackClock | StopwatchLike | 218 | Резервные часы без видео. |
| track | CanonicalTrack? | 220 | Эталонный трек. |
| follower | FrameFollower | 225 | Математика авто-кадра (DanceLab.View). |
| camTracks | Dictionary<string,CamTrack> | 228 | Данные cams.json (рамки cur* для тура). |
| trialParams | TrialParams | 231 | Пороги оценки (DeadZone 0.35, Saturation 1.0, MinCoverageBones 4). |
| scorer | TrialScorer? | 232 | Скорер трека. |
| lastScore | TrialScore? | 233 | Последняя оценка. |
| session | PlayerSession? | 234 | Сенсорная сессия. |
| userHeading | HeadingUnwrapper | 238 | Разворот направления взгляда живой позы (S39). |
| mode | AppMode | 240 | Текущий режим окна (Probe/Scene). |
| busy / wantRunning | bool | 241-242 | Идёт старт/стоп; сенсор должен быть запущен. |
| TrialDeadFps | const double | 246 | 0.5 — порог мёртвого скелетного потока. |
| TrialDeadSeconds | const double | 247 | 5.0 — сколько секунд поток мёртв до рестарта. |
| TrialStartupGraceSec | const double | 248 | 20.0 — грейс на загрузку нейросети nuitrack-ai. |
| TrialRestartLimit | const int | 249 | 10 — максимум авто-перезапусков подряд. |
| trialDeadSince / trialRestarts / trialRestarting / trialRestartLimitHit | DateTime? / int / bool / bool | 250-253 | Состояние сторожа T19. |
| paused / mediaOpened / videoOk / tick | bool, bool, bool, int | 254-257 | Состояние воспроизведения и счётчик тиков. |
| lastScoredT | double | 258 | Момент последнего скоринга (NaN — не было). |
| lastUserSeen | DateTime? | 259 | Когда пользователь был виден (для «не вижу»). |
| livePose01 / livePoseValid | double / bool | 260-261 | Мгновенный процент позы и его гейт для HUD паузы. |
| ghostLen | GhostLengths | 262 | Длины костей призраков. |
| CalibrationSeconds | const double | 265 | 5.0 — окно калибровки костей. |
| FloorSampleCap / FloorMinSamples / FloorRecalcTicks / KinectFloorAlpha | const int, int, int, double | 269-272 | 300 / 30 / 30 / 0.3 — параметры пола сцены. |
| AnkleNames | static string[][] | 273-277 | Алиасы лодыжек трекеров. |
| floorAnkleHeights | List<double> | 278 | Окно высот лодыжек. |
| ankleFloorYm / ankleReady | double / bool | 279-280 | Оценка пола по лодыжкам. |
| floorYm / floorSource | double / FloorSource | 281-282 | Итоговый пол сцены и его источник. |
| lastFloorSampleUs | long | 283 | Дедупликация сэмплов пола по DeviceTimeUs. |
| floorYSync | object | 284 | Lock для rawFloorY. |
| rawFloorY | double? | 285 | FloorY последнего сырого кадра сенсора. |
| calArmLU..calLegRL | List<double> x8 | 286-293 | Окна длин костей для калибровки. |
| calibStart / lastCalibUs / calibrated | DateTime? / long / bool | 294-296 | Состояние калибровки. |
| userBones / userLegM | IReadOnlyDictionary<string,LimbLengths>? / double | 297-298 | Откалиброванные длины костей и ноги. |
| currentVideoFile | string? | 301 | Текущий файл видео. |
| pendingRestore / pendingResume | TimeSpan? / bool | 302-303 | Позиция/пауза для восстановления после смены ракурса. |
| speedFactor | double | 304 | Текущая скорость. |
| countdownRemaining | int | 305 | Остаток отсчёта попытки. |
| switchingCamera | bool | 306 | Часы держатся на lastVideoSeconds при перезагрузке файла. |
| lastVideoSeconds | double | 307 | Последняя позиция видео. |
| AppMode (enum) | Probe, Scene | 310-314 | Режимы одного окна (S16). |

## 3. Дерево компоновки окна

Всё строится в конструкторе MainWindow(Options) (350-575); контролы созданы инициализаторами полей (59-218), дерево собрано строками 418-550. XAML в проекте нет (только две XAML-строки стилей ComboBox, 646-722 и 735-764).

```
Window (350-362): Width min(1320, WorkArea), Height min(780, WorkArea), CenterScreen, фон #101114
└─ DockPanel root (546-550)
   ├─ bars (StackPanel вертикальный, фон Panel, 440-442) — Dock.Top
   │  ├─ bar (DockPanel, фон Panel, LastChildFill=false, 418-425)
   │  │  ├─ status (TextBlock, докнут вправо, 419-420) — строка состояния, MaxWidth 640
   │  │  ├─ modeLabel + modeBox (421-422) — переключатель «Проба»/«Сцена сенсора»
   │  │  ├─ trackerBox (423) — Kinect SDK 2.0 / Nuitrack нативный / Nuitrack AI (374-376)
   │  │  ├─ sensorButton (424) — Старт/Стоп сенсора
   │  │  └─ recordButton (425) — Запись
   │  └─ controls (StackPanel горизонтальный, фон Panel, 427-439)
   │     ├─ playButton, restartButton, attemptButton (428-430)
   │     ├─ countdownLabel + countdownBox (431-432) — 3/4/5, по умолчанию 5 (386-389)
   │     ├─ angleRing (Canvas, 433) — кольцо камер: dancerDot Ellipse 12x12 Fill Text
   │     │   (409-411, CenterX-6/CenterY-14), dancerLabel «танцор» FontSize 10
   │     │   (412-414, CenterY+2); кнопки c01..c09 добавляет PopulateAngles (1601-1648),
   │     │   размер CameraRing.ButtonW/H, FontSize 11, Padding 0, позиции CameraRing.Layout(i)
   │     ├─ speedLabel + speedSlider + speedValue (434-436)
   │     └─ zoomLabel + zoomSlider + zoomValue (437-439)
   └─ main (Grid, 542-544) — оба ребёнка на всю площадь, режим переключается Visibility
      ├─ views (Grid, 191) — режим Probe: 2 колонки Star (517-518)
      │  ├─ videoPanel (Grid, 186, колонка 0) — фон #0A0B0E, Margin 10,0,5,10, ClipToBounds=true
      │  │  └─ media (MediaElement, 495): RenderTransformOrigin 0.5,0.5 (490),
      │  │      RenderTransform = TransformGroup{videoZoom, videoPan} (491-494)
      │  └─ ghostPanel (Grid, 190, колонка 1) — Margin 5,0,10,10
      │     ├─ ghost (GhostCanvas, 497)
      │     ├─ hudPlate (Border, 502; ребёнок hud, 501) — подложка HUD сцены
      │     ├─ countdownText (503) — отсчёт попытки поверх сцены
      │     └─ finalCard (515) — карточка финала: finalButtons (гориз. StackPanel, 506-508:
      │         finalRetryButton + finalCloseButton) внутри finalStack (509-514:
      │         finalTitle + finalTotal + finalStats + finalButtons)
      └─ sceneView (Grid, 192, исходно Collapsed) — режим Scene: 2 колонки Star (525-526),
          2 строки Star + Auto (527-528)
         ├─ sceneFront (колонка 0, строка 0, 529-530)
         ├─ sceneTop (колонка 1, строка 0, 531-532)
         ├─ sceneStats (колонки 0-1, строка 1, 533-534)
         └─ sceneNoSensor (колонки 0-1, строка 0, по центру, 535-536)
```

Показ/скрытие при смене режима — только два контейнера: OnModeChanged (1459-1473): в сцене views.Collapsed + sceneView.Visible, в пробе наоборот (1468-1469); статус (1470-1472); сессия сенсора и видео не трогаются. Стартовый режим: конструктор 552-555 — modeBox.SelectedIndex = 1 при --mode scene (SelectionChanged 384 → OnModeChanged); по умолчанию Probe. Внутри сцены sceneNoSensor показывается/прячется в UpdateScene (1439) по наличию сессии. Оверлеи сцены: countdownText Visible в StartAttempt (1535) / Collapsed в CountdownTick (1558); finalCard Visible в ShowFinalOverlay (1593), Collapsed в HideFinalOverlay (1598), а также при StartAttempt (1531) и RestartFromZero (1761).

Кисти и размеры: Panel #1B1C22, Text #E6E6EA, RingIdle #2A2C34, RingActive #42A5F5, RingActiveText #101114 (49-57); FinalCardBrush ARGB(0xF0,1B,1C,22) (145); фон окна #101114 (362); videoPanel #0A0B0E (186); countdownText ARGB(0xB0,10,11,14) (127); hudPlate ARGB(0xB0,0A,0B,0E) (209); рамка тёмной кнопки #3A3D47 (589); ComboBox-тема из XAML: бокс #FF2A2C34, текст #FFE6E6EA, рамка #FF3A3D47, hover/открытый список #FF5FB3F8, выпадающий список #FF1B1C22 радиус 4, пункт hover #FF2F323C, выбран #FF42A5F5 с текстом #FF101114 (650-653, 682-685, 702-703, 739-758). Конкретные размеры контролов — в таблице полей (раздел 2).

## 4. Таймеры

Главный: timer, DispatcherTimer, интервал 33 мс (217); Tick → OnTick подписан в 571, старт 572. Цепочка OnTick (861):
1. tick++ (863)
2. WatchTrialSession (864 → 1899) — сторож nuitrack-сессии
3. UpdateFloor (865 → 1362) — итоговый пол сцены
4. каждый 30-й тик (раз в секунду): RecalcFloor (866-869 → 1333) — пол по лодыжкам
5. если mode == Scene: UpdateScene (871-874 → 1396) и выход
6. если track == null: UpdateVideoFrame (877-881 → 1001 → 963) и выход
7. иначе: t = ClockSeconds (883 → 1479); UpdateVideoFrame(t) (884); ghost.SetReference(track.Sample(t)) (885); UpdateLive(t) (886 → 1005); каждый 6-й тик (~5 Гц): UpdateHud(t) (887-890 → 1205)

countdownTimer: интервал 1 с (136); Tick → CountdownTick (397); стартует StartAttempt (1544-1545); CountdownTick (1548-1560): декремент, по нулю — стоп, скрыть countdownText, RestartFromZero.

В туре главный таймер остановлен (2204): кадр, призрак и HUD обновляются только командами тура (TourZoomStepAsync 2371-2423 сам вызывает StepVideoFrame и UpdateHud).

## 5. Режимы Probe / Scene

- Хранится в поле mode (AppMode, 240; enum 310-314). UI-источник — modeBox (66), элементы «Проба»/«Сцена сенсора» (381-382).
- Переключение: OnModeChanged (1459-1473): scene = modeBox.SelectedIndex == 1; views.Visibility = Collapsed (в сцене) / Visible (в пробе), sceneView.Visibility наоборот (1468-1469); статус (1470-1472). Сессия сенсора и видео не трогаются — переключение мгновенное.
- Тик ветвится по mode: OnTick 871-874 (Scene) против 877-890 (Probe).
- Стартовый режим: --mode scene → modeBox.SelectedIndex = 1 в конструкторе (552-555); по умолчанию Probe.
- Статусы сенсора тоже зависят от режима: StartAsync 2015-2017, ApplyStartup 839-841.

## 6. Опции командной строки (Program.cs) и путь до окна

Program.Main (12-27): Options.Parse(Environment.GetCommandLineArgs()) (14) → new Application (15); при opts.TourSet — RunTourSet (18-21; метод 36-101: по окну MainWindow(opts, seq) на запись, следующее окно открывается в Closed предыдущего, app.Run без окна, ShutdownMode.OnExplicitShutdown 97, журнал data/preview/tour/tour-set.log); иначе MainWindow(opts) (24), код возврата — TourExitCode либо код app.Run (26). RepoRoot (104-113).

Options (117-287), парсинг Parse (174-262), все значения строковые/числовые без валидации сверх перечисленного:
| Опция | Свойство | По умолчанию | Строки |
|---|---|---|---|
| --seq <имя> | Seq | gLO_sBM_cAll_d14_mLO5_ch02 | 183 (DefaultSeq 119) |
| --tracker kinect\|nuitrack\|nuitrack-native\|nuitrack-ai | Tracker | kinect | 184-188 (nuitrack = nuitrack-ai) |
| --mode probe\|scene | Mode | probe | 190-194 |
| --camera cXX или число 1..9 | Camera | null = ракурс видео эталона (c05) | 197-202 |
| --no-sensor (флаг) | NoSensor | false | 204 |
| --zoom 1.0..3.0 | Zoom | null = слайдер 1.0 | 207-210 |
| --shot <файл.png> | ShotPath | null | 212 |
| --shot-after <сек> | ShotAfterSec | 8 | 213-216 |
| --regress media | Regress | null (только «media») | 219-223 |
| --tour <каталог> | Tour | null; при --tour сенсор не стартует (236-239) | 227 |
| --tour-set <файл> | TourSet | null; без --tour задаёт Tour = data/preview/tour (231-234) | 230 |
| --tour-times <с,с,...> | TourTimes | null; только положительные конечные | 242-247 (ParseDoubleList 268-286) |
| --tour-zooms <мн,мн,...> | TourZooms | null; кламп в 1..3 | 250-259 |

Как доходят до окна: конструктор MainWindow(Options) читает opts напрямую: заголовок и IndexOfTracker(opts.Tracker) (353, 377), zoomSlider.Value = opts.Zoom (400-403), стартовый режим --mode scene (552-555); ApplyStartup: canonical.json по opts.Seq (781), cams.json (798), стартовый ракурс opts.Camera (802-815), сенсор пропускается при opts.NoSensor (832), opts.Regress == "media" → RunMediaRegression (846-849), opts.Tour → RunTourAsync (852-856), opts.ShotPath → ShotIfRequested (858; метод 2131-2143 с opts.ShotAfterSec). Моменты/зумы тура: RunTourAsync 2220-2221 (TourTimes, TourZooms; иначе 5 равномерных точек и зумы 1/2/3). Для --tour-set: второй конструктор MainWindow(opts, seq) (346-348) через Options.WithSeq (157-172).

## 7. PlayerSession.cs, MediaQuirks.cs — публичные члены

PlayerSession (PlayerSession.cs, класс 17-135) — урезанная копия sensor_view/LiveSession без глубины и записи:
| Член | Строки | Назначение |
|---|---|---|
| Create(string key) static | 64-75 | Создать сессию: nuitrack-ai ставит Skeletonization CNN_HPE, nuitrack-native — конфиг Nuitrack; иначе KinectPoseSource. |
| Start() | 77-81 | pose.Start() + рестарт часов Elapsed. |
| Latest (свойство) | 84-93 | Последний кадр (достроенный реконструктором), null пока кадров нет. |
| TryGetUser(id, out pose, out lengths) | 96-102 | Достроенная поза и снимок длин костей человека из последнего кадра. |
| SkeletonFps (свойство) | 51-60 | FPS скелетного потока (StreamStats окно 90, поле 62). |
| Elapsed (свойство) | 49 | Время с запуска сессии (Stopwatch) — грейс сторожа. |
| Version / LastError (свойства) | 45-47 | Версия трекера / последняя ошибка. |
| Source (свойство) | 41 | Живой IPoseSource — для LiveRecorder и подписки TrackFloorY. |
| Key / TrackerId (свойства) | 38-43 | Ключ трекера и id топологии. |
| Dispose() | 104-115 | Отписка FrameReceived, Stop, Dispose источника. |
| OnSkeleton (private) | 117-134 | Достройка кадра реконструктором, кэш latest, счёт fps. |

MediaQuirks (MediaQuirks.cs, 14-23): EndThresholdMs = 200 (17); static IsAtEnd(TimeSpan position, Duration duration) (20-21) — позиция в последних 200 мс трека считается «концом» (ветка Space-на-конце → рестарт с нуля; используется в TogglePlay 1506 и регрессе 2807).

SceneCanvas (SceneCanvas.cs, 20-302) — публичное: ctor SceneCanvas(bool topView, string title) (89-94, ClipToBounds=true); свойство TrackerId (87 — знак экранного x по Topology.ScreenXSign); SetFloor(double floorMeters, bool ready) (97-102); SetUsers(list) (104-108); protected OnRender (110-133) — скелеты всех людей, сетка 1 м, пол зелёным #4CAF50, измеренные кости цветом человека (палитра 4 цветов, 30-36), достроенные — золотым, фон #141519.

## 8. PlayerTrial.csproj

- SDK-стиль: OutputType WinExe, TargetFramework net48, UseWPF true, RootNamespace PlayerTrial, AssemblyName player_trial (2-8).
- ProjectReference (9-15): src/DanceLab.Capture, src/DanceLab.Capture.Kinect, src/DanceLab.Capture.Nuitrack, src/DanceLab.Core, src/DanceLab.View. Внешних PackageReference нет.

## GhostCanvas.cs — публичные сигнатуры (по брифу — только сигнатуры)

- struct GhostLengths (11): поля UpperArm, LowerArm, Thigh, Shin, HalfShoulder, HalfHip, TorsoLen, NeckToHead, HeadR (24-32); свойства LegLength (34), HeightM (37); static FromLeg(double legM) (40).
- struct GhostVec (59): X, Y, Z (68-72), Length (74); операторы +, - (бинарный и унарный), * слева/справа (76-84); static Dot (86), Cross (88); Normalized (91), Orthogonalized(axis) (98).
- class GhostCanvas (116): свойство CameraYawRad (233); ctor GhostCanvas() (263); SetLengths(GhostLengths) (269); SetReference(CanonicalFrame) (274); SetUser(CanonicalFrame? frame, double[]? deviationRad) (280); SetFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx, double feetYPx, double rootXpx, double panelW, double panelH, double sliderZoom) — 10 параметров, декларация 297-298); SetGroundShift(double legUnits) (398); ResetFrame() (405); ReferenceBounds() → Rect (416); ReferenceRootX() → double (544); ReferenceRootY() → double (554); static ComputeGroundShift(CanonicalTrack) → double (566). Вложенные: GhostSkin (141), GhostJoints (743).
