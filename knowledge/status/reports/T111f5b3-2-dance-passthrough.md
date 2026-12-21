# T111f5b3-2. Проходные члены танцевальных хостов

## Ход работы

[10:45] Начало: инвентаризация 41 проходного члена, чтение спеки и образцов поверхностей.

[10:53] Инвентаризация по коду: все пересылки окна ведут туда, куда пишет таблица брифа. Проходные члены по хостам: IAttemptHost — 10 (SetStatus, BackToLibrary, Pos, EndPreview, AppendAttemptsForAll, ProfileLegM, CardViewCameras, CameraNumber, CollectFloorSample, FloorHudLine), IRecordCardHost — 19, IMediaHost — 5, IViewsHost — 4, IHistoryHost — 1 (TitleEntry), IProfilesHost — 2, ISettingsHost — 1. Всего 42 объявления (бриф говорил 41; счёт по таблице брифа даёт 42 — записываю). Пересылки окна, остающиеся без вызовов после правки (уберу): EnsureMusicOpenedAsync, FindMusic, MusicFromCatalog, EndPreview, HistoryPath, CatalogHistoryFields, PopulateAngles, ApplySecondViewSource, CardViewCameras, CameraNumber, ProfileLegM, CollectFloorSample, FloorHudLine. Остаются (зовут окно/регрессии/снимки): SetStatus, BackToLibrary, TitleEntry, UpdatePlayButton, StartAttempt, HideFinalOverlay, RecomputeStopPoseIntervals, RestartFromZero, ClosePauseCameraScreens, ResetBodyCalibration, ApplyVideoLayout, ApplySpeedSound, RemoveSpeedSound, FindVideo, Pos, AppendAttemptsForAll, EnsureHistory, UpdateCardViewCamera, ShowPreGame. Комментарии для ResetForNewRecord взяты из git c05c357^ слово в слово.

[11:07] Правки применены скриптами (.pm/edit-features*.cjs, .pm/edit-window.cjs, точечные замены, каждая ровно один раз): девять файлов Features (новые IRecordCardActions, IMediaActions, IViewsActions, ISceneActions; дополнены IAttemptActions на 7 членов, IHistoryActions на 3, ILoginActions на 2; явные реализации; конструкторы принимают Func; шимы фич переведены на поверхности), десять файлов окна (Func в конструкторы, сняты 42 явные реализации проходных членов, убраны 13 пересылок без вызовов). Комментарии в ResetForNewRecord возвращены. Дальше: сборка, затем тесты.

[11:27] Итоговые проверки: сборка решения 0 ошибок / 0 предупреждений; тесты одним вызовом зелёные (View 589, Capture 57, Core 508 + 2 штатных пропуска); поиск оставшихся проходных членов — 0; диф строк — расхождений вне замен нет. Отчёт оформлен.

[11:53] Косметика после критика партии 7 применена (18 точечных замен, каждая ровно один раз): 8 файлов окна, 4 файла фич, 6 тестовых файлов. Сборка 0 ошибок / 0 предупреждений; тесты одним вызовом зелёные (View 589/0, Capture 57/0, Core 508 + 2 штатных пропуска / 0); поиск «сняты (T111f5b3-2)» и «снят (T111f5b3-2)» — 0 совпадений. Отчёт дополнен разделом 8 и исправленными числами в разделе 4.

## Итог

Задача выполнена: сборка решения 0 ошибок / 0 предупреждений; тесты решения одним вызовом зелёные. Поведение не менялось: тела методов фич совпадают с прежними вне строк замен (проверено скриптом по снимкам .pm/before, числа ниже); все пересылки окна ведут туда, куда указывает таблица брифа (расхождений с кодом окна не нашли).

### 1. Проходные члены: член — вызовов — заменён на (поверхность, член) — файл:строка

IAttemptHost (10 членов снято):

