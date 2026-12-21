# Критик, партия 16: правило чтения шага и координатор на таблице ступени Play (T111f3b0)

Копия `C:\work\dancelab-wt\crit16` на 54071ed («до» части 2 — 2e7eeeb; часть 1 — коммит 15d5d7b, его родитель e92d301). Чек-лист ведущего проекта — 20 пунктов; отчёт получен в 18:44 мск. Вердикт: заливать можно. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений; тесты решения одним вызовом — Core 555 и 2 штатных пропуска, View 615, Capture 57, Voice 9 и 1 штатный пропуск (не пройдено 0). Независимая сверка критика: таблица контракта (74 строки, развёрнуто 118) и собранная таблица в коде (118 строк, 38 состояний, 37 ключей, 21 действие ступени Play, действий на «Legacy» 0) — расхождений 0, лишних 0; разность между действиями строк ступени Play и зарегистрированными — ровно четыре имени (`PauseViewsOpen`, `PauseSecondRowOpen`, `PauseMainRow`, `PauseCameraPage` — задача T111f3b3).

Прогоны с окном у ведущего проекта (основная папка на 54071ed, прогон 68): ui 189, duo 124, catalog 40 — отказов 0; строки журнала переходов 18, расхождений 0; тесты решения — Core 557, Capture 57, View 615, Voice 10.

Разбор замечаний ведущим проектом (21.12.2026, 18:44 мск):
- замечания к чек-листу ведущего (пункты 3 и 6, контекст задачи): факт полноты `PlayLensOrderTests` проверяет фиксированный набор из 16 комбинаций по всем десяти флагам, а не все комбинации четырёх флагов; в diff части 2 14 файлов, а не 15 — `FlowCoordinatorTests.cs` после переноса четырёх фактов совпал с состоянием до задачи и в diff не входит; родитель коммита части 1 — e92d301, а не d8b659c.
- замечание (пункт 5): в отчёте части 1 (`T111f3b0-1-play-lens.md`) число тестов Core 550 взято из промежуточного прогона исполнителя, а «18 фактов» в «Итоге» — сумма двух файлов (11 и 7); в отчёт внесена поправка ведущего.
- замечание (пункт 17): в поправке ведущего к отчёту части 2 сказано «15 файлов» и перечислен `FlowCoordinatorTests.cs` — ошибка счёта ведущего; исправлено в отчёте: в diff 14 файлов — отчёт и 13 файлов кода и тестов.

## Отчёт критика, партия 16 — T111f3b0, копия C:\work\dancelab-wt\crit16 на 54071ed

## Подтверждено

