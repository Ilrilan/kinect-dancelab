# К16-r2: помощники показов сцены и сценарий входа (К16-c и К16-d)

Задача: вынести из `tools/player_trial/Regression/PreGameRegression.cs` пять локальных
функций-помощников показов сцены (CheckDrivePoint, SetupDrivePass, SetupPlaceWait,
SetupEnterPoints, SetupReachAccuracyLow) в `Regression/PreGameSceneDemos.cs` и сегмент
«Вход/ритуал + быстрая проверка» в `Regression/PreGameLoginRegression.cs` с методом `Run()`.
Поведение прогонов не меняется: тексты и порядок строк журнала и протокола те же.

## Сделал

- `tools/player_trial/Regression/PreGameSceneDemos.cs` (новый, 114 строк кода) — класс
  `internal sealed class PreGameSceneDemos`, конструктор `(MainWindow window, RegressionChecks
  checks, CultureInfo inv)`; методы `CheckDrivePoint`, `SetupDrivePass`, `SetupPlaceWait`,
  `SetupEnterPoints`, `SetupReachAccuracyLow` — тела локальных функций слово в слово,
  перенесены вместе со своими комментариями-преамбулами (строки 260–265, 900–909, 942–944,
  966–967, 1340–1342 прежней нумерации).
- `tools/player_trial/Regression/PreGameLoginRegression.cs` (новый, 149 строк кода) — класс
  `internal sealed class PreGameLoginRegression`, конструктор `(MainWindow window,
  RegressionChecks checks, PreGameUiChecks ui, PreGameSceneDemos demos, CultureInfo inv)`;
  один метод `public async Task Run()` — сегмент «1: старт на экранах до трека … 16:9 макет»
  (строки 105–259 прежней нумерации) слово в слово, порядок шагов тот же.
- Корень `PreGameRegression.cs`: на месте пяти перенесённых локальных функций — однострочные
  пересылки в `demos.Имя(…)`; на месте сегмента входа — `var login = new PreGameLoginRegression(…)`
  и `await login.Run();` (внутри прежнего try — catch с литералом «ASSERT сценарий упал: FAIL»
  остался в корне нетронутым); добавлены создание `demos` (после `ui`) и присваивание
  `demos.SetupPassTicks = setupPassTicks;` (после вычисления `setupPassTicks` — строка 910
  осталась в корне, её читает и корень на строке 1068); `checkMock` в корне заменён на
  `demos.CheckMock` (строки 326, 417, 418). Остальной сценарий не менялся.
- Видимость членов окна (файлы MainWindow.cs, MainWindow.Startup.cs,
  MainWindow.Login.cs, MainWindow.Ritual.cs, MainWindow.SceneCheck.cs, MainWindow.SceneSetup.cs,
  MainWindow.Input.cs, Regression/Drivers.cs) — перечень ниже. По поправке ведущего шесть
  изменяемых полей (`ritualDemo`, `ritualLastTickUtc`, `gestureDemoPose`, `ritualMatch`,
  `lastRitualState`, `scenePath`) возвращены в `private` и закрыты свойствами `ForChecks`
  (три только чтение, три чтение+запись); у `profiles`, `profilesPath`, `sceneCheckActive`
  сеттер сделан `private set` (новые классы их только читают).
- Концы строк CRLF, UTF-8 без BOM, перевод строки в конце файла — во всех изменённых файлах
  проверено скриптом.

### Таблица замен (разрешённые; тела иначе не менялись)

