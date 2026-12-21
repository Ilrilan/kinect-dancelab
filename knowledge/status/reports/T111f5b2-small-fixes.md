# T111f5b2. Мелкие правки по разбору архитектурного критика

## Ход работы

- 06:38 — начато: создан отчётный файл, читаю спеку (раздел «Фичи», шаблон выноса, правила 9–10,
  принципы 1, 4, 5), отчёт критика (разделы 1, 4, 6, пункты 3, 6, 7, 8) и целевые файлы.
- 06:38–06:45 — шаг 1 проверен поиском по всему дереву tools/ и tests/: НЕ ПОДТВЕРДИЛ, правки нет
  (числа ниже). Шаги 2, 3, 4 выполнены правками; сборка и тесты прогнаны.
- 06:49 — сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: зелёные,
  упавших нет, неустойчивый GhostCanvasRootTests не падал (перезапуск не требовался).

## Итог

### Шаг 1. `IMediaHost.ShowPreviewDoneScreen` — не подтвердил, член НЕ снимал

Поиском по `tools/` и `tests/` член не мёртв, вопреки отчёту критика (раздел 1: «realMentions=0»):

- вызов в перенесённом коде: **1** — `tools/player_trial/Features/MediaFeature.cs:275`, метод
  `EndPreview` (после `host.ShowPreGame(true)`);
- явная реализация: `tools/player_trial/MainWindow.Media.cs:61` —
  `preGame.Show(PreGameScreen.PreviewDone)` (открывает экран «Показ закончен»);
- тест прямо требует этот вызов: `tests/DanceLab.View.Tests/MediaFeatureTests.cs:111` (заглушка
  записывает вызов) и `:262` — `Assert.Equal(..., "ShowPreGame True", "ShowPreviewDoneScreen")`
  как хвост последовательности `EndPreview`.

Снять член без смены поведения нельзя: перестал бы открываться экран «Показ закончен» в конце
показа и упал бы тест `StopPreviewByButton_EndsPreviewWithExpectedCalls`. По букве задачи («правки
без смены поведения», «вызовов в перенесённом коде нет» — предпосылка ложна) член оставлен.
Действие по шагу: правки нет, нужна задача ПМ с новым решением (например, перенос вызова экрана
владельцу предыгровой области).

### Шаг 2. IViewsHost: 34 члена переведены в PascalCase

Файлы: `tools/player_trial/Features/ViewsFeature.cs` (объявление интерфейса, строки 50–103, и шимы
фичи, строки 121–166 — правые части `host.X`, имена шимов-полей оставлены как в окне),
`tools/player_trial/MainWindow.Views.cs` (явные реализации, строки 71–104),
`tests/DanceLab.View.Tests/ViewsFeatureTests.cs` (заглушка `FakeHost`, строки 95–128, и обращения
в проверках — 17 мест). Имена полей окна не менялись. Других файлов с `IViewsHost` нет (поиск по
tools/ и tests/ — только эти три).

Таблица «старое → новое» (34):

| старое | новое | | старое | новое |
|---|---|---|---|---|
| viewCount | ViewCount | | currentVideoFile | CurrentVideoFile |
| views | Views | | currentVideoFile2 | CurrentVideoFile2 |
| duoViews | DuoViews | | media2Ok | Media2Ok |
| ghostPanel | GhostPanel | | secondViewCorrections | SecondViewCorrections |
| duoCenter | DuoCenter | | secondViewCamera | SecondViewCamera |
| secondViewPanel | SecondViewPanel | | cardSeq | CardSeq |
| secondViewLabel | SecondViewLabel | | appearancePath | AppearancePath |
| zoomValue | ZoomValue | | catalog | Catalog |
| zoomSlider | ZoomSlider | | uiMode | UiMode |
| angleRing | AngleRing | | videoOk | VideoOk |
| ringButtons | RingButtons | | mediaOk | MediaOk |
| media | Media | | paused | Paused |
| media2 | Media2 | | musicEnded | MusicEnded |
| ghost | Ghost | | switchingCamera | SwitchingCamera |
| secondGhost | SecondGhost | | pendingResume | PendingResume |
| restartClockGuardUtc | RestartClockGuardUtc | | pendingRestore | PendingRestore |
| currentCamera | CurrentCamera | | viewCamera | ViewCamera |

