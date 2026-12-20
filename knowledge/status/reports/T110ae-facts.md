# T110ae факты: удержания поз и жестов, настройки между запусками

Время начала: 14:09. Все пути от корня репозитория `C:\work\dancelab`.

## Ход работы

- 14:09 старт, создан отчёт; грепы по шаблонам `Sec`, `Hold`, `Wait`, `Timeout` и др.
- 14:10-14:12 таблица А (константы), AppearanceStore, экраны, меню, тесты.
- 14:16 отчёт собран частями.

## Факты

### А. Длительности-ожидания в коде

Классы: (а) удержание позы/жеста игроком; (б) техническое окно распознавания/фильтра; (в) показ/пауза интерфейса; (г) другое.

#### Класс (а) — игрок держит позу/наведение

| Величина | Значение | Единица | Файл, строка | Чего ждёт | Кто читает |
|---|---|---|---|---|---|
| `StopPoseParams.HoldSec` | 4.0 | с | `src/DanceLab.Core/Canonical/StopPoseTracker.cs:11` (`public double HoldSec = 4.0`) | поза остановки держится столько, прежде чем сработать | `StopPoseTracker.cs:114`; `MainWindow.cs:8490` (индикатор через `new StopPoseParams().HoldSec`), `:8537` (`StopPoseSearch.Find(track, new StopPoseParams(), speed)`), обучение `:823` (`tutorialStopTracker = new StopPoseTracker()` — умолчание), танец `:1152` (два трекера по умолчанию). Поле экземпляра, НЕ const |
| `SceneSetupRayHoldSec` | 3.0 | с | `tools/player_trial/MainWindow.cs:701` (`private const double`) | наведение на точку настройки сцены удержано столько (S125, T110ac) | `MainWindow.cs:686` и `:780` (`new SceneSetupShowAccept(SceneSetupRayHoldSec, SceneSetupHoldDriftDeg)`); комментарии 7618, 7896, 7912, 8047, 14122, 14679 |
| `StartGateHoldSec` | 4.0 | с | `MainWindow.cs:8671` (`private const double`) | начальная поза «Встаньте, как призрак» (S104, T110v) держится столько | `MainWindow.cs:8654` (`SetStartGateProgress(heldSec / StartGateHoldSec)`), `:8655`; комментарии 1164, 8612, 12447, 13107, 13183 |
| `RitualTracker.HoldSec` | 4.0 | с | `src/DanceLab.Core/Profiles/RitualTracker.cs:90` (`public const double`) | поза счёта ритуала («счёт на три») — да, трекер держит позу счёта это время (`:264, 292, 315, 339`) | внутри RitualTracker; `RitualLeader.cs:19` (`LeaderHoldSec = RitualTracker.HoldSec + 0.5`, const-выражение); `MainWindow.cs:361` |
| Обучение, шаг «Наведение» | 1.0 | с | `MainWindow.cs:5693` (`if (tutorialPointSec >= 1.0)`) | курсор показан непрерывно секунду (S80) | только здесь, литерал в теле |
| Обучение, шаг «Остановка танца» | 4.0 (умолчание `StopPoseParams`) | с | `MainWindow.cs:5700-5704`, трекер `:823` | поза остановки через HoldSec по умолчанию (T109zg) | `StopPoseTracker` |
| `PageHoldSec` (листание у края) | 2.0 | с | `src/DanceLab.Core/Gestures/GestureTracker.cs:248` (`public const double`) | рука у края окна держится столько — листание (T110y3a) | `EdgePager.cs:45` (принимает `holdSec` параметром); `MainWindow.cs:623` |

Заданы константами кода (класс а): `SceneSetupRayHoldSec`, `StartGateHoldSec`, `RitualTracker.HoldSec`, литерал 1.0 обучения. Уже берутся извне (параметр/поле): `StopPoseParams.HoldSec` (поле с умолчанием), `EdgePager.holdSec` (параметр конструктора).

#### Класс (б) — технические окна распознавания/фильтра

Все в `src/DanceLab.Core/Gestures/GestureTracker.cs`, `public const double`:

| Величина | Значение | Строка | Чего ждёт |
|---|---|---|---|
| `HoldOnSec` | 0.25 | 176 | взвод сигнала наведения |
| `HoldOffSec` | 0.40 | 179 | опущенная рука держит курсор (T110h3) |
| `StillHoldSec` | 0.30 | 206 | неподвижность руки до Pointing.Still (T110h3) |
| `StillMeanSec` | 1.5 | 209 | окно среднего для точки остановки |
| `PullExitHoldSec` | 0.15 | 238 | выход из тяги; он же `exitHoldSec` у `CursorCalm` (`RaySmoother.cs:312`) |
| `ShakeWindowSec` | 1.4 | 260 | окно покачивания в две стороны |
| `HeadQuietWindowSec` | 0.5 | 279 | окно покоя головы (T110m2) |
| `AngleGraceSec` | 0.5 | 282 | отсрочка пропажи углов |
| `NodYawGateSec` | 0.3 | 292 | гейт кивка (T110m2) |
| `BaselineSec` | 1.5 | 298 | накопление базовой линии |
| `CooldownSec` | 0.8 | 304 | пауза между жестами (T110m) |
| `GraceSec` | 0.5 | 307 | отсрочка сброса |

Прочие класса (б)/(г):

| Величина | Значение | Файл, строка | Что это |
|---|---|---|---|
| `RitualTracker.SettleSec` | 1.0 | RitualTracker.cs:86 | стойка перед счётом |
| `RitualTracker.GraceSec` | 0.5 | RitualTracker.cs:93 | отсрочка сброса ритуала |
| `RitualTracker.TimeoutSec` | 30.0 | RitualTracker.cs:98 | таймаут ожидания ритуала |
| `PoseReconstructor` `HoldSeconds` | 0.3 | src/DanceLab.Core/Reconstruction/Types.cs:111 | достройка пропавших суставов |
| `SceneSetupHoldDriftDeg` | 3.0 (градусы) | MainWindow.cs:705 | порог дрейфа точки, сброс удержания |
| `FramingPlan.HoldSec` | 0.5 | src/DanceLab.View/FramingPlan.cs:31 | автоматика камеры: зум ждёт после низкой позы |

#### Класс (в) — показ/пауза интерфейса

| Величина | Значение | Файл, строка | Чего ждёт |
|---|---|---|---|
| `GreetHoldSec` | 2.0 | MainWindow.cs:607 | приветствие узнанного игрока держится столько, затем вход сам (S60; :6331-6334) |
| `SceneSetupPauseSec` | 4.0 | MainWindow.cs:711 | пауза «Поправка внесена…» на часах настройки (:8030, :8169) |
| `SceneSetupDoneSec` | 4.0 | MainWindow.cs:715 | итог настройки простаивает столько, меню открывается само (:7996, :8019) |
| `PhraseShowSec` | 4.0 | tools/player_trial/VoiceController.cs:40 | последняя услышанная фраза видна столько (:81) |
| `GestureLeader.PointPeriodSec` | 4.0 | src/DanceLab.Core/Gestures/GestureLeader.cs:32 | период показа наставником наведения (обучение) |
| `GestureLeader.ShowPeriodSec` | 2.0 | GestureLeader.cs:35 | период показа/скрытия головы наставника (кивок, отмена) |
| `RitualLeader.LeaderHoldSec` | 4.5 (производное) | RitualLeader.cs:19 | наставник держит каждую позу ритуала (HoldSec + 0.5); производные `OutHoldEndSec` :28, `UpHoldEndSec` :34, `DurationSec` :41 — const-цепочка |
| `countdownTimer.Interval` | 1 с | MainWindow.cs:164 | отсчёт попытки по секундам |

#### Класс (г) — другое (сервисные, не про игрока)

| Величина | Значение | Файл, строка | Что это |
|---|---|---|---|
| `AdvisorClient.ReadyLimit/RequestLimit/WarmupLimit` | 90/45/30 с | tools/player_trial/AdvisorClient.cs:67-69 | сетевые таймауты советника; `HealthOkAsync(2/2/1 с)` :269, :358, :377 |
| `Task.Delay(TimeSpan.FromSeconds(3))` | 3 с | MainWindow.cs:3253, :3269 | разовые сервисные задержки |
| `WaitFor(..., TimeSpan.FromSeconds(15))` | 15 с | MainWindow.cs:3541 | ожидание готовности медиа |

