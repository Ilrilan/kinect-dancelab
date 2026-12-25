# Второй контур, партия 80b

Дата: 2026-12-25. Копия: C:/work/dancelab-wt/c80b (HEAD a16c01bd, поверх 6104e53b).
Каждой строке таблицы брифа предшествовал прогон commit_check.cjs, отчёты в .pm/cc_<коммит>.txt.

## Постатрочно

### 1. 1a42a1a4 (T111f4m, T111f4m2), отчёт T111f4m2-login-action.md
1: подтверждено: LoginFeature.cs 652 -> 652* (cc_1a42a1a4.txt:7), сейчас 193 (locfile.cjs на копии): поздняя задача цепочки довела до нормы.
2: подтверждено: test facts delta 0 (cc:9) = «юнит-тест не добавлялся» (отчёт:24); Core 1087, View 2199 (cc:2) = отчёт:17-20.
3: подтверждено: pairs 13, wsonly 0 (cc:11).
4: не применимо: новых типов нет, скрипт перенос не запускал (cc:13).
5: не применимо: новых типов нет.
6: подтверждено: git show 1a42a1a4 по LoginFeature.cs: добавлено 3 строки с ritualHint (поле, заполнение step.Hint, тело RitualResult), снято 4 строки preGame.SetRitual (grep -c: 3 и 4); пятая правка (SetRitual со string.Empty в RitualRestart) видна в диффе добавленной строкой SetRitual.
7: не применимо: новых тестов нет.

### 2. 7400630d (T111f8sr18), отчёт T111f8sr18-two-cuts.md
1: подтверждено: 209 -> 174, 239 -> 196, новые 58 и 63 без звёздочек (cc_7400630d.txt:7-10).
2: подтверждено: числа отчёта (174/63/196/58, проверок 35 = 27+8, фактов 10 = 8+2) = скрипту; test facts delta 0 = «новых фактов нет» (cc:12, отчёт:21).
3: подтверждено: pairs 98, wsonly 0 (cc:14).
4: подтверждено: MISSING 95, все класс (б): в каждой строке window.X заменён прямым обращением (split:2-96 против surplus:120-219); (а) 0, (в) 0, (г) 0.
5: подтверждено: UiPreviewStopRegression: unique (cc:17).
6: подтверждено: в SceneCheckRunnerAutoExitTests вызова MakeRunner нет (единственное вхождение: комментарий, строка 5 файла на коммите), 10 строк заглушек; MakeRunner остался в исходном классе (git grep -w MakeRunner 7400630d -- tests: 9, все в SceneCheckRunnerTests.cs).
7: не подтвердил: новый тест SceneCheckRunnerAutoExitTests: 2 факта (cc:7 facts 0 -> 2), ниже границы «от 3 до 8»; у нового типа UiPreviewStopRegression юнит-теста нет (8 проверок внутри самого класса, Regression-вход без окна).

### 3. a6491421 (T111f8af1), отчёт T111f8af1-attempt-stop-pose.md
1: подтверждено: AttemptFeature.cs 577 -> 544* (cc_a6491421.txt:8), сейчас 176 (locfile.cjs): цепочка довела до нормы; новые 96 и 165 без звёздочек.
2: подтверждено: 577 -> 544, 96, 165, delta 5 (cc:8-11) = «Сделано» отчёта и ведущему (View 2199 -> 2204); неточность внутри отчёта вынесена в «Вне чек-листа».
3: подтверждено: pairs 98, wsonly 0 (cc:13).
4: подтверждено: MISSING 37: (а) 1 (объявление класса, в списке базовых типов добавлен IAttemptStopPoseHost, split:2 против surplus:48); (б) 36 (host.X, duoPlayers, soloBody, track, flags, state.StopPoseStartClock, playback.PauseFromStopPose, flow.Emit заменены прямыми обращениями и членами хоста, split:3-38 против surplus:51-138); (в) 0; (г) 0.
5: подтверждено: AttemptStopPoseOps: unique (cc:16).
6: подтверждено: поле stopPose снято (git grep -w stopPose a6491421 -- AttemptFeature.cs: 0); stopPoseTrackers и stopPoseParams были полями у родителя (строки 45-46), на коммите стали параметрами конструктора (строки 156-159, 180); EmitStopPoseFired реализован явно (split surplus:105); факт интервалов переписан на метки времени (3 вхождения 0.25/TSec в тесте на коммите).
7: подтверждено: AttemptStopPoseOpsTests: 5 фактов (cc:7), 165 строк <= 200, идёт через поверхность нового типа (StubStopPoseOpsHost : IAttemptStopPoseHost, new AttemptStopPoseOps).