Члены `RestartDiag`, `FindVideo`, `ApplyVideoLayout`, `ClosePauseCameraScreens`, `SetStatus`,
`Text`, `RingIdle`, `RingActive`, `RingActiveText` уже были в PascalCase — не менялись.

### Шаг 3. Кеширование `duoPlayersForward`

`tools/player_trial/MainWindow.Card.cs:130–141`: набор адаптеров `IRecordCardDuoRun[]` создаётся
один раз лениво (`??=`) вместо нового на каждом обращении. Состав пары фиксирован: поле
`duoPlayers` только для чтения и создаётся с окном (`MainWindow.cs:389`), элементы не
переназначаются (поиск присваиваний `duoPlayers[0] =`/`duoPlayers[1] =` — 0 результатов), поэтому
«новый набор при смене состава» сводится к ленивому созданию; адаптер читает `ProfileId` у живого
объекта, смену профилей пара видит. Файлы вне списка не потребовались.

### Шаг 4. Утечка типов окна в AttemptFeature устранена

**Замер поиском** (обращения `soloBody.X`/`body.X` = UserBody; `run.X`/`duoPlayers[i].X` =
PlayerRun; `musicTailClock.X`/`fallbackClock.X` = StopwatchLike, в файлах
`Features/AttemptFeature.cs`; шим-строки посчитаны как обращения):

| тип окна | член | обращений | чтение/запись фичей |
|---|---|---|---|
| UserBody → IAttemptBody | LastFrame | 5 | чтение и запись |
| | CalibStart | 6 | чтение и запись |
| | CalibLegM | 6 | чтение и запись |
| | LastScore | 5 | чтение и запись |
| | Calibrated | 5 | чтение и запись |
| | LastCalibUs | 5 | чтение и запись |
| | Heading | 2 | чтение |
| | Bones | 4 | чтение и запись |
| | Scorer | 4 | чтение и запись |
| | LastScoredT | 4 | чтение и запись |
| | ArmLU/ArmLL/ArmRU/ArmRL | по 4 | чтение (мутируется список) |
| | LegLU/LegLL/LegRU/LegRL | по 4 | чтение (мутируется список) |
| | CoverageSum | 3 | чтение и запись |
| | CoverageCount | 3 | чтение и запись |
| | AttemptOpen | 1 | только запись |
| PlayerRun → IAttemptDuoRun | Name | 2 | чтение |
| | LastScore | 1 | чтение |
| | CoverageSum | 1 | чтение |
| | CoverageCount | 2 | чтение |
| | LastFrame | 2 | чтение |
| StopwatchLike → IAttemptClock | SetRate | 3 | вызов (musicTailClock) |
| | Restart | 2 | вызов (fallbackClock) |
| | TotalSeconds | 0 | не зовётся фичей |

Примечание: фича пользуется всеми 21 открытыми членами UserBody — сузить набор членов нельзя,
поверхность повторяет полный состав; эффект шага — отвязка от типа окна, а не сокращение списка.

**Сделано:**

- `Features/AttemptFeature.cs`: сняты алиасы `using UserBody/PlayerRun/StopwatchLike = ...`
  (бывшие строки 23–25); объявлены узкие интерфейсы `IAttemptClock` (SetRate, Restart),
  `IAttemptBody` (21 член, AttemptOpen — set-only), `IAttemptDuoRun` (Name, LastScore, CoverageSum,
  CoverageCount, LastFrame) — строки 186–240; `IAttemptHost.MusicTailClock`/`FallbackClock` теперь
  типа `IAttemptClock` (строки 162–163); поля и конструктор фичи — `IAttemptBody soloBody`,
  `IAttemptDuoRun[] duoPlayers` (строки 243–244, 404–405); шимы часов — `IAttemptClock` (строки
  397–398); сигнатуры `StepUserBody`/`CollectCalibration` — параметр `IAttemptBody` (строки 588,
  676); док-комментарии с именами типов окна поправлены (строки 229–232, 1571, 1747). Тела
  перенесённых методов не менялись (доступы `body.X`, `soloBody.X`, `duoPlayers[i].X` — прежние).
