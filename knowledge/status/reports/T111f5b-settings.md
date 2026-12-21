# T111f5b-Settings. Вынос фичи: настройки игры

## Ход работы

- 06:18 Задача начата. Прочитаны: спека `specs/player/trial-architecture.md` (раздел «Фичи»,
  «Шаблон выноса фичи», принципы 1, 2, 4, 5, 7, 11), образцы `TutorialFeature.cs`,
  `ProfilesFeature.cs`, `MediaFeature.cs`, файлы пересылок `MainWindow.Profiles.cs`,
  `MainWindow.Media.cs`, файл области `MainWindow.Settings.cs`, вид `PreGameChrome.Settings.cs`.
- 06:25 Сверка вызовов методов области фактическим поиском (инвентаризация arch-facts-areas
  устарела: SaveAppearance уже переехал в ViewsFeature, в области его нет):
  - ApplyTuning — MainWindow.cs:1897 (лямбда подписки), Regression (DuoRegression ×2,
    PreGameRegression ×6, UiRegression ×2) — нужна пересылка;
  - MethodsMask — MainWindow.cs:1309 (область startup) — пересылка;
  - ApplyMethodToggle — подписка в конструкторе окна MainWindow.cs:1898 — пересылка;
  - ApplyPlayArea — MainWindow.cs:1794 (подписка SizeChanged в конструкторе) — пересылка;
  - ApplyFullScreen — MainWindow.cs:2000 (F11), MainWindow.Startup.cs:683, 737 — пересылка;
  - Frozen — MainWindow.cs:64-72 (статические поля кистей) — пересылка статическая;
  - CreateDarkButtonStyle / CreateDarkComboBoxStyle / CreateDarkComboBoxItemStyle —
    MainWindow.cs:1356, 1361, 1362 (конструктор) — пересылки.
  Других вызовов (Regression/Shots/Features) нет.
- 06:30 Классификация полей области фактическим поиском: все поля области — общее состояние
  приложения или устройства окна; поля одной области, переезжающие в фичу, отсутствуют.
  Решения: tuning, tuningPath, uiMode, ritual, duoRitual, ritualLeader, playAreaHost, playArea,
  normalMaxWidth, normalMaxHeight, RingIdle, Text — через ISettingsHost; journal, gestures,
  voice, inputOptions, sceneSetupAccept, sceneCheckAccept, stopPoseParams, edgePager — напрямую
  в конструктор фичи (устройства/объекты, созданные в конструкторе окна).
- 06:35 Скрипт переноса готов в `.pm/move-settings.mjs` (Node): снимок исходника, извлечение
  9 блоков методов по строкам, генерация `Features/SettingsFeature.cs`, проверка сохранности
  строк.
- 06:40 Features/SettingsFeature.cs сгенерирован скриптом; проверка сохранности строк пройдена
  (263 непустые строки + 36 чистых скобок, каждая — столько же раз; допустимые отличия —
  `private` → `internal` в подписях, у CreateDarkButtonStyle ещё static → экземплярный).
- 06:45 MainWindow.Settings.cs переписан на пересылки, PreGameChrome.Settings.cs — класс
  объявляет ISettingsView (все 4 члена вида уже public, доступность не менялась).
- 06:50 Первая сборка: 14 ошибок — поля зависимостей WPF (BackgroundProperty и др.) в окне
  виделись по наследованию от Control, в фиче добавлены свойства-члены с теми же именами
  над теми же полями; CreateDarkButtonStyle стал экземплярным. Сборка после правки 0/0.
- 06:55 Написаны тесты SettingsFeatureTests.cs (10 фактов).
- 06:46 Прогон тестов решения: Core 503/505 (2 ручных пропуска), Capture 57/57,
  Voice 9/10 (1 пропуск), View.Tests 498/499 — упал ApplyTuning_SaveFailure: путь с
  недопустимым знаком падает ArgumentException на GetFullPath раньше точки, которую ловит
  окно (catch только IOException/UnauthorizedAccess; поведение перенесено 1:1). Тест
  переделан на IOException — каталог занят файлом.
