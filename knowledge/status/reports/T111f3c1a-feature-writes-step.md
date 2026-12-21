# T111f3c1a: фича попытки пишет шаг автомата (IAttemptFlow.Step и Jump, ядра методов, сверка с линзой, тесты)

## Ход работы

- 19:50 — старт: создан отчётный файл, читаю спеку (trial-play-states.md, линза, контракт,
  этап T111f3c1) и целевые файлы: AttemptFeature.cs (1871 строка), AttemptFlow.cs,
  FlowCoordinator.cs, MainWindow.Play.cs, MainWindow.Input.cs (ReadFlowState), MainWindow.cs
  (место создания AttemptFlow — строка 1675, НЕ MainWindow.Play.cs, как в проекте задачи).
- 19:54 — план подтверждён по коду: список ядер и входов совпадает с таблицей проекта;
  найдены все внутренние вызовы пишущих методов. Начинаю правки: IAttemptFlow (Step/Jump),
  AttemptFlow (машина + линза + координатор), FlowCoordinator.NoteFlagMismatch,
  AttemptFeature (три помощника + ядра/входы), окно, тесты.
- 20:03 — все правки кода и тестов сделаны; сборка решения 0 ошибок 0 предупреждений.
- 20:03 — первый прогон тестов: 4 падения в AttemptStepTests — MediaElement требует
  LoadedBehavior=Manual для Play/Pause; задано в четырёх фактах.
- 20:04 — повторный прогон: все проекты зелёные (View.Tests 659).
- 20:10 — сверка по коду: flow.Jump только внутри StepTo (строка 1033); внутренние вызовы
  входов — ровно разрешённый список; порядок StepTo в StartAttempt (Paused после paused=true,
  до пуска отсчёта) и RestartFromZero (один переход после ядра) подтверждён.
- 20:15 — подсчёт строк: AttemptFeature.cs +81 (лимит 70) — ужаты входы SetPauseMenu,
  ShowFinalOverlay, RestartFromZero → +67. AttemptStepTests.cs 163 (лимит 150) — уплотнён
  Run-помощник и факты → 148.
- 20:49 (после возобновления) — финальный прогон тестов: Voice 9/1 skip, Core 555/2 skip,
  Capture 57, View 659 — все пройдены, 0 падений. CRLF подтверждены во всех правленых файлах.
- 20:51 — поправка первого контура: (1) в StartAttempt промежуточный StepTo(Paused) заменён
  на StepByFlags() (ложное «флаги разошлись» при повторном «Старт»/R во время отсчёта —
  линза читала Countdown); факт AttemptStepTests приведён к новому поведению (пауза встаёт:
  MediaOk+Manual, между пусками отсчёт сброшен). Проверены остальные StepTo — согласованы
  с линзой (таблица ниже). (2) Два факта о «флаги разошлись» перенесены из
  FlowCoordinatorTests.cs (166→166 строк кода, лимит 200) в новый
  FlowCoordinatorMismatchTests.cs (92 строки кода, лимит 150); AttemptStepTests.cs ужат до
  149 (лимит 150).
- 20:55 — пересборка и тесты решения одним вызовом: сборка 0 ошибок 0 предупреждений;
  Voice 9/1 skip, Core 555/2 skip, Capture 57, View 659 — 0 падений. CRLF подтверждены.

## Итог

Сделано (все файлы в копии C:\work\dancelab-wt\steps1):

1. Features/AttemptFeature.cs (+67 строк кода): в IAttemptFlow добавлены Step и Jump
   (XML-комментарии по таблице контракта); три помощника — Outcome(step) (приоритеты
   previewMode → Preview, finalShown → Final, суффикс .Stop у шагов паузы), StepTo(step)
   (граница контракта: пишет только при flow.Step не пуст), StepByFlags() (линза
   PlayLens.StepOf по полям фичи и game.PauseViewsOpen/PauseCameraOpen). Методы разделены
   на ядра и входы, переход в конце каждой группы записей; внутренние вызовы переведены
   на ядра (список ниже).
2. Flow/AttemptFlow.cs (17→33 строк кода): конструктор получает UserInput, FlowMachine,
   Func<FlowState> (тот же ReadFlowState) и FlowCoordinator; Step — имя шага ступени Play
   без Play. (суффикс .Stop сохраняется), вне ступени — пустая строка; Jump — единственная
   запись FlowMachine.Jump, строку журнала не пишет, после записи сверяет с линзой и при
   расхождении зовёт coordinator.NoteFlagMismatch(шаг линзы).
