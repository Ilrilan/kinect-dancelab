# Факты: удержание (T110w) и настройки с удержанием — для S154–S156

Дата: 2026-12-21. Только чтение, сбор фактов. Отчёт ведётся по ходу чтения.

## A. Удержание T110w («нажатие удержанием курсора»)

Главный факт: **реализации T110w в коде нет — задача ни разу не начиналась, ничего не «выключалось»**.
В спеке она в статусе «Отложено», прямо с запретом менять код до подтверждения владельцем.
В `GestureController.cs` и ядре `src/DanceLab.Core/Gestures/` поиск по `Hold`/`Dwell` даёт
только листание у края (EdgePager), покой луча (CursorCalm/RaySmoother) и параметры сцены —
логики «курсор стоит на цели N секунд = нажатие» не существует.

| Член | Файл:строка | Состояние |
|---|---|---|
| Задача T110w (подтверждение задержкой курсора без кивка) | `specs/player/trial-scene.md:229` — «T110w Отложено… До подтверждения владельцем ничего не менять» | Отложено, не начата |
| То же в out-of-scope листания | `specs/player/trial-layout-gesture.md:60` — «Подтверждение кнопки задержкой без кивков: отложено (T110w); нажатие остаётся кивком» | Отложено |
| Новая постановка S154 | `specs/player/trial-gesture-menu-confirmation.md:25` (S154, «новый; T110w») | Сценарий, не реализован |
| Логика удержания на цели в GestureController | `tools/player_trial/GestureController.cs` — grep `Hold`/`Dwell`: 0 вхождений | Не существует |
| Документированное отсутствие | `GestureController.cs:33` — «Прилипания к кнопкам и нажатия задержкой нет, кольца задержки нет» | Актуально |
| Нажатие цели | `GestureController.cs:305-310`, `315-330` (`HandleNodPress`) — только кивок по переднему фронту сигнала | Работает |
| Отчёты `T110w-*` в `knowledge/status/reports/` | — | Не подтвердил: файлов с именем `*110w*` нет; `T110-holds.md` — про ритуал входа (T110u/T110u2, `RitualTracker.HoldSec`), не про курсор |
| «Причина выключения» | `trial-scene.md:229`, владелец 19.12.2026: «Если хорошо получится со стабильностью луча руки и отличия „движения“ от „неподвижности“ — можно будет вернуться к подтверждению „задержка на элементе“ без дополнительных кивков» | Не «выключена», а не начиналась |
| «Удержание второй руки» (другой вариант, из дельты T110w-эпохи) | `specs/player/trial-gesture-menu-change.md:28` — «отклонено для пробы… Принято служебное окно распознавания 0,3 секунды… `StillHoldSec`» | Отклонено владельцем |

Работающие удержания, которые уже читают `TuningSettings.HoldSec` (готовая механика «стоять N секунд»,
на которую можно опираться при реализации S154): листание у края `EdgePager` —
`src/DanceLab.Core/Gestures/EdgePager.cs:46` (`HoldSec`), счёт `Feed` `EdgePager.cs:95-118`
(прогресс `(tSec - holdStart)/HoldSec`, сброс при выходе из зоны); кольцо заполнения рисует
`PageIndicator` — `tools/player_trial/PageIndicator.cs:58-65` (два `Ellipse`-трека), дуга `ArcSegment`
`PageIndicator.cs:219-223`; окно подаёт `SetPausePageIndicator` — `tools/player_trial/GameChrome.cs:2017-2028`.
Прочие потребители HoldSec перечислены в таблице раздела C.

## B. Что сегодня при удержании курсора на кнопке

Ничего не происходит: выбор цели держится, нажатия нет, заполнения нет. Нажатие — только кивок
при наведённой цели, по переднему фронту сигнала:

- выбор по ореолу с отпуском по гистерезису — `GestureController.cs:275-303`; порог
  `GestureTargetsMath.HystFrac = 0.015` высоты окна — `src/DanceLab.Core/Gestures/GestureTargetsMath.cs:28`;
- цитата `GestureController.cs:305-310`: «нажатие только кивком при выбранном элементе, по переднему
  фронту сигнала… Отдельный кивок после паузы трекера (0,8 секунды) нажимает ту же цель снова,
  отводить руку не нужно: так листают страницы»;
- без наведённой цели кивок зовёт `FreeNod` («да» экрана-вопроса) — `GestureController.cs:322-329`.