- 06:50 Финальный прогон тестов решения одним вызовом: все четыре проекта зелёные.
  Финальная сборка 0/0, проверка сохранности строк пройдена (263 + 36).

## Итог

### Перенесено

- 9 методов `MainWindow.Settings.cs` → `Features/SettingsFeature.cs` слово в слово скриптом
  по строкам (`.pm/move-settings.mjs`, блоки извлечены по строкам исходника до его перезаписи):
  Frozen, ApplyPlayArea, ApplyFullScreen, CreateDarkButtonStyle, CreateDarkComboBoxStyle,
  CreateDarkComboBoxItemStyle, ApplyTuning, MethodsMask, ApplyMethodToggle.
- Проверка сохранности строк: 263 непустых строки перенесено (+36 чистых скобок `{`/`}`),
  каждый блок входит в новый файл дословно (после допустимых отличий в подписях), каждая
  непустая строка — в новом файле ровно столько же раз (скрипт `.pm/move-settings.mjs verify`).
  Допустимые отличия: `private` → `internal` во всех 9 подписях; у CreateDarkButtonStyle
  дополнительно `static` → экземплярный (кисти окна фича читает через ISettingsHost, а
  пересылка зовёт её через свойство фичи — вызывающий код MainWindow.cs:1356 не менялся,
  метод зовётся из конструктора, там это экземплярный контекст).
- В файле окна области (`MainWindow.Settings.cs`, 87 строк вместо 365) остались: свойство
  создания фичи `settingsFeature` (имя свободно, поле `_settingsFeature`), 9 пересылок
  в одну строку и 18 явных реализаций ISettingsHost. Конструктор окна не правился:
  подписки `preGame.SettingsHoldStepRequested += steps => ApplyTuning(tuning.StepHold(steps))`
  (MainWindow.cs:1897) и `preGame.SettingsMethodToggled += ApplyMethodToggle` (1898) зовут
  пересылки, как и раньше.
- Вид: `PreGameChrome.Settings.cs` — в строку класса дописан `: ISettingsView`; все 4 члена
  уже public, доступность не менялась. `GameChrome.Settings.cs` не заводился: перенесённый
  код вида GameChrome не зовёт.

### Поверхности

- `ISettingsView` (реализует PreGameChrome) — 4 члена, каждый зовётся 1 раз:
  SetTuning (ApplyTuning), SetConfirmMethods (ApplyTuning), SetTutorialHoldText (ApplyTuning),
  ShowSettingsError (ApplyMethodToggle).
- `ISettingsHost` (реализует MainWindow явными реализациями в MainWindow.Settings.cs) —
  18 членов, обращения перенесённого кода (без строк-комментариев; «tuning» — 58: 57 чтений
  и 1 запись `tuning = next`):
  - Tuning 58; TuningPath 2 (Save и сообщение статуса); UiMode 1 (выбор текста статуса);
  - Ritual 1 (запись, пересоздание при смене удержания); DuoRitual 2 (запись элементов);
    RitualLeader 1 (запись, пересоздание при каждом ApplyTuning);
  - PlayAreaHost 2 (аргументы PlayArea.Layout); PlayArea 3 (Width/Height/Margin);
  - NormalMaxWidth 1, NormalMaxHeight 1; MaxWidth 2, MaxHeight 2 (ещё 1 упоминание —
    атрибут MaxHeight внутри XAML-строки, не обращение), WindowStyle 4, ResizeMode 4,
    WindowState 4 (полный экран);
  - RingIdle 1, Text 1 (кисти тёмного стиля кнопки);
  - SetStatus 1 (неудача записи настройки).
