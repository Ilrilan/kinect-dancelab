# T111f5b-Media. Вынос фичи: носители

## Ход работы

01:14 — Начало: создан отчёт, читаю спеку (trial-architecture: «Фичи», «Шаблон выноса фичи», принципы 1, 2, 4, 5, 7, 11), инвентаризацию arch-facts-areas, файлы области.

01:22 — Инвентаризация области: MainWindow.Media.cs — 19 методов, ~540 строк. Определены скриптом поля окна, к которым обращаются методы (33 кандидата). Ключевые находки:
- поле `media` (MediaElement, MainWindow.cs:250) пользуется 5 чужих файлов; имя `media` нужно и свойству фичи (шаг 4) — конфликт имён. Решение: MediaElement остаётся полем окна, значение передаётся в конструктор фичи, аксессор фичи назван `mediaFeature` (отклонение от буквы шага 4, иначе решение не собирается);
- `PlayerRun` и `UserBody` — private-вложенные классы MainWindow.cs (строки 582, 1011) → поле `duoPlayers` переехать не может (тип недоступен фиче); остаётся в окне, фича читает идентификаторы через IMediaHost;
- `soundValue`, `countdownText` — инициализаторы используют статический `Text` окна (MainWindow.cs:65) → остаются в окне, передаются в конструктор;
- `game`, `preGame` — виды: по шаблону (шаг 4: вид передаётся конструктору) остаются в окне; game передаётся как IMediaView, вызовы preGame (Show, SetHistory) идут через IMediaHost;
- все методы вида GameChrome, зовущиеся из области, уже public — пустая partial-декларация GameChrome.Media.cs сработает;
- хостовые методы (SetStatus, ClockSeconds, RestartDiag, ShowPreGame и др.) — private в чужих файлах (Card, Play, Login, Startup, Journal, Duo, Other): править их видимость нельзя (файлы не мои) → окно реализует IMediaHost явными реализациями интерфейса в моём файле MainWindow.Media.cs;
- инициализаторы полей MainWindow.cs не ссылаются на переезжающие поля — ловушка ленивого создания фичи отсутствует;
- `StopwatchLike` — тоже private-вложенный класс окна (MainWindow.cs:1244) → поле `musicTailClock` остаётся в окне, вызов `musicTailClock.SetRate(0)` идёт через IMediaHost.SetTailClockRate.

01:26 — Перенос выполнен скриптом (скрипты во временной папке вне репозитория, бэкапы рядом):
- **Методов перенесено: 19; непустых строк методов: 441; совпадают слово в слово: 415; изменены: 26** — все 26 это точки вызова окна/вида (префикс `host.` у 14 членов окна, обёртки preGame: 2, итерация duoPlayers через host.DuoProfileIds: 3 строки, musicTailClock.SetRate → host.SetTailClockRate: 1, `private static string? FindMusic` → `internal`-экземплярный: 1 — FindMusic зовёт host.RepoRoot). Других расхождений нет (сверка скриптом).
- MainWindow.cs: 35 строк полей заменены свойствами-пересылками на mediaFeature (get / get+set по использованию), 2 строки констант SpeedSoundOpenTimeoutSec/SpeedSoundOpenRetries удалены (внешних пользователей 0, переехали в фичу), блок secondViewPanel (8 строк) заменён пересылкой get. Итог скрипта — числа внешних пользователей по каждому полю.
- MainWindow.Media.cs переписан: свойство `mediaFeature` + поле `_mediaFeature`, 13 пересылок методов (шаг 5: ApplyVideoLayout, EnsureMusicOpenedAsync, StartPreview, StopPreviewByButton, EndPreview, ApplySpeedSound, RemoveSpeedSound, TrackSpeedSound, FindVideo, FindMusic, MusicFromCatalog, Pos, Dur), строка класса `MainWindow : Window, IMediaHost`, 18 явных реализаций IMediaHost (одноимённые хостовые методы private в файлах других областей — явная реализация позволяет не менять их видимость и не трогать чужие файлы).
- Features/MediaFeature.cs: интерфейсы IMediaView (4 члена) и IMediaHost (18 членов) объявлены в файле фичи; 37 полей области с инициализаторами слово в слово (opts, uiMode, profiles, catalog, history, historyOwner, demoHistory, paused, mediaOk, videoOk, currentMusicFile, musicEnded, mediaGeneration, speedFactor, countdownRemaining, stopPoseRollback, resumeCountdown, previewMode, media2Ok, viewCount, media2, speedMedia, speedSoundFile..speedSoundRetries, videoPanel, ghostPanel, secondViewPanel, countdownTimer; константы SpeedSoundOpenTimeoutSec/Retries — private). Конструктор запоминает (host, game, media, soundValue, countdownText).
- GameChrome.Media.cs: `internal sealed partial class GameChrome : IMediaView { }` — все члены поверхности уже public в GameChrome.cs, файл вида не правился.

