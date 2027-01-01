# Ревью T112s-c11a (первый контур)

Копия C:/work/dancelab-wt/t112sc11a, ветка t112sc11a, коммиты fd025b0d (код и тесты) и bc740ac5 (отчёт задачи). Дифф main...t112sc11a без knowledge: 11 файлов, 56 вставок, 16 удалений. Пути ниже от корня копии, если не сказано иное.

Вердикт: не блокирует. Код соответствует контракту с принятым отклонением 1, тест узости падучий, сборка 0 предупреждений и 0 ошибок, провалов утверждений в тестах нет, все падения средовые. Замечания: 0 блокирующих, 2 «стоит поправить», 5 заметок.

## Блокирует

1. Пусто: замечаний, ломающих поведение или контракт, не найдено.

## Стоит поправить (не блокирующее)

1. Два комментария стали ложными этой задачей, но файлы исполнитель не имел права трогать (бриф задачи: «Не трогать IAttemptView.cs и AttemptViewParts.cs»). Правка требует решения ведущего, это комментарий без изменения состава поверхностей. Требование 5 контракта: «комментарии правдивые».
   - tools/player/Attempt/AttemptViewParts.cs:3-4: «ровно из вызываемых членов; параметры конструкторов потребителей остаются IAttemptView» и «(решение ведущего: один параметр на границе сборки, поля приводятся к узким поверхностям)». После задачи объединение принимают только AttemptParts.cs:97 и AttemptFeature.cs:72, пять сущностей принимают узкие поверхности.
   - tools/player/Attempt/IAttemptView.cs:4-5: «T112s-b10-b (правка по ревью): добавлены узкие поверхности по потребителям; параметры» и «конструкторов потребителей остаются IAttemptView и приводятся к узким поверхностям полей.» То же противоречие.
2. Отчёт задачи неточен в трёх местах (требование 5: «отчёт задачи с актуальными file:line»; файл C:/work/dancelab-wt/t112sc11a/knowledge/status/reports/T112s-c11a.md).
   - Строка 9: «присваивания :55-56 `this.game = countdown; this.gate = gate;` (было `this.game = game; this.gate = game;` :55-56 старой нумерации)». Фактически AttemptRestart.cs:50 и :51 в старой и новой нумерации: заголовок хунка «@@ -43,12 +43,12 @@», сигнатура занимает :46-48, скобка :49; grep даёт «AttemptRestart.cs:51: this.gate = gate;».
   - Строки 58-59: «Сборка после правки:» и пустая строка, результат сборки не указан (моя пересборка: Build succeeded, 0 Warning(s), 0 Error(s)).
   - Файл не в UTF-8: команда file даёт «Non-ISO extended-ASCII text, with CRLF, LF, NEL line terminators»; 29 символов не декодируются; строка 56 (итог прогона 69 упало, 81 прошло, 150 всего) вставлена кракозябрами; инструмент Read файл не открывает («Unsupported or binary text encoding»).

## Заметки (не блокирующее)

1. tests/DanceLab.View.Tests/NarrowAttemptCtorTests.cs:15 «foreach (var constructor in type.GetConstructors())»: возвращаются только публичные конструкторы, непубличный конструктор с IAttemptView проверка не заметит (закрыло бы BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance); класс без конструкторов тоже пройдёт. Строка :19 проверяет точное неравенство с IAttemptView: более широкая поверхность параметра (например, IAttemptGateView вместо IStartGateShowView у AttemptRestart) пройдёт.
2. tools/player/GameChrome.Attempt.cs:3 «Поверхность показа IAttemptView объявлена в Features/AttemptFeature.cs» устарел ещё с T111f8p: объявление в Attempt/IAttemptView.cs:14, а строка 1 того же файла говорит «вынесен из AttemptFeature.cs слово в слово». Вне диффа.
3. tools/player/PauseCameraScreens.cs:256 «(T111f3b3: зовёт тонкий метод фичи попытки через IAttemptView)»: фраза скопирована из GameChrome.cs:368-369, где описывает вызов со стороны фичи; тело OpenViews (:257-262, RebuildPauseViewsRow, UpdatePauseCameraLayout) никого не зовёт, это операция вида. Дословно неточна, задачей не изменена.
4. Одна поверхность IAttemptCountdownView названа по-разному: «countdown» (AttemptRestart.cs:46) и «prepareCountdownView» (AttemptPlayback.cs:47). Причина в поле AttemptPlayback.cs:43 «private readonly PrepareCountdown countdown», в отчёте описана.
5. В брифе ревью «четыре тестовых места»: это 4 файла и 5 строк (AttemptStageOpsTests.cs:53 и :54).

