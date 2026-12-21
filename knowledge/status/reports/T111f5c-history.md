# T111f5c-History. Вынос фичи: история попыток, рекомендации и советчик

## Ход работы

- 06:28 — начало. Создан отчётный файл. Читаю спеку и файлы области.
- 06:40 — инвентаризация завершена: 19 методов области (10 из Advisor.cs, 9 из Journal.cs),
  поля найдены в MainWindow.cs:1004-1061. Прозвонены все вызовы: пересылки нужны для
  AdvisorDebug, OnPreGameScreenShown, AdvisorOnSectionShown (конструктор окна), AdvisorOpenAndAsk,
  AdvisorFailNote, FindDanceRef, danceRefs, advisorEverOpened, advisorLast (PreGameRegression),
  HistoryPath, EnsureHistory, DeleteHistoryFile, TrackDurationSec, AppendAttemptsForAll,
  AppendAttempt, CatalogHistoryFields (карточка, медиа, профили, Startup, Capture, Play,
  UiRegression, GameShots). Пишу скрипт переноса в .pm.
- 06:52 — скрипт .pm/extract_history.cjs перенёс методы и поля в Features/HistoryFeature.cs;
  проверка сохранности строк: 307 уникальных непустых перенесённых строк, расхождений 0.
  Три правки после скрипта (одного класса допущенных отличий): переписаны lastScore/
  coverageSum/coverageCount в AppendAttempt (пропуск в карте), тип Catalog в IHistoryHost —
  List<RecordEntry> (поле danceRefsSource присваивает catalog), вид PreGameChrome дописан
  IHistoryView. Сборка решения: 0 ошибок, 0 предупреждений. Пишу тесты HistoryFeatureTests.
- 07:00 — тесты написаны (20 фактов); сборка 0/0. Первый прогон тестов: 2 падения в новых
  тестах — ошибки ожиданий (GenreName известного кода «LO» — «Локинг»; пятая часть seq по
  умолчанию «mLO5» даёт typeNo «5»), не переноса. Исправлены ожидания.
- 06:47 (мск) — финальный прогон: все проекты зелёные (см. Итог). Файлы задачи: только
  свои; чужие файлы (MainWindow.Input.cs, Regression/, Shots/, существующие тесты фич) не правлены.

## Итог

### Перенесено
- Новый файл `tools/player_trial/Features/HistoryFeature.cs` (601 строка): класс HistoryFeature,
  поверхности IHistoryView (5 членов) и IHistoryHost (22 члена), 11 полей области, вложенный
  класс AdvisorAskOutcome, 19 методов. Перенос — скриптом `.pm/extract_history.cjs` по строкам;
  проверка сохранности строк: каждая непустая строка перенесённых методов и полей (после
  нормализации допущенными отличиями: private → internal, host./view.) присутствует в новом
  файле ровно то же число раз — 307 уникальных непустых строк, расхождений 0.
- `tools/player_trial/MainWindow.Advisor.cs` (298 → 90 строк): все 10 методов файла переехали;
  остались свойство `historyFeature`, пересылки и явные реализации IHistoryHost.
- `tools/player_trial/MainWindow.Journal.cs` (396 → 221 строка): 9 методов истории переехали,
  8 пересылок на их месте; чужие методы файла (наблюдатели журнала, SayDebug и прочее) не тронуты.
- `tools/player_trial/MainWindow.cs`: на месте полей history, historyOwner, demoHistory —
  свойства-пересылки в одну строку (их комментарии сохранены); поля danceRefs, danceRefsSource,
  recommendations, recommendGen, advisorAskGen, advisorFallback, advisorEverOpened, advisorLast,
  вложенный класс AdvisorAskOutcome удалены (переехали); поле advisor осталось в окне строкой
  без изменений. Другие строки главного файла не тронуты.
- `tools/player_trial/PreGameChrome.Profiles.cs`: в строке класса дописан IHistoryView.
- GameChrome.History.cs не создавался: перенесённый код зовёт только preGame (PreGameChrome).

### Поверхности
- `IHistoryView` (реализует PreGameChrome): SetRecommendations (1 вызов), SetAdvice (4),
  SetHistory (2), SetSceneCheckOverTolerance (1), RecommendVisible (2).
- `IHistoryHost` (реализует MainWindow явно, файл MainWindow.Advisor.cs): AdvisorAutoEnabled (1),
  Advisor (5), Dispatcher (2), SayDebug (6), SceneSetupActive (1), AbandonSceneSetup (1),
  SceneCheckActive (2), SceneCheckDoneUntil (2), Catalog (3), ProfilesPath (1), Profiles (2),
  Track (1), UiMode (2), AttemptOpen (2), LastScore (1), CoverageSum (1), CoverageCount (1),
  DuoAttemptOn (1), DuoPlayers (2), TitleEntry (1), Opts (3), SpeedFactor (1).