| Проходной член | Вызовов | Заменён на | Файл:строка |
|---|---|---|---|
| SetStatus | 1 (шим) | Card.SetStatus | AttemptFeature.cs:453 |
| BackToLibrary | 1 (шим) | Card.BackToLibrary | AttemptFeature.cs:452 |
| Pos | 1 (шим) | Media.Pos | AttemptFeature.cs:447 |
| EndPreview | 1 (шим) | Media.EndPreview | AttemptFeature.cs:449 |
| AppendAttemptsForAll | 1 (шим) | History.AppendAttemptsForAll | AttemptFeature.cs:450 |
| ProfileLegM | 1 (шим) | Login.ProfileLegM | AttemptFeature.cs:443 |
| CardViewCameras | 1 (шим) | Views.CardViewCameras | AttemptFeature.cs:444 |
| CameraNumber | 1 (шим) | Views.CameraNumber | AttemptFeature.cs:445 |
| CollectFloorSample | 1 (шим) | Scene.CollectFloorSample | AttemptFeature.cs:439 |
| FloorHudLine | 1 (шим) | Scene.FloorHudLine | AttemptFeature.cs:440 |

IRecordCardHost (19 членов снято; все — RecordCardFeature.cs, шимы):

| Проходной член | Заменён на | Файл:строка |
|---|---|---|
| EnsureHistory | History.EnsureHistory | RecordCardFeature.cs:267 |
| UpdateCardViewCamera | Views.UpdateCardViewCamera | RecordCardFeature.cs:268 |
| PopulateAngles | Views.PopulateAngles | RecordCardFeature.cs:269 |
| UpdatePlayButton | Attempt.UpdatePlayButton | RecordCardFeature.cs:270 |
| ShowPreGame | Login.ShowPreGame | RecordCardFeature.cs:271 |
| StartAttempt | Attempt.StartAttempt | RecordCardFeature.cs:272 |
| AppendAttemptsForAll | History.AppendAttemptsForAll | RecordCardFeature.cs:274 |
| HideFinalOverlay | Attempt.HideFinalOverlay | RecordCardFeature.cs:275 |
| RecomputeStopPoseIntervals | Attempt.RecomputeStopPoseIntervals | RecordCardFeature.cs:276 |
| ApplySecondViewSource | Views.ApplySecondViewSource | RecordCardFeature.cs:277 |
| ApplyVideoLayout | Media.ApplyVideoLayout | RecordCardFeature.cs:278 |
| RestartFromZero | Attempt.RestartFromZero | RecordCardFeature.cs:279 |
| EnsureMusicOpenedAsync | Media.EnsureMusicOpenedAsync | RecordCardFeature.cs:280 |
| ApplySpeedSound | Media.ApplySpeedSound | RecordCardFeature.cs:281 |
| RemoveSpeedSound | Media.RemoveSpeedSound | RecordCardFeature.cs:282 |
| FindVideo | Media.FindVideo | RecordCardFeature.cs:283 |
| FindMusic | Media.FindMusic | RecordCardFeature.cs:284 |
| MusicFromCatalog | Media.MusicFromCatalog | RecordCardFeature.cs:285 |
| HistoryPath | History.HistoryPath | RecordCardFeature.cs:289 |

IMediaHost (5 членов снято; MediaFeature.cs): SetStatus → Card.SetStatus (236, 249); ShowPreGame → Login.ShowPreGame (268, 319); UpdatePlayButton → Attempt.UpdatePlayButton (317); CatalogHistoryFields → History.CatalogHistoryFields (367); HistoryPath → History.HistoryPath (371).

IViewsHost (4 членов снято; ViewsFeature.cs, шимы): FindVideo → Media.FindVideo (164); ApplyVideoLayout → Media.ApplyVideoLayout (165); ClosePauseCameraScreens → Attempt.ClosePauseCameraScreens (166); SetStatus → Card.SetStatus (167).

IHistoryHost (1 член снят): TitleEntry → Card.TitleEntry (HistoryFeature.cs:295).

IProfilesHost (2 члена снято; ProfilesFeature.cs, шимы): ResetBodyCalibration → Attempt.ResetBodyCalibration (129); SetStatus → Card.SetStatus (135).

ISettingsHost (1 член снят): SetStatus → Card.SetStatus (SettingsFeature.cs:150, шим).

