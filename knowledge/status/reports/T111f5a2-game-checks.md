# T111f5a2. Поверхность проверок IGameChecks: записи состояния игры только через неё

## Ход работы

- 07:00 — начало. Список файлов водителей получен (Regression/*.cs — 8 файлов, Shots/GameShots.cs). Спека прочитана («Карта частей», правило 10 шаблона, принципы 4/5/11), отчёт архкритика — разделы 2 и 5.1.
- 07:05 — инвентаризация готова. Скрипт `.pm/inventory.cjs` (вырезание строковых литералов и комментариев, затем поиск `<поле> =`). По 17 именованным полям — 22 записи. Локальные с теми же именами: `ringArrow` (CatalogRegression.cs:462), `tick` (PreGameRegression.cs:2325, счётчик цикла) — не записи.
- Решение по объёму (по букве брифа): поверхность покрывает поля состояния игры из брифа (флаги хода танца, флаги носителей, `stage`, `gesturesFrozen`, `ritualFrozen`). Широкий поиск по всем приватным полям окна нашёл ещё 112 записей в 19 полей-обвязку самих водителей (`gestureDemoPose`, `stopPoseDemoFrame`, `startGateDemoFrame`, `startGateSessionDemo`, `saySink`, `playerPickerFeed`, `duoLoginDemo`, `duoDemoMatchKind`, `ritualDemo`, `ritualDemoStand`, `ritualLastTickUtc`, `gestureSceneSuppressed`, `gesturePlaneFromScene`, `scene`, `catalog`, `opts`, `currentCamera`, `follower`, `previewOfferShownSeq`) — подменные позы/кадры, суррогаты сессии, перехват журнала: не состояние игры, владельцы-флаги (T111f3-lite) их не переносят; в поверхность не включены (принцип 5 — «узкая»). Числа до/после по обоим поискам — в «Итоге».
- Дальше: файл интерфейса, реализации по областям, замена записей.
- 07:09 — код готов. Новый `Regression/GameChecks.cs` (интерфейс, 6 членов, свойство `Checks`); реализации: `MainWindow.Play.cs` (SetPaused/SetPreviewMode/SetCountdownRemaining), `MainWindow.Media.cs` (SetMediaOk/SetMusicEnded), `MainWindow.Input.cs` (SetGesturesFrozen); интерфейс дописан в строки классов этих трёх файлов. Замены: 22 записи → 22 вызова (GameShots 12, PreGameRegression 4, MusicRegression 3, UiRegression 1... см. Итог). Поиск после замены: 0 прямых записей. Тест `tests/DanceLab.View.Tests/GameChecksTests.cs` (без создания окна, отражением). Дальше сборка и тесты.

## Итог

Сделано: задача T111f5a2 выполнена по шагам 1-6 брифа. Поведение игры и проверок не менялось: каждая замена — поле → вызов сеттера, читающего то же поле; логика вокруг записей не тронута.

### Инвентаризация (шаг 1)

Поиск: скрипт `​.pm/inventory.cjs` (вырезает строковые литералы и комментарии, затем `<поле> =`). Все 17 полей из брифа (флаги хода танца, флаги носителей, `stage`, `gesturesFrozen`, `ritualFrozen`) — 22 записи, все в 6 полях:

| Файл:строка | Поле | Что пишется |
| --- | --- | --- |
| Shots/GameShots.cs:56,80,188 | `gesturesFrozen` | `= true` (снимки жеста, обучения, жест-на-паузе) |
| Shots/GameShots.cs:114,124,136,151,166,177,300 | `paused` | `= true` (случаи снимков pause/camera/final/gesture-pause, тур) |
| Shots/GameShots.cs:201 | `paused` | `= false` (снимок stop-pose снимает паузу) |
| Shots/GameShots.cs:158 | `countdownRemaining` | `= 3` (снимок countdown) |
| Shots/GameShots.cs:223 | `previewMode` | `= true` (снимок preview) |
| Shots/GameShots.cs:367 | `mediaOk` | `= false` (тур перед подменой источника на камеру) |
| Regression/MusicRegression.cs:469 | `musicEnded` | `= false` (переоткрытие короткой музыки) |
| Regression/MusicRegression.cs:470 | `mediaOk` | `= false` (там же, часы на резерв) |
| Regression/MusicRegression.cs:472 | `paused` | `= false` (там же) |
| Regression/PreGameRegression.cs:3008,3038,3199,3235 | `paused` | `= true` (пауза по ходу прогона) |
| Regression/UiRegression.cs:899 | `paused` | `= true` (итог на паузе) |

Локальные переменные с теми же именами (не записи): `ringArrow` (CatalogRegression.cs:462, `var`), `tick` (PreGameRegression.cs:2329, счётчик цикла). Записей в остальные 11 именованных полей (`resumeCountdown`, `stopPoseRollback`, `startGate`, `pauseMenuOpen`, `finalShown`, `videoOk`, `media2Ok`, `mediaGeneration`, `currentMusicFile`, `stage`, `ritualFrozen`) в водителях нет — членов для них на поверхности нет (принцип 5, «членов без вызова не оставляй»).

Широкий поиск по всем приватным полям окна (`​.pm/inventory2.cjs`, 365 имён) сверх 22 записей нашёл 112 записей в 19 полей-обвязку самих водителей (самые массовые: `gestureDemoPose` 26, `stopPoseDemoFrame` 18, `ritualDemo` 12, `scene` 8, `startGateDemoFrame` 8; полный список имён — выше в «Ходе работы»; демо-позы и подменные кадры, суррогаты сенсорной сессии, перехват журнала Say, загрузка каталога/опций — комментарии полей прямо называют их «регрессия, снимок»). Локальных с этими именами в водителях нет (проверено отдельно; `ringArrow` и `tick` уже учтены выше). Решение: в поверхность не включены. Основание: бриф задаёт именно состояние игры (флаги хода танца, носители, `stage`, заморозка часов); поля-обвязка — тестовая сантехника водителей (архкритик, раздел 2: «решающие записи — без сантехники»), к переносу владельцев флагов (T111f3-lite) они не относятся, а цель шага — «одно место, откуда проверки правят игру» (архкритик, раздел 5.1). Числа до/после — ниже.

### Поверхность (шаги 2-3)

Новый файл `tools/player_trial/Regression/GameChecks.cs`: `internal interface IGameChecks`, по члену на поле (водители пишут поля по отдельности; «сброс носителей» в MusicRegression — три строки через `fallbackClock.Restart()`, группы одной записью нет), 6 членов, 22 вызова:

| Член | Реализация | Вызовов |
| --- | --- | --- |
| `SetPaused(bool)` | MainWindow.Play.cs:270 | 14 (GameShots 8, PreGame 4, Music 1, Ui 1) |
| `SetGesturesFrozen(bool)` | MainWindow.Input.cs:1011 | 3 (GameShots) |
| `SetMediaOk(bool)` | MainWindow.Media.cs:107 | 2 (Music 1, GameShots 1) |
| `SetMusicEnded(bool)` | MainWindow.Media.cs:108 | 1 (Music) |
| `SetCountdownRemaining(int)` | MainWindow.Play.cs:272 | 1 (GameShots) |
| `SetPreviewMode(bool)` | MainWindow.Play.cs:271 | 1 (GameShots) |

Интерфейс дописан в строки классов файлов областей: `MainWindow.Play.cs:38` (`: Window, IAttemptHost, IGameChecks`), `MainWindow.Media.cs:21` (`: Window, IMediaHost, IGameChecks`), `MainWindow.Input.cs:35` (`: Window, IGameChecks`). Над первой реализацией — комментарий: при переносе флагов к владельцам (T111f3-lite) поменяются только эти строки. Свойство `private IGameChecks Checks => this;` — Regression/GameChecks.cs:39.

### Замена (шаг 4)

22 прямые записи → 22 вызова `Checks.SetX(...)`: GameShots.cs 12 (строки те же, что в таблице), PreGameRegression.cs 4 (3008, 3038, 3199, 3235), MusicRegression.cs 3 (469-472), UiRegression.cs 1 (899). Поиск инвентаризации после замены: **до — 22, после — 0**. Широкий поиск по всем полям окна: до — 134 (22 + 112 в поля-обвязку), после — 112 (записи в поля-обвязку не трогались, см. решение выше). Чтение водителями не менялось.

### Тесты (шаг 5)

`tests/DanceLab.View.Tests/GameChecksTests.cs` — 3 теста без создания окна (отражение по типу `MainWindow`, экземпляра нет): окно реализует `IGameChecks`; карта интерфейса — все 6 членов реализованы самим окном; на поверхности нет лишних членов. Поведение записей без окна не проверяется: единственная реализация — окно, а окно в тестах не создаётся (ограничение шага 5).

### Проверка (шаг 6)

- Сборка: `dotnet build C:/work/dancelab-wt/gamechecks1/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — ошибок 0, предупреждений 0.
- Тесты: `dotnet test C:/work/dancelab-wt/gamechecks1/DanceLab.sln -p:NuitrackNet=...` одним вызовом, все зелёные: View 570 пройдено / 0 упало; Core 508 пройдено / 2 пропущено (фикстуры владельца, пропускались и до задачи); Capture 57 пройдено; Voice 9 пройдено / 1 пропущено (голосовая фикстура). Всего 1144 пройдено, 3 пропущено, 0 упало. Первый прогон упал 1 тестом — мой собственный `GameChecksTests.InterfaceMap_EveryMember_ImplementedByWindow` (сравнивал `MethodBase.Name` с полным именем явной реализации; у методов карты интерфейса `Name` — короткое); исправлен, второй прогон — 0 упавших. Регрессии с окном не запускались (запрещены брифом).
- Неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал ни в одном прогоне.

### Не подтвердил / отклонения

- «После замены поиск из шага 1 даёт ноль прямых записей полей состояния в водителях»: по 17 полям брифа — 0 (подтверждено). По расширенному поиску по всем полям окна остаётся 112 записей в 19 полей-обвязку — сознательно не включены в поверхность (решение и основание выше); если ПМ считает их «состоянием игры», это отдельная механическая доработка по тому же шаблону.
- Числа строк архкритика (PreGameRegression.cs:2916,2946,3107,3143) отличаются от текущих (3008,3038,3199,3235) — отчёт писался по другому коммиту; по содержанию записи те же.
