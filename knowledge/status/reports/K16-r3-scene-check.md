# K16-R3: вынос сценария быстрой проверки сцены в PreGameSceneCheckRegression

Статус: завершена (бюджет 45 минут с 12:10 мск, уложилась).
Источник: tools/player_trial/Regression/PreGameRegression.cs (корневой метод RunPreGameRegression,
после R2), группа «Проверка сцены». Новый файл:
tools/player_trial/Regression/PreGameSceneCheckRegression.cs, класс
internal sealed PreGameSceneCheckRegression, один метод Run().

## Что сделано

- Тело группы перенесено слово в слово в PreGameSceneCheckRegression.Run(): начало — комментарий
  «(а) точные демо-лучи…» (в корне после R2; комментарий и тело прежней локальной функции
  CheckDrivePoint уехали в demos при R1, в корне оставалась однострочная пересылка), конец —
  `gesturePlaneFromScene = false;` включительно (проверки «быстрая проверка закончилась после
  трёх точек», «сцена верна», вход в полную настройку с ошибки, «Позже», сценарий без сцены,
  голос да/нет, плоскость курсора по предположению). Порядок шагов сохранён.
- В корне на месте группы (сразу после `await login.Run();`) — создание класса и вызов
  `sceneCheck.Run();`; следующая группа «Меню, настройки, параметры сцены» (комментарий
  «1c-параметры», `AssertScreenFits("главное меню")`) осталась в корне без изменений.
- Пересылка `void CheckDrivePoint(…) => demos.CheckDrivePoint(…)` снята: её звали только внутри
  группы (вызовы 118, 155, 168, 222 по нумерации до переноса — все уехали); вызовов в корне не
  осталось, однострочной пересылки нет.
- Открыты члены окна (см. таблицу ниже); добавлены свойства ForChecks для изменяемых полей.

## Таблица замен (только эти, вне строковых литералов и комментариев)

| Было (в корне) | Стало (в новом классе) | Число строк с заменой |
|---|---|---|
| `Assert(` | `checks.Assert(` | 35 вызовов |
| `AssertScreenFits(` | `ui.AssertScreenFits(` | 1 |
| `CheckDrivePoint(` | `demos.CheckDrivePoint(` | 4 |
| `SceneCheckPoints` | `MainWindow.SceneCheckPoints` | 2 |
| `SceneCheckTolM` | `MainWindow.SceneCheckTolM` | 6 |
| `sceneCheckActive` | `window.sceneCheckActive` | 8 (одна — запись) |
| `sceneCheckIndex` | `window.sceneCheckIndex` | 9 |
| `sceneCheckErrors` | `window.sceneCheckErrors` | 4 |
| `gestureDemoPose` | `window.GestureDemoPoseForChecks` | 3 |
| `gesturePlaneFromScene` | `window.GesturePlaneFromSceneForChecks` | 2 (обе записи) |
| `gestureSceneSuppressed` | `window.GestureSceneSuppressedForChecks` | 2 (обе записи) |
| `scenePath` | `window.ScenePathForChecks` | 4 |
| `scene` | `window.SceneForChecks` | 10 (3 записи, 7 чтений) |
| `preGame` | `window.preGame` | ~60 |
| `shell` | `window.shell` | 10 |
| `gestures` | `window.gestures` | 12 |
| `tuning` | `window.TuningForChecks` | 1 |
| `StartSceneCheck(` | `window.StartSceneCheck(` | 4 |
| `StepSceneCheck(` | `window.StepSceneCheck(` | 3 |
| `SaveScene(` | `window.SaveScene(` | 1 |
| `OpenSceneCheckAfterLogin(` | `window.OpenSceneCheckAfterLogin(` | 1 |
| `GestureScreenPlane(` | `window.GestureScreenPlane(` | 3 |
| `OnVoiceCommand(` | `window.OnVoiceCommand(` | 2 |
| `GesturePointAt(` | `window.GesturePointAt(` | 1 |
| `WithHeadShift(` | `MainWindow.WithHeadShift(` | 1 |
| `DriveGestures(` | `window.DriveGestures(` | 11 |
| `CollectGestureTargets(` | `window.CollectGestureTargets(` | 4 |
| `FindButtonByText(` | `MainWindow.FindButtonByText(` | 5 |