### Пересылки (вызывающий код в чужих файлах не менялся)
- В MainWindow.Advisor.cs: AdvisorDebug, OnPreGameScreenShown, AdvisorOnSectionShown
  (зовёт конструктор окна: создание AdvisorClient и подписки), AdvisorOpenAndAsk,
  AdvisorFailNote, FindDanceRef, danceRefs, advisorEverOpened, advisorLast (зовёт
  Regression/PreGameRegression.cs).
- В MainWindow.Journal.cs: HistoryPath, EnsureHistory, TrackDurationSec, DeleteHistoryFile,
  AppendAttemptsForAll, AppendAttempt (оба), CatalogHistoryFields — зовут MainWindow.Card.cs,
  MainWindow.Media.cs, MainWindow.Profiles.cs, MainWindow.Startup.cs, MainWindow.Capture.cs,
  MainWindow.Play.cs, Regression/UiRegression.cs, Regression/PreGameRegression.cs, Shots/GameShots.cs.

### Поля (поле — пользователи вне области — решение)
- history — медиа (IMediaHost.History, чтение и запись), карточка (IRecordCardHost.History,
  чтение), проверки (чтение) → переехал (internal); на месте — свойство-пересылка get+set.
- historyOwner — медиа (чтение), проверки (запись) → переехал; пересылка get+set.
- demoHistory — медиа (чтение), MainWindow.Startup.cs (запись), проверки (запись) → переехал;
  пересылка get+set.
- danceRefs — проверки PreGameRegression (чтение) → переехал; пересылка-свойство в файле области.
- advisorEverOpened — проверки (чтение) → переехал; пересылка в файле области.
- advisorLast (тип AdvisorAskOutcome) — проверки (чтение и запись null) → переехал; пересылка
  get+set в файле области; класс переехал в фичу internal.
- danceRefsSource, recommendations, recommendGen, advisorAskGen, advisorFallback — только своей
  области → переехали, строки в MainWindow.cs удалены вместе с собственными комментариями.
- advisor — создаётся конструктором окна, останавливается в Capture, читается регрессией →
  остался в окне строкой без изменений; фича — через IHistoryHost.Advisor.

### Имущество входа и конструктора окна (не тронуто, перечислено по брифу)
- В MainWindow.Input.cs регистраций действий таблицы и мостов Legacy… этой области нет
  (проверено поиском: только не относящиеся строки).
- В конструкторе окна: `advisor = new AdvisorClient(RepoRoot(), AdvisorDebug)`,
  `preGame.RecommendSectionShown += AdvisorOnSectionShown`,
  `preGame.ScreenShown += OnPreGameScreenShown`,
  `preGame.RecommendationOpened += seq => OpenRecord(ResolveTake(seq))` — не тронуты.
  Остановка модели при закрытии окна — MainWindow.Capture.cs:571-572 (`advisor?.StopNow()`,
  `advisor?.Dispose()`) — не тронута.

### Тесты
- Новый `tests/DanceLab.View.Tests/HistoryFeatureTests.cs` — 20 фактов: запись попытки в файл
  истории во временном каталоге (4: сольная, без попытки в ходу, короче/дольше трети танца,
  вдвоём по PlayerRun), чтение истории (3: чтение и однократность, смена владельца, демо-история),
  удаление файла истории (2: удаление и отсутствие, ошибка — отладочная печать), пересчёт
  рекомендаций (1), названия карточки танца (2: DanceRefCardTitle, CatalogHistoryFields из
  каталога и из имени seq), AppendAttemptsForAll (1), демо-история не пишется (1), переходы
  экранов до игры (2), ранние возвраты советчика (1), примечание отказа модели (1), отладка
  через Dispatcher (1). Без окна не проверяются (модель по сети и таймеры): AdvisorAskAsync,
  AdvisorOpenAndAsk после ранних возвратов, AdvisorOnSectionShown при включённом авто-советчике.
- Существующие тесты фич (ProfilesFeatureTests, RecordCardFeatureTests, MediaFeatureTests,
  AttemptFeatureTests) не менялись.

### Проверка
- Сборка: `dotnet build C:/work/dancelab-wt/feat-history/DanceLab.sln` — 0 ошибок,
  0 предупреждений.
- Тесты: `dotnet test C:/work/dancelab-wt/feat-history/DanceLab.sln` (одним вызовом):
  DanceLab.View.Tests — 524 пройдено, 0 упало; DanceLab.Core.Tests — 503 пройдено,
  2 пропущено (владельческие фикстуры без данных, были до задачи); DanceLab.Capture.Tests —
  57 пройдено; DanceLab.Voice.Tests — 9 пройдено, 1 пропущено. Итого 1093 пройдено,
  0 упало, 3 пропущено. Нестабильный GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement
  не падал ни в одном прогоне. Регрессии с окном не запускались (по брифу).

### Отклонения от брифа
- Нет. Три правки сразу после скрипта — того же класса допущенных отличий (host.-переписывания,
  тип члена поверхности): переписаны lastScore/coverageSum/coverageCount в AppendAttempt
  (пропуск в карте скрипта, найден сборкой); IHistoryHost.Catalog объявлен List<RecordEntry>
  (перенесённый код присваивает catalog полю danceRefsSource типа List<RecordEntry>).
