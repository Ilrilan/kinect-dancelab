# Критик, партия 21: вложенные типы окна в своих файлах (T111f8f) и фича попытки пишет шаг автомата, часть 1 (T111f3c1a)

Копия `C:\work\dancelab-wt\crit21` на 93f4536 (T111f8f — коммит e045011, T111f3c1a — коммит 93f4536; «до» — 4f0bd47 и e045011; более поздние коммиты эти файлы не трогали, кроме поправки 8318346 — о ней ниже). Чек-лист ведущего — 20 пунктов: 1–5 T111f8f, 6–16 T111f3c1a, 17–20 общие.

Прогоны с окном у ведущего (основная папка). Прогон 72 на 93f4536: тесты зелёные (Core 557, Capture 57, View 659, Voice 10), ui 189, catalog 40, но duo — 3 отказа, все вокруг итоговой карточки вдвоём (left и right пустые); окончаний «флаги разошлись» — 0, «окно осталось» — 0. Причина — ошибка задания ведущего, не исполнителя: в FinishPlayback по заданию стояло ядро одиночной игры ShowFinalOverlayCore вместо развилки «вдвоём или по одному», которая была во входе ShowFinalOverlay. Исправление — коммит 8318346 (первый контур ведущего): закрытое ядро ShowFinalOverlayByMode (DuoAttemptOn → ShowFinalOverlayDuoCore, иначе ShowFinalOverlayCore; перехода не пишет), его зовут FinishPlayback и вход ShowFinalOverlay; тест против повторения — новый AttemptFinalModeTests (1 факт, 51 строка кода); AttemptFeature.cs 1293 → 1297. Прогон 73 на 8318346: duo 124, ui 189, catalog 40 — отказов 0; строк flow 96, «флаги разошлись» и «окно осталось» — 0; тесты: Core 557, Capture 57, View 660, Voice 10.

К пунктам чек-листа 10 и 11 (они верны для 93f4536): после поправки 8318346 вход ShowFinalOverlay зовёт ShowFinalOverlayByMode и пишет шаг Final, а FinishPlayback зовёт ShowFinalOverlayByMode и пишет шаг Final; строка «ShowFinalOverlay → ShowFinalOverlayDuoCore или ShowFinalOverlayCore» относится к ядру ShowFinalOverlayByMode.

Разбор замечаний ведущим просмотром (21.12.2026, 21:17 мск). Замечаний к коду нет — все 20 пунктов подтверждены независимыми командами. Неточности только в числах и формулировках чек-листов ведущего: в diff T111f3c1a десять позиций, а не одиннадцать; уникальных файлов семнадцать, а не девятнадцать (MainWindow.cs входит в обе задачи). Числа в отчётах исполнителей: в отчёте T111f8f (раздел «Итог») полные строки новых файлов названы 43/42/37 против фактических 42/41/36 — поправлено ведущим записью в отчёте; в отчёте T111f3c1a числа MainWindow.cs даны от базы исполнителя до T111f8f (в слитой ветке 1153 строк кода, строка создания AttemptFlow 1583) — поправлено записью ведущего. Дефект итога вдвоём критиком не мог быть найден: чек-лист пункта 10 повторял задание ведущего (FinishPlayback → ShowFinalOverlayCore); его поймал прогон с окном. Вывод ведущего для следующих заданий: прежде чем заменять вызов метода-входа его ядром, проверять, нет ли во входе развилок по режиму.

## Отчёт критика, партия 21 — T111f8f и T111f3c1a, копия C:\work\dancelab-wt\crit21 на 93f4536

## Подтверждено