- Свойства-члены фичи с прежними именами (чтение/запись через host) — тела методов не менялись
  ни на символ; для полей зависимостей WPF (BackgroundProperty, ForegroundProperty,
  BorderBrushProperty, BorderThicknessProperty, FocusVisualStyleProperty, IsMouseOverProperty,
  OpacityProperty, IsEnabledProperty, TemplateProperty) в фиче заведены свойства над теми же
  статическими полями: в окне они виделись по наследованию от Control, в фиче нет.
- Устройства в конструкторе: journal (SessionJournal?), gestures (GestureController),
  voice (VoiceController), inputOptions (InputOptions), sceneSetupAccept и sceneCheckAccept
  (SceneSetupShowAccept), stopPoseParams (StopPoseParams), edgePager (EdgePager).

### Пересылки (MainWindow.Settings.cs, зовутся чужими файлами — те не правились)

Frozen (статическая, зовут статические поля кистей MainWindow.cs:64-72), ApplyPlayArea
(MainWindow.cs:1794), ApplyFullScreen (MainWindow.cs:2000, MainWindow.Startup.cs:683, 737),
CreateDarkButtonStyle, CreateDarkComboBoxStyle, CreateDarkComboBoxItemStyle (MainWindow.cs:1356,
1361, 1362), ApplyTuning (MainWindow.cs:1897; Regression: DuoRegression ×2, PreGameRegression ×6,
UiRegression ×2), MethodsMask (MainWindow.cs:1309), ApplyMethodToggle (подписка в конструкторе
MainWindow.cs:1898).

### Поля области — области-пользователи — решение

| Поле | Пользователи | Решение |
| --- | --- | --- |
| tuning | login, startup, tutorial (фича), play (фича), settings | общее: в окне; ISettingsHost.Tuning (чтение+запись) |
| tuningPath | startup, settings | общее: в окне; ISettingsHost.TuningPath (чтение) |
| uiMode | все области | общее: в окне; ISettingsHost.UiMode (чтение) |
| ritual | startup, login (фича), settings | общее: в окне; ISettingsHost.Ritual (чтение+запись) |
| duoRitual | startup, login (фича), settings | общее: в окне; ISettingsHost.DuoRitual (чтение; фича пишет элементы) |
| ritualLeader | login (фича), startup, settings | общее: в окне; ISettingsHost.RitualLeader (чтение+запись) |
| stopPoseParams | startup, play (AttemptFeature), settings | общее: в окне; конструктор |
| edgePager | startup, input, settings | общее: в окне; конструктор |
| sceneSetupAccept | startup, scenesetup (фича), settings | общее: в окне; конструктор |
| sceneCheckAccept | startup, scenesetup (фича), settings | общее: в окне; конструктор |
| gestures | input, startup, journal, tutorial (фича), settings | устройство: конструктор |
| voice | input, startup, settings | устройство: конструктор |
| inputOptions | startup, input, settings | общее: в окне; конструктор |
| journal | многие области | устройство: конструктор |
| playAreaHost | startup (создание, SizeChanged), settings | общее: в окне; ISettingsHost.PlayAreaHost (чтение) |
| playArea | startup (создание), settings | общее: в окне; ISettingsHost.PlayArea (чтение, фича пишет свойства элемента) |
| normalMaxWidth / normalMaxHeight | startup (конструктор), settings | общее: в окне; ISettingsHost (чтение) |
| RingIdle, Text (статические кисти) | MainWindow.cs (объявление), settings (стиль кнопки) | общее: в окне; ISettingsHost (чтение) |

Поля одной области, переезжающие в фичу: ни одного (все — общее состояние приложения,
оформление окна или устройства). Строки полей в MainWindow.cs не правились вовсе.
Имущество входа области в MainWindow.Input.cs: регистраций действий таблицы и мостов
Legacy у области «настройки» нет (поиск SettingsHoldStepRequested / SettingsMethodToggled /
ApplyTuning в Input даёт пусто); единственные подписки области — в конструкторе окна
(MainWindow.cs:1897-1898), оставлены как есть.

