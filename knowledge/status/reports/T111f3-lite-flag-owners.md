# T111f3-lite. Владельцы флагов хода танца

## Ход работы

- 07:48 — старт. Читаю спеку, карту писателей, исходники.
- 07:52 — прочитаны: спека (правила 9-11), arch-critic-features (раздел 2), AttemptFeature, MainWindow.Play/Card/Media/Views, MediaFeature, RecordCardFeature, ViewsFeature (поверхность), GameChecks, тесты четырёх фич. Сняты снимки файлов в `.pm/snap/`. Решение по этапу 1: MediaOpened-записи `paused` в MainWindow.cs на этапе 1 перецеливаются на внутренние свойства AttemptFeature (иначе сборка не зелёная: поля окна убраны, свойства окна только с get); на этапе 2 они становятся командами.
- 07:53 — этап 1: правки.
- 07:59 — этап 1 готов. Две находки против карты: (1) UiRegression/DuoRegression (части класса окна) читают stopPoseRollback/resumeCountdown — 30 ошибок компиляции, лечится свойствами чтения окна для этих двух флагов (Regression-файлы не в списке правок, не тронуты); (2) тест факта 7 ставил FinalShown=true — свойство только для чтения, подготовка заменена вызовом ShowFinalOverlay. Сборка 0/0; тесты решения зелёные.
- 08:00 — этап 2: команды IAttemptActions.
- 08:07 — этап 2 код готов: IAttemptActions объявлен и реализован явно в AttemptFeature, SetPreview добавлен в IAttemptView (тот же член GameChrome.SetPreview, что у IMediaView/IRecordCardGameView — проверено), RecordCardFeature/MediaFeature получают Func<IAttemptActions> отложенно, окна и носители убрали члены-флаги и проходные члены без вызовов, MediaOpened зовёт ResumeOrHold/HoldAtZero. Сборка 0/0.
- 08:10 — тесты этапа 2 зелёные после правок заглушек и фактов. Сверка строк по диффам против снимков — расхождений вне таблицы замен нет. Внеплановый фикс: python-правка этапа 1 перевела CRLF→LF в MainWindow.Card.cs и MainWindow.Media.cs — возвращён CRLF, содержимое не менялось.
- 08:17 — финальные проверки: греп прямых записей флагов чист, сборка 0/0, тесты решения зелёные. Отчёт.

## Итог

Задача выполнена полностью, оба этапа. Восемь флагов хода танца — поля `AttemptFeature`; чужие фичи и окно пишут их только командами `IAttemptActions`; из окна пишут только реализация `IGameChecks` (три флага) и команды. Поведение не менялось: тела методов — прежние строки в прежнем порядке, носители (`media.Pause()` и другие) остались у зовущих.

### Таблица «флаг — прежние писатели (файл:строка до правки) — куда переехал»

| Флаг | Прежние писатели (файл:строка до правки) | Куда переехал |
|---|---|---|
| `paused` | AttemptFeature.cs:1076,1090,1110 (TogglePlay), 1180 (FinishPlayback), 1218 (StartAttempt), 1454,1458 (RestartFromZero); RecordCardFeature.cs:371 (StartFromCard), 425 (BackToLibrary), 465 (LoadRecord); MediaFeature.cs:254 (EndPreview); MainWindow.cs:1374 (MediaOpened, pendingRestore), :1394 (MediaOpened, ожидание) | поле AttemptFeature; записи чужих фич — `Hold()`, `ResetForNewRecord()`; записи окна — `ResumeOrHold(resume)`, `HoldAtZero(previewScreenOpen)` |
| `previewMode` | RecordCardFeature.cs:418 (BackToLibrary); MediaFeature.cs:220 (StartPreview), :248 (EndPreview) | поле AttemptFeature; записи — `LeaveToPreGame()`, `BeginPreview()`, `PreviewEnded()` |
| `resumeCountdown` | AttemptFeature.cs:1036 (ResumeFromPause), 1213 (StartAttempt), 1261 (CountdownTick), 1446 (RestartFromZero); RecordCardFeature.cs:423 (BackToLibrary), :468 (LoadRecord); MediaFeature.cs:212 (StartPreview) | поле AttemptFeature; записи — те же три команды + тела фичи |
| `stopPoseRollback` | AttemptFeature.cs:1015 (ResumeFromPause), 1066,1108 (TogglePlay), 1212 (StartAttempt), 1445 (RestartFromZero), 1667 (FireStopPose); RecordCardFeature.cs:422 (BackToLibrary), :467 (LoadRecord); MediaFeature.cs:211 (StartPreview) | поле AttemptFeature; записи — те же команды + тела фичи |
| `startGate` | AttemptFeature.cs:1451 (RestartFromZero), 1809 (UpdateStartGateTick); RecordCardFeature.cs:416 (BackToLibrary) | поле AttemptFeature; запись карточки — `LeaveToPreGame()` |
| `countdownRemaining` | AttemptFeature.cs:1037 (ResumeFromPause, 3), 1194 (RestartAttemptCountdown), 1247 (CountdownTick, --), 1567 (RestartFromZero, 0) | поле AttemptFeature ( водители снимков — IGameChecks.SetCountdownRemaining, как раньше) |
| `finalShown` | AttemptFeature.cs:1333 (ShowFinalOverlay), 1376 (ShowFinalOverlayDuo), 1403 (HideFinalOverlay) | поле AttemptFeature |
| `pauseMenuOpen` | AttemptFeature.cs:981 (SetPauseMenu) — один писатель и до задачи | поле AttemptFeature |