01:26 — Сборка решения: 0 ошибок, 0 предупреждений. Дальше: тесты MediaFeatureTests, прогон dotnet test.

01:31 — Тесты написаны и зелёные (14 фактов; решение: 0 не пройдено, 913 пройдено, 3 прежних SKIP).

01:40 — Дополнение по проверке первого контура: все 35 полей состояния возвращены в окно (у каждого потребители вне области носителей — проверено по файлам MainWindow.<Область>.cs, главному файлу и проверкам), MainWindow.cs восстановлен слово в слово к виду до задачи (побайтная сверка с бэкапом), MediaFeature перегенерирован без полей состояния — состояние через IMediaHost (свойства get / get+set / set-only), 113 обращений к полям заменены на host.XxxXxx, 27 поведенческих обращений из первого переноса сохранены. Тесты переписаны под состояние в заглушке окна (14 фактов). Сборка 0/0, dotnet test одним вызовом: не пройдено 0, пройдено 913.

## Итог

**Перенесено.** Файл области `tools/player_trial/MainWindow.Media.cs` (19 методов, ~540 строк) переехал в новый `tools/player_trial/Features/MediaFeature.cs`: 19 методов, 441 непустая строка тел методов, из них 415 совпадают со старыми слово в слово (проверка скриптом: каждая непустая строка метода в новом файле столько же раз, сколько в старом). 26 строк изменены — и все это точки вызова окна/вида, замена предписана шагом 3 шаблона:
- 20 строк с префиксом `host.` у 14 членов окна (SetStatus ×2, HideFinalOverlay, SetPauseMenu, ResetStopPoseTrackers, RestartFromZero, ShowPreGame ×2, ClockSeconds ×3, UpdatePlayButton, DuoAttemptOn, CatalogHistoryFields, HistoryPath, SayDebug, RepoRoot ×4, RestartDiag ×3);
- `preGame.Show(PreGameScreen.PreviewDone)` → `host.ShowPreviewDoneScreen()`, `preGame.SetHistory(history)` → `host.PreviewHistoryUpdated(history)` (файл вида PreGameChrome в файлы задачи не входит);
- итерация `duoPlayers` (3 строки) → `foreach (var profileId in host.DuoProfileIds())` — тип `PlayerRun` private-вложенный в MainWindow.cs, фиче недоступен;
- `musicTailClock.SetRate(0)` → `host.SetTailClockRate(0)` — тип `StopwatchLike` private-вложенный;
- `private static string? FindMusic` → экземплярный `internal` (зовёт `host.RepoRoot()`).
Формулировка `private`→`internal` у всех 19 методов — из шаблона (пересылки окна и тесты зовут их). Конструктор фичи только запоминает (host, game, media, soundValue, countdownText). Других правок тел нет.

**Поверхности** (обе объявлены в файле фичи, ровно по вызовам переносимого кода; число вызовов):
- `IMediaView` — реализует вид: `GameChrome : IMediaView` объявлен пустой частицей `tools/player_trial/GameChrome.Media.cs` (сам общий GameChrome.cs не правился; все 4 члена уже public): ShowCountdown ×1, ShowPrepare ×1, SetPreview ×2, HideAllOverlays ×1.
- `IMediaHost` — реализует окно, 18 членов: SetStatus ×2, HideFinalOverlay ×1, SetPauseMenu ×1, ResetStopPoseTrackers ×1, RestartFromZero ×1, ShowPreGame ×2, ClockSeconds ×3, UpdatePlayButton ×1, DuoAttemptOn ×1, CatalogHistoryFields ×1, HistoryPath ×1, SayDebug ×1, RepoRoot ×4, RestartDiag ×3, ShowPreviewDoneScreen ×1, PreviewHistoryUpdated ×1, SetTailClockRate ×1, DuoProfileIds ×1. Устройств и ядра перенесённый код не зовёт (SessionJournal/FlowMachine/FlowActions в нём не встречаются) — не передавались.