Всего снято 42 объявления проходных членов (бриф говорил 41: счёт по таблице брифа даёт 42 — SetStatus сидит в семи хостах; записываю фактическое число). Поиск по шаблону I<Name>Host.<Член> => свойство фичи по всем файлам player_trial — 0 совпадений (скрипт .pm/verify-passthrough.cjs, check1: remaining = 0; найденных вхождений и в любой форме — 0).

### 2. Новые и дополненные поверхности (член — реализация — кто зовёт)

| Поверхность (файл) | Члены | Реализация | Кто зовёт |
|---|---|---|---|
| IRecordCardActions — новая (RecordCardFeature.cs:62-73) | SetStatus, BackToLibrary, TitleEntry | RecordCardFeature явно (:208-214) | Attempt, Media, Profiles, Views, Settings, History |
| IAttemptActions — дополнена (AttemptFeature.cs:281-306) | UpdatePlayButton, StartAttempt, HideFinalOverlay, RecomputeStopPoseIntervals, RestartFromZero, ClosePauseCameraScreens, ResetBodyCalibration | AttemptFeature явно (:2012-2026) | RecordCard, Media, Views, Profiles |
| IMediaActions — новая (MediaFeature.cs:90-123) | Pos, EndPreview, ApplyVideoLayout, EnsureMusicOpenedAsync, ApplySpeedSound, RemoveSpeedSound, FindVideo, FindMusic, MusicFromCatalog | MediaFeature явно (:178-199) | Attempt, RecordCard, Views |
| IHistoryActions — дополнена (HistoryFeature.cs:82-100) | AppendAttemptsForAll, HistoryPath, CatalogHistoryFields (EnsureHistory была) | HistoryFeature явно (:133-142) | Attempt, RecordCard, Media |
| IViewsActions — новая (ViewsFeature.cs:101-122) | CardViewCameras, CameraNumber, UpdateCardViewCamera, PopulateAngles, ApplySecondViewSource | ViewsFeature явно (:156-166) | Attempt, RecordCard |
| ILoginActions — дополнена (LoginFeature.cs:119-131) | ProfileLegM, ShowPreGame | LoginFeature явно (:201-206) | Attempt, Media, RecordCard |
| ISceneActions — новая (SceneFeature.cs:86-97) | CollectFloorSample, FloorHudLine | SceneFeature явно (:144-148) | Attempt |

Поверхности переданы отложенно параметром конструктора Func<IXxxActions>; свойство-получатель — вида private IRecordCardActions Card => cardFactory(); (имена свойств: Attempt, Card, Media, History, Views, Login, Scene). Конструкторы фич запоминают host, вид и Func; окно передаёт лениво: () => recordCard, () => mediaFeature, () => historyFeature, () => viewsFeature, () => login, () => sceneFeature, () => attemptFeature — по именам свойств окна (MainWindow.Card.cs:28-29, MainWindow.Play.cs:75-78, MainWindow.Media.cs:28-29, MainWindow.Views.cs:43-44, MainWindow.Advisor.cs:20, MainWindow.Profiles.cs:18-19, MainWindow.Settings.cs:25). Циклов ленивых свойств нет: ни один конструктор не зовёт переданные Func; по цепочке recordCard → attempt/media/history/views/login; attempt → card/media/history/login/views/scene; media → attempt/card/history/login; views → card/attempt/media; history → card; settings → card; Profiles → card/attempt — каждый Func резолвится только в момент вызова метода, свойство к моменту первого вызова уже присвоено.

Пункт 5 брифа: в IAttemptActions.ResetForNewRecord (AttemptFeature.cs:1955-1963) возвращены хвостовые комментарии двух прежних строк LoadRecord слово в слово из git show c05c357^:tools/player_trial/Features/RecordCardFeature.cs: у SetPauseMenu(false) — «новая запись: меню паузы закрыто, отметка отката и отсчёт сброшены (S103)», у countdownTimer.Stop() — «загрузка во время отсчёта «Приготовиться»: его конец не должен запустить трек (S102)».

### 3. Пересылки окна: убранные и оставленные

