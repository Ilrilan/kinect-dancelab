# T111f5b-Tutorial. Вынос фичи: обучение жестам

## Ход работы

00:55 — старт. Прочитан бриф, инвентаризация arch-facts-areas.md. Читаю спеку (раздел «Фичи», «Шаблон выноса фичи», принципы 1, 2, 4, 5, 7, 11) и файлы области.

01:05 — факты собраны:
- Область tutorial: 11 методов в MainWindow.Tutorial.cs (строки 38-235, 198 строк файла).
- Внешние вызовы методов: TutorialDue (Profiles 1, Regression 3), TutorialDt (Startup 1), OpenTutorial (Profiles 1, Regression 3), OpenTutorialFromHeader (MainWindow.cs 1 — подписка на preGame.TutorialRequested), StepTutorial (Startup 1, Regression 2), NextTutorialStep (Input 2), FinishTutorial (MainWindow.cs 1 — TutorialSkipRequested), ToggleTutorialSpeaker (MainWindow.cs 1 — TutorialSpeakerToggled). Без внешних вызовов: StartTutorialStep, ShowTutorialStep, TutorialUserFrame.
- Поля области в MainWindow.cs: tutorialOn, tutorialStep, tutorialT, tutorialPointSec, tutorialFrozen, tutorialLastTickUtc, tutorialSpeaker, tutorialStopTracker (создаётся в конструкторе окна из stopPoseParams), tutorialStopWallSec, tutorialDemoFrame.
- Вне области полями пользуются: tutorialOn (Input читает), tutorialStep (Input читает), tutorialFrozen (Shots пишет), tutorialDemoFrame (Regression пишет). Остальные — только область.
- Общие поля, которые зовут перенесённые тела: uiMode, stage, session, profiles (читают и пишут), floorYm, opts (переприсваивается в Card), tuning (переприсваивается в ApplyTuning), journal (переприсваивается только в конструкторе окна), gestures (readonly, один раз), preGame (readonly, один раз).
- Вход-имущество: в самом файле области регистраций нет; «LegacyTutorialShake» и логика учебной кнопки лежат в MainWindow.Input.cs — по брифу остаются до отдельной задачи.
- PlayerSession в тестах не создать (закрытый конструктор) — ветку TutorialDue «session != null» без окна не проверить.

01:10 — перенос выполнен скриптом (C:/Users/ilril/AppData/Local/Temp/pg_tutorial_move/move.js, вне репозитория): 11 методов, 178 строк блоков (168 непустых), 168/168 непустых строк сохранены по числу вхождений; 8 подписей пересылаемых методов сменили только слово private → internal. Правки полей MainWindow.cs (7 строк-полей) и строка класса вида внесены.

01:15 — сборка решения 0 ошибок / 0 предупреждений; тесты решения одним вызовом --no-build зелёные. Первый прогон сборки поймал несовпадение сигнатуры Show (у вида второй необязательный параметр) — член интерфейса приведён к сигнатуре вида, фича его не подаёт.

## Итог

### Перенесено
- 11 методов области tutorial из MainWindow.Tutorial.cs в новый `tools/player_trial/Features/TutorialFeature.cs` (317 строк): TutorialDue, TutorialDt, OpenTutorial, OpenTutorialFromHeader, StartTutorialStep, ShowTutorialStep, TutorialUserFrame, StepTutorial, NextTutorialStep, FinishTutorial, ToggleTutorialSpeaker. Тела — слово в слово, скриптом по строкам.
- Проверка сохранности строк: каждая непустая строка перенесённого метода есть в файле фичи столько же раз, сколько в исходнике — 168 из 168; расхождений 0. Из проверки допустимо исключено только слово доступности в 8 подписях (private → internal: методы зовутся пересылками окна).
- MainWindow.Tutorial.cs теперь 45 строк: свойство `private TutorialFeature tutorial => _tutorial ??= new TutorialFeature(this, preGame, journal, gestures, tutorialStopTracker);`, поле `_tutorial`, 8 пересылок и явная реализация ITutorialHost. Конструктор окна не правился.
- MainWindow.cs 2341 → 2335 строк (правились только строки полей области).

