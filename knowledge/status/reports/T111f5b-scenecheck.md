# T111f5b-SceneCheck. Вынос фичи: быстрая проверка сцены

## Ход работы

- 06:01 — начало: бриф прочитан, отчётный файл создан; файлы области в копии на месте (`MainWindow.SceneCheck.cs`, `PreGameChrome.SceneCheck.cs`).
- 06:05 — спека прочитана (раздел «Фичи» целиком, шаблон выноса, принципы 1, 2, 4, 5, 7, 11); образцы TutorialFeature/ViewsFeature разобраны. Инвентаризация вызовов и полей сделана фактическим поиском:
  - внешние вызовы методов области: CalibrateSceneFromRitual (MainWindow.Login.cs), SaveScene (MainWindow.Solver.cs, MainWindow.SceneSetup.cs, Regression), ApplySceneParamsSave (MainWindow.cs: подписка на событие), DemoSceneParams (MainWindow.Startup.cs ×3), OpenSceneCheckAfterLogin (MainWindow.Tutorial.cs, MainWindow.Login.cs, Regression), StartSceneCheck (MainWindow.Startup.cs, Regression ×6), StepSceneCheck (MainWindow.Startup.cs, Regression ×5), SkipSceneCheck (MainWindow.cs: подписка на событие), FinishSceneCheck и UpdateSceneCheckUi — только внутри области;
  - поля: общие (остаются в окне) — scene, scenePath, ritualFacingRad, ritualRootPos, measuredFloorHeightM, session, gesturesFrozen, gestureDemoPose, journal; своей области с использованием в чужих файлах (переезжают + свойство-пересылка) — SceneCheckPoints (Startup, Regression), SceneCheckTolM (Solver, Regression), sceneCheckActive (Journal, Advisor, Regression), sceneCheckIndex (Journal, Regression), sceneCheckErrors (Regression), sceneCheckDoneUntil (Advisor); своей области без чужих пользователей (переезжают, строка удалена) — SceneCheckDoneSec, sceneCheckClock, sceneCheckTracker; остаётся в окне и передаётся в конструктор — sceneCheckAccept (инициализатор читает константу окна SceneSetupHoldDriftDeg; Settings.cs меняет NeedHoldSec);
  - Regression/PreGameRegression.cs — это partial class MainWindow: обращения к полям из проверок сохранятся через свойства-пересылки без правки чужих файлов.
- 06:08 — пишу скрипт переноса по строкам в .pm копии.
- 06:14 — скрипт `.pm/scenecheck-move.ts` выполнил перенос и проверку строк: 10 методов, 287 строк блоков (269 непустых), построчный дифф исходных блоков против региона нового файла — отличий 9, все допустимые (private → internal в строках-подписях; UpdateSceneCheckUi осталась private — зовётся только внутри фичи). Создан `Features/SceneCheckFeature.cs` (обе поверхности + 9 полей области из MainWindow.cs + конструктор + перенесённые методы).
- 06:15 — `MainWindow.SceneCheck.cs` переписан: 8 пересылок в одну строку (FinishSceneCheck и UpdateSceneCheckUi без пересылок — внешних вызовов нет), ленивое свойство `sceneCheckFeature` + поле `_sceneCheckFeature`, явная реализация ISceneCheckHost (12 членов). В строке класса `PreGameChrome.SceneCheck.cs` дописан `ISceneCheckView`. В MainWindow.cs заменены 6 строк полей области пересылками-свойствами, удалены 3 поля с их doc-комментариями (SceneCheckDoneSec, sceneCheckClock, sceneCheckTracker); sceneCheckAccept и общие поля не тронуты. GameChrome.cs не задействован: все 10 членов вида — на PreGameChrome.
- 06:16 — сборка решения. Три итерации: (1) не хватало `using DanceLab.Capture` в файле области — добавлено; (2) в ISceneCheckView не хватало трёх членов вида из ApplySceneParamsSave (SelectedDiagonalStep, SelectedSensorHeightStep, SelectedSensorHeightBySensor) — добавлены; (3) сборка 0 ошибок / 0 предупреждений.
- 06:17 — тесты написаны и прогнаны; финальная сверка файлов.

