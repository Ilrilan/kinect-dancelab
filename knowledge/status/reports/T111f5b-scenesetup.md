# T111f5b-Scenesetup. Вынос фичи

## Ход работы

- 05:42 — старт: прочитан бриф, создан отчётный файл. Читаю спеку `specs/player/trial-architecture.md` (раздел «Фичи», «Шаблон выноса фичи», принципы 1, 2, 4, 5, 7, 11), образцы TutorialFeature/ProfilesFeature/MediaFeature, файлы области SceneSetup/SceneCheck.
- 05:52 — инвентаризация готова. Область: 34 метода в MainWindow.SceneSetup.cs, 10 методов в MainWindow.SceneCheck.cs. Вызывающие вне области: MainWindow.cs (регистрации событий 1838, 1902-1916), Startup (тики 786-788 и демо-драйверы), Advisor (145), Input (573-575, 84-90), Journal (наблюдатели 51-60), Settings (289: NeedHoldSec), Login/Tutorial (поверхности ILoginHost/ITutorialHost), Solver (SolveSceneSetup — чужой файл), Regression/PreGameRegression.cs, Shots — пусто.
- 05:58 — скрипт выноса по строкам (`.pm/extract_scenesetup.py`, python -I) прошёл: перенесено 44 метода (34+10), 960 строк блоков (с бланками и док-комментариями), 914 непустых строк; проверка сохранности строк: каждая непустая строка каждого блока есть в файле фичи ровно столько же раз — 0 расхождений (допустимое отличие только private→internal в 44 подписях).
- 06:00 — первая сборка: 2 недостающие связи (SolveSceneSetup живёт в MainWindow.Solver.cs — заведён в ISceneSetupHost; forwarder SceneCheckPoints). После правки сборка 0 ошибок / 0 предупреждений.
- 06:07 — тесты написаны и доведены: 5 провалов первых прогонов — ошибки ожиданий теста (guard экрана, AssumedScreen от пустой сцены, null вместо ScreenPlane, границы 0,4−0,1 в double, hint/result местами), не правки кода. Финал: сборка решения 0/0, тесты решения одним вызовом зелёные.

## Итог

### Сделано (файлы)

- `tools/player_trial/Features/SceneSetupFeature.cs` — новый, 1345 строк: enum-ы `SceneSetupStage` и `SceneSetupPlace` (переехали с уровня private внутри MainWindow на уровень namespace — иначе фича не видит тип состояния, а все чужие файлы продолжают собираться без правки), интерфейсы `ISceneSetupView` и `ISceneSetupHost`, класс `SceneSetupFeature` (44 метода слово в слово, подписи private→internal; конструктор только запоминает переданное).
- `tools/player_trial/MainWindow.SceneSetup.cs` — пересылки (103 строки): свойство `private SceneSetupFeature sceneSetupFeature => _sceneSetupFeature ??= new SceneSetupFeature(this, preGame, journal, sceneSetupAccept, sceneCheckAccept, sceneCheckErrors);` (имя `sceneSetupFeature` свободно было), явная реализация `ISceneSetupHost` (закрытые члены окна остались закрытыми), 20 пересылок.
- `tools/player_trial/MainWindow.SceneCheck.cs` — 8 пересылок (26 строк).
- `tools/player_trial/PreGameChrome.SceneSetup.cs`, `tools/player_trial/PreGameChrome.SceneParams.cs` — в строке класса дописан `: ISceneSetupView`; тела видов не менялись, все члены интерфейса уже были public.
- `tools/player_trial/MainWindow.cs` — только строки области: удалены 7 полей, 7 констант и 2 enum-а области (со своими комментариями): sceneCheckClock, sceneCheckTracker, sceneSetupZoneSince, sceneSetupPlayerOffsetM, sceneSetupDoneUntil, sceneSetupTracker, sceneSetupAcceptedUntil; SceneCheckDoneSec, SetupPlaceShiftM, SetupPlaceHysteresisM, SceneSetupHintPoints, SceneSetupPlaceStay, SceneSetupZoneReturnRight, SceneSetupZoneReturnCenter. Общие поля и их комментарии не тронуты.
- `tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs` — новый, 38 фактов.
- Скрипт выноса: `.pm/extract_scenesetup.py` (в .gitignore-папке копии).