- `tools/player_trial/MainWindow.Play.cs`: адаптеры над вложенными классами — `AttemptBodyForward`
  (UserBody → IAttemptBody), `AttemptDuoRunForward` (PlayerRun → IAttemptDuoRun), `AttemptClockForward`
  (StopwatchLike → IAttemptClock), по образцу `ClockForward`/`DuoRunForward` из MainWindow.Card.cs
  (строки 68–143); пересылки `attemptSoloBody`/`attemptDuoPlayers`/`attemptMusicTailClock`/
  `attemptFallbackClock` — по одному адаптеру на поле окна, лениво (строки 52–66); конструктор
  фичи получает адаптеры (строка 45); явные реализации `IAttemptHost.MusicTailClock`/`FallbackClock`
  отдают адаптеры (строки 191–192); пересылка `StepUserBody` окна оборачивает `UserBody` в
  `AttemptBodyForward` на вызове (строка 160; зовут только MainWindow.Duo.cs:229, :236 — файл не
  тронут). `ReferenceEquals(body, soloBody)` в фиче (CollectCalibration) ведёт как раньше: соло —
  тот же экземпляр адаптера, пара — разные.
- `tools/player_trial/MainWindow.cs`: только строки объявлений — `PlayerRun` (строка 556),
  `UserBody` (строка 954), `StopwatchLike` (строка 1173) возвращены к `private`. Причина, по которой
  ни один класс не остался `internal`: после выноса типов из AttemptFeature и тестов эти типы видят
  только части частичного класса MainWindow (MainWindow.cs, Play.cs, Duo.cs, Journal.cs, Card.cs,
  Regression/DuoRegression.cs — все `partial MainWindow`), private им видим. Класс, оставшийся
  internal, — ни одного.
- Тесты `tests/DanceLab.View.Tests/AttemptFeatureTests.cs`: вместо `MainWindow.UserBody`,
  `MainWindow.PlayerRun[]`, `MainWindow.StopwatchLike` — заглушки `StubAttemptBody`,
  `StubAttemptDuoRun`, `StubAttemptClock` с узкими интерфейсами (строки 244–291); поля и явные
  реализации `StubAttemptHost` переведены на интерфейсы (строки 113–114, 133–134, 145–146, 164–165,
  220–221); проверки факта 7 (`LastScoredT`, `CoverageCount`) работают с заглушкой без окна.
  Другие тестовые файлы с именами адаптеров/переименованных членов: только
  `ViewsFeatureTests.cs` (шаг 2) и `AttemptFeatureTests.cs` (шаг 4); `RecordCardFeatureTests.cs`
  упоминает StopwatchLike одним комментарием (строка 56) — точен, не правился; `MediaFeatureTests.cs`
  не правился (шаг 1 не исполнялся).

### Шаг 5. Сборка и тесты

- Сборка: `dotnet build C:/work/dancelab-wt/archfix1/DanceLab.sln -v q -nologo
  -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`
  — «Сборка успешно завершена», ошибок **0**, предупреждений **0**.
- Тесты: `dotnet test C:/work/dancelab-wt/archfix1/DanceLab.sln -p:NuitrackNet=...` — один вызов,
  4 проекта:
  - DanceLab.View.Tests: пройдено **504**, пропущено 0, упало **0**;
  - DanceLab.Core.Tests: пройдено **503**, пропущено 2, упало **0**;
  - DanceLab.Capture.Tests: пройдено **57**, пропущено 0, упало **0**;
  - DanceLab.Voice.Tests: пройдено **9**, пропущено 1, упало **0**.
  Итого 1073 пройдено, 3 пропущено (владельческие фикстуры и микрофон, вне задачи), 0 упало.
  Неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал —
  повтор не потребовался.

### Отклонения и не подтверждённое

- Шаг 1 не исполнен: предпосылка «мёртвый член» не подтвердилась — 1 вызов в перенесённом коде
  (MediaFeature.cs:275) и требующий его тест (MediaFeatureTests.cs:262). Подробности выше.
- Живые прогонки игры с окном не делались (запрещены брифом); неизменность поведения опирается на
  то, что правки шагов 2–4 механические (переименования, обёртки, кеш), и на зелёные тесты решения.
- Позиционные комментарии в файлах даны по состоянию после правок (строки сдвинулись на
  добавленные интерфейсы и адаптеры).

## Правка после влива истории