Писатели из Regression/Shots не менялись: водители пишут через `IGameChecks` (T111f5a2), поменялись только три строки явных реализаций в MainWindow.Play.cs.

### Таблица команд IAttemptActions

Члены — ровно по таблице задачи; реализация в AttemptFeature явная, тела — прежние строки мест записи слово в слово.

| Член | Вызовы из фич и окна | Записи заглушек в тестах |
|---|---|---|
| `bool Paused { get; }` | RecordCardFeature (шим `paused`, чтения в StartFromCard:358, BackToLibrary:404, OnSpeedChanged:647); MediaFeature (EndPreview:234, TrackSpeedSound:470) | AttemptFeatureTests факт 13; заглушки StubAttempt (RecordCard) и StubMediaAttempt (Media) ведут PausedState |
| `void Hold()` | RecordCardFeature StartFromCard:358 (ветка предложения показа) и BackToLibrary:404 — рядом с media.Pause(); MediaFeature EndPreview:238 — рядом с media.Pause() | AttemptFeatureTests факт 13; RecordCardFeatureTests BackToLibrary («Hold» после «LeaveToPreGame»); MediaFeatureTests факт 4 («PreviewEnded», «Hold») |
| `void ResetForNewRecord()` | RecordCardFeature LoadRecord:444 | AttemptFeatureTests факт 14 (SetPauseMenu False, SetStopPoseHold False 0, таймер стоит); RecordCardFeatureTests StartFromCard («ResetForNewRecord») |
| `void LeaveToPreGame()` | RecordCardFeature BackToLibrary:403, после записи истории (порядок проверен общим журналом заглушек) | AttemptFeatureTests факт 15 (StartGate/PreviewMode сняты, SetPreview False, SetPauseMenu False, ClosePauseCameraScreens); RecordCardFeatureTests BackToLibrary («attempt:LeaveToPreGame» после «AppendAttemptsForAll False 7.5») |
| `void BeginPreview()` | MediaFeature StartPreview:205, после команды остался host.ShowPreGame(false) | AttemptFeatureTests факт 16 (CountdownRemaining 0, SetCountdownOverlay False, ShowCountdown null, ShowPrepare null, SetPreview True, SetStopPoseHold False 0); MediaFeatureTests факт 3 («BeginPreview», затем «ShowPreGame False», вид носителей пуст) |
| `void PreviewEnded()` | MediaFeature EndPreview:232 | AttemptFeatureTests факт 16; MediaFeatureTests факт 4 («PreviewEnded») |
| `void ResumeOrHold(bool resume)` | окно, MainWindow.cs:1366, MediaOpened ветка pendingRestore; media.Play()/Pause() остались в обработчике | AttemptFeatureTests факт 17 (resume true/false) |
| `bool HoldAtZero(bool previewScreenOpen)` | окно, MainWindow.cs:1381, MediaOpened ветка ожидания; экран показа (stage PreGame и PreviewOffer/PreviewDone) считает окно и передаёт одним значением | AttemptFeatureTests факт 18 (истина на экране показа и в ожидании, ложь вне их) |

