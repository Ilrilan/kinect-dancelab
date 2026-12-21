# T111f5b-RecordCard. Вынос фичи: карточка записи и каталог

## Ход работы

00:55 — Начал: прочёл бриф, создал отчёт. Читаю спеку (раздел «Фичи», шаблон выноса, принципы 1, 2, 4, 5, 7, 11) и инвентаризацию arch-facts-areas.md.

01:00 — Собрал факты: текущий MainWindow.Card.cs — 12 методов (SetStatus, OpenRecord, TakesOf, TakeKey, ResolveTake, StartFromCard, PreviewOfferWanted, BackToLibrary, LoadRecord, TitleEntry, GameTrackTitle, OnSpeedChanged); декларации всех полей — в MainWindow.cs; внешние вызывающие методов и полей определены grep'ом. Установил, что перенесённый код зовёт два вида: preGame (SetRecord, SetTakes, Show, SetSpeed) и game (SetTrack, SetPreview, SetSpeed, HideAllOverlays) — единого набора членов у видов нет.

01:05–01:20 — Скрипт переноса (Node, вне репозитория): методы и поля переехали в Features/RecordCardFeature.cs слово в слово, MainWindow.Card.cs переписан на пересылки + явные реализации IRecordCardHost, в MainWindow.cs заменены только строки полей области. Проверка сохранности строк: 12/12 методов — каждая непустая строка есть столько же раз.

01:20–01:30 — Доводка сборки: полям и пересылаемым методам фичи нужен internal (окно зовёт их через пересылки); ghostLen остался в окне (struct, мутируется в MainWindow.Play.cs:329–330 — пересылка-свойство дала бы CS1612); часы и игроки пары остались в окне (закрытые вложенные типы StopwatchLike/PlayerRun) — в MainWindow.Card.cs добавлены адаптеры ClockForward/DuoRunForward. Сборка решения: 0 ошибок, 0 предупреждений.

01:30–01:40 — Тесты RecordCardFeatureTests.cs: 12 фактов на подставных поверхностях (действия и снятие показаний — в STA-потоке, WPF-элементы фичи требуют STA). Тесты решения одним вызовом: Core 471/471 (+1 пропуск — был до задачи), Capture 55/55, View 343/343 — 0 отказов. Отчёт дописан.

## Итог

Сделано (в копии C:\work\dancelab-wt\feat-card):

- **Features/RecordCardFeature.cs** (новый, 678 строк): фича RecordCardFeature; перенесено 12 методов (333 строки файла области) и 42 поля области; поверхности объявлены в этом же файле.
- **MainWindow.Card.cs** (128 строк вместо 459): свойство `recordCard` с полем `_recordCard`, 10 пересылок в одну строку, явные реализации IRecordCardHost к существующим членам окна, адаптеры ClockForward (Restart/SetRate к полям fallbackClock/musicTailClock) и DuoRunForward (ProfileId к PlayerRun). Конструктор окна не правился.
- **MainWindow.cs**: заменены только строки 42 полей области — 40 пересылок-свойств (`private T X { get => recordCard.X; ... }` или `=> recordCard.X;` для readonly), 2 удалены целиком (takeSelection, gameCatalog — зовёт только область карточки). Док-комментарии полей переехали вместе с полями.
- **PreGameChrome.Card.cs**: в строке класса дописан `: IRecordCardView` (28-я строка, больше файл не менялся).
- **GameChrome.RecordCard.cs** (новый, 10 строк): частица `internal sealed partial class GameChrome : IRecordCardGameView { }`.
- **GameChrome.cs**: одна правка — слово `partial` в строке класса (284). Бриф считает класс уже partial; в копии на текущем коммите это не так, а частица из шаблона без partial не собирается (CS0260). Других правок файла нет.
- **tests/DanceLab.View.Tests/RecordCardFeatureTests.cs** (новый, 326 строк): 12 фактов без окна, заглушки StubView/StubGameView/StubHost/StubClock записывают вызовы; действия и снятие показаний в STA (StaRunner).

Перенос методов: 12 методов, проверка сохранности строк — каждая непустая строка каждого перенесённого метода есть в новом файле ровно столько же раз: 12/12 (скрипт, счёт по trimmed-строкам).

