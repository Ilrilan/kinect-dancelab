# flow-B2-restart-start

Задача B2 изменения автомата: «рестарт и старт»: условия строк и действия по эффекту.

Статус: выполнена (сборка 0 ошибок / 0 предупреждений, тесты все зелёные; отчёт ниже).

## 1. Что сделано по разделам брифа

1 (ядро, имена условий). Создан src/DanceLab.Core/Flow/PlayGuards.cs по образцу Targets.cs:
public static class PlayGuards, константы GateWanted, CountdownRunning, CountdownNotLastTick,
у каждой summary.

2 (ядро, клетка-выбор). PlayerFlow.Play.cs: вложенный struct PlayVariant (Guard, Action, To,
Also), PlayCell держит массив вариантов; фабрики Cell (один вариант), When(guard, action, to),
Plain(action, to), Choice(kind, target, params variants); закрытые помощники RestartCell() и
StartCell(kind) с телами из брифа слово в слово. BuildRow кладёт на ключ FlowEdge(to, action,
also, guard) по порядку вариантов; клетки Cell(...) с Also собираются как раньше; добавлена
проверка при сборке: безусловный вариант должен быть последним, иначе InvalidOperationException
с именем шага и вида команды. Шапка файла и summary BuildRow обновлены (этап B, задача B2).

3 (ядро, строки таблицы). PlayerFlow.PlayStart.cs: 13 мест заменены на RestartCell() /
StartCell(CommandKind.Start / CommandKind.Retry); клетка Countdown | CountdownTick стала
Choice(When(CountdownNotLastTick, CountdownTickStep, Countdown), Plain(CountdownEnd, Playing)).
PlayerFlow.PlayPause.cs: Paused и PauseMenu, оба варианта суффикса .Stop: RestartCell(),
StartCell(Start). PlayerFlow.PlayScreens.cs: PauseCamera и PauseViews, оба варианта .Stop:
RestartCell(), StartCell(Start). Не тронуты (как вел бриф): Prepare | CountdownTick,
Preview | Start, Preview | CountdownTick, StartPoseHeld, все остальные клетки. Шапки трёх
файлов обновлены.

4 (вид, тела действий). AttemptRestart.cs переписан: закрытый enum RestartOutcome { Playing,
WaitStartPose, Countdown } в конце класса; RestartCore(RestartOutcome): тело прежнего
RestartFromZeroCore (строки 157-234) слово в слово, кроме строки 160 (duringCountdown из
исхода), строки 163 (gateHere из исхода), добавленных строк комментариев «исход задаёт строка
таблицы по условию (B2), тело его не вычисляет» и комментария строки 231 («шаг не пишет, его
написал автомат по строке (B2)»); возврат шага (235) не перенесён. Действия по эффекту:
Restart, RestartHeld, RestartCountdown, StartHeld, Start, CountdownTickStep, CountdownEnd
(тела точно по брифу, раздел 4.3). StartCore(): строки 73-97 прежнего StartAttempt слово в
слово, без StepByFlags; чтение state.Paused оставлено (охрана идемпотентной операции над
носителем). Совместимый вход StartAttempt() с телом из брифа (промежуточный StepByFlags
перенесён на три строки ниже, как разрешено ведущим). Совместимая обёртка RestartFromZeroCore
по прежним условиям (ожидание позы сильнее идущего отсчёта). CountdownRestart(): строка
StepTo(Countdown) убрана. CountdownTick() не менялся, summary дополнена строкой про тики
Prepare и Preview. RestartAttemptCountdown, RestartAttemptCountdownCore, RestartFromZero без
изменений. Шапка и summary класса обновлены («действия по эффекту и совместимые входы»).

5 (вид, пересылки фичи). AttemptFeature.cs: тонкие методы Start, StartHeld (после StartAttempt),
CountdownTickStep, CountdownEnd (после CountdownTick), Restart, RestartHeld, RestartCountdown
(после RestartFromZero); предикаты условий CountdownRunning (countdownTimer.IsEnabled) и
CountdownNotLastTick (countdownRemaining > 1) после StartGateWanted; summary строк 665, 670,
800, 969 дополнены (совместимый вход до B7; шаг не пишет).

