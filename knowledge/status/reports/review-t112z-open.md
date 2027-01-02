# review-t112z-open: ревизия шести открытых строк T112z по коду main 3010c116 (2027-01-03, только чтение)

Статусы: «сделано», «частично», «не сделано», «не подтверждено» (по коду не проверить: нужен живой прогон или чтение data/). Пути сокращены: Shots/ = tools/player/Shots, Startup/ = tools/player/Startup, тесты = tests/DanceLab.View.Tests.

## T112z-e2 (arch-critic-t109-change.md:642)

| Требование | Статус | Доказательство файл:строка, коммит | Что осталось, файлы, прогон |
|---|---|---|---|
| 1. Последняя страница списка после Show(Records) | сделано | Startup/StartupProfileShots.cs:88-100 (library-full-last: Show, затем ShowLastPage, комментарий «T112z-e2»), :223-227 (records-page2: Show, затем TurnPage(1)); f5d93cef | только просмотр листов ведущим |
| 2. --camera2 в novideo-сочетаниях | не сделано | .pm/matrix_shots.sh:82 `[ "$views" = 2 ] && [ "$media" = video ] && keys="$keys --camera2 $CAM2"`: ключ подаётся только в video; CAM2=c03 есть только у SEQ_VIDEO (:21), у SEQ_NOVIDEO (:20) второго видео нет | .pm/matrix_shots.sh:82, 1-2 строки (решение ведущего: чем задан второй ракурс у записи без видео); живой прогон 4 сочетаний novideo обязателен; теста нет, View-тестом не проверяется |
| 3. Носитель к моменту снимков stop-pose, pause, preview без видео | сделано | Shots/GameScreenShotsCarrier.cs:20 (WaitsForOpenCarrier = pause, pause-menu, gesture-pause, preview), :39-69 WaitCarrierRunningForShot (ожидание MediaOk 15 с, Play при паузе :61-65), вызов Shots/GameScreenShots.cs:45; e785bfd1 (T112z-e2b), 848c932c | теста на ожидающий код нет: из тестов код снимков ссылается только ShotLadderStateTests.cs (grep ApplyPlan, WaitCarrierRunningForShot, ShowLoginTimeoutForShot); novideo подтверждается только прогоном |
| 4. Таймауты входа в фазе TimedOut | сделано | Shots/GameScreenShotsCarrier.cs:81-90 ShowLoginTimeoutForShot (login-timeout, login-timeout-new, ritual-timeout: блок ставится SetRitual явно), вызов Shots/GameScreenShots.cs:53; Startup/StartupLoginShots.cs:30-31, :44-60 (демо идёт до Phase == TimedOut); f5d93cef | причина расхождения в продукте не найдена (комментарий :75-77 «по коду не подтверждено»), снимок её обходит; теста нет |
| 5. Состояния «пауза вдвоём» и «итоги вдвоём» | сделано | Shots/GameScreenShots.cs:83-88 (pause-duo, final-duo), Startup/StartupRecordShots.cs:88-121 (лестница duo), tools/player/ShotStates.cs:31, Shots/ShotBeams.cs:16-18, .pm/matrix_shots.sh:23; f5d93cef, e785bfd1 | пересъёмка pause-duo, final-duo |
| 6. Пересъёмка затронутых состояний и листы | не подтверждено | data/ не читался (запрет брифа); .pm/out/explore-ui.md:35: последние листы data/preview/matrix/compare от 01.01.2027 04:49 | ведущий: матрица и листы после f5d93cef, e785bfd1, 8b274c0f, 6807e0dd, 848c932c, d7e2a220 |

## T112z-e2-e (arch-critic-t109-change.md:649)