## Ответы на вопросы

1. Конструкторы и детектор.
   Сигнатуры в копии:
   - tools/player/Attempt/AttemptRestart.cs:46: public AttemptRestart(IAttemptCountdownView countdown, IStartGateShowView gate, PlayState state, ...
   - tools/player/Attempt/AttemptPlayback.cs:47: public AttemptPlayback(IAttemptPlaybackView game, IAttemptPlayMenuView menu, IAttemptCountdownView prepareCountdownView, PlayState state, ...
   - tools/player/Features/AttemptHudOps.cs:56: public AttemptHudOps(IAttemptHudHost host, IAttemptHudOpsView game, ...
   - tools/player/Features/AttemptLiveRun.cs:60: public AttemptLiveRun(IAttemptLiveHost host, IGhostUserView game, ...
   - tools/player/Features/AttemptFlowCommands.cs:60: public AttemptFlowCommands(IAttemptCommandsHost host, IAttemptFlowCommandsView game)
   Совпадает с дизайном (пункты 1, 3, 4, 5) и с принятым отклонением 1 (пункт 2 плюс третий параметр).
   Детектор: cd C:/work/dancelab-wt/t112sc11a && grep -rnE "IAttemptView\b" tools/player --include=*.cs
   Полная выдача, 20 строк:
   ```
   tools/player\GameChrome.Attempt.cs:3:// Поверхность показа IAttemptView объявлена в Features/AttemptFeature.cs; члены игрового слоя
   tools/player\GameChrome.Attempt.cs:10:// показывает только через IAttemptView — контролы ей не передаются (правило 9 шаблона).
   tools/player\GameChrome.Attempt.cs:23:    internal sealed partial class GameChrome : IAttemptView
   tools/player\GameChrome.cs:368:        /// (T111f3b3: зовёт тонкий метод фичи попытки через IAttemptView). Пересылка подвиду
   tools/player\PauseCameraScreens.cs:256:        /// (T111f3b3: зовёт тонкий метод фичи попытки через IAttemptView).</summary>
   tools/player\Attempt\AttemptViewParts.cs:3:// ровно из вызываемых членов; параметры конструкторов потребителей остаются IAttemptView
   tools/player\Attempt\AttemptViewParts.cs:11:// Сигнатуры из IAttemptView.cs слово в слово. IAttemptView (IAttemptView.cs) наследует части
   tools/player\Features\AttemptFeature.cs:5:// узкие поверхности: IAttemptView — показ (реализует GameChrome, GameChrome.Attempt.cs),
   tools/player\Features\AttemptFeature.cs:32:    /// не передаются (T111f5e, правило 9 шаблона): весь показ — через IAttemptView.</summary>
   tools/player\Features\AttemptFeature.cs:70:        /// ведёт он; контролы вида не передаются (T111f5e): показ — через IAttemptView.</summary>
   tools/player\Features\AttemptFeature.cs:72:            IAttemptView game,
   tools/player\Features\AttemptFeature.cs:414:        /// (IAttemptView.SetStopPoseHold). Тело — в AttemptStopPoseOps (T111f8af1).
   tools/player\Attempt\IAttemptView.cs:1:// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptView фичи попытки — вынесен из AttemptFeature.cs слово в слово.
   tools/player\Attempt\IAttemptView.cs:3:// (AttemptViewParts.cs); IAttemptView остаётся их объединением для корня сборки и заглушки тестов.
   tools/player\Attempt\IAttemptView.cs:5:// конструкторов потребителей остаются IAttemptView и приводятся к узким поверхностям полей.
   tools/player\Attempt\IAttemptView.cs:14:    internal interface IAttemptView : IAttemptGateView, IAttemptCountdownView, IAttemptPauseView,
   tools/player\Features\AttemptParts.cs:97:            IAttemptView game,
   tools/player\Features\IGhostCanvasView.cs:4:// и DuoZoneRenderer. Реализует сам класс вида GhostCanvas (как хром реализует IAttemptView);
   tools/player\Features\ISceneLayerView.cs:4:// (как хром реализует IAttemptView); типов окна в сигнатурах нет.
   tools/player\MainWindow.Play.cs:52:        /// окно соединяет с видом (UseAttemptElements), показ идёт через IAttemptView.</summary>
   ```
   Разбор. Код: 4 строки, все в разрешённых файлах (GameChrome.Attempt.cs:23 реализатор, AttemptFeature.cs:72 транзит, AttemptParts.cs:97 точка сборки, IAttemptView.cs:14 объявление). Комментарии в разрешённых файлах: 13 строк. Комментарии вне разрешённых файлов: 3 строки. IGhostCanvasView.cs:4 и ISceneLayerView.cs:4 («как хром реализует IAttemptView») правдивы: GameChrome.Attempt.cs:23 «internal sealed partial class GameChrome : IAttemptView». PauseCameraScreens.cs:256 задачей не изменена, дословно неточна (заметка 3). Ложных после задачи два комментария, оба в разрешённых файлах (Стоит поправить 1). Остальные комментарии сверены с кодом и истинны: GameChrome.Attempt.cs:10 и AttemptFeature.cs:32, :70 (AttemptFeature.cs:72 по-прежнему принимает IAttemptView), AttemptFeature.cs:5, AttemptViewParts.cs:11, IAttemptView.cs:1 и :3 (AttemptParts.cs:97 и StubAttemptView.cs:12), MainWindow.Play.cs:52 (файл не менялся).

2. Отклонение 1. Подтверждено. grep prepareCountdownView по tools/player и tests даёт две строки: AttemptPlayback.cs:47 (объявление) и AttemptPlayback.cs:63 «this.countdown = new PrepareCountdown(prepareCountdownView, state, media, media2, countdownTimer, owner, () => SetPauseMenuCore(false));». Других использований нет: параметр виден только в конструкторе, лямбды конструктора захватывают только this. Точка сборки tools/player/Features/AttemptParts.cs:133 «playback = new AttemptPlayback(game, game, game, state, ...)»: второй и третий параметры это тот же объект game, что и первый (параметр IAttemptView game, AttemptParts.cs:97). IAttemptView.cs и AttemptViewParts.cs в диффе отсутствуют, новых интерфейсов в диффе нет.

3. Тела. Дифф содержит только перечисленные хунки, остальное в файлах не менялось.
   - AttemptRestart.cs: :46 один параметр заменён на два; :50 «this.game = countdown;», :51 «this.gate = gate;» (было «this.game = game;», «this.gate = game;»). Поля :30-31 прежние.
   - AttemptPlayback.cs: :47 (тип game, новый menu, новый prepareCountdownView); :51 «this.menu = menu;» (было «this.menu = game;»); :63 PrepareCountdown получает prepareCountdownView (было game). Поля :32-33 и :43 прежние.
   - AttemptHudOps.cs:56, AttemptLiveRun.cs:60, AttemptFlowCommands.cs:60: только тип параметра; присваивания AttemptHudOps.cs:60, AttemptLiveRun.cs:64, AttemptFlowCommands.cs:63 «this.game = game;» не менялись; поля :45, :48, :56 прежние.
   Места создания. Продукт: AttemptParts.cs:133 (game три раза), :134 (game два раза); :139, :140, :147 не менялись (неявное приведение). Тесты, 5 строк в 4 файлах: AttemptPlaybackTests.Helpers.cs:30 (view, view, view), AttemptRestartTests.cs:39 (view, view), AttemptStageOpsTests.cs:53 и :54, ClockTestsWiring.cs:84 (view, view). Не менялись: AttemptLiveRunTests.cs:51, AttemptFlowCommandsTests.cs:69, AttemptHudOpsTests.cs:55, ClockTestsWiring.cs:53 и :113. Целевых new(...) с этими типами нет (grep пуст). Ссылок на пять сущностей вне tools/player и tests/DanceLab.View.Tests нет.

4. Тест узости. Временная правка в копии: NarrowAttemptCtorTests.cs:26 typeof(AttemptRestart) заменён на typeof(AttemptFeature). Сборка: Build succeeded, 0 Warning(s), 0 Error(s). Прогон --filter "FullyQualifiedName~NarrowAttemptCtorTests": [FAIL] DanceLab.View.Tests.NarrowAttemptCtorTests.AttemptRestartCtorTakesNarrowViews, «Error Message: AttemptFeature: параметр game - объединение IAttemptView вместо узкой поверхности», итог «Failed!  - Failed:     1, Passed:     4, Skipped:     0, Total:     5». Возврат: git checkout -- tests/DanceLab.View.Tests/NarrowAttemptCtorTests.cs; git diff --stat пуст; git status --short показывает только «?? commit-msg-1.txt» и «?? commit-msg-2.txt» (ожидаемы по брифу задачи, в коммит не идут); пересборка: Build succeeded, 0 Warning(s), 0 Error(s). В итоговом прогоне из 5 тестов узости не упал ни один.

5. Тесты. StubAttemptView.cs:12 «internal sealed class StubAttemptView : IAttemptView» в диффе отсутствует, остаётся общей. Утверждения не менялись: в четырёх тестовых файлах изменены только списки аргументов new, комментарии тех же строк сохранены. Прогон с export DOTNET_CLI_UI_LANGUAGE=en, --no-build, фильтр 18 классов из отчёта исполнителя плюс NarrowAttemptCtorTests: «Failed!  - Failed:    63, Passed:    87, Skipped:     0, Total:   150». Все 63 падения: «System.ComponentModel.Win32Exception : Недостаточно ресурсов памяти для обработки этой команды»; первый кадр стека 62 раза «DanceLab.View.Tests.StaRunner.Run(Action action) in ...StaRunner.cs:line 34», 1 раз «MS.Win32.UnsafeNativeMethods.RegisterClassEx(WNDCLASSEX_D wc_d)». Строк вида XunitException, Assert.*(), Expected:, Actual: в журнале 0. Итог 150 совпадает с отчётом исполнителя (150: 81 прошло, 69 упало), у меня 87 и 63; состав упавших меняется от прогона к прогону, у исполнителя повторная базовая линия дала 145: 103 и 42, то есть среда перемежается. Рост падений относительно базовой линии 54 объясняется только средой.
   Упавшие в шести классах сущностей (15), все по Win32Exception в StaRunner:
   - AttemptRestartTests: Restart_PlaysFromZero_NoStep, CountdownEnd_AndTickStep_ByEffect, RestartFromZero_DoesNotWriteStep, RestartCountdown_RestartsFullCountdown_NoStep, RestartCountdown_RemainderByIndex_NoStep, RestartHeld_WaitsStartPose_NoStep.
   - AttemptPlaybackTests: AttemptFinish_SameCallsAsFinishPlayback_WritesNoStep, FinishPlayback_OnPause_WritesFinalViaOwner, ResumeWithRollback_CountdownPrepare_NoStep, FinishPlayback_InPreview_EndsPreviewOnly, ResumeTail_RestoresTailClock_NoStep, Resume_PlaysFromPlace_NoStep, SetPauseMenu_DoesNotWriteStep, TogglePlay_Guards_Quiet.
   - AttemptFlowCommandsTests: ResumeOrHold_FromHalted_Resumes_AndReasonsJournal.
   - AttemptHudOpsTests, AttemptLiveRunTests, NarrowAttemptCtorTests: упавших нет.
   Остальные классы, упало: AttemptFeatureTests 14, AttemptStageTests 7, AttemptProgramStepTests 5, AttemptPauseScreensTests 4, AttemptStepTests 4, PlayEntriesTests 4, AttemptStageOpsTests 3, AttemptEventTests 2, ClockTestsWiring 2, AttemptCarrierOpenReasonTests 1, AttemptFinalModeTests 1, AttemptRecordResetTests 1.

6. Гигиена.
   - node tools/code_size/code_size.ts 200 в копии: «files: 1912; over 200 code lines: 0; 151-200: 254; total code lines: 157682», совпадает с отчётом.
   - История здорова: fd025b0d содержит 11 файлов, в том числе новый tests/DanceLab.View.Tests/NarrowAttemptCtorTests.cs (40 строк); bc740ac5 только отчёт.
   - Посторонних правок нет: diff --stat main...t112sc11a содержит 12 файлов (11 и отчёт).
   - Комментарии: два устаревших (Стоит поправить 1), остальные правдивы.
   - Отчёт: расхождения перечислены в «Стоит поправить 2». Детектор в отчёте совпадает с моим (20 строк); file:line AttemptPlayback, AttemptHudOps, AttemptLiveRun, AttemptFlowCommands, AttemptParts и тестовых мест совпали; code_size совпал; «AttemptFeature не менялся» верно.

## Не подтверждено

- Расход вызовов исполнителя (45 в отчёте против 47 у счётчика запуска): счётчик мне недоступен.
- Число «36 мест создания»: все места не пересчитывал; диффом доказано, что в тестах изменились только 5 строк в 4 файлах.
- Прохождение тестов через изменённые строки AttemptRestartTests.cs:39, AttemptStageOpsTests.cs:54 и ClockTestsWiring.cs:84: в моём прогоне все тесты AttemptRestartTests упали по среде в StaRunner до тела, зелёный прогон этих строк не подтверждён до перезагрузки машины. Строка AttemptPlaybackTests.Helpers.cs:30 подтверждена прошедшими тестами AttemptPlaybackTests.
- Смысл фразы PauseCameraScreens.cs:256 («зовёт тонкий метод фичи»): проверено только, что тело OpenViews никого не зовёт и задача фразу не меняла.
- Классы, создающие элементы WPF, по запрету не гонялись.
- AttemptFeature.cs:414 «(IAttemptView.SetStopPoseHold)»: объявление члена не открывал, истинность следует из IAttemptView.cs:14-17 (IAttemptStopPoseView входит в объединение) и фактов explore-c11.

Просмотрено: .pm/briefs/audit/review-t112s-c11a.md, .pm/briefs/t112s-c11a.md, .pm/out/explore-c11.md, knowledge/status/reports/solid2-i.md, отчёт T112s-c11a.md, дифф 11 файлов (AttemptPlayback.cs, AttemptRestart.cs, AttemptFlowCommands.cs, AttemptHudOps.cs, AttemptLiveRun.cs, AttemptParts.cs, NarrowAttemptCtorTests.cs, AttemptPlaybackTests.Helpers.cs, AttemptRestartTests.cs, AttemptStageOpsTests.cs, ClockTestsWiring.cs), контексты IAttemptView.cs, AttemptViewParts.cs, GameChrome.Attempt.cs, GameChrome.cs, PauseCameraScreens.cs, IGhostCanvasView.cs, ISceneLayerView.cs, AttemptFeature.cs, StubAttemptView.cs, журнал прогона — 17 вызовов

## Дополнение (после раунда правки по ревью и перебазировки на main)

История над main: 90e152ef (код и тесты), eb759cd1 (отчёт), 62880f45 (правка по ревью: 5 файлов, 17 вставок, 12 удалений), 607f9241 (отчёт по ревью), 12152c4c (отчёт перебазировки). Дифф main...t112sc11a: 16 файлов, 246 вставок, 22 удаления. Копия не правилась, git status показывает только ожидаемые commit-msg-1.txt ... commit-msg-5.txt.

1. Семь замечаний сняты. tools/player/Attempt/AttemptViewParts.cs:3-4 «ровно из вызываемых членов; с T112s-c11a параметры конструкторов сущностей попытки — узкие поверхности; объединение IAttemptView принимают только AttemptParts и AttemptFeature.» и tools/player/Attempt/IAttemptView.cs:4-5 «...с T112s-c11a сущности попытки принимают узкие поверхности параметрами, объединение — AttemptParts и AttemptFeature.» правдивы (объединение в коде только на AttemptParts.cs:97 и AttemptFeature.cs:72); в этих файлах изменены по 2 строки комментариев и ничего больше (проверка «изменённая строка не комментарий» пуста), объявление осталось на IAttemptView.cs:14. Отчёт C:/work/dancelab-wt/t112sc11a/knowledge/status/reports/T112s-c11a.md: файл «Unicode text, UTF-8 text», Read открывает; указатели сверены: AttemptRestart.cs:46, :50-51, поля :30-31 (строка 9 отчёта); AttemptPlayback.cs:47, :50-51, :63, :64, поля :32-33 (строка 10); AttemptHudOps.cs:56, поле :45; AttemptLiveRun.cs:60, поле :48; AttemptFlowCommands.cs:60, поле :56 (строки 11-13); AttemptParts.cs:97, :133-134 (строка 15); PrepareCountdown.cs:27 (строка 21); тестовые места :30, :39, :53, :54, :84 (строка 22); GameChrome.Attempt.cs:3 и PauseCameraScreens.cs:256 (строка 29); сводка :46/:50-51 и остальные (строка 155). Заметка 1 закрыта тестом (пункт 2); заметки 2 и 3 закрыты правкой комментариев: GameChrome.Attempt.cs:3 «Поверхность показа IAttemptView объявлена в Attempt/IAttemptView.cs», PauseCameraScreens.cs:256 «(T111f3b3; операция вида — перестраивает ряд ракурсов, вызовов фичи не делает)», тело OpenViews :257-269 соответствует; заметка 4 оставлена осознанно (отчёт, строка 31), заметка 5 учтена (отчёт, строка 22 «5 строк в 4 тестовых файлах»).

2. Тест узости, оба свойства есть по коду: tests/DanceLab.View.Tests/NarrowAttemptCtorTests.cs:18 «var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);», :19 «Assert.True(constructors.Length > 0, type.Name + ": конструкторов не нашлось — проверка пустая");», проверка параметра :24 «Assert.True(!typeof(IAttemptView).IsAssignableFrom(parameter.ParameterType),» (заодно отклоняет интерфейсы-наследники объединения и конкретных реализаторов), пять фактов :31, :34, :37, :40, :43 по одному на тип. Прогон класса в копии: «Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5».

3. Перебазировка верна. tools/player/Attempt/AttemptPlayback.cs:63 в копии: «this.countdown = new PrepareCountdown(prepareCountdownView, state, media, media2, countdownTimer, owner, owner, () => SetPauseMenuCore(false)); // guardOps — тот же owner: IPlaybackOwner наследует IRestartClockGuardOps (T112s-c10a)»; на main та же строка с первым аргументом game; строки 44-70 различаются только на :47, :51 и :63, второй owner и комментарий c10a сохранены. Дифф main...t112sc11a содержит только 16 файлов задачи; PrepareCountdown.cs в диффе нет; число guardOps по файлам совпадает с main (PrepareCountdown.cs 4, AttemptPlayback.cs 1, PrepareCountdownTests.cs 1, PlayEntriesTests.cs 1); изменения c10a в AttemptRestart.cs и тестовых заглушках в дифф не попали, то есть на месте. База перебазировки d25ddf0f; сейчас main впереди на два docs-коммита c10a (6ff591c6, b92f3d13), код они не трогают.

4. Сборка в копии: Build succeeded, 0 Warning(s), 0 Error(s). Прогон с export DOTNET_CLI_UI_LANGUAGE=en по фильтру отчёта (19 условий: 18 классов и NarrowAttemptCtorTests): «Failed!  - Failed:    69, Passed:    81, Skipped:     0, Total:   150». Все 69 падений: «System.ComponentModel.Win32Exception : Недостаточно ресурсов памяти для обработки этой команды», первый кадр стека 69 раз StaRunner.Run (StaRunner.cs:line 34); строк вида XunitException, Assert.*(), Expected:, Actual: 0. У исполнителя после перебазировки 150: 69 прошло, 81 упало, итог совпадает, состав упавших меняется от среды. Упавшие в моем прогоне, имена: AttemptRestartTests.Restart_PlaysFromZero_NoStep, AttemptRestartTests.CountdownEnd_AndTickStep_ByEffect, AttemptPlaybackTests.FinishPlayback_OnPause_WritesFinalViaOwner, AttemptPlaybackTests.ResumeWithRollback_CountdownPrepare_NoStep, AttemptPlaybackTests.TogglePlay_Guards_Quiet (всего в AttemptRestartTests 8, в AttemptPlaybackTests 14); в AttemptHudOpsTests, AttemptLiveRunTests, AttemptFlowCommandsTests и NarrowAttemptCtorTests упавших нет; по классам: AttemptFeatureTests 15, AttemptPlaybackTests 14, AttemptStageTests 10, AttemptRestartTests 8, AttemptStepTests 7, AttemptPauseScreensTests 3, AttemptRecordResetTests 3, AttemptProgramStepTests 2, PlayEntriesTests 2, по 1 в AttemptCarrierOpenReasonTests, AttemptEventTests, AttemptFinalModeTests, AttemptStageOpsTests, ClockTestsWiring (имена двух последних классов в моем прогоне не выписывал; у исполнителя это AttemptStageOpsTests.StagePlay_PauseStepHaltsCarrier_PlayingMoves и ClockTestsWiring.RestartFromZero_FakeClock_StampsFromRestartClock, строки 92 и 84 отчёта). code_size 200: «files: 1916; over 200 code lines: 0; 151-200: 255; total code lines: 157753», как в отчёте (строка 179).

5. Детектор после объединения: 18 строк; код 4 строки, все в разрешённых файлах (GameChrome.Attempt.cs:23, IAttemptView.cs:14, AttemptParts.cs:97, AttemptFeature.cs:72); комментарии 14 строк: 12 в разрешённых файлах и 2 вне (IGhostCanvasView.cs:4, ISceneLayerView.cs:4), все правдивы; выдача совпадает с отчётом (строки 57-74 и 159-176). Полная выдача:
   ```
   tools/player\GameChrome.Attempt.cs:3:// Поверхность показа IAttemptView объявлена в Attempt/IAttemptView.cs; члены игрового слоя
   tools/player\GameChrome.Attempt.cs:10:// показывает только через IAttemptView — контролы ей не передаются (правило 9 шаблона).
   tools/player\GameChrome.Attempt.cs:23:    internal sealed partial class GameChrome : IAttemptView
   tools/player\GameChrome.cs:368:        /// (T111f3b3: зовёт тонкий метод фичи попытки через IAttemptView). Пересылка подвиду
   tools/player\MainWindow.Play.cs:52:        /// окно соединяет с видом (UseAttemptElements), показ идёт через IAttemptView.</summary>
   tools/player\Attempt\AttemptViewParts.cs:4:// поверхности; объединение IAttemptView принимают только AttemptParts и AttemptFeature.
   tools/player\Attempt\AttemptViewParts.cs:11:// Сигнатуры из IAttemptView.cs слово в слово. IAttemptView (IAttemptView.cs) наследует части
   tools/player\Attempt\IAttemptView.cs:1:// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptView фичи попытки — вынесен из AttemptFeature.cs слово в слово.
   tools/player\Attempt\IAttemptView.cs:3:// (AttemptViewParts.cs); IAttemptView остаётся их объединением для корня сборки и заглушки тестов.
   tools/player\Attempt\IAttemptView.cs:14:    internal interface IAttemptView : IAttemptGateView, IAttemptCountdownView, IAttemptPauseView,
   tools/player\Features\AttemptParts.cs:97:            IAttemptView game,
   tools/player\Features\AttemptFeature.cs:5:// узкие поверхности: IAttemptView — показ (реализует GameChrome, GameChrome.Attempt.cs),
   tools/player\Features\AttemptFeature.cs:32:    /// не передаются (T111f5e, правило 9 шаблона): весь показ — через IAttemptView.</summary>
   tools/player\Features\AttemptFeature.cs:70:        /// ведёт он; контролы вида не передаются (T111f5e): показ — через IAttemptView.</summary>
   tools/player\Features\AttemptFeature.cs:72:            IAttemptView game,
   tools/player\Features\AttemptFeature.cs:414:        /// (IAttemptView.SetStopPoseHold). Тело — в AttemptStopPoseOps (T111f8af1).
   tools/player\Features\IGhostCanvasView.cs:4:// и DuoZoneRenderer. Реализует сам класс вида GhostCanvas (как хром реализует IAttemptView);
   tools/player\Features\ISceneLayerView.cs:4:// (как хром реализует IAttemptView); типов окна в сигнатурах нет.
   ```
   Оценка по порядку строк: 1 комментарий, разрешённый файл, правдив; 2 комментарий, разрешённый файл, правдив (AttemptFeature.cs:72); 3 код, реализатор, разрешённый файл GameChrome*.cs; 4 комментарий, разрешённый файл, правдив (фича зовёт OpenPauseViews через поверхность, дальше пересылка подвиду); 5 комментарий, разрешённый файл, правдив; 6 комментарий в файле объявлений частей, переписан, правдив; 7 комментарий, правдив; 8 комментарий, правдив (история выноса); 9 комментарий, правдив (AttemptParts.cs:97, StubAttemptView.cs:12); 10 код, объявление объединения, разрешован; 11 код, точка сборки, разрешован; 12 комментарий, разрешённый файл, правдив; 13 комментарий, правдив; 14 комментарий, правдив; 15 код, транзит, разрешован; 16 комментарий, правдив по IAttemptView.cs:14-17 (IAttemptStopPoseView в объединении); 17 комментарий вне разрешённых файлов, правдив (GameChrome.Attempt.cs:23); 18 комментарий вне разрешённых файлов, правдив (GameChrome.Attempt.cs:23).

### Замечания дополнения (не блокирующие)

1. Стоит поправить. Отчёт задачи: результаты вставлены не в свои разделы. Строка 36 «Результат после правки по ревью (полная выдача):» осталась без выдачи (строка 37 пустая, дальше заголовок «## Прогоны»); строки 45-46 «после возврата, итог:» и «node tools/code_size/code_size.ts 200:» без результата; сама выдача детектора стоит строками 57-74 сразу после абзаца раздела «## Бюджет»; итог прогона раунда (строка 78) и code_size (строка 149) лежат в «Приложениях» без ссылки с строк 45-46.
2. Заметка. Отчёт, строка 155: «тесты 19 классов + NarrowAttemptCtorTests»; задокументированный фильтр (строка 41) содержит 19 условий, включая NarrowAttemptCtorTests, то есть 18 классов плюс тест узости; итог 150 во всех прогонах соответствует этому набору.
3. Заметка. main ушёл вперёд от базы перебазировки d25ddf0f на два docs-коммита c10a (6ff591c6, b92f3d13: T112s-c10a.md, review-t112s-c10a.md, arch-critic-t109-change.md); код они не трогают, повторная перебазировка для кода не нужна.

### Не подтверждено (дополнение)

- Падучесть на продукте (временный IAttemptView в AttemptFlowCommands.cs:60) прогоном не повторял, подтверждена по коду теста.
- Тела вспомогательных методов updatePill и RebuildPauseViewsRow (PauseCameraScreens.cs) не открывал: «вызовов фичи не делает» подтверждено для видимого тела OpenViews :257-269.
- Зелёный прогон изменённых строк AttemptRestartTests.cs:39, AttemptStageOpsTests.cs:54, ClockTestsWiring.cs:84 по-прежнему не подтверждён: в моем прогоне тесты AttemptRestartTests упали по среде в StaRunner.

Вердикт дополнения: не блокирует. Замечания дополнения: 0 блокирующих, 1 «стоит поправить» (структура отчёта), 2 заметки.

Просмотрено: дифф main...t112sc11a 16 файлов (те же 11 плюс IAttemptView.cs, AttemptViewParts.cs, GameChrome.Attempt.cs, PauseCameraScreens.cs и отчёт), коммит 62880f45, отчёт T112s-c11a.md, AttemptPlayback.cs 44-70 в копии и на main, PrepareCountdown.cs:27, PauseCameraScreens.cs:255-290, журнал прогона — 6 вызовов