Пересылки в MainWindow.Card.cs (зовут чужие области и проверки): SetStatus, OpenRecord, TakesOf, ResolveTake, StartFromCard, BackToLibrary, LoadRecord, TitleEntry, OnSpeedChanged, GameTrackTitle (static, зовётся из MainWindow.Input.cs и журнала). TakeKey и PreviewOfferWanted остались в фиче без пересылок — внешних вызывающих нет.

Поверхности (обе объявлены в файле фичи; члены — ровно те, что перенесённый код зовёт сегодня):

- `IRecordCardView` (4 члена; реализует PreGameChrome — SetRecord, SetTakes, Show, SetSpeed; все уже были public);
- `IRecordCardGameView` (4 члена; реализует GameChrome через частицу — SetTrack, SetPreview, SetSpeed, HideAllOverlays);
- `IRecordCardHost` — 27 методов (EnsureHistory, PopulateAngles, UpdateCardViewCamera, UpdatePlayButton, ShowPreGame, StartAttempt, ClockSeconds, AppendAttemptsForAll, ResetStartGateHold, SetPauseMenu, ClosePauseCameraScreens, ResetStopPoseTrackers, HideFinalOverlay, RecomputeStopPoseIntervals, ApplySecondViewSource, ApplyVideoLayout, RestartFromZero, EnsureMusicOpenedAsync, ApplySpeedSound, RemoveSpeedSound, FindVideo, FindMusic, MusicFromCatalog, LoadCamRoot, RepoRoot, DuoAttemptOn, HistoryPath) и 14 членов-свойств (Status, SpeedValue, Opts, Catalog, Scorer, LastScore, AttemptOpen, CoverageSum, CoverageCount, LastScoredT, GhostLen, FallbackClock, MusicTailClock, DuoPlayers). Реализован окном явными реализациями в MainWindow.Card.cs; члены окна не открывались (файлы чужих областей не правились).

Поля области (42 перенесено): cardSeq, takeSelection (удалено из окна), catalog→host-поверхность (см. ниже), gameCatalog (удалено), speedFactor, previewOfferShownSeq, secondViewCorrections, currentVideoFile2, currentVideoFile, viewCount, referenceGroundShift, history, track, camTracks, follower, trialParams, ghostLen→поверхность (см. ниже), currentMusicFile, musicEnded, mediaGeneration, lastVideoSeconds, stopPoseRollback, resumeCountdown, startGate, previewMode, speedSlider, countdownTimer, media, media2, speedMedia, ghost, secondGhost, zoneGhostLeft, zoneGhostRight, paused, mediaOk, videoOk, media2Ok, speedSoundFile, currentCamera, viewCamera, uiMode, restartClockGuardUtc. В окне осталось 9 полей области: status и speedValue (инициализаторы читают статическую кисть Text окна), opts и catalog (значение даёт окно: конструктор и RecordCatalog.Load при старте; фича читает/пишет через IRecordCardHost — это же состояние-заготовка тестов), duoPlayers, fallbackClock, musicTailClock (закрытые вложенные типы PlayerRun/StopwatchLike окна — фича зовёт их через IRecordCardDuoRun/IRecordCardClock и адаптеры в MainWindow.Card.cs), game и preGame (экземпляры видов, передаются в конструктор фичи как поверхности — пункт 4 брифа). Плюс 6 свойств окна над soloBody (scorer, lastScore, attemptOpen, coverageSum, coverageCount, lastScoredT) — остались в окне, фича через host.

Регистрации таблицы (пункт 6): в файле области регистраций нет. Остались в MainWindow.Input.cs до отдельной задачи (зовут область карточки): OpenRecord (строка 747), StartFromCard (755), BackToLibrary (799); StepSpeedVoice живёт в MainWindow.Input.cs:827 и зовётся оттуда же (761, 764) — это члены чужого файла, задача их не трогала.