Важно: нажатие цели задержкой в GestureController НЕ существует — отменено редакцией 2 (комментарий `tools/player_trial/GestureController.cs:32` «Прилипания к кнопкам и нажатия задержкой нет, кольца задержки нет»; спека specs/player/trial-gesture-menu.md:279 «Задержки и кольца нет»; нажатие только кивком, паузу между кивками 0,8 с держит `CooldownSec`). Кольца заполнения остались у: точек настройки сцены (SceneSetupShowAccept), начальной позы (`SetStartGateProgress`), позы остановки (GameChrome `_stopPoseHoldSeconds` :509, :569, :1013), листания (EdgePager), ритуала (RitualTracker progress).

### Б. Тесты и регрессии, закрепляющие числа

| Где | Что закрепляет |
|---|---|
| tests/DanceLab.Core.Tests/StopPoseTests.cs:23 `PoseFromZeroFiresExactlyOnceAfterHoldSec`; :342 `new StopPoseParams { HoldSec = holdSec }` | срабатывание позы через HoldSec |
| tests/DanceLab.Core.Tests/RitualTrackerTests.cs:23 («HoldSec в шагах 1/30 с»); :133 `HoldJustUnderHoldSec_NotCounted_AtHoldSec_Counted`; :229, :231, :376, :382 (счёт при 32/30 + HoldSec = 152/30 и 161/30) | счёт ритуала ровно на HoldSec |
| tests/DanceLab.Core.Tests/EdgePagerTests.cs:16 `private const double HoldSec = 2.0;`; :22 `FrameSec = 1/30` | листание удержанием у края 2 с |
| tests/DanceLab.View.Tests/SceneSetupShowAcceptTests.cs:31,56,92 `new SceneSetupShowAccept(4.0, 3.0)`; :29 `Feed_HoldAccumulatesOnlyWhileStill`; :54 `Feed_DriftOverThreeDegrees_RestartsHold`; :90 `Feed_AcceptsExactlyAfterFourSeconds` | приём точки ровно через 4 с удержания, дрейф 3 градуса сбрасывает. Внимание: тест шьёт 4.0, прод сейчас 3.0 (MainWindow.cs:701) |
| tests/DanceLab.Core.Tests/AppearanceStoreTests.cs | хранилище настроек вида (формат, умолчания, порча файла) |
| MainWindow.cs:7896, :14679 | шаги регрессий «180 тиков (6 с) на точку покрывают запасом» — тики против SceneSetupRayHoldSec |
| MainWindow.cs:12732-12758 | «поза остановки через HoldSec ставит паузу с откатом»; `StopPoseHoldSeconds == 3` (:12732) и `== 2` (:12737) — обратный отсчёт от 4 |
| MainWindow.cs:12980 | `Task.Delay(5500)` — «дольше HoldSec (4 с реального времени)» |
| MainWindow.cs:12447, :13107, :13183 | стартовые ворота: 4 с срабатывает, 3 с — ещё нет (числа в шагах-комментариях регрессий) |
| MainWindow.cs:14708, :14768 | тики против SceneSetupPauseSec/SceneSetupDoneSec |

### В. Настройки между запусками — AppearanceStore

Файл `src/DanceLab.Core/Profiles/AppearanceStore.cs` (189 строк).