| Было (в теле) | Стало | Где |
|---|---|---|
| `Assert(…)` / `Say(…)` | `checks.Assert(…)` / `checks.Say(…)` | оба новых файла |
| `Tr()` / `AssertLoginPanelsInArea()` | `ui.Tr()` / `ui.AssertLoginPanelsInArea()` | PreGameLoginRegression |
| члены окна (`preGame`, `shell`, `playRoot`, `profiles`, `profilesPath`, `sceneCheckIndex`, `sceneCheckActive`, `sceneSetupAims`, `sceneSetupPassAims`, методы `OnTick`, `ShowLogin`, `StepRitual`, `StartSceneCheck`, `StepSceneCheck`, `StepSceneSetup`, `StartSceneSetup`, `UpdateGestures`, `DriveGestures`, `SceneSetupPlaceName`, `SceneSetupDemoShiftM`) | `window.<член>` | оба новых файла |
| `stage` / `track` | `window.StageForChecks` / `window.TrackForChecks` | PreGameLoginRegression (свойства R1) |
| `ritualDemo` / `ritualLastTickUtc` (пишет сценарий входа) | `window.RitualDemoForChecks` / `window.RitualLastTickUtcForChecks` | PreGameLoginRegression |
| `ritualMatch` / `lastRitualState` / `scenePath` (только чтение) | `window.RitualMatchForChecks` / `window.LastRitualStateForChecks` / `window.ScenePathForChecks` | PreGameLoginRegression |
| `gestureDemoPose` (пишут тела) | `window.GestureDemoPoseForChecks` | PreGameSceneDemos |
| `cardSeq`, `ritualT`, `leaderT` | `window.CardSeqForChecks`, `window.RitualTForChecks`, `window.LeaderTForChecks` | PreGameLoginRegression (новые свойства) |
| `sceneSetupStage`, `sceneSetupPoint`, `sceneSetupRound`, `sceneSetupPlace`, `sceneSetupPauseUntil` | `window.SceneSetupStageForChecks`, `…PointForChecks`, `…RoundForChecks`, `…PlaceForChecks`, `…PauseUntilForChecks` | PreGameSceneDemos (новые свойства) |
| `RitualDemoLimitSec` | `window.RitualDemoLimitSec` (private→internal) | PreGameLoginRegression |
| `SceneCheckPoints`, `SceneSetupTargets`, `SetupMaxRounds` (статические) | `MainWindow.SceneCheckPoints`, `MainWindow.SceneSetupTargets`, `MainWindow.SetupMaxRounds` | PreGameSceneDemos |
| `FindButtonByText(…)` (статический) | `MainWindow.FindButtonByText(…)` | PreGameSceneDemos |
| `checkMock` (захваченный local) | поле `checkMock` + свойство `CheckMock` класса demos: тела читают поле дословно; сценарий входа и корень пишут/читают `demos.CheckMock` | оба + корень |
| `setupPassTicks` (захваченный local корня) | поле `setupPassTicks` + свойство `SetupPassTicks` класса demos; корень присваивает его сразу после вычисления (строка 910) | PreGameSceneDemos + корень |
| `setupShiftPx` (захваченный local корня, строка 1157) | параметр `SetupReachAccuracyLow(double setupShiftPx)`; корневая пересылка передаёт его | PreGameSceneDemos |
| `void Имя(…)` (заголовки локальных функций) | `public void Имя(…)` (методы класса) | оба новых файла |

### Значения между группами (правило брифа)

- `checkMock` (Rect): создаёт сегмент входа (строка 241), перезаписывает корень в группе
  «Проверка сцены» (строка 326), читают корень (417–418) и `CheckDrivePoint` (demos). Стало
  полем класса demos со свойством `CheckMock` (get/set): читающее тело `CheckDrivePoint`
  осталось дословным, а пишущих групп две (сегмент входа и корень), поэтому сеттер необходим —
  по образцу `PreviewOfferSeen` из R1. Отступление от формулировки «свойство только для
  чтения»: свойство с сеттером, см. «Не подтвердил».
- `setupPassTicks` (int): создаёт корень (строка 910, читается корнем же на строке 1068),
  читает тело `SetupDrivePass`. Стало полем demos со свойством `SetupPassTicks`; корень
  присваивает его сразу после вычисления — одна новая строка в корне, на порядок шагов и
  журнал не влияет (значение то же, присваивание до первого показа).
- `setupShiftPx` (double, строка 1157): создаёт и читает корень, читает тело
  `SetupReachAccuracyLow` — параметр метода, корневая пересылка передаёт значение.

### Члены окна со сменой видимости

Изменяемые поля состояния окна остались `private`; доступ — через свойства `ForChecks`
(образец `StageForChecks`/`TrackForChecks` из R1). Новые свойства (14):
`RitualMatchForChecks`, `LastRitualStateForChecks`, `ScenePathForChecks` — только чтение;
`RitualDemoForChecks`, `RitualLastTickUtcForChecks`, `GestureDemoPoseForChecks` — чтение и
запись (тела новых классов эти поля пишут); `CardSeqForChecks`, `RitualTForChecks`,
`LeaderTForChecks` (К16-d), `SceneSetupStageForChecks`, `SceneSetupPointForChecks`,
`SceneSetupRoundForChecks`, `SceneSetupPlaceForChecks`, `SceneSetupPauseUntilForChecks`
(К16-c) — только чтение.

internal остались: поля-объекты `playRoot`, `sceneSetupAims`, `sceneSetupPassAims`
(readonly, читаются телами); статические `SceneCheckPoints`, `SceneSetupTargets`,
`SetupMaxRounds`; свойство `RitualDemoLimitSec`; свойства-пересылки к фичам `sceneCheckIndex`
(только чтение), `sceneCheckActive`, `profiles`, `profilesPath` — у трёх последних сеттер
сделан `private set`, так как новые классы их только читают (компилятор записи из новых
классов не показал). Методы private→internal (11): `OnTick`, `ShowLogin`,
`StepRitual`, `StartSceneCheck`, `StepSceneCheck`, `StartSceneSetup`, `StepSceneSetup`,
`SceneSetupPlaceName`, `SceneSetupDemoShiftM`, `UpdateGestures`, `DriveGestures`.

## Доказательство переноса (скрипты .pm: r2_before_asserts.json, r2_moved_segments.json, r2_proof.cjs)

- (а) Вызовы Assert/Say: до (корень после R1) 448 Assert + 38 Say = 486; после (корень +
  новые файлы: корень 453, demos 6, login 27) = 486; имена и мультимножество литералов
  совпадают без расхождений.