Листание у края работает (EdgePager), но это зона за краем окна, не кнопка.

## C. Настройки игры

| Что | Где | Детали |
|---|---|---|
| Класс настройки | `src/DanceLab.Core/Settings/TuningSettings.cs` | `HoldSec` `:26`; `DefaultHoldSec = 2.5` `:14`; `MinHoldSec = 1.0` `:17`; `MaxHoldSec = 6.0` `:20`; `HoldStepSec = 0.5` `:23`; `StepHold(int)` `:46-49`; `HoldWords` `:55-65` («2,5 секунды») |
| Поле времени удержания | есть: `HoldSec`, секунды, ступени по 0,5 c, границы 1..6 | Для S156 (включатели способов) полей в `TuningSettings` нет — только `HoldSec` |
| Хранилище | `src/DanceLab.Core/Settings/TuningStore.cs` | `DefaultPath` `:19-20, 122-133` = `<корень>/data/settings/tuning.json`; `Load` `:30-42` — любая неудача даёт умолчание; `Save` `:44-78` — временный файл `path + ".tmp"` затем Replace/Move; формат `{"formatVersion":1,"holdSec":2.5}`, camelCase, с отступами `:23-27, 135-140`; разбор `:81-111` — вне границ файл даёт умолчание |
| Окно: поле и путь | `tools/player_trial/MainWindow.cs:306` (`tuning`), `:310` (`tuningPath`) | Обычный запуск — `TuningStore.DefaultPath`; регрессия/снимки — `data/preview/tuning-demo.json` `:1382-1385` (рабочий файл не пишется) |
| Чтение при старте | `MainWindow.cs:1385-1395` | `tuning = TuningStore.Load(...)`; сразу раздаётся: `stopPoseParams.HoldSec`, `sceneSetupAccept/sceneCheckAccept.NeedHoldSec`, `RitualTracker` (одиночный и пара), `EdgePager`, `RitualLeader`, текст обучения `:1395` |
| Запись при изменении | `MainWindow.cs:10428-10457` (`ApplyTuning`) | Обновляет всех потребителей сразу (`edgePager.HoldSec` `:10434`, пересоздание ритуалов `:10441-10445`, `SetTuning` `:10448`, `SetTutorialHoldText` `:10449`), затем `TuningStore.Save` `:10451` с сообщением об ошибке при IOException |
| Кнопки «−»/«+» | `MainWindow.cs:1970` | `preGame.SettingsHoldStepRequested += steps => ApplyTuning(tuning.StepHold(steps))` |
| Показ на экране | `PreGameChrome.Settings.cs:60-66` | Строка «Удержание позы и жеста», значение `FormatHoldSec` «2,5 с» `:82-86` |
| Спека настроек | `specs/player/trial-settings.md` | S1-S7: одно время на семь удержаний `:12`, шаг 0,5 и границы 1..6 `:14`, действует сразу `:16`, файл и старт `:18`, единственное число умолчания в коде `:20`, демо-файл для проверок `:22` |

## D. Экран «Настройки»

| Что | Где |
|---|---|
| Метод построения | `RebuildSettings()` — `tools/player_trial/PreGameChrome.Settings.cs:43-81` |
| Заголовок и значение | `:60-64`: `GameStyle.MakeText("Удержание позы и жеста", 18, … DimColor)`, значение 44px полужирное |
| Полоса-переключатель (шаблон) | `:78` `SetBand(false, new BandItem("−", (Action)Minus), new BandItem("+", (Action)Plus))`; `BandItem` — `PreGameChrome.cs:64` (текст + действие); `SetBand` — `PreGameChrome.cs:1976`, кнопки строит `MakeBandButton` `:2339`, слоты `StripMath` |
| Обработчики | локальные функции `Minus`/`Plus` `PreGameChrome.Settings.cs:68-76` → `SettingsHoldStepRequested?.Invoke(∓1)`; событие — `PreGameChrome.cs:1227` (`event Action<int>?`); границы решает окно |
| Кнопки для проверок | `settingsMinusButton`/`settingsPlusButton` через `FindBandButton` — `PreGameChrome.Settings.cs:79-80`, `PreGameChrome.cs:1278`; свойства `:35-38` |
| Подача значения окном | `SetTuning(TuningSettings)` — `PreGameChrome.Settings.cs:89-97` (обновляет текст, открытый экран перестраивает) |
| «Нет» с экрана | `HeadAnswer = (null, GoToMenu)` — `PreGameChrome.Settings.cs:52` (покачивание ведёт в меню) |

