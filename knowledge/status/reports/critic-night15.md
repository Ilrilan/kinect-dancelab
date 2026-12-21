# Критик, партия 15: строки ступени Play в таблице переходов ядра (T111f3a, этап 2)

Копия `C:\work\dancelab-wt\crit15` на e92d301 («до» — d8b659c). Чек-лист ведущего проекта — 13 пунктов; отчёт получен в 18:12 мск. Вердикт: заливать можно. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений; тесты решения одним вызовом — View 609, Capture 57, Core 537 и 2 штатных пропуска, Voice 9 и 1 штатный пропуск (не пройдено 0). Независимая сверка критика: таблица контракта (74 строки, развёрнуто 118) и таблица в коде (118 строк) — недостающих 0, лишних 0; буквальный список теста против контракта — 118 из 118.

Прогоны с окном у ведущего проекта (основная папка на e92d301, прогон 66): ui 189, duo 124 — отказов 0; строки журнала переходов 16, расхождений 0; тесты решения — Core 539, Capture 57, View 609, Voice 10.

Разбор замечаний ведущим проекта (21.12.2026, 18:12 мск):
- замечания к чек-листу ведущего (пункты 1 и 12): в коммите 12 файлов, а не 13, и файлов кода и тестов одиннадцать, а не двенадцать — ошибка счёта в чек-листе; состав и все числа изменений совпали.
- замечание (пункт 10): число «было 234» строки кода у `PlayTableTests.cs` относится к промежуточному состоянию до разноса массива (между коммитами, в git не попало); подтверждено измерением ведущего в первом контуре, текущие 106 подтверждены критиком.

## Отчёт критика, партия 15 — T111f3a2, копия C:\work\dancelab-wt\crit15 на e92d301

**Отчёт критика, партия 15 — T111f3a2, коммит e92d301 против d8b659c (копия C:\work\dancelab-wt\crit15)**

## Подтверждено

