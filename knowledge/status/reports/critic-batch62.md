# Критик, партия 62: второй контур переноса изменения автомата состояний в оригинальные спеки

Смысл проверки: изменение автомата состояний (specs/player/trial-architecture-change.md, этапы A, B и C) слито в три оригинальные спеки 24.12.2026: trial-architecture.md (редакция 3), trial-play-states.md (редакция 5), trial-debug-journal.md (редакция 2). Критик сверил 18 утверждений ведущего «спека говорит, код делает» по текстам спек и коду HEAD b754880.

Как проверял: только чтение спек и кода, поиск по именам; сборку и тесты не запускал (код не менялся с критиков партий 44-53). Расход критика: 0,86 млн токенов, 28 вызовов, 3,4 минуты.

Разбор различий ведущего (24.12.2026): расхождений «спека говорит одно, код делает другое» нет. Единственное уточнение (пункт 17): в разделе «Проверки» спеки архитектуры семейства тестов координатора были названы обобщённо; после критика они перечислены поимённо в таблице «часть → её тесты» (поимённый список был и остаётся в trial-play-states.md). Расход выше партий 54-60 объясняется объёмом читаемых спек (три файла); для сверок текстов впредь давать критику номера строк нужных разделов, а не файлы целиком.

## Отчёт критика, партия 62

### Подтверждено

1. FlowModel.cs:100 (FlowEdge(string? Guard, FlowState To, string Action)), :106 (FlowStep(From, Command, To, Action, Guard)), :92 (FlowKey(CommandKind Kind, string? TargetId)).
2. FlowModel.cs:57-72: ровно 16 членов CommandKind в порядке спеки (Confirm… PauseScreensClosed); :78-82: FlowSource из пяти (Gesture, Voice, Pointer, Keyboard, Program).
3. FlowMachine.cs: открытая поверхность ровно конструктор (:28), State (:37), Rows (:46), Find (:72), Jump (:112); RowsByPrefix (:92) и поля private. Grep "Send(" по src/ и tools/: только SendKey и SendWarmupAsync, метода Send нет.
4. PlayerFlow.cs:85 (Table), :91 (Actions), :96 (Guards), :101 (States); типы совпадают с trial-architecture.md:137-140 знак в знак.
5. PlaySteps.cs:17-44: десять констант с именами из таблицы шагов (trial-play-states.md:18-27); :47: StopSuffix = ".Stop" (спека, строка 29); All из 14 имён (:50-66).
6. PlayGuards.cs:18, 21, 24, 27, 31, 34, 37, 41, 45, 48, 51, 54: ровно двенадцать имён, каждая с тем же смыслом и теми же ссылками на сценарии, что в таблице условий trial-play-states.md:110-121.
7. grep Legacy по PlayerFlow.Play*.cs: единственное вхождение PlayerFlow.Play.cs:4, строка комментария; PlayerFlow.Screens.cs: 17 вхождений, мосты LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor, LegacyHeadYes, LegacyHeadNo, LegacyTutorialShake.
8. Пять клеток:
   - Final, Press PlayPause (спека trial-play-states.md:130): PlayerFlow.PlayStart.cs:130-134, CarrierMoving: Pause → Final; CarrierAtEnd: RestartFromEnd → Playing; CarrierOpen: Resume → Final. Совпало.
   - Preview, Start (спека:174-175): PlayStart.cs:63-65, GateWanted: StartHeld → Preview; без условия: Start → Preview. Совпало.
   - Paused, Press PauseCameraScreen (спека:183): PlayerFlow.PlayPause.cs:28-29, GameUi: PauseCameraOpen → PauseCamera*. Совпало.
   - PauseCamera, Press Camera:<cNN> (спека:135): PlayerFlow.PlayScreens.cs:37 плюс PauseAngleCell (PlayerFlow.Play.cs:172-175), AngleAvailable: SwitchAngle → PauseMenu*; без условия: SwitchAngle → PauseCamera*. Совпало.
   - PauseViews, PauseScreensClosed (спека:213): PlayScreens.cs:43, без условия: PauseCameraClose → PauseMenu*. Совпало.