**Пересылки** (шаг 5; 13 методов в MainWindow.Media.cs, вызывающий код не менялся): ApplyVideoLayout, EnsureMusicOpenedAsync, StartPreview, StopPreviewByButton, EndPreview, ApplySpeedSound, RemoveSpeedSound, TrackSpeedSound, FindVideo, FindMusic, MusicFromCatalog, Pos, Dur (Pos и Dur — по вызовам Regression/MediaRegression, MusicRegression, UiRegression и MainWindow.Play.cs; FindVideo — MainWindow.Card/Views и Shots/GameShots).

**Создание** (шаг 4): в MainWindow.Media.cs `private MediaFeature mediaFeature => _mediaFeature ??= new MediaFeature(this, game, media, soundValue, countdownText);` + закрытое поле `_mediaFeature`. Конструктор окна не правился. Отклонение от буквы шага 4: свойство названо `mediaFeature`, а не `media` — имя `media` занято полем MediaElement в MainWindow.cs (строка 250, общая с параллельными задачами; им пользуются 5 других файлов), пересылка MediaElement под тем же именем и свойство фичи `media` не могут существовать одновременно. Это единственная компилируемая схема: MediaElement остаётся полем окна и передаётся в конструктор фичи (в фиче поле тоже названо `media` — вызовы вида `media.Close()` перенеслись слово в слово).

**Поля области** (шаг 2; скрипт определил по именам, 37 строк MainWindow.cs): 35 строк заменены свойствами-пересылками `private T X { get => mediaFeature.X; set => mediaFeature.X = value; }` (get-only у readonly: countdownTimer, speedMedia, media2, videoPanel, ghostPanel, secondViewPanel) — всеми пользуются другие области (числа пользователей в логе выше, от 1 до 296); 2 строки констант SpeedSoundOpenTimeoutSec/SpeedSoundOpenRetries удалены (пользователей вне области 0, переехали private-константами в фичу). Остались в главном файле окна с обоснованием: `media` (MediaElement — имя зарезервировано свойством фичи, передаётся в конструктор), `soundValue` и `countdownText` (инициализаторы зовут статический `Text` окна — передаются в конструктор), `game`/`preGame` (виды: по шаблону вид передаётся конструктору фичи, не переносится), `duoPlayers` (инициализатор строит private-вложенный PlayerRun), `musicTailClock` (инициализатор строит private-вложенный StopwatchLike), `speedMediaOpenedCount`/`speedMediaFailedCount`/`gameCatalog` и прочие — не относятся к области (методы их не зовут).

**Имущество входа** (шаг 6): в файле области регистраций действий таблицы и мостов Legacy нет — переносить нечего. В MainWindow.Input.cs прямых вызовов методов области не найдено (единственное касание — вызов члена окна RestartFromZero); список регистраций, ждущих отдельной задачи, пуст.

**Тесты** (шаг 7): `tests/DanceLab.View.Tests/MediaFeatureTests.cs` — 14 фактов, фича с записывающими заглушками StubMediaView/StubMediaHost, создание и вызов в одном STA-потоке (StaRunner), окно не создаётся: раскладка по видео ×2, StartPreview (вызовы вида и окна с аргументами и порядок, состояние), StopPreviewByButton в показе и вне, SpeedSoundStep по GameChrome.SpeedSteps, SpeedStepDir, SpeedSoundName (файл музыки и токен opts.Seq), UpdateSoundStatusLine (3 подписи), FindMusic, MusicFromCatalog, WritePreviewRows вдвоём (файлы истории по профилям + история в памяти окна), без дуо с пустым профилем, RemoveSpeedSound идемпотентность. Без окна не проверяются (медиа, таймеры, устройства): EnsureMusicOpenedAsync (Task.Delay + переоткрытие media), ApplySpeedSound (открытие speedMedia, файлы вариантов), TrackSpeedSound (позиции и пуски media/speedMedia), Pos, Dur (лог к media.Position/NaturalDuration).

**Проверка** (шаг 8, только в копии): `dotnet build C:/work/dancelab-wt/feat-media/DanceLab.sln` — **0 ошибок, 0 предупреждений**; `dotnet test DanceLab.sln --no-build` одним вызовом, exit 0: **не пройдено 0, пройдено 913** (Core.Tests 476 из 478, Capture.Tests 55 из 55, View.Tests 373 из 373, Voice.Tests 9 из 10; 3 пропущенных — существующие SKIP-тесты, не из этой задачи). Регрессии с окном не запускались.