## Итог

### Перенесено
- 10 методов области «быстрая проверка сцены» из `MainWindow.SceneCheck.cs` в класс `SceneCheckFeature` (`tools/player_trial/Features/SceneCheckFeature.cs`, новый, 489 строк): CalibrateSceneFromRitual (40 строк блока), SaveScene (23), ApplySceneParamsSave (39), DemoSceneParams (12), OpenSceneCheckAfterLogin (27), StartSceneCheck (16), StepSceneCheck (78), FinishSceneCheck (34), SkipSceneCheck (11), UpdateSceneCheckUi (7). Всего 287 строк блоков, из них 269 непустых. Конструктор фичи только запоминает переданное (host, вид, journal, sceneCheckAccept).
- 9 полей области из `MainWindow.cs` (строки 627-657) перенесены в фичу вместе со своими doc-комментариями: SceneCheckPoints, SceneCheckTolM, SceneCheckDoneSec, sceneCheckActive, sceneCheckIndex, sceneCheckErrors, sceneCheckClock, sceneCheckDoneUntil, sceneCheckTracker. `MainWindow.SceneCheck.cs` теперь 49 строк: пересылки + реализация ISceneCheckHost. Имя свойства фичи — `sceneCheckFeature` (свободно, конфликтов нет); поле `_sceneCheckFeature`.

### Проверка строк (скрипт `.pm/scenecheck-move.ts`)
- Перенос по строкам скриптом (Node TS, `.pm` копии). Построчный дифф исходных блоков против перенесённого региона нового файла: отличий 9, все 9 допустимые — строки-подписи методов, единственное изменение `private` → `internal` (UpdateSceneCheckUi осталась private — зовётся только из фичи). Остальные 278 строк слово в слово. Тела методов не менялись ни в одном слове: имена членов окна и вида сохранены локальными пересылками в фиче (`private SceneSettings scene => host.Scene;` и т. п.).

### Поверхности (обе объявлены в Features/SceneCheckFeature.cs; в отчёте — член: число вызовов в перенесённом коде)
- `ISceneCheckView` (13 членов, 26 вызовов; реализует PreGameChrome — интерфейс дописан в строке класса `PreGameChrome.SceneCheck.cs`; все члены вида уже были public, правок видимости не потребовалось): Show — 4, CurrentScreen — 3, SetSceneCheckOverTolerance — 3, SetSceneCheck — 3, SetSceneCheckNoScreen — 2, SetSceneCheckHold — 2, SetMeasuredSensorHeight — 2, SelectedSensorHeightStep — 2, SetSceneCheckPoint — 1, SetScene — 1, SelectedSensorHeightBySensor — 1, SelectedDiagonalStep — 1, SceneCheckViewRect — 1. `GameChrome.SceneCheck.cs` не создавался: все члены вида лежат в PreGameChrome, к GameChrome перенесённый код не обращается.
- `ISceneCheckHost` (12 членов, 34 обращения; реализует MainWindow явными реализациями интерфейса в `MainWindow.SceneCheck.cs` — закрытые члены окна остались закрытыми, чужие файлы не правились): Scene — 17 (6 записей, 11 чтений), ScenePath — 4, MeasuredFloorHeightM — 3, RitualFacingRad — 2, shell (ActualWidth/ActualHeight) — 2, RitualRootPos — 1, Session — 1, GesturesFrozen — 1, GestureDemoPose — 1, NearestPoseForGestures — 1, GestureScreenPlane — 1, SayDebug — 1. Контрол shell отдаётся поверхностью целиком (`Grid shell { get; }`) по прецеденту IViewsView (ViewsFeature) — имена в телах сохранены.
- Устройства и ядро напрямую: `SessionJournal?` в конструкторе (Note — 2, Reason — 2 в перенесённом коде); `SceneSetupShowAccept sceneCheckAccept` в конструкторе; FlowMachine и FlowActions перенесённый код не зовёт — не передавались; хранилище SceneStore зовётся как сегодня (статика ядра).