### Перенос и проверка строк

44 метода (34 SceneSetup + 10 SceneCheck), 960 строк блоков, из них 914 непустых; скрипт сравнил счётчики вхождений каждой непустой строки блока в файле фичи: 0 расхождений; отличия — только `private` → `internal` в 44 подписях (метод `DemoSceneParams` — `internal static`).

### Поверхность ISceneSetupView (26 членов; реализуют части PreGameChrome; число вызовов перенесённым кодом)

ResetSetupDiagonal 1; SetSceneSetupStep 6; SetSceneSetupHint 5; SetSceneSetupCounter 5; SetSceneSetupPassLine 6; SetSceneSetupHold 7; SetSceneSetupPoint 1; SetSceneSetupResult 7; SetSceneSetupPlaceHint 1; SetSceneSetupStatus 7; SelectedSetupDiagonalStep 1; SceneSetupResultText 1; SetSceneCheckNoScreen 2; SetSceneCheckOverTolerance 3; SetSceneCheckHold 2; SetSceneCheck 3; SetSceneCheckPoint 1; SceneCheckViewRect 1; SetMeasuredSensorHeight 2; SelectedDiagonalStep 1; SelectedSensorHeightStep 2; SelectedSensorHeightBySensor 1; SetScene 2; Show 7; CurrentScreen 6; Scene3dCanvas 2.

### Поверхность ISceneSetupHost (50 членов; явная реализация в MainWindow.SceneSetup.cs; обращения в перенесённом коде)

Методы окна: SayDebug 6, SolveSceneSetup 2 (решатель остался в чужом файле MainWindow.Solver.cs), NearestPoseForGestures 4, GestureScreenPlane 2.
Общее состояние: stage 2, session 2, gesturesFrozen 2, scene 28 (чтение и запись), scenePath 4, ritualFacingRad 2, ritualRootPos 1, measuredFloorHeightM 3, shell 12, gestureDemoPose 6.
Поля области, оставшиеся в окне (потребители вне области): sceneCheckActive 4, sceneCheckIndex 7, sceneCheckErrors 8, sceneCheckDoneUntil 4, sceneSetupActive 9, sceneSetupStage 17, sceneSetupDiagonal 3, sceneSetupAims 4, sceneSetupPassAims 6, sceneSetupRound 13, sceneSetupPlace 21, sceneSetupPoint 13, sceneSetupActing 4, sceneSetupSolved 4, sceneSetupLastMeanM 4, sceneSetupCenterX 5, sceneSetupCenterZ 5, sceneSetupCenterSamples 4, sceneSetupZoneAsked 8, sceneSetupAccuracyLowOpenedAt 4, sceneSetupPauseUntil 9, sceneSetupClock 12.
Общие константы: SceneCheckTolM 2, SceneCheckPoints 8, SceneSetupTargets 13, SetupPlaceSettleSec 2, SetupMaxRounds 3, AccuracyLowNodDelaySec 3, SceneSetupDoneSec 3, SceneSetupHintDiagonal 2, SceneSetupHintReady 3, SceneSetupHintRetry 1, SceneSetupPlaceTitleLeft 2, SceneSetupPlaceTitleRight 2, SceneSetupPlaceTitleCenter 2, SceneSetupZoneReturnLeft 2. (Числа — grep с границами слова по коду без полных комментариев и строковых литералов, минус сами строки-пересылки; на строчных комментариях возможна погрешность ±1.)

### Пересылки (28; вызывающий код в чужих файлах не менялся)

