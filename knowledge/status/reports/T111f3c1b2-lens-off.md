# T111f3c1b, часть 2: автомат — источник истины на ступени Play

## Ход работы

[21:20] Начало: читаю спеку (specs/player/trial-play-states.md, этап T111f3c1 и «Изменения
существующего API») и код: FlowCoordinator, AttemptFlow, FlowMachine, PlayLens, фрагменты
AttemptFeature (IAttemptActions, StepTo/StepByFlags), ReadFlowState, все тесты координатора.

[21:24] Найдены два теста, зависящие от снятой пересинхронизации:
FlowCoordinatorMismatchTests.Handle_PlayStageMachineDiffersFromLens (ожидаемая строка —
команда теперь ищется по шагу автомата) и PlayerReturnTests.NoteProgram_* (NoteProgram
теперь пишет переход в автомат). Путь EndPreview проверен: строки таблицы Play.Preview
переводят автомат на PreGame.PreviewDone до действия (Send ставит State до Execute),
поэтому StepTo внутри PreviewEnded молчит — отставания нет.

[21:30] Правки кода: FlowCoordinator (правило границы, NoteProgram с Jump), AttemptFeature
(ResetForNewRecord — StepByFlags, BeginPreview — StepTo(Preview), PreviewEnded — StepByFlags),
комментарии ReadFlowState и IAttemptActions. Тесты: обновлены три файла, добавлены два новых
(FlowCoordinatorBoundaryTests, AttemptProgramStepTests). Сборка 0 ошибок / 0 предупреждений.

[21:31] Прогон 1: Core 555/557 (2 пропущены — фикстуры владельца по дизайну), Capture 57/57,
Voice 9+1 пропуск, View: 1 провал — мой новый тест LeaveToPreGame_OnPlayStage_NoStep:
SetPauseMenu(true) сам пишет шаг PauseMenu, и он остался в списке прыжков. Тест исправлен
(очистка списка перед вызовом — факт только про сам LeaveToPreGame).

[21:33] Прогоны 2 и 3 (полные, одним вызовом по решению): все проекты зелёные, 0 непройденных.
Сверка писателей шага по коду выполнена (таблицы в «Итоге»). Заметка: HEAD копии — 8d44e3a
(ведущий фиксирует чекпойнты пульсом); база для строк «до» — 958bb15.

## Итог

Сделано: пересинхронизация линзой внутри ступени Play снята. Правило границы в
FlowCoordinator.Handle: автомат или линза вне Play — machine.Jump(lens); оба на Play — записи
нет, при неравенстве NoteFlagMismatch. NoteProgram пишет переход в автомат (machine.Jump(to)).
ResetForNewRecord и PreviewEnded кончают группу записей StepByFlags, BeginPreview —
StepTo(PlaySteps.Preview) (вне ступени StepTo молчит); LeaveToPreGame — без записи.

Изменения по файлам (строки кода без комментариев и пустых, до 958bb15 → после):

- tools/player_trial/Flow/FlowCoordinator.cs — 70 → 77 (лимит 90): правило границы в Handle,
  NoteProgram с machine.Jump(to), обновлены комментарии шапки, NoteProgram, NoteFlagMismatch, Handle.
- tools/player_trial/Features/AttemptFeature.cs — 1308 → 1311 (+3, лимит +10): три вызова
  записи шага в IAttemptActions-методах, обновлены XML-комментарии интерфейса.
- tools/player_trial/MainWindow.Input.cs — 734 → 734 (только комментарий ReadFlowState:
  линза — сверка «шаг автомата = линза(поля)» на ступени и вычисление на границе; код не менялся).
- tests/DanceLab.View.Tests/FlowCoordinatorMismatchTests.cs — 143 → 139: факт
  Handle_PlayStageMachineDiffersFromLens переименован в ..._CommandByMachineStep — команда
  ищется по шагу автомата, строка «Play.Playing → Play.Paused; …; флаги разошлись: Paused»,
  автомат не выравнивается.
- tests/DanceLab.View.Tests/PlayerReturnTests.cs — 84 → 84: два факта NoteProgram обновлены —
  переход пишется автомату (machine.State == to), в том числе без журнала.