### Тесты

`tests/DanceLab.View.Tests/SettingsFeatureTests.cs` — 10 фактов, окно не создаётся;
устройства настоящие (журнал null, файл настройки во временном каталоге), вид и окно —
записывающие заглушки StubSettingsView / StubSettingsHost:
1. ApplyMethodToggle_Nod_UpdatesTuningAppliesAndSaves — включатель меняет настройку, раздача
   включателей (вид, контроллер, голос, вход, приёмники), файл сохраняется;
2. ApplyMethodToggle_LastConfirmMethodOff_ShowsErrorAndKeepsTuning — нельзя выключить всё:
   ошибка контракта, настройка и файл не тронуты (S156, T156);
3. ApplyMethodToggle_Voice_TogglesVoiceOnly — голос выключается целиком, источник молчит;
4. MethodsMask_MapsAllFiveConfirmMethods — маска переносит пять жестовых полей один к одному;
5. ApplyTuning_ChangedHold_RebuildsRitualTrackersAndSaves — смена удержания пересоздаёт
   ритуалы и вдвоём, лидер пересоздаётся, настройка пишется;
6. ApplyTuning_SameHold_KeepsRitualTrackersAndRefreshesLeader — то же удержание: ритуалы
   сохраняются (секунды приёмников показа), лидер пересоздаётся;
7. ApplyTuning_SaveFailure_ReportsStatusForBothUiModes — неудача записи: сообщение статуса
   в обоих режимах (короткое на игровом, с путём в отладке), настройка применена;
8. ApplyFullScreen_TurnsOnAndOff_WindowProperties — полный экран включается и выключается
   (specs/player/trial-fullscreen.md);
9. CreateDarkButtonStyle_BuildsTemplateWithTriggers (STA) — стиль кнопки: кисти окна,
   шаблон, три триггера (наведение 0.12, нажатие 0.24 на hover; отключение 0.4 на bg);
10. CreateDarkComboBoxStyles_ParseToStyles (STA) — тёмные ComboBox/ComboBoxItem разбираются
    в стили нужных типов (E32).

Без окна не проверяются: ApplyPlayArea (нужна реальная разметка окна — ActualWidth/ActualHeight
обёртки), строка журнала при смене удержания (журнал null в тестах), пересылки и подписки окна
(часть окна). Прогон `pregame`/`duo`/`ui` с окном по брифу не запускался (окна запускать
запрещено).

### Прогон

- Сборка решения: 0 ошибок, 0 предупреждений.
- Тесты решения одним вызовом: DanceLab.Core.Tests 503 пройдено / 2 пропущено (ручные
  фикстуры, не связаны с задачей) / 0 упало; DanceLab.View.Tests 499 пройдено / 0 пропущено /
  0 упало (включая 10 новых фактов SettingsFeatureTests); DanceLab.Capture.Tests 57/0/0;
  DanceLab.Voice.Tests 9/1/0 (1 пропуск — ручная фикстура).

## Не подтвердил / проблемы

- Прогон `pregame`, `duo`, `ui` с окном не делался: бриф запрещает запускать игру и окна;
  доказательный слой этих прогонов — за приёмкой.
- Промежуточный сбой процедуры: перезапуск генерации после переписывания MainWindow.Settings.cs
  перезаписал снимок исходника в `.pm/` файлом пересылок; блоки методов уцелели в
  `.pm/settings-blocks.json` (извлечены первым прогоном из исходника), финальная проверка
  сохранности строк идёт против них. Содержательно перенос подтверждён дважды (до и после
  правки подписей) — числа 263 + 36 совпадали.
- Числа «пропущено» (2 в Core, 1 в Voice) — ручные фикстуры, не связаны с задачей.

## Правка после влива: устройства через поверхность