### Таблица «убранный член поверхности — были ли вызовы»

Проверка поиском по файлу фичи после замены записей командами (числа — вызовы до правки).

| Поверхность | Убранный член | Вызовы до правки | Судьба |
|---|---|---|---|
| IAttemptHost | Paused, PreviewMode, ResumeCountdown, StopPoseRollback, StartGate, CountdownRemaining, FinalShown, PauseMenuOpen | шимы фичи | убраны: флаги — поля фичи |
| IRecordCardHost | Paused (6: 371, 425 (чт+зап), 465, 678 чт), StopPoseRollback (2), ResumeCountdown (2), StartGate (1), PreviewMode (1), CountdownTimer (2) | есть | вызовы ушли в команды; члены убраны |
| IRecordCardHost | SetPauseMenu (2: 420, 466), ClosePauseCameraScreens (1: 421), ResetStartGateHold (1: 417), ResetStopPoseTrackers (1: 470) | есть | ушли внутрь LeaveToPreGame/ResetForNewRecord; члены убраны |
| IRecordCardHost | HideFinalOverlay (1: 473 LoadRecord), RestartFromZero (1: 568 LoadRecord), UpdatePlayButton (3) | есть | остались (вызовы живы) |
| IMediaHost | Paused (3: 251 чт, 254 зап, 487 чт), ResumeCountdown (1), StopPoseRollback (1), CountdownRemaining (1), CountdownTimer (1), HideFinalOverlay (1), SetPauseMenu (1), ResetStopPoseTrackers (1), RestartFromZero (1) | есть | ушли в BeginPreview/PreviewEnded/Hold; члены убраны |
| IMediaHost | PreviewMode (3: 220 зап, 231 чт, 248 зап) | чтение 231 живо (StopPreviewByButton) | член оставлен только на чтение (см. «Не подтвердил») |
| IMediaHost | ShowPreGame (2: 222, 274), UpdatePlayButton (2), SetTailClockRate (1) | есть | остались |
| IViewsHost | Paused | чтения ViewsFeature (208, 227, 547) | член оставлен только на чтение (по букве задачи); реализация окна читает свойство окна |

### Таблица читателей флагов в окне (до правки; читатели не менялись — им дали свойства с get)

| Флаг | Читатели по файлам |
|---|---|
| `paused` | MainWindow.cs 2 (1407, 1435 MediaOpened); Input.cs 5 (60, 604, 700, 708, 756); Journal.cs 1 (61); Views.cs 1 (88 — IViewsHost.Paused); Startup.cs 1 (813); части класса окна из Regression/: UiRegression 83, DuoRegression 5, MediaRegression 22, MusicRegression 25, PreGameRegression 16 |
| `startGate` | Startup.cs 1 (916); UiRegression 17 |
| `previewMode` | Duo.cs 2 (230, 237); Startup.cs 1 (838); UiRegression 9 |
| `pauseMenuOpen` | Input.cs 1 (361); UiRegression 26, DuoRegression 4, PreGameRegression 2 |
| `finalShown` | Input.cs 3 (604, 756, 757); Journal.cs 1 (62); Startup.cs 1 (813); UiRegression 8, DuoRegression 5, MusicRegression 8 |
| `countdownRemaining` | Input.cs 3 (60, 700, 756); UiRegression 33, PreGameRegression 4 |
| `resumeCountdown` | в файлах MainWindow*.cs читателей нет; UiRegression 12 (часть класса окна) |
| `stopPoseRollback` | в файлах MainWindow*.cs читателей нет; UiRegression 15, DuoRegression 2 (части класса окна) |

Свойства окна (MainWindow.Play.cs, только get): `paused`, `previewMode`, `countdownRemaining`, `finalShown`, `pauseMenuOpen`, `startGate`, `resumeCountdown`, `stopPoseRollback` — все восемь (последние два — из-за читателей в Regression-частях окна, открытых сборкой).

### Сверка строк

Снимки до правки — в `.pm/snap/` (14 файлов). Сверка диффом (diff против снимков):