Убраны (не осталось вызовов — проверено поиском по всем файлам player_trial, включая Regression/ и Shots/; доказательство — сборка после удаления): MainWindow.Media.cs — EndPreview, EnsureMusicOpenedAsync, FindMusic, MusicFromCatalog; MainWindow.Views.cs — PopulateAngles, ApplySecondViewSource, CardViewCameras, CameraNumber (статическая); MainWindow.Journal.cs — HistoryPath, CatalogHistoryFields; MainWindow.Scene3d.cs — CollectFloorSample, FloorHudLine; MainWindow.Duo.cs — ProfileLegM. Итого 13.

Оставлены (зовут другие области окна и водители проверок и снимков): SetStatus, BackToLibrary, TitleEntry (MainWindow.Card.cs — зовут MainWindow.cs, MainWindow.Input.cs:992 и :831, MainWindow.Login.cs:121, Regression/CatalogRegression.cs ×7, DuoRegression.cs, PreGameRegression.cs ×5, UiRegression.cs ×3); UpdatePlayButton, StartAttempt, HideFinalOverlay, RestartFromZero, ClosePauseCameraScreens, ResetBodyCalibration (MainWindow.Play.cs — MainWindow.cs:1267-1414, MainWindow.Input.cs:825-1002, MainWindow.Capture.cs:233, Shots/GameShots.cs ×9, Regression/MusicRegression.cs, UiRegression.cs, PreGameRegression.cs); RecomputeStopPoseIntervals (MainWindow.PlayGate.cs — UiRegression.cs:640); ApplyVideoLayout (MainWindow.Media.cs — Duo.cs:316); ApplySpeedSound, RemoveSpeedSound, FindVideo, Pos (MainWindow.Media.cs — MainWindow.cs:1494, Capture.cs:568, Shots/GameShots.cs:333, Regression/MediaRegression.cs, UiRegression.cs); AppendAttemptsForAll, EnsureHistory (MainWindow.Journal.cs — Capture.cs:565, Startup.cs:386, PreGameRegression.cs ×5); UpdateCardViewCamera (MainWindow.Views.cs — Input.cs:1000); ShowPreGame (MainWindow.Login.cs — MainWindow.cs, Startup.cs, Duo.cs, DuoRegression.cs ×4, UiRegression.cs).

Явные реализации всех 42 проходных членов убраны из файлов окна (MainWindow.Card.cs, Play.cs, Media.cs, Views.cs, Advisor.cs, Profiles.cs, Settings.cs).

### 4. Сверка сохранности строк (скрипт, снимки до правки в .pm/before)

Построчный диф по девяти файлам Features (до/после; git diff --shortstat 1418c65 -- tools/player_trial/Features): добавлено 352 строки, удалено 111. Все 111 удалённых строк просмотрены построчно (полный список в выводе .pm/verify-passthrough.cjs -v): каждая — строка из таблицы замен (шимы host., объявления членов хост-интерфейсов, подписи конструкторов, инлайновые вызовы host., заголовочные комментарии секций, объявления классов с новой поверхностью); две «иные» удалённые строки — строки тела ResetForNewRecord (SetPauseMenu(false); countdownTimer.Stop();), получившие хвостовые комментарии. Расхождений вне строк замен: 0. Концы строк файлов не менялись (CRLF сохранён, проверено по всем 20 правленым файлам).

### 5. Тесты (tests/DanceLab.View.Tests)

Заглушки приведены в соответствие: из StubHost (RecordCard), StubMediaHost, FakeHost (Views), StubAttemptHost, RecordingHost (Profiles), StubSettingsHost, StubHistoryHost убраны члены снятых поверхностей. На каждую новую или дополненную поверхность — записывающая заглушка: RecordCardFeatureTests — StubMedia, StubHistory, StubViews, StubLogin; MediaFeatureTests — StubMediaCard, StubMediaHistory, StubMediaLogin и 7 новых членов в StubMediaAttempt; ViewsFeatureTests — FakeCard, FakeAttempt, FakeMedia; AttemptFeatureTests — StubAttemptCard, StubAttemptMedia, StubAttemptHistory, StubAttemptLogin, StubAttemptViews, StubAttemptScene; HistoryFeatureTests — StubHistoryCard; ProfilesFeatureTests — ProfilesCardStub, ProfilesAttemptStub и 3 члена в ProfilesHistoryStub, 2 в ProfilesLoginStub; SettingsFeatureTests — StubSettingsCard.