1: подтверждено — `git show --numstat --format= 15d5d7b`: ровно 4 файла (отчёт 34/0, PlayLens.cs 89/0, PlayLensOrderTests.cs 171/0, PlayLensTests.cs 116/0), csproj не тронуты.
2: подтверждено — `PlayLens.cs:20-30` PlayFlags ровно 10 параметров в заявленном порядке (CountdownRemaining — double, строка 24); `PlayLens.cs:39-87` один метод StepOf, 10 веток в порядке и с условиями спеки (сверено с `specs/player/trial-play-states.md:41-52`: PreviewMode→Preview, FinalShown→Final, StartGate→WaitStartPose, Countdown>0&&Resume→Prepare, Countdown>0→Countdown, !Paused→Playing, Views, Camera, Menu, иначе Paused; строка 86 — суффикс через IsPauseStep, PlaySteps.cs:70-80 покрывает ровно 4 паузы±.Stop); на WPF/окно ссылок нет.
4: подтверждено — скрипт `.pm/codecount.cjs` (без пустых и цельно-комментарийных строк): PlayLens.cs 62, PlayLensTests.cs 87, PlayLensOrderTests.cs 141.
7: подтверждено — дифф: корень PlayRoot и строка LegacyShake удалены, `BuildPlayRows` зовёт только PlayStartRows/PlayPauseRows/PlayScreensRows; PlayerFlow.cs — только комментарии. Независимый дамп собранной таблицы (PowerShell-reflection, `.pm/dump_table.ps1`): States.Count=38, Table.Count=37, ключа `FlowState.Play("")` нет, на ступени Play 118 строк и 21 действие — ни одного «Legacy»; развёртка 74 строк контракта спеки → 118, сравнение с дампом: mismatches=0, extraInCode=0 (`.pm/compare_table.cjs`).
8: подтверждено — диффы: FlowModel.cs — только FlowStep с 5-м членом `IReadOnlyList<FlowState>? AlsoTo = null`; FlowMachine.cs — только `new FlowStep(from, command, edge.To, edge.Action, edge.AlsoTo)`.
9: подтверждено — дифф FlowCoordinator.cs: не-мост сверяется с `step.To` или одним из `step.AlsoTo`, иначе `"; окно осталось: " + windowState.Name`; мост — как раньше; прочие правки — шапка и `using System.Linq`.
10: подтверждено — дифф UserInput.cs: в `Submit` `IsAttemptEvent(kind) && Source != Program` → ArgumentException до маршалера; Program — ровно один вызов; закрытый статический `IsAttemptEvent` на четырёх видах.
11: подтверждено — `PlayNoButtonShown` = `PlaySteps.All.Any(step => Table[PlaySteps.State(step)].ContainsKey(new FlowKey(CommandKind.Cancel, null)))`.
12: подтверждено — `ReadFlowState` вне Play → `FlowState.PreGame(preGame.CurrentScreen)`, на Play → `PlayLens.StepOf(new PlayFlags(...))` с десятью именованными флагами ровно как в пункте; регистрация LegacyShake удалена; три CancelRow (PauseResume, PauseCameraClose, PauseViewsClose) на месте; 14 регистраций совпадают; разность «действия 118 строк таблицы минус зарегистрированные» — ровно 4 имени: PauseViewsOpen, PauseSecondRowOpen, PauseMainRow, PauseCameraPage.
13: подтверждено — три ветки старого моста (ClosePauseViewsToCamera, ClosePauseCameraScreens, ResumeFromPause) покрыты строками Cancel из дампа: Play.PauseViews|Cancel→PauseViewsClose, Play.PauseCamera|Cancel→PauseCameraClose, Play.Paused/.Stop, Play.PauseMenu/.Stop и др.|Cancel→PauseResume.
14: подтверждено — дифф UiRegression.cs: 2 строки комментария + текст одной Assert.
15: подтверждено — `grep -c "\[Fact\]"`: FlowTests 14 (было 15), PlayTableTests 5 (оба имени теста на месте), FlowCoordinatorTests 8 и `git diff 2e7eeeb HEAD -- …FlowCoordinatorTests.cs` пуст, FlowCoordinatorOutcomeTests 4 (To/AlsoTo/«; окно осталось: Play.Final»/мост), UserInputTests 7 (было 5; два новых факта — Program доходит, четыре источника дают ArgumentException).
16: подтверждено — все 11 чисел совпали: 121, 85, 66, 53, 54, 55, 43, 124, 166, 105, 146; FlowTests.cs 364 (до задачи 377 — исключение по факту обосновано, файл и был больше лимита).
18: подтверждено — build: 0 ошибок, 0 предупреждений; test: Core 555/2 пропущено/0, View 615/0/0, Capture 57/0/0, Voice 9/1/0 — совпало с ожиданием ведущего.
19: подтверждено — `.pm/check_eol.cjs` по 17 файлам: loneLF=0, loneCR=0, BOM нет, UTF-8 (fatal-декодер), файл кончается 0x0A; bad=0.

## Неверно или неточно

3: неточно в одной детали — числа фактов верны (11 и 7, grep), но описание 7-го факта неверно: полнота в `PlayLensOrderTests.cs:16-34,159-169` — это фиксированный набор из 16 подобранных комбинаций по всем десяти флагам, а не «все комбинации четырёх флагов PreviewMode, FinalShown, StartGate, Paused» (покрыто 6 из 16 сочетаний этих четырёх: 0000, 1000, 0100, 0010, 0001, 1111; например {PreviewMode, Paused} без остальных нет).
5: неверно в числе Core — чек-лист говорит «Core 555», текст отчёта части 1 (`T111f3b0-1-play-lens.md:11,21`) говорит «Core 550/2»; остальные числа подтверждены (62, 87, 141, 11, 7 — в тексте и совпадают с фактическими). Дополнительно в «Итоге» отчёта (строка 29) устаревшее «PlayLensTests.cs (18 фактов)» — в файле 11 (18 — сумма двух файлов).
6: неверно в счёте — файлов ровно 14, не 15 («14 files changed» в `git diff --stat 2e7eeeb HEAD`; в перечислении самого пункта тоже 14 файлов); все 14 numstat-чисел совпали с заявленными.
17: неверно в числе файлов — отчёт (`T111f3b0-2-play-coordinator.md:27`) говорит «15 файлов: этот отчёт и 14 файлов кода и тестов», фактически дифф 14 файлов всего, и в перечне отчёта лишний `FlowCoordinatorTests.cs`, который git показывает неизменённым; все остальные числа раздела подтверждены (118 из 118; факты 14, 5, 8, 4, 7; строки 121, 85, 66, 53, 54, 55, 43, 756, 124, 364, 166, 105, 146).

Вне чек-листа: родитель части 1 — e92d301, а не d8b659c, как сказано в контексте задачи.

## Пропущено

Нет — все 20 пунктов проверены.

20: не проверял, данные ведущего (прогоны с окном 68 на HEAD: duo, ui, catalog — запускает ведущий сам).

Полный прогон: `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений; `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...` — Core 555 пройдено / 2 пропущено / 0 не пройдено, View 615/0/0, Capture 57/0/0, Voice 9/1/0; всего не пройдено 0.