| Требование | Статус | Доказательство файл:строка, коммит | Что осталось, файлы, прогон |
|---|---|---|---|
| 1. game-duo-lost одинаков во всех сочетаниях у источника (носитель идёт, игрок 2 потерян, игрок 1 движется, удержания стоп-позы нет) | сделано | Startup/StartupRecordShots.cs:111-119 (правое тело убрано через 1 с), .pm/matrix_shots.sh:80 (снимок через 4 с); Shots/ShotGameStatePlan.cs:90 (Playing, носитель идёт, цифры нет, Frozen), :67-85 (причина расхождения p2-v1-video); Shots/GameScreenShots.cs:196-215; 6807e0dd, 848c932c, d7e2a220; тесты ShotLadderStateTests.cs:81 GameDuoLost_PlayingStep_RunningCarrierNoCountdownNoMenu, :132 Plan_GameDuoLost_IsPlayingStepRunningCarrierNoDigitHoldFrozen | числовой сверки по записям не было (ShotGameStatePlan.cs:81-82), решает только пересъёмка |
| 2. Ожидание носителя по плану (CarrierRunning читает применяющий код) | сделано | Shots/ShotGameStatePlan.cs:53 (свойство), Shots/GameScreenShotsCarrier.cs:47-48 `var wantRunning = plan?.CarrierRunning == true;`; 848c932c; тесты ShotLadderStateTests.cs:92, :111, :132, :154 | нет |
| 3. Печать отказа при тайм-ауте ожидания без снимка в произвольном состоянии | частично | сделано для состояний с планом: Shots/GameScreenShotsCarrier.cs:54-59 (строка «FAIL носитель не открыт за 15 с, снимок не сделан»), Shots/GameScreenShots.cs:45-51 (Close, png не создаётся); не сделано в лестнице duo: Startup/StartupRecordShots.cs:109 `var mediaReady = await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));` результат не читается, :110 `window.SendKey(Key.R);` безусловно; game-duo, two-views-duo, pause-duo, final-duo без плана носитель не ждут (GameScreenShotsCarrier.cs:49-52) | StartupRecordShots.cs:109-110, 3-5 строк: отказ с той же строкой FAIL и выход без R; проверяется только живым прогоном (носитель, который не открывается); готового теста нет |
| 4. Комментарий StopPoseForShot по фактам 243 и 245 | сделано | Shots/GameScreenShots.cs:255-265 («Факт пересъёмки 245 ... пересъёмка 243 снята на коде T112z-e2-c»); d7e2a220 | нет |

## T112z-e2-c (arch-critic-t109-change.md:719)

| Требование | Статус | Доказательство файл:строка, коммит | Что осталось, файлы, прогон |
|---|---|---|---|
| 1. stop-pose детерминирован во всех сочетаниях (выдержка на идущем танце, меню паузы закрыто) | сделано | Shots/ShotGameStatePlan.cs:88; Shots/GameScreenShots.cs:101-102, :266-270 StopPoseForShot (ApplyPlan и UpdatePlayButton); Shots/GameScreenShotsCarrier.cs:100-123 ApplyPlan (StagePlay, SetPauseMenu(false), тики отсчёта остановлены, ShowCountdown(null), сброс трекеров); 8b274c0f, 848c932c; тесты ShotLadderStateTests.cs:20 StopPose_PlayingStep_IsRunningDanceWithClosedMenu, :92 Plan_StopPose_IsPlayingStepRunningCarrierNoDigit, :154 Plan_AgreesWithPlayStepPredicates | ApplyPlan тестом не покрыт (тесты проверяют чистый план); одинаковость в 8 сочетаниях подтверждается только пересъёмкой |
| 2. countdown детерминирован (цифра на стоящем носителе) | сделано | Shots/ShotGameStatePlan.cs:89 (Countdown, носитель стоит, тики остановлены, цифра 3); Shots/GameScreenShots.cs:92-93, :189-193; Shots/GameScreenShotsCarrier.cs:104-113; 848c932c; тесты ShotLadderStateTests.cs:40 Countdown_CountdownStepHaltsCarrier_PlayingDoesNot, :111 Plan_Countdown_IsCountdownStepHaltedCarrierWithDigitThree | носителя не ждёт (GameScreenShotsCarrier.cs:49-52: StartAttempt до открытия записи в медленном сочетании не исключён), проверка живым прогоном; готового теста нет |

## T112z-e2-d (arch-critic-t109-change.md:720)