Тесты (12 фактов): OpenRecord — показ карточки и вызовы вида с аргументами (SetRecord/SetTakes/Show Record/SetSpeed 1.0) + EnsureHistory/UpdateCardViewCamera, игровой вид не тронут; OpenRecord по чужому Seq — ничего; ResolveTake — помнит выбранное исполнение связки (поведенческое доказательство takeSelection) и возвращает запрошенный Seq без выбора; TakesOf — полный танец один сам; TakesOf — связка того же стиля/класса/номера, порядок по танцору; StartFromCard первый — экран предложения (PreviewOffer), opts.Seq = cardSeq, SetTrack «LO · базовый · mLO5», RemoveSpeedSound/RestartFromZero; StartFromCard второй — сразу ShowPreGame+StartAttempt (доказательство previewOfferShownSeq); BackToLibrary — AppendAttemptsForAll(done:false, sec:ClockSeconds), ResetStartGateHold, SetPauseMenu(false), ClosePauseCameraScreens, HideAllOverlays, UpdatePlayButton, Show Menu, ShowPreGame(true), часы не тронуты; OnSpeedChanged — speedValue «x1.0», SetSpeed на оба вида, SetRate резервных часов, RecomputeStopPoseIntervals, ApplySpeedSound; SetStatus — Text и ToolTip; GameTrackTitle — отладочная форма из имени.

