# T111f8mw3: главный файл окна, шаг 3 (настройки запуска, отладочная панель и подписки носителей)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/mw3-settings
Исходный файл: tools/player_trial/MainWindow.cs
Строк кода до правок (locfile): 521.

## Инвентарь выносимых кусков конструктора (строки 756-905)

| Кусок (строки) | Обязанность | Члены окна | Куда |
|---|---|---|---|
| 762-783 | настройка игры: tuning.json, объекты с удержанием | tuningPath, tuning, stopPoseParams, gestures, preGame, sceneSetupAccept, sceneCheckAccept, ritual, ritualLeader; readonly: duoRitual, tutorialStopTracker, stopPoseTrackers, edgePager | Startup/WindowSettingsLoader.cs, ApplyTuning + Make* |
| 784-802 | appearance.json и перекрытия --views/--camera2 | appearancePath, viewCount, secondViewCamera, opts, RepoRoot | Startup/WindowSettingsLoader.cs, ApplyAppearance |
| 804-815 | размер, рабочая область, границы полного экрана, фон | Title/Width/... (Window), normalMaxWidth/Height, opts | Startup/WindowChromeSetup.cs, ApplyWindowChrome |
| 817-842 | отладочная панель, подписки, стартовые вызовы кадра/скорости | debugPanel (readonly), Panel, trackerBox, recordButton, sensorButton, countdownTimer, методы On*; методы CreateDark*, IndexOfTracker | Startup/WindowChromeSetup.cs, MakeDebugPanel + SubscribeDebugPanel |
| 844-848 | кольцо камер, кнопка игрового экрана | cameraRing (readonly), angleRing, uiButton, SetUiMode | Startup/WindowChromeSetup.cs, MakeCameraRing + SubscribeUiButton |
| 850-859 | события носителей и подписки | carrierEvents (readonly), media, media2, speedMedia | Startup/WindowChromeSetup.cs, MakeCarrierEvents + SubscribeCarriers |

Остаётся в MainWindow.cs: конструктор (вызовы новых типов на местах кусков, присваивания readonly-полей), члены, ICarrierEventsHost, константы текстов, диагностика.

Readonly-поля, присваиваемые конструктором одной строкой (значение строит Make*): duoRitual, tutorialStopTracker, stopPoseTrackers, edgePager, debugPanel, cameraRing, carrierEvents.
Поля без readonly, которые типы присваивают сами (window.X = ...): tuningPath, tuning, ritual, ritualLeader, appearancePath, viewCount, secondViewCamera, normalMaxWidth, normalMaxHeight.

## Открытые члены (private → internal, точечными заменами одной строки)

MainWindow.cs: Panel (static), trackerBox, recordButton, countdownTimer, carrierEvents, ritual, sceneSetupAccept, sceneCheckAccept, normalMaxWidth, normalMaxHeight, uiButton.
MainWindow.Capture.cs: OnModeChanged, IndexOfTracker (static), OnTrackerChanged, OnSensorButton, ToggleRecord, sensorButton.
MainWindow.Card.cs: OnSpeedChanged. MainWindow.Play.cs: CountdownTick.
MainWindow.Settings.cs: CreateDarkButtonStyle, CreateDarkComboBoxStyle (static), CreateDarkComboBoxItemStyle (static), MethodsMask.
MainWindow.Views.cs: OnZoomChanged.
Все помечены `// internal: WindowSettingsLoader/WindowChromeSetup (T111f8mw3)`.

## Карта строк старого конструктора

| Строки старого файла | Уехали или остались | Куда |
|---|---|---|
| 762-783 (tuning.json и объекты с удержанием) | уехали | WindowSettingsLoader.ApplyTuning; строки readonly 778-781 (duoRitual, tutorialStopTracker, stopPoseTrackers, edgePager) остались в конструкторе одной строкой каждая, значения строит Make* |
| 784-802 (appearance.json, --views, --camera2) | уехали | WindowSettingsLoader.ApplyAppearance |
| 804-815 (Title, размер, рабочая область, границы, фон) | уехали | WindowChromeSetup.ApplyWindowChrome |
| 817-822 (создание debugPanel) | построение уехало | MakeDebugPanel; присваивание readonly-поля осталось в конструкторе |
| 824-842 (подписки панели, стартовые вызовы кадра и скорости) | уехали | WindowChromeSetup.SubscribeDebugPanel |
| 844-847 (кольцо камер) | построение уехало | MakeCameraRing; присваивание cameraRing осталось в конструкторе |
| 848 (uiButton.Click) | уехало | WindowChromeSetup.SubscribeUiButton |
| 850-852 (создание carrierEvents) | построение уехало | MakeCarrierEvents; присваивание осталось в конструкторе |
| 853-859 (подписки media/media2/speedMedia) | уехали | WindowChromeSetup.SubscribeCarriers |
| 756-761, 861-905 | остались | заголовок конструктора, сборка вида, вход команд, подписки экранов, таймер |