Факт «вызывающая фича зовёт член на прежнем месте»: обновлены прежние факты с переносом утверждений на новые заглушки (OpenRecord_ShowsCard, OpenRecord_UnknownSeq, StartFromCard_FirstStart, StartFromCard_SecondStart, BackToLibrary_ResetsPlaybackState — включая прежнюю проверку порядка «история до команды хода» по общему журналу, OnSpeedChanged, StartPreview_ShowsPreviewStateAndCalls, StopPreviewByButton_EndsPreviewWithExpectedCalls, WritePreviewRows_Duo, VoiceViewAngle_OnPause, SetViewsCount_SameCount, CountdownTick_AttemptRestart, CreateProfile_Solo, SelectProfile, SaveProfiles_Failure_ReportsStatus, профили OpenProfiles/CreateProfile/SelectProfile на ResetBodyCalibration, CatalogHistoryFields_FromCatalogEntry, CatalogHistoryFields_FromSeqNameWhenNoEntry, Settings save-failure) и добавлены новые факты: AttemptFeatureTests — FinalToTracks_CallsCardBackToLibrary (№19, Card.BackToLibrary после HideFinalOverlay), FinishPlayback_InPreview_CallsMediaEndPreview (№20, Media.EndPreview), FireStopPose_CallsMediaPosForDiag (№21, Media.Pos), OpenPauseCameraScreens_CallsViewsSurfaces (№22, Views.CardViewCameras и CameraNumber ×2), UpdateHud_CallsSceneFloorHudLine (№23, Scene.FloorHudLine); LoginFeatureTests — LoginActions_SurfaceMembers_ForwardToFeature (ILoginActions.ShowPreGame меняет ступень, ProfileLegM возвращает эталон трека).

### 6. Сборка и тесты

- dotnet build C:/work/dancelab-wt/dancept1/DanceLab.sln -v q -nologo -p:NuitrackNet=...: успешно, 0 предупреждений, 0 ошибок.
- dotnet test C:/work/dancelab-wt/dancept1/DanceLab.sln -p:NuitrackNet=... (одним вызовом): DanceLab.View.Tests — 589 пройдено / 0 не пройдено; DanceLab.Capture.Tests — 57 / 0; DanceLab.Core.Tests — 508 пройдено, 2 пропущено (владельческие фикстуры, пропуск штатный), 0 не пройдено. Неустойчивый GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не падал ни в одном из трёх прогонов — повтор с ожиданием 20 с не понадобился. Регрессии с окном и player_trial.exe не запускались (по брифу).

### 7. Не получилось / не подтвердил

- Число проходных членов: фактический счёт по таблице брифа — 42, не 41 (SetStatus сидит в семи хостах); сняты все 42.
- Вызов-на-прежнем-месте для двух членов не покрыт юнит-фактом (глубокие пути без окна): ILoginActions.ProfileLegM из AttemptFeature (путь StepUserBody требует сессию с кадрами и трек) и ISceneActions.CollectFloorSample из AttemptFeature (тот же путь). Поверхности объявлены и реализованы, вызовы на прежних местах (AttemptFeature.cs:443 и :439, внутренние :617 и :678) подтверждены чтением кода; ProfileLegM дополнительно покрыт реализационным фактом в LoginFeatureTests.
- Прогоны duo/ui/pregame из спеки не запускались: бриф запрещает запускать игру и регрессии с окном.

[11:50] Косметика после критика партии 7: правки только в комментариях (пункты А-В) и опечатка; отчёт будет дополнен разделом «Правки после критика партии 7».

### 8. Правки после критика партии 7

Косметика: правки только в комментариях (правило — комментарий не описывает отсутствующий код; комментарии-заголовки секций и документирующие комментарии поверхностей с ссылкой на задачу остались как есть). Каждая замена — ровно один раз, CRLF сохранён.