06:53–06:56. Копия перестроена на новый main с влитой T111f5c-History; фича истории использовала
тип окна `MainWindow.PlayerRun` (алиас в HistoryFeature.cs:17), который шаг 4 вернул к `private` —
три ошибки компиляции (CS0122, CS0535, CS0539). Снял зависимость без смены поведения.

**Замер:** перенесённый код истории читает у игрока пары ровно пять членов — `ProfileId` (1),
`AttemptOpen` (2: чтение и запись false, AppendAttempt, Features/HistoryFeature.cs:231–232),
`LastScore` (1), `CoverageSum` (1), `CoverageCount` (1) — вызовы из AppendAttemptsForAll
(:241–242) через `host.DuoPlayers[0]`/`[1]`.

**Расширение чужого интерфейса (не молча):** в `IRecordCardDuoRun` (RecordCardFeature.cs) был
только `ProfileId`; без четырёх недостающих членов сборка невозможна — добавлены в интерфейс
(tools/player_trial/Features/RecordCardFeature.cs:162–176): `bool AttemptOpen { get; set; }`,
`TrialScore? LastScore { get; }`, `double CoverageSum { get; }`, `int CoverageCount { get; }`.
Единственный реализатор в рабочем коде — `DuoRunForward` (MainWindow.Card.cs:165–182) — дополнил
этими четырьмя пересылками; других реализаторов нет (в тестах карточки — пустой массив
`new IRecordCardDuoRun[0]`, RecordCardFeatureTests.cs:173). Карточка новые члены не зовёт —
поведение её не менялось.

**Изменено (замена строк ≈20 изменённых + ≈30 добавленных/удалённых):**

- `tools/player_trial/Features/HistoryFeature.cs` — снят алиас `using PlayerRun = ...` (бывшая
  строка 17); `IHistoryHost.DuoPlayers` — тип `IRecordCardDuoRun[]` (строка 79, док-комментарий
  77–78); параметр `AppendAttempt(bool, double, ...)` — `IRecordCardDuoRun` (строка 229). Тела
  перенесённых методов не менялись (доступы `run.X` прежние).
- `tools/player_trial/MainWindow.Advisor.cs:83` — явная реализация `IHistoryHost.DuoPlayers`
  возвращает `duoPlayersForward` — те же кешированные адаптеры, что у карточки (шаг 3 на месте);
  новых адаптеров не заведено. Было `=> duoPlayers` (сырой массив окна).
- `tools/player_trial/MainWindow.Journal.cs:217` — файл вне списка задания, но без него сборка
  невозможна: пересылка `AppendAttempt(bool, double, PlayerRun)` оборачивает игрока существующим
  адаптером `new DuoRunForward(run)` (новых адаптеров нет, класс из MainWindow.Card.cs). Имя
  параметра и сигнатура пересылки окна прежние.
- `tests/DanceLab.View.Tests/HistoryFeatureTests.cs` — снят алиас (бывшая строка 20); добавлена
  заглушка `StubHistoryDuoRun : IRecordCardDuoRun` с settable-свойствами (строки 121–133);
  `DuoPlayersValue` и явная реализация `DuoPlayers` — `IRecordCardDuoRun[]` (строки 97, 116);
  три места `new PlayerRun { ... }` в проверках заменены на `new StubHistoryDuoRun { ... }`
  (строки 253, 270–271). Имя теста `AppendAttempt_Duo_WritesPerPlayerRun` сохранено.

**Сборка:** `dotnet build ... -p:NuitrackNet=...` — успешно, ошибок **0**, предупреждений **0**.

**Тесты:** `dotnet test C:/work/dancelab-wt/archfix1/DanceLab.sln -p:NuitrackNet=...` одним
вызовом — все четыре проекта зелёные, упавших нет:
- DanceLab.View.Tests: пройдено **549** (было 504 до влива истории — тесты истории добавлены main), упало **0**;
- DanceLab.Core.Tests: пройдено **503**, пропущено 2, упало **0**;
- DanceLab.Capture.Tests: пройдено **57**, упало **0**;
- DanceLab.Voice.Tests: пройдено **9**, пропущено 1, упало **0**.

Неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал —
повтор не потребовался. Отклонение от списка файлов задания: одна строка в MainWindow.Journal.cs
(обоснование выше). Поведение не менялось: те же поля игрока читаются через пересылки адаптера,
набор адаптеров общий с карточкой, кеширован.