| Пункт | Факт | Строка |
|---|---|---|
| Публичные члены | `AppearanceSettings`: `ViewCount int = 1`, `SecondCamera string = "c03"`, ктры; `AppearanceStore.FormatVersion const int = 1`; `DefaultPath static string`; `Load(string): AppearanceSettings`; `Save(string, AppearanceSettings)` | 12-56 |
| Путь по умолчанию | `<корень>/data/settings/appearance.json`; корень — ближайший предок каталога сборки с `DanceLab.sln`, иначе сам каталог сборки (`ComputeDefaultPath`) | 45, 54, 168-177 |
| Формат файла | JSON-объект: `formatVersion` (int, обязана == 1), `viewCount` (int), `secondCamera` (string) | 115-186 |
| Чтение | `Load`: нет файла или неудача чтения — умолчания; повреждённый JSON/другая formatVersion/неверные типы — `InvalidDataException` и умолчания | 64-69, 115-157 |
| Запись | `Save`: каталог создаётся, JSON во временный `path + ".tmp"` (UTF-8 без BOM), затем `File.Replace`, если целевого нет — `File.Move` | 79-93 |
| Версия | есть: `FormatVersion = 1`; несовпадение = файл даёт умолчания | 52, 123-127 |
| Чтение окном | MainWindow.cs:1218-1224: `appearancePath` (обычный запуск — `AppearanceStore.DefaultPath`; `--views`/`--camera2` перекрывают файл, Program.cs:457); `Load` при старте | 1218-1224 |
| Запись окном | MainWindow.cs:9570-9582 `SaveAppearance()` → `AppearanceStore.Save(appearancePath, new AppearanceSettings(viewCount, secondViewCamera))`; IOException/UnauthorizedAccess — сообщение в статус, работу не ломает | 9570-9582 |
| Что настраивается | число ракурсов эталона 1/2 и камера второго вида (S130, S132, T109zc) | — |
| Экран изменения вида | «Ракурс» (S146) и «Ракурсы эталона» (S130, T109zc2): кнопки полосы «Один ракурс»/«Два ракурса»/«Второй ›» (PreGameChrome.cs:62-67); «Второй ›»/«Основной ›» — пятая колонка ряда 2 (:955-960). НЕ стрелки и НЕ список — кнопки полосы | 62-67, 955-960 |
| События PreGameChrome | `ViewCameraSelected` :1133, `ViewsCountSelected` :1137, `SecondViewSelected` :1141 | 1133-1141 |
| Обработчики окна | `preGame.ViewsCountSelected += SetViewsCount` (MainWindow.cs:1720 → :9545 сохраняет сразу), `preGame.SecondViewSelected += PickSecondView` (:1721 → :9555); на паузе `game.PauseViewsCountSelected` :1820 | 1720-1721, 1820 |
| Состояние на экраны | `SetViewsState(viewCount, secondViewCamera)` :9528, `SetViewCamera` :9527 | 9526-9528 |

### Г. Образец экрана параметров (SceneParams)

| Пункт | Факт | Файл, строка |
|---|---|---|
| Экран | enum `PreGameScreen.SceneParams` :99; построение `RebuildSceneParams()` | PreGameChrome.cs:5087-5204 |
| Таблица | поле содержания: два блока по 7 строк (`BuildSceneParamsBlock`, данные `SceneParamRows()`), левый блок колонка 0, правый колонка 2 (:5144-5153); шрифт `FitSceneParamsFonts` :5154; сводный текст `sceneParamsText` для регрессий | 5136-5154 |
| Ряды кнопок | полоса `SetBand`: ступени «43», «50», «55», «65» + «Сохранить» (:5162-5187); выбор ступени только подсвечивает (`selectedDiagonal`), пишет её только «Сохранить» (:5170, :5178-5186) | 5162-5203 |
| Сцены нет | «Сцена не настроена» по центру, полоса из одной «Настроить сцену», целей три (:5107-5133) | 5107-5133 |
| Аксессоры регрессий | `SceneParamsText` :1318, `SceneParamsSaveButton` :1332, `SceneParamsTableVisual` :1366, `SceneParamsEmptyHint` :1731, `diagonalButtons`/`diagonalButtonTitles` :314-320 | 314-320, 1318-1366 |
| События | `SceneParamsRequested` :1265, `SceneParamsSaveRequested` :1269; окно: подписка :1759 (открытие), :1764 `SceneParamsSaveRequested += ApplySceneParamsSave` (диагональ пишет окно в хранилище сцены) | 1265-1269, 1759-1764 |
| Перестроение | вход на экран — `RebuildSceneParams` :4266-4267; открытым при изменении сцены — :1305-1307 | 1305-1307, 4266-4267 |
| Годность как образец | да: таблица + полоса кнопок-ступеней + «Сохранить» + событие наружу + текстовый аксессор. Кнопок «−»/«+» нигде в проекте нет; для одного параметра с шагами естественнее ряд полосы вида «−», «значение», «+» или кнопки-ступени как у диагонали | — |

### Д. Главное меню и место под «Настройки»