MainWindow.SceneSetup.cs (20): StartSceneSetup (MainWindow.cs, Startup ×4, Regression ×7), OpenScene3d (MainWindow.cs), GoSceneSetupNext (MainWindow.cs, Startup ×4), GoSceneSetupReady (MainWindow.cs, Startup ×4), BeginSceneSetupPlace (Startup, Solver), UpdateSceneSetupPlaceHint (Startup), RestartSceneSetupShow (MainWindow.cs), RestartSceneSetup (MainWindow.cs), SceneSetupPlaceName (Journal, Solver ×3, Regression ×2), SceneSetupPlayerPosition (Solver), SceneSetupAccuracyLowNodAllowed (Input), SceneSetupDemoShiftM (Regression ×4), SceneSetupPlaceRemainingText (Regression), DriveSceneSetupLowShot (Startup), KeepSceneSetupAsIs (MainWindow.cs), ShowSceneSetupDone (Solver, Startup, Regression), StepSceneSetup (Startup, Regression ×24), FinishSceneSetup (MainWindow.cs), AbandonSceneSetup (Advisor), UpdateScene3d (Startup).
MainWindow.SceneCheck.cs (8): CalibrateSceneFromRitual (Login), SaveScene (Solver, Regression ×2), ApplySceneParamsSave (MainWindow.cs), DemoSceneParams (Startup ×3), OpenSceneCheckAfterLogin (Login, Tutorial, Regression), StartSceneCheck (Startup, Regression ×6), StepSceneCheck (Startup, Regression ×5), SkipSceneCheck (MainWindow.cs).

### Таблица «поле — области-пользователи — решение»

| Поле/константа | Пользователи вне области | Решение |
| --- | --- | --- |
| sceneCheckClock, sceneCheckTracker, sceneSetupZoneSince, sceneSetupPlayerOffsetM, sceneSetupDoneUntil, sceneSetupTracker, sceneSetupAcceptedUntil | нет | переехали в фичу (строки из MainWindow.cs удалены со своими комментариями) |
| SceneCheckDoneSec, SetupPlaceShiftM, SetupPlaceHysteresisM, SceneSetupHintPoints, SceneSetupPlaceStay, SceneSetupZoneReturnRight, SceneSetupZoneReturnCenter | нет | переехали в фичу как private const |
| SceneSetupStage, SceneSetupPlace (enum-ы) | Input, Journal, Solver, Startup, Regression | переехали в файл фичи на уровень namespace (внутри окна были private — фича их не видела); чужие файлы собираются без правки |
| sceneCheckActive, sceneCheckIndex | Advisor (R/W), Journal (R), Regression (R) | остались в окне; host-свойства R/W |
| sceneCheckErrors | Regression (R) | остался в окне (инициализатор читает SceneCheckPoints); передан конструктору |
| sceneCheckAccept, sceneSetupAccept | Settings (пишет NeedHoldSec, S2) | остались в окне (инициализаторы зовут SceneSetupHoldDriftDeg); переданы конструктору |
| sceneCheckDoneUntil | Advisor (R/W) | остался в окне; host R/W |
| sceneCheckClock-часы быстрой проверки … SceneCheckPoints, SceneCheckTolM | Startup, Solver, Regression | остались; host-свойства для чтения |
| sceneSetupActive, sceneSetupStage, sceneSetupSolved | Advisor, Input, Journal, Solver, Regression, MainWindow.cs (lambda 1914) | остались; host R/W |
| sceneSetupDiagonal, sceneSetupAims, sceneSetupPassAims, sceneSetupActing, sceneSetupLastMeanM, sceneSetupCenterX, sceneSetupCenterZ, sceneSetupCenterSamples, sceneSetupAccuracyLowOpenedAt, sceneSetupPauseUntil, sceneSetupClock | Solver (R/W), Startup (пишет CenterX/Z), Journal (R), Regression (R) | остались; host-свойства (списки — только чтение: перенесённый код не переприсваивает) |
| sceneSetupRound, sceneSetupPlace, sceneSetupPoint, sceneSetupZoneAsked | Journal, Solver, Regression | остались; host R/W |
| sceneSetupTargets, SetupPlaceSettleSec, SetupMaxRounds, AccuracyLowNodDelaySec, SceneSetupDoneSec, SceneSetupPauseSec, SceneSetupHoldDriftDeg, SceneSetupHintDiagonal, SceneSetupHintReady, SceneSetupHintRetry, SceneSetupPlaceTitle×3, SceneSetupZoneReturnLeft | Startup, Input, Solver, PreGameChrome (комментарий), Regression | остались (используются чужими файлами и инициализаторами полей окна); нужные фиче — через host |
| scene, scenePath, ritualFacingRad, ritualRootPos, measuredFloorHeightM, stage, session, gesturesFrozen, gestureDemoPose, shell | повсюду (Login, SceneFeature, Solver, Startup, Input, Capture…) | остались; host-свойства (scene и gestureDemoPose — с записью) |