### Поверхности (обе объявлены в TutorialFeature.cs)
- `ITutorialView` (реализует PreGameChrome — интерфейс дописан в строке класса файла PreGameChrome.Tutorial.cs; все члены вида уже были открыты, доступность не менялась, тел не меняли): Show (2 вызова: Tutorial, Menu; сигнатура вида с необязательным вторым параметром сохранена — фича его не подаёт), CurrentScreen (1: StepTutorial), ShowTutorial (1: ShowTutorialStep), SetTutorialSpeaker (2: StartTutorialStep, ToggleTutorialSpeaker), SetProfiles (1: FinishTutorial).
- `ITutorialHost` (реализует окно — явной реализацией в MainWindow.Tutorial.cs): UiMode (3: TutorialDue, OpenTutorial, StepTutorial), Stage (3), Session (1: TutorialDue), Profiles (4: чтения в TutorialDue и FinishTutorial, запись зачёта в FinishTutorial, чтение для SetProfiles), FloorYm (1: TutorialUserFrame), Opts (1: StartTutorialStep — Regress/ShotPath), Tuning (1: StepTutorial — HoldSec), NearestPoseForGestures() (1: TutorialUserFrame), SaveProfiles() (1: FinishTutorial), OpenSceneCheckAfterLogin() (1: FinishTutorial).
- Устройства и ядро — напрямую в конструкторе: preGame как вид, journal (1 вызов: journal?.Reason в NextTutorialStep), gestures (2: Reset в StartTutorialStep, CursorVisible в StepTutorial), tutorialStopTracker (2: Reset в StartTutorialStep, Update в StepTutorial).

### Пересылки (остались в MainWindow.Tutorial.cs, по одной строке)
TutorialDue, TutorialDt, OpenTutorial, OpenTutorialFromHeader, StepTutorial, NextTutorialStep, FinishTutorial, ToggleTutorialSpeaker — 8. Вызывающий код в чужих файлах не менялся (Profiles 2, Startup 1+1, Input 2, подписки окна 3, Regression 8, Shots 0). Не пересылались (зовутся только внутри области): StartTutorialStep, ShowTutorialStep, TutorialUserFrame.

### Поля области в MainWindow.cs (решения)
- tutorialOn → фича; свойство-пересылка get (зовёт Input: LegacyTutorialShake и учебная кнопка).
- tutorialStep → фича; свойство-пересылка get (зовёт Input).
- tutorialFrozen → фича; свойство-пересылка get;set (пишет Shots/GameShots.cs:77).
- tutorialDemoFrame → фича; свойство-пересылка get;set (пишет Regression/PreGameRegression.cs:2451, 2457).
- tutorialT, tutorialPointSec, tutorialLastTickUtc, tutorialStopWallSec → фича; строки удалены (только своя область).
- tutorialSpeaker → фича (инициализатор `new TutorialSpeaker()` не зависит от членов окна); строка удалена (только своя область).
- tutorialStopTracker → ОСТАЛОСЬ в окне: создаётся в конструкторе окна с общим stopPoseParams (инициализатор зависит от члена окна — правило брифа); значение передано в конструктор фичи; строка поля и строка конструктора не менялись (кроме пояснения в хвостовом комментарии строки поля).
- Другие строки MainWindow.cs не тронуты. Чужие поля, которые зовут перенесённые тела, не переносились: uiMode, stage, session, profiles, floorYm — фича читает через ITutorialHost; opts и tuning — тоже через ITutorialHost (оба переприсваиваются во время сеанса: opts в MainWindow.Card.cs:119, tuning в MainWindow.Settings.cs:286 — кэш из конструктора менял бы поведение); journal, gestures, preGame — в конструктор напрямую (ссылки за сеанс не меняются, фича создаётся лениво после конструктора окна).

### Вход-имущество (п. 6 брифа)
В самом файле области регистраций таблицы и мостов Legacy… не было. В MainWindow.Input.cs остались до отдельной задачи (не тронуты):
- `actions.Register("LegacyTutorialShake", …)` (строка 588): читает tutorialOn/tutorialStep через пересылочные свойства, зовёт NextTutorialStep через пересылку;
- логика учебной кнопки в OnGestureActivated (строки 651-658): читает tutorialOn/tutorialStep, зовёт NextTutorialStep, сверяет элемент с preGame.TutorialPracticeButton.
Это все tutorial-упоминания вне файлов задачи.

