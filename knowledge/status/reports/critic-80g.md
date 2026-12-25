# Второй контур, партия 80g

(заполняется по ходу)

## Ход проверки (заполняется по ходу)

Независимые замеры до cc-таблиц (рабочее дерево копии, locfile.cjs): все новые и правленые файлы
в норме 200 кроме исходников длинных цепочек (PreGameChrome.Profiles.cs 165 сейчас,
MainWindow.cs 399 сейчас, MainWindow.Input.cs 135 сейчас, MainWindow.Startup.cs 170 сейчас:
поздние шаги цепочек ужали их после коммитов этой партии).

Новые тесты (файлы в tests/, grep по [Fact] и по new Тип(): PagingTests 2 факта (перенесённые),
ProfileContentBuilderTests 7 (7 через new ProfileContentBuilder), LoginEntryStepTests 6,
TrackClockTests 7 (7), GesturePosePickerTests 6 (6), VoiceGateTests 6 (6), UiModeSwitcherTests 6 (6).
Размеры всех тестовых файлов 105-198, до 200.

git-проверки разборов ведущего:
- tf2: класс ProfilesLibraryTests объявлен public partial в ProfilesLibraryTests.cs:21 и Helpers.cs:14.
- pr3: IProfileContentHost.ProfileStatusText { get; set; } (ProfileContentBuilder.cs:35), тело пишет
  и тут же читает (строки 78-79) - отклонение get+set подтверждено.
- lf4: конструктор LoginEntryStep без IPreGameFlow (LoginEntryStep.cs:35-37); [Fact] 6, среди имён
  фактов ShowPreGame и ApplyStage нет (единственное вхождение ShowPreGame в тесте - заглушка ILoginView).
- st3: CamTrackLoader.cs в tools/player_trial не создан (git ls-tree -r 1f733a5c: нет).
- mw1: RepoRoot объявлен internal static в MainWindow.Other.cs:38, в WindowJournal.cs:31-32 обращение
  MainWindow.RepoRoot() - отклонение подтверждено (доступ через экземпляр дал бы CS0176).
- in2: в Features/UiModeSwitcher.cs на коммите 8311253b нет ни одного вхождения "paused".
- af6: строк с "IAttemptActions." в AttemptFeature.cs 19, из них одна комментарий, 18 явных
  реализаций - число 18 подтверждено (бриф вел 7, исполнитель и ведущий исправили).
- Файлы коммитов совпадают с перечнями в отчётах исполнителей (git show --name-only).

## Результаты по задачам (cc-таблицы и строки MISSING)

Задача 1 (6d3170d1, tf2):
- 1: подтверждено. Таблица: A PagingTests 0->108, A Helpers 0->105, M ProfilesLibraryTests.cs 325->179,
  звёздочек нет (cc_6d3170d1.txt строки 7-9).
- 2: подтверждено. Отчёт 179/105/108, фактов всего 7; cc: M 7->5 фактов, A 0->2, delta 0.
- 3: подтверждено. cc строка 13: wsonly 0.
- 4: подтверждено (пусто). Скрипт: "word-for-word check not run: source -, new types 0" (нет новых
  типов; новый код в tests). Сверку строк делал ведущий split_norm: не совпала одна строка,
  объявление класса: подтверждено git grep: ProfilesLibraryTests.cs:21 и Helpers.cs:14 - public partial.
  Классов (г) нет.
- 5: подтверждено. Новых типов нет; новые файлы - части тестового класса (partial того же имени).
- 6: подтверждено. Пункт про partial (см. 4); wsonly 0 в отчёте ведущего совпадает с cc.
- 7: подтверждено. Новых типов нет; PagingTests 2 факта (перенесённые), 108 строк кода.

Задача 2 (8f28f777, pr3):
- 1: подтверждено. Таблица: тест 0->129 без звезды, исходник 384->273* (звезда у исходника; текущее
  состояние PreGameChrome.Profiles.cs 165, норму дала более поздняя задача цепочки pr4/pr5: locfile 165),
  новый ProfileContentBuilder.cs 0->162 без звезды.
- 2: подтверждено. Отчёт: 384->273, 162, тест 129, View 2382->2389; cc: те же, delta 7.
- 3: подтверждено. cc строка 13: wsonly 0.
- 4: подтверждено. MISSING 26: (а) 7 строк (объявление класса с новой поверхностью + 6 заголовков
  методов, ставших переходниками или методами типа), (б) 19 строк читателей (contentPanel, profileCard,
  selectedProfileId, profileStatusText, profileState, editorNameField через поверхность host.X),
  (в) 0, (г) 0. Каждая строка имеет место в surplus (переходники, явная реализация IProfileContentHost,
  тела с ContentPanel/ProfileStatusText/EditorNameField).
- 5: подтверждено. cc строка 16: ProfileContentBuilder: unique.
- 6: подтверждено. Оба отклонения ведущего по коду: ProfileStatusText { get; set; } в поверхности
  (ProfileContentBuilder.cs:35, тело пишет и тут же читает: строки 78-79); кисть прошла поверхностью:
  Brush IProfileContentHost.ColorBrush(string) (split surplus строка 62/75).
- 7: подтверждено. ProfileContentBuilderTests: 7 фактов, 129 строк, 7 вызовов new ProfileContentBuilder.

Задача 3 (6d576236, lf4):
- 1: подтверждено. Таблица: тест 0->198, LoginEntryStep 0->199, LoginFeature 346->193, звёздочек нет.
- 2: подтверждено. Отчёт и ведущий: 346->193, 199, 198, View 2382->2388; cc: те же, delta 6.
- 3: подтверждено. cc строка 13: wsonly 0.
- 4: подтверждено. MISSING 40: (в) 24 строки - снятые мёртвые свойства-переходники (stage, lastRitualState,
  uiMode, loginSlots, ritual, ritualT, leaderT, ritualFrozen, ritualLastTickUtc, ritualMatch, ritualDemo,
  duoRitual, duoRitualState, duoRitualMatch, duoRitualFinished, duoSlotProfiles, duoSoloAsked,
  duoSlotChoosing, duoSlotCreating, duoConfirmDeclined, duoLoginDemo, LoginDemoPeople, playRoot,
  ritualLeader); (а) 13 строк - 11 перепривязанных переходников (host.Session -> Session и т.п.:
  session, opts, profiles, track, duo, playersCount, ritualFinished, ritualMeasures, remeasureProfileId,
  duoDemoRightBodyId, DuoDemoLeftId) плюс DuoHeaderText и FillDemoPlayer (перепривязаны с host. на
  прямой вызов); (б) 3 строки - host.ApplyKnownBuilds(), StepRitualDuo(dt), StepRitual(dt) (новые:
  duoStep.StepRitualDuo(dt, answers.ApplyDuoAnswer), solo.StepRitual(dt)). (г) 0. Проверка (в): имена
  снятых членов встречаются на коммите только как члены других типов (LoginEntryStep, LoginDuoStep,
  DuoLogin, окно) - однофамильцы; компиляция зелёная.
- 5: подтверждено. cc: LoginEntryStep: unique.
- 6: подтверждено. IPreGameFlow нет в конструкторе (LoginEntryStep.cs:35-37); фактов на ShowPreGame и
  ApplyStage нет: [Fact] 6, имена не содержат ShowPreGame/ApplyStage (вхождение ShowPreGame в тесте -
  заглушка ILoginView). Замечание ведущего про 24 снятых: число 24 подтверждено по списку MISSING.
- 7: подтверждено. LoginEntryStepTests: 6 фактов, 198 строк, тип строится конструктором (1 прямой
  new LoginEntryStep в хелпере теста).

Задача 4 (1f733a5c, st3):
- 1: подтверждено с оговоркой. Таблица: тест 0->124, TrackClock 0->106 без звёзд; исходник
  MainWindow.Startup.cs 346->299* (звезда у исходника; текущее состояние 170: поздний шаг st4 довёл
  до нормы, locfile 170).
- 2: неверно (частично). Размеры исходника и типа совпадают (346->299, 106), delta 7 совпадает,
  но размер нового теста в отчёте 122, а в cc-таблице 0->124. Число фактов 7 совпадает.
- 3: подтверждено. cc строка 13: wsonly 0.
- 4: подтверждено. MISSING 24: (а) 4 строки (объявление класса с ITrackClockHost, заголовки SceneDt,
  RestartDiag, GuardRestartClock - стали переходниками), (б) 20 строк читателей (startGate, mediaOk,
  fallbackClock, switchingCamera, lastVideoSeconds, musicEnded, musicEndSeconds, musicTailClock,
  media.Position, restartClockGuardUtc, restartClockStartUtc, speedFactor, restartClockFixes,
  restartDiagLines через поверхность), (в) 0, (г) 0.
- 5: подтверждено. cc: TrackClock: unique.
- 6: подтверждено. CamTrackLoader не создан (git ls-tree: нет файла); члены окна не открывались:
  диф коммита не содержит замен private -> internal у членов окна (только объявление класса,
  переходники и новые члены типа; ClockSeconds был internal раньше, пометка прежняя).
- 7: подтверждено. TrackClockTests: 7 фактов, 124 строки, 7 вызовов new TrackClock.

Задача 5 (b70c46ea, mw1):
- 1: не подтвердил (частично). Звёзд у новых файлов нет (WindowJournal 56, WindowKeys 66), но звёзды
  у исходника MainWindow.cs 689->595* и у задетого MainWindow.Input.cs 577->577*. Текущее состояние
  MainWindow.cs 399 строк кода: норму 200 не достигнута (цепочка mw2-mw4 остановилась на 399), звезда
  у исходника по правилу пункта 1 не оправдана. Input.cs: текущее 135, норму дали поздние задачи
  (in2/in3/in4), это файл не-исходник, задет однострочной сменой доступности.
- 2: подтверждено. Отчёт: 689->595, 56, 66, фактов нет; cc: те же, delta 0, View 2400.
- 3: подтверждено. cc строка 17: wsonly 0 (pairs 128, same 0).
- 4: подтверждено. MISSING 5: (а) 2 (объявление поля keyboardInput: private -> internal readonly с
  пометкой; подписка PreviewKeyDown += (s,e) => ... стала однострочной обёрткой), (б) 2 (RepoRoot() ->
  MainWindow.RepoRoot() в двух строках Path.Combine), 1 строка "};": закрывашка прежней лямбды,
  та же перестройка, что строка подписки. (в) 0, (г) 0.
- 5: подтверждено. cc: WindowJournal: unique, WindowKeys: unique.
- 6: подтверждено. RepoRoot объявлен internal static в MainWindow.Other.cs:38 (доступ через экземпляр
  невозможен, CS0176); в WindowJournal.cs:31-32 обращение MainWindow.RepoRoot(). Отметка ведущего
  "поведение проверяется прогоном с окном после слияния волны" - механически вне копии, не проверял.
- 7: подтверждено (пусто). Тестовых файлов в коммите нет: частный бриф (пункт 5) прямо освобождал от
  новых фактов (типам нужно настоящее окно); regрессии клавиш и журнала гоняет ведущий после слияния.

Задача 6 (8311253b, in2):
- 1: подтверждено. Таблица: три новых типа 78/105/69 без звёзд, три теста 140/158/168 без звёзд;
  исходник MainWindow.Input.cs 577->515* (звезда у исходника; текущее состояние 135: поздние шаги
  in3/in4 довели до нормы, locfile 135).
- 2: подтверждено. Отчёт: 577->515, 78/69/105, тесты 140/168/158, View 2395->2413; cc: те же, delta 18.
- 3: подтверждено. cc строка 17: wsonly 0 (pairs 275, same 8).
- 4: подтверждено. MISSING 61: (а) 1 (объявление класса с тремя новыми поверхностями), (в) 1
  (снятая мёртвая пересылка UpdatePauseEdgePager: git grep -w на коммите даёт только члены другого
  типа EdgePagerDriver и его теста), (б) 59 строк читателей (session, duoSlotChoosing, duoSlotCreating,
  loginSlots, gesturePersonId, gestureMenuSlots, gestureMenuSec, stage, voiceFrozen, uiMode, paused,
  countdownRemaining, voice, journal, inputOptions, voiceInput, preGame, playRoot, modeBox, bars, game,
  hudPlate, ghost, views, duoViews, videoPanel, ghostPanel, ringButtons, zoomSlider, follower, SetStatus,
  opts через поверхности host.X), (г) 0.
- 5: подтверждено. cc: GesturePosePicker: unique, UiModeSwitcher: unique, VoiceGate: unique.
- 6: подтверждено. Ориентир 380-430 не достигнут: факт 515 на коммите (cc строка 13), совпадает с
  отчётом; SetUiMode не читает паузу: в Features/UiModeSwitcher.cs на коммите 0 вхождений "paused";
  отклонение про голос (NoModel раньше allowed) - рассуждение, кода не касается. Замечание ведущего
  про цену поверхностей - вне кода.
- 7: подтверждено. Три теста по 6 фактов, 140/158/168 строк, каждый через new GesturePosePicker /
  new VoiceGate / new UiModeSwitcher (6 вызовов в каждом файле).

Задача 7 (a1403e1a, af6):
- 1: подтверждено. Таблица: AttemptFeature.cs 234->176 (без звезды), AttemptParts.cs 0->104 (без звезды).
- 2: подтверждено. Отчёт и ведущий: 234->176, 104, новых фактов нет, View 2413; cc: те же, delta 0.
- 3: подтверждено. cc строка 12: wsonly 0 (pairs 196, same 4).
- 4: подтверждено. MISSING 145: (а) 2 (объявление класса AttemptFeature с IAttemptCoreActions; CoverageOk
  фичи заменён лямбдой comparison => host.CoverageOk в AttemptParts), (в) 39 (16 объявлений снятых
  полей строк 3-18, объявления playback/restart 30-31 - стали локальными переменными типа, 16
  присваиваний снятых полей в конструкторе 32-47, 5 свойств Card/Media/History/Login/Views 64-68),
  (б) 104 (10 свойств-пересылок с целью parts.State/parts.Flags: surplus 160/163/170; 16 строк тела
  конструктора 48-63 с лямбдами core.X; 67 однострочных переходников 69-135 с целью parts.X; 7 явных
  реализаций IAttemptActions => parts.Commands.X; 4 строки StopPoseIntervals => parts.StopPoseOps.X),
  (г) 0.
- 5: подтверждено. cc строка 15: AttemptParts: unique (IAttemptCoreActions живёт в том же файле).
- 6: подтверждено. 18 явных реализаций IAttemptActions на коммите (строк с "IAttemptActions." 19,
  одна из них комментарий), бриф вел 7 - исправление исполнителя и ведущего верно; пересылок
  однострочных около 70 (67 в диапазоне 69-135), бриф вел «восемьдесят с лишним» - порядок тот же.
- 7: подтверждено (пусто). Тестовых файлов в коммите нет: частный бриф не требовал новых фактов
  (AttemptParts - сборка графа); число фактов проектов прежнее.

## Сводка по строкам MISSING (классификация)

| Задача | (а) | (б) | (в) | (г) |
|---|---|---|---|---|
| tf2 | - | - | - | - (скрипт не запускал: новых типов нет; ведущий: 1 строка, объявление класса стало partial, подтверждено git grep) |
| pr3 | 7 | 19 | 0 | 0 |
| lf4 | 13 | 3 | 24 | 0 |
| st3 | 4 | 20 | 0 | 0 |
| mw1 | 2 | 2 | 0 | 0 (ещё 1 строка "};": закрывашка прежней лямбды подписки, та же перестройка) |
| in2 | 1 | 59 | 1 | 0 |
| af6 | 2 | 104 | 39 | 0 |

Строк класса (г), требующих объяснения, нет ни в одной задаче.

## Сторонние находки (вне чек-листа)

- Отчёт in2: секции «Неверно или неточно» и «Пропущено» продублированы пустыми (строки 96-102 файла), косметика.
- Отчёт lf4: «сняты 24» и ниже «сняты 25 ... (24)» в одном файле; итог верен (24 по MISSING), формулировка двойная.
- Отчёт af6: опечатка «вашие файлы».
- Тестовая строка st3 в отчёте ведущего не названа, поэтому расхождение 122/124 не поймано первым контуром.

## Независимый прогон

bash /c/work/dancelab/.pm/copy_check.sh c80g t80g: build exit 0, test exit 0, отказов 0.
- Passed! Core: Passed 1085, Skipped 2 (ожидание 1085, 2 пропуска: совпало)
- Passed! Capture: Passed 93 (совпало)
- Passed! Voice: Passed 22, Skipped 1 (совпало)
- Passed! View: Passed 2475 (совпало)
Сборка без ошибок и предупреждений (предупреждения считаются ошибками, exit 0).

## Итоги

Подтверждено: 47 из 49 пунктов (задачи 1, 2, 3, 6, 7 полностью; задача 4 кроме пункта 2; задача 5 кроме пункта 1).
Неверно или неточно: задача 4 (st3) пункт 2: размер нового теста в отчёте исполнителя 122 строки кода,
в cc-таблице коммита 0->124; остальные числа задачи совпадают.
Пропущено: задача 5 (mw1) пункт 1 частично: звезда у исходника MainWindow.cs 689->595* не оправдана
текущим состоянием (399 строк кода после шагов цепочки mw2-mw4, норма 200 не достигнута); остальные
звёзды задачи (MainWindow.Input.cs 577->577*) оправданы: файл задет однострочной сменой доступности,
поздние задачи in2/in3/in4 довели его до 135. Пункт 6 mw1: отклонение RepoRoot подтверждено; отметка
ведущего «поведение проверяется прогоном с окном после слияния» вне возможностей критика (окно
запускать запрещено), не проверял.


## Разбор ведущего (20:43 мск)

Отчёт критика прочитан целиком. Независимый прогон в копии партии зелёный: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475, отказов 0. Дефектов кода не найдено. По неверным и неподтверждённым пунктам:

- 1.4 (tf2): критик сверку слово в слово не запускал, новых типов в задаче нет; единственная несовпавшая строка (объявление тестового класса стало partial) подтверждена критиком по поиску в коммите. Верно.
- 4.2 (st3): размер нового теста в отчёте исполнителя 122 строки кода, по таблице коммита 124. Неточность старого отчёта, записана в список неточностей итогового отчёта. Строка теста в разборе ведущего не была названа, поэтому первый контур расхождения не поймал.
- 4.1 (st3): звёздочка исходника MainWindow.Startup.cs 346 -> 299 закрыта поздней задачей T111f8st4 (170 строк кода).
- 5.1 (mw1): звёздочка главного окна 689 -> 595 не закрыта нормой, на главной ветке 399 строк кода. Известное открытое состояние: цепочка держателей T111f8mw5-mw10 доводит окно до нормы (решение ведущего 20:11 мск). Звёздочка MainWindow.Input.cs закрыта задачами T111f8in2, T111f8in3, T111f8in4 (135 строк кода).
- 5.6 (mw1): отметка «поведение проверяется прогоном с окном после слияния волны» верна: регрессии окна идут только в основной папке, критик их по запрету не запускает.
- Сторонние находки (двойные пустые секции в отчёте in2, двойная формулировка числа снятых пересылок в отчёте lf4, опечатка в отчёте af6): косметика старых отчётов, записана в список неточностей итогового отчёта.

Расход критика: 48 вызовов, около 2,02 миллиона токенов.

Вывод: партия 80g принята, исправлений кода не требуется.