### Имущество входа области (MainWindow.Input.cs — не тронуто)

- Мост `LegacyHeadYes` (регистрация действия таблицы, строки 571-581): в условии читает sceneSetupActive и sceneSetupStage (== AccuracyLow) и зовёт SceneSetupAccuracyLowNodAllowed().
- Других строк таблицы и мостов Legacy… области сцены в MainWindow.Input.cs нет: «Дальше ›», «Готов», «Повторить показ», «Повторить настройку», «Сохранить как есть», «Готов» итога, «Сохранить» параметров и «Позже» проверки идут через события вида (preGame.SceneSetup* / Scene3dRequested / SceneParamsSaveRequested / SceneCheckSkipped), зарегистрированные в MainWindow.cs (строки 1838, 1902-1918), — эти строки не менялись, они зовут оставленные пересылки.

### Тесты

`tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs` — 38 фактов с записывающими заглушками ISceneSetupView/ISceneSetupHost (журнал null): открытие и сбросы полной настройки, «Дальше ›» (гварды и выбор ступени), StepOfCurrentSceneDiagonal, «Готов», имена/заголовки мест, границы зон входа и приёма (0,40/0,30 с гистерезисом), остаток до зоны и «Осталось N см», демо-сдвиг, задержка кива «Точность низка», «Повторить настройку» (гвард и сброс), «Сохранить как есть» (гвард и запись сцены), шаг итога, гварды тика, пауза кругов, автоуход итога, FinishSceneSetup, AbandonSceneSetup, шаг места, открытие быстрой проверки, гварды тика проверки, итог проверки в допуске и выше допуска, «Позже», экран проверки, «Сохранить» параметров (пусто, диагональ, «по сенсору»), ритуальная калибровка (без данных / направление и пол), SaveScene (версии файла во временном каталоге), DemoSceneParams.
Без окна не проверяются (перечислено по брифу): StepSceneSetupPoints и хвост StepSceneCheck после разметки макета (трекеры луча, SystemSounds, SystemSounds приёма), SceneSetupShowAccept.Feed, StepSceneSetupPlace на живом кадре, драйверы снимков и регрессии DriveSceneSetupPass / DriveSceneSetupPlaceWait / DriveSceneSetupLowShot (нужна игровая площадь окна), UpdateScene3d (сенсорная сессия), строки журнала (журнал null).

### Прогон