- AttemptFeature.cs: тела всех существовавших методов не менялись (в диффе только: 8 шимов → 8 полей с теми же именами, минус 8 членов IAttemptHost, SetPreview в IAttemptView, новый интерфейс IAttemptActions, блок внутренних свойств, явная реализация команд). Расхождений вне строк таблицы замен — 0.
- RecordCardFeature.cs: StartFromCard — заменена одна строка записи (`paused = true` → `Attempt.Hold()`); BackToLibrary — десять строк (девять по таблице + строка `media.Pause(); paused = true`) → команда + та же строка с `Attempt.Hold()`; LoadRecord — шесть строк по таблице → одна команда. Остальные методы — 0 расхождений.
- MediaFeature.cs: StartPreview — 13 строк (209-221) → `Attempt.BeginPreview()`; host.ShowPreGame(false) (строка 222) осталась после команды, как было; скрытие подписи отсчёта (`countdownText.Visibility = Collapsed`) переехало в BeginPreview как `game.SetCountdownOverlay(false)` — член вида попытки и член вида носителей ведут в один элемент attemptCountdownText (UseAttemptElements передаёт тот же countdownText окна) и одну операцию GameChrome; SetPreview вида попытки и носителей — один публичный член GameChrome.SetPreview (GameChrome.cs:1444). EndPreview — две записи → PreviewEnded, чтение/запись Paused → Attempt.Paused/Hold. Остальные методы — 0 расхождений.
- MainWindow.cs: убраны 8 строк полей; MediaOpened — две записи заменены командами по таблице; остальные строки — 0 расхождений.
- ViewsFeature.cs, GameChecks.cs — без изменений (0 расхождений).

### Сборка и тесты

- Команды из брифа, обе с ключом `-p:NuitrackNet=...` на dll из основной папки.
- Сборка всего решения: **0 ошибок, 0 предупреждений** (после этапа 1, после этапа 2 и финальная).
- Тесты решения одним вызовом (финальный прогон): Voice 9 пройдено / 0 не пройдено (+1 skip); Core 508/0 (+2 skip); Capture 57/0; View 583/0. Всего **1157 пройдено, 0 не пройдено, 3 пропущены**. Известный неустойчивый GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не падал ни в одном прогоне, повторы не понадобились.
- Прогоны duo/ui/regressions с окном не запускались — запрещены брифом (спека ожидает их как доказательство; здесь только сборка и тесты).

### Не подтвердил / проблемы

1. **IMediaHost.PreviewMode оставлен только для чтения**, хотя бриф перечисляет его среди убираемых членов-флагов: у MediaFeature остался живой читатель `StopPreviewByButton` (`if (host.PreviewMode)`), а состав IAttemptActions задан «ровно этот» — геттера PreviewMode там нет. Убрать член без смены поведения нельзя (не компилируется либо меняет путь вызова). Убраны set и остальные члены-флаги; в отчёте это место отмечено.
2. **Fact «Hold в ветке предложения показа» недостижим в тесте**: LoadRecord сбрасывает `mediaOk = false` непосредственно перед веткой предложения (носитель закрывается, MediaOpened асинхронный и в тесте не приходит), поэтому в StartFromCard-тесте Hold не вызывается и в прежнем коде не вызывался. В тесте это зафиксировано как факт (`DoesNotContain("Hold")`); вызов Hold на этом месте покрыт в BackToLibrary-тесте (та же строка `media.Pause(); Hold()`).
3. **Внутренние свойства AttemptFeature ResumeCountdown/StopPoseRollback оставлены с записью** (сверх трёх флагов IGameChecks): их ставят факты тестов фичи (факты 14, 15). Поверхности интерфейсов их не содержат.
4. **Конструктор MediaFeature потерял параметр `countdownText`** (внепланово): единственный читатель — скрытие подписи отсчёта в StartPreview — переехал в BeginPreview через вид попытки; мёртвое поле дало бы предупреждение (сборка должна быть 0/0).
5. **Правка инструмента**: одна правка этапа 1 (пересылка явных реализаций в MainWindow.Card.cs/MainWindow.Media.cs) сделана inline-скриптом python вне `tools/aist_import/` — отступление от правила размещения python; файлы проекта скриптом не создавались, последствия (сброс CRLF в двух файлах) найдены и исправлены. Остальные правки — Edit/Node.
6. Прогоны `duo`, `ui`, `pregame` с окном (доказательство по спеке) не выполнялись — запрещены брифом; подтверждение поведения здесь — сборка, тесты решения и сверка строк.