| Пункт | Факт | Файл, строка |
|---|---|---|
| Кнопки меню | `RebuildMenu()`: полоса из пяти `BandItem`: «Танцевать»→`Show(Styles)`, «Обучение»→`TutorialRequested`, «Настройка сцены»→`SceneSetupRequested`, «Параметры сцены»→`SceneParamsRequested`, «3D сцена»→`Scene3dRequested` | PreGameChrome.cs:5071-5079 |
| Лимит целей | спека S98: не больше двенадцати целей на экране: две в шапке и десять в поле (два ряда по пять); редакция 3: две в шапке, до шести в полосе снизу и до пяти в ряду карточек | specs/player/trial-gesture-targets.md:16 |
| Свободное место | полоса меню: 5 из 6 допустимых полосных целей (ред. 3) — один слот свободен под «Настройки» | PreGameChrome.cs:5074-5079 + спека :16 |
| Шапка | `backButton`, `breadcrumbs` (текст, не цель), шестерёнка отладки `Tag="no-gesture"` (жестом не открывается, S78) | PreGameChrome.cs:2237-2276 |
| Экран «Настройки» | нет: grep `Настройк` по tools/player_trial даёт только «Настройка сцены» (пункт меню :5077, крошки :5899, подписка MainWindow.cs:1765) и «Настройка закончена» :356. Кнопки/экрана «Настройки» не существует | — |

### Е. Как константа доходит до потребителя (что нужно, чтобы подавать извне)

| Величина | Сейчас | Мест чтения | Что нужно для внешней подачи |
|---|---|---|---|
| `SceneSetupRayHoldSec` 3.0 | `private const` MainWindow.cs:701 | 2 живых (:686, :780), прочее комментарии | const → поле/настройка; `SceneSetupShowAccept` уже принимает holdSec параметром конструктора — окно просто передаст значение |
| `StartGateHoldSec` 4.0 | `private const` MainWindow.cs:8671 | :8654, :8655 | const → поле с сеттером/настройка |
| `StopPoseParams.HoldSec` 4.0 | поле экземпляра с умолчанием (StopPoseTracker.cs:11), НЕ const | StopPoseTracker.cs:114; MainWindow.cs:8490, :8537; трекеры :823, :1152 созданы умолчанием | держать один общий `StopPoseParams` с настройкой и подать в конструкторы трекеров (:823, :1152); в :8490/:8537 вместо `new StopPoseParams()` использовать общий; `StopPoseSearch.Find` принимает params (тест :342) |
| `RitualTracker.HoldSec` 4.0 | `public const` RitualTracker.cs:90 | внутри (:264, :292, :315, :339); `RitualLeader.LeaderHoldSec = RitualTracker.HoldSec + 0.5` — const-выражение (RitualLeader.cs:19; производные :28, :34, :41); MainWindow.cs:361 | const → настраиваемое поле; рушится const-цепочка RitualLeader — производные станут вычисляемыми или тоже от параметра |
| Обучение «Наведение» 1.0 | литерал в теле MainWindow.cs:5693 | 1 | литерал → поле/настройка |
| Обучение «Остановка» | умолчание `StopPoseParams` (трекер MainWindow.cs:823) | :5700-5704 | тот же общий `StopPoseParams`, что для танца |
| `PageHoldSec` 2.0 | `public const` GestureTracker.cs:248, подаётся параметром в `EdgePager` (MainWindow.cs:623) | 1 | значение в вызов брать из настройки; сам EdgePager уже параметризован |
| `PhraseShowSec` 4.0 | `public const` VoiceController.cs:40 | :81 | const → поле/настройка |
| `GreetHoldSec` 2.0 | `private const` MainWindow.cs:607 | :6334 | const → поле/настройка |
| `SceneSetupPauseSec`/`SceneSetupDoneSec` 4.0 | `private const` MainWindow.cs:711/:715 | :8169; :7996 | const → поле/настройка |
| Окна класса (б) (`CooldownSec`, `HoldOffSec`, `StillHoldSec`…) | `public const` GestureTracker.cs | десятки внутри трекера | игрок их не чувствует; если выносить — параметры-умолчания в объект параметров трекера |

Готовый образец настройки между запусками: `AppearanceStore` (формат с `formatVersion`, Load/Save, умолчания при порче файла) — новый параметр «время удержания» можно хранить там же тем же приёмом.

### Чего найти не удалось

- Кнопка/экран «Настройки» — нет (искал по `Настройк` в tools/player_trial и specs; есть только «Настройка сцены»).
- Кнопки «−»/«+» на каком-либо экране — нет (искал в PreGameChrome/GameChrome; выбор значений везде кнопками полосы с готовыми подписями).
- Отдельная константа «пауза между проходами» настройки сцены — не нашёл; есть только `SceneSetupPauseSec` (пауза «Поправка внесена…»; искал `PauseSec|DelaySec|WaitSec` по src и tools).
- Удержание цели задержкой/кольцо в GestureController — не нашёл, потому что отменено редакцией 2 (см. раздел А).