- `dotnet build C:/work/dancelab-wt/feat-scenesetup/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений (финальный прогон 06:08).
- `dotnet test C:/work/dancelab-wt/feat-scenesetup/DanceLab.sln -p:NuitrackNet=...` одним вызовом: DanceLab.View.Tests 504/504 (0 не пройдено), DanceLab.Core.Tests 491 пройдено / 0 не пройдено / 2 пропущено (пропущенные — хозяйские фикстуры OwnerFixture/OwnerRecording, пропуск задан до задачи), DanceLab.Capture.Tests 57/57, DanceLab.Voice.Tests 9 пройдено / 1 пропущено. Итого 0 не пройдено.
- Регрессии с окном не запускались (запрещены брифом).

### Не подтвердил / отклонения от буквы брифа

- `tools/player_trial/GameChrome.SceneSetup.cs` с пустым `internal sealed partial class GameChrome : ISceneSetupView { }` не создан: перенесённый код не зовёт ни одного члена GameChrome — вся поверхность показа (все 26 членов) живёт в частях PreGameChrome; GameChrome и PreGameChrome не связаны наследованием, и непустой интерфейс на GameChrome не соберётся (CS0535, нет реализаций членов). Пустой partial без интерфейса смысла не имеет.
- Число «вызовов» членов host — по grep перенесённого кода с исключением полных комментариев; на строчных комментариях возможна погрешность ±1 (точные строки поведения не зависят).
- Числа «старой» инвентаризации `arch-facts-areas.md` не сверял построчно — бриф помечает её устаревшей и велит сверять фактическим поиском; все факты сняты поиском по текущей копии.

## Правка после влива быстрой проверки

### Сделано

Копия перестроена ведущим на новый main: `MainWindow.SceneCheck.cs` — версия main (8 пересылок к `sceneCheckFeature` + явная реализация `ISceneCheckHost`), в main есть `Features/SceneCheckFeature.cs` (489 строк на момент перестройки), владеющий всеми 10 методами проверки и их состоянием; мой `SceneSetupFeature.cs` сохранился целиком (1345 строк, с методами проверки внутри). Правка разделила фичи (спека, строка 71: `SceneSetupFeature`, `SceneCheckFeature` — два класса).

- `tools/player_trial/Features/SceneSetupFeature.cs` (скрипт `.pm/split_from_scenecheck.py`): убраны 10 методов проверки (CalibrateSceneFromRitual, SaveScene, ApplySceneParamsSave, DemoSceneParams, OpenSceneCheckAfterLogin, StartSceneCheck, StepSceneCheck, FinishSceneCheck, SkipSceneCheck, UpdateSceneCheckUi) и состояние, нужное только им: поля sceneCheckClock, sceneCheckTracker, константа SceneCheckDoneSec, поля конструктора sceneCheckAccept и sceneCheckErrors, пересылки на проверочные члены host (scenePath, ritualFacingRad, ritualRootPos, measuredFloorHeightM, GestureScreenPlane, sceneCheckActive, sceneCheckIndex, sceneCheckDoneUntil, SceneCheckTolM, SceneCheckPoints). Файл 1345 → 986 строк; осталось 34 метода настройки.
- `tools/player_trial/Features/SceneCheckFeature.cs` (+9 строк): новый интерфейс `ISceneCheckActions` с единственным членом `SaveScene()` — ровно тот метод проверки, который зовёт код настройки (проверка поиском: других вызовов методов проверки из методов настройки нет); `SceneCheckFeature` реализует его явной реализацией (`void ISceneCheckActions.SaveScene() => SaveScene();` — метод остался internal). Окно передаёт фичу проверки в конструктор настройки лениво: `new SceneSetupFeature(this, preGame, journal, sceneSetupAccept, sceneCheckFeature)` (MainWindow.SceneSetup.cs); конструктор фичи только запоминает.
- `ISceneSetupView`: 26 → 16 членов — убраны SetSceneCheckNoScreen, SetSceneCheckOverTolerance, SetSceneCheckHold, SetSceneCheck, SetSceneCheckPoint, SceneCheckViewRect, SetMeasuredSensorHeight, SelectedDiagonalStep, SelectedSensorHeightStep, SelectedSensorHeightBySensor (звали только методы проверки). Тела частей PreGameChrome не менялись.
- `ISceneSetupHost`: 50 → 38 членов — убраны оставшиеся без вызовов GestureScreenPlane, ScenePath, RitualFacingRad, RitualRootPos, MeasuredFloorHeightM, SceneCheckActive, SceneCheckIndex, SceneCheckErrors, SceneCheckDoneUntil, SceneCheckTolM, SceneCheckPoints, а также SceneSetupHintRetry (его «вызов» оказался только в пересылке: код настройки HintRetry не зовёт, его зовёт Solver через константу окна). Проверено поиском: каждый из оставшихся 38 членов имеет ≥1 обращение в перенесённом коде.
- `MainWindow.SceneSetup.cs` (103 → 91 строка): только необходимое для сборки — конструктор фичи и удалённые строки явной реализации host. `MainWindow.SceneCheck.cs` не правился (версия main). `MainWindow.cs` не правился: поля проверки в нём уже пересылки к sceneCheckFeature, строки полей области настройки не тронуты.
- Поведение не менялось: тела 34 методов настройки не редактировались (в коде настройки замен не было; единственная новая строка — пересылка `private void SaveScene() => sceneCheck.SaveScene();`, перенесённый вызов `SaveScene();` в KeepSceneSetupAsIs остался слово в слово).

### Поверхности (члены и обращения перенесённого кода в регионе настройки)

- `ISceneSetupView` (16): ResetSetupDiagonal 1; SetSceneSetupStep 6; SetSceneSetupHint 5; SetSceneSetupCounter 5; SetSceneSetupPassLine 6; SetSceneSetupHold 7; SetSceneSetupPoint 1; SetSceneSetupResult 7; SetSceneSetupPlaceHint 1; SetSceneSetupStatus 7; SelectedSetupDiagonalStep 1; SceneSetupResultText 1; SetScene 1; Show 3; CurrentScreen 3; Scene3dCanvas 2.
- `ISceneSetupHost` (38): методы SayDebug 4, SolveSceneSetup 2 (решатель — владелец MainWindow.Solver.cs), NearestPoseForGestures 2; общее состояние stage 2, session 1, gesturesFrozen 1, scene 6 (чтение и запись), shell 10, gestureDemoPose 5; поля области в окне sceneSetupActive 9, sceneSetupStage 17, sceneSetupDiagonal 3, sceneSetupAims 4, sceneSetupPassAims 6, sceneSetupRound 13, sceneSetupPlace 21, sceneSetupPoint 13, sceneSetupActing 4, sceneSetupSolved 4, sceneSetupLastMeanM 4, sceneSetupCenterX 5, sceneSetupCenterZ 5, sceneSetupCenterSamples 4, sceneSetupZoneAsked 8, sceneSetupAccuracyLowOpenedAt 4, sceneSetupPauseUntil 9, sceneSetupClock 12; константы SceneSetupTargets 13, SetupPlaceSettleSec 3, SetupMaxRounds 2, AccuracyLowNodDelaySec 2, SceneSetupDoneSec 3, SceneSetupHintDiagonal 1, SceneSetupHintReady 2, SceneSetupPlaceTitleLeft/Right/Center по 1, SceneSetupZoneReturnLeft 1.
- `ISceneCheckActions` (1): SaveScene — 1 вызов из настройки (KeepSceneSetupAsIs); реализует SceneCheckFeature.

### Проверка строк

Регион 34 методов настройки скрипт правки не менял (все его операции — точные строки заголовка, интерфейсов, состояния, конструктора и региона проверки; список в `.pm/split_from_scenecheck.py`). Сверка после правки: регион содержит все 34 сигнатуры, 708 строк / 646 непустых (со строкой-маркером), 0 вхождений имён методов и состояния проверки, вызов SaveScene на месте (1). Исходный перенос давал 914 непустых строк на оба региона (645 настройка + 269 проверка); при текущем 646 (= 645 + строка-маркер) разбиение сходится.

### Тесты

`tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs`: 38 → 25 фактов — убраны 13 фактов методов проверки ( CalibrateSceneFromRitual ×2, SaveScene, ApplySceneParamsSave ×3, DemoSceneParams, StartSceneCheck, StepSceneCheck, FinishSceneCheck ×2, SkipSceneCheck, UpdateSceneCheckUi; они покрыты `SceneCheckFeatureTests.cs` из main). Заглушки приведены к поверхностям: из RecordingView убраны 10 членов проверки, из RecordingHost — 12, в конструктор фичи передаётся записывающая заглушка `CheckActionsStub : ISceneCheckActions` (счётчик SaveSceneCalls; факты «Сохранить как есть» проверяют 0 и 1 вызов).

### Прогон (после правки)

- `dotnet build DanceLab.sln -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений (06:33).
- `dotnet test DanceLab.sln -p:NuitrackNet=...` одним вызовом: DanceLab.View.Tests 529 пройдено / 0 не пройдено / 0 пропущено (включая SceneCheckFeatureTests из main и мои 25 фактов); DanceLab.Core.Tests 503 / 0 / 2 пропущено (хозяйские Owner-фикстуры); DanceLab.Capture.Tests 57 / 0 / 0; DanceLab.Voice.Tests 9 / 0 / 1. Неустойчивый GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не падал — повтор не требовался.

### Не подтвердил / отклонения

- Прямое побайтовое сравнение региона методов настройки «до/после» недоступно: исходный MainWindow.SceneSetup.cs с телами методов не сохранялся на диск до правки (пересылка записана ещё в первой части задачи). Гарантия даётся тем, что скрипт правки не содержит операций внутри региона (аудит `.pm/split_from_scenecheck.py`) и сверкой счётчиков выше; «на глаз» поведение не менялось.
- Из метода KeepSceneSetupAsIs запись сцены теперь идёт через sceneCheckFeature (ISceneCheckActions) — тот же SceneCheckFeature.SaveScene, что звала прежняя пересылка окна; путь вызова удлинился на одну пересылку, поведение то же.