- tests/DanceLab.View.Tests/AttemptFlowTests.cs — 149 → 123: факт Jump_LensDiffers... вынесен
  в новый AttemptFlowMismatchTests.cs (поправка первого контура, ниже по тексту).
- tests/DanceLab.View.Tests/AttemptFlowMismatchTests.cs — новый, 80: факт Jump_LensDiffers... —
  действие фичи пишет поля и шаг (как в живом окне), выравнивания нет.
- tests/DanceLab.View.Tests/FlowCoordinatorBoundaryTests.cs — новый, 102 (лимит 150): 3 факта —
  вход на ступень (автомат вне, линза на Play — следует за окном), выход (автомат на Play,
  линза вне — следует), оба вне (экраны до игры — следует); строка flow без окончаний.
- tests/DanceLab.View.Tests/AttemptProgramStepTests.cs — новый, 108 (лимит 150): 7 фактов —
  ResetForNewRecord / BeginPreview / PreviewEnded на ступени пишут шаг (Playing, Preview,
  Playing), вне ступени — нет; LeaveToPreGame на ступени шага не пишет.
- tests/DanceLab.View.Tests/FlowCoordinatorTests.cs — 166 → 166 (только комментарий шапки:
  правило границы вместо «Jump перед командой»).

Итого тестов добавлено: 10 фактов (3 граничных + 7 программных переходов); факт
«NoteProgram пишет переход в автомат» — в обновлённом PlayerReturnTests
(NoteProgram_WritesProgramFlowLine_MachineFollows, NoteProgram_NullJournal_NoExceptions).