6 (вид, регистрации). FlowGuards.cs: IsRegistered(guard), зеркало FlowActions.IsRegistered.
MainWindow.Input.cs: строка AttemptRestart убрана; добавлены Register Start, StartHeld,
Restart, RestartHeld, RestartCountdown (после AttemptStart) и CountdownTickStep, CountdownEnd
(после CountdownTick); комментарий блока дополнен; новый метод RegisterFlowGuards (три условия
по именам PlayGuards) сразу после RegisterFlowActions, до CancelRow. MainWindow.cs: вызов
RegisterFlowGuards() после RegisterFlowActions(), комментарий строки 1605 заменён.

7 (тесты ядра). PlayTableContract.cs: Expected 121 → 162 строки в каноническом виде с
условием. PlayTableTests.cs: RowLine пишет условие в квадратных скобках перед действием;
новые факты (е), (ж), (з), (и), (к). FlowMachineRowsFindTests.cs: факт (7) переписан в
StageB_RealTable_VariantAndGuardCounts, добавлен Find_PicksFirstVariantWhoseGuardPasses.

8 (тесты вида). FlowCoordinatorOutcomeTests.cs: факты (а), (б), (в) переписаны под варианты
с условиями, добавлен факт (д). AttemptRestartTests.cs: факт 10 переписан (Assert.Empty
(owner.Steps)), добавлены факты 12-17. FlowGuardsTests.cs: добавлен IsRegistered_ReflectsRegister.
MainWindowFlowWiringTests.cs: добавлен Window_Created_AllGuardsAndRestartFamilyActionsRegistered
(поле guards достаётся отражением, как coordinator в CreateWindowInGame). Новый файл
FlowCoordinatorRestartFamilyTests.cs: настоящая таблица, настоящие FlowGuards и FlowActions,
координатор и журнал; двойники gateWanted, timerRunning, remaining, условия зарегистрированы
теми же строками, что в RegisterFlowGuards окна; 9 фактов по списку 8.5.

## 2. Таблица действий по эффекту

Все действия: читают признаки хода для выбора ветки: НЕТ (исход задаёт строка), пишут шаг: НЕТ.

| Действие | Цель строки | Что читает (данные) | Что пишет |
|---|---|---|---|
| Restart | Playing | данные носителей и узла (MediaOk, Track, Regress, DuoAttemptOn), ClockSeconds | носители с нуля (RestartMedia.FromZero), Paused=false, StartGate=false, StopPoseRollback=false, ResumeCountdown=false, сброс оценки и накопителей, история попыток, MusicEnded=false, вид (Prepare, оверлеи), UpdatePlayButton, диаг-строка при Regress |
| RestartHeld | WaitStartPose | те же данные | то же ядро: Paused=true, StartGate=true, таймер Stop, остаток 0, оверлей отсчёта скрыт |
| RestartCountdown | Countdown | те же данные | то же ядро: Paused=true + полный отсчёт заново (остаток по «Отсчёту», таймер перезапущен) |
| StartHeld | WaitStartPose | данные старта: Track, Seq, AttemptPlayersText, MediaOk, ViewCount, Media2Ok, SpeedSoundFile; state.Paused только как охрана идемпотентной паузы носителя (не ставить на паузу дважды), не выбор ветки | StartCore: журнал «попытка», HideFinalOverlayCore, SetPauseMenuCore(false), ClosePauseCameraScreensCore, StopPoseRollback=false, ResumeCountdown=false, ShowPrepare(null), media/media2/speedMedia.Pause; затем ядро RestartHeld |
| Start | Countdown | те же данные старта | StartCore + полный отсчёт заново (RestartAttemptCountdownCore) |
| CountdownTickStep | Countdown | state.CountdownRemaining (данные попытки) | декремент остатка, SetCountdown, ShowCountdown; таймер не трогает |
| CountdownEnd | Playing | state.CountdownRemaining | декремент остатка, таймер Stop, journal.Reason «часы: отсчёт», SetCountdownOverlay(false), ShowCountdown(null), затем ядро Restart |

## 3. Совместимые входы (до B7) и их вызывающие

- AttemptRestart.StartAttempt(): кнопки attemptButton, finalRetryButton, события
  PreviewDanceSelected, PreviewDoneDanceSelected, FinalRetry, IAttemptActions.StartAttempt,
  строка Preview | Start.