### Пересылки (8, все в одну строку в MainWindow.SceneCheck.cs; вызывающий код в чужих файлах не менялся)
- CalibrateSceneFromRitual → MainWindow.Login.cs:91 (ILoginHost), SaveScene → MainWindow.Solver.cs:171, MainWindow.SceneSetup.cs:552, Regression/PreGameRegression.cs (×2), ApplySceneParamsSave → подписка MainWindow.cs:1877, DemoSceneParams → MainWindow.Startup.cs (×3, статическая пересылка), OpenSceneCheckAfterLogin → MainWindow.Tutorial.cs:43, MainWindow.Login.cs:90, Regression:569, StartSceneCheck → MainWindow.Startup.cs:191, Regression (×6), StepSceneCheck → MainWindow.Startup.cs:786, Regression (×5), SkipSceneCheck → подписка MainWindow.cs:1813.
- Без пересылок: FinishSceneCheck, UpdateSceneCheckUi — внешних вызовов нет.
- Иммущество входа (MainWindow.Input.cs не трогался): регистраций действий таблицы и мостов `Legacy…` этой области в файле НЕ НАЙДЕНО (фактический поиск; из области там только чтение `preGame.CurrentScreen == PreGameScreen.SceneCheck`, строка 83 — состояние вида, не действие области). Подписки вида в конструкторе окна (MainWindow.cs:1813, 1877) покрыты пересылками.

### Таблица полей (поле — области-пользователи — решение)
| Поле | Пользователи вне области | Решение |
| --- | --- | --- |
| scene | LoginFeature, Solver, Startup, SceneFeature | общее: осталась в окне, фича через host.Scene (get+set) |
| scenePath | Startup, Regression | осталась, host.ScenePath (get) |
| ritualFacingRad | LoginFeature (пишет) | осталась, host.RitualFacingRad (get) |
| ritualRootPos | LoginFeature (пишет) | осталась, host.RitualRootPos (get) |
| measuredFloorHeightM | SceneFeature (get+set) | осталась, host.MeasuredFloorHeightM (get) |
| session | общее (Login, Tutorial, Play…) | осталась, host.Session (get) |
| gesturesFrozen | Startup, Input, SceneSetup, Shots | осталась, host.GesturesFrozen (get) |
| gestureDemoPose | Input, SceneSetup, Regression | осталась, host.GestureDemoPose (get) |
| SceneCheckPoints | Startup:588, Regression | переехала (internal static readonly), пересылка-свойство static одной строкой |
| SceneCheckTolM | Solver:73,166, Regression | переехала (internal const), пересылка-свойство static |
| SceneCheckDoneSec | нет | переехала (private const), строка и её комментарий удалены |
| sceneCheckActive | Journal:58, Advisor:148-150, Regression (чтение+запись) | переехала (internal), пересылка get+set |
| sceneCheckIndex | Journal:59, Regression (чтение) | переехала (internal), пересылка get |
| sceneCheckErrors | Regression:385-444 (чтение) | переехала (internal readonly), пересылка get |
| sceneCheckClock | нет | переехала (private), строка и комментарий удалены |
| sceneCheckDoneUntil | Advisor:154-156 (чтение+запись) | переехала (internal), пересылка get+set |
| sceneCheckTracker | нет | переехала (private readonly), строка и комментарий удалены |
| sceneCheckAccept | Settings:289 (меняет NeedHoldSec); инициализатор читает константу окна SceneSetupHoldDriftDeg | осталась в окне, передана в конструктор фичи (как tutorialStopTracker) |