Сверка писателей шага автомата (grep по machine.Jump( / flow.Jump( / attemptFlow.Jump(
в tools/player_trial — ровно 5 мест, каждое отнесено):

| Место | Категория |
|---|---|
| AttemptFeature.cs:1037 — flow.Jump(Outcome(step)) в StepTo (все StepTo/StepByFlags фичи идут через неё) | фича |
| MainWindow.Play.cs:283 — attemptFlow.Jump(step) в IGameChecks.StagePlay | водители |
| AttemptFlow.cs:51 — machine.Jump(FlowState.Play(step)) — единый метод записи, общий для фичи и водителей | фича/водители (точка сведения) |
| FlowCoordinator.cs:51 — machine.Jump(to) в NoteProgram (вызывающий один — MainWindow.Login.cs:128, ReturnToStart) | NoteProgram (программные переходы окна) |
| FlowCoordinator.cs:91 — machine.Jump(lens) в Handle, только вне ступени | граница ступени и экраны до игры |

Таблица «путь смены ступени — кто меняет stage — что пишет автомат следом»:

| Путь смены ступени | Кто меняет stage окна | Что пишет автомат следом |
|---|---|---|
| Вход в игру («Танцевать» карточки, «Танцевать» экрана «Показ закончен») | LoginFeature через ILoginHost.Stage | правило границы: первый Handle с линзой на Play — Jump по линзе; шаг входа (WaitStartPose/Countdown) пишет фича группой AttemptStart |
| Начало показа из библиотеки («Посмотреть») | LoginFeature | BeginPreview: StepTo молчит (автомат вне ступени) → правило границы на первом Handle |
| Загрузка записи поверх попытки (карточка в игре) | ступень не меняется | ResetForNewRecord → StepByFlags (на ступени); из библиотеки StepTo молчит |
| Конец показа (поза, кнопка, конец носителя) | строка таблицы Play.Preview (PlaybackEnded / StopPoseFired / Press StopPreview) → PreGame.PreviewDone, затем окно («Показ закончен») | автомат переведён строкой таблицы до действия (Send ставит State до Execute); PreviewEnded вне ступени молчит |
| «К трекам» из попытки/итогов | строка таблицы (LeaveAttempt/LeaveFinal → PreGame.Menu) + окно (BackToLibrary → ShowPreGame) | автомат переведён строкой таблицы; LeaveToPreGame шага не пишет |
| Возврат в начало (новичок в центре) | окно (BackToLibrary + ShowLogin) | NoteProgram: machine.Jump(to) + строка flow |
| Экраны до игры | LoginFeature/окно | правило границы: Handle вне Play — Jump по линзе, как до части 2 |

Места, где после смены флагов вне вызовов фичи автомат мог бы отстать (по коду):

1. MainWindow.cs:1243 — ResumeOrHold (MediaOpened, ветка смены ракурса): paused ставится/снимается
   вне фичи. Вывод: путь ракурсов на ступени идёт строками SwitchAngle (SameStep), пауза под
   открытие ставится на паузных шагах, где автомат уже на паузном шаге; в прогонах 72/73 с
   детектором части 1 строк «флаги разошлись» — 0. На живых путях вне прогонов не проверял —
   регрессии с окном гоняет ведущий.
2. MainWindow.cs:1260 — HoldAtZero (MediaOpened, ожидание): paused под ожидание; на ступени
   ожидание ставит фича группой AttemptStart/Restart шагом WaitStartPose, HoldAtZero зовётся
   уже после этой группы. Вывод: отставания по коду нет.
3. MediaFeature.cs:298 и RecordCardFeature.cs:378, 424 — Attempt.Hold() (пауза носителя): 378 —
   PreGame (предложение показа), 424 — BackToLibrary (следом окно меняет ступень), 298 — EndPreview
   (автомат уже переведён строкой таблицы до действия). Вывод: все три — вне ступени Play в момент
   вызова, отставания нет.
4. Чужие фичи: остальная поверхность IAttemptActions — StartAttempt, RestartFromZero,
   HideFinalOverlay (шаг пишется внутри фичи), UpdatePlayButton, RecomputeStopPoseIntervals
   (данные вида). Вывод: писателей флагов хода вне перечисленных точек нет.

Сборка и тесты (копия c1b2, ключ -p:NuitrackNet=.../nuitrack.net.dll):

- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений.
- dotnet test DanceLab.sln (прогон 3, одним вызовом): Core 557 всего — не пройдено 0 (555
  пройдено, 2 пропущены — фикстуры владельца, по дизайну), Capture 57 — 0, View 677 — 0
  (было 667 в копии на 958bb15: +10 новых фактов), Voice 10 — 0 (9 + 1 пропуск по дизайну).
  GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не падал, повтор не нужен.
- Прогон 1 (до правки моего теста): View 1 провал — AttemptProgramStepTests.LeaveToPreGame_
  OnPlayStage_NoStep (дефект самого теста, см. «Ход работы»); после исправления — 0.

Отступления от проекта: нет. Регрессии с окном не запускал (их гоняет ведущий). Чего подтвердить
не удалось: отсутствие расхождений «флаги разошлись» на живых путях (п. 1 сверки) вне юнит-фактов —
ждёт прогона регрессий ведущим.
[21:36] Поправка первого контура: факт Jump_LensDiffers_NextFlowLineEndsWithMismatchOnce вынесен из AttemptFlowTests.cs в новый AttemptFlowMismatchTests.cs (со своей заглушкой-помощником: каталог, Dispose, FlowLines); шапка AttemptFlowTests.cs указывает на новый файл. Строки кода после поправки: AttemptFlowTests.cs 123 (149 на 958bb15, предел 150), AttemptFlowMismatchTests.cs 80 (новый, предел 150); остальные без изменений (Boundary 102, ProgramStep 108, CoordinatorMismatch 139, FlowCoordinator.cs 77, AttemptFeature.cs 1311). Число фактов View не изменилось: 677. Сборка решения с ключом: 0 ошибок, 0 предупреждений; тесты решения одним вызовом: не пройдено 0 (Core 557: 555+2 пропуска, Capture 57, View 677, Voice 10: 9+1 пропуск). CRLF во всех правленых и новых файлах проверен конвертером.

## Поправка ведущего (критик партии 24 и прогон 75, 21.12.2026)

- Строки в «Итоге» приведены к состоянию после поправки первого контура: `AttemptFlowTests.cs` 149 → 123 (факт вынесен в новый `AttemptFlowMismatchTests.cs`, 80 строк кода); число View в копии до задачи — 667 (не 666).
- Прогон ведущего с окном после влива (прогон 75 на 1da602a, вместе с T111f8l): duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строк flow 145 — столько же, сколько до снятия пересинхронизации (прогон 74), окончаний «флаги разошлись» и «окно осталось» — 0. Тесты в слитой ветке: Core 569, View 694, Capture 57, Voice 10.