| Требование | Статус | Доказательство файл:строка, коммит | Что осталось, файлы, прогон |
|---|---|---|---|
| 1. Определения состояний лестницы в чистой функции плана с тестами (шаг носителя, меню, носитель, отсчёт, цифра, выдержка) | сделано | Shots/ShotGameStatePlan.cs:32-65 (PlayStep, CarrierRunning, PauseMenuOpen, CountdownTicks, CountdownDigit, StopPoseHold), :86-92 Plan (stop-pose, countdown, game-duo-lost); применение Shots/GameScreenShotsCarrier.cs:100-135 ApplyPlan; 848c932c; тесты ShotLadderStateTests.cs:92 Plan_StopPose_IsPlayingStepRunningCarrierNoDigit, :111 Plan_Countdown_IsCountdownStepHaltedCarrierWithDigitThree, :132 Plan_GameDuoLost_IsPlayingStepRunningCarrierNoDigitHoldFrozen, :154 Plan_AgreesWithPlayStepPredicates (Theory) | планы заданы трём состояниям из 13 игровых (ShotGameStatePlan.cs:91 `_ => null`); ApplyPlan тестом не покрыт |
| 2. Цифра в stop-pose задана явно | сделано | Shots/ShotGameStatePlan.cs:88 (countdownDigit: null), Shots/GameScreenShotsCarrier.cs:114-118 (CountdownRemaining = 0, ShowCountdown(null)); тест ShotLadderStateTests.cs:92 | нет |
| 3. Устаревшие комментарии и ссылки | частично | правки не до конца: Shots/ShotGameStatePlan.cs:76 и Shots/GameScreenShots.cs:204 ссылаются на «GameScreenShots.cs:49» (там теперь window.Close(); окно 600 мс на :55); ShotGameStatePlan.cs:81 «.pm/matrix_shots.sh:81» (ключ --camera2 на :82); Startup/StartupProfileShots.cs:114 «(Shots/GameShots.cs)» (файл теперь Shots/GameScreenShots.cs); Shots/GameScreenShots.cs:5 «ApplyGameStateForShot (110 строк кода)» (метод на :62-116); ссылки на другие файлы (AttemptStopPoseOps.cs:101-107, DuoAttemptRunner.cs:227, StopPoseHoldView.cs:81-89, TuningSettings.cs:18, Navigation.cs:86-89, :126) не сверялись | 5 правок в 4 файлах, вид проверки: тесты View (сборка), живой прогон не нужен |
| 4. Отчёт задачи | сделано (файл) | knowledge/status/reports/T112z-e2-d.md существует (ls); содержание не читал | ведущему сверить отчёт с кодом |
| 5. Одинаковость game-duo-lost по пересъёмке 243 | не подтверждено | код: Shots/ShotGameStatePlan.cs:90, Shots/GameScreenShots.cs:196-215 (заморозка тика позы); комментарий GameScreenShots.cs:201-202, :259-260: расхождение p2-v1-video снято пересъёмкой 245; снимки data/preview/matrix не читались | просмотр 4 снимков game-duo-lost (p2-v1-video, p2-v2-video, p2-v1-novideo, p2-v2-novideo) |

## Перечень состояний снимков: matrix_shots.sh против кода (T112z-e2, T112z-e2-e)

1. Списки совпадают: .pm/matrix_shots.sh:27 PRE_GAME (66 имён) = tools/player/ShotStates.cs:16-35 PreGameShotStates; matrix_shots.sh:28 IN_GAME (13 имён) = ShotStates.cs:39-44 InGameShotStates; порядок тот же.
2. Игровые 13: play, pause, pause-menu, countdown, final, camera, camera-view-pause, stop-pose, two-views, two-views-no-video, gesture-pause, start-gate, preview; случаи Shots/GameScreenShots.cs:64-113 покрывают 12 (play без случая).
3. До игры 66: Startup/StartupLoginShots.cs:16-106 (11: login, login-count, login-known, login-new, login-timeout, login-timeout-new, ritual-timeout, login-remeasure, scene-check, scene-check-empty, login-suggest); Startup/StartupDuoShots.cs:13-68 (3: login-duo, login-duo-confirm, login-duo-result); Startup/StartupRecordShots.cs:19-121 (15: record, record-card, camera-view, camera-view-page2, record-card-duo, camera-view-second, views, preview-offer, preview-done, record-duo, game-duo, game-duo-lost, two-views-duo, pause-duo, final-duo); Startup/StartupProfileShots.cs:17-252 (34 поимённо и 3 через default на :251: library, records, voice-heard).
4. Есть по требованиям строк: pause-duo (Shots/GameScreenShots.cs:83-84), final-duo (:86-87), последняя страница списка library-full-last (Startup/StartupProfileShots.cs:97-100), records-page2 (:223-227, вторая страница), game-duo-lost, stop-pose, countdown, таймауты login-timeout, login-timeout-new, ritual-timeout.
5. Нет: two-views-no-video в novideo (пропуск .pm/matrix_shots.sh:65, запись зашита в Shots/GameScreenShots.cs:23-24); --camera2 в novideo (matrix_shots.sh:82); состояний вдвоём stop-pose, countdown, gesture-pause нет (строки их не требуют).
6. Фильтры матрицы: duo только при players=2 (.pm/matrix_shots.sh:62), сольо-вход только при players=1 (:63), two-views только при views=2 (:64).
7. CarrierRunning: свойство Shots/ShotGameStatePlan.cs:53, читает Shots/GameScreenShotsCarrier.cs:47-48; true у stop-pose и game-duo-lost: ожидание MediaOk 15 с (:54), при паузе StagePlay(Playing) и media.Play() (:61-65); false у countdown и отсутствие плана дают выход без ожидания (:49-52), кроме WaitsForOpenCarrier (:20: pause, pause-menu, gesture-pause, preview ждут только открытия). В ApplyPlan носитель не подводится (:98-99).
8. StopPoseForShot: Shots/GameScreenShots.cs:266-270, только ApplyPlan(plan) и UpdatePlayButton(); состояние задаёт план Shots/ShotGameStatePlan.cs:88 и ApplyPlan из Shots/GameScreenShotsCarrier.cs:100-123.