- (б) Строки снятых тел (с комментариями, без пустых): снято 257 — дословно 159 — после
  разрешённых замен 97 — не найдено 1. «Не найдено» — строка `void SetupReachAccuracyLow()`:
  метод получил параметр `setupShiftPx` (захваченная переменная корня), перечень выше.
  «Дословно» — совпадение по тексту без учёта отступа (уровень вложенности в новом файле на
  4 пробела меньше: тело метода класса вместо блока try корневого метода); «после замен» —
  совпадение после канонизации перечисленных замен.
- (в) Строки кода (непустые, без строк-комментариев): корень PreGameRegression.cs
  2969 → 2770; PreGameSceneDemos.cs 114; PreGameLoginRegression.cs 149.

## Сборка и тесты

- `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`:
  ошибок 0, предупреждений 0 (первая сборка после переноса).
- `dotnet test tests/DanceLab.Core.Tests` (x64, --no-build): не пройдено 0, пройдено 592,
  пропущено 2, всего 594 — как ожидалось (594).
- `dotnet test tests/DanceLab.View.Tests` (x64, --no-build): не пройдено 0, пройдено 792,
  пропущено 0, всего 792 — как ожидалось (792).
- Прогон с окном делает ведущий после слияния; окно игры не запускалось.

## Не подтвердил / расхождения с заданием

- Ожидание «корень 2969 → около 2520» не подтвердилось: перенесённые сущности задачи — 208
  строк кода (118 сегмент входа + 90 тел пяти помощников), плюс 9 строк добавлено в корень
  (пересылки, создание классов, присваивание SetupPassTicks) — фактически 2770. Оценка ~449
  строк не соответствует перечню сущностей в задании; резать больше нечего — правило «резать
  по сущностям» и границы групп соблюдены.
- Ожидание «PreGameLoginRegression.cs 150–160» дало 149: сегмент Run() начинается с
  «1: старт…», а не со строки `Say("regress pregame: старт…")` и настройки profiles (строки
  90–102, 9 строк кода). Причина: они стоят до try, а catch этого try печатает литерал
  «ASSERT сценарий упал: FAIL»; перенос их внутрь Run() (вызов внутри try) менял бы поведение
  пути отказа (исключение в File.Delete/DemoProfiles.Build перестало бы выходить из метода
  необработанным). По правилу «поведение прогонов не меняется» строки оставлены в корне.
  Числа 100–120 для PreGameSceneDemos.cs подтвердились (114).
- Свойство `CheckMock` сделано с сеттером (не «только чтение»): сегмент входа создаёт
  значение, корень перезаписывает его на строке 326 (группа «Проверка сцена») — по образцу
  `PreviewOfferSeen` из R1. Свойство `SetupPassTicks` — тоже с сеттером (корень задаёт
  вычисленное значение).
- В конструкторе PreGameLoginRegression нет `Options opts`: сегмент Run() не читает opts
  (строка 90 с `opts.Seq` осталась в корне) — перечень конструктора в задании примерный
  («прочие захваченные переменные по компилятору»).
- Конструктор PreGameSceneDemos — `(window, checks, inv)` без захваченных переменных:
  `checkMock` и `setupPassTicks` вычисляются позже создания класса (значения к моменту
  вызовов другие), поэтому они передаются полями/параметрами, а не параметрами конструктора.
- Живой прогон pregame с окном невозможен в копии (запрещено брифом) — сверка порядка строк
  журнала подтверждается только диффом литералов и сохранением порядка вызовов; приёмка —
  прогон ведущего после слияния.

## Ход работы

- Снимок «до» в `.pm/r2_before_asserts.json`: PreGameRegression.cs — 2969 строк кода,
  448 вызовов Assert(, 38 вызовов Say( (после R1, коммит ed2ea3c).
- Сопоставление использований пяти помощников: CheckDrivePoint — объявление 266, вызовы 290,
  327, 340, 394 (Г2 остаётся в корне); SetupDrivePass — объявление 911, вызовы 984, 1082,
  1105, 1163, 1237, 1349; SetupPlaceWait — объявление 945, вызовы 1162, 1236, 1348;
  SetupEnterPoints — объявление 968, вызовы 1156, 1233, 1345, 1467; SetupReachAccuracyLow —
  объявление 1343, вызовы 1360, 1389, 1420, 1445. Вложенный вызов SetupReachAccuracyLow →
  SetupEnterPoints ушёл в прямой вызов внутри класса demos.
- Сборка после переноса: 0/0; Core 594 (592+2 skip), View 792 — без изменений.
Поправка ведущего (первый контур): перенос принят; шесть изменяемых полей окна
возвращены в private со свойствами ForChecks (RitualMatchForChecks, LastRitualStateForChecks,
ScenePathForChecks — только чтение; RitualDemoForChecks, RitualLastTickUtcForChecks,
GestureDemoPoseForChecks — чтение и запись), у profiles/profilesPath/sceneCheckActive сеттер
сделан private set; замены в новых классах: 5+4+1+9+10+3 вхождений; поиском подтверждено
0 вхождений этих шести имён после window. в tools/player_trial/Regression/; сборка 0/0,
Core 594 (592+2 skip), View 792 — без изменений; файл отчёта переведён на CRLF.