Regression/PreGameRegression.cs — это `partial class MainWindow`: обращения проверок к sceneCheckActive/Index/Errors/DoneUntil и к пересылкам методов работают через свойства окна без правки файла проверок. MainWindow.cs: изменены только строки полей области (6 замен на пересылки, 3 удаления с комментариями); sceneCheckAccept, общие поля и все комментарии над ними не тронуты.

### Тесты
- `tests/DanceLab.View.Tests/SceneCheckFeatureTests.cs` — новый, 15 фактов (требовалось не менее 5), записывающие заглушки StubSceneCheckView/StubSceneCheckHost, STA-поток StaRunner (Grid для shell), журнал null, файл сцены — пустой путь (SaveScene выходит рано, файловых операций нет).
- Покрытие: OpenSceneCheckAfterLogin — 3 факта (без сессии ничего; без экрана — предложение, S114/T110b; с экраном — старт проверки с первым вызовом UpdateSceneCheckUi), StartSceneCheck — в факте 3 (сброс, кольцо в 0, показ экрана и точки), SkipSceneCheck — 2 (на экране — сброс и меню; вне — только сброс), FinishSceneCheck — 2 (в допуске: итог в сцену, «сцена верна», автоуход через 3.0 с; выше: «точность ниже допуска», предложение настройки, без записи), ApplySceneParamsSave — 3 (ничего не выбрано; диагональ 65; внесённая высота 1,4 → пол сцены; «по сенсору» → измеренная 1,3 возвращается), CalibrateSceneFromRitual — 2 (без данных ритуала ничего; направление 0,2 рад + плоскость пола 1,25 м → FacingDeg, точка (0; 0,95; 0), пол, «рядом»), SaveScene — 1 (пустой путь — ничего), DemoSceneParams — 1 (фикстура S119: экран 65″, пол 1,2 м, проверка 0,05 м).
- Не проверяются без окна (медиа/устройства/таймеры): StepSceneCheck (трекер руки GestureTracker, часы, SystemSounds при приёме точки), SaveScene с непустым путём (запись файла через SceneStore).

### Прогон
- `dotnet build C:/work/dancelab-wt/feat-scenecheck/DanceLab.sln -p:NuitrackNet=…`: 0 ошибок, 0 предупреждений.
- `dotnet test C:/work/dancelab-wt/feat-scenecheck/DanceLab.sln --no-build -p:NuitrackNet=…` (один вызов): не пройдено 0. DanceLab.Core.Tests 491 пройдено / 2 пропущено (существовавший до задачи пропуск PointingRayTests), DanceLab.Capture.Tests 57/0, DanceLab.View.Tests 492/0 (включая 15 новых фактов). Итого 1040 пройдено, 0 не пройдено, 2 пропущено.
- Регрессии с окном (pregame, duo, ui, снимки) не запускались — запрещено брифом.

### Не подтвердил / отклонения от буквы брифа
1. Пересылки для статических членов: шаблон говорит «свойство-пересылка в одну строку» — для static-поля SceneCheckPoints и const SceneCheckTolM сделаны static-свойства в одну строку (`private static double SceneCheckTolM => SceneCheckFeature.SceneCheckTolM;`): экземплярная пересылка на статический член невозможна, вызовы в Startup/Solver/Regression не менялись.
2. `Grid shell` в ISceneCheckHost отдан целиком (не два числа-члена): перенос тел слово в слово требует сохранить имя `shell`, а прецедент ViewsFeature (IViewsView отдаёт контролы с именами окна) это разрешает. Поверхность по-прежнему узкая: единственное использование — ActualWidth/ActualHeight в StepSceneCheck.
3. Сохранение поведения подтверждено сборкой 0/0 и безоконными тестами; прогон regame/duo/ui с окном по принципу 11 не выполнялся — запрещён брифом, подтвердить числа прогонов «не подтвердил».
4. Инвентаризация `arch-facts-areas.md` не использовалась построчно (устарела по номерам строк) — все факты свергнуты фактическим поиском по файлам копии.
