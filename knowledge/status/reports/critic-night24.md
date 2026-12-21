# Критик, партия 24: автомат стал источником истины на ступени Play (T111f3c1b, часть 2; завершает T111f3c1)

Копия `C:\work\dancelab-wt\crit24` на 4ff0fdd (задача — коммит 1da602a, «до» 1463ef1; после задачи менялись только спека и база знаний). Чек-лист ведущего — 12 пунктов.

Прогоны с окном у ведущего (основная папка; прогон 75 на 1da602a — задача вместе с T111f8l): duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строк flow 145 — столько же, сколько в прогоне 74 до снятия пересинхронизации, окончаний «флаги разошлись» и «окно осталось» — 0; тесты: Core 569, Capture 57, View 694, Voice 10; сборка 0 ошибок, 0 предупреждений. Снятие пересинхронизации журнал не изменило.

Разбор замечаний ведущим просмотром (21.12.2026, 22:08 мск). Замечаний к коду нет — все 12 пунктов подтверждены. Неточности: в формулировке чек-листа ведущего «изменённые файлы тестов — не больше 150 строк кода» не оговорено, что `FlowCoordinatorTests.cs` (166) по размеру не менялся; в отчёте исполнителя арифметика «было 666, стало 677» (до задачи 667) и в теле отчёта осталась промежуточная строка «AttemptFlowTests.cs 149 → 157», снятая поправкой первого контура (123), — отчёт поправлен ведущим. Поправка первого контура (до критика): факт о расхождении линзы вынесен из `AttemptFlowTests.cs` (157 → 123 строки кода) в новый `AttemptFlowMismatchTests.cs` (80). Остаток по задаче: линза `ReadFlowState` остаётся сверкой на ступени `Play` и вычислением шага на границе до T111f5d; `ResumeOrHold` и `HoldAtZero` пишут флаг паузы вне фичи — на живых прогонах расхождений не дают, закрываются этапом T111f3c2.

## Отчёт критика, партия 24 — T111f3c1b часть 2, копия C:\work\dancelab-wt\crit24 на 4ff0fdd

## Подтверждено

1: подтверждено — `git diff --numstat 1463ef1 1da602a` ровно 11 файлов, все числа совпали: отчёт 121/0; AttemptFlowMismatchTests 102/0 (новый); AttemptFlowTests 2/35; AttemptProgramStepTests 134/0 (новый); FlowCoordinatorBoundaryTests 133/0 (новый); FlowCoordinatorMismatchTests 6/10; FlowCoordinatorTests 3/2; PlayerReturnTests 10/9; AttemptFeature.cs 11/4; FlowCoordinator.cs 25/17; MainWindow.Input.cs 4/3.

2: подтверждено — FlowCoordinator.cs:81 `var lens = readState();`; :82-88 оба на Play: при `machine.State != lens` только `NoteFlagMismatch(lens.Step)` (:86), записи в автомат нет; :89-92 иначе `machine.Jump(lens)`; дальше Send (:94), Execute (:100), сверка исхода (:113-117), строка flow (:120). В версии 1463ef1 безусловный `machine.Jump(lens)` стоял на строке 84 (`git show 1463ef1:...` → .pm/FlowCoordinator.before.cs) — в новой версии его нет.

3: подтверждено — NoteProgram (FlowCoordinator.cs:49-53): первая строка `machine.Jump(to)` (:51), затем прежняя строка журнала с `FlagMismatchSuffix()` (:52). Единственный вызывающий — MainWindow.Login.cs:128 (`grep -rn NoteProgram tools/player_trial`), в ReturnToStart после `ShowLogin()` (:127), `to = ReadFlowState()` — состояние экрана входа.

4: подтверждено — `grep -rn "machine\.Jump(\|flow\.Jump(\|attemptFlow\.Jump(" tools/player_trial` — ровно 5: MainWindow.Play.cs:283 (IGameChecks.StagePlay), FlowCoordinator.cs:51, FlowCoordinator.cs:91, AttemptFlow.cs:51, AttemptFeature.cs:1037; расширенный grep по `\.Jump(` других имён не нашёл.

5: подтверждено — diff AttemptFeature.cs: 4 хунка только в блоке IAttemptActions (комментарии :259-277 + тела :1947-1990); ResetForNewRecord кончается `StepByFlags()` (:1955, перед `}` :1956); BeginPreview — `StepTo(PlaySteps.Preview)` после `game.SetPreview(true)` (:1985-1986); PreviewEnded — `StepByFlags()` после `SetPreview(false)` (:1990-1991); LeaveToPreGame без записи (:1958-1969); XML-комментарии четырёх членов обновлены; 11 добавлено/4 удалено — все в этом блоке.

6: подтверждено — StepTo (AttemptFeature.cs:1034-1038): `if (flow.Step.Length == 0) { return; }` — из библиотеки молчит; на ступени `flow.Jump(Outcome(step))`, при `previewMode = true` Outcome даёт Preview (:1026). Тесты BeginPreview_FromLibrary_NoStep / _WritesPreviewStep подтверждают.

7: подтверждено — diff MainWindow.Input.cs: 4 добавлено / 3 удалено, все строки — XML-комментарий ReadFlowState (:559-568), код метода не тронут.