3. Flow/FlowCoordinator.cs (54→65): NoteFlagMismatch — замечание до следующей строки flow;
   окончание «; флаги разошлись: <шаг>» дописывается в строку Handle или NoteProgram (что
   раньше) ровно один раз; пересинхронизация линзой, сверка исхода и текст строки без
   расхождения не менялись; шапка-комментарий обновлена.
4. MainWindow.Play.cs — только комментарий поля attemptFlow (0 строк кода);
   MainWindow.cs — строка создания AttemptFlow(userInput, machine, ReadFlowState,
   coordinator) (0 дельты). Отступление: место создания — конструктор окна MainWindow.cs:1675,
   а не MainWindow.Play.cs, как в проекте задачи; правка минимально необходимая.
5. Тесты: StubAttemptFlow (+Step с установкой, +Jumps); AttemptFlowTests — 4 факта (Emit
   прежний + Step на ступени/вне, Jump пишет автомату, линза совпала — координатор не зван,
   линза разошлась — окончание ровно один раз); факты об окончании «; флаги разошлись» (в
   строке Handle и в строке NoteProgram ровно один раз) — в новом FlowCoordinatorMismatchTests.cs
   (2 факта, перенесены из FlowCoordinatorTests по правилу размера файла); новый
   AttemptStepTests.cs (149 строк кода, 9 фактов: вне ступени переходов нет; TogglePlay
   пауза/продолжение; FireStopPose → PauseMenu.Stop; RestartFromZero →
   Playing/WaitStartPose/Countdown; StartAttempt → Paused, затем Countdown или
   WaitStartPose; ResumeFromPause без отката → один переход Playing, с откатом → Prepare;
   FinishPlayback → Final; HideFinalOverlay на паузе → Paused, с идущим треком → Playing;
   экраны → PauseViews/PauseCamera).

Сверка по коду: flow.Jump встречается ровно один раз — внутри StepTo. Внутренние вызовы,
переведённые на ядра: ResumeFromPause → SetPauseMenuCore, ClosePauseCameraScreensCore;
TogglePlay → SetPauseMenuCore (×2), ClosePauseCameraScreensCore (×2), RestartFromZeroCore;
FinishPlayback → ClosePauseCameraScreensCore, ShowFinalOverlayCore; ShowFinalOverlay →
ShowFinalOverlayDuoCore/ShowFinalOverlayCore; StartAttempt → HideFinalOverlayCore,
SetPauseMenuCore, ClosePauseCameraScreensCore, RestartFromZeroCore,
RestartAttemptCountdownCore; RestartFromZero → HideFinalOverlayCore, SetPauseMenuCore,
ClosePauseCameraScreensCore, RestartAttemptCountdownCore; CountdownRestart →
RestartAttemptCountdownCore; FinalToTracks → HideFinalOverlayCore; ResetForNewRecord →
SetPauseMenuCore; LeaveToPreGame → SetPauseMenuCore, ClosePauseCameraScreensCore;
BeginPreview → HideFinalOverlayCore, SetPauseMenuCore, RestartFromZeroCore. Дополнительных
внутренних вызовов пишущих входов из чужих групп не найдено — только разрешённые:
OpenPauseCameraScreens → TogglePlay; PlayOrResume → ResumeFromPause, TogglePlay;
ResumeFromPause → TogglePlay; CountdownTick → TogglePlay, RestartFromZero; FinalRetry →
StartAttempt; FireStopPose → TogglePlay; явные пересылки IAttemptActions.

Строки кода (без комментариев и пустых) до → после: AttemptFeature.cs 1226→1293 (+67,
лимит 70 соблюдён); AttemptFlow.cs 17→33; FlowCoordinator.cs 54→65; MainWindow.Play.cs
181→181; MainWindow.cs 1197→1197; StubAttemptFlow.cs 14→20; AttemptFlowTests.cs 30→145;
FlowCoordinatorTests.cs 166→213; AttemptStepTests.cs 0→148.

Сборка и тесты (копия, NuitrackNet из основной папки): dotnet build — 0 ошибок,
0 предупреждений; dotnet test одним вызовом по решению — Voice.Tests 9 пройдено / 1
пропущен, Core.Tests 555 / 2 пропущено, Capture.Tests 57, View.Tests 659 — 0 падений
(пропущенные — штатные факты на фикстурах владельца; неустойчивый GhostCanvasRootTests не
падал ни в одном прогоне). Концы строк CRLF сохранены во всех правленых файлах.