## T112z-e4 (arch-critic-t109-change.md:644)

| Требование | Статус | Доказательство файл:строка, коммит | Что осталось, файлы, прогон |
|---|---|---|---|
| Ореолы целей жеста совпадают с кнопками (геометрия зон, S95) | частично | шапка сделана в T112z-e4-a и e4-c: HeaderVoiceHalosTests.cs:176-182 (центр плашки в центре зоны, допуск 2 px), LayoutFitsAsserts.HeaderZones.cs:19-35, :41-61 (ореолы попарно не пересекаются, зазор 0,10 H), LayoutFitsAsserts.cs:158-162 (зона плашки не уже кнопки), :165-167 (высота зоны 0,17 H); остальное поле: только HaloLayoutTests.cs:43-55 StripZoneKeepsButtonWidth (зона полосы шириной в кнопку, точность 5 px, синтетические цели) и :27 PlainZoneGrowsToMinSideKeepingOrder; поэкранной проверки «зона накрывает свою кнопку» для рядов и полос не найдено (LayoutFitsTargets.cs:74-84, :110-118 строят Bound и Zone без утверждения); коммита с именем T112z-e4 в `git log --grep` нет (попадают только docs c1334ffe, c934b22c) | тест View, живой прогон не нужен: в регрессии раскладки для каждой цели каталога утверждение «центр зоны в центре кнопки (2 px), зона содержит кнопку», tests/DanceLab.View.Tests/LayoutFitsAsserts.cs (помощник ~15 строк) и вызов рядом с AppendFieldCollisionProblems (:94); снимок styles-edge по строке |

## T112z-e4-a (arch-critic-t109-change.md:645)