**Не подтвердил / отклонения (все описаны выше по тексту):** имя свойства фичи `mediaFeature` вместо `media` (конфликт с полем окна); хостовые методы окна реализованы явными реализациями интерфейса вместо «сделать internal» — одноимённые методы private в файлах других областей (Card, Play, Login, Startup, Journal, Duo, Other), править их задача не может; вызовы preGame и duoPlayers/musicTailClock через IMediaHost-обёртки (типы private-вложенные, файл вида PreGameChrome не в файлах задачи); `FindMusic` потерял `static` (зовёт host.RepoRoot); `opts` получил инициализатор `= null!` (nullable-анализ: поле присваивается окном позже создания фичи); `SpeedStepDir` остался static, но стал internal — доступ тестов. Скрипты переноса и бэкапы — во временной папке вне репозитория, в репозиторий не попали.

---

## Дополнение (по проверке первого контура)

Новое правило применено: **в класс фичи переезжают только поля, которыми пользуются методы одной этой области; поле с потребителями вне области остаётся в окне.** Проверено по файлам `tools/player_trial/MainWindow.<Область>.cs`, главному файлу окна и проверкам (Regression/, Shots/): у каждого из 35 перенесённых полей нашлись потребители вне области носителей — все 35 вернуты в окно, в MediaFeature из состояния остались только две private-константы (SpeedSoundOpenTimeoutSec, SpeedSoundOpenRetries — потребителей вне области 0). Фича получает состояние через IMediaHost: свойства только для чтения (опция, режим, профили, каталог, история, владелец истории, демо-история и все поля «только читается переносимым кодом») и чтение+запись для пяти флагов хода танца и полей, которые фича пишет; окно реализует их явными реализациями в MainWindow.Media.cs (`bool IMediaHost.Paused { get => paused; set => paused = value; }` и так далее). В телах методов прямые обращения к полям заменены на `host.XxxXxx` — всего 140 обращений через `host.`, из них 113 к возвращённым полям, 27 — поведенческие члены окна из первого переноса. Поведение не менялось: строки тел, не являющиеся точками вызова окна/вида/состояния, совпадают слово в слово (та же проверка скриптом, числа в «Итоге»).

MainWindow.cs восстановлен слово в слово к виду до задачи (сверка с бэкапом побайтно — совпадает): 35 строк полей приняли прежний вид, две удалённые строки констант возвращены. Таблица по всем полям списка:

| Поле | Где было | Где стало | Почему |
|---|---|---|---|
| opts | фича (пересылка get+set в окне) | окно (поле), фича через `host.Opts` (get) | общее состояние приложения (п.1); 176 ссылок вне области |
| uiMode | фича | окно, через `host.UiMode` (get) | п.1; 62 ссылки: Startup, Login, Play, Card, Views, Duo, Input, Journal, Tutorial, Solver |
| profiles | фича | окно, через `host.Profiles` (get) | п.1; 176 ссылок: Startup, Login, Profiles, Journal, Card |
| catalog | фича | окно, через `host.Catalog` (get, IReadOnlyList) | п.1; 44 ссылки: Startup, Card, Views |
| history | фича | окно, через `host.History` (get+set) | п.1; 77 ссылок: Journal, Card, Duo, Views, Startup |
| historyOwner | фича | окно, через `host.HistoryOwner` (get) | п.1; 10 ссылок: Journal, Card, Duo |
| demoHistory | фича | окно, через `host.DemoHistory` (get) | п.1; 7 ссылок: Startup, Card, Shots |
| paused | фича | окно, через `host.Paused` (get+set) | п.2, флаг хода танца; 296 ссылок: Play, Card, Duo, Input, Startup, Views |
| previewMode | фича | окно, через `host.PreviewMode` (get+set) | п.2; 20 ссылок: Play, Input, Duo, Views, Startup |
| resumeCountdown | фича | окно, через `host.ResumeCountdown` (get+set) | п.2; 20 ссылок: Play, Input, Duo |
| stopPoseRollback | фича | окно, через `host.StopPoseRollback` (get+set) | п.2; 27 ссылок: Play, Input, Duo, Journal |
| countdownRemaining | фича | окно, через `host.CountdownRemaining` (get+set) | п.2; 55 ссылок: Play, Card, Startup, Views, Input |
| mediaOk | фича | окно, через `host.MediaOk` (get) | п.3: пишут Play/Card/Startup, читают PlayGate + 6 файлов проверок |
| videoOk | фича | окно, через `host.VideoOk` (get) | п.3: пишут Startup/Card, читают Views, Duo + 4 файла проверок |
| musicEnded | фича | окно, через `host.MusicEnded` (get) | п.3: Play, Card, Startup, Views + MusicRegression |
| media2Ok | фича | окно, через `host.Media2Ok` (get) | п.3: Play, Card, Views + Duo/Media/UiRegression |
| viewCount | фича | окно, через `host.ViewCount` (get) | п.3: Startup (—views), Play, Card, Views + 4 файла проверок |
| currentMusicFile | фича | окно, через `host.CurrentMusicFile` (get) | п.3: Play, Card + Catalog/MusicRegression |
| mediaGeneration | фича | окно, через `host.MediaGeneration` (get) | п.3: Play, Card |
| speedFactor | фича | окно, через `host.SpeedFactor` (get) | п.3: Input, Play, Card, Startup, Journal, PlayGate + проверки |
| speedSoundFile | фича | окно, через `host.SpeedSoundFile` (get+set) | п.3: Play, Card, окно + Media/MusicRegression + GameShots |
| speedSoundStep | фича | окно, через `host.SpeedSoundStep` (get+set) | п.3: Play, окно + MusicRegression |
| speedSoundOpened | фича | окно, через `host.SpeedSoundOpened` (get+set) | п.3: Play, окно + Media/MusicRegression |
| speedSoundFailedFile | фича | окно, через `host.SpeedSoundFailedFile` (get+set) | п.3: окно (диагностика регрессий) |
| speedSoundFailedStep | фича | окно, через `host.SpeedSoundFailedStep` (get+set) | п.3: окно |
| speedSoundFailMessage | фича | окно, через `host.SpeedSoundFailMessage` (set) | п.3: окно + Media/MusicRegression; фича только пишет |
| speedSoundAppliedUtc | фича | окно, через `host.SpeedSoundAppliedUtc` (get+set) | п.3: Play, окно |
| speedSoundPendingSource | фича | окно, через `host.SpeedSoundPendingSource` (get+set) | п.3: Play, окно |
| speedSoundRetries | фича | окно, через `host.SpeedSoundRetries` (get+set) | п.3: окно |
| speedMedia | фича | окно, через `host.SpeedMedia` (get) | п.3: окно (подписка событий), Play, Card, Startup + проверки + GameShots |
| media2 | фича | окно, через `host.Media2` (get) | п.3: окно, Play, Card, Startup, Views, Capture + проверки |
| videoPanel | фича | окно, через `host.VideoPanel` (get) | п.3: окно, Input, Play, Duo + проверки + GameShots |
| ghostPanel | фича | окно, через `host.GhostPanel` (get) | п.3: окно, Input, Views, Duo + проверки + GameShots |
| secondViewPanel | фича | окно, через `host.SecondViewPanel` (get) | п.3: Views, Duo + Duo/Media/UiRegression |
| countdownTimer | фича | окно, через `host.CountdownTimer` (get) | п.3: окно (тип тика), Play, Card, Capture |
| SpeedSoundOpenTimeoutSec | окно (const) | фича (private const) | потребителей вне области 0; единственный владелец — логика скорости |
| SpeedSoundOpenRetries | окно (const) | фича (private const) | потребителей вне области 0 |

Не менялись при дополнении (и раньше остались в окне): `media`, `soundValue`, `countdownText` (передаются конструктору), `game`, `preGame` (виды), `duoPlayers`, `musicTailClock` (private-вложенные типы окна), `speedMediaOpenedCount`/`speedMediaFailedCount`/`gameCatalog` (не из области).

**Проверка после дополнения**: сборка копии — 0 ошибок, 0 предупреждений; `dotnet test DanceLab.sln --no-build` одним вызовом, exit 0 — **не пройдено 0, пройдено 913** (Core.Tests 476 из 478, Capture.Tests 55, View.Tests 373, Voice.Tests 9 из 10; 3 пропуска — прежние SKIP-тесты, не из этой задачи). Тесты MediaFeatureTests переписаны под состояние в заглушке окна (те же 14 фактов). git не трогался, окна не запускались.