Поправка первого контура (T111f3c1a, повторная приёмка):

Таблица проверки промежуточных и именованных переходов «место — шаг — что читает линза
в этот момент» (все — согласованы):

| Место | Записываемый шаг | Что читает линза в этот момент | Согласовано |
|---|---|---|---|
| StartAttempt, после блока паузы (исправлено: StepByFlags) | по полям | поля записаны к этому моменту: finalShown=false, resumeCountdown=false, пауза/меню/экраны; чистый старт → Paused; повторный «Старт»/R во время отсчёта → Countdown (countdownRemaining ещё >0); в ожидании → WaitStartPose | да, по построению |
| TogglePlay, ветка musicEnded | Playing | paused=false записано, finalShown=false (условие ветки), previewMode/startGate отсечены охранами → строка 6: Playing | да |
| TogglePlay, ветка IsAtEnd | шаг ядра RestartFromZeroCore | ядро записало поля до возврата: gateHere → WaitStartPose (startGate=T, paused=T); duringCountdown → Countdown (paused=T, countdown>0); иначе → Playing (paused=F) | да |
| TogglePlay, продолжение | Outcome(Playing) | paused=false записано; finalShown может быть T (продолжение под карточкой) — Outcome → Final, линза строка 2 → Final; иначе Playing | да |
| TogglePlay, пауза | Outcome(PauseMenu) | paused=T, pauseMenuOpen=T, экраны закрыты → PauseMenu; при откате (FireStopPose) обе стороны дают PauseMenu.Stop | да |
| RestartFromZero (единственный, после ядра) | шаг ядра | те же три исхода, что в ветке IsAtEnd | да |
| ResumeFromPause, конец отката | Prepare | resumeCountdown=T, countdownRemaining=3 записаны до вызова; paused=T → строка 4: Prepare; суффикс не добавляется ни с одной стороны (не шаг паузы) | да |
| Финальные именованные: Final (FinishPlayback, ShowFinalOverlay/Duo), Countdown (CountdownRestart, RestartAttemptCountdown), PauseViews/PauseCamera (экраны), PauseMenu (SetPauseMenu open) | именованный шаг | каждая запись полей (finalShown=true; countdownRemaining=3..5; экран вида; pauseMenuOpen=true) стоит до вызова — линза даёт тот же шаг, суффикс .Stop с обеих сторон одинаков | да |

Единственный промежуточный StepTo был в StartAttempt — исправлен; остальные StepTo —
конечные переходы своих групп, согласованы. Факт AttemptStepTests.StartAttempt приведён к
новому поведению (носитель реально ставится на паузу: MediaOk+Manual; между пусками отсчёт
сброшен) — ожидания Paused→Countdown и Paused→WaitStartPose сохранены.

Строки кода после поправки: FlowCoordinatorTests.cs 213→166 (лимит 200 соблюдён);
FlowCoordinatorMismatchTests.cs — новый, 92 (лимит 150 соблюдён); AttemptStepTests.cs
154→149 (лимит 150 соблюдён); AttemptFeature.cs — без изменений по объёму (+67, StepTo
заменён на StepByFlags без роста).

Поправка после прогона ведущего (регрессия дуэта, T111f3c1a):

Что было: в FinishPlayback по брифу стояло ядро ShowFinalOverlayCore() — только одиночная
карточка; при игре вдвоём итоговая карточка вдвоём (ShowFinalDuo, две колонки) не
показывалась — 3 отказа регрессии дуэта (карточка итога с двумя именами, колонки в
оверлее, отладочная карточка: left и right пустые). Ошибка брифа, не исполнителя.

Исправлено: в AttemptFeature.cs заведено закрытое ядро ShowFinalOverlayByMode()
(DuoAttemptOn → ShowFinalOverlayDuoCore, иначе ShowFinalOverlayCore, без перехода);
оно зовётся из FinishPlayback (вместо ShowFinalOverlayCore) и из входа ShowFinalOverlay
(вместо развилки) — прежнее поведение восстановлено слово в слово. Комментарии обновлены.

Сверка по коду с e045011 (git show, только чтение) — прежние места ShowFinalOverlay и что
зовётся теперь:
- AttemptFeature.cs: FinishPlayback (стр. 1210 старого) — звал вход ShowFinalOverlay() →
  теперь ShowFinalOverlayByMode() (та же развилка);