### Тесты (tests/DanceLab.View.Tests/TutorialFeatureTests.cs, 11 фактов, без окна)
Записывающие заглушки TutorialViewStub и TutorialHostStub; фича с реальными GestureController, StopPoseTracker, TutorialSpeaker (молчит: режим регрессии в заглушке, как в прогонах S6). Факты: OpenTutorial открывает шаг Point и показывает наставника и звук; OpenTutorial вне игры не делает ничего; NextTutorialStep Point → Nod с показом; NextTutorialStep со Stop завершает обучение (профиль получает TutorialDoneUtc, SaveProfiles 1, вид показывает Menu, SetProfiles передан, OpenSceneCheckAfterLogin 1); повторный FinishTutorial — пусто; StepTutorial при уходе вида с экрана снимает обучение без новых показов; ToggleTutorialSpeaker передаёт виду [true, false, true]; TutorialDue false без сессии / вне UiMode.Game / на ступени Play; TutorialDt первый тик ровно 0, второй не больше 0,1. Стиль — как FlowCoordinatorTests (xunit, комментарии с пунктами спеки).
Без окна не проверяются (медиа, устройства, таймеры): реальный тик TutorialDt сверх первого шага (DateTime.UtcNow), TutorialUserFrame (кадр сенсора, Canonicalizer), счёт удержания в StepTutorial (накопление часов, tutorialStopTracker.Update, gestures.CursorVisible, ветка NextTutorialStep по удержанию), ветка tutorialSpeaker.Speak в StartTutorialStep (голос).

### Прогон (в копии)
- `dotnet build C:/work/dancelab-wt/feat-tutorial/DanceLab.sln -v q -nologo -p:NuitrackNet=…` — 0 ошибок, 0 предупреждений.
- `dotnet test C:/work/dancelab-wt/feat-tutorial/DanceLab.sln --no-build -p:NuitrackNet=…` — одним вызовом: View.Tests 342 пройдено / 0 не пройдено (включая 11 новых), Core.Tests 471 / 0 (1 пропуск — прежний), Capture.Tests 55 / 0, Voice.Tests 9 / 0 (1 пропуск — прежний). Итого 877 пройдено, 0 не пройдено, 2 прежних пропуска. Регрессии с окном не запускались (по брифу).

### Выборы по неясностям (по букве шаблона)
1. ITutorialHost реализован явным интерфейсом (`UiMode ITutorialHost.UiMode => uiMode; …`) в файле MainWindow.Tutorial.cs, а не «сделать internal»: неявная реализация интерфейса в C# требует public, internal не компилируется; явная реализация оставила NearestPoseForGestures/SaveProfiles/OpenSceneCheckAfterLogin закрытыми в своих файлах и не тронула ни одного чужого файла окна — это строго уже оговорки брифа о доступности.
2. Член интерфейса Show объявлен с необязательным вторым параметром вида (`string? remeasureProfileId = null`): неявная реализация требует совпадения списка параметров; фича зовёт Show с одним аргументом, как и сегодня.
3. Поле вида в фиче сохраняет имя preGame (тип ITutorialView) и поля-адаптеры uiMode/stage/session/profiles/floorYm/opts/tuning/NearestPoseForGestures/SaveProfiles/OpenSceneCheckAfterLogin — ради дословности перенесённых тел (принцип 11); каждый адаптер — одна строка чтения через поверхность.
4. restore-скрипт во временной папке: первый прогон move.js уже перезаписал файл окна, исходник для повторной проверки восстановлен во временную папку из файла фичи (перенос был дословным) и шапки файла; итоговый перенос сделан из этого снапшота одним скриптом с проверкой 168/168.

### Не подтвердил / проблемы
- Поведение на живом окне не подтверждено прогонами (регрессии с окном по брифу запрещены); доказательства переноса — сборка 0/0, 877 тестов зелёные, дословная проверка строк 168/168, пересылки сохраняют вызывающий код.
- Истинная ветка TutorialDue (session != null) тестом не покрыта: PlayerSession не создаётся без сенсора (закрытый конструктор, фабрики требуют устройств) — проверены три ложные ветки (без сессии, вне UiMode.Game, на ступени Play).
- Журнальная строка «обучение пройдено» (journal?.Reason в NextTutorialStep) в тестах не проверяется — журнал null в заглушке; строка перенесена дословно.