- AttemptRestart.RestartFromZero(bool): «Сначала» вне автомата с гардом показа (S106),
  внутренний вызов по концу отсчёта из CountdownTick.
- AttemptRestart.RestartFromZeroCore(bool): RestartFromZero, TogglePlay на конце трека,
  BeginPreview, IPlaybackOwner (пересылка AttemptFeature.RestartFromZeroCore).
- AttemptRestart.CountdownTick(): тик таймера отсчёта, строки Prepare | CountdownTick и
  Preview | CountdownTick таблицы (до B1 и B4), пересылка AttemptFeature.CountdownTick и
  регистрация "CountdownTick" в окне.
- AttemptRestart.CountdownRestart(): строка WaitStartPose | StartPoseHeld (шаг больше не
  пишет: цель Countdown ставит автомат), регистрация "CountdownRestart" в окне и двойник
  поверхности в проверках.
- RestartAttemptCountdown / RestartAttemptCountdownCore: без изменений; ядро отсчёта зовут
  действия Start, RestartCountdown, CountdownRestart и вход RestartAttemptCountdown.

## 4. Числа

- Строки ступени Play: 121 → 162 (13 Restart x3 = 39; 13 Start + Retry: 14 клеток x2 = 28;
  тик Countdown x2 = 2; без изменений 93, включая не тронутые Preview | Start и
  Preview | CountdownTick). Вариантов во всей таблице: 49 (до игры) + 162 = 211.
  Ключей с несколькими вариантами: 28 (13 Restart, 13 Start, 1 Retry, 1 тик).
  Числа брифа (163 / 212 / 29, 71 новая строка контракта) считали 14 клеток Start без
  Preview; в таблице таких клеток 13 (14-я строка Start это Preview, который бриф и спека
  запрещают трогать). Расхождение на 1 объяснено, реализация по запретам «Не трогать».
- PlayerFlow.Guards: ровно 3 имени: GateWanted, CountdownRunning, CountdownNotLastTick
  (факт (и)). PlayerFlow.Actions собирается из таблицы автоматически (CollectActions в
  PlayerFlow.cs): имя AttemptRestart исчезло, появились Restart, RestartHeld, RestartCountdown,
  Start, StartHeld, CountdownTickStep, CountdownEnd; AttemptStart и CountdownTick остались
  (строки Preview и Prepare). На ступени Play 26 имён действий; состав до игры не менялся.
- У всех новых строк AlsoTo равен null (факты (е), (ж), (з)).

## 5. Тесты

До (по брифу; свой прогон до правок не делался): Core 602 (600 пройдено, 2 пропущено),
View 808, Capture 57, Voice 10.

После (dotnet build DanceLab.sln, 0 ошибок / 0 предупреждений; dotnet test DanceLab.sln
--no-build, тем же ключом -p:NuitrackNet): Core 608 (606 пройдено, 2 пропущено), View 826
(0 отказов), Capture 57, Voice 10 (9 пройдено, 1 пропущено). Не пройденных 0.

Добавлены факты, +24 всего:
- Core +6: PlayTableTests: RestartCell_ThreeVariantsByEffect, StartCell_TwoVariantsByEffect,
  CountdownTick_TwoVariantsByEffect, Guards_AreTheRestartFamilyNames,
  EveryCell_UnguardedVariantIsLast; FlowMachineRowsFindTests: Find_PicksFirstVariantWhoseGuardPasses.
- View +18: AttemptRestartTests: Restart_PlaysFromZero_NoStep, RestartHeld_WaitsStartPose_NoStep,
  RestartCountdown_RestartsFullCountdown_NoStep, Start_RunsCountdown_NoStep,
  StartHeld_WaitsStartPose_NoStep, CountdownEnd_AndTickStep_ByEffect; FlowGuardsTests:
  IsRegistered_ReflectsRegister; MainWindowFlowWiringTests:
  Window_Created_AllGuardsAndRestartFamilyActionsRegistered; FlowCoordinatorOutcomeTests:
  Handle_GateWantedTrue_RestartHeld_WaitsStartPose (д); FlowCoordinatorRestartFamilyTests
  (новый файл): 9 фактов.