### 4. 052ac87d (T111f8pg1), отчёт T111f8pg1-tutorial-scenecheck-views.md
1: не подтвердил: PreGameChrome.cs 792 -> 684* (cc_052ac87d.txt:10), сейчас 231 > 200 (locfile.cjs): цепочка уменьшила файл, но до нормы не довела; новые файлы без звёздочек (56, 115, тесты 80, 91).
2: подтверждено: 792 -> 684, 115, 56, 145, 91, 80, delta 9 (cc:7-14) = отчёту (View 2199 -> 2208).
3: подтверждено: pairs 177, wsonly 0 (cc:16).
4: подтверждено: MISSING 52: (а) 12 (объявления полей уехали в подвиды как _поля с переходниками, split:2-13 против surplus:72-97 и 112-123); (б) 40 (строительные строки с заменой имён на _поля и параметры, split:14-53 против surplus:99-156); (в) 0; (г) 0.
5: подтверждено: TutorialView: unique, SceneCheckMockView: unique (cc:19-20).
6: подтверждено: отступление подтверждено по коду: tutorialDotsPanel и sceneCheckView остались полями класса и пришли параметрами (PreGameChrome.cs:1009 new TutorialView(root, ..., tutorialDotsPanel, BuildTutorialDots); :1013 new SceneCheckMockView(sceneCheckScreen, sceneCheckView, ...)); в PreGameChrome.Tutorial.cs 2 переходника (grep «=> tutorialView.» = 2); тест чередования колонок с GridUnitType (SceneCheckMockViewTests.cs:49 на коммите).
7: подтверждено: TutorialViewTests 5 фактов, 91 строка; SceneCheckMockViewTests 4 факта, 80 строк; оба строят свои новые типы (git grep new TutorialView( и new SceneCheckMockView( по тестам коммита: по 1 вхождению).

### 5. b649fd20 (T111f8ce1), отчёт T111f8ce1-carrier-events.md
1: не подтвердил: MainWindow.cs 777 -> 690* (cc_b649fd20.txt:9), сейчас 399 > 200 (locfile.cjs): норму цепочка ещё не довела; новые CarrierEvents.cs 199 и тест 164 без звёздочек.
2: подтверждено: 777 -> 690, 199, 164, delta 5 (cc:7-11) = отчёту (View 2204).
3: подтверждено: pairs 227, wsonly 0 (cc:13).
4: подтверждено: MISSING 27: (а) 15 (объявление класса с ICarrierEventsHost, split:2 против surplus:39; 7 шапок лямбд-подписок, split:3,10,15,17,20,22,24; 7 закрывающих строк уехавших лямбд, split:14,16,19,21,23,27,28); (б) 12 (attempt.X, preGame.X заменены членами хоста, e.ErrorException.Message параметром message, split:4-9,11-13,18,25,26 против surplus:150-167); (в) 0; (г) 0.
5: подтверждено: CarrierEvents: unique (cc:16).
6: подтверждено: интерфейс свёрстан плотно, по два члена на строке (split surplus:105, 113, 122, 124); явные реализации окна (surplus:59-103); сообщение об ошибке параметром (surplus:156-167); 199 строк (cc:8).
7: подтверждено: CarrierEventsTests: 5 фактов (cc:7), 164 строки, new CarrierEvents( в тестах коммита (5 вхождений).

### 6. 5a8b1ce9 (T111f8sv1), отчёт T111f8sv1-solver-capture-tracker.md
1: не подтвердил: MainWindow.cs 690 -> 689* (cc_5a8b1ce9.txt:12), сейчас 399 > 200 (locfile.cjs): норма не достигнута; MainWindow.Solver.cs 56, новые 124 и 98, тесты 122 и 80 без звёздочек.
2: неверно: таблица отчёта для MainWindow.Solver.cs и новых файлов совпадает со скриптом, но «до -> после» для MainWindow.cs в отчёте (строка 30) и у ведущего (строка 68): 777 -> 776, скрипт на коммите даёт 690 -> 689 (cc:12); дельта -1 сходится, абсолютные числа взяты на момент до задачи ce1.
3: подтверждено: pairs 289, wsonly 0 (cc:16).
4: подтверждено: MISSING 61: (а) 4 (объявление класса с двумя интерфейсами, split:21 против surplus:77; заголовки SolveSceneSetup и TrackCaptureGestures, split:22,61 против surplus:81,90; поле captureEvents стало переходником, split:62 против surplus:92); (б) 35 (члены окна заменены свойствами хоста, preGameFlow.Emit заменён EmitSceneSolved, split:23-57 против surplus:158-192); (г) 22: 19 using-директив, не нужных ни в одном новом файле (split:2-20), и 3 строки снимка, заменённые вызовом tracker.Snapshot(GestureScreenPlane(), shell.ActualWidth, shell.ActualHeight) (split:58-60 против surplus:89); (в) 0.
5: подтверждено: SceneSetupSolver: unique, CaptureGestureTracker: unique (cc:19-20).
6: подтверждено: Solve(this) и Track(this) (surplus:81, 90; методы с хостом параметром surplus:133, 157); CS0540 исправлен: интерфейсы перечислены в объявлении класса (surplus:77); Solve длиннее 80: мой счёт от объявления метода до конца файла 82 строки кода (awk по git show 5a8b1ce9); в отчёте 86-87, порядок тот же.
7: подтверждено: SceneSetupSolverTests 4 факта, 122 строки, new SceneSetupSolver( (4 вхождения); CaptureGestureTrackerTests 3 факта, 80 строк, new CaptureGestureTracker( (3 
 вхождения).
### 7. 8f818a89 (T111f8sl38, T111f8sa), отчёт T111f8sl38b-chrome-no-particles.md
1: подтверждено: GameChrome.cs 195 -> 228* (cc_8f818a89.txt:12), сейчас 190 (locfile.cjs): позже доведена до нормы; ChromeWiring.cs 97 и тест 87 без звёздочек; три частицы удалены (D 29/31/37 -> 0, cc:9-11).
2: подтверждено: 195 -> 228, 97, 87, delta 5 (cc:7-14) = отчёту; базовые размеры частиц 37/29/31 (отчёт:16) = скрипту.
3: подтверждено: pairs 297, wsonly 0 (cc:16).
4: не подтвердил: скрипт перенос не считал (cc:21 «word-for-word check not run», source не определён); строк MISSING нет; частичная самопроверка: StopPoseRoot = stopPose.Root (ChromeWiring.cs:204 на коммите), групповые заголовки «возвращено из ...» в GameChrome.cs (строки 408, 471), wiring = new ChromeWiring( на строке 177 до AttachNoButton на 190.
5: подтверждено: ChromeWiring: unique (cc:19).
6: подтверждено: параметр string countdownFillColor (ChromeWiring.cs:119); AttachNoButton после сборки подвидов (GameChrome.cs:177 и :190); мёртвые поля сняты (git grep -w _windowWidth / _windowHeight 8f818a89: 0 и 0).
7: подтверждено: ChromeWiringTests: 5 фактов (cc:7), 87 строк, new ChromeWiring( в тестах коммита (1 вхождение).

## Классификация MISSING (сводно)
Задача 2: (б) 95. Задача 3: (а) 1, (б) 36. Задача 4: (а) 12, (б) 40. Задача 5: (а) 15, (б) 12. Задача 6: (а) 4, (б) 35, (г) 22. Класс (в): 0 везде. Строки класса (г) с пояснением только в задаче 6, обе группы объяснены в её пункте 4. Задачи 1 и 7 скриптом не считались.

## Вне чек-листа
- T111f8af1-attempt-stop-pose.md:41: в «ход работы» п.9 размер теста 125, фактически 165 (строка 12 того же отчёта, cc_a6491421.txt:7).
- T111f8sv1-solver-capture-tracker.md:30 и :68: MainWindow.cs 777 -> 776; скрипт на коммите 5a8b1ce9 даёт 690 -> 689 (числа состояния до задачи ce1).
- Других сторонних находок нет.

## Независимый прогон

## Итог
Команда: bash /c/work/dancelab/.pm/copy_check.sh c80b t80b, один вызов, ожидание в том же вызове.
- build exit 0, test exit 0.
- Passed! DanceLab.Core.Tests: Passed 1085, Skipped 2, Failed 0.
- Passed! DanceLab.Capture.Tests: Passed 93, Skipped 0, Failed 0.
- Passed! DanceLab.Voice.Tests: Passed 22, Skipped 1, Failed 0.
- Passed! DanceLab.View.Tests: Passed 2475, Skipped 0, Failed 0.
Совпадение с ожиданием брифа полное (Core 1085, View 2475, Capture 93, Voice 22, отказов 0).

## Итог
Статусы 49 пунктов по 7 строкам таблицы:
- подтверждено: 40.
- не подтвердил: 5 (2.7 число фактов нового теста 2 < 3 и нет юнит-теста UiPreviewStopRegression; 4.1, 5.1, 6.1 звёздочка у исходного файла: PreGameChrome.cs сейчас 231, MainWindow.cs сейчас 399, до нормы цепочка не довела; 7.4 скрипт слово-в-слово не считал, проверено частично вручную).
- неверно: 1 (6.2 в отчёте sv1 и у ведущего MainWindow.cs 777 -> 776, скрипт на коммите: 690 -> 689).
- не применимо: 3 (1.4, 1.5, 1.7: новых типов и тестов в задаче 1 нет).
Независимый прогон: совпал с ожиданием, отказов 0.


## Разбор ведущего (20:20 мск)

Отчёт критика прочитан целиком. Независимый прогон в копии партии зелёный: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475, отказов 0. Дефектов кода не найдено. По неподтверждённым и неверным пунктам:

- 4.1, 5.1, 6.1 (PreGameChrome.cs 231 и MainWindow.cs 399 на текущей ветке): цепочки дробления не закончены (шаг 5б идёт; по главному окну решение ведущего 20:11 мск о цепочке держателей состояния). Известные открытые состояния, не дефекты этих коммитов.
- 2.7 (новый файл тестов с двумя фактами; у типа файла-сценария регрессии юнит-теста нет): тип UiPreviewStopRegression это сценарий регрессии без окна, его проверки идут внутри класса; два факта в файле авто-выхода ниже границы на один, новые факты не добавляются ради числа. Принятые отклонения.
- 6.2 (в отчёте задачи и у ведущего MainWindow.cs 777 -> 776, по коммиту 690 -> 689): числа в отчёте взяты до слияния соседней задачи; неточность старого отчёта, записана в список неточностей итогового отчёта.
- 7.4 (сверка слово в слово скриптом не считалась, снятие частиц): критик проверил перенесённые строки вручную по коду коммита. Принято.
- Вне перечня: в отчёте T111f8af1 один размер теста назван 125 вместо 165; метод Solve типа SceneSetupSolver длиннее 80 строк кода (82 по счёту критика): запись в список неточностей итогового отчёта.

Вывод: партия 80b принята, исправлений кода не требуется.