| Требование | Статус | Доказательство файл:строка, коммит | Что осталось, файлы, прогон |
|---|---|---|---|
| 1. Плашки центрированы в своих зонах (допуск 2 пикселя) | сделано | LayoutFitsAsserts.HeaderZones.cs:19-35 AppendPlateZoneCenterProblems (tolerance = 2.0), вызов LayoutFitsAsserts.cs:152; HeaderVoiceHalosTests.cs:94, :176-182; c091fc2e | экраны Login и Settings вне перечня (пункт 5) |
| 2. Ореолы не накрывают другие цели и не вложены (значок микрофона вне ореола «‹ Главное») | сделано | HeaderVoiceHalosTests.cs:92 AssertMicAndCaptionOutsideHalos (:150-159), :93 AssertHalosDoNotOverlap (:162-173, попарно); LayoutFitsAsserts.HeaderZones.cs:41-61; «другие цели» проверены как микрофон, его подпись, прочие ореолы шапки и зазор до ряда 1 (LayoutFitsAsserts.cs:171-177); c091fc2e, d79f92c7 | нет |
| 3. Подпись микрофона вне ореолов | сделано | HeaderVoiceHalosTests.cs:156-157; d79f92c7, b675cde7, 209443d9, 0c7197c5 | нет |
| 4. Ширина зоны плашки и зазоры по S141 | сделано | зазор 0,10 H литералом: LayoutFitsAsserts.cs:136-139, LayoutFitsAsserts.HeaderZones.cs:53-57; высота полосы 0,17 H числом: LayoutFitsAsserts.cs:140-142, :165-167; ширина зоны не меньше max(MinZone, ширина кнопки): LayoutFitsAsserts.cs:158-162; d79f92c7 | проверено «не уже кнопки», равенства ширины нет; букву S141 по метке в specs/player не открывал (grep метки пуст) |
| 5. Регрессия по всем экранам до игры | частично | HeaderVoiceHalosTests.cs:34-47 VoiceScreens: NarrowScreens (LayoutFitsCatalogData.Screens.cs:39-76, 37 меток) без «Главное меню» плюс VoiceScreensExtra (:132-138, 4 метки) = 40 экранов в двух ширинах (1320 и 990); AppendPlateRuleProblems зовёт только LayoutFitsNarrowTests.cs (grep), то есть ширина 990 и без экранов вне NarrowScreens; не покрыты: Settings с второй страницей (страниц настроек нет ни в NarrowScreens, ни в VoiceScreensExtra; SettingsScreenTests.cs:38, :73, :104 проверяют тексты и команду, не геометрию), Login (без блока голоса по S86, S88; в каталоге плашек его тоже нет), вкладка «Продвинутые» (library-advanced), шаги обучения кроме наведения и кивка, ряд второго ракурса (только BandScreensExtra, :102-108) | каталог: 3-6 строк в LayoutFitsCatalogData.cs или .Screens.cs (Настройки, обе страницы; вход по решению ведущего); готовые Theory подхватят сами; живой прогон не нужен |

### Тесты геометрии ореолов и плашек: что утверждают
- HeaderVoiceHalosTests.cs:85 VoiceScreen_MicAndCaption_OutsideHeaderHalos (Theory, 80 кейсов): микрофон и подпись найдены (:90); плашек не меньше двух, кроме «Полная настройка: показы точек» (:91, :134-146); микрофон и подпись вне каждого ореола (:92); ореолы попарно не пересекаются (:93); центры плашек в центрах зон с допуском 2 px (:94, :176-182).
- HeaderVoiceHalosTests.cs:67 VoiceScreenCatalog_Labels_WithoutDuplicates: метки каталога без повторов. LayoutFitsNarrowTests.cs:43 NarrowRoot990_PlayAreaRule и перебор NarrowScreens (:51): AppendPlateRuleProblems (LayoutFitsAsserts.cs:133) собирает плашки строки 0, центр в центре зоны, «Нет» вне ряда 0, ширина не меньше кнопки, высота 0,17 H, зазор до ряда 1, ореолы не пересекаются и не ближе 0,10 H; AppendFieldCollisionProblems (:94) смотрит цели основного поля (S141). HintAboveBandZoneTests.cs:27-47: строка подсказки над зонами полосы (T112z-e4-b).

## Блокирует
1. Пусто: неверного поведения продукта по шести строкам не найдено.

## Стоит поправить
1. Startup/StartupRecordShots.cs:109-110: результат ожидания носителя не читается, `window.SendKey(Key.R);` идёт и без открытого носителя; game-duo, two-views-duo, pause-duo, final-duo снимаются в произвольном состоянии без строки отказа (T112z-e2-e, пункт 3).
2. Устаревшие ссылки: Shots/ShotGameStatePlan.cs:76, :81; Shots/GameScreenShots.cs:204, :5; Startup/StartupProfileShots.cs:114 (T112z-e2-d, пункт 3).
3. --camera2 в novideo не подаётся (.pm/matrix_shots.sh:82); строка T112z-e2 (пункт 2) не закрыта.
4. Settings (обе страницы) и Login вне каталога проверок шапки (T112z-e4-a, пункт 5); поэкранной проверки «зона накрывает свою кнопку» для рядов и полос нет (T112z-e4).
5. Код ApplyPlan и WaitCarrierRunningForShot тестами не покрыт: ShotLadderStateTests.cs проверяет только чистый план (T112z-e2-d, пункт 1).