Изменены факты: PlayTableTests.PlayStepRows_MatchContract (162 строки, вид с условием),
FlowMachineRowsFindTests факт (7) → StageB_RealTable_VariantAndGuardCounts,
AttemptRestartTests факт 10 (шага больше нет), FlowCoordinatorOutcomeTests факты (а), (б), (в).

## 6. Строки кода изменённых файлов (до → после)

- src/DanceLab.Core/Flow/PlayGuards.cs: 0 → 26 (новый)
- src/DanceLab.Core/Flow/PlayerFlow.Play.cs: 177 → 248
- src/DanceLab.Core/Flow/PlayerFlow.PlayStart.cs: 60 → 64
- src/DanceLab.Core/Flow/PlayerFlow.PlayPause.cs: 39 → 42
- src/DanceLab.Core/Flow/PlayerFlow.PlayScreens.cs: 47 → 50
- tools/player_trial/Attempt/AttemptRestart.cs: 257 → 367
- tools/player_trial/Features/AttemptFeature.cs: 1136 → 1167
- tools/player_trial/Flow/FlowGuards.cs: 54 → 61
- tools/player_trial/MainWindow.Input.cs: 928 → 947
- tools/player_trial/MainWindow.cs: 1913 → 1914
- tests/DanceLab.Core.Tests/PlayTableContract.cs: 150 → 193
- tests/DanceLab.Core.Tests/PlayTableTests.cs: 178 → 287
- tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs: 203 → 246
- tests/DanceLab.Core.Tests/FlowTests.cs: 487 → 487 (минимальная правка, см. раздел 7)
- tests/DanceLab.View.Tests/AttemptRestartTests.cs: 178 → 265
- tests/DanceLab.View.Tests/FlowGuardsTests.cs: 99 → 113
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs: 314 → 359
- tests/DanceLab.View.Tests/MainWindowPlayWiringTests.cs: 155 → 155 (минимальная правка, см. раздел 7)
- tests/DanceLab.View.Tests/FlowCoordinatorOutcomeTests.cs: 144 → 181
- tests/DanceLab.View.Tests/FlowCoordinatorRestartFamilyTests.cs: 0 → 266 (новый)

Итого 20 файлов кода и тестов (бюджет брифа 19: превышение из-за двух минимальных правок
вне списка, раздел 7) плюс этот отчёт. Все файлы CRLF, UTF-8 без BOM, перевод строки в конце.

## 7. Не подтвердил / правки вне списка брифа

- Числа брифа 163 / 212 / 29 / 71 не подтвердились: они считали 14 Start-клеток без Preview,
  а в таблице их 13 (Preview | Start запрещено трогать и брифом, и спекой: это B1/B4).
  Фактические числа: 162 строки ступени Play, 211 вариантов, 28 ключей с несколькими
  вариантами, 162 строки в контракте. Факт (7) утверждает фактические числа; «ключей таблицы
  170» из брифа не писал: это устаревшее значение этапа A (число строк-вариантов до задачи),
  после B2 строк-вариантов 211.
- Минимальные правки вне перечисленных файлов (ломали прогоны, аналогично правке потребителей
  таблицы «только для сборки» из задачи A1):
  - tests/DanceLab.Core.Tests/FlowTests.cs (факт 1 Send_EveryTableRow_ReturnsStepAndMoves):
    перебор каждой строки таблицы звал Send с фильтром «истина» и сравнивал результат с каждым
    вариантом; с B2 у ключей по несколько вариантов. Правка: Send получил необязательный
    параметр-фильтр, факт (1) проверяет каждый вариант своим фильтром (candidate == edge).
    Остальные вызовы Send не тронуты (значение по умолчанию).
  - tests/DanceLab.View.Tests/MainWindowPlayWiringTests.cs (факт а
    Window_Created_AllPlayStageActionsRegistered): в утверждении стояло старое число строк
    ступени Play, 121; заменено на 162 с комментарием «+ 41 вариант семейства (B2)».
- Бюджет: 60 минут и 19 файлов соблюдены не полностью: 20 файлов кода/тестов из-за двух правок
  выше; по времени задача уложилась.
- Прогоны с окном не делал (запрещено брифом); за ведущим после слияния.
- Точное полное число имён PlayerFlow.Actions (вместе со ступенью до игры) не проверял:
  список собирается автоматически, имена ступени Play перечислены в разделе 4.