- 07:05 Начата правка после влива 03c8cd4 (main): NRE в SettingsFeature.cs:398
  (`voice.VoiceAllowed = tuning.Voice`) при `--regress pregame` — фича создаётся лениво,
  первое обращение рано (CreateDarkButtonStyle в MainWindow.cs:1250), конструктор запомнил
  устройства, ещё не созданные окном (voice — MainWindow.cs:1724, inputOptions — 1697,
  journal — 1154). Устройства переезжают на чтение в момент вызова через ISettingsHost.

### Причина (file:line)

Первое обращение к свойству `settingsFeature` — в конструкторе окна: `gestures.Methods = MethodsMask()`
(MainWindow.cs:1203) и `CreateDarkButtonStyle()`/`CreateDarkComboBoxStyle()`/`CreateDarkComboBoxItemStyle()`
(MainWindow.cs:1250, 1258-1259). Конструктор фичи запоминал устройства в момент создания:
`inputOptions` окно создаёт строкой 1697, `voice` — строкой 1724, то есть ПОСЛЕ 1203/1250, —
в фиче оставались null. Прежний код окна читал поля в момент вызова, поэтому работало.
`journal` (MainWindow.cs:1154, может остаться null) и `gestures` (поле с инициализатором,
MainWindow.cs:592) попадали корректно. NRE поднималась в начале `--regress pregame`:
`voice.VoiceAllowed = tuning.Voice` (SettingsFeature.cs:398) ← `MainWindow.ApplyTuning`
(MainWindow.Settings.cs:44) ← `RunPreGameRegression` (Regression/PreGameRegression.cs:58).

### Что изменено

- `Features/SettingsFeature.cs`: в `ISettingsHost` добавлены 8 членов-чтений устройств —
  `Journal`, `Gestures`, `Voice`, `InputOptions`, `SceneSetupAccept`, `SceneCheckAccept`,
  `StopPoseParams`, `EdgePager`; readonly-поля устройств заменены shim-свойствами с прежними
  именами (`private VoiceController voice => host.Voice;` и т. д.) — тела перенесённых методов
  не менялись; конструктор фичи — только `(host, preGame)`.
- `MainWindow.Settings.cs`: свойство создания — `new SettingsFeature(this, preGame)`; 8 явных
  реализаций новых членов ISettingsHost ведут к существующим членам окна; добавлен using
  DanceLab.Core.Canonical (StopPoseParams).
- `tests/DanceLab.View.Tests/SettingsFeatureTests.cs`: заглушка StubSettingsHost отдаёт те же
  настоящие устройства через новые члены; фича создаётся как `new SettingsFeature(host, view)`.
- Поведение не менялось: значения те же (устройства назначаются окном один раз до первого
  вызова методов области; journal в регрессиях null, как и было — вызовы через `?.`).

### Аудит остальных фич по тому же признаку

Первое обращение к свойству фичи против присваивания его аргументов-членов окна.
Присваивания в MainWindow.cs: preGame — поле с инициализатором (353), game — то же (350),
gestures — 592, journal — ctor 1154 (или null: `SessionJournal.Start` в ветке записи),
tutorialStopTracker — ctor 1210, stopPoseTrackers — ctor 1211, edgePager — ctor 1212,
sceneCheckAccept — 650 (инициализатор), sceneSetupAccept — 747 (инициализатор),
inputOptions — ctor 1697, voice — ctor 1724; WPF-элементы Attempt/Media — поля с
инициализаторами (109-228, 850, 942, 389); playerPicker — Capture.cs:79 (инициализатор).
Обход конструктора окна (MainWindow.cs:1135-1905): свойств фич касаются только
`MethodsMask()` (1203) и стили (1250, 1258-1259) → Settings, и запись `profilesPath` (1747) →
Profiles; `RegisterFlowActions` (1715) и `RegisterJournalWatchers` (1163) регистрируют только
лямбды, вызываемые после конструктора; `Loaded → ApplyStartup`, `timer.Start → OnTick`,
подписки ввода — тоже после конструктора. Полевых инициализаторов, касающихся свойств фич,
нет.