## Заметки
1. Бриф называет перечень экранов tools/player/Screens.cs:18-81; в main такого файла нет, enum PreGameScreen лежит в src/DanceLab.Core/Flow/Screens.cs:18-81 (23 экрана и Stub).
2. Спека :657 говорит «36 экранов, 72 кейса»; сейчас 40 меток и 80 кейсов (LayoutFitsCatalogData.Screens.cs:39-76, :132-138; HeaderVoiceHalosTests.cs:39-46): каталог вырос, число устарело.
3. countdown, start-gate, two-views, final не ждут открытия носителя (Shots/GameScreenShotsCarrier.cs:49-52): в медленном сочетании снимок может встать раньше загрузки записи; проверяется только прогоном.
4. Отказ носителя попадает в журнал матрицы дважды: строка продукта уходит в tmp и дописывается через cat (.pm/matrix_shots.sh:94), строка скрипта «FAIL exit=... png missing» печатается на :92; счёт отказов верный.
5. Существование отчётов задач доказано только ls knowledge/status/reports (T112z-e2.md, T112z-e2-c.md, T112z-e2-d.md, T112z-e2-e.md, T112z-e4-a.md); их содержание не читано.
6. Тексты S95 и S141 по меткам не открывал; выводы по ним даны по формулировкам в комментариях тестов.

## Сводка
Сделано 16, частично 4, не сделано 1, не подтверждено 2 из 23 требований. По строкам (сделано/частично/не сделано): e2 4/0/2, e2-e 3/1/0, e2-c 2/0/0, e2-d 3/1/1, e4 0/1/0, e4-a 4/1/0; в третье число входят «не сделано» и «не подтверждено» (e2: --camera2 и пересъёмка; e2-d: одинаковость game-duo-lost).

Предлагаемые минимальные задачи:
1. T112z-e2-f. Отказ лестницы duo без снимка: Startup/StartupRecordShots.cs:109-110 читает mediaReady, печатает строку FAIL как Shots/GameScreenShotsCarrier.cs:57 и выходит без R (3-5 строк). Проверка: тесты View в копии, прогон матрицы p2.
2. T112z-e2-g. --camera2 в novideo: .pm/matrix_shots.sh:82 (1-2 строки) либо запись отказа в спеке с причиной (у SEQ_NOVIDEO нет второго видео). Проверка: прогон 4 сочетаний novideo, просмотр two-views-duo.
3. T112z-e2-h. Устаревшие ссылки: Shots/ShotGameStatePlan.cs:76, :81; Shots/GameScreenShots.cs:204, :5; Startup/StartupProfileShots.cs:114 (5 строк). Проверка: тесты View в копии.
4. T112z-e2-i. Пересъёмка и листы ведущим после d7e2a220 (stop-pose, countdown, game-duo-lost, pause-duo, final-duo, login-timeout, login-timeout-new, ritual-timeout) и галочки на строках e2, e2-e, e2-c, e2-d; без кода.
5. T112z-e4-d. Утверждение «центр зоны в центре кнопки (2 px), зона содержит кнопку» для целей рядов и полос на всех экранах каталога: LayoutFitsAsserts.cs (помощник около 15 строк) и вызов. Проверка: тесты View в копии.
6. T112z-e4-e. Каталог проверок шапки: экран настроек и вторая страница, вход по решению ведущего: LayoutFitsCatalogData.cs, LayoutFitsCatalogData.Screens.cs (3-6 строк). Проверка: тесты View в копии.
7. T112z-e2-j (по усмотрению ведущего). Тест применяющего кода ApplyPlan и WaitCarrierRunningForShot, если в тестах View есть каркас окна; иначе пункт закрывается прогоном задачи e2-i.

Просмотрено: specs/player/arch-critic-t109-change.md:636-725; .pm/briefs/audit/review-t112z-open.md; .pm/out/explore-ui.md; .pm/matrix_shots.sh; tools/player/ShotStates.cs; tools/player/Shots/ShotGameStatePlan.cs, GameScreenShots.cs, GameScreenShotsCarrier.cs, PreGameShots.cs; tools/player/Startup/StartupProfileShots.cs, StartupRecordShots.cs, StartupLoginShots.cs, StartupDuoShots.cs; src/DanceLab.Core/Flow/Screens.cs:14-84; tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs, LayoutFitsCatalogData.Screens.cs, LayoutFitsAsserts.HeaderZones.cs целиком и grep по LayoutFitsAsserts.cs, LayoutFitsTargets.cs, HaloLayoutTests.cs, LayoutFitsNarrowTests.cs, SettingsScreenTests.cs, ShotLadderStateTests.cs; git log, git log -S, git show --stat — 30 вызовов.