9. FlowCoordinator.cs:42-47 конструктор (machine, actions, guards, SessionJournal?, Func<FlowState>); публичные члены только NoteProgram (:61) и Handle (:70); совпадает с trial-architecture.md:194-197.
10. FlowCoordinator.cs: (а) 101-105 (вне ступени Play у автомата или окна: Jump(lens)); (б) 109-118 Find с denied-списком, 120-128: отказ «; отказано: » + имена через ", " (:127) до всякой смены; (в) 131-135: ReasonOf и journal.Reason до Jump; (г) 137; (д) 140; (е) 142-151: пропуск сверки для Legacy… (:143-144), «; окно осталось: » (:149); (ж) 153: строка flow после Execute; (з) 70-91: очередь в переходе (:72-75, :82-85), очистка в finally (:90).
11. FlowActions.cs:23 (Register с reason = null), :40 (ReasonOf), :46 (Execute), :58 (IsRegistered); FlowGuards.cs:22 (Register), :39 (Pass), :56 (IsRegistered); совпадает с trial-architecture.md:203-214.
12. UserInput.cs:18 конструктор (sink, marshalToUi, options); методы Confirm (:30), Cancel (:36), Back (:42), Press (:49), Submit (:64); события попытки только с Program: проверка :66-71, список пяти видов в IsAttemptEvent :78-85.
13. KeyboardInput.cs:37 (Press(Targets.PlayPause, Keyboard)), :48 (Restart); на ступень Play gating делает окно: MainWindow.cs:1821 и :1830 передают stage == Stage.Play, вне её вызываются прежние обработчики окна (:1822-1825, :1831-1834). VoiceInput.cs:63-67 (Yes → Confirm(Voice)), :69-73 (No → Cancel(Voice)), :81 («назад» уходит прежнему маршрутизатору окна, PlayCommandOf возвращает false, :125-127).
14. MainWindow.cs:1795-1798: в PreviewKeyDown первым действием if (e.IsRepeat) return; до всякой обработки.
15. AttemptFlags.cs:28-56: семь свойств (PreviewMode, FinalShown, StartGate, ResumeCountdown, StopPoseRollback, PauseMenuOpen, Paused), все только get, читают PlaySteps и carrier.Halted; записываемого состояния в классе нет.
16. trial-debug-journal.md:97 (формат «<откуда> → <куда>; <вид команды> [<цель>]; <источник>», скобки только у Press, после исполнения действия, «; окно осталось»), :98 (отказ «; отказано: <имена через запятую>», в порядке просмотра, без смены состояния), :99 (причину ставит координатор до смены шага через ReasonOf), :100 (NoteProgram «; Program; <причина>») против кода FlowCoordinator.cs:156-166, :127, :131-135, :61-65.
17. Файлы существуют (ls tests/DanceLab.Core.Tests: FlowTests, FlowEdgeTests, FlowMachineRowsFindTests, FlowMachineTargetsTests, PlayStepsTests, PlayStepPredicatesTests, PlayTableTests, PlayTableContract; ls tests/DanceLab.View.Tests: FlowCoordinatorTests, FlowCoordinatorBoundaryTests, FlowCoordinatorDenyTests, FlowCoordinatorOutcomeTests, FlowCoordinatorQueueTests, FlowCoordinatorReasonTests, FlowCoordinatorPlayPauseFamilyTests, FlowCoordinatorRestartFamilyTests, FlowCoordinatorPauseScreensFamilyTests, FlowCoordinatorPreviewCarrierFamilyTests). Уточнение по месту имён: восемь файлов ядра поимённо в «Проверках» trial-architecture.md:280 и :289; для окна «Проверки» называет FlowCoordinatorTests и семейства обобщённо (:281, :292), поимённый список шести и четырёх семейств живёт в trial-play-states.md:311.
18. find по всему репозиторию (кроме .git) по именам PlayLens.cs, PlayLensTests.cs, PlayLensOrderTests.cs, FlowCoordinatorMismatchTests.cs: ни одного файла.

### Неверно или неточно

Нет. Расхождений «спека говорит одно, код делает другое» не найдено. Единственное уточнение, не доходящее до «неточно»: в пункте 17 имена тестов координатора в архитектурной «Проверке» обобщённые («FlowCoordinatorTests и его семейства», trial-architecture.md:292), поимённо их перечисляет спека состояний (trial-play-states.md:311); все файлы существуют.

### Пропущено

Нет: все 18 пунктов проверены. Сборка и тесты не запускались по запрету брифа (код не менялся, сверялись только тексты).