- AttemptFeature.cs: вход ShowFinalOverlay (стр. 1306) — развилка DuoAttemptOn →
  ShowFinalOverlayDuo / тело соло → теперь ShowFinalOverlayByMode() + StepTo(Final);
  развилка переехала в ByMode без изменений;
- AttemptFeature.cs: ShowFinalOverlayDuo (стр. 1370) — внутри фичи звался только из
  развилки; теперь это ядро ShowFinalOverlayDuoCore; снаружи фичи ShowFinalOverlayDuo
  никто не звал (grep: только упоминание в комментарии AttemptFeatureTests);
- внешние вызыватели входа (через attemptFeature.ShowFinalOverlay(), развилка сохранена):
  GameShots.cs:169; UiRegression.cs:902 и 935; AttemptFeatureTests.cs:481, 563, 709;
  пересылка окна MainWindow.Play.cs:207 — поведение прежнее у всех.
Режим игры больше нигде не потерян.

Тест против повторения: новый tests/DanceLab.View.Tests/AttemptFinalModeTests.cs
(51 строка кода, лимит 150; AttemptStepTests.cs оставлен на 149 — туда факт не влезал):
FinishPlayback при duo=true записывает ShowFinalDuo 2, SetFinalDuoCard 2, SetFinalLayout
True и не записывает соло-оверлей ShowFinal; при duo=false — ShowFinal «Трек закончен»,
SetFinalCard, SetFinalLayout False и без ShowFinalDuo; в обоих случаях шаг Final.

Строки кода: AttemptFeature.cs дельта к старту задачи 67→71 (+4 — ядро ByMode;
прежний лимит 70 превышен на 1 строку ценой правки ведущего); AttemptFinalModeTests.cs
новый — 51. Замечено внешнее изменение копии: MainWindow.cs 1153 строк кода (дельта −44
относительно старой точки сравнения) — не моя правка; моя правка там по-прежнему одна
строка создания AttemptFlow.

Прогоны: dotnet build --no-incremental — Сборка успешна, 0 предупреждений, 0 ошибок;
dotnet test одним вызовом: Voice 9/1 skip, Core 555/2 skip, Capture 57, View 660
(+1 факт) — 0 падений. Промежуточный отказ нового факта: ассерт ожидал «ShowFinalDuo 2 »
с пробелом, а заглушка пишет «ShowFinalDuo 2» без длительности — ассерт исправлен на
точное равенство, повторный прогон зелёный. CRLF подтверждены.

Не подтвердил / отступления:
- Место создания AttemptFlow — MainWindow.cs:1675 (конструктор окна), не MainWindow.Play.cs:
  правка одной строки необходима для сборки (сигнатура конструктора), перечислено как
  минимальная правка другого файла окна.
- Регрессии с окном (ui/duo/catalog — доказательство отсутствия «флаги разошлись» на живых
  прогонах) не запускались: по брифу их гоняет ведущий в основной папке.
- Факт «ClosePauseViewsToCamera» на шаге с суффиксом .Stop (PauseViews.Stop → PauseCamera.Stop)
  отдельным тестом не покрыт — покрыт механизмом Outcome в фактах FireStopPose и
  ResumeFromPause-с-откатом.

## Поправка ведущего (первый контур, критик партии 21 и прогоны 72–73, 21.12.2026)

- Числа `MainWindow.cs` в отчёте даны от базы исполнителя до T111f8f (1197 → 1197, строка 1675);
  в слитой ветке после T111f8f — 1153 строк кода, строка создания AttemptFlow — 1583; дельта
  задачи по этому файлу — 0.
- Полный прогон ведущего с окном (прогон 72 на 93f4536) нашёл ошибку задания ведущего:
  регрессия duo — 3 отказа вокруг итоговой карточки вдвоём; исправление — 8318346 (раздел
  «Поправка после прогона ведущего»). Прогон 73 на 8318346: duo 124, ui 189, catalog 40 без
  отказов; строк «флаги разошлись» и «окно осталось» в журналах — 0 (96 строк flow); тесты:
  Core 557, Capture 57, View 660, Voice 10.
- Критик партии 21 (`critic-night21.md`): все пункты подтверждены; в diff задачи десять позиций
  (в чек-листе ведущего было «одиннадцать»); «AttemptFlowTests — 4 факта» — новых фактов четыре,
  всего в файле пять (один прежний, задачи T111f3b4).
- Строки кода после поправки: `AttemptFeature.cs` — 1297 (1293 и ядро ShowFinalOverlayByMode),
  `AttemptFinalModeTests.cs` — 51.