8: подтверждено — граничные 3 факта ([Fact] grep): вход/выход/оба вне, строки flow без окончаний (BoundaryTests :87, :108, :129); AttemptProgramStepTests 7 фактов: на ступени Playing/Preview/Playing (:48, :74, :101), вне ступени Empty (:61, :87, :114), LeaveToPreGame на ступени без записи (:130); AttemptFlowMismatchTests 1 факт — окончание «; флаги разошлись: Paused» ровно один раз (:97-98); AttemptFlowTests 4 факта (в 1463ef1 было 5, вынесен Jump_LensDiffers_NextFlowLineEndsWithMismatchOnce — подтверждено grep по старой версии); FlowCoordinatorMismatchTests 4 факта, `Handle_PlayStageMachineDiffersFromLens_CommandByMachineStep` — строка «Play.Playing → Play.Paused; Cancel; Gesture; флаги разошлись: Paused» и `machine.State` = исход строки таблицы (:141-142); PlayerReturnTests 3 факта, два обновлены: machine.State == to (:79) и без журнала (:111); FlowCoordinatorTests 8 фактов, diff — только комментарий шапки (3/2).

9: подтверждено — счёт скриптом (.pm/count_code_lines.cjs, блок-комментарии вырезаются, пустые и цельно-комментарийные строки прочь, код с хвостовым комментарием считается): FlowCoordinator.cs 77 (до 70); AttemptFeature.cs 1311 (1308); MainWindow.Input.cs 734 (734); AttemptFlowTests 123 (149); AttemptFlowMismatchTests 80; AttemptProgramStepTests 108; FlowCoordinatorBoundaryTests 102; FlowCoordinatorMismatchTests 139 (143); PlayerReturnTests 84 (84); FlowCoordinatorTests 166 (166) — все 17 чисел совпали. Новые/уменьшенные тесты ≤150; FlowCoordinator.cs 77 ≤ 90.

10: подтверждено — `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...`: 0 ошибок, 0 предупреждений; `dotnet test --no-build`: Core 569 (567 пройдено + 2 пропуска), View 694/0, Capture 57/0, Voice 10 (9+1 пропуск), не пройдено 0 — совпадает с ожиданием ведущего по всем четырём проектам. Код файлов в HEAD 4ff0fdd идентичен 1da602a (после задачи менялись только spec+knowledge).

11: подтверждено — скрипт (.pm/check_eol.cjs) по всем 11 файлам: BOM false, bareLF 0 (только CRLF), файл кончается переводом строки.

12: подтверждено с двумя заметками (см. ниже) — числа отчёта против фактических: строки кода совпали все (итоговые после поправки [21:36]: AttemptFlowTests 123, MismatchTests 80); факты 3+7 новых, +10 — верно; состав файлов совпал. Таблица писателей (5 мест) — ссылки точны. «Путь смены ступени»: LoginFeature.cs:236 `stage = on ? PreGame : Play` через ILoginHost.Stage (:70, :181); StartPreview — BeginPreview до ShowPreGame(false) (MediaFeature.cs:266-267); загрузка записи без смены ступени — RecordCardFeature.cs:464; Play.Preview → PreviewDone тремя видами (PlayerFlow.PlayStart.cs:52-54), Send ставит State до Execute (FlowMachine.cs:54-56); LeaveAttempt/LeaveFinal → PreGame.Menu (PlayPause.cs:26/36, PlayStart.cs:47) + BackToLibrary → ShowPreGame(true) (RecordCardFeature.cs:432); возврат в начало — NoteProgram; экраны до игры — правило границы. «Места отставания»: MainWindow.cs:1243 (ResumeOrHold) и :1260 (HoldAtZero) — точные номера; MediaFeature.cs:298, RecordCardFeature.cs:378, 424 — точные, контексты совпали (предложение показа, BackToLibrary, EndPreview); вывод 4 верен: входы StartAttempt (3 записи шага, :1367/:1383/:1388), RestartFromZero (:1591), HideFinalOverlay (:1569), ClosePauseCameraScreens (:972) пишут шаг внутри фичи, остальные члены — данные вида. View 677 — число копии: подтверждено; в слитой ветке 694 (мой прогон), разница 17 = факты c88b959 (+8) и 1463ef1 (+9), которых нет в базе копии 958bb15 ([Fact] в View.Tests: 641 на 958bb15 → 651 на 8d44e3a → 668 на HEAD; оба коммита — предки HEAD).

## Неверно или неточно

- П.9, формулировка: «изменённые файлы тестов — не больше 150 строк кода» — FlowCoordinatorTests.cs 166 > 150; но файл не вырос (166 → 166) и правило владельца — 150–200 с исключениями (specs/player/trial-architecture.md:236); ожидаемое число 166 в самом чек-листе, расхождение — в формулировке, не в коде.
- П.12, арифметика отчёта: «было 666 в копии на 958bb15: +10 новых фактов» против «View 677» (knowledge/status/reports/T111f3c1b2-lens-off.md:113) — 666+10=676, расхождение 1 не объясняется из кода (задача теорий не добавляла); главный вывод (677 — копия, 694 — слитая ветка) подтверждён. Также в теле отчёта осталось промежуточное «AttemptFlowTests.cs — 149 → 157» (:52), снятое поправкой [21:36] (123 — совпадает с фактом).

## Пропущено

Нет — все 12 пунктов проверены.

Полный прогон: `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll` — 0 ошибок / 0 предупреждений; `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...` — Core 569 (567+2 skip), View 694, Capture 57, Voice 10 (9+1 skip), не пройдено 0.
