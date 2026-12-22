# К16, задача R4: сценарий «Меню, настройки, параметры сцены»

Копия: `C:\work\dancelab-wt\k16r4` (ветка основной линии, HEAD c01ef66).
Продолжение после сбоя тарифа: правки предшественника сохранены, сборка доведена до зелёной, доказательства собраны.
Источник группы: `tools/player_trial/Regression/PreGameRegression.cs` (до задачи 3096 сырых строк, 2527 строк кода — совпадает с брифом «после R3 около 2527»; группа в HEAD — строки 112–302, 191 сырая строка).

## Что сделано

- Проверены правки предшественника: новый файл `tools/player_trial/Regression/PreGameMenuRegression.cs` (класс `internal sealed class PreGameMenuRegression`, конструктор `(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)`, метод `Run()`); в корне `PreGameRegression.cs` на месте группы две строки внутри того же try: `var menu = new PreGameMenuRegression(this, checks, ui, inv);` и `menu.Run();` (строки 112–113 корня); `ApplyTuning` открыт (`private` → `internal` в `MainWindow.Settings.cs`, комментарий `// internal: Regression/PreGameMenuRegression (К16-f)`); новое свойство `internal string TuningPathForChecks => tuningPath;` рядом с полем `tuningPath` в `MainWindow.cs` с комментарием «только чтение: путь задаётся при старте».
- Исправлены две проблемы сборки предшественника: добавлен `using DanceLab.Core.Flow;` (перечисление `PreGameScreen` живёт в `src/DanceLab.Core/Flow/Screens.cs`; тот же using стоит в образцах `PreGameSceneCheckRegression.cs` и корне); обращение `window.SceneSetupTargets[0]` заменено на `MainWindow.SceneSetupTargets[0]` — `SceneSetupTargets` внутренний статический член окна (`MainWindow.cs:635`), зовётся через имя класса, как в `PreGameSceneDemos.cs`.
- Порядок шагов корня не менялся: корень остался оглавлением вызовов, следующая группа «Полная настройка» на месте (комментарий «// 1c-настройка …», `AssertScreenFits("главное меню")`, `var setupButton = FindButtonByText(preGame.Root, "Настройка сцены");`). Пересылок помощников группа не требует — снимать в корне нечего, точки вызова не менялись.

## Таблица замен (все — из разрешённых брифом)

| Было | Стало |
|---|---|
| `Assert(` | `checks.Assert(` |
| `AssertScreenFits(` | `ui.AssertScreenFits(` |
| `preGame` | `window.preGame` |
| `shell` | `window.shell` |
| `CollectGestureTargets(` | `window.CollectGestureTargets(` |
| `DriveGestures(` | `window.DriveGestures(` |
| `StartSceneSetup(` | `window.StartSceneSetup(` |
| `StepSceneSetup(` | `window.StepSceneSetup(` |
| `SaveScene(` | `window.SaveScene(` |
| `sceneSetupAims` | `window.sceneSetupAims` |
| `ApplyTuning(` | `window.ApplyTuning(` |
| `FindButtonByText(` | `MainWindow.FindButtonByText(` (статический, `Regression/Drivers.cs`) |
| `SceneSetupTargets` | `MainWindow.SceneSetupTargets` (статический, `MainWindow.cs:635`) |
| `tuning` | `window.TuningForChecks` (правило 9, есть с R1) |
| `tuningPath` | `window.TuningPathForChecks` (правило 9, новое свойство) |
| `scene` | `window.SceneForChecks` (правило 9, есть, get и set) |
| `scenePath` | `window.ScenePathForChecks` (правило 9, есть) |
| `gestureDemoPose` | `window.GestureDemoPoseForChecks` (правило 9, есть, get и set) |
| `preGame.SetScene(scene = SceneStore.Load(scenePath).Current);` | две строки в том же порядке: `window.SceneForChecks = SceneStore.Load(window.ScenePathForChecks).Current;` и `window.preGame.SetScene(window.SceneForChecks);` (разрешено брифом) |

Литералы проверок (`ASSERT`-тексты, имена проверок, `Say(…)`) не менялись ни на символ — подтверждено сверкой литералов.

## Числа доказательства (пункт 5 брифа)

- (а) Вызовы `Assert(`/`AssertScreenFits(`/`Say(`: корень до задачи — 444 (Assert 382, AssertScreenFits 26, Say 36); после — корень + новый файл вместе — 444 (те же доли). Мультимножество литералов (включая литералы `AssertScreenFits`) совпало полностью, расхождений 0. Скрипт `.pm/evidence.cjs`, снимки: `.pm/calls_before_root.txt`, `.pm/calls_after_root.txt`, `.pm/calls_after_new.txt`; до-снимок корня — `.pm/before_PreGameRegression.cs`.
- (б) Перенос строк: группа 191 сырая строка, из них 187 непустых (172 кода + 15 комментариев). Перенесено: дословно 61, после разрешённых замен 126, не найдено 0 (скрипт `.pm/transfer.cjs`; особая строка `SetScene(scene = …)` сверялась с двумя строками замены). Вызовы группы: `Assert(` 34, `AssertScreenFits(` 3, `Say(` 0 — совпадает с брифом.
- (в) Строки кода (непустые без строк-комментариев, `node`-скрипт `.pm/counts.cjs`): корень 2527 → 2357; `PreGameMenuRegression.cs` — 202 (из них 173 строки группы, включая развёрнутую в две строку `SetScene`, и 29 строк обвязки класса: usings, поля, конструктор).

## Члены окна со сменой видимости

- `ApplyTuning` (`MainWindow.Settings.cs`, около строки 43): `private` → `internal`, комментарий `// internal: Regression/PreGameMenuRegression (К16-f)`.
- `TuningPathForChecks` (новое, `MainWindow.cs`, рядом с `tuningPath`, около строки 300): `internal string TuningPathForChecks => tuningPath;` — свойство только для чтения, комментарий включает «только чтение: путь задаётся при старте».
- Остальные члены, к которым обращается группа, уже открыты задачами R1–R3 и не менялись: `shell`, `preGame`, `CollectGestureTargets`, `DriveGestures`, `StartSceneSetup`, `StepSceneSetup`, `SaveScene`, `sceneSetupAims`, `SceneSetupTargets`, `FindButtonByText` (статический), `TuningForChecks`, `SceneForChecks`, `ScenePathForChecks`, `GestureDemoPoseForChecks`. Класс окна внутренний, наружу сборки ничего не открыто.

## Поля окна, которые читает и пишет группа (правило 9, поиск присваиваний)

Копий в новом классе нет: всё читается/пишется через окно в момент проверки.

| Поле окна | Доступ из группы | Окно/фичи переписывают по ходу прогона? |
|---|---|---|
| `tuning` (`MainWindow.cs:295`, private) | чтение через `window.TuningForChecks` | Да: загрузка при старте (`MainWindow.cs:1091`), `SettingsFeature.ApplyTuning` (`Features/SettingsFeature.cs:418`) — клики UI и `window.ApplyTuning` самой группы |
| `tuningPath` (private) | чтение через `window.TuningPathForChecks` | Нет: присваивается один раз при старте (`MainWindow.cs:1088`) |
| `scene` (`MainWindow.cs:591`, private) | чтение и запись через `window.SceneForChecks` | Да: старт (`Startup.cs:49,197,460,469,508,531`), `Solver.cs:159`, сеттеры `ISceneSetupHost.Scene`/`ISceneCheckHost.Scene` (`MainWindow.SceneSetup.cs:35`, `MainWindow.SceneCheck.cs:36`) |
| `scenePath` (private) | чтение через `window.ScenePathForChecks` | Нет: присваивается один раз при старте (`Startup.cs:45`) |
| `gestureDemoPose` (`MainWindow.cs:746`, private) | чтение и запись через `window.GestureDemoPoseForChecks` | Да: сеттер `ISceneSetupDriverHost.GestureDemoPose` (`Features/SceneSetupFeature.cs:84`), `Regression/Drivers.cs:199,205` (`DriveGestures`), группы корня |
| `sceneSetupAims` (`MainWindow.cs:673`, internal readonly List) | чтение `Count` через `window.sceneSetupAims` | Да (содержимое списка): `Clear`/`Add` в `Features/SceneSetupFeature.cs:140,222,434,602`, `RemoveRange` в `MainWindow.Solver.cs:89` |
| `preGame` (`MainWindow.cs:361`, internal readonly) | чтение через `window.preGame` | Нет: ссылка назначается один раз при конструировании |
| `shell` (`MainWindow.cs:792`, internal readonly) | чтение через `window.shell` | Нет: ссылка назначается один раз при конструировании |
| `SceneSetupTargets` (`MainWindow.cs:635`, internal static readonly) | чтение `MainWindow.SceneSetupTargets[0]` | Нет: статический массив только для чтения |

Свойства экрана, которые группа читает у `window.preGame` (`MenuSettingsButton`, `SettingsHoldValueText`, `SceneParamsText`, `DiagonalButtonTitles`, `SelectedDiagonalButtonTitle` и др.) — живое состояние UI-экрана, читается в момент проверки, копий не создаёт; полями окна не являются.

## Сборка и тесты

- Сборка `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`: ошибок 0, предупреждений 0.
- Тесты `DOTNET_CLI_UI_LANGUAGE=en dotnet test DanceLab.sln --no-build -p:NuitrackNet=…`: View 792 — не пройдено 0; Core 602 всего (600 пройдено, 2 пропущено); Capture 57 — не пройдено 0; Voice 10 (9 пройдено, 1 пропущено). Совпадает с ожиданием брифа (View 792/0, Core 602 = 600 + 2 пропущено).
- Концы строк изменённых файлов C# — CRLF, UTF-8 без BOM, перевод строки в конце файла; `sed -i` не использовался. Окно игры не запускалось, `data/`, спеки, `credentials.json` не тронуты, коммитов нет.

## Что не подтвердил

- Оценка строк кода из брифа точно не сошлась: ожидалось корень «около 2375», фактически 2357; ожидался новый файл «около 150», фактически 202 строк кода. Причина: группа реально несёт 172 строки кода (+15 комментариев), оценка брифа была ниже; перенос при этом корректен — границы группы подтверждены по именам проверок и строкам HEAD (112–302), корень сходится арифметически: 2527 − 172 + 2 вставленных строки = 2357. Числа вызовов (`Assert` 34, `AssertScreenFits` 3, `Say` 0) совпали с брифом.
- Остальные пункты брифа подтвердились (сборка, тесты, списки вызовов и литералов, перенос строк, CRLF).