Say( в группе нет (0). Литералы проверок и комментарии не менялись; замены применялись только
к кодовым сегментам строк (сканер строковых литералов и комментариев в .pm/transfer_r3.cjs).

## Доказательство переноса (правило 5)

- (а) Мультимножество вызовов Assert/Say с литералами, сканер .pm/calls_scan.cjs (посимвольный,
  пропускает литералы и комментарии): «до» — корень на git HEAD (снимок .pm/r3_before_root.cs,
  список .pm/r3_before_literals.txt): 453 записи (417 Assert + 36 Say, включая две локальные
  пересылки корня void Assert/void Say без литералов); «после» — корень + новый файл
  (.pm/r3_after_literals.txt): 453 записи (382+36 по корню, 35+0 по новому файлу). Diff пуст —
  число, имена и литералы совпадают.
- (б) Строки кода снятого тела: снято 244 — дословно 76 — после разрешённых замен 168 —
  не найдено 0 (.pm/prove_transfer.cjs). Включая строки-комментарии: 298 непустых —
  130 дословно — 168 после замен — не найдено 0 (комментарии переносились без правок,
  строки с кодом и хвостовым комментарием считались после замен).
- (в) Строки кода (непустые, без строк-комментариев, .pm/calls_scan.cjs codelines):
  PreGameRegression.cs 2770 → 2527 (снято 244 кода группы + 1 пересылка, добавлено 2 строки
  вызова); PreGameSceneCheckRegression.cs 274 (244 перенесённых + 30 строк класса).
  Ожидание задачи «корень ~2190, новый файл ~330» считалось от базы до R1/R2 (группа 357–700
  исходного файла включала тело CheckDrivePoint и хвост «1 из 3», уехавшие в demos и login при
  R1/R2); фактическая база после R2 — 2770, потому числа другие.

## Сборка и тесты (правило 6)

- `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`:
  ошибок 0, предупреждений 0.
- tests/DanceLab.View.Tests: 792 пройдено, 0 не пройдено (прогон по bin/x64/Debug/net48 —
  решение собирается в платформу x64, `dotnet test` по папке проекта не находит DLL в bin/Debug).
- tests/DanceLab.Core.Tests: 594 всего — 592 пройдено, 2 пропущено (существующий SKIP
  PointingRayTests.OwnerRecording_PointingRay_SolverConverges), 0 не пройдено.
- Живой прогон с окном не делался (запрещён брифом; приёмка — у ведущего после слияния).

## Члены окна со сменой видимости (комментарий `// internal: Regression/PreGameSceneCheckRegression (К16-e)`)

| Член | Было | Стало |
|---|---|---|
| MainWindow.SceneCheckTolM (MainWindow.cs:602) | private static | internal static |
| MainWindow.sceneCheckActive (MainWindow.cs:605) | internal, private set | internal, set (пишет группа, строка «аккуратный сброс») |
| MainWindow.sceneCheckErrors (MainWindow.cs:611) | private (get-only) | internal (только чтение) |
| MainWindow.SaveScene (MainWindow.SceneCheck.cs:27) | private | internal |
| MainWindow.OpenSceneCheckAfterLogin (MainWindow.SceneCheck.cs:30) | private | internal |
| MainWindow.OnVoiceCommand (MainWindow.Input.cs:677) | private | internal |
| MainWindow.GestureScreenPlane (MainWindow.Input.cs:811) | private | internal |
| MainWindow.GesturePointAt (Regression/Drivers.cs:187) | private | internal |
| MainWindow.WithHeadShift (Regression/Drivers.cs:210) | private static | internal static |
| MainWindow.SceneForChecks (MainWindow.cs, блок ForChecks) | — | новое, internal, get+set |
| MainWindow.GesturePlaneFromSceneForChecks | — | новое, internal, get+set |
| MainWindow.GestureSceneSuppressedForChecks | — | новое, internal, get+set |
| MainWindow.TuningForChecks | — | новое, internal, только чтение |

Уже открытые R1/R2 использованы как есть: sceneCheckIndex, SceneCheckPoints (static),
StartSceneCheck, StepSceneCheck, DriveGestures, CollectGestureTargets, FindButtonByText (static),
preGame, shell, gestures, ScenePathForChecks, GestureDemoPoseForChecks.

## Значения между группами

- Локальные переменные группы за её границами не читаются (скрипт, 0 вхождений после строки
  428): в поле класса не уходит ничего, изменяемых полей состояния у класса нет.
- Окно в конструктор не копируется; группа создаёт класс корневым кодом вместе с checks/ui/demos.
- Изменяемое поле окна `scene`, которое группа пишет и которое читают/пишут поздние группы
  (Г3 «Меню, настройки, параметры сцены»: строки 529, 594, 619 корня), читается и пишется через
  новое свойство `window.SceneForChecks` (get+set), поле окна осталось private — корень и
  поздние группы продолжают звать его как поле окна, изменений в их коде не нужно.

## Проверка по правилу координатора (переписываемые поля состояния окна)

Каждое поле окна, читаемое перенесённой группой, читается через окно в момент проверки;
ничего из перечисленного нет в конструкторе или полях нового класса:

| Поле | Переписывается в ходе прогона | Где | Как читает класс |
|---|---|---|---|
| opts | да (WithSeq на 3361-х корня) | — | группа не читает вовсе (grep по группе: 0) |
| scene | да | Startup.cs:49,197,460,469,508,531, Solver.cs:159, группы корня | window.SceneForChecks |
| tuning | да | MainWindow.cs:1085 (TuningStore.Load), ISettingsHost.Tuning, ApplyTuning | window.TuningForChecks |
| sceneCheckActive | да | SceneCheckFeature (internal bool, пишет StartSceneCheck/StepSceneCheck) | window.sceneCheckActive |
| sceneCheckIndex | да | SceneCheckFeature | window.sceneCheckIndex (get) |
| sceneCheckErrors | да | SceneCheckFeature (readonly-массив, элементы пишет тик) | window.sceneCheckErrors (get) |
| gestureDemoPose | да | DriveGestures, группы корня, окно | window.GestureDemoPoseForChecks |
| gesturePlaneFromScene | да | группы регрессии | window.GesturePlaneFromSceneForChecks |
| gestureSceneSuppressed | да | группы регрессии | window.GestureSceneSuppressedForChecks |
| scenePath | да | Startup.cs:45 | window.ScenePathForChecks (get) |
| preGame, shell, gestures | нет (readonly-ссылки) | MainWindow.cs:353, 784, 562 | window.* |
| StageForChecks, TrackForChecks, CardSeqForChecks и пр. | — | — | группа не читает |

Свойство `OptsForChecks` в копии отсутствует и не понадобилось: группа `opts` не читает.

## Концы строк и кодировка

Все шесть изменённых/созданных .cs — UTF-8 без BOM, CRLF, одиночных LF нет, перевод строки в
конце файла есть (проверено скриптом).

## Не подтвердил / проблемы

- Ожидания строк кода из задачи (корень ~2190, новый файл ~330) не совпали с фактом
  (2527 и 274): они считались от базы до R1/R2; база корня после R2 — 2770, и часть прежней
  группы уже уехала в demos (тело CheckDrivePoint) и login (хвост «1 из 3») при R1/R2.
  Границы группы определены по именам проверок, как требовало задание; содержание группы
  совпадает с перечнем задания полностью.
- `dotnet test` по папке проекта ищет DLL в bin/Debug и не находит её (сборка идёт в bin/x64);
  тесты прогнаны по полному пути DLL. На числа это не влияет.
- Прогон прогона pregame с окном не выполнялся (запрещён брифом) — поведение прогона
  подтверждается сверкой литералов и дословностью переноса; живая приёмка за ведущим.