| Фича (свойство создания) | Аргументы-члены окна | Присваивание | Первое обращение | Раньше присваивания? |
| --- | --- | --- | --- | --- |
| Settings (`settingsFeature`, MainWindow.Settings.cs) | до правки: journal, gestures, voice, inputOptions, sceneSetupAccept, sceneCheckAccept, stopPoseParams, edgePager; после правки: только host и вид | journal 1154, gestures 592 (иниц.), voice 1724, inputOptions 1697, accepts 650/747 (иниц.), stopPoseParams (иниц.), edgePager 1212 | конструктор окна: 1203 (MethodsMask), 1250/1258/1259 (стили) | ДА (voice 1724, inputOptions 1697) — исправлено |
| Profiles (`Profiles`, MainWindow.Profiles.cs) | preGame, journal | 353 (иниц.), 1154 | конструктор окна 1747 (запись `profilesPath`) | нет (1154 < 1747) |
| History (`historyFeature`, MainWindow.Advisor.cs) | preGame | 353 (иниц.) | после конструктора | нет |
| RecordCard (`recordCard`, MainWindow.Card.cs) | preGame, game | 353, 350 (иниц.) | после конструктора | нет |
| Login (`login`, MainWindow.Login.cs) | preGame, journal | 353 (иниц.), 1154 | после конструктора | нет |
| Attempt (`attemptFeature`, MainWindow.Play.cs) | game, journal, media, media2, speedMedia, ghost, follower, playerPicker, attemptSoloBody, attemptDuoPlayers, stopPoseTrackers, stopPoseParams + 18 WPF-элементов | все — инициализаторы полей (350, 240, 310, 249, 272, 879, Capture.cs:79, адаптеры над 942/389, 109-228, 850); journal 1154; stopPoseTrackers 1211 | после конструктора | нет |
| Media (`mediaFeature`, MainWindow.Media.cs) | game, media, soundValue, countdownText | 350, 240, 144, 151 (иниц.) | после конструктора | нет |
| SceneCheck (`sceneCheckFeature`, MainWindow.SceneCheck.cs) | preGame, journal, sceneCheckAccept | 353 (иниц.), 1154, 650 (иниц.) | после конструктора (и цепочкой при создании SceneSetup) | нет |
| Scene (`sceneFeature`, MainWindow.Scene3d.cs) | членов окна нет — `(this, this)` | — | после конструктора | нет |
| SceneSetup (`sceneSetupFeature`, MainWindow.SceneSetup.cs) | preGame, journal, sceneSetupAccept, sceneCheckFeature (свойство окна) | 353 (иниц.), 1154, 747 (иниц.); sceneCheckFeature — цепочкой | после конструктора | нет |
| Views (`viewsFeature`, MainWindow.Views.cs) | game, preGame | 350, 353 (иниц.) | после конструктора | нет |
| Tutorial (`tutorial`, MainWindow.Tutorial.cs) | preGame, journal, gestures, tutorialStopTracker | 353 (иниц.), 1154, 592 (иниц.), 1210 | после конструктора | нет |

Случаев «первое обращение раньше присваивания», кроме Settings, нет; правились только файлы
задачи (SettingsFeature.cs, MainWindow.Settings.cs) и тесты SettingsFeatureTests.cs.

### Прогон после правки

- Сборка решения: 0 ошибок, 0 предупреждений.
- Тесты решения одним вызовом: Core.Tests 508 пройдено / 2 пропущено (ручные фикстуры) / 0
  упало; View.Tests 567 / 0 / 0; Capture.Tests 57 / 0 / 0; Voice.Tests 9 / 1 (ручная) / 0.
  GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не упал — повтор не
  требовался.
