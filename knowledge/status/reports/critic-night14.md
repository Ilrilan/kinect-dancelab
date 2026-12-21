# Критик, партия 14: ядро автомата — подготовка к таблице ступени Play (T111f3a, этап 1)

Копия `C:\work\dancelab-wt\crit14` на ad0a05d (код задачи — f9e8a4f; «до» — bd0ba09). Чек-лист ведущего проекта — 12 пунктов; отчёт получен в 17:36 мск. Вердикт: заливать можно. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений; тесты решения одним вызовом — View 609, Capture 57, Core 532 и 2 штатных пропуска, Voice 9 и 1 штатный пропуск (не пройдено 0).

Прогоны с окном у ведущего проекта (основная папка на f9e8a4f, прогон 65): ui 189, duo 124 — отказов 0; расхождений переходов 0; тесты решения — Core 534, Capture 57, View 609, Voice 10.

Разбор замечаний ведущим проекта (21.12.2026, 17:36 мск):
- замечание (пункт 10): число тестов View в отчёте исполнителя (601) верно для прогона в копии на dabf091 — до влива T111f8i; на f9e8a4f и в основной ветке View 609. В отчёт исполнителя (`T111f3a1-flow-core-primitives.md`) добавлено пояснение с пометкой.
- известный пробел (пункт 7): нет факта на столкновение точного ключа с двоеточием и ключа-префикса; закрывается этапом 2 задачи (T111f3a2).

## Отчёт критика, партия 14 — T111f3a1, копия C:\work\dancelab-wt\crit14 на ad0a05d

## Подтверждено

1: подтверждено — `git diff --stat bd0ba09 f9e8a4f`: ровно 9 файлов, только перечисленные, .csproj нет; `git diff --numstat`: 25/0, 42/7, 17/3, 123/0, 77/0, 52/0, 141/0, 143/0, 50/0 — все числа совпали.
2: подтверждено — `src/DanceLab.Core/Flow/PlaySteps.cs:14-122`: класс PlaySteps в DanceLab.Core.Flow; 10 констант с точными строками (строки 17-44) + `StopSuffix = ".Stop"` (строка 47); `All` — 14 имён в заданном порядке (50-66); ровно 6 открытых методов (83, 89, 95, 101, 107, 118); `StepNames`/`PauseNames` с `StringComparer.Ordinal` (68, 70), обе используются (85, 91); `using System`/`System.Collections.Generic` внутри пространства имён (6-7), как в FlowMachine.cs (7).
3: подтверждено — `src/DanceLab.Core/Flow/Targets.cs:15-76`: 8 простых констант (18-39), 4 префикса с точными строками (42-51), 4 функции (54-75), `ToString(CultureInfo.InvariantCulture)` в PauseSecond/PauseViewsCount (62, 68); лишнего нет.
4: подтверждено — дифф FlowModel.cs: одна добавленная `using System.Collections.Generic;`; CommandKind — 15 членов, новые четыре в конце после PagePrev без явных значений (сдвига нет); `FlowEdge(FlowState To, string Action, IReadOnlyList<FlowState>? AlsoTo = null)`; XML-комментарии к CommandKind и FlowEdge дополнены; FlowState/FlowSource/FlowCommand/FlowKey/FlowStep диффом не затронуты.
5: подтверждено — дифф FlowMachine.cs: точный ключ первым; при промахе `FindByPrefix(command, row)`; в FindByPrefix: не-Press/null → null, `LastIndexOf(':')`, `colon < 0` → null, ключ `Substring(0, colon + 1)`; найденная строка применяется общим кодом `State = edge.To; return new FlowStep(from, command, edge.To, edge.Action)`; Jump диффом не затронут.
6: подтверждено — дифф четырёх PlayerFlow/FlowTests файлов пуст; `git show f9e8a4f:tests/DanceLab.Core.Tests/FlowTests.cs` строка 241 = `Assert.Equal(25, PlayerFlow.States.Count);`; строгий grep `(^|[^A-Za-z0-9_])(PlaySteps|Targets)\.` по tools/ и трём PlayerFlow — 0 совпадений (нестрогий grep дал только чужие идентификаторы вида `SceneSetupTargets.Length`).
7: подтверждено — факты: PlayStepsTests 8, TargetsTests 3, FlowMachineTargetsTests 5, FlowEdgeTests 3, все `[Fact]`, STA/WPF нет; содержание пяти фактов FlowMachineTargetsTests соответствует описанию (17-47, 49-76, 78-95, 97-119, 121-139). Пробел подтверждён: факта на столкновение точного ключа с двоеточием и префиксного нет — в факте 2 точный ключ `PlayPause` без двоеточия (строка 60).
8: подтверждено — скрипт `.pm/crit14/codecount.cjs`: 61, 53, 76, 35, 114, 39, 114, 38 — все восемь совпали; «до» из bd0ba09: FlowModel 56 кода / 88 строк, FlowMachine 32 кода / 53 строки (`.pm/crit14/beforecount.cjs`).
9: подтверждено — скрипт `.pm/crit14/eolcheck.cjs` по 8 файлам: CRLF-only (одиночных LF/CR нет), BOM нет, UTF-8 валиден, файл кончается CRLF.
11: подтверждено — `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...`: «Предупреждений: 0, Ошибок: 0»; `dotnet test --no-build`: Core 532 пройдено/2 пропущено/0 не пройдено (534), Capture 57/0/0, View 609/0/0, Voice 9/0/1 (10).

## Неверно или неточно

10: одно число отчёта не совпало с фактом — отчёт `knowledge/status/reports/T111f3a1-flow-core-primitives.md:11` утверждает «View.Tests 601/0/0», фактический прогон на f9e8a4f даёт View.Tests 609/0/0 (мой прогон в crit14, см. пункт 11; расхождение 8 тестов). Остальные числа отчёта подтверждены: PlaySteps 123 (76), Targets 77 (35), FlowModel 88→102 (56→61), FlowMachine 53→88 (32→53), 19 фактов (8+3+5+3), Core 532/2, Capture 57, Voice 9/1. Абзац «Поправка ведущего проекта» есть (строка 25 отчёта), все его утверждения верны: код 61/53/76/35, тесты 114/39/114/38, фактов 19, строка «строки таблицы — следующие этапы T111f3b» стоит в `PlaySteps.cs:2`.

## Пропущено

12: не проверял, данные ведущего (прогон 65 на f9e8a4f: duo 124, ui 189 — отказов 0; расхождений переходов 0; тесты решения — Core 534, Capture 57, View 609, Voice 10).

Полный прогон: `dotnet build DanceLab.sln` (0 ошибок, 0 предупреждений), `dotnet test DanceLab.sln --no-build` — 1207 пройдено, 0 не пройдено, 3 пропущено (Core 532+2, Capture 57, View 609, Voice 9+1).