1 — `git diff --numstat 4f0bd47 e045011` — ровно 7 файлов, все числа совпали: 98/0, 3/3, 1/1, 0/92, 41/0, 36/0, 42/0; файлов проектов нет.
2 — скрипт `.pm/bodies2.cjs` (нормализация отступов): тела слово в слово с комментариями — 0 отличий (UserBody 16/16, PlayerRun 17/17, StopwatchLike 20/20 строк); без комментариев и объявления — 11/10/20; объявления: `private class UserBody` → `internal class UserBody` (.pm/mw_before.cs:899), `private sealed class PlayerRun : UserBody` → `internal sealed` (:556), `private sealed class StopwatchLike` → `internal sealed` (:1039); модификаторы членов не менялись (входят в сверенные строки).
3 — grep `class (UserBody|PlayerRun|StopwatchLike)` в MainWindow.cs (e045011) — 0; diff using-строк 4f0bd47..e045011 — пуст.
4 — grep `MainWindow.UserBody` / `MainWindow.PlayerRun` / `MainWindow.StopwatchLike` по tools/, src/, tests/ — 0/0/0; замены — ровно 4 строки XML-комментариев: AttemptFeatureTests.cs 3 (230, 247, 258), HistoryFeatureTests.cs 1 (145), код тестов не менялся.
5 — `.pm/count.cjs`: MainWindow.cs (e045011) 1153, до 1197; UserBody.cs 16; PlayerRun.cs 17; StopwatchLike.cs 24.
6 — числа состава совпали все десять (133/0, 148/4, 183/0, 116/0, 17/4, 186/60, 35/6, 31/6, 3/2, 1/1); FlowCoordinatorTests.cs — diff пуст (0 строк, и против 4f0bd47 тоже).
7 — AttemptFeature.cs:323–335 — ровно Emit, `string Step { get; }`, `void Jump(string step)` с XML-комментариями; таблица контракта specs/player/trial-play-states.md:224–228 совпадает дословно по смыслу.
8 — Outcome:1020–1025 (previewMode→Preview, finalShown→Final, `stopPoseRollback && PlaySteps.IsPauseStep(step)` → WithStop), StepTo:1030–1034 (guard `flow.Step.Length == 0`), StepByFlags:1038–1046 — 10 именованных полей, состав и порядок равны ReadFlowState (MainWindow.Input.cs:572–582); `flow.Jump` — ровно 1 вхождение (стр. 1033, внутри StepTo).
9 — все 7 ядер сверены с e045011 скриптом: SetPauseMenuCore 8/8, ClosePauseCameraScreensCore 3/3, RestartAttemptCountdownCore 9/9, ShowFinalOverlayDuoCore 31/31, HideFinalOverlayCore 5/5 — 0 отличий; ShowFinalOverlayCore = прежнее тело минус 5 строк duo-диспетчеризации (46/46 matched); RestartFromZeroCore = прежнее минус 4 строки охраны previewMode (в вход :1559), 4 вызова переведены на ядра, добавлена строка `return gateHere ? WaitStartPose : (duringCountdown ? Countdown : Playing)` — как в чек-листе.
10 — все 22 места переходов совпали: 947, 968, 988, 997, 1074–1075, 1146, 1183, 1192, 1213, 1237, 1295, 1306, 1344, 1360, 1365, 1407, 1468, 1538, 1560, 1908; других мест StepTo/StepByFlags нет.
11 — вход-в-вход ровно из перечня: 938, 1058+1062, 1113, 1387+1391, 1518, 1793; ShowFinalOverlay зовёт ядра (1406); IAttemptActions (1916–1953) зовут только ядра, переходов не пишут; пересылки `IAttemptActions.* =>` существовали уже в e045011 (af_before.cs:1849–1867).
12 — AttemptFlow.cs:27–33 (4 параметра, 4 ArgumentNullException), Step:44, Jump:49–57 (`machine.Jump(FlowState.Play(step))` + `!lens.Equals(FlowState.Play(step))` → `NoteFlagMismatch(lens.Step)`); Emit не менялся.
13 — FlowCoordinator.cs:28 поле, :57–60 NoteFlagMismatch, :64–69 FlagMismatchSuffix («; флаги разошлись: », снимает замечание), дописывание в Handle:102 и NoteProgram:49; `machine.Jump(readState())`:74 и сверка исхода — вне диффа, не менялись.
14 — MainWindow.cs:1583 — единственная строка `attemptFlow = new AttemptFlow(userInput, machine, ReadFlowState, coordinator)`; machine:1566, coordinator:1568 — выше; MainWindow.Play.cs — дифф только `///`-комментарии (3/2), код 181→181.
15 — AttemptStepTests 9 [Fact]; AttemptFlowTests 5 (1 прежний `Emit_SubmitsSameKindAndTarget…` со старой строки 19, 4 новых); FlowCoordinatorMismatchTests 2; StubAttemptFlow: Step с установкой = string.Empty (:21) и Jumps (:24).
16 — AttemptFeature 1293 (до 1226), AttemptFlow 33 (до 17), FlowCoordinator 65 (до 54), MainWindow.cs 1153, MainWindow.Play.cs 181, AttemptStepTests 149, AttemptFlowTests 145, FlowCoordinatorMismatchTests 92, FlowCoordinatorTests 166, StubAttemptFlow 20; новые 149 и 92 ≤ 150.
17 — сборка: exit 0, «Ошибок: 0», «Предупреждений: 0»; тесты: Core 557 (555+2 skip), View 659, Capture 57, Voice 10 (9+1 skip), не пройдено 0 — ожидание ведущего совпало.
18 — 17 уникальных файлов: все CRLF (loneLF=0, loneCR=0), UTF-8 без BOM, конец файла CRLF.
20 — числа отчётов против фактических: 1226→1293 (+67), 17→33, 54→65, 30→145, 0→148→149, 166→213→166, 14→20, 16/17/24, 1197→1153, «UserBody 12, PlayerRun 11, StopwatchLike 21» — всё сошлось; «AttemptFlowTests — 4 факта» при пяти [Fact] (один прежний T111f3b4) — так и есть.

## Неверно или неточно

- П.6: «ровно 11 файлов» — фактически 10 (`git diff --name-status e045011 93f4536`); состав и числа при этом совпали полностью.
- П.18: «девятнадцать файлов» — фактически 17 уникальных (7 из п.1 + 10 из п.6, MainWindow.cs один раз; все проверены, все OK).
- П.20 (мелкое): отчёт T111f8f, раздел «Итог» (knowledge/status/reports/T111f8f-window-nested-types.md:56,58,60) — новые файлы названы 43/42/37 строк при фактических 42/41/36 (wc -l); в «Ходе работы» того же отчёта числа верные (42/41/36). Отчёт T111f3c1a даёт MainWindow.cs «1197→1197» и «строка 1675» — числа базы исполнителя до T111f8f; в слитой ветке MainWindow.cs 1153 и строка создания 1583, дельта 0 верна.

## Пропущено

- Нет.

19: не проверял, данные ведущего (прогон 72 на 93f4536 в основной папке — за ведущим, как указано в чек-листе).

Полный прогон: `dotnet build C:/work/dancelab-wt/crit21/DanceLab.sln -v q -nologo -p:NuitrackNet=…` — 0 ошибок, 0 предупреждений; `dotnet test … --no-build -p:NuitrackNet=…` — Core 557 (555+2), View 659, Capture 57, Voice 10 (9+1), 0 не пройдено.