- **2** — `src/DanceLab.Core/Flow/PlayerFlow.Play.cs:18` (`SameStep = "=same"`), `:40-65` (`PlayCell`, 5 свойств только для чтения, конструктор 5 параметров), `:68` (`Cell`), `:74-81` (`AddRow`, одна пара), `:84-93` (`AddPauseRow`, две пары с `StopSuffix`), `:98-133` (`BuildRow`: ключ `(Kind, Target у Press, иначе null)` — `:128`; null-исход → `InvalidOperationException` — `:103-105`; `AlsoTo` без повторов и без `To`, пусто → null — `:106-125`), `:139-176` (`Resolve`: пусто → null, `A|B`, `=same`, `Name*`, `PreGame.<Экран>`, шаг → `FlowState.Play`, иначе исключение), `:21-35` (`PlayRows = BuildPlayRows()`: корень `FlowState.Play("")` со строкой `(Cancel, PlayRoot, "LegacyShake")` через прежний `Row`, затем PlayStartRows → PlayPauseRows → PlayScreensRows).
- **3** — `PlayerFlow.PlayStart.cs`: WaitStartPose 4, Countdown 5, Prepare 5, Playing 7, Final 6, Preview 5 (=32); `PlayerFlow.PlayPause.cs`: Paused 9, PauseMenu 9 (=18); `PlayerFlow.PlayScreens.cs`: PauseCamera 15 с `PageNext`/`PagePrev` (`:31-32`), PauseViews 10 (=25). Итого 75 описаний на 14 шагов — подтвердил и чтением, и машинным разбором (скрипт `.pm/tablecheck.cjs`: "code cells (descriptions): 75").
- **4** — независимая сверка скриптом: разбор спеки `specs/player/trial-play-states.md:95-168` (74 строки, разбор всех нотаций: `*`, «тот же суффикс», «как для», `X / .Stop: Y`, «также тот же шаг») → 118 строк; развёртка кода из трёх файлов → 118 строк; "code vs spec: missing in code: 0, extra in code: 0". Цели Press: простые — константы `Targets` (значения по `grep Targets.cs`: `PlayPause`…`StopPreview`), составные — префиксы (`PauseCamera:`, `PauseSecond:`, `PauseViewsCount:`, `Camera:`) — легли точно на строки спеки.
- **5** — корень: `PlayerFlow.Play.cs:30-31` — единственная строка `Cancel` → `LegacyShake` в тот же `PlayRoot`; числа 39 состояний / 38 ключей и наличие всех 14 шагов — утверждены тестом `Counts_39States_38TableKeys_14StepsPresent` в моём прогоне (зелёный); `AlsoTo == null` → один исход и `To ∉ AlsoTo` — по построению (`PlayerFlow.Play.cs:121-124`) и тестам (в)/(г) — зелёные.
- **6** — `git diff d8b659c HEAD -- src/DanceLab.Core/Flow/PlayerFlow.cs`: изменены только `//`-шапка и `///`-комментарии класса, `Row` и `States`; скрипт: текст без комментариев/пустых строк идентичен до и после (85 строк кода там и там). `PlaySteps.cs` — ровно одна строка шапки (`:2`).
- **7** — `PlayTableTests.cs`: ровно 4 факта (`:25`, `:51`, `:66`, `:88`), STA/WPF нет; `PlayTableContract.cs:13` `internal static class`, `TargetViews` 4 пары (`:18-21`), `Expected` 118 строк; канонический вид `RowLine` (`PlayTableTests.cs:105-120`) = «шаг | вид[:цель] | действие -> исход (+ исход, исход)». Независимая сверка `Expected` со спекой: "expected vs spec: missing 0, extra 0" (118/118); строки `Prepare | CountdownTick | CountdownTick -> Prepare (+ Playing, Paused)` (`PlayTableContract.cs:39`) и `Playing | StopPoseFired | StopPosePause -> PauseMenu.Stop (+ Playing)` (`:46`) на месте. `FlowTests.cs` — изменён только тест `(8) Counts_And_ColumnsMatchSpec`: 25→39, 24→38 и его комментарий (3/3 по numstat); `FlowMachineTargetsTests.cs` — 41 добавленная строка = один факт `Send_ExactColonKeyAndPrefixKey_ExactFirst` (`:146-180`, `c03` → точный, `c07` → префикс), всего 6 фактов.
- **8** — `MainWindow.Input.cs`: numstat 6/0; дифф — пустая строка, комментарий из двух строк и три `CancelRow` тем же помощником, что у соседей: `PauseResume → ResumeFromPause()`, `PauseCameraClose → ClosePauseCameraScreens()`, `PauseViewsClose → game.ClosePauseViewsToCamera()`. Проводка: `MainWindowFlowWiringTests` лежит в `tests/DanceLab.View.Tests` — проект в моём прогоне 609/0, зелёный.
- **9** — мой счётчик (без пустых и цельнокомментарных строк; блочных `/* */` в файлах нет): Play 124, PlayStart 48, PlayPause 30, PlayScreens 37, PlayerFlow.cs 85 до и 85 после, PlayTableTests 106, PlayTableContract 135, FlowMachineTargetsTests 114→146 — все совпали; новые файлы ≤ 150.
- **10** — отчёт: 75 (32+18+25) ✓ (мой разбор), 118 ✓, PlayTableContract 135 ✓, PlayTableTests 106 ✓, Core 537/2 пропуска ✓, Capture 57 ✓, View 609 ✓ (мой прогон). «Поправка ведущего»: 118 из 118 ✓, числа строк 124, 48, 30, 37, 85, 106, 135, 146 ✓ — все совпали с моими измерениями.
- **11** — мой прогон: `dotnet build ...DanceLab.sln -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений (`.pm/build.log`); `dotnet test --no-build`: Core.Tests 0 не пройдено / 537 / 2 пропущено, Capture.Tests 0/57/0, View.Tests 0/609/0, Voice.Tests 0/9/1 пропущено. `build-server shutdown` не выполнял.
- **12** — 11 файлов кода из п.1 (без отчёта): скриптом `BOM=false, utf8=true, allCRLF=true, endsCRLF=true` по каждому — все CRLF, UTF-8 без BOM, заканчиваются переводом строки.
- **13** — не проверял, данные ведущего.

## Неверно или неточно

- **1** — число «ровно 13 файлов» неверно: `git diff --stat d8b659c HEAD` = **12** files ("12 files changed, 692 insertions(+), 26 deletions(-)"); перечисленный в самом пункте состав совпадает с фактическим точно (те же 12 путей, ни одного файла проектов), и все 12 чисел numstat совпали (28/0; 1/1; 165/10; 39/0; 47/0; 57/0; 15/12; 41/0; 3/3; 147/0; 143/0; 6/0). Ошибка в счёте чек-листа, не в коммите.
- **10** (одно число) — «было 234» для PlayTableTests.cs не подтвердил: состояние до разноса массива в `PlayTableContract.cs` существовало между двумя коммитами и в гит не попадало (d8b659c → e92d301 одним коммитом), проверить отсчёт нечем; текущие 106 подтверждены.
- **12** (число в формулировке) — «двенадцати файлов кода и тестов»: кодовых файлов в п.1 одиннадцать (12 минус отчёт); проверены все 11.

## Пропущено

- Нет: все 13 пунктов разобраны.

Полный прогон: `dotnet build C:/work/dancelab-wt/crit15/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок / 0 предупреждений; `dotnet test ... --no-build -p:NuitrackNet=...` — Core 537 pass / 0 fail / 2 skip, Capture 57 / 0 / 0, View 609 / 0 / 0, Voice 9 / 0 / 1.