Прогон: `dotnet build C:/work/dancelab-wt/feat-card/DanceLab.sln -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений; `dotnet test C:/work/dancelab-wt/feat-card/DanceLab.sln --no-build -p:NuitrackNet=...` — DanceLab.Core.Tests 471 пройдено / 0 отказов (1 пропуск — PointingRayTests, был до задачи), DanceLab.Capture.Tests 55/0, DanceLab.View.Tests 343/0 (включая 12 новых фактов). Регрессии с окном не запускались (запрещены брифом).

Отклонения от буквы брифа (каждое — из-за противоречия в исходных данных, поведение игры не менялось):

1. Поля и пересылаемые методы фичи объявлены `internal`, а не `private` (42 поля + 10 методов): пересылки окна обязаны звать recordCard.X — без widening CS0122. Дух пункта 3 («члены, которых не хватает, — сделать открытыми (internal)») применён к членам фичи.
2. GameChrome.cs — добавлено одно слово `partial` в строку класса: бриф утверждает «класс GameChrome уже partial», в копии это не так (internal sealed class), а предписанная частица GameChrome.RecordCard.cs без partial не собирается.
3. Вторая поверхность вида названа `IRecordCardGameView`, а не IRecordCardView: единый интерфейс не реализуем обоими видами — SetRecord/SetTakes/Show есть только у PreGameChrome, SetTrack/SetPreview/HideAllOverlays только у GameChrome, общие только SetSpeed (проверено grep'ом по PreGameChrome*.cs и GameChrome.cs). Частица GameChrome.RecordCard.cs из брифа сохранена.
4. host-члены не «сделаны internal» в чужих файлах окна (это сломало бы правило «только свои файлы»): окно реализует IRecordCardHost явными реализациями в своём файле, пересылая к прежним private-членам; доступность членов окна не менялась.

Не подтвердил:

- Поведение в игре (регрессии pregame/duo/ui/catalog с окном) — не запускались по запрету брифа; совпадение поведения подтверждено только сборкой, безоконными тестами и пословным переносом с проверкой строк.
- `git`-состояние копии не проверял и не трогал (запрещено).

## Дополнение (владельцы полей)

Правка первого контура по исправленному пункту 2 шаблона (спека «Шаблон выноса фичи»): в классе фичи остаются только поля, которыми пользуются методы одной области карточки; поля двух и разных областей возвращены в окно строками без изменений, фича читает и пишет их через IRecordCardHost. Таблица построена по коммиту af051cb (`git show`, только чтение): использование поля считалось в частичных файлах окна (MainWindow.cs, MainWindow.<Область>.cs, Regression/, Shots/), строки-объявления и хвостовые комментарии не считались. «cs» в колонке пользователей — MainWindow.cs (конструктор, ApplyStartup и прочее главного файла).

| поле | кто читает/пишет кроме Card.cs (af051cb) | решение | где теперь |
| --- | --- | --- | --- |
| takeSelection | — (только Card.cs) | фича | поле фичи |
| gameCatalog | — (только Card.cs) | фича | поле фичи |
| cardSeq | Views, CatalogRegression, PreGameRegression | окно | поле окна, host CardSeq (ч+п) |
| speedFactor | Startup, Input, Journal, Media, Play, PlayGate, cs, PreGameRegression, UiRegression | окно | поле окна, host SpeedFactor (ч+п) |
| previewOfferShownSeq | UiRegression | окно | поле окна, host PreviewOfferShownSeq (ч+п) |
| secondViewCorrections | Views (пишут), DuoRegression, MediaRegression | окно | поле окна, host SecondViewCorrections (ч+п) |
| currentVideoFile2 | Views, DuoRegression, MediaRegression, UiRegression, cs | окно | поле окна, host CurrentVideoFile2 (ч+п) |
| currentVideoFile | Views, PreGameRegression, cs | окно | поле окна, host CurrentVideoFile (ч+п) |
| viewCount | Media, Play, Startup, Views, cs, 4 регрессии | окно | поле окна, host ViewCount (чтение) |
| referenceGroundShift | Duo, DuoRegression | окно | поле окна, host ReferenceGroundShift (ч+п) |
| history | Advisor, Journal, Media, Startup, DuoRegression, PreGameRegression, UiRegression | окно | поле окна, host History (чтение) |
| track | Duo, Journal, Play, PlayGate, Startup, cs, 6 регрессий, Shots | окно | поле окна, host Track (ч+п) |
| camTracks | Shots/GameShots | окно | поле окна, host CamTracks (ч+п) |
| follower | Input, Play, Shots/GameShots | окно | поле окна, host Follower (ч+п) |
| trialParams | Duo, Play, PlayGate, Solver | окно | поле окна, host TrialParams (чтение) |
| ghostLen | Duo, Play (мутация членов struct в Play.cs:329–330) | окно | поле окна, host GhostLen (ч+п; возвращён ещё в первом контуре) |
| currentMusicFile | Media, Play, CatalogRegression, MusicRegression | окно | поле окна, host CurrentMusicFile (ч+п) |
| musicEnded | Media, Play, Startup, Views, cs, MusicRegression | окно | поле окна, host MusicEnded (ч+п) |
| mediaGeneration | Media, Play (пишут) | окно | поле окна, host MediaGeneration (ч+п) |
| lastVideoSeconds | Startup | окно | поле окна, host LastVideoSeconds (ч+п) |
| stopPoseRollback | Media, Play, PlayGate, DuoRegression, UiRegression | окно | поле окна, host StopPoseRollback (ч+п) |
| resumeCountdown | Media, Play, UiRegression | окно | поле окна, host ResumeCountdown (ч+п) |
| startGate | Play, PlayGate, Startup, cs, UiRegression | окно | поле окна, host StartGate (ч+п) |
| previewMode | Duo, Media, Play, PlayGate, Startup, cs, UiRegression, Shots | окно | поле окна, host PreviewMode (ч+п) |
| speedSlider | Input, cs, 4 регрессии | окно | поле окна, host SpeedSlider (чтение) |
| countdownTimer | Capture, Media, Play, cs | окно | поле окна, host CountdownTimer (чтение) |
| media | Media, Play, Startup, Views, cs, 6 регрессий, Shots | окно | поле окна, host Media (чтение) |
| media2 | Capture, Media, Play, Views, cs, 3 регрессии | окно | поле окна, host Media2 (чтение) |
| speedMedia | Media, Play, MediaRegression, MusicRegression, cs, Shots | окно | поле окна, host SpeedMedia (чтение) |
| ghost | Capture, Duo, Input, Play, Startup, Views, cs, 3 регрессии, Shots | окно | поле окна, host Ghost (чтение) |
| secondGhost | Startup, Views, DuoRegression, UiRegression, cs | окно | поле окна, host SecondGhost (чтение) |
| zoneGhostLeft | Duo, DuoRegression, cs | окно | поле окна, host ZoneGhostLeft (чтение) |
| zoneGhostRight | Duo, DuoRegression, cs | окно | поле окна, host ZoneGhostRight (чтение) |
| paused | Input, Journal, Media, Play, PlayGate, Startup, Views, cs, 6 регрессий, Shots | окно | поле окна, host Paused (ч+п) |
| mediaOk | Media, Play, PlayGate, Startup, Views, cs, 6 регрессий, Shots | окно | поле окна, host MediaOk (ч+п) |
| videoOk | Duo, Media, Play, Startup, Views, cs, 5 регрессий, Shots | окно | поле окна, host VideoOk (ч+п) |
| media2Ok | Media, Play, Views, cs, 3 регрессии | окно | поле окна, host Media2Ok (ч+п) |
| speedSoundFile | Media, Play, MediaRegression, MusicRegression, cs, Shots | окно | поле окна, host SpeedSoundFile (чтение) |
| currentCamera | Input, Play, Views, PreGameRegression, UiRegression, Shots | окно | поле окна, host CurrentCamera (ч+п) |
| viewCamera | Views, PreGameRegression | окно | поле окна, host ViewCamera (чтение) |
| uiMode | Duo, Input, Journal, Login, Media, Play, Settings, Tutorial, Views, cs, 2 регрессии, Shots | окно | поле окна, host UiMode (чтение) |
| restartClockGuardUtc | Play, Startup, Views | окно | поле окна, host RestartClockGuardUtc (ч+п) |
| catalog (для полноты: не переносился) | Advisor, Media, Startup, Views, cs, CatalogRegression, Drivers, UiRegression | окно | поле окна, host Catalog (ч+п) |
| opts (для полноты: не переносился) | почти все файлы окна | окно | поле окна, host Opts (ч+п) |

Итог дополнения: в фиче осталось 2 поля одной области карточки (takeSelection, gameCatalog; декларации — `internal readonly Dictionary<string, string> takeSelection = new Dictionary<string, string>();` и `internal List<RecordEntry>? gameCatalog;` — слово `internal` из отклонения 1 первого контура). Возвращено в окно 39 полей, строки деклараций сверены с af051cb пословно: 42 совпадения / 0 расхождений (39 возвращённых + ghostLen, catalog, opts, бывшие в окне; takeSelection/gameCatalog в MainWindow.cs отсутствуют, как и должно). В MainWindow.cs не осталось ни одной ссылки recordCard. (grep 0).

IRecordCardHost дополнен 39 членами-свойствами (24 с чтением и записью, 15 только чтение; у каждого явная реализация в MainWindow.Card.cs, пересылка к полю окна): CardSeq, SpeedFactor, PreviewOfferShownSeq, SecondViewCorrections, CurrentVideoFile2, CurrentVideoFile, ViewCount, ReferenceGroundShift, History, Track, CamTracks, Follower, TrialParams, CurrentMusicFile, MusicEnded, MediaGeneration, LastVideoSeconds, StopPoseRollback, ResumeCountdown, StartGate, PreviewMode, SpeedSlider, CountdownTimer, Media, Media2, SpeedMedia, Ghost, SecondGhost, ZoneGhostLeft, ZoneGhostRight, Paused, MediaOk, VideoOk, Media2Ok, SpeedSoundFile, CurrentCamera, ViewCamera, UiMode, RestartClockGuardUtc. В коде фичи полям отвечают шимы с прежними именами (39), поэтому строки перенесённых методов не менялись, проверка сохранности строк остаётся в силе. Заглушки StubHost в RecordCardFeatureTests дописаны: 39 бэкинг-полей и 39 явных реализаций (носители, слайдер и таймер — настоящие WPF-объекты, создаваемые в STA).

Прогон после дополнения: сборка решения — 0 ошибок, 0 предупреждений; `dotnet test DanceLab.sln --no-build` — Core 471/471 (1 прежний пропуск), Capture 55/55, View 343/343 (включая 12 фактов фичи), отказов 0. git-состояние не менялось (только `git show`/`git ls-tree` для чтения af051cb), окна и регрессии не запускались.

Не подтвердил в дополнении: запись-в-поле размечена по коду перенесённых методов (после `=`, `++`, `--`); для полей, которые чужие области только мутируют по членам (например ghost.SetUser), разметка «чтение» — это про имя поля в коде фичи, а не про объект.

### Правка документации полей (возврат док-комментариев в окно)

Проверка против af051cb (`git show`, только чтение; построчное сопоставление файлов): до исправления MainWindow.cs отличался на 43 удалённые строки (38 строк док-комментариев над полями окна: viewCamera 3, speedMedia 7, группа «Второй вид эталона» над viewCount 4, media2 2, secondGhost 2, referenceGroundShift 3, cardSeq 1, uiMode 1, follower 3, camTracks 1, trialParams 2, history 3, группа «управление воспроизведением» над currentVideoFile 1, musicEnded 2, startGate 3 — плюс объявления takeSelection и gameCatalog) и 2 добавленные пустые строки (в начале и конце файла — мусор от механических вставок).

Исправлено: 15 групп док-строк (38 строк) возвращены в MainWindow.cs слово в слово с af051cb, каждая непосредственно над своей декларацией; ведущая и хвостовая пустые строки убраны. Собственные док-комментарии takeSelection (3 строки) уже были в Features/RecordCardFeature.cs над полем (перенесены при выносе, не дублировались); декларации takeSelection/gameCatalog остаются только в фиче.

Проверка после исправления: отличие MainWindow.cs от af051cb — ровно 5 удалённых строк (af:914–916 — док-комментарий takeSelection, перенесён в фичу; af:917 — объявление takeSelection; af:937 — объявление gameCatalog), 0 добавленных. Менялись только строки комментариев и границы файла (пустые строки) — код не менялся; контрольная сборка 0 ошибок / 0 предупреждений, тесты не перезапускались (по брифу допускается при правке одних комментариев).

### Правка теста после влива (зависимость от данных на диске)

Причина падения `TakesOf_SameGenreClassNumber_SortedByDancer` в основной папке: `PreGameChrome.CompareTakes` (PreGameChrome.Card.cs:192–206) ставит записи с видео вперёд, `RecordEntry.HasVideo` = `VideoCameras().Count > 0`, а `VideoCameras()` (RecordCatalog.cs:65–92) по маске `^g.._s.._cAll_…` проверяет `File.Exists(Root/data/aist/video/10M/<имя с c01…c09>.mp4)` — в основной папке у `gLO_sBM_cAll_d14_mLO5_ch02` видео есть, у `d04` нет, порядок переворачивается. Второй latent-дефект теста: танцоры задавались строками «d04»/«d14», а `CompareTakes` сравнивает номер через `int.TryParse` — такие строки не парсятся и критерий «по номеру танцора» молча заменялся сравнением Seq.

Исправлен только тест (`RecordCardFeatureTests.cs`, код игры не тронут): записи факта получили имена `gXX_sBM_cXX_d04_mXX5_ch01` / `gXX_sBM_cXX_d14_mXX5_ch02` — под маска `^g.._s.._cAll_` они не попадают (подстановкой `cAll`→`cXX`), поэтому `VideoCameras()` возвращает пустой список без единого обращения к диску на любой машине; `HasVideo` ложь у обеих записей. Жанр «XX» конструктором `RecordEntry` не валидируется (просто сохраняется; `CompareTakes` для одинакового кода жанра даёт одинаковый индекс `GenreOrder`, сравнение уходит к следующему критерию). Танцоры заменены на числовые строки «04»/«14» — как даёт сам `RecordCatalog` («цифры после _d»), `TryParse` сравнивает 4 < 14, порядок «затем по номеру танцора» проверяется честно и детерминированно. Имя факта и проверяемое правило не менялись.

Просмотр остальных 11 фактов файла на зависимость от файлов на диске — независимые, исход не зависит от данных: OpenRecord_ShowsCard_AndRemembersTakeSelection, StartFromCard_FirstStart, StartFromCard_SecondStart (в каталоге одна запись — `List.Sort` единственного элемента не вызывает компаратор, `HasVideo` не читается; весь носитель и ракурсы — на заглушках окна, `FindVideo`/`PopulateAngles` заглушены); OpenRecord_UnknownSeq (до сортировки не доходит); TakesOf_FullRecord_IsSingleItself (полный танец возвращается сам, без сортировки); ResolveTake_ReturnsRememberedTake_OfSameGroup и ResolveTake_WithoutSelection (сортировка двух исполнений читает HasVideo с диска, но сравнение берёт запомненный Seq по ключу стиль|класс|номер, который от порядка не зависит); BackToLibrary, OnSpeedChanged, SetStatus, GameTrackTitle (заглушки и чистый разбор строки, каталога и файлов не касаются).

Прогон: сборка 0 ошибок / 0 предупреждений; `dotnet test DanceLab.sln --no-build` — Core 471/471 (1 прежний пропуск), Capture 55/55, View 343/343, отказов 0.