Готового toggle-контрола (чекбокс/переключатель) в проекте нет; ближайшие образцы для шести
включателей S156: элементы полосы `BandItem`/`MakeBandButton` и кнопки шапки с `Tag "no-gesture"`
(`voiceButton`, `tutorialSoundButton`).

## E. Подсказки на экранах

| Что | Где |
|---|---|
| Константы текстов | `PreGameChrome.cs:144` `GestureHintBand = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад"`; `:145` `GestureHintPause = "… · Покачивание: нет"`; `:150` `GestureHintArmOnly = "Рука: наведите на кнопку"`; `:155` `GestureHintFinal = "… · Кивок: да"`; `:159` `GestureHintMenu = GestureHintPause` |
| Выбор подсказки | метод-селектор `PreGameChrome.cs:2615-2631`: непустое сообщение экрана возвращается как есть; шаг «Место» настройки сцены — `GestureHintArmOnly`; иначе `Menu → GestureHintMenu`, прочие экраны с полосой → `GestureHintBand` |

## F. Голос

| Что | Где |
|---|---|
| VoiceController.Enabled | tools/player_trial/VoiceController.cs:86 — «Клавиша V и кнопка микрофона (S90); по умолчанию включён» |
| Статусы для шапки | VoiceStatus { Disabled, NoModel, NoDevice, Off, Listening } — VoiceController.cs:11-24 |
| Создание и подписка | MainWindow.cs:1904-1905: voice = new VoiceController(RepoRoot()); preGame.VoiceToggled += ToggleVoice; голос включён по умолчанию — MainWindow.cs:1878 (Microphone = true) |
| Переключение | ToggleVoice — MainWindow.cs:6239-6244 (клавиша V и кнопка; пишет журнал) |
| Событие кнопки | VoiceToggled — PreGameChrome.cs:1193 (event Action?) |
| Кнопка микрофона | PreGameChrome.cs:1161 voiceButton = GameStyle.MakeRoundButton("микро", 40); встаёт в правую плашку шапки 1350-1356: Tag "no-gesture", ToolTip «Голосовые команды (V)», Click вызывает VoiceToggled, Visibility.Collapsed до первого Show |
| Скрытие/состояние | SetVoice — PreGameChrome.Header.cs:97-122: тексты «голос недоступен»/«нет микрофона»/«выключен»/«слушаю»; voiceButton.Opacity = Listening ? 1.0 : 0.5 (строка 120). Полного скрытия кнопки при выключенном голосе сейчас нет — этого требует S156, не реализовано |

## G. Обучение

| Что | Где |
|---|---|
| Список шагов (enum) | TutorialStep { Point, Nod, Shake, Stop } — src/DanceLab.Core/Gestures/GestureLeader.cs:8-26 |
| Порядок шагов | TutorialOrder — PreGameChrome.cs:1124-1130 (те же четыре) |
| Какие шаги показывать | TutorialDue() — MainWindow.cs:5989-5993: uiMode == Game && stage == PreGame && session != null && profiles.Current is { TutorialDoneUtc: null } |
| Старт шага | StartTutorialStep — MainWindow.cs:6034-6051 (часы с нуля, gestures.Reset(), показ, речь наставника) |
| Следующий шаг | NextTutorialStep — MainWindow.cs:6150-6168: Point → Nod → Shake → Stop; покачивание на Shake завершает обучение; на Stop — FinishTutorial |
| Удержание в обучении | шаг Point считается при tutorialPointSec >= tuning.HoldSec — MainWindow.cs:6114; текст «Держите N» — PreGameChrome.cs:1150-1153; SetTutorialHoldText — PreGameChrome.Tutorial.cs:200; подача — MainWindow.cs:1395 и 10449 |

## Пропущено / не подтверждено

- Отчёты по имени *110w* в knowledge/status/reports/ — не существуют (все T110*: T110-holds.md про ритуал входа T110u/T110u2).
- Реализация, флаг или константа, которой T110w «выключали», — не подтвердил: её нет, задача никогда не начиналась (раздел A).
- knowledge/status/STATUS.md и папка C:/work/dancelab-wt — не читались по брифу; data/, credentials.json, картинки — не открывались по брифу.