Остались в конструкторе и почему: вход (opts, журнал), вызовы двух новых типов на местах бывших кусков, присваивания readonly-полей одной строкой, сборка вида и вход команд (шаги 1-2 цепочки), подписки экранов и таймер. Порядок выполнения сохранён: вызовы стоят на местах кусков; четыре readonly-постройки стали соседними строками конструктора сразу после ApplyTuning в прежнем взаимном порядке (внутри куска между ними не было побочных эффектов, поведение не меняется).

## Размеры (LOC счётчиком locfile, до → после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.cs | 521 | 467 |
| tools/player_trial/Startup/WindowSettingsLoader.cs | новый | 61 |
| tools/player_trial/Startup/WindowChromeSetup.cs | новый | 65 |
| tools/player_trial/MainWindow.Capture.cs | 189 | 189 |
| tools/player_trial/MainWindow.Card.cs | 120 | 120 |
| tools/player_trial/MainWindow.Play.cs | 154 | 154 |
| tools/player_trial/MainWindow.Settings.cs | 49 | 49 |
| tools/player_trial/MainWindow.Views.cs | 85 | 85 |

## Проверки

- Самопроверка отступов (pairs_norm): MainWindow pairs 111, same 5, wsonly 0; Capture pairs 6, wsonly 0; Card pairs 1, wsonly 0; Play pairs 1, wsonly 0; Settings pairs 4, wsonly 0; Views pairs 1, wsonly 0. Требование wsonly 0 выполнено.
- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh mw3-settings mw3`: build exit 0 (без ошибок и предупреждений), четыре строки Passed!: Core 1085 (2 пропуска), Voice 22 (1 пропуск), Capture 93, View 2448; отказов 0. Число фактов прежнее (новых тестов бриф не требует).
- Первый прогон упал: CS8618 на appearancePath, tuningPath, ritual (компилятор не видит присваивания из статического типа). Исправлено инициализаторами в объявлениях полей (= string.Empty для путей, = null! для ritual), по прецеденту scenePath = string.Empty; правки в разрешённом MainWindow.cs, поведение не меняется. Второй прогон зелёный.
- dead_fwd2 по MainWindow*.cs: 1 неиспользуемая пересылка MainWindow.Duo.cs:40 StepDuoHead, существовала до задачи (её вызывающих я не трогал), файл вне разрешённых, не тронута.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка mw3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2448 (2368 фактов и 80 строк проверок с данными; новых фактов нет), отказов 0.
- Прочитаны целиком `WindowSettingsLoader.cs` и `WindowChromeSetup.cs`; их тела сверены по диффу с убранными строками конструктора (строка в строку, обращения через `window.`, статические члены через `MainWindow`).
- Сверка отступов (pairs_norm.cjs) по шести файлам: 0 пар, изменившихся только пробелами; в пяти частях окна правки только сменой модификатора в 13 строках.
- Отступления исполнителя приняты. Первое: порядок внутри куска настройки чуть сместился: четыре поля только для чтения (`duoRitual`, `tutorialStopTracker`, `stopPoseTrackers`, `edgePager`) строятся теперь соседними строками конструктора после вызова типа; взаимный порядок сохранён, зависимостей между этими построениями и соседними строками нет (сверено по старому конструктору). Второе: трём объявлениям (`tuningPath`, `appearancePath`, `ritual`) добавлены начальные значения, потому что компилятор не видит присваивания из статического типа; присваивание в конструкторе идёт до первого чтения, поведение прежнее.
- Ожидание 55-75 строк короче: факт 54 (521 стало 467), на границе. Размеры новых файлов в норме: 61 и 65 строк кода.
- Замечание для следующих задач: в `MainWindow.Duo.cs` есть неиспользуемая пересылка `StepDuoHead` (сканер, существовала до задачи), снять в задаче по переводу читателей.
- Расход: один исполнитель, 60 вызовов, около 1,29 миллиона токенов.