А. Окно — удалены комментарии-отметки на месте снятых членов (по две строки в каждом месте; сдвоенных пустых строк нет, форматирование как у соседних членов):
1. MainWindow.Card.cs — «Проходные члены к чужим фичам сняты…» (было около 91).
2. MainWindow.Play.cs — тот же комментарий (около 220).
3. MainWindow.Media.cs — тот же комментарий (около 45).
4. MainWindow.Views.cs — тот же комментарий (около 62).
5. MainWindow.Advisor.cs — «Проходной член к карточке записи снят…» (около 78; вместе с лишней пустой строкой).
6. MainWindow.Profiles.cs — «Проходные члены к ходу танца и карточке сняты…» (около 42).
7. MainWindow.Settings.cs — «Проходной член к карточке записи снят…» (около 84; вместе с лишней пустой строкой).
8. MainWindow.Scene3d.cs — заголовок блока пересылок возвращён к одной строке «// --- Пересылки: методы зовутся из других областей окна (Capture, Startup; шаблон, шаг 5) ---», предложения про снятые пересылки удалены (около 24-26).

Б. Фичи — возвращены нейтральные заголовки:
9. Features/RecordCardFeature.cs — IRecordCardHost: «// методы окна вне области».
10. Features/MediaFeature.cs — IMediaHost: «// --- Общее состояние приложения (живёт в окне) ---».
11. Features/ViewsFeature.cs — IViewsHost: «// члены окна вне области».
12. Features/SettingsFeature.cs — XML-комментарий конструктора перенесён с поля cardFactory перед конструктор; первое предложение дополнено: «Конструктор фичи запоминает только host, вид и отложенную поверхность карточки записи (Func&lt;IRecordCardActions&gt;); устройства окно отдаёт…» (дальше прежний текст слово в слово; «Func&lt;…&gt;» — экранированная запись внутри XML-комментария, в кодовой базе так же: «как Func&lt;IProfilesActions&gt;» в RecordCardFeature). Перед полем cardFactory — однострочный комментарий соседей: «// лениво: настройка зовёт карточку записи в ответ (правило 9, T111f5b3-2)».

В. Тесты:
13. SettingsFeatureTests.cs — опечатка: «настройка зовут строку состояния» → «настройка зовёт строку состояния».
14. AttemptFeatureTests.cs — «// Поверхности чужих фич — заглушки ниже (StubAttemptCard, StubAttemptMedia и другие).»
15. HistoryFeatureTests.cs — «// Поверхность карточки записи — заглушка StubHistoryCard ниже.»
16. MediaFeatureTests.cs — «// Поверхности чужих фич — заглушки StubMediaCard, StubMediaHistory, StubMediaLogin ниже.»
17. ProfilesFeatureTests.cs — «// Поверхности хода танца и карточки — заглушки ProfilesAttemptStub и ProfilesCardStub ниже.»
18. ViewsFeatureTests.cs — «// Поверхности чужих фич — заглушки FakeCard, FakeAttempt, FakeMedia ниже.»

Г. Отчёт: числа сверки строк в разделе 4 исправлены на фактические (git shortstat коммита задачи: 352 добавленных, 111 удалённых; две «иные» удалённые строки — строки тела ResetForNewRecord, получившие комментарии).

Проверка после косметики: dotnet build всего решения — успешно, 0 предупреждений, 0 ошибок; dotnet test решения одним вызовом — View 589/0, Capture 57/0, Core 508 пройдено + 2 штатных пропуска / 0. Поиск «сняты (T111f5b3-2)» и «снят (T111f5b3-2)» по tools/player_trial и tests/DanceLab.View.Tests — 0 совпадений. Слово «снят» осталось только в других смыслах (не про снимаемые члены этой задачи): документирующий комментарий поверхности SceneCheckHost «проходные члены сняты T111f5b3» (Features/SceneCheckFeature.cs:125 — комментарий поверхности прежней задачи T111f5b3, по правилу оставлен), а также «пауза снята», «снять выделение», «вопрос снят (T110aa)», «подписки окна сняты (T111f2b2)», «снять подготовленный звук (T106b)» и подобные в телах методов и регрессий — перечислены, к задаче T111f5b3-2 не относятся.
